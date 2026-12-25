using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleIchimokuStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Ichimoku Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int tenkanPeriod;
    private int kijunPeriod;
    private int senkouPeriod;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] tenkan = Array.Empty<double>();
    private double[] kijun = Array.Empty<double>();
    private double[] senkouA = Array.Empty<double>();
    private double[] senkouB = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        tenkan = Array.Empty<double>();
        kijun = Array.Empty<double>();
        senkouA = Array.Empty<double>();
        senkouB = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        tenkanPeriod = TenkanPeriod;
        kijunPeriod = KijunPeriod;
        senkouPeriod = SenkouPeriod;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = kijunPeriod + 1;

        var ichimokuResult = Indicators.Trend.Ichimoku(tenkanPeriod, kijunPeriod, senkouPeriod);
        tenkan  = ichimokuResult.Tenkan;
        kijun   = ichimokuResult.Kijun;
        senkouA = ichimokuResult.SenkouA;
        senkouB = ichimokuResult.SenkouB;
        CheckSeries(barCount,
            (nameof(tenkan), tenkan),
            (nameof(kijun), kijun),
            (nameof(senkouA), senkouA),
            (nameof(senkouB), senkouB));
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
        double currentTenkan = tenkan[barIndex];
        double currentKijun = kijun[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentTenkan) || double.IsNaN(currentKijun)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Tenkan/Kijun kesişimi (TK Cross, klasik)
                    buy = CrossAbove(barIndex, tenkan, kijun);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Fiyat-Kijun kesişimi
                    buy = CrossAbove(barIndex, Closes, kijun);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: Kijun eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = kijun[barIndex]     - kijun[barIndex - 1];
                        double slopePrev = kijun[barIndex - 1] - kijun[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: Tenkan/Kijun konumu
                    buy = tenkan[barIndex] > kijun[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentKijun != 0.0)
                    {
                        double distanceRatio = (currentTenkan - currentKijun) / currentKijun;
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
                        if (!buy && CrossAbove(m, tenkan, kijun)
                            && barLow <= currentKijun
                            && currentTenkan > currentKijun)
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
                        bool stayedAbove = CrossAbove(crossBar, tenkan, kijun);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= tenkan[m] > kijun[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Tenkan eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool tenkanRising = tenkan[barIndex] > tenkan[barIndex - slopeLookback];
                        if ((tenkan[barIndex] > kijun[barIndex]) && tenkanRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Tenkan/Kijun kesişimi (TK Cross, klasik)
                    sell = CrossBelow(barIndex, tenkan, kijun);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Fiyat-Kijun kesişimi
                    sell = CrossBelow(barIndex, Closes, kijun);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: Kijun eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = kijun[barIndex]     - kijun[barIndex - 1];
                        double slopePrev = kijun[barIndex - 1] - kijun[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: Tenkan/Kijun konumu
                    sell = tenkan[barIndex] < kijun[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentKijun != 0.0)
                    {
                        double distanceRatio = (currentTenkan - currentKijun) / currentKijun;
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
                        if (!sell && CrossBelow(m, tenkan, kijun)
                            && barHigh >= currentKijun
                            && currentTenkan < currentKijun)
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
                        bool stayedBelow = CrossBelow(crossBar, tenkan, kijun);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= tenkan[m] < kijun[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Tenkan eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool tenkanFalling = tenkan[barIndex] < tenkan[barIndex - slopeLookback];
                        if ((tenkan[barIndex] < kijun[barIndex]) && tenkanFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int TenkanPeriod => GetArgument("TenkanPeriod", 9);
    public int KijunPeriod => GetArgument("KijunPeriod", 26);
    public int SenkouPeriod => GetArgument("SenkouPeriod", 52);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("TenkanPeriod", "Tenkan periyodu", TenkanPeriod, 1, 1000000),
        new("KijunPeriod", "Kijun periyodu", KijunPeriod, 1, 1000000),
        new("SenkouPeriod", "Senkou periyodu", SenkouPeriod, 1, 1000000),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        TenkanPeriod >= 1 && TenkanPeriod <= 1000000 &&
        KijunPeriod >= 1 && KijunPeriod <= 1000000 &&
        SenkouPeriod >= 1 && SenkouPeriod <= 1000000 &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetTenkan() => tenkan;

    public double[] GetKijun() => kijun;

    public double[] GetSenkouA() => senkouA;

    public double[] GetSenkouB() => senkouB;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (tenkan.Length > 0) indicators["Tenkan"] = tenkan;
        if (kijun.Length > 0) indicators["Kijun"] = kijun;
        if (senkouA.Length > 0) indicators["SenkouA"] = senkouA;
        if (senkouB.Length > 0) indicators["SenkouB"] = senkouB;
        return indicators;
    }

    #endregion
}

return new SimpleIchimokuStrategy();
