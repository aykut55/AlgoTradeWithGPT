using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleATRStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple ATR Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int atrPeriod;
    private int maPeriod;
    private double multiplier;
    private PriceSource priceSource;
    private double bandWidthThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] atr = Array.Empty<double>();
    private double[] ma = Array.Empty<double>();
    private double[] upper = Array.Empty<double>();
    private double[] lower = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        atr = Array.Empty<double>();
        ma = Array.Empty<double>();
        upper = Array.Empty<double>();
        lower = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        atrPeriod = AtrPeriod;
        maPeriod = MaPeriod;
        multiplier = Multiplier;
        priceSource = Source;
        bandWidthThreshold = BandWidthThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = Math.Max(atrPeriod, maPeriod) + 1;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        atr = Indicators.Volatility.ATR(atrPeriod);
        ma  = Indicators.MA.SMA(source, maPeriod);
        upper = new double[barCount];
        lower = new double[barCount];
        for (int i = 0; i < barCount; i++)
        {
            if (double.IsNaN(ma[i]) || double.IsNaN(atr[i]))
            {
                upper[i] = double.NaN;
                lower[i] = double.NaN;
            }
            else
            {
                upper[i] = ma[i] + (atr[i] * multiplier);
                lower[i] = ma[i] - (atr[i] * multiplier);
            }
        }
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(atr), atr),
            (nameof(ma), ma),
            (nameof(upper), upper),
            (nameof(lower), lower));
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
        double currentUpper = upper[barIndex];
        double currentLower = lower[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentUpper) || double.IsNaN(currentLower)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Üst bant kırılımı
                    buy = CrossAbove(barIndex, source, upper);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Orta bant (MA) kesişimi
                    buy = CrossAbove(barIndex, source, ma);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: Üst bant eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = upper[barIndex]     - upper[barIndex - 1];
                        double slopePrev = upper[barIndex - 1] - upper[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: Bant konumu
                    buy = source[barIndex] > upper[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant genişliği filtresi
                    double width = (currentUpper - currentLower) / currentPrice;
                    if (width > bandWidthThreshold && currentPrice > ma[barIndex]) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barLow = CurrentBar.Low;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, source, upper)
                            && barLow <= currentUpper
                            && currentPrice > currentUpper)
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
                        bool stayedAbove = CrossAbove(crossBar, source, upper);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= source[m] > upper[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Fiyat eğimi + bant konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceRising = source[barIndex] > source[barIndex - slopeLookback];
                        if ((source[barIndex] > upper[barIndex]) && priceRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Alt bant kırılımı
                    sell = CrossBelow(barIndex, source, lower);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Orta bant (MA) kesişimi
                    sell = CrossBelow(barIndex, source, ma);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: Üst bant eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = upper[barIndex]     - upper[barIndex - 1];
                        double slopePrev = upper[barIndex - 1] - upper[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: Bant konumu
                    sell = source[barIndex] < lower[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant genişliği filtresi
                    double width = (currentUpper - currentLower) / currentPrice;
                    if (width > bandWidthThreshold && currentPrice < ma[barIndex]) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barHigh = CurrentBar.High;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, source, lower)
                            && barHigh >= currentLower
                            && currentPrice < currentLower)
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
                        bool stayedBelow = CrossBelow(crossBar, source, lower);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= source[m] < lower[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Fiyat eğimi + bant konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceFalling = source[barIndex] < source[barIndex - slopeLookback];
                        if ((source[barIndex] < lower[barIndex]) && priceFalling) sell = true;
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
    public int MaPeriod => GetArgument("MaPeriod", 20);
    public double Multiplier => GetArgument("Multiplier", 2.0);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandWidthThreshold => GetArgument("BandWidthThreshold", 0.04);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("AtrPeriod", "ATR periyodu", AtrPeriod, 1, 1000000),
        new("MaPeriod", "Ortalama periyodu", MaPeriod, 1, 1000000),
        new("Multiplier", "Çarpan", Multiplier),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("BandWidthThreshold", "Bant genişliği eşiği", BandWidthThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        AtrPeriod >= 1 && AtrPeriod <= 1000000 &&
        MaPeriod >= 1 && MaPeriod <= 1000000 &&
        double.IsFinite(Multiplier) && Multiplier > 0 &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandWidthThreshold) && BandWidthThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetATR() => atr;

    public double[] GetUpperBand() => upper;

    public double[] GetLowerBand() => lower;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (upper.Length > 0) indicators["ATR_Upper"] = upper;
        if (lower.Length > 0) indicators["ATR_Lower"] = lower;
        if (ma.Length > 0) indicators["MA"] = ma;
        return indicators;
    }

    #endregion
}

return new SimpleATRStrategy();
