using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleMACDStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple MACD Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int fastPeriod;
    private int slowPeriod;
    private int signalPeriod;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] macd = Array.Empty<double>();
    private double[] signal = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        macd = Array.Empty<double>();
        signal = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        fastPeriod = FastPeriod;
        slowPeriod = SlowPeriod;
        signalPeriod = SignalPeriod;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        retestBand = RetestBand;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = slowPeriod + signalPeriod + 1;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        var macdResult = Indicators.Momentum.MACD(source, fastPeriod, slowPeriod, signalPeriod);
        macd   = macdResult.MACD;
        signal = macdResult.Signal;
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(macd), macd),
            (nameof(signal), signal));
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
        double currentMACD = macd[barIndex];
        double currentSignal = signal[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentMACD) || double.IsNaN(currentSignal)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: MACD-Signal kesişimi
                    buy = CrossAbove(barIndex, macd, signal);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: MACD-zero kesişimi
                    const double zero = 0.0;
                    buy = CrossAbove(barIndex, macd, zero);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: MACD eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = macd[barIndex]     - macd[barIndex - 1];
                        double slopePrev = macd[barIndex - 1] - macd[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: MACD-Signal konumu
                    buy = macd[barIndex] > signal[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Histogram band/uzaklık filtresi
                    double histogram = currentMACD - currentSignal;
                    if (histogram > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!buy && CrossAbove(k, macd, signal)
                            && Math.Abs(currentMACD - currentSignal) <= retestBand
                            && currentMACD > currentSignal)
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
                        bool stayedAbove = CrossAbove(crossBar, macd, signal);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedAbove &= macd[k] > signal[k];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: MACD eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool macdRising = macd[barIndex] > macd[barIndex - slopeLookback];
                        if ((macd[barIndex] > signal[barIndex]) && macdRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: MACD-Signal kesişimi
                    sell = CrossBelow(barIndex, macd, signal);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: MACD-zero kesişimi
                    const double zero = 0.0;
                    sell = CrossBelow(barIndex, macd, zero);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: MACD eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = macd[barIndex]     - macd[barIndex - 1];
                        double slopePrev = macd[barIndex - 1] - macd[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: MACD-Signal konumu
                    sell = macd[barIndex] < signal[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Histogram band/uzaklık filtresi
                    double histogram = currentMACD - currentSignal;
                    if (histogram < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!sell && CrossBelow(k, macd, signal)
                            && Math.Abs(currentMACD - currentSignal) <= retestBand
                            && currentMACD < currentSignal)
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
                        bool stayedBelow = CrossBelow(crossBar, macd, signal);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedBelow &= macd[k] < signal[k];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: MACD eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool macdFalling = macd[barIndex] < macd[barIndex - slopeLookback];
                        if ((macd[barIndex] < signal[barIndex]) && macdFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int FastPeriod => GetArgument("FastPeriod", 12);
    public int SlowPeriod => GetArgument("SlowPeriod", 26);
    public int SignalPeriod => GetArgument("SignalPeriod", 9);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.5);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 0.1);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("FastPeriod", "Hızlı periyot", FastPeriod, 1, 1000000),
        new("SlowPeriod", "Yavaş periyot", SlowPeriod, 1, 1000000),
        new("SignalPeriod", "Sinyal periyodu", SignalPeriod, 1, 1000000),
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
        FastPeriod >= 1 && FastPeriod <= 1000000 &&
        SlowPeriod >= 1 && SlowPeriod <= 1000000 &&
        SignalPeriod >= 1 && SignalPeriod <= 1000000 &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        FastPeriod < SlowPeriod;

    #endregion

    #region Indicators & Plots

    public double[] GetMACDLine() => macd;

    public double[] GetSignalLine() => signal;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (macd.Length > 0) indicators["MACD"] = macd;
        if (signal.Length > 0) indicators["Signal"] = signal;
        return indicators;
    }

    #endregion
}

return new SimpleMACDStrategy();
