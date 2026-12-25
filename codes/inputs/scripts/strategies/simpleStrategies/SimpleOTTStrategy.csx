using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleOTTStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple OTT Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double percent;
    private MAMethod ottMaMethod;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] ott = Array.Empty<double>();
    private double[] ma = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        ott = Array.Empty<double>();
        ma = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        percent = Percent;
        ottMaMethod = OttMaMethod;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        var ottResult = Indicators.Trend.OTT(period, percent, ottMaMethod, priceSource);
        ott = ottResult.OTT;
        ma  = ottResult.MA;
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(ott), ott),
            (nameof(ma), ma));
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
        double currentOtt   = ott[barIndex];
        double prevOtt      = ott[barIndex - 1];
        double currentMa    = ma[barIndex];
        double prevMa       = ma[barIndex - 1];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentOtt) || double.IsNaN(prevOtt) || double.IsNaN(currentMa) || double.IsNaN(prevMa)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Fiyat-OTT kırılımı
                    buy = CrossAbove(barIndex, source, ott);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: MA-OTT kesişimi
                    buy = CrossAbove(barIndex, ma, ott);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: OTT eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = ott[barIndex]     - ott[barIndex - 1];
                        double slopePrev = ott[barIndex - 1] - ott[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: OTT konumu
                    buy = source[barIndex] > ott[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentOtt != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentOtt) / currentOtt;
                        if (distanceRatio > bandThreshold) buy = true;
                    }
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barLow = CurrentBar.Low;
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!buy && CrossAbove(k, source, ott)
                            && barLow <= currentOtt
                            && currentPrice > currentOtt)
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
                        bool stayedAbove = CrossAbove(crossBar, source, ott);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedAbove &= source[k] > ott[k];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: MA eğimi + OTT konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool maRising = ma[barIndex] > ma[barIndex - slopeLookback];
                        if ((source[barIndex] > ott[barIndex]) && maRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Fiyat-OTT kırılımı
                    sell = CrossBelow(barIndex, source, ott);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: MA-OTT kesişimi
                    sell = CrossBelow(barIndex, ma, ott);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: OTT eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = ott[barIndex]     - ott[barIndex - 1];
                        double slopePrev = ott[barIndex - 1] - ott[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: OTT konumu
                    sell = source[barIndex] < ott[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentOtt != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentOtt) / currentOtt;
                        if (distanceRatio < -bandThreshold) sell = true;
                    }
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barHigh = CurrentBar.High;
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!sell && CrossBelow(k, source, ott)
                            && barHigh >= currentOtt
                            && currentPrice < currentOtt)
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
                        bool stayedBelow = CrossBelow(crossBar, source, ott);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedBelow &= source[k] < ott[k];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: MA eğimi + OTT konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool maFalling = ma[barIndex] < ma[barIndex - slopeLookback];
                        if ((source[barIndex] < ott[barIndex]) && maFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 2);
    public double Percent => GetArgument("Percent", 1.4);
    public MAMethod OttMaMethod => ReadEnum("OttMaMethod", MAMethod.VIDYA);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("Percent", "Yüzde", Percent),
        new("OttMaMethod", "Ott ortalama türü", OttMaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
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
        double.IsFinite(Percent) && Percent > 0 &&
        Enum.IsDefined(OttMaMethod) &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetOTT() => ott;

    public double[] GetMA() => ma;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (ott.Length > 0)
            indicators["OTT"] = ott;
        if (ma.Length > 0)
            indicators[$"MA ({period})"] = ma;
        return indicators;
    }

    #endregion
}

return new SimpleOTTStrategy();
