using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Logging;

namespace AlgoTrade.Core.Trading.Traders;

public class SingleTrader : Trader
{
    private readonly LogManager _logger = LogManager.GetInstance();

    private readonly int[] _signalCounts = new int[Enum.GetValues<TradeSignals>().Length];

    public Position Position { get; } = new();
    public Position GetPosition() => Position;

    public TradeHistory TradeHistory { get; } = new();
    public TradeHistory GetTradeHistory() => TradeHistory;

    public TraderLists Lists { get; } = new();
    public Statistics Statistics { get; private set; } = new();
    public Performances Performances { get; private set; } = new();
    public Metrics Metrics { get; private set; } = new();
    public bool AnalysisCompleted { get; private set; }
    public TraderLists GetLists() => Lists;
    public IReadOnlyList<sbyte> SignalsList => Lists.SignalsList;

    private TradeSignals _pendingSignal;
    public TradeSignals LastSignal { get; private set; }
    public int GetSignalCount(TradeSignals signal) => _signalCounts[(int)signal];

    public int CurrentBarIndex { get; private set; } = -1;
    public StockData CurrentBar { get; private set; }
    public int ProcessedBarCount { get; private set; }

    public SingleTrader() : this(GetNextId())
    {
    }

    //Aykut Boorkmark 073 - Kimliği temel Trader kurucusuna ilet.
    public SingleTrader(long id) : base(id)
    {
    }

    private void ResetRunState()
    {
        Position.Reset();
        TradeHistory.Reset();
        Statistics = new();
        Performances = new();
        Metrics = new();
        AnalysisCompleted = false;
        Array.Clear(_signalCounts);
        _pendingSignal = TradeSignals.None;
        LastSignal = TradeSignals.None;
        CurrentBarIndex = -1;
        CurrentBar = default;
        ProcessedBarCount = 0;
    }

    public override void Reset()
    {
        ResetRunState();
        Lists.Reset(Data.Bars.Count, TradeParams.InitialCapital);
        Strategy.Reset();
        _logger.WriteLine($"SingleTrader #{Id} | Reset | Position={Position.Type}");
    }

    //Aykut Boorkmark 091 - Yapılandırılan SingleTrader nesnesini başlat.
    public override void Init()
    {
        ResetRunState();

        Lists.Init(Data.Bars.Count, TradeParams.InitialCapital);

        //Aykut Boorkmark 092 - Barları stratejiye bir kez bağla.
        Strategy.Init(Data.Bars);

        var symbol = Data.Metadata.GetValueOrDefault("GrafikSembol", "N/A");
        var period = Data.Metadata.GetValueOrDefault("GrafikPeriyot", "N/A");
        _logger.WriteLine($"SingleTrader #{Id} | Init | Strategy={Strategy.GetType().Name} | Symbol={symbol} | Period={period} | Bars={Data.Bars.Count}");
    }

    //Aykut Boorkmark 101 - Aktif barı ve indeksi güncelle.
    public override void Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
        var previousPosition = Position.Type;
        CurrentBar = Data.Bars[barIndex];
        CurrentBarIndex = barIndex;

        if (isFirstBar)
            Lists.OnFirstBar(this);

        // Bekleyen sinyal bu barı kullanır. HighLow için barın tamamlanmış olması gerekir.
        if (_pendingSignal != TradeSignals.None)
        {
            ProcessSignal(_pendingSignal, CurrentBar.Open);
            _pendingSignal = TradeSignals.None;
        }

        if (Position.IsOpen)
        {
            Position.UpdatePrice(CurrentBar.Close);
            TradeHistory.OpenTrade.Update(barIndex, CurrentBar.High, CurrentBar.Low);
        }

        Lists.UpdateBeforeStrategy(this);

        //Aykut Boorkmark 102 - Aynı indeksle stratejiyi bir kez çalıştır.
        LastSignal = Strategy.Run(barIndex, isFirstBar, isLastBar);

        //Aykut Boorkmark 105 - Sinyali say ve seçilen işlem zamanına göre değerlendir.
        _signalCounts[(int)LastSignal]++;

        if (LastSignal != TradeSignals.None && LastSignal != TradeSignals.Skip)
        {
            if (TradeParams.ExecutionMode == ExecutionMode.CurrentBarClose)
            {
                ProcessSignal(LastSignal, CurrentBar.Close);

                if (Position.IsOpen && Position.EntryBarIndex == barIndex)
                {
                    // Kapanıştan önceki fiyatlar yeni pozisyona ait değildir.
                    Position.UpdatePrice(CurrentBar.Close);
                    TradeHistory.OpenTrade.Update(barIndex, CurrentBar.Close, CurrentBar.Close);
                }
            }
            else if (!isLastBar)
                _pendingSignal = LastSignal;
        }

        Lists.UpdateAfterStrategy(this);

        ProcessedBarCount++;

        if (previousPosition != Position.Type)
            LogPositionChange(previousPosition);

        // Pozisyon değişimlerinden bağımsız olarak koşum sınırlarını da logla.
        if (isFirstBar || isLastBar)
        {
            _logger.WriteLine($"SingleTrader #{Id} | Run({barIndex}) | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | Close={CurrentBar.Close} | Signal={LastSignal}");
        }

        if (isLastBar)
        {
            Lists.FinalizeLists();
            TraderValidator.Validate(this);
            _logger.WriteLine($"SingleTrader #{Id} | FinalizeLists | GrossReturn={Lists.CumulativeReturnPercent:F2}% | MaxDrawdown={Lists.MaxDrawdownPercent:F2}%");
        }
    }

    private void LogPositionChange(PositionType previous)
    {
        int i = CurrentBarIndex;
        int signalBar = TradeParams.ExecutionMode == ExecutionMode.NextBarOpen ? i - 1 : i;
        var signal = Lists.OrderCommandList[signalBar];
        var trade = Position.IsOpen ? TradeHistory.OpenTrade : TradeHistory[^1];

        _logger.WriteLine($"SingleTrader #{Id} | BarIndex={i} | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | SignalBar={signalBar} | Signal={signal} | {previous} -> {Position.Type}");
        _logger.WriteLine($"  ExecutionPrice={Lists.ExecutionPriceList[i]} | ContractCount={trade.ContractCount} | Multiplier={trade.ContractMultiplier} | Commission={Lists.CommissionAmountList[i]} | TotalCommission={Lists.TotalCommissionAmountList[i]}");
        _logger.WriteLine($"  RealizedPnL={Lists.GrossRealizedProfitAmountList[i]} | PnL={Lists.GrossUnrealizedProfitAmountList[i]} | GrossReturn={Lists.GrossReturnAmountList[i]} | NetReturn={Lists.NetReturnAmountList[i]}");
        _logger.WriteLine($"  GrossBalance={Lists.GrossBalanceAmountList[i]} | NetBalance={Lists.NetBalanceAmountList[i]} | GrossEquity={Lists.GrossEquityAmountList[i]} | NetEquity={Lists.NetEquityAmountList[i]}");

        if (previous != PositionType.Flat)
        {
            var closed = TradeHistory[^1];
            _logger.WriteLine($"  Closed #{closed.TradeId} | {closed.Transition} | Reason={closed.ExitReason} | Entry={closed.EntryPrice} (bar {closed.EntryBarIndex}) | Exit={closed.ExitPrice} (bar {closed.ExitBarIndex}) | Bars={closed.BarsInPosition}");
            _logger.WriteLine($"  High={closed.HighestPrice} (bar {closed.HighestPriceBarIndex}) | Low={closed.LowestPrice} (bar {closed.LowestPriceBarIndex}) | MFE={closed.MfePercent:F4}% | MAE={closed.MaePercent:F4}%");
            _logger.WriteLine($"  GrossProfit={closed.GrossProfit} | EntryCommission={closed.EntryCommission} | ExitCommission={closed.ExitCommission} | NetProfit={closed.NetProfit}");
        }

        if (Position.IsOpen)
            _logger.WriteLine($"  Open #{trade.TradeId} | {trade.Direction} | Entry={trade.EntryPrice}");
    }

    private double GetExecutionPrice(TradeSignals signal, double referencePrice)
    {
        double price = referencePrice;
        if (TradeParams.SlippageEnabled)
        {
            // Short kapatmak alış, Long kapatmak satıştır.
            bool isBuy = signal switch
            {
                TradeSignals.Buy => true,
                TradeSignals.Sell => false,
                _ => Position.Type == PositionType.Short
            };

            switch (TradeParams.SlippageMode)
            {
                case SlippageMode.HighLow:
                    price = isBuy ? CurrentBar.High : CurrentBar.Low;
                    break;

                case SlippageMode.Fixed:
                    price += isBuy ? TradeParams.Slippage : -TradeParams.Slippage;
                    break;

                case SlippageMode.Percentage:
                    double difference = Math.Abs(referencePrice) * TradeParams.Slippage / 100;
                    price += isBuy ? difference : -difference;
                    break;
            }
        }

        return price;
    }

    private void ProcessSignal(TradeSignals signal, double referencePrice)
    {
        PositionType previous = Position.Type;
        double price = GetExecutionPrice(signal, referencePrice);

        switch (signal)
        {
            case TradeSignals.Buy:
                Buy(price);
                break;

            case TradeSignals.Sell:
                Sell(price);
                break;

            case TradeSignals.Flat:
                Flat(price, signal);
                break;

            case TradeSignals.TakeProfit:
                TakeProfit(price);
                break;

            case TradeSignals.StopLoss:
                StopLoss(price);
                break;

            case TradeSignals.Skip:
                break;

            case TradeSignals.None:
                break;
        }

        if (previous != Position.Type)
        {
            if (previous != PositionType.Flat)
                TradeHistory[^1].SetTransition(Position.Type);

            if (Position.IsOpen)
                TradeHistory.Open(Position, CurrentBar.DateTime);
        }
    }

    private void Buy(double price)
    {
        if (Position.Type == PositionType.Short)
            Flat(price, TradeSignals.Buy);

        if (!Position.IsOpen && TradeParams.EnableLong)
            Position.Open(PositionType.Long, TradeParams, price, CurrentBarIndex);
    }

    private void Sell(double price)
    {
        if (Position.Type == PositionType.Long)
            Flat(price, TradeSignals.Sell);

        if (!Position.IsOpen && TradeParams.EnableShort)
            Position.Open(PositionType.Short, TradeParams, price, CurrentBarIndex);
    }

    private void TakeProfit(double price)
    {
        Flat(price, TradeSignals.TakeProfit);
    }

    private void StopLoss(double price)
    {
        Flat(price, TradeSignals.StopLoss);
    }

    private void Flat(double price, TradeSignals exitSignal)
    {
        if (Position.IsOpen)
        {
            double grossProfit = Position.Close(price, CurrentBarIndex, TradeParams.CommissionMultiplier);
            TradeHistory.Close(CurrentBarIndex, CurrentBar.DateTime, price, exitSignal, grossProfit, Position.ExitCommission);
        }
    }

    private void CalculateStatistics()
    {
        Statistics = new Statistics(TradeHistory);
        var all = Statistics.All;
        _logger.WriteLine($"SingleTrader #{Id} | Statistics | Closed={all.TotalTrades} | Wins={all.Winners} | Losses={all.Losers} | Breakeven={all.Breakeven} | ClosedNet={all.ClosedNetProfit:F2}");
    }

    private void CalculatePerformances()
    {
        Performances = new Performances(this);
        _logger.WriteLine($"SingleTrader #{Id} | Performances | Rows={Performances.Rows.Count} | Open={Position.IsOpen} | Days={Performances.Daily.Count} | Months={Performances.Monthly.Count}");
    }

    private void CalculateMetrics()
    {
        Metrics = new Metrics(this);
        static string Value(double? value) => value.HasValue ? value.Value.ToString("F2") : "N/A";
        var trades = Metrics.Trades;
        _logger.WriteLine($"SingleTrader #{Id} | Metrics | WinRatePct={Value(trades.WinRate)} | ProfitFactor={Value(trades.ProfitFactor)} | Expectancy={Value(trades.Expectancy)} | SQN={Value(Metrics.Sqn)}");
        _logger.WriteLine($"SingleTrader #{Id} | GrossProfit={trades.GrossProfit:F2} | GrossLoss={trades.GrossLoss:F2} | AvgWin={Value(trades.AverageWin)} | AvgLoss={Value(trades.AverageLoss)} | Payoff={Value(trades.PayoffRatio)}");
        _logger.WriteLine($"SingleTrader #{Id} | MaxWins={trades.MaximumWinningStreak} | MaxLosses={trades.MaximumLosingStreak} | AvgDuration={trades.AverageTradeDuration:c} | MaxDuration={trades.MaximumTradeDuration:c} | MAE={trades.MaePercent:F2}% | MFE={trades.MfePercent:F2}%");
        _logger.WriteLine($"SingleTrader #{Id} | Initial={Metrics.InitialCapital:F2} | NetEquity={Metrics.FinalCapital:F2} | NetProfit={Metrics.NetProfit:F2} | Commission={Metrics.TotalCommission:F2} | Slippage={Metrics.TotalSlippage:F2}");
        _logger.WriteLine($"SingleTrader #{Id} | Return={Metrics.TotalReturnPercent:F2}% | BuyHoldPct={Value(Metrics.BuyAndHoldReturnPercent)} | Exposure={Metrics.MarketExposurePercent:F2}% | CAGR_Pct={Value(Metrics.CagrPercent)}");
        string recovery = Metrics.RecoveryTime is TimeSpan time ? time.ToString("c") : "N/A";
        _logger.WriteLine($"SingleTrader #{Id} | NetMaxDD={Metrics.MaximumDrawdown:F2} ({Metrics.MaximumDrawdownPercent:F2}%) | RecoveryTime={recovery} | RecoveryFactor={Value(Metrics.RecoveryFactor)} | Ulcer={Metrics.UlcerIndex:F2}");
        _logger.WriteLine($"SingleTrader #{Id} | Sharpe={Value(Metrics.SharpeRatio)} | Sortino={Value(Metrics.SortinoRatio)} | Calmar={Value(Metrics.CalmarRatio)}");
    }

    //Aykut Boorkmark 111 - Önce stratejiyi sonlandır.
    public override void Terminate()
    {
        _pendingSignal = TradeSignals.None;
        Strategy.Terminate();

        // Terminate iptal veya hata sonrasında da çağrılabilir.
        if (Lists.IsFinalized && !AnalysisCompleted)
        {
            CalculateStatistics();
            CalculatePerformances();
            CalculateMetrics();
            AnalysisCompleted = true;
        }

        //Aykut Boorkmark 113 - Trader sinyal sayılarını ve işlenen bar sayısını yaz.
        var counts = Enum.GetValues<TradeSignals>().Select(signal => $"{signal}={GetSignalCount(signal)}");
        _logger.WriteLine($"SingleTrader #{Id} | Signals | {string.Join(" | ", counts)}");
        _logger.WriteLine($"SingleTrader #{Id} | Terminate | Processed={ProcessedBarCount} | LastBar={CurrentBarIndex} | ClosedTrades={TradeHistory.Count} | Position={Position.Type} | RealizedGross={Position.RealizedProfit} | UnrealizedGross={Position.UnrealizedProfit}");
    }
}
