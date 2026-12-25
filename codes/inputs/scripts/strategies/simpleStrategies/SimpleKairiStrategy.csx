using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleKairiStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Kairi Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double positiveThreshold;
    private double negativeThreshold;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] ma = Array.Empty<double>();
    private double[] kairi = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        ma = Array.Empty<double>();
        kairi = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        positiveThreshold = PositiveThreshold;
        negativeThreshold = NegativeThreshold;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        retestBand = RetestBand;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period + 1;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        ma = Indicators.MA.SMA(source, period);
        kairi = new double[barCount];
        for (int i = 0; i < barCount; i++)
        {
            kairi[i] = (double.IsNaN(ma[i]) || ma[i] == 0) ? double.NaN : ((source[i] - ma[i]) / ma[i]) * 100;
        }
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(ma), ma),
            (nameof(kairi), kairi));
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
        double currentKairi = kairi[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentKairi)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Pozitif/negatif eşik kesişimi
                    buy = CrossAbove(barIndex, kairi, positiveThreshold);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    const double zero = 0.0;
                    buy = CrossAbove(barIndex, kairi, zero);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: Kairi eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = kairi[barIndex]     - kairi[barIndex - 1];
                        double slopePrev = kairi[barIndex - 1] - kairi[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: Kairi konumu
                    buy = kairi[barIndex] > 0.0;
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentKairi > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, kairi, positiveThreshold)
                            && currentKairi <= positiveThreshold + retestBand
                            && currentKairi > positiveThreshold)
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
                        bool stayedAbove = CrossAbove(crossBar, kairi, positiveThreshold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= kairi[m] > positiveThreshold;
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Kairi eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool kairiRising = kairi[barIndex] > kairi[barIndex - slopeLookback];
                        if ((kairi[barIndex] > 0.0) && kairiRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Pozitif/negatif eşik kesişimi
                    sell = CrossBelow(barIndex, kairi, negativeThreshold);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    const double zero = 0.0;
                    sell = CrossBelow(barIndex, kairi, zero);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: Kairi eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = kairi[barIndex]     - kairi[barIndex - 1];
                        double slopePrev = kairi[barIndex - 1] - kairi[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: Kairi konumu
                    sell = kairi[barIndex] < 0.0;
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentKairi < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, kairi, negativeThreshold)
                            && currentKairi >= negativeThreshold - retestBand
                            && currentKairi < negativeThreshold)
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
                        bool stayedBelow = CrossBelow(crossBar, kairi, negativeThreshold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= kairi[m] < negativeThreshold;
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Kairi eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool kairiFalling = kairi[barIndex] < kairi[barIndex - slopeLookback];
                        if ((kairi[barIndex] < 0.0) && kairiFalling) sell = true;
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
    public double PositiveThreshold => GetArgument("PositiveThreshold", 5.0);
    public double NegativeThreshold => GetArgument("NegativeThreshold", -5.0);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 10.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 1.0);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("PositiveThreshold", "Pozitif eşik", PositiveThreshold),
        new("NegativeThreshold", "Negatif eşik", NegativeThreshold),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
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
        double.IsFinite(PositiveThreshold) &&
        double.IsFinite(NegativeThreshold) &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetKairi() => kairi;

    public double[] GetMA() => ma;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (kairi.Length > 0) indicators["Kairi"] = kairi;
        return indicators;
    }

    #endregion
}

return new SimpleKairiStrategy();
