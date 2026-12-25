using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleAlphaTrendStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple AlphaTrend Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int atrPeriod;
    private double coefficient;
    private int momentumPeriod;
    private bool useMFI;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] alphaTrend = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        alphaTrend = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        atrPeriod = AtrPeriod;
        coefficient = Coefficient;
        momentumPeriod = MomentumPeriod;
        useMFI = UseMFI;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = atrPeriod + 2;

        var alphaTrendResult = Indicators.Trend.AlphaTrend(atrPeriod, coefficient, momentumPeriod, useMFI);
        alphaTrend = alphaTrendResult.AlphaTrend;
        CheckSeries(barCount,
            (nameof(alphaTrend), alphaTrend));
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
        double currentPrice = Closes[barIndex];
        double currentAT = alphaTrend[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentAT)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Fiyat-AlphaTrend kırılımı
                    buy = CrossAbove(barIndex, Closes, alphaTrend);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: 2-bar ötelemeli kesişim
                    double at0 = alphaTrend[barIndex];
                    double at1 = alphaTrend[barIndex - 1];
                    double at2 = alphaTrend[barIndex - 2];
                    if (at2 <= at1 && at0 > at1) buy = true;
                }
                else if (buyModeIndex == 2)
                {
                    // 2: AlphaTrend eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = alphaTrend[barIndex]     - alphaTrend[barIndex - 1];
                        double slopePrev = alphaTrend[barIndex - 1] - alphaTrend[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: AlphaTrend konumu
                    buy = Closes[barIndex] > alphaTrend[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentAT != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentAT) / currentAT;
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
                        if (!buy && CrossAbove(m, Closes, alphaTrend)
                            && barLow <= currentAT
                            && currentPrice > currentAT)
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
                        bool stayedAbove = CrossAbove(crossBar, Closes, alphaTrend);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= Closes[m] > alphaTrend[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Fiyat eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool priceRising = Closes[barIndex] > Closes[barIndex - slopeLookback];
                        if ((Closes[barIndex] > alphaTrend[barIndex]) && priceRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Fiyat-AlphaTrend kırılımı
                    sell = CrossBelow(barIndex, Closes, alphaTrend);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: 2-bar ötelemeli kesişim
                    double at0 = alphaTrend[barIndex];
                    double at1 = alphaTrend[barIndex - 1];
                    double at2 = alphaTrend[barIndex - 2];
                    if (at2 >= at1 && at0 < at1) sell = true;
                }
                else if (sellModeIndex == 2)
                {
                    // 2: AlphaTrend eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = alphaTrend[barIndex]     - alphaTrend[barIndex - 1];
                        double slopePrev = alphaTrend[barIndex - 1] - alphaTrend[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: AlphaTrend konumu
                    sell = Closes[barIndex] < alphaTrend[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentAT != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentAT) / currentAT;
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
                        if (!sell && CrossBelow(m, Closes, alphaTrend)
                            && barHigh >= currentAT
                            && currentPrice < currentAT)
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
                        bool stayedBelow = CrossBelow(crossBar, Closes, alphaTrend);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= Closes[m] < alphaTrend[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Fiyat eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool priceFalling = Closes[barIndex] < Closes[barIndex - slopeLookback];
                        if ((Closes[barIndex] < alphaTrend[barIndex]) && priceFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int AtrPeriod => GetArgument("AtrPeriod", 14);
    public double Coefficient => GetArgument("Coefficient", 1.0);
    public int MomentumPeriod => GetArgument("MomentumPeriod", 14);
    public bool UseMFI => GetArgument("UseMFI", true);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("AtrPeriod", "ATR periyodu", AtrPeriod, 1, 1000000),
        new("Coefficient", "Katsayı", Coefficient),
        new("MomentumPeriod", "Momentum periyodu", MomentumPeriod, 1, 1000000),
        new("UseMFI", "MFI kullan", UseMFI),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        AtrPeriod >= 1 && AtrPeriod <= 1000000 &&
        double.IsFinite(Coefficient) && Coefficient > 0 &&
        MomentumPeriod >= 1 && MomentumPeriod <= 1000000 &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetAlphaTrend() => alphaTrend;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (alphaTrend.Length > 0) indicators["AlphaTrend"] = alphaTrend;
        return indicators;
    }

    #endregion
}

return new SimpleAlphaTrendStrategy();
