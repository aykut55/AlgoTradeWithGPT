using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleComboStrategyRule003 : StrategyBase
{
    #region Identity

    public override string Name => "Simple Combo Strategy Rule003 (MACD + SuperTrend)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int macdFastPeriod;
    private int macdSlowPeriod;
    private int macdSignalPeriod;
    private int superTrendPeriod;
    private double superTrendMultiplier;
    private int firstSignalBarIndex;
    private double[] macd = Array.Empty<double>();
    private double[] macdSignal = Array.Empty<double>();
    private double[] superTrend = Array.Empty<double>();
    private double[] close = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        macd = Array.Empty<double>();
        macdSignal = Array.Empty<double>();
        superTrend = Array.Empty<double>();
        close = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        macdFastPeriod = MacdFastPeriod;
        macdSlowPeriod = MacdSlowPeriod;
        macdSignalPeriod = MacdSignalPeriod;
        superTrendPeriod = SuperTrendPeriod;
        superTrendMultiplier = SuperTrendMultiplier;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = Math.Max(macdSlowPeriod + macdSignalPeriod, superTrendPeriod);

        close = Indicators.GetClosePrices();
        var macdResult = Indicators.Momentum.MACD(close, macdFastPeriod, macdSlowPeriod, macdSignalPeriod);
        macd       = macdResult.MACD;
        macdSignal = macdResult.Signal;
        superTrend = Indicators.Trend.SuperTrend(superTrendPeriod, superTrendMultiplier).SuperTrend;
        CheckSeries(barCount,
            (nameof(macd), macd),
            (nameof(macdSignal), macdSignal),
            (nameof(superTrend), superTrend),
            (nameof(close), close));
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
        bool buyLevel      = BuyLevel(barIndex);
        bool sellLevel     = SellLevel(barIndex);
        bool prevBuyLevel  = BuyLevel(barIndex - 1);
        bool prevSellLevel = SellLevel(barIndex - 1);

        if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (buyModeIndex == 0)
            {
                // 0: Koşul sürdüğü sürece sinyal üret
                buy = buyLevel;
            }
            else
            {
                buy = buyLevel && !prevBuyLevel;
            }
        }

        if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (sellModeIndex == 0)
            {
                // 0: Koşul sürdüğü sürece sinyal üret
                sell = sellLevel;
            }
            else
            {
                sell = sellLevel && !prevSellLevel;
            }
        }
        return ResolveSignals(barIndex, buy, sell);
    }

    private bool BuyLevel(int i)  => (macd[i] > macdSignal[i]) && (superTrend[i] < close[i]);
    private bool SellLevel(int i) => (macd[i] < macdSignal[i]) && (superTrend[i] > close[i]);

    #endregion

    #region Parameters

    public int MacdFastPeriod => GetArgument("MacdFastPeriod", 12);
    public int MacdSlowPeriod => GetArgument("MacdSlowPeriod", 26);
    public int MacdSignalPeriod => GetArgument("MacdSignalPeriod", 9);
    public int SuperTrendPeriod => GetArgument("SuperTrendPeriod", 10);
    public double SuperTrendMultiplier => GetArgument("SuperTrendMultiplier", 3.0);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("MacdFastPeriod", "Macd Fast periyodu", MacdFastPeriod, 1, 1000000),
        new("MacdSlowPeriod", "Macd Slow periyodu", MacdSlowPeriod, 1, 1000000),
        new("MacdSignalPeriod", "Macd Signal periyodu", MacdSignalPeriod, 1, 1000000),
        new("SuperTrendPeriod", "Super Trend periyodu", SuperTrendPeriod, 1, 1000000),
        new("SuperTrendMultiplier", "Super Trend Multiplier", SuperTrendMultiplier),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        MacdFastPeriod >= 1 && MacdFastPeriod <= 1000000 &&
        MacdSlowPeriod >= 1 && MacdSlowPeriod <= 1000000 &&
        MacdSignalPeriod >= 1 && MacdSignalPeriod <= 1000000 &&
        SuperTrendPeriod >= 1 && SuperTrendPeriod <= 1000000 &&
        double.IsFinite(SuperTrendMultiplier) && SuperTrendMultiplier > 0 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        MacdFastPeriod < MacdSlowPeriod;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (macd.Length > 0)
            indicators["MACD"] = macd;
        if (macdSignal.Length > 0)
            indicators["MACDSignal"] = macdSignal;
        if (superTrend.Length > 0)
            indicators["SuperTrend"] = superTrend;
        return indicators;
    }

    #endregion
}

return new SimpleComboStrategyRule003();
