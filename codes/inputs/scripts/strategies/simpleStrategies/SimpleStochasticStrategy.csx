using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleStochasticStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Stochastic Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int kPeriod;
    private int dPeriod;
    private double centerLine;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] k = Array.Empty<double>();
    private double[] d = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        k = Array.Empty<double>();
        d = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        kPeriod = KPeriod;
        dPeriod = DPeriod;
        centerLine = CenterLine;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        retestBand = RetestBand;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = kPeriod + dPeriod + 1;

        var stochResult = Indicators.Momentum.Stochastic(kPeriod, dPeriod);
        k = stochResult.K;
        d = stochResult.D;
        CheckSeries(barCount,
            (nameof(k), k),
            (nameof(d), d));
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
        double currentK = k[barIndex];
        double currentD = d[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentK) || double.IsNaN(currentD)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: %K-%D kesişimi + orta çizgi filtresi
                    if (CrossAbove(barIndex, k, d) && currentK < centerLine && currentD < centerLine) buy = true;
                }
                else if (buyModeIndex == 1)
                {
                    // 1: %K-orta çizgi kesişimi
                    buy = CrossAbove(barIndex, k, centerLine);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: %K eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = k[barIndex]     - k[barIndex - 1];
                        double slopePrev = k[barIndex - 1] - k[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: %K-%D konumu
                    buy = k[barIndex] > d[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double diff = currentK - currentD;
                    if (diff > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, k, d)
                            && Math.Abs(currentK - currentD) <= retestBand
                            && currentK > currentD)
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
                        bool stayedAbove = CrossAbove(crossBar, k, d);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= k[m] > d[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: %K eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool kRising = k[barIndex] > k[barIndex - slopeLookback];
                        if ((k[barIndex] > d[barIndex]) && kRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: %K-%D kesişimi + orta çizgi filtresi
                    if (CrossBelow(barIndex, k, d) && currentK > centerLine && currentD > centerLine) sell = true;
                }
                else if (sellModeIndex == 1)
                {
                    // 1: %K-orta çizgi kesişimi
                    sell = CrossBelow(barIndex, k, centerLine);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: %K eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = k[barIndex]     - k[barIndex - 1];
                        double slopePrev = k[barIndex - 1] - k[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: %K-%D konumu
                    sell = k[barIndex] < d[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double diff = currentK - currentD;
                    if (diff < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, k, d)
                            && Math.Abs(currentK - currentD) <= retestBand
                            && currentK < currentD)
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
                        bool stayedBelow = CrossBelow(crossBar, k, d);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= k[m] < d[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: %K eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool kFalling = k[barIndex] < k[barIndex - slopeLookback];
                        if ((k[barIndex] < d[barIndex]) && kFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int KPeriod => GetArgument("KPeriod", 14);
    public int DPeriod => GetArgument("DPeriod", 3);
    public double CenterLine => GetArgument("CenterLine", 50.0);
    public double BandThreshold => GetArgument("BandThreshold", 10.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 3.0);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("KPeriod", "KPeriod", KPeriod, 1, 1000000),
        new("DPeriod", "DPeriod", DPeriod, 1, 1000000),
        new("CenterLine", "Merkez çizgisi", CenterLine),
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
        KPeriod >= 1 && KPeriod <= 1000000 &&
        DPeriod >= 1 && DPeriod <= 1000000 &&
        double.IsFinite(CenterLine) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetK() => k;

    public double[] GetD() => d;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (k.Length > 0) indicators["Stoch_K"] = k;
        if (d.Length > 0) indicators["Stoch_D"] = d;
        return indicators;
    }

    #endregion
}

return new SimpleStochasticStrategy();
