using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleDIStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple DI Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] plusDI = Array.Empty<double>();
    private double[] minusDI = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        plusDI = Array.Empty<double>();
        minusDI = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period + 1;

        var adxResult = Indicators.Trend.ADXWithDI(period);
        plusDI  = adxResult.PlusDI;
        minusDI = adxResult.MinusDI;
        CheckSeries(barCount,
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
        double currentPlusDI = plusDI[barIndex];
        double currentMinusDI = minusDI[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentPlusDI) || double.IsNaN(currentMinusDI)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: +DI/-DI kesişimi
                    buy = CrossAbove(barIndex, plusDI, minusDI);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: +DI/-DI konumu
                    buy = plusDI[barIndex] > minusDI[barIndex];
                }
                else if (buyModeIndex == 2)
                {
                    // 2: +DI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = plusDI[barIndex]     - plusDI[barIndex - 1];
                        double slopePrev = plusDI[barIndex - 1] - plusDI[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: -DI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = minusDI[barIndex]     - minusDI[barIndex - 1];
                        double slopePrev = minusDI[barIndex - 1] - minusDI[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) buy = true;
                    }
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
                        if (!buy && CrossAbove(k, plusDI, minusDI) && currentPlusDI > currentMinusDI)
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
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: +DI eğimi + DI konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool plusDIRising = plusDI[barIndex] > plusDI[barIndex - slopeLookback];
                        if ((plusDI[barIndex] > minusDI[barIndex]) && plusDIRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: +DI/-DI kesişimi
                    sell = CrossBelow(barIndex, plusDI, minusDI);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: +DI/-DI konumu
                    sell = plusDI[barIndex] < minusDI[barIndex];
                }
                else if (sellModeIndex == 2)
                {
                    // 2: +DI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = plusDI[barIndex]     - plusDI[barIndex - 1];
                        double slopePrev = plusDI[barIndex - 1] - plusDI[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: -DI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = minusDI[barIndex]     - minusDI[barIndex - 1];
                        double slopePrev = minusDI[barIndex - 1] - minusDI[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) sell = true;
                    }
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
                        if (!sell && CrossBelow(k, plusDI, minusDI) && currentMinusDI > currentPlusDI)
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
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: +DI eğimi + DI konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool plusDIRising = plusDI[barIndex] > plusDI[barIndex - slopeLookback];
                        if ((plusDI[barIndex] < minusDI[barIndex]) && !plusDIRising) sell = true;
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
    public double BandThreshold => GetArgument("BandThreshold", 5.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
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
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetPlusDI() => plusDI;

    public double[] GetMinusDI() => minusDI;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (plusDI.Length > 0) indicators["+DI"] = plusDI;
        if (minusDI.Length > 0) indicators["-DI"] = minusDI;
        return indicators;
    }

    #endregion
}

return new SimpleDIStrategy();
