using System.Diagnostics;
using AlgoTrade.Core.Trading.Queries;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Logging;

namespace AlgoTrade.Core.Trading.Traders;

public partial class SingleTrader : Trader
{
    public bool OptEnabled { get; internal init; }
    public bool ValidateTrader { get; set; }

    internal struct PhaseTimes
    {
        public double Init, FinalizeLists, Validation, Statistics, Performances, Metrics;
        public readonly double Total => Init + FinalizeLists + Validation + Statistics + Performances + Metrics;
    }

    internal PhaseTimes Timings;

    private static readonly bool LogPositionChanges = false;
    private readonly LogManager _logger = LogManager.GetInstance();

    private readonly int[] _signalCounts = new int[Enum.GetValues<TradeSignals>().Length];

    public string MarketGroup => TradeParams.MarketGroup;
    public string MarketType => TradeParams.MarketType;
    public TradeUnit Unit => TradeParams.Unit;
    public double UnitCount => Position.IsOpen ? Position.UnitCount : TradeParams.UnitCount;
    public double ContractCount => Unit == TradeUnit.Contract ? UnitCount : 0;
    public double ShareCount => Unit == TradeUnit.Share ? UnitCount : 0;
    public double LotCount => Unit == TradeUnit.Lot ? UnitCount : 0;
    public double ContractMultiplier => TradeParams.ContractMultiplier;
    public double Quantity => UnitCount * ContractMultiplier;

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

    public TakeProfitStopLoss TakeProfitStopLoss { get; } = new();
    public SignalPermissions Signals => TradeParams.Signals;
    internal bool SuppressSignalExport { get; set; }
    private SignalWriter _signalWriter = null!;
    private bool _finalReplay;

    public Action PrepareSignalExport(string directory)
    {
        var writer = _signalWriter;
        if (writer == null || !Lists.IsFinalized || ProcessedBarCount != Data.Bars.Count)
            throw new InvalidOperationException("Sinyal aktarımı için etkin ve tam koşum gerekli.");
        return () => writer.Save(directory);
    }

    internal override void ReleaseRunData()
    {
        _signalWriter = null!;
        base.ReleaseRunData();
    }

    // Yalnızca güncel barın filtre ve otomatik çıkış öncesi strateji kararı.
    private TradeSignals? _rawStrategySignal;
    [System.Text.Json.Serialization.JsonIgnore]
    public TradeSignals RawStrategySignal => _rawStrategySignal ?? TradeSignals.None;
    internal void CaptureRawStrategySignal(TradeSignals signal) => _rawStrategySignal ??= signal;

    public TradeSignals StrategySignal { get; private set; }
    private int _periodMinutes;
    private EntryBlockReason _timeBlock;
    private EntryBlockReason _strategyBlock;
    public DateTime BarCloseTime { get; private set; }
    public DateTime ExecutionTime { get; private set; }
    public bool SessionEnded { get; private set; }
    public EntryBlockReason EntryBlock { get; private set; }
    public TradeSignals AppliedCommand { get; private set; }
    public bool CanOpen => _timeBlock == EntryBlockReason.None && (TradeParams.EnableLong || TradeParams.EnableShort);
    private TradeSignals _pendingSignal;
    private ExitDecision? _pendingExit;
    public TradeSignals LastSignal { get; private set; }
    public int GetSignalCount(TradeSignals signal) => _signalCounts[(int)signal];

    public int CurrentBarIndex { get; private set; } = -1;
    public StockData CurrentBar { get; private set; }
    public int ProcessedBarCount { get; private set; }

    public SingleTrader() : this(GetNextId())
    {
    }

    //Aykut Boorkmark 073 - Kimliği temel Trader kurucusuna ilet.
    public SingleTrader(ReportSettings reports) : this()
    {
        Reports = reports;
    }

    public SingleTrader(long id) : base(id)
    {
    }

    internal DateTime ResetTime { get; private set; }
    internal DateTime RunStart { get; private set; }
    internal DateTime RunEnd { get; private set; }
    public ReportSettings Reports { get; internal set; } = ReportSettings.Default;
    internal Dictionary<string, IReadOnlyList<double>> ReportIndicators { get; } = new();

    public void RegisterReportIndicator(string name, IReadOnlyList<double> values)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (values.Count != Data.Bars.Count)
            throw new ArgumentException("Indicator length must match bar count.", nameof(values));
        if (Reports.SaveBinary || Reports.Files.ContainsKey("Bundle.npz") || Reports.Files.ContainsKey("Bundle.view.json"))
            ReportIndicators[name] = values;
    }

    // Veri bağlantısı Terminate sonunda bırakılır. Rapor aynı koşumun listelerini
    // okuduğundan, yeni Reset/Init öncesinde yazma işlemi tamamlanmalıdır.
    public Action PrepareLogExport(string outputDirectory) => PrepareLogExport(outputDirectory, Reports);

    public Action PrepareLogExport(string outputDirectory, ReportSettings reports)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);
        var data = Data;
        var start = RunStart;
        return () =>
        {
            try
            {
                if (reports.HasReports)
                {
                    if (!AnalysisCompleted || RunStart != start)
                        throw new InvalidOperationException("Rapor için özgün koşum tamamlanmış olmalı.");
                    var run = ReportRun.FromTrader(this, data, reports);
                    new AlgoTrade.Core.Trading.Reports.SingleTraderReport(run, outputDirectory).Save();
                }
            }
            finally
            {
                if (ReferenceEquals(Data, AlgoTrade.Core.Data.LoadedStockData.Empty))
                    ReportIndicators.Clear();
            }
        };
    }

    // Grafik, işlem motorunu yeniden çalıştırmadan farklı rapor seçimleri yapabilir.
    public Action<string, ReportSettings> CreateReportWriter(AlgoTrade.Core.Data.LoadedStockData data)
    {
        if (!AnalysisCompleted || data.Bars.Count != Lists.DataCount)
            throw new InvalidOperationException("Tamamlanmış koşum gerekli.");
        var run = ReportRun.FromTrader(this, data, Reports);
        return (directory, files) =>
            new AlgoTrade.Core.Trading.Reports.SingleTraderReport(run with { Reports = files }, directory).Save();
    }

    public void SaveLogs(string outputDirectory) => PrepareLogExport(outputDirectory)();

    internal Func<double, double, double> PortfolioSize { get; set; } = null!;
    private bool openingProcessed;
    private PositionType positionBeforeOpen;
    internal int ClosedBeforeStep => openingProcessed ? closedBeforeOpen : TradeHistory.Count;
    private int closedBeforeOpen;

    private void ResetRunState()
    {
        openingProcessed = false;
        closedBeforeOpen = 0;
        positionBeforeOpen = PositionType.Flat;
        ReportIndicators.Clear();
        _signalWriter = null!;
        _finalReplay = false;
        ResetTime = DateTime.Now;
        RunStart = RunEnd = default;
        Position.Reset();
        TradeHistory.Reset();
        TakeProfitStopLoss.Reset();
        _rawStrategySignal = null;
        StrategySignal = TradeSignals.None;
        _periodMinutes = 0;
        BarCloseTime = ExecutionTime = default;
        SessionEnded = false;
        EntryBlock = _timeBlock = _strategyBlock = EntryBlockReason.None;
        AppliedCommand = TradeSignals.None;
        _pendingExit = null;
        Statistics = new();
        Performances = new();
        Metrics = new();
        Timings = default;
        AnalysisCompleted = false;
        Array.Clear(_signalCounts);
        _pendingSignal = TradeSignals.None;
        LastSignal = TradeSignals.None;
        CurrentBarIndex = -1;
        CurrentBar = default;
        if (Strategy is StrategyBase strategy)
            strategy.ResetRunContext();
        ProcessedBarCount = 0;
    }

    public override void Reset()
    {
        ResetRunState();
        Lists.Reset(Data.Bars.Count, TradeParams.InitialCapital);
        foreach (var runner in _queries) runner.Reset();
        if (RunMode != TraderRunMode.QueryOnly) Strategy.Reset();
        _logger.WriteDetail($"SingleTrader #{Id} | Reset | Position={Position.Type}");
    }

    //Aykut Boorkmark 091 - Yapılandırılan SingleTrader nesnesini başlat.
    public override void Init()
    {
        long started = Stopwatch.GetTimestamp();
        ResetRunState();

        if (RunMode == TraderRunMode.QueryOnly) Lists.Reset(Data.Bars.Count, TradeParams.InitialCapital);
        foreach (var runner in _queries) runner.ClearSummary();
        if (RunMode != TraderRunMode.StrategyOnly && _queries.Length == 0)
            throw new InvalidOperationException("Sorgu seçilmedi.");
        if (RunMode != TraderRunMode.QueryOnly) InitStrategy();
        else RunStart = DateTime.Now;
        if (RunMode != TraderRunMode.StrategyOnly)
        {
            var indicators = new QueryIndicators(Indicators, Data.Metadata.GetValueOrDefault("GrafikPeriyot", "")) { Data = Data };
            foreach (var runner in _queries) runner.Query.Init(indicators);
        }
        Timings.Init = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
    }

    private void InitStrategy()
    {
        // Doğrulama başarısız olsa da Terminate önceki koşumun listelerini kullanmamalı.
        Lists.Init(Data.Bars.Count, TradeParams.InitialCapital);
        RunStart = DateTime.Now;
        if (!Strategy.IsValidParameterCombination())
            throw new ArgumentException($"{Strategy.GetType().Name} için geçersiz parametre kombinasyonu.");

        if (int.TryParse(Data.Metadata.GetValueOrDefault("GrafikPeriyot"), out int minutes) && minutes is > 0 and < 1440)
            _periodMinutes = minutes;

        //Aykut Boorkmark 092 - Barları stratejiye bir kez bağla.
        Strategy.Init(Data.Bars);
        _finalReplay = Strategy is ReplaySignalStrategy { Final: true };
        if (Reports.ExportSignals && !OptEnabled && !SuppressSignalExport)
            _signalWriter = new SignalWriter(Data, Reports.FullSignals);
        var indicators = Strategy.GetPlotIndicators();
        foreach (var (name, values) in indicators)
            RegisterReportIndicator(name, values);
        Lists.StrategyName = Strategy.GetType().Name;
        Lists.PlotIndicators = indicators;

        // Seri dizileri Run sırasında da doldurulabilir. Yalnızca tanımların sırasını sabitle.
        var plots = Strategy.GetPlotSeries().ToArray();
        var keys = new HashSet<(string Panel, string Name)>();
        foreach (var plot in plots)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(plot.Panel);
            ArgumentException.ThrowIfNullOrWhiteSpace(plot.Name);
            if (!keys.Add((plot.Panel, plot.Name)))
                throw new ArgumentException($"Tekrarlanan grafik serisi: {plot.Panel} / {plot.Name}");
            if (plot.Values == null || plot.Values.Length != Data.Bars.Count)
                throw new ArgumentException($"Grafik serisinin uzunluğu bar sayısıyla eşleşmeli: {plot.Panel} / {plot.Name}");
        }
        Lists.PlotSeries = plots;
        Lists.StrategyParameters = Strategy.GetParameters().ToArray();
        var symbol = Data.Metadata.GetValueOrDefault("GrafikSembol", "N/A");
        var period = Data.Metadata.GetValueOrDefault("GrafikPeriyot", "N/A");
        _logger.WriteDetail($"SingleTrader #{Id} | Init | Strategy={Strategy.GetType().Name} | Symbol={symbol} | Period={period} | Bars={Data.Bars.Count}");
    }

    //Aykut Boorkmark 101 - Aktif barı ve indeksi güncelle.
    public override void Run(int barIndex, bool isFirstBar, bool isLastBar) =>
        RunOneStep(barIndex, isFirstBar, isLastBar);

    public void RunOneStep(int barIndex) =>
        RunOneStep(barIndex, ProcessedBarCount == 0, barIndex == Data.Bars.Count - 1);

    internal void RunOneStep(int barIndex, bool isFirstBar, bool isLastBar, TradeSignals? target = null)
    {
        CurrentBar = Data.Bars[barIndex];
        CurrentBarIndex = barIndex;
        bool trade = RunMode != TraderRunMode.QueryOnly;
        if (trade) RunStrategyStep(barIndex, isFirstBar, isLastBar, target);
        else ProcessedBarCount++;
        if (RunMode != TraderRunMode.StrategyOnly)
        {
            var context = new QueryContext(barIndex, CurrentBar, isFirstBar, isLastBar,
                trade ? StrategySignal : null, trade ? AppliedCommand : null);
            foreach (var runner in _queries) runner.Run(context);
        }
    }

    // Portföyde uzun barın açılış emri, kapanış bilgisi kullanılmadan gerçekleşir.
    internal void OpenPortfolioBar(int barIndex)
    {
        if (openingProcessed || barIndex != ProcessedBarCount || PortfolioSize == null)
            throw new InvalidOperationException("Portföy bar sırası geçersiz.");
        CurrentBarIndex = barIndex;
        CurrentBar = Data.Bars[barIndex];
        closedBeforeOpen = TradeHistory.Count;
        positionBeforeOpen = Position.Type;
        BeginStrategyBar(barIndex == 0);
        openingProcessed = true;
    }

    private void BeginStrategyBar(bool isFirstBar)
    {
        _rawStrategySignal = null;

        if (isFirstBar)
            Lists.OnFirstBar(this);

        PrepareTradeFilter();

        // Bekleyen sinyal bu barı kullanır. HighLow için barın tamamlanmış olması gerekir.
        if (_pendingSignal != TradeSignals.None)
        {
            ProcessSignal(FilterEntry(_pendingSignal, atOpen: true), CurrentBar.Open, _pendingExit);
            _pendingExit = null;
            _pendingSignal = TradeSignals.None;
        }
    }

    private void RunStrategyStep(int barIndex, bool isFirstBar, bool isLastBar, TradeSignals? target)
    {
        var previousPosition = openingProcessed ? positionBeforeOpen : Position.Type;
        if (!openingProcessed)
            BeginStrategyBar(isFirstBar);
        openingProcessed = false;

        ExitDecision? exit = null;
        if (Position.IsOpen)
        {
            Position.UpdatePrice(CurrentBar.Close);
            if (!_finalReplay && TradeParams.ExitManagementMode == ManagementMode.Central)
                exit = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams);
        }

        Lists.UpdateBeforeStrategy(this);
        //Aykut Boorkmark 102 - Aynı indeksle stratejiyi bir kez çalıştır.
        if (isFirstBar)
            _logger.WriteLine($"        Running strategy... {Strategy.GetType().Name} (Trader #{Id})");

        // Önceki emir işlendikten sonra bileşke ve teyit hedeflerini aynı kurallarla çöz.
        bool isTarget = target.HasValue || Strategy is StrategyBase { ReturnsPositionTarget: true };
        var signal = target ?? Strategy.Run(barIndex, isFirstBar, isLastBar);
        StrategySignal = isTarget ? ResolveTarget(signal) : signal;

        if (isLastBar)
            _logger.WriteLine($"        Strategy completed. {Strategy.GetType().Name} (Trader #{Id})");
        // Strateji kararı kabul ederse bar içi fiyatı ve çıkış türünü de koru.
        if (Position.IsOpen)
        {
            if (TradeParams.ExitManagementMode == ManagementMode.Strategy &&
                TakeProfitStopLoss.GetDecision(StrategySignal) is { } strategyExit &&
                strategyExit.SignalBar == barIndex)
                exit = strategyExit;

            // Bar içi çıkıştan sonra oluşmuş olabilecek uçları işleme ekleme.
            if (exit is { Trigger: ExitTriggerMode.HighLow } hit)
                TradeHistory.OpenTrade.Update(barIndex, Math.Max(CurrentBar.Open, hit.ReferencePrice),
                    Math.Min(CurrentBar.Open, hit.ReferencePrice));
            else
                TradeHistory.OpenTrade.Update(barIndex, CurrentBar.High, CurrentBar.Low);
        }

        if (!_finalReplay && Position.IsOpen && !exit.HasValue && (TradeParams.TrailingStop.Enabled || TradeParams.SteppedExit.Enabled))
        {
            double best = TradeParams.ExitTrigger == ExitTriggerMode.Close ? CurrentBar.Close
                : Position.Type == PositionType.Long ? CurrentBar.High : CurrentBar.Low;
            TakeProfitStopLoss.Advance(Position, best, TradeParams);
        }

        LastSignal = exit.HasValue ? exit.Value.Signal : StrategySignal;
        if (!_finalReplay && !exit.HasValue && TradeParams.ExitManagementMode == ManagementMode.Central &&
            (LastSignal is TradeSignals.TakeProfit or TradeSignals.StopLoss ||
             (LastSignal == TradeSignals.Flat && !isTarget && _strategyBlock == EntryBlockReason.None)))
            LastSignal = TradeSignals.None;
        if (!_finalReplay && TradeParams.FilterManagementMode == ManagementMode.Central && LastSignal == TradeSignals.Skip)
            LastSignal = TradeSignals.None;
        if (SessionEnded && !exit.HasValue)
        {
            if (LastSignal is TradeSignals.Buy or TradeSignals.Sell)
                LastSignal = FilterEntry(LastSignal);
            if (Position.IsOpen && LastSignal is not (TradeSignals.TakeProfit or TradeSignals.StopLoss))
                LastSignal = TradeSignals.Flat;
        }
        else if (TradeParams.ExecutionMode == ExecutionMode.CurrentBarClose)
            LastSignal = FilterEntry(LastSignal);

        //Aykut Boorkmark 105 - Sinyali say ve seçilen işlem zamanına göre değerlendir.
        _signalCounts[(int)LastSignal]++;

        if (LastSignal == TradeSignals.Skip && TradeParams.ExecutionMode == ExecutionMode.CurrentBarClose)
            AppliedCommand = TradeSignals.Skip;
        else if (LastSignal != TradeSignals.None && LastSignal != TradeSignals.Skip)
        {
            if (exit is { Trigger: ExitTriggerMode.HighLow } intrabar)
                ProcessSignal(LastSignal, intrabar.ReferencePrice, intrabar);
            else if (SessionEnded || TradeParams.ExecutionMode == ExecutionMode.CurrentBarClose)
            {
                ProcessSignal(LastSignal, CurrentBar.Close, exit, SessionEnded);

                if (Position.IsOpen && Position.EntryBarIndex == barIndex)
                {
                    // Kapanıştan önceki fiyatlar yeni pozisyona ait değildir.
                    Position.UpdatePrice(CurrentBar.Close);
                    TradeHistory.OpenTrade.Update(barIndex, CurrentBar.Close, CurrentBar.Close);
                }
            }
            else if (!isLastBar)
            {
                _pendingSignal = LastSignal;
                _pendingExit = exit;
            }
        }

        Lists.UpdateAfterStrategy(this);
        if (_signalWriter != null)
            _signalWriter.Capture(this);

        ProcessedBarCount++;

        if (LogPositionChanges && exit is { } decision)
            _logger.WriteLine($"SingleTrader #{Id} | Bar={barIndex} | Strategy={StrategySignal} | {decision.Kind} | {decision.Trigger} | {decision.Basis} {decision.Mode}={decision.Value} | Level={decision.Level} | Reference={decision.ReferencePrice}");

        if (LogPositionChanges &&
            (previousPosition != Position.Type || Lists.StopLossList[barIndex] || Lists.TakeProfitList[barIndex]))
            LogPositionChange(previousPosition);

        // Pozisyon değişimlerinden bağımsız olarak koşum sınırlarını da logla.
        if (isFirstBar || isLastBar)
        {
            _logger.WriteDetail($"SingleTrader #{Id} | Run({barIndex}) | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | Close={CurrentBar.Close} | Signal={LastSignal}");
        }

        if (isLastBar)
        {
            long phaseStart = Stopwatch.GetTimestamp();
            Lists.FinalizeLists();
            Timings.FinalizeLists = Stopwatch.GetElapsedTime(phaseStart).TotalMilliseconds;
            _logger.WriteLine($"        FinalizeLists() completed. (Trader #{Id})");
            if (ValidateTrader)
            {
                phaseStart = Stopwatch.GetTimestamp();
                bool valid = TraderValidator.Validate(this);
                Timings.Validation = Stopwatch.GetElapsedTime(phaseStart).TotalMilliseconds;
                _logger.WriteLine($"        TraderValidator.Validate() {(valid ? "passed" : "failed")}. (Trader #{Id})");
            }
            _logger.WriteDetail($"SingleTrader #{Id} | FinalizeLists | GrossReturn={Lists.CumulativeReturnPercent:F2}% | MaxDrawdown={Lists.MaxDrawdownPercent:F2}%");
        }
    }

    private TradeSignals ResolveTarget(TradeSignals target)
    {
        // Açılışta gerçekleşen koruyucu çıkıştan sonra aynı barda tekrar girme.
        TradeSignals command = TradeSignals.None;
        if (AppliedCommand is not (TradeSignals.TakeProfit or TradeSignals.StopLoss))
        {
            command = target switch
            {
                TradeSignals.Buy when Position.Type != PositionType.Long =>
                    Signals.BuyEnabled ? TradeSignals.Buy : Position.IsOpen ? TradeSignals.Flat : TradeSignals.None,
                TradeSignals.Sell when Position.Type != PositionType.Short =>
                    Signals.SellEnabled ? TradeSignals.Sell : Position.IsOpen ? TradeSignals.Flat : TradeSignals.None,
                TradeSignals.Flat when Position.IsOpen => TradeSignals.Flat,
                _ => TradeSignals.None
            };
        }
        return command;
    }

    private void LogPositionChange(PositionType previous)
    {
        int i = CurrentBarIndex;
        int signalBar = TradeParams.ExecutionMode == ExecutionMode.NextBarOpen ? i - 1 : i;
        if (!Position.IsOpen && TradeHistory[^1].AtSessionClose)
            signalBar = i;
        else if (!Position.IsOpen && TradeHistory[^1].AutomaticExit is { } exit)
            signalBar = exit.SignalBar;
        if (TradeParams.ExecutionMode == ExecutionMode.NextBarOpen &&
            !Position.IsOpen && TradeHistory[^1].EntryBarIndex == i)
        {
            var opened = TradeHistory[^1];
            _logger.WriteLine($"SingleTrader #{Id} | Bar={i} | Open #{opened.TradeId} | {previous} -> {opened.Direction} | Entry={opened.EntryPrice}");
            previous = opened.Direction;
        }
        var signal = AppliedCommand;
        var trade = Position.IsOpen ? TradeHistory.OpenTrade : TradeHistory[^1];

        _logger.WriteLine($"SingleTrader #{Id} | BarIndex={i} | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | SignalBar={signalBar} | Signal={signal} | {previous} -> {Position.Type}");
        _logger.WriteLine($"  ExecutionPrice={Lists.ExecutionPriceList[i]} | Unit={trade.Unit} | UnitCount={trade.UnitCount} | Multiplier={trade.ContractMultiplier} | Commission={Lists.CommissionAmountList[i]} | TotalCommission={Lists.TotalCommissionAmountList[i]}");
        _logger.WriteLine($"  RealizedPnL={Lists.GrossRealizedProfitAmountList[i]} | PnL={Lists.GrossUnrealizedProfitAmountList[i]} | GrossReturn={Lists.GrossReturnAmountList[i]} | NetReturn={Lists.NetReturnAmountList[i]}");
        _logger.WriteLine($"  GrossBalance={Lists.GrossBalanceAmountList[i]} | NetBalance={Lists.NetBalanceAmountList[i]} | GrossEquity={Lists.GrossEquityAmountList[i]} | NetEquity={Lists.NetEquityAmountList[i]}");

        for (int j = TradeHistory.Count - 1; j >= 0 && TradeHistory[j].ExitBarIndex == i; j--)
        {
            var closed = TradeHistory[j];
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

    public void ReportStrategyBlock(EntryBlockReason reason)
    {
        _strategyBlock = reason;
        // Açılışta gerçekleşmiş veya reddedilmiş emrin kaydını koru.
        if (EntryBlock == EntryBlockReason.None && AppliedCommand == TradeSignals.None)
            EntryBlock = reason;
    }

    private void PrepareTradeFilter()
    {
        EntryBlock = _strategyBlock = EntryBlockReason.None;
        AppliedCommand = TradeSignals.None;
        var open = CurrentBar.DateTime;
        BarCloseTime = open.AddMinutes(_periodMinutes);
        ExecutionTime = TradeParams.ExecutionMode == ExecutionMode.NextBarOpen ? open : BarCloseTime;
        var filter = TradeParams.TradeFilter;
        bool central = TradeParams.FilterManagementMode == ManagementMode.Central;
        SessionEnded = !_finalReplay && (central
            ? filter.IsSessionEnd(open, BarCloseTime)
            : Strategy is StrategyBase strategy && strategy.ShouldCloseSession(open, BarCloseTime));
        _timeBlock = SessionEnded ? EntryBlockReason.EndOfSession
            : central && !_finalReplay ? filter.CheckTime(ExecutionTime) : EntryBlockReason.None;
    }

    // Filtre sadece giriş bacağını etkiler. Ters sinyal mevcut pozisyonu kapatabilir.
    private TradeSignals FilterEntry(TradeSignals signal, bool atOpen = false)
    {
        var result = signal;
        if (signal is TradeSignals.Buy or TradeSignals.Sell)
        {
            bool buy = signal == TradeSignals.Buy;
            var direction = buy ? PositionType.Long : PositionType.Short;
            if (SessionEnded || direction != Position.Type)
            {
                var reason = _timeBlock;
                if (reason == EntryBlockReason.None)
                {
                    if (buy && !TradeParams.EnableLong)
                        reason = EntryBlockReason.LongDisabled;
                    else if (!buy && !TradeParams.EnableShort)
                        reason = EntryBlockReason.ShortDisabled;
                    else if (!_finalReplay && TradeParams.FilterManagementMode == ManagementMode.Strategy &&
                        Strategy is StrategyBase strategy && !strategy.AllowEntry(direction, ExecutionTime))
                        reason = EntryBlockReason.Strategy;
                }

                if (reason != EntryBlockReason.None)
                {
                    EntryBlock = reason;
                    result = Position.IsOpen && ((!atOpen && SessionEnded) || direction != Position.Type)
                        ? TradeSignals.Flat : TradeSignals.Skip;
                    _logger.LogRawInstance($"SingleTrader #{Id} | Entry blocked | Bar={CurrentBarIndex} | Time={ExecutionTime:yyyy.MM.dd HH:mm:ss} | Signal={signal} | Reason={reason} | Result={result}", LogSinks.Log | LogSinks.Debug);
                }
            }
        }
        return result;
    }

    private void ProcessSignal(TradeSignals signal, double referencePrice, ExitDecision? exit, bool sessionClose = false)
    {
        AppliedCommand = signal;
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
            {
                TradeHistory[^1].SetTransition(Position.Type);
                TradeHistory[^1].AutomaticExit = exit;
                TradeHistory[^1].AtSessionClose = sessionClose;
                TakeProfitStopLoss.Reset();
            }

            if (Position.IsOpen)
            {
                TradeHistory.Open(Position, CurrentBar.DateTime);
                TakeProfitStopLoss.Open(Position, TradeParams);
            }
        }
    }

    private void Buy(double price) => Enter(PositionType.Long, TradeSignals.Buy, price);
    private void Sell(double price) => Enter(PositionType.Short, TradeSignals.Sell, price);

    private void Enter(PositionType direction, TradeSignals signal, double price)
    {
        bool reverse = Position.IsOpen && Position.Type != direction;
        if (reverse)
            Flat(price, signal);

        if (!Position.IsOpen)
        {
            double count = TradeParams.PositionSizing.Resolve(TradeParams, price, TradeHistory.ClosedNetProfit);
            if (PortfolioSize != null) count = PortfolioSize(price, count);
            if (count > 0)
                Position.Open(direction, TradeParams, price, CurrentBarIndex, count);
            else
            {
                EntryBlock = EntryBlockReason.InsufficientBudget;
                AppliedCommand = reverse ? TradeSignals.Flat : TradeSignals.Skip;
            }
        }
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
            double grossProfit = Position.Close(price, CurrentBarIndex, TradeParams.CalculateCommission(Position.UnitCount, price));
            TradeHistory.Close(CurrentBarIndex, CurrentBar.DateTime, price, exitSignal, grossProfit, Position.ExitCommission);
        }
    }

    private void CalculateStatistics()
    {
        Statistics = new Statistics(TradeHistory);
        LogSummary("All", Statistics.All);
        LogSummary("Long", Statistics.Long);
        LogSummary("Short", Statistics.Short);

        void LogSummary(string side, TradeSummary summary)
        {
            LogResults(side, "Gross", summary.Gross);
            LogResults(side, "Net", summary.Net);
        }

        void LogResults(string side, string basis, ProfitSummary results)
        {
            _logger.WriteDetail($"SingleTrader #{Id} | {side} {basis} | Closed={results.TotalTrades} | Wins={results.Winners} | Losses={results.Losers} | Breakeven={results.Breakeven} | Profit={results.WinningProfit:F2} | Loss={results.LosingLoss:F2} | Total={results.Total:F2} | WinRatePct={Value(results.WinRate)} | ProfitFactor={Value(results.ProfitFactor)}");
        }
    }

    private static string Value(double? value) => value.HasValue ? value.Value.ToString("F2") : "N/A";

    private void CalculatePerformances()
    {
        Performances = new Performances(this);
        _logger.WriteDetail($"SingleTrader #{Id} | Performances | Rows={Performances.Rows.Count} | Open={Position.IsOpen} | Days={Performances.Daily.Count} | Months={Performances.Monthly.Count}");
    }

    private void CalculateMetrics()
    {
        Metrics = new Metrics(this);
        var trades = Metrics.Trades;
        LogMetrics("Gross", trades.Gross);
        LogMetrics("Net", trades.Net);

        void LogMetrics(string basis, ProfitSummary results)
        {
            _logger.WriteDetail($"SingleTrader #{Id} | Metrics {basis} | Expectancy={Value(results.Expectancy)} | SQN={Value(results.Sqn)} | AvgWin={Value(results.AverageWin)} | AvgLoss={Value(results.AverageLoss)} | Payoff={Value(results.PayoffRatio)} | MaxWins={results.MaximumWinningStreak} | MaxLosses={results.MaximumLosingStreak}");
        }

        _logger.WriteDetail($"SingleTrader #{Id} | AvgDuration={trades.AverageTradeDuration:c} | MaxDuration={trades.MaximumTradeDuration:c} | MAE={trades.MaePercent:F2}% | MFE={trades.MfePercent:F2}%");
        _logger.WriteDetail($"SingleTrader #{Id} | Initial={Metrics.InitialCapital:F2} | NetEquity={Metrics.FinalCapital:F2} | NetProfit={Metrics.NetProfit:F2} | Commission={Metrics.TotalCommission:F2} | Slippage={Metrics.TotalSlippage:F2}");
        _logger.WriteDetail($"SingleTrader #{Id} | Return={Metrics.TotalReturnPercent:F2}% | BuyHoldPct={Value(Metrics.BuyAndHoldReturnPercent)} | Exposure={Metrics.MarketExposurePercent:F2}% | CAGR_Pct={Value(Metrics.CagrPercent)}");
        string recovery = Metrics.RecoveryTime is TimeSpan time ? time.ToString("c") : "N/A";
        _logger.WriteDetail($"SingleTrader #{Id} | NetMaxDD={Metrics.MaximumDrawdown:F2} ({Metrics.MaximumDrawdownPercent:F2}%) | RecoveryTime={recovery} | RecoveryFactor={Value(Metrics.RecoveryFactor)} | Ulcer={Metrics.UlcerIndex:F2}");
        _logger.WriteDetail($"SingleTrader #{Id} | Sharpe={Value(Metrics.SharpeRatio)} | Sortino={Value(Metrics.SortinoRatio)} | Calmar={Value(Metrics.CalmarRatio)}");
    }

    //Aykut Boorkmark 111 - Önce stratejiyi sonlandır.
    public override void Terminate()
    {
        try
        {
            if (RunMode != TraderRunMode.QueryOnly) TerminateStrategy();
            else RunEnd = DateTime.Now;
        }
        finally
        {
            if (RunMode != TraderRunMode.StrategyOnly)
                foreach (var runner in _queries) runner.Query.Terminate();
        }
    }

    private void TerminateStrategy()
    {
        _pendingSignal = TradeSignals.None;
        _pendingExit = null;
        if (Lists.IsFinalized && !AnalysisCompleted && Lists.BarCount > 0)
        {
            int i = Lists.LastBarIndex;
            string side = Position.Type switch
            {
                PositionType.Long => "A", PositionType.Short => "S", _ => "F"
            };
            int bars = Position.IsOpen ? TradeHistory.OpenTrade.BarsInPosition : 0;
            _logger.WriteSection($"Screening summary - SingleTrader #{Id}");
            _logger.WriteLine($"        Direction        : {side}");
            _logger.WriteLine($"        Bars in Position : {bars}");
            _logger.WriteLine($"        Open Profit      : {Lists.GrossUnrealizedProfitAmountList[i]:F2}");
            _logger.WriteLine($"        Open Profit %    : {Lists.GrossUnrealizedProfitPercentList[i]:F2}");
            _logger.WriteSection($"Finalizing SingleTrader #{Id}...");
        }
        Strategy.Terminate();
        _logger.WriteLine($"        Strategy.Terminate() completed. (Trader #{Id})");

        // Terminate iptal veya hata sonrasında da çağrılabilir.
        if (Lists.IsFinalized && !AnalysisCompleted)
        {
            _logger.WriteSection("        Calculating statistics...");
            long phaseStart = Stopwatch.GetTimestamp();
            CalculateStatistics();
            Timings.Statistics = Stopwatch.GetElapsedTime(phaseStart).TotalMilliseconds;
            _logger.WriteLine("        CalculateStatistics() completed.");

            _logger.WriteSection("        Calculating performances...");
            phaseStart = Stopwatch.GetTimestamp();
            CalculatePerformances();
            Timings.Performances = Stopwatch.GetElapsedTime(phaseStart).TotalMilliseconds;
            _logger.WriteLine("        CalculatePerformances() completed.");

            _logger.WriteSection("        Calculating metrics...");
            phaseStart = Stopwatch.GetTimestamp();
            CalculateMetrics();
            Timings.Metrics = Stopwatch.GetElapsedTime(phaseStart).TotalMilliseconds;
            _logger.WriteLine("        CalculateMetrics() completed.");
            RunEnd = DateTime.Now;
            AnalysisCompleted = true;
        }

        //Aykut Boorkmark 113 - Trader sinyal sayılarını ve işlenen bar sayısını yaz.
        var counts = Enum.GetValues<TradeSignals>().Select(signal => $"{signal}={GetSignalCount(signal)}");
        _logger.WriteDetail($"SingleTrader #{Id} | Signals | {string.Join(" | ", counts)}");
        _logger.WriteDetail($"SingleTrader #{Id} | Terminate | Processed={ProcessedBarCount} | LastBar={CurrentBarIndex} | ClosedTrades={TradeHistory.Count} | Position={Position.Type} | RealizedGross={Position.RealizedProfit} | UnrealizedGross={Position.UnrealizedProfit}");
    }
}
