using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleHHVLLVStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple HHV/LLV Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private PriceSource priceSource;
    private double bandWidthThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] hhv = Array.Empty<double>();
    private double[] llv = Array.Empty<double>();
    private double[] mid = Array.Empty<double>();
    private double[] hhll = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        hhv = Array.Empty<double>();
        llv = Array.Empty<double>();
        mid = Array.Empty<double>();
        hhll = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        priceSource = Source;
        bandWidthThreshold = BandWidthThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period + 1;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        hhv = Indicators.Utils.HHV(Highs, period);
        llv = Indicators.Utils.LLV(Lows, period);
        mid = new double[barCount];
        for (int i = 0; i < barCount; i++)
            mid[i] = (double.IsNaN(hhv[i]) || double.IsNaN(llv[i])) ? double.NaN : (hhv[i] + llv[i]) / 2.0;
        hhll = Indicators.Utils.HHLL(hhv, llv);
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(hhv), hhv),
            (nameof(llv), llv),
            (nameof(mid), mid),
            (nameof(hhll), hhll));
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
        double currentHHV = hhv[barIndex];
        double currentLLV = llv[barIndex];
        double prevHHV = hhv[barIndex - 1];
        double prevLLV = llv[barIndex - 1];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentHHV) || double.IsNaN(currentLLV) || double.IsNaN(prevHHV) || double.IsNaN(prevLLV)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: HHV/LLV kırılımı
                    double prevPrice = source[barIndex - 1];
                    if (prevPrice <= prevHHV && currentPrice > prevHHV) buy = true;
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Kanal ortası kesişimi
                    buy = CrossAbove(barIndex, source, mid);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: HHV eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = hhv[barIndex]     - hhv[barIndex - 1];
                        double slopePrev = hhv[barIndex - 1] - hhv[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: Kanal konumu
                    buy = source[barIndex] > hhv[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Kanal genişliği filtresi
                    double width = (currentHHV - currentLLV) / currentPrice;
                    if (width > bandWidthThreshold && currentPrice > mid[barIndex]) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barLow = CurrentBar.Low;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, source, hhv)
                            && barLow <= currentHHV
                            && currentPrice > currentHHV)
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
                        bool stayedAbove = CrossAbove(crossBar, source, hhv);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= source[m] > hhv[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Fiyat eğimi + kanal konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceRising = source[barIndex] > source[barIndex - slopeLookback];
                        if ((source[barIndex] > hhv[barIndex]) && priceRising) buy = true;
                    }
                }
                else if (buyModeIndex == 8)
                {
                    // 8: HHV/LLV eğim konumu
                    if (barIndex >= 1)
                    {
                        if (hhv[barIndex] > hhv[barIndex - 1]) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: HHV/LLV kırılımı
                    double prevPrice = source[barIndex - 1];
                    if (prevPrice >= prevLLV && currentPrice < prevLLV) sell = true;
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Kanal ortası kesişimi
                    sell = CrossBelow(barIndex, source, mid);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: HHV eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = hhv[barIndex]     - hhv[barIndex - 1];
                        double slopePrev = hhv[barIndex - 1] - hhv[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: Kanal konumu
                    sell = source[barIndex] < llv[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Kanal genişliği filtresi
                    double width = (currentHHV - currentLLV) / currentPrice;
                    if (width > bandWidthThreshold && currentPrice < mid[barIndex]) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barHigh = CurrentBar.High;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, source, llv)
                            && barHigh >= currentLLV
                            && currentPrice < currentLLV)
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
                        bool stayedBelow = CrossBelow(crossBar, source, llv);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= source[m] < llv[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Fiyat eğimi + kanal konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool priceFalling = source[barIndex] < source[barIndex - slopeLookback];
                        if ((source[barIndex] < llv[barIndex]) && priceFalling) sell = true;
                    }
                }
                else if (sellModeIndex == 8)
                {
                    // 8: HHV/LLV eğim konumu
                    if (barIndex >= 1)
                    {
                        if (llv[barIndex] < llv[barIndex - 1]) sell = true;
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
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandWidthThreshold => GetArgument("BandWidthThreshold", 0.04);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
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
        Period >= 1 && Period <= 1000000 &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandWidthThreshold) && BandWidthThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetHHV() => hhv;

    public double[] GetLLV() => llv;

    public double[] GetHHLL() => hhll;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (hhv.Length > 0) indicators["HHV"] = hhv;
        if (llv.Length > 0) indicators["LLV"] = llv;
        if (hhll.Length > 0) indicators["HHLL"] = hhll;
        return indicators;
    }

    #endregion
}

return new SimpleHHVLLVStrategy();
