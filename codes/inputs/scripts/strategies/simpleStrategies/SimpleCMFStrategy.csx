using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleCMFStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple CMF Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double positiveThreshold;
    private double negativeThreshold;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] cmf = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        cmf = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        positiveThreshold = PositiveThreshold;
        negativeThreshold = NegativeThreshold;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        retestBand = RetestBand;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period + 1;

        cmf = Indicators.VolumeInd.CMF(period);
        CheckSeries(barCount,
            (nameof(cmf), cmf));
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
        double currentCMF = cmf[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentCMF)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Pozitif/negatif eşik kesişimi
                    buy = CrossAbove(barIndex, cmf, positiveThreshold);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    const double zero = 0.0;
                    buy = CrossAbove(barIndex, cmf, zero);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: CMF eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = cmf[barIndex]     - cmf[barIndex - 1];
                        double slopePrev = cmf[barIndex - 1] - cmf[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: CMF konumu
                    buy = cmf[barIndex] > 0.0;
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentCMF > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, cmf, positiveThreshold)
                            && currentCMF <= positiveThreshold + retestBand
                            && currentCMF > positiveThreshold)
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
                        bool stayedAbove = CrossAbove(crossBar, cmf, positiveThreshold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= cmf[m] > positiveThreshold;
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: CMF eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool cmfRising = cmf[barIndex] > cmf[barIndex - slopeLookback];
                        if ((cmf[barIndex] > 0.0) && cmfRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Pozitif/negatif eşik kesişimi
                    sell = CrossBelow(barIndex, cmf, negativeThreshold);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    const double zero = 0.0;
                    sell = CrossBelow(barIndex, cmf, zero);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: CMF eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = cmf[barIndex]     - cmf[barIndex - 1];
                        double slopePrev = cmf[barIndex - 1] - cmf[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: CMF konumu
                    sell = cmf[barIndex] < 0.0;
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentCMF < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, cmf, negativeThreshold)
                            && currentCMF >= negativeThreshold - retestBand
                            && currentCMF < negativeThreshold)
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
                        bool stayedBelow = CrossBelow(crossBar, cmf, negativeThreshold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= cmf[m] < negativeThreshold;
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: CMF eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool cmfFalling = cmf[barIndex] < cmf[barIndex - slopeLookback];
                        if ((cmf[barIndex] < 0.0) && cmfFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 20);
    public double PositiveThreshold => GetArgument("PositiveThreshold", 0.1);
    public double NegativeThreshold => GetArgument("NegativeThreshold", -0.1);
    public double BandThreshold => GetArgument("BandThreshold", 0.2);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 0.02);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("PositiveThreshold", "Pozitif eşik", PositiveThreshold),
        new("NegativeThreshold", "Negatif eşik", NegativeThreshold),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("RetestBand", "Yeniden sınama bandı", RetestBand),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Period >= 1 && Period <= 1000000 &&
        double.IsFinite(PositiveThreshold) &&
        double.IsFinite(NegativeThreshold) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetCMF() => cmf;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (cmf.Length > 0) indicators["CMF"] = cmf;
        return indicators;
    }

    #endregion
}

return new SimpleCMFStrategy();
