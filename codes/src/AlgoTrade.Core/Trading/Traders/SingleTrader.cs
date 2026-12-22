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

        // Milyonlarca log satırı üretmemek için yalnızca ilk ve son barı yaz.
        if (isFirstBar || isLastBar)
        {
            _logger.WriteLine($"SingleTrader #{Id} | Run({barIndex}) | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | Close={CurrentBar.Close} | Signal={LastSignal}");
        }

        if (isLastBar)
        {
            Lists.FinalizeLists();
            _logger.WriteLine($"SingleTrader #{Id} | FinalizeLists | GrossReturn={Lists.CumulativeReturnPercent:F2}% | MaxDrawdown={Lists.MaxDrawdownPercent:F2}%");
        }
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

            //_logger.WriteLine($"SingleTrader #{Id} | Bar={CurrentBarIndex} | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | Signal={signal} | {previous} -> {Position.Type} | Price={price} | RealizedGross={Position.RealizedProfit}");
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

    //Aykut Boorkmark 111 - Önce stratejiyi sonlandır.
    public override void Terminate()
    {
        _pendingSignal = TradeSignals.None;
        Strategy.Terminate();

        //Aykut Boorkmark 113 - Trader sinyal sayılarını ve işlenen bar sayısını yaz.
        var counts = Enum.GetValues<TradeSignals>().Select(signal => $"{signal}={GetSignalCount(signal)}");
        _logger.WriteLine($"SingleTrader #{Id} | Signals | {string.Join(" | ", counts)}");
        _logger.WriteLine($"SingleTrader #{Id} | Terminate | Processed={ProcessedBarCount} | LastBar={CurrentBarIndex} | ClosedTrades={TradeHistory.Count} | Position={Position.Type} | RealizedGross={Position.RealizedProfit} | UnrealizedGross={Position.UnrealizedProfit}");
    }
}
