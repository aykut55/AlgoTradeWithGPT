using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Logging;

public sealed class SimpleStrategy : StrategyBase
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private double[] _fastEma = Array.Empty<double>();
    private double[] _slowEma = Array.Empty<double>();
    private int _firstSignalBarIndex;

    public override void Reset()
    {
        _fastEma = Array.Empty<double>();
        _slowEma = Array.Empty<double>();
        _firstSignalBarIndex = 0;
        _logger.WriteDetail("SimpleStrategy | Reset");
    }

    //Aykut Boorkmark 093 - Kapanışlardan hızlı ve yavaş EMA serilerini bir kez hesapla.
    public override void Init(IReadOnlyList<StockData> bars)
    {
        int fastPeriod = GetArgument("FastEmaPeriod", 20);
        int slowPeriod = GetArgument("SlowEmaPeriod", 50);
        _firstSignalBarIndex = GetArgument("FirstSignalBarIndex", 0);
        if (fastPeriod <= 0 || slowPeriod <= 0 || _firstSignalBarIndex < 0)
            throw new ArgumentException("SimpleStrategy requires positive EMA periods and a non-negative FirstSignalBarIndex.");

        _fastEma = Indicators.MA.EMA(Closes, fastPeriod);
        _slowEma = Indicators.MA.EMA(Closes, slowPeriod);
        Trader.RegisterReportIndicator($"EMA({fastPeriod})", _fastEma);
        Trader.RegisterReportIndicator($"EMA({slowPeriod})", _slowEma);
        _logger.WriteDetail($"SimpleStrategy | Init | Trader=#{Trader.Id} | Bars={bars.Count} | Fast=EMA({fastPeriod}) | Slow=EMA({slowPeriod}) | FirstSignalBarIndex={_firstSignalBarIndex}");
    }

    // Strategy modunda filtreleri burada özelleştirebiliriz.
    public override bool AllowEntry(PositionType direction, DateTime executionTime) =>
        TradeFilter.CheckTime(executionTime) == EntryBlockReason.None;

    public override bool ShouldCloseSession(DateTime barOpen, DateTime barClose) =>
        TradeFilter.IsSessionEnd(barOpen, barClose);

    //Aykut Boorkmark 103 - Önceki ve güncel barda EMA kesişimini kontrol et.
    public override TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
        TradeSignals signal = TradeSignals.None;
        ExitDecision? exit = null;
        if (IsExitManagedByStrategy && Position.IsOpen)
            exit = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams);

        if (exit.HasValue)
            signal = exit.Value.Signal;
        else if (IsExitManagedByStrategy && FlatCondition(barIndex))
            signal = FlatOl();
        else if (IsFilterManagedByStrategy && SkipCondition(barIndex))
            signal = PasGec();
        else if (BuyCondition(barIndex))
            signal = Al();
        else if (SellCondition(barIndex))
            signal = Sat();

        //Aykut Boorkmark 104 - Sinyali SingleTrader.Run metoduna döndür.
        return signal;
    }

    // Örnek çıkış: fiyat iki EMA arasına döndüğünde açık pozisyonu kapat.
    private bool FlatCondition(int i) =>
        Trader.Position.IsOpen &&
        Trader.CurrentBar.Close > Math.Min(_fastEma[i], _slowEma[i]) &&
        Trader.CurrentBar.Close < Math.Max(_fastEma[i], _slowEma[i]);

    // EMA kesişimini değerlendirecek kadar veri yoksa bu barı pas geç.
    private bool SkipCondition(int i) =>
        i == 0 || i < _firstSignalBarIndex ||
        !double.IsFinite(_fastEma[i - 1]) || !double.IsFinite(_slowEma[i - 1]) ||
        !double.IsFinite(_fastEma[i]) || !double.IsFinite(_slowEma[i]);

    private bool BuyCondition(int i) =>
        i > 0 && i >= _firstSignalBarIndex &&
        _fastEma[i - 1] <= _slowEma[i - 1] && _fastEma[i] > _slowEma[i];

    private bool SellCondition(int i) =>
        i > 0 && i >= _firstSignalBarIndex &&
        _fastEma[i - 1] >= _slowEma[i - 1] && _fastEma[i] < _slowEma[i];

    //Aykut Boorkmark 112 - EMA dizilerinin referanslarını bırak.
    public override void Terminate()
    {
        _fastEma = Array.Empty<double>();
        _slowEma = Array.Empty<double>();
        _logger.WriteDetail("SimpleStrategy | Terminate");
    }
}

//Aykut Boorkmark 088 - Script yeni SimpleStrategy nesnesini döndürür.
return new SimpleStrategy();
