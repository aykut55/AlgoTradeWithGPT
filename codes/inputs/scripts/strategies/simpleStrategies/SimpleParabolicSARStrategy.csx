using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleParabolicSARStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Parabolic SAR Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private double step;
    private double max;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] sar = Array.Empty<double>();
    private bool[] trend = Array.Empty<bool>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        sar = Array.Empty<double>();
        trend = Array.Empty<bool>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        step = Step;
        max = Max;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = 2;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        var sarResult = Indicators.Trend.ParabolicSAR(step, max);
        sar   = sarResult.SAR;
        trend = sarResult.Trend;
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(sar), sar),
            (nameof(trend), trend));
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
        double prevPrice    = source[barIndex - 1];
        double currentSar   = sar[barIndex];
        double prevSar      = sar[barIndex - 1];
        bool   currentTrend = trend[barIndex];
        bool   prevTrend    = trend[barIndex - 1];

        if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (buyModeIndex == 0)
            {
                // 0: Fiyat-SAR kırılımı
                buy = CrossAbove(barIndex, source, sar);
            }
            else if (buyModeIndex == 1)
            {
                // 1: Trend flip
                if (!prevTrend && currentTrend) buy = true;
            }
            else if (buyModeIndex == 2)
            {
                // 2: SAR eğim dönüşü
                if (barIndex >= 2)
                {
                    double slopeNow  = sar[barIndex]     - sar[barIndex - 1];
                    double slopePrev = sar[barIndex - 1] - sar[barIndex - 2];
                    if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                }
            }
            else if (buyModeIndex == 3)
            {
                // 3: SAR konumu
                buy = source[barIndex] > sar[barIndex];
            }
            else if (buyModeIndex == 4)
            {
                // 4: Bant ve uzaklık filtresi
                if (currentSar != 0.0)
                {
                    double distanceRatio = (currentPrice - currentSar) / currentSar;
                    if (distanceRatio > bandThreshold) buy = true;
                }
            }
            else if (buyModeIndex == 5)
            {
                // 5: Kırılım ve yeniden sınama
                double barLow = CurrentBar.Low;
                for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                {
                    if (!buy && CrossAbove(k, source, sar)
                        && barLow <= currentSar
                        && currentPrice > currentSar)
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
                    bool stayedAbove = CrossAbove(crossBar, source, sar);
                    for (int k = crossBar + 1; k <= barIndex; k++)
                    {
                        stayedAbove &= source[k] > sar[k];
                    }
                    if (stayedAbove) buy = true;
                }
            }
            else if (buyModeIndex == 7)
            {
                // 7: Fiyat eğimi + SAR konumu
                if (barIndex >= slopeLookback)
                {
                    bool priceRising = source[barIndex] > source[barIndex - slopeLookback];
                    if ((source[barIndex] > sar[barIndex]) && priceRising) buy = true;
                }
            }
        }

        if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (sellModeIndex == 0)
            {
                // 0: Fiyat-SAR kırılımı
                sell = CrossBelow(barIndex, source, sar);
            }
            else if (sellModeIndex == 1)
            {
                // 1: Trend flip
                if (prevTrend && !currentTrend) sell = true;
            }
            else if (sellModeIndex == 2)
            {
                // 2: SAR eğim dönüşü
                if (barIndex >= 2)
                {
                    double slopeNow  = sar[barIndex]     - sar[barIndex - 1];
                    double slopePrev = sar[barIndex - 1] - sar[barIndex - 2];
                    if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                }
            }
            else if (sellModeIndex == 3)
            {
                // 3: SAR konumu
                sell = source[barIndex] < sar[barIndex];
            }
            else if (sellModeIndex == 4)
            {
                // 4: Bant ve uzaklık filtresi
                if (currentSar != 0.0)
                {
                    double distanceRatio = (currentPrice - currentSar) / currentSar;
                    if (distanceRatio < -bandThreshold) sell = true;
                }
            }
            else if (sellModeIndex == 5)
            {
                // 5: Kırılım ve yeniden sınama
                double barHigh = CurrentBar.High;
                for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                {
                    if (!sell && CrossBelow(k, source, sar)
                        && barHigh >= currentSar
                        && currentPrice < currentSar)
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
                    bool stayedBelow = CrossBelow(crossBar, source, sar);
                    for (int k = crossBar + 1; k <= barIndex; k++)
                    {
                        stayedBelow &= source[k] < sar[k];
                    }
                    if (stayedBelow) sell = true;
                }
            }
            else if (sellModeIndex == 7)
            {
                // 7: Fiyat eğimi + SAR konumu
                if (barIndex >= slopeLookback)
                {
                    bool priceFalling = source[barIndex] < source[barIndex - slopeLookback];
                    if ((source[barIndex] < sar[barIndex]) && priceFalling) sell = true;
                }
            }
        }
        return ResolveSignals(barIndex, buy, sell);
    }

    #endregion

    #region Parameters

    public double Step => GetArgument("Step", 0.02);
    public double Max => GetArgument("Max", 0.2);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Step", "Adım", Step),
        new("Max", "En yüksek değer", Max),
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
        double.IsFinite(Step) && Step > 0 &&
        double.IsFinite(Max) && Max > 0 &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        Step <= Max;

    #endregion

    #region Indicators & Plots

    public double[] GetSAR() => sar;

    public bool[] GetTrend() => trend;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (sar.Length > 0)
            indicators["SAR"] = sar;
        return indicators;
    }

    #endregion
}

return new SimpleParabolicSARStrategy();
