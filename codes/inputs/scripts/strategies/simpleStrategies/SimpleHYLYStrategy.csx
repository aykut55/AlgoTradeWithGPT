using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleHYLYStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple HY/LY Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double threshold;
    private PriceSource priceSource;
    private double midline;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] hy = Array.Empty<double>();
    private double[] ly = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        hy = Array.Empty<double>();
        ly = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        threshold = Threshold;
        priceSource = Source;
        midline = Midline;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        retestBand = RetestBand;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period + 1;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        var hhv = Indicators.Utils.HHV(Highs, period);
        var llv = Indicators.Utils.LLV(Lows, period);
        hy = Indicators.Utils.HY(source, hhv);
        ly = Indicators.Utils.LY(source, llv);
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(hy), hy),
            (nameof(ly), ly));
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
        double currentHY = hy[barIndex];
        double currentLY = ly[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentHY) || double.IsNaN(currentLY)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: HY/LY eşik kesişimi
                    buy = CrossAbove(barIndex, hy, threshold);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    buy = CrossAbove(barIndex, hy, midline);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: HY eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = hy[barIndex]     - hy[barIndex - 1];
                        double slopePrev = hy[barIndex - 1] - hy[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: HY/LY konumu
                    buy = hy[barIndex] > threshold;
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentHY - currentLY > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, hy, threshold)
                            && currentHY <= threshold + retestBand
                            && currentHY > threshold)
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
                        bool stayedAboveHY = CrossAbove(crossBar, hy, threshold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAboveHY &= hy[m] > threshold;
                        }
                        if (stayedAboveHY) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: HY eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool hyRising = hy[barIndex] > hy[barIndex - slopeLookback];
                        if ((hy[barIndex] > threshold) && hyRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: HY/LY eşik kesişimi
                    sell = CrossAbove(barIndex, ly, threshold);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    sell = CrossAbove(barIndex, ly, midline);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: HY eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = hy[barIndex]     - hy[barIndex - 1];
                        double slopePrev = hy[barIndex - 1] - hy[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: HY/LY konumu
                    sell = ly[barIndex] > threshold;
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentLY - currentHY > bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossAbove(m, ly, threshold)
                            && currentLY <= threshold + retestBand
                            && currentLY > threshold)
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
                        bool stayedAboveLY = CrossAbove(crossBar, ly, threshold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAboveLY &= ly[m] > threshold;
                        }
                        if (stayedAboveLY) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: HY eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool lyRising = ly[barIndex] > ly[barIndex - slopeLookback];
                        if ((ly[barIndex] > threshold) && lyRising) sell = true;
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
    public double Threshold => GetArgument("Threshold", 80.0);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double Midline => GetArgument("Midline", 50.0);
    public double BandThreshold => GetArgument("BandThreshold", 40.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 3.0);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("Threshold", "Eşik", Threshold),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("Midline", "Orta çizgi", Midline),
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
        double.IsFinite(Threshold) &&
        Enum.IsDefined(Source) &&
        double.IsFinite(Midline) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetHY() => hy;

    public double[] GetLY() => ly;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (hy.Length > 0) indicators["HY"] = hy;
        if (ly.Length > 0) indicators["LY"] = ly;
        return indicators;
    }

    #endregion
}

return new SimpleHYLYStrategy();
