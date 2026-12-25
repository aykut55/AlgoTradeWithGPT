using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleSuperTrendStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple SuperTrend Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double multiplier;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] superTrend = Array.Empty<double>();
    private int[] direction = Array.Empty<int>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        superTrend = Array.Empty<double>();
        direction = Array.Empty<int>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        multiplier = Multiplier;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        var superTrendResult = Indicators.Trend.SuperTrend(period, multiplier);
        superTrend = superTrendResult.SuperTrend;
        direction  = superTrendResult.Direction;
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(superTrend), superTrend),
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
        double currentPrice       = source[barIndex];
        double prevPrice          = source[barIndex - 1];
        double currentSuperTrend  = superTrend[barIndex];
        double prevSuperTrend     = superTrend[barIndex - 1];
        int    currentDirection   = direction[barIndex];
        int    prevDirection      = direction[barIndex - 1];

        if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (buyModeIndex == 0)
            {
                // 0: Fiyat-SuperTrend kırılımı
                buy = CrossAbove(barIndex, source, superTrend);
            }
            else if (buyModeIndex == 1)
            {
                // 1: Yön değişimi
                if (prevDirection == -1 && currentDirection == 1) buy = true;
            }
            else if (buyModeIndex == 2)
            {
                // 2: SuperTrend eğim dönüşü
                if (barIndex >= 2)
                {
                    double slopeNow  = superTrend[barIndex]     - superTrend[barIndex - 1];
                    double slopePrev = superTrend[barIndex - 1] - superTrend[barIndex - 2];
                    if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                }
            }
            else if (buyModeIndex == 3)
            {
                // 3: SuperTrend konumu
                buy = source[barIndex] > superTrend[barIndex];
            }
            else if (buyModeIndex == 4)
            {
                // 4: Bant ve uzaklık filtresi
                if (currentSuperTrend != 0.0)
                {
                    double distanceRatio = (currentPrice - currentSuperTrend) / currentSuperTrend;
                    if (distanceRatio > bandThreshold) buy = true;
                }
            }
            else if (buyModeIndex == 5)
            {
                // 5: Kırılım ve yeniden sınama
                double barLow = CurrentBar.Low;
                for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                {
                    if (!buy && CrossAbove(k, source, superTrend)
                        && barLow <= currentSuperTrend
                        && currentPrice > currentSuperTrend)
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
                    bool stayedAbove = CrossAbove(crossBar, source, superTrend);
                    for (int k = crossBar + 1; k <= barIndex; k++)
                    {
                        stayedAbove &= source[k] > superTrend[k];
                    }
                    if (stayedAbove) buy = true;
                }
            }
            else if (buyModeIndex == 7)
            {
                // 7: Fiyat eğimi + SuperTrend konumu
                if (barIndex >= slopeLookback)
                {
                    bool priceRising = source[barIndex] > source[barIndex - slopeLookback];
                    if ((source[barIndex] > superTrend[barIndex]) && priceRising) buy = true;
                }
            }
        }

        if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (sellModeIndex == 0)
            {
                // 0: Fiyat-SuperTrend kırılımı
                sell = CrossBelow(barIndex, source, superTrend);
            }
            else if (sellModeIndex == 1)
            {
                // 1: Yön değişimi
                if (prevDirection == 1 && currentDirection == -1) sell = true;
            }
            else if (sellModeIndex == 2)
            {
                // 2: SuperTrend eğim dönüşü
                if (barIndex >= 2)
                {
                    double slopeNow  = superTrend[barIndex]     - superTrend[barIndex - 1];
                    double slopePrev = superTrend[barIndex - 1] - superTrend[barIndex - 2];
                    if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                }
            }
            else if (sellModeIndex == 3)
            {
                // 3: SuperTrend konumu
                sell = source[barIndex] < superTrend[barIndex];
            }
            else if (sellModeIndex == 4)
            {
                // 4: Bant ve uzaklık filtresi
                if (currentSuperTrend != 0.0)
                {
                    double distanceRatio = (currentPrice - currentSuperTrend) / currentSuperTrend;
                    if (distanceRatio < -bandThreshold) sell = true;
                }
            }
            else if (sellModeIndex == 5)
            {
                // 5: Kırılım ve yeniden sınama
                double barHigh = CurrentBar.High;
                for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                {
                    if (!sell && CrossBelow(k, source, superTrend)
                        && barHigh >= currentSuperTrend
                        && currentPrice < currentSuperTrend)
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
                    bool stayedBelow = CrossBelow(crossBar, source, superTrend);
                    for (int k = crossBar + 1; k <= barIndex; k++)
                    {
                        stayedBelow &= source[k] < superTrend[k];
                    }
                    if (stayedBelow) sell = true;
                }
            }
            else if (sellModeIndex == 7)
            {
                // 7: Fiyat eğimi + SuperTrend konumu
                if (barIndex >= slopeLookback)
                {
                    bool priceFalling = source[barIndex] < source[barIndex - slopeLookback];
                    if ((source[barIndex] < superTrend[barIndex]) && priceFalling) sell = true;
                }
            }
        }
        return ResolveSignals(barIndex, buy, sell);
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 10);
    public double Multiplier => GetArgument("Multiplier", 3.0);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("Multiplier", "Çarpan", Multiplier),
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
        double.IsFinite(Multiplier) && Multiplier > 0 &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetSuperTrend() => superTrend;

    public int[] GetDirection() => direction;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (superTrend.Length > 0)
            indicators["SuperTrend"] = superTrend;
        return indicators;
    }

    #endregion
}

return new SimpleSuperTrendStrategy();
