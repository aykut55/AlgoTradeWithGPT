using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Indicators;

public sealed class SimpleStrategy : StrategyBase
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private double[] _fastEma = Array.Empty<double>();
    private double[] _slowEma = Array.Empty<double>();

    public override void Reset()
    {
        _fastEma = Array.Empty<double>();
        _slowEma = Array.Empty<double>();
        _logger.WriteLine("SimpleStrategy | Reset");
    }

    //Aykut Boorkmark 093 - Kapanışlardan EMA(20) ve EMA(50) serilerini bir kez hesapla.
    public override void Init(IReadOnlyList<StockData> bars)
    {
        var closes = new double[bars.Count];
        for (int i = 0; i < bars.Count; i++)
            closes[i] = bars[i].Close;

        using var manager = new IndicatorManager();
        _fastEma = manager.MA.EMA(closes, 20);
        _slowEma = manager.MA.EMA(closes, 50);
        _logger.WriteLine($"SimpleStrategy | Init | Trader=#{Trader.Id} | Bars={bars.Count} | Fast=EMA(20) | Slow=EMA(50)");
    }

    //Aykut Boorkmark 103 - Önceki ve güncel barda EMA kesişimini kontrol et.
    public override TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
        // Bu indeksten önceki kesişimler sinyal üretmez.
        const int firstSignalBarIndex = 565800;
        TradeSignals signal = TradeSignals.None;

        if (barIndex >= firstSignalBarIndex && barIndex > 0)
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
            //_logger.WriteLine($"SimpleStrategy | Run({barIndex}) | EMA(20)={_fastEma[barIndex]:F4} | EMA(50)={_slowEma[barIndex]:F4} | Signal={signal}");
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
