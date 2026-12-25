using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleComboStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Combo Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int ruleModeIndex;
    private int firstSignalBarIndex;
    private Dictionary<string, double[]> series = new();
    private bool[] buySignals = Array.Empty<bool>();
    private bool[] sellSignals = Array.Empty<bool>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        series = new();
        buySignals = Array.Empty<bool>();
        sellSignals = Array.Empty<bool>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        ruleModeIndex = RuleModeIndex;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = 1;

        series = BuildSeriesCatalog(Indicators);
        buySignals = new bool[barCount];
        sellSignals = new bool[barCount];
        foreach (var item in series)
            CheckSeries(barCount, (item.Key, item.Value));
        BuildSignals(ruleModeIndex);
        CheckSeries(barCount,
            (nameof(buySignals), buySignals),
            (nameof(sellSignals), sellSignals));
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
        double currentPrice = CurrentBar.Close;
        double prevPrice    = Closes[barIndex - 1];

        if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (buyModeIndex == 0)
            {
                // 0: Koşul sürdüğü sürece sinyal üret
                if (buySignals[barIndex])
                    buy = true;
            }
            else
            {
                if (buySignals[barIndex] && !buySignals[barIndex - 1])
                    buy = true;
            }
        }

        if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
        {
            if (sellModeIndex == 0)
            {
                // 0: Koşul sürdüğü sürece sinyal üret
                if (sellSignals[barIndex])
                    sell = true;
            }
            else
            {
                if (sellSignals[barIndex] && !sellSignals[barIndex - 1])
                    sell = true;
            }
        }
        return ResolveSignals(barIndex, buy, sell);
    }

    private static Dictionary<string, double[]> BuildSeriesCatalog(IndicatorManager ind)
    {
        var closes = ind.GetClosePrices();
        var rsi  = ind.Momentum.RSI(closes, 14);
        var macd = ind.Momentum.MACD(closes, 12, 26, 9);
        var st   = ind.Trend.SuperTrend(10, 3.0);
        return new Dictionary<string, double[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["MA5"]        = ind.MA.SMA(closes, 5),
            ["MA8"]        = ind.MA.SMA(closes, 8),
            ["MA13"]       = ind.MA.SMA(closes, 13),
            ["MA21"]       = ind.MA.SMA(closes, 21),
            ["MA34"]       = ind.MA.SMA(closes, 34),
            ["MA55"]       = ind.MA.SMA(closes, 55),
            ["MA86"]       = ind.MA.SMA(closes, 86),
            ["RSI"]        = rsi.Values,
            ["MACD"]       = macd.MACD,
            ["MACDSignal"] = macd.Signal,
            ["SuperTrend"] = st.SuperTrend,
            ["Close"]      = closes,
        };
    }
    private void BuildSignals(int ruleModeIndex)
    {
        if (ruleModeIndex == 0)
        {
            var ma5 = series["MA5"];
            var ma8 = series["MA8"];
            for (int i = 0; i < barCount; i++)
            {
                buySignals[i]  = (ma5[i] > ma8[i]);
                sellSignals[i] = (ma5[i] < ma8[i]);
            }
        }
        else if (ruleModeIndex == 1)
        {
            var ma5  = series["MA5"];
            var ma8  = series["MA8"];
            var ma13 = series["MA13"];
            var rsi  = series["RSI"];
            for (int i = 0; i < barCount; i++)
            {
                bool rsiUp   = i >= 3 && rsi[i - 3] > rsi[i - 1];
                bool rsiDown = i >= 3 && rsi[i - 3] < rsi[i - 1];
                buySignals[i]  = (ma5[i] > ma8[i]) && (ma8[i] > ma13[i]) && rsiUp;
                sellSignals[i] = (ma5[i] < ma8[i]) && (ma8[i] < ma13[i]) && rsiDown;
            }
        }
        else if (ruleModeIndex == 2)
        {
            var macd       = series["MACD"];
            var macdSignal = series["MACDSignal"];
            var superTrend = series["SuperTrend"];
            var close      = series["Close"];
            for (int i = 0; i < barCount; i++)
            {
                buySignals[i]  = (macd[i] > macdSignal[i]) && (superTrend[i] < close[i]);
                sellSignals[i] = (macd[i] < macdSignal[i]) && (superTrend[i] > close[i]);
            }
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(ruleModeIndex), $"ruleModeIndex {ruleModeIndex} gecersiz (0-2 arasinda olmali).");
        }
    }

    #endregion

    #region Parameters

    public int RuleModeIndex => GetArgument("RuleModeIndex", 0);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("RuleModeIndex", "Kural indeksi", RuleModeIndex, 0, 2),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        RuleModeIndex >= 0 && RuleModeIndex <= 2 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators() => new(series);

    #endregion
}

return new SimpleComboStrategy();
