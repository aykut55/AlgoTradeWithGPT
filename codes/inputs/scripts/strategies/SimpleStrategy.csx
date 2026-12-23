using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Indicators;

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
        _logger.WriteLine("SimpleStrategy | Reset");
    }

    //Aykut Boorkmark 093 - Kapanışlardan hızlı ve yavaş EMA serilerini bir kez hesapla.
    public override void Init(IReadOnlyList<StockData> bars)
    {
        int fastPeriod = GetArgument("FastEmaPeriod", 20);
        int slowPeriod = GetArgument("SlowEmaPeriod", 50);
        _firstSignalBarIndex = GetArgument("FirstSignalBarIndex", 0);
        if (fastPeriod <= 0 || slowPeriod <= 0 || _firstSignalBarIndex < 0)
            throw new ArgumentException("SimpleStrategy requires positive EMA periods and a non-negative FirstSignalBarIndex.");

        var closes = new double[bars.Count];
        for (int i = 0; i < bars.Count; i++)
            closes[i] = bars[i].Close;

        _logger.WriteLine("Creating indicators...");
        using var manager = new IndicatorManager();
        _fastEma = manager.MA.EMA(closes, fastPeriod);
        _slowEma = manager.MA.EMA(closes, slowPeriod);
        Trader.RegisterReportIndicator($"EMA({fastPeriod})", _fastEma);
        Trader.RegisterReportIndicator($"EMA({slowPeriod})", _slowEma);
        _logger.WriteLine($"SimpleStrategy | Init | Trader=#{Trader.Id} | Bars={bars.Count} | Fast=EMA({fastPeriod}) | Slow=EMA({slowPeriod}) | FirstSignalBarIndex={_firstSignalBarIndex}");
    }

    //Aykut Boorkmark 103 - Önceki ve güncel barda EMA kesişimini kontrol et.
    public override TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
        // Bu indeksten önceki kesişimler sinyal üretmez.
        TradeSignals signal = TradeSignals.None;

        if (barIndex >= _firstSignalBarIndex && barIndex > 0)
        {
            double previousFast = _fastEma[barIndex - 1];
            double previousSlow = _slowEma[barIndex - 1];
            double fast = _fastEma[barIndex];
            double slow = _slowEma[barIndex];

            if (previousFast <= previousSlow && fast > slow)
                signal = TradeSignals.Buy;
            else if (previousFast >= previousSlow && fast < slow)
                signal = TradeSignals.Sell;
        }

        if (isFirstBar || isLastBar || signal != TradeSignals.None)
        {
            //_logger.WriteLine($"SimpleStrategy | Run({barIndex}) | FastEMA={_fastEma[barIndex]:F4} | SlowEMA={_slowEma[barIndex]:F4} | Signal={signal}");
        }

        //Aykut Boorkmark 104 - Sinyali SingleTrader.Run metoduna döndür.
        return signal;
    }

    //Aykut Boorkmark 112 - EMA dizilerinin referanslarını bırak.
    public override void Terminate()
    {
        _fastEma = Array.Empty<double>();
        _slowEma = Array.Empty<double>();
        _logger.WriteLine("SimpleStrategy | Terminate");
    }
}

//Aykut Boorkmark 088 - Script yeni SimpleStrategy nesnesini döndürür.
return new SimpleStrategy();
