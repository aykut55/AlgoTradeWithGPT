using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleADXStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple ADX Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double adxThreshold;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] adx = Array.Empty<double>();
    private double[] plusDI = Array.Empty<double>();
    private double[] minusDI = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        adx = Array.Empty<double>();
        plusDI = Array.Empty<double>();
        minusDI = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        adxThreshold = AdxThreshold;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period * 2 + 1;

        var adxResult = Indicators.Trend.ADXWithDI(period);
        adx     = adxResult.ADX;
        plusDI  = adxResult.PlusDI;
        minusDI = adxResult.MinusDI;
        CheckSeries(barCount,
            (nameof(adx), adx),
            (nameof(plusDI), plusDI),
            (nameof(minusDI), minusDI));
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
        double currentADX = adx[barIndex];
        double currentPlusDI = plusDI[barIndex];
        double currentMinusDI = minusDI[barIndex];

        bool strongTrend = currentADX > adxThreshold;
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentADX) || double.IsNaN(currentPlusDI) || double.IsNaN(currentMinusDI)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: +DI/-DI kesişimi + ADX eşik filtresi
                    if (CrossAbove(barIndex, plusDI, minusDI) && strongTrend) buy = true;
                }
                else if (buyModeIndex == 1)
                {
                    // 1: +DI/-DI konumu
                    buy = plusDI[barIndex] > minusDI[barIndex];
                }
                else if (buyModeIndex == 2)
                {
                    // 2: ADX eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = adx[barIndex]     - adx[barIndex - 1];
                        double slopePrev = adx[barIndex - 1] - adx[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0 && currentPlusDI > currentMinusDI) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: ADX-DI kombine konumu
                    if (strongTrend && currentPlusDI > currentMinusDI) buy = true;
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double diDiff = currentPlusDI - currentMinusDI;
                    if (diDiff > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!buy && CrossAbove(k, plusDI, minusDI) && strongTrend && currentPlusDI > currentMinusDI)
                            buy = true;
                    }
                }
                else if (buyModeIndex == 6)
                {
                    // 6: Kesişim sonrası onay
                    if (barIndex >= confirmBars + 1)
                    {
                        int crossBar = barIndex - confirmBars;
                        bool stayedAbove = CrossAbove(crossBar, plusDI, minusDI);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedAbove &= plusDI[k] > minusDI[k];
                        }
                        if (stayedAbove && strongTrend) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: ADX eğimi + DI konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool adxRising = adx[barIndex] > adx[barIndex - slopeLookback];
                        if ((plusDI[barIndex] > minusDI[barIndex]) && adxRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: +DI/-DI kesişimi + ADX eşik filtresi
                    if (CrossBelow(barIndex, plusDI, minusDI) && strongTrend) sell = true;
                }
                else if (sellModeIndex == 1)
                {
                    // 1: +DI/-DI konumu
                    sell = plusDI[barIndex] < minusDI[barIndex];
                }
                else if (sellModeIndex == 2)
                {
                    // 2: ADX eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = adx[barIndex]     - adx[barIndex - 1];
                        double slopePrev = adx[barIndex - 1] - adx[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0 && currentMinusDI > currentPlusDI) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: ADX-DI kombine konumu
                    if (strongTrend && currentMinusDI > currentPlusDI) sell = true;
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double diDiff = currentPlusDI - currentMinusDI;
                    if (diDiff < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!sell && CrossBelow(k, plusDI, minusDI) && strongTrend && currentMinusDI > currentPlusDI)
                            sell = true;
                    }
                }
                else if (sellModeIndex == 6)
                {
                    // 6: Kesişim sonrası onay
                    if (barIndex >= confirmBars + 1)
                    {
                        int crossBar = barIndex - confirmBars;
                        bool stayedBelow = CrossBelow(crossBar, plusDI, minusDI);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedBelow &= plusDI[k] < minusDI[k];
                        }
                        if (stayedBelow && strongTrend) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: ADX eğimi + DI konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool adxRising = adx[barIndex] > adx[barIndex - slopeLookback];
                        if ((plusDI[barIndex] < minusDI[barIndex]) && adxRising) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 14);
    public double AdxThreshold => GetArgument("AdxThreshold", 25.0);
    public double BandThreshold => GetArgument("BandThreshold", 5.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("AdxThreshold", "ADX eşiği", AdxThreshold),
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
        double.IsFinite(AdxThreshold) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetADX() => adx;

    public double[] GetPlusDI() => plusDI;

    public double[] GetMinusDI() => minusDI;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (adx.Length > 0) indicators["ADX"] = adx;
        if (plusDI.Length > 0) indicators["+DI"] = plusDI;
        if (minusDI.Length > 0) indicators["-DI"] = minusDI;
        return indicators;
    }

    #endregion
}

return new SimpleADXStrategy();
