using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleComboStrategyRule002 : StrategyBase
{
    #region Identity

    public override string Name => "Simple Combo Strategy Rule002 (MA1>MA2>MA3 + RSI)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int ma1Period;
    private int ma2Period;
    private int ma3Period;
    private int rsiPeriod;
    private int firstSignalBarIndex;
    private double[] ma1 = Array.Empty<double>();
    private double[] ma2 = Array.Empty<double>();
    private double[] ma3 = Array.Empty<double>();
    private double[] rsi = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        ma1 = Array.Empty<double>();
        ma2 = Array.Empty<double>();
        ma3 = Array.Empty<double>();
        rsi = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        ma1Period = Ma1Period;
        ma2Period = Ma2Period;
        ma3Period = Ma3Period;
        rsiPeriod = RsiPeriod;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = Math.Max(3, Math.Max(Math.Max(ma1Period, ma2Period), Math.Max(ma3Period, rsiPeriod)));

        var closes = Indicators.GetClosePrices();
        ma1 = Indicators.MA.SMA(closes, ma1Period);
        ma2 = Indicators.MA.SMA(closes, ma2Period);
        ma3 = Indicators.MA.SMA(closes, ma3Period);
        rsi = Indicators.Momentum.RSI(closes, rsiPeriod).Values;
        CheckSeries(barCount,
            (nameof(ma1), ma1),
            (nameof(ma2), ma2),
            (nameof(ma3), ma3),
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

    private bool BuyLevel(int i) => i >= 3 && (ma1[i] > ma2[i]) && (ma2[i] > ma3[i]) && rsi[i - 3] > rsi[i - 1];
    private bool SellLevel(int i) => i >= 3 && (ma1[i] < ma2[i]) && (ma2[i] < ma3[i]) && rsi[i - 3] < rsi[i - 1];

    #endregion

    #region Parameters

    public int Ma1Period => GetArgument("Ma1Period", 5);
    public int Ma2Period => GetArgument("Ma2Period", 8);
    public int Ma3Period => GetArgument("Ma3Period", 13);
    public int RsiPeriod => GetArgument("RsiPeriod", 14);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Ma1Period", "Ma1Period", Ma1Period, 1, 1000000),
        new("Ma2Period", "Ma2Period", Ma2Period, 1, 1000000),
        new("Ma3Period", "Ma3Period", Ma3Period, 1, 1000000),
        new("RsiPeriod", "Rsi periyodu", RsiPeriod, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Ma1Period >= 1 && Ma1Period <= 1000000 &&
        Ma2Period >= 1 && Ma2Period <= 1000000 &&
        Ma3Period >= 1 && Ma3Period <= 1000000 &&
        RsiPeriod >= 1 && RsiPeriod <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (ma1.Length > 0)
            indicators["MA1"] = ma1;
        if (ma2.Length > 0)
            indicators["MA2"] = ma2;
        if (ma3.Length > 0)
            indicators["MA3"] = ma3;
        if (rsi.Length > 0)
            indicators["RSI"] = rsi;
        return indicators;
    }

    #endregion
}

return new SimpleComboStrategyRule002();
