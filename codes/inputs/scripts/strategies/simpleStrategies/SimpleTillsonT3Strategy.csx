using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleTillsonT3Strategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Tillson T3 Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] t3 = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        t3 = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period * 6 + 1;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        t3 = Indicators.MA.T3(source, period);
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(t3), t3));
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
        double currentPrice = source[barIndex];
        double currentT3 = t3[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentT3)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Fiyat-T3 kırılımı
                    buy = CrossAbove(barIndex, source, t3);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Eğim-teyitli kırılım
                    if (barIndex >= 1)
                    {
                        bool t3Rising = t3[barIndex] > t3[barIndex - 1];
                        if (CrossAbove(barIndex, source, t3) && t3Rising) buy = true;
                    }
                }
                else if (buyModeIndex == 2)
                {
                    // 2: T3 eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = t3[barIndex]     - t3[barIndex - 1];
                        double slopePrev = t3[barIndex - 1] - t3[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: T3 konumu
                    buy = source[barIndex] > t3[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentT3 != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentT3) / currentT3;
                        if (distanceRatio > bandThreshold) buy = true;
                    }
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barLow = CurrentBar.Low;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, source, t3)
                            && barLow <= currentT3
                            && currentPrice > currentT3)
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
                        bool stayedAbove = CrossAbove(crossBar, source, t3);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= source[m] > t3[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Fiyat eğimi + T3 konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceRising = source[barIndex] > source[barIndex - slopeLookback];
                        if ((source[barIndex] > t3[barIndex]) && priceRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Fiyat-T3 kırılımı
                    sell = CrossBelow(barIndex, source, t3);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Eğim-teyitli kırılım
                    if (barIndex >= 1)
                    {
                        bool t3Falling = t3[barIndex] < t3[barIndex - 1];
                        if (CrossBelow(barIndex, source, t3) && t3Falling) sell = true;
                    }
                }
                else if (sellModeIndex == 2)
                {
                    // 2: T3 eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = t3[barIndex]     - t3[barIndex - 1];
                        double slopePrev = t3[barIndex - 1] - t3[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: T3 konumu
                    sell = source[barIndex] < t3[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentT3 != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentT3) / currentT3;
                        if (distanceRatio < -bandThreshold) sell = true;
                    }
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barHigh = CurrentBar.High;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, source, t3)
                            && barHigh >= currentT3
                            && currentPrice < currentT3)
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
                        bool stayedBelow = CrossBelow(crossBar, source, t3);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= source[m] < t3[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Fiyat eğimi + T3 konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceFalling = source[barIndex] < source[barIndex - slopeLookback];
                        if ((source[barIndex] < t3[barIndex]) && priceFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 5);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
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
        Period >= 1 && Period <= 1000000 &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetT3() => t3;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (t3.Length > 0) indicators["T3"] = t3;
        return indicators;
    }

    #endregion
}

return new SimpleTillsonT3Strategy();
