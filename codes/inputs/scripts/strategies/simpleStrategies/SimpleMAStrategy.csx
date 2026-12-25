using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleMAStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple MA Crossover";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int fastPeriod;
    private int slowPeriod;
    private MAMethod fastMaMethod;
    private MAMethod slowMaMethod;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] fastMA = Array.Empty<double>();
    private double[] slowMA = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        fastMA = Array.Empty<double>();
        slowMA = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        fastPeriod = FastPeriod;
        slowPeriod = SlowPeriod;
        fastMaMethod = FastMaMethod;
        slowMaMethod = SlowMaMethod;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = Math.Max(fastPeriod, slowPeriod);

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        fastMA = Indicators.MA.Calculate(source, fastMaMethod, fastPeriod);
        slowMA = Indicators.MA.Calculate(source, slowMaMethod, slowPeriod);
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(fastMA), fastMA),
            (nameof(slowMA), slowMA));
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        TradeSignals result = TradeSignals.None;
        if (barIndex >= firstReadyBar)
            result = EvaluateSignals(barIndex);
        return result;
    }

    protected override void OnTerminate() => OnReset();

    #endregion

    #region Filters

    // Gün, saat ve seans filtreleri StrategyBase üzerinden uygulanır.

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        var signals = Trader.Signals;
        bool buy = false, sell = false;
        double currentPrice  = source[barIndex];
        double prevPrice     = source[barIndex - 1];
        double currentFastMA = fastMA[barIndex];
        double prevFastMA    = fastMA[barIndex - 1];
        double currentSlowMA = slowMA[barIndex];
        double prevSlowMA    = slowMA[barIndex - 1];

        if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (buyModeIndex == 0)
            {
                // 0: Fast/Slow MA kesişimi
                buy = CrossAbove(barIndex, fastMA, slowMA);
            }
            else if (buyModeIndex == 1)
            {
                // 1: Fiyat-FastMA kesişimi
                buy = CrossAbove(barIndex, source, fastMA);
            }
            else if (buyModeIndex == 2)
            {
                // 2: SlowMA eğim dönüşü
                if (barIndex >= 2)
                {
                    double slopeNow  = slowMA[barIndex] - slowMA[barIndex - 1];
                    double slopePrev = slowMA[barIndex - 1] - slowMA[barIndex - 2];
                    if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                }
            }
            else if (buyModeIndex == 3)
            {
                // 3: Fast/Slow MA konumu
                buy = fastMA[barIndex] > slowMA[barIndex];
            }
            else if (buyModeIndex == 4)
            {
                // 4: Bant ve uzaklık filtresi
                if (currentSlowMA != 0.0)
                {
                    double distanceRatio = (currentFastMA - currentSlowMA) / currentSlowMA;
                    if (distanceRatio > bandThreshold) buy = true;
                }
            }
            else if (buyModeIndex == 5)
            {
                // 5: Kırılım ve yeniden sınama
                double barLow = CurrentBar.Low;
                for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                {
                    if (!buy && CrossAbove(k, fastMA, slowMA)
                        && barLow <= currentSlowMA
                        && currentPrice > currentSlowMA)
                    {
                        buy = true;
                    }
                }
            }
            else if (buyModeIndex == 6)
            {
                // 6: Kesişim sonrası onay
                if (barIndex >= confirmBars + 1)
                {
                    int crossBar = barIndex - confirmBars;
                    bool stayedAbove = CrossAbove(crossBar, fastMA, slowMA);
                    for (int k = crossBar + 1; k <= barIndex; k++)
                    {
                        stayedAbove &= fastMA[k] > slowMA[k];
                    }
                    if (stayedAbove) buy = true;
                }
            }
            else if (buyModeIndex == 7)
            {
                // 7: FastMA eğimi + Fast/Slow konumu
                if (barIndex >= slopeLookback)
                {
                    bool fastMARising = fastMA[barIndex] > fastMA[barIndex - slopeLookback];
                    if ((fastMA[barIndex] > slowMA[barIndex]) && fastMARising) buy = true;
                }
            }
        }

        if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (sellModeIndex == 0)
            {
                // 0: Fast/Slow MA kesişimi
                sell = CrossBelow(barIndex, fastMA, slowMA);
            }
            else if (sellModeIndex == 1)
            {
                // 1: Fiyat-FastMA kesişimi
                sell = CrossBelow(barIndex, source, fastMA);
            }
            else if (sellModeIndex == 2)
            {
                // 2: SlowMA eğim dönüşü
                if (barIndex >= 2)
                {
                    double slopeNow  = slowMA[barIndex] - slowMA[barIndex - 1];
                    double slopePrev = slowMA[barIndex - 1] - slowMA[barIndex - 2];
                    if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                }
            }
            else if (sellModeIndex == 3)
            {
                // 3: Fast/Slow MA konumu
                sell = fastMA[barIndex] < slowMA[barIndex];
            }
            else if (sellModeIndex == 4)
            {
                // 4: Bant ve uzaklık filtresi
                if (currentSlowMA != 0.0)
                {
                    double distanceRatio = (currentFastMA - currentSlowMA) / currentSlowMA;
                    if (distanceRatio < -bandThreshold) sell = true;
                }
            }
            else if (sellModeIndex == 5)
            {
                // 5: Kırılım ve yeniden sınama
                double barHigh = CurrentBar.High;
                for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                {
                    if (!sell && CrossBelow(k, fastMA, slowMA)
                        && barHigh >= currentSlowMA
                        && currentPrice < currentSlowMA)
                    {
                        sell = true;
                    }
                }
            }
            else if (sellModeIndex == 6)
            {
                // 6: Kesişim sonrası onay
                if (barIndex >= confirmBars + 1)
                {
                    int crossBar = barIndex - confirmBars;
                    bool stayedBelow = CrossBelow(crossBar, fastMA, slowMA);
                    for (int k = crossBar + 1; k <= barIndex; k++)
                    {
                        stayedBelow &= fastMA[k] < slowMA[k];
                    }
                    if (stayedBelow) sell = true;
                }
            }
            else if (sellModeIndex == 7)
            {
                // 7: FastMA eğimi + Fast/Slow konumu
                if (barIndex >= slopeLookback)
                {
                    bool fastMAFalling = fastMA[barIndex] < fastMA[barIndex - slopeLookback];
                    if ((fastMA[barIndex] < slowMA[barIndex]) && fastMAFalling) sell = true;
                }
            }
        }
        return ResolveSignals(barIndex, buy, sell);
    }

    #endregion

    #region Parameters

    public int FastPeriod => GetArgument("FastPeriod", 10);
    public int SlowPeriod => GetArgument("SlowPeriod", 20);
    public MAMethod FastMaMethod => ReadEnum("FastMaMethod", MAMethod.SIMPLE);
    public MAMethod SlowMaMethod => ReadEnum("SlowMaMethod", MAMethod.SIMPLE);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("FastPeriod", "Hızlı periyot", FastPeriod, 1, 1000000),
        new("SlowPeriod", "Yavaş periyot", SlowPeriod, 1, 1000000),
        new("FastMaMethod", "Hızlı ortalama türü", FastMaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
        new("SlowMaMethod", "Yavaş ortalama türü", SlowMaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        FastPeriod >= 1 && FastPeriod <= 1000000 &&
        SlowPeriod >= 1 && SlowPeriod <= 1000000 &&
        Enum.IsDefined(FastMaMethod) &&
        Enum.IsDefined(SlowMaMethod) &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        FastPeriod < SlowPeriod;

    #endregion

    #region Indicators & Plots

    public double[] GetFastMA() => fastMA;

    public double[] GetSlowMA() => slowMA;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (fastMA.Length > 0)
            indicators[$"Fast MA ({fastPeriod})"] = fastMA;
        if (slowMA.Length > 0)
            indicators[$"Slow MA ({slowPeriod})"] = slowMA;
        return indicators;
    }

    #endregion
}

return new SimpleMAStrategy();
