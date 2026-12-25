using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleRSIStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple RSI Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double oversold;
    private double overbought;
    private PriceSource priceSource;
    private double midline;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] rsi = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        rsi = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        oversold = Oversold;
        overbought = Overbought;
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
        rsi = Indicators.Momentum.RSI(source, period).Values;
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(rsi), rsi));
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
        double currentRSI   = rsi[barIndex];
        double prevRSI      = rsi[barIndex - 1];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentRSI) || double.IsNaN(prevRSI)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Oversold/Overbought kesişimi
                    buy = CrossAbove(barIndex, rsi, oversold);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    buy = CrossAbove(barIndex, rsi, midline);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: RSI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = rsi[barIndex]     - rsi[barIndex - 1];
                        double slopePrev = rsi[barIndex - 1] - rsi[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: RSI konumu
                    buy = rsi[barIndex] > midline;
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double distance = currentRSI - midline;
                    if (distance > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!buy && CrossAbove(k, rsi, oversold)
                            && currentRSI <= oversold + retestBand
                            && currentRSI > oversold)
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
                        bool stayedAbove = CrossAbove(crossBar, rsi, oversold);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedAbove &= rsi[k] > oversold;
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: RSI eğimi + RSI konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool rsiRising = rsi[barIndex] > rsi[barIndex - slopeLookback];
                        if ((rsi[barIndex] > midline) && rsiRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Oversold/Overbought kesişimi
                    sell = CrossBelow(barIndex, rsi, overbought);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    sell = CrossBelow(barIndex, rsi, midline);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: RSI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = rsi[barIndex]     - rsi[barIndex - 1];
                        double slopePrev = rsi[barIndex - 1] - rsi[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: RSI konumu
                    sell = rsi[barIndex] < midline;
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double distance = currentRSI - midline;
                    if (distance < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int k = Math.Max(1, barIndex - retestLookback); k < barIndex; k++)
                    {
                        if (!sell && CrossBelow(k, rsi, overbought)
                            && currentRSI >= overbought - retestBand
                            && currentRSI < overbought)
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
                        bool stayedBelow = CrossBelow(crossBar, rsi, overbought);
                        for (int k = crossBar + 1; k <= barIndex; k++)
                        {
                            stayedBelow &= rsi[k] < overbought;
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: RSI eğimi + RSI konumu
                    if (barIndex >= slopeLookback)
                    {
                        bool rsiFalling = rsi[barIndex] < rsi[barIndex - slopeLookback];
                        if ((rsi[barIndex] < midline) && rsiFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 14);
    public double Oversold => GetArgument("Oversold", 30.0);
    public double Overbought => GetArgument("Overbought", 70.0);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double Midline => GetArgument("Midline", 50.0);
    public double BandThreshold => GetArgument("BandThreshold", 20.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 2.0);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("Oversold", "Aşırı satım", Oversold),
        new("Overbought", "Aşırı alım", Overbought),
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
        double.IsFinite(Oversold) &&
        double.IsFinite(Overbought) &&
        Enum.IsDefined(Source) &&
        double.IsFinite(Midline) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        Oversold < Overbought;

    #endregion

    #region Indicators & Plots

    public double[] GetRSI() => rsi;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (rsi.Length > 0)
            indicators[$"RSI ({period})"] = rsi;
        return indicators;
    }

    #endregion
}

return new SimpleRSIStrategy();
