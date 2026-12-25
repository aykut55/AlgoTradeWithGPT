using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleComboStrategyRule001 : StrategyBase
{
    #region Identity

    public override string Name => "Simple Combo Strategy Rule001 (MA1 x MA2)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int ma1Period;
    private int ma2Period;
    private int firstSignalBarIndex;
    private double[] ma1 = Array.Empty<double>();
    private double[] ma2 = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        ma1 = Array.Empty<double>();
        ma2 = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        ma1Period = Ma1Period;
        ma2Period = Ma2Period;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = Math.Max(ma1Period, ma2Period);

        var closes = Indicators.GetClosePrices();
        ma1 = Indicators.MA.SMA(closes, ma1Period);
        ma2 = Indicators.MA.SMA(closes, ma2Period);
        CheckSeries(barCount,
            (nameof(ma1), ma1),
            (nameof(ma2), ma2));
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
        bool buyLevel      = (ma1[barIndex] > ma2[barIndex]);
        bool sellLevel     = (ma1[barIndex] < ma2[barIndex]);
        bool prevBuyLevel  = (ma1[barIndex - 1] > ma2[barIndex - 1]);
        bool prevSellLevel = (ma1[barIndex - 1] < ma2[barIndex - 1]);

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

    #endregion

    #region Parameters

    public int Ma1Period => GetArgument("Ma1Period", 5);
    public int Ma2Period => GetArgument("Ma2Period", 8);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Ma1Period", "Ma1Period", Ma1Period, 1, 1000000),
        new("Ma2Period", "Ma2Period", Ma2Period, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Ma1Period >= 1 && Ma1Period <= 1000000 &&
        Ma2Period >= 1 && Ma2Period <= 1000000 &&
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
        return indicators;
    }

    #endregion
}

return new SimpleComboStrategyRule001();
