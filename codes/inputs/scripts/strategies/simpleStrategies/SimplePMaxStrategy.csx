using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimplePMaxStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple PMax Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int atrPeriod;
    private double multiplier;
    private int maPeriod;
    private MAMethod pmaxMaMethod;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] pmax = Array.Empty<double>();
    private double[] pmaxMA = Array.Empty<double>();
    private int[] direction = Array.Empty<int>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        pmax = Array.Empty<double>();
        pmaxMA = Array.Empty<double>();
        direction = Array.Empty<int>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        atrPeriod = AtrPeriod;
        multiplier = Multiplier;
        maPeriod = MaPeriod;
        pmaxMaMethod = PmaxMaMethod;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = Math.Max(atrPeriod, maPeriod) + 1;

        var pmaxResult = Indicators.Trend.PMax(atrPeriod, multiplier, maPeriod, pmaxMaMethod);
        pmax      = pmaxResult.PMax;
        pmaxMA    = pmaxResult.PMaxMA;
        direction = pmaxResult.Direction;
        CheckSeries(barCount,
            (nameof(pmax), pmax),
            (nameof(pmaxMA), pmaxMA),
            (nameof(direction), direction));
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
        double currentPMax = pmax[barIndex];
        int currentDirection = direction[barIndex];
        int prevDirection = direction[barIndex - 1];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentPMax)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Fiyat-PMax kırılımı
                    buy = CrossAbove(barIndex, Closes, pmax);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Yön değişimi
                    if (prevDirection == -1 && currentDirection == 1) buy = true;
                }
                else if (buyModeIndex == 2)
                {
                    // 2: PMax eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = pmax[barIndex]     - pmax[barIndex - 1];
                        double slopePrev = pmax[barIndex - 1] - pmax[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: PMax konumu
                    buy = Closes[barIndex] > pmax[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentPMax != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentPMax) / currentPMax;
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
                        if (!buy && CrossAbove(m, Closes, pmax)
                            && barLow <= currentPMax
                            && currentPrice > currentPMax)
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
                        bool stayedAbove = CrossAbove(crossBar, Closes, pmax);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= Closes[m] > pmax[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Fiyat eğimi + PMax konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceRising = Closes[barIndex] > Closes[barIndex - slopeLookback];
                        if ((Closes[barIndex] > pmax[barIndex]) && priceRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Fiyat-PMax kırılımı
                    sell = CrossBelow(barIndex, Closes, pmax);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Yön değişimi
                    if (prevDirection == 1 && currentDirection == -1) sell = true;
                }
                else if (sellModeIndex == 2)
                {
                    // 2: PMax eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = pmax[barIndex]     - pmax[barIndex - 1];
                        double slopePrev = pmax[barIndex - 1] - pmax[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: PMax konumu
                    sell = Closes[barIndex] < pmax[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentPMax != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentPMax) / currentPMax;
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
                        if (!sell && CrossBelow(m, Closes, pmax)
                            && barHigh >= currentPMax
                            && currentPrice < currentPMax)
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
                        bool stayedBelow = CrossBelow(crossBar, Closes, pmax);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= Closes[m] < pmax[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Fiyat eğimi + PMax konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceFalling = Closes[barIndex] < Closes[barIndex - slopeLookback];
                        if ((Closes[barIndex] < pmax[barIndex]) && priceFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int AtrPeriod => GetArgument("AtrPeriod", 10);
    public double Multiplier => GetArgument("Multiplier", 3.0);
    public int MaPeriod => GetArgument("MaPeriod", 10);
    public MAMethod PmaxMaMethod => ReadEnum("PmaxMaMethod", MAMethod.EMA);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("AtrPeriod", "ATR periyodu", AtrPeriod, 1, 1000000),
        new("Multiplier", "Çarpan", Multiplier),
        new("MaPeriod", "Ortalama periyodu", MaPeriod, 1, 1000000),
        new("PmaxMaMethod", "Pmax ortalama türü", PmaxMaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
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
        double.IsFinite(Multiplier) && Multiplier > 0 &&
        MaPeriod >= 1 && MaPeriod <= 1000000 &&
        Enum.IsDefined(PmaxMaMethod) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetPMax() => pmax;

    public double[] GetMA() => pmaxMA;

    public int[] GetDirection() => direction;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (pmax.Length > 0) indicators["PMax"] = pmax;
        if (pmaxMA.Length > 0) indicators["MA"] = pmaxMA;
        return indicators;
    }

    #endregion
}

return new SimplePMaxStrategy();
