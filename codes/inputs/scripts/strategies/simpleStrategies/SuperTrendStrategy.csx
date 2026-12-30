using AlgoTrade.Core.Trading.Traders;

public sealed class SuperTrendStrategy : StrategyBase
{
    #region Identity

    public override string Name => "SuperTrendStrategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.24 22:39:30";

    #endregion

    #region Fields

    private int _period;
    private double[] _trend = Array.Empty<double>();
    private double[] _direction = Array.Empty<double>();

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        _period = 0;
        _trend = Array.Empty<double>();
        _direction = Array.Empty<double>();
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        _period = Period;
        var result = Indicators.Trend.SuperTrend(_period, Multiplier);
        if (result.SuperTrend.Length != bars.Count || result.Direction.Length != bars.Count)
            throw new InvalidOperationException($"SuperTrend seri uzunlukları uyuşmuyor (barCount={bars.Count}, trend={result.SuperTrend.Length}, direction={result.Direction.Length}).");
        _trend = result.SuperTrend;
        _direction = Array.ConvertAll(result.Direction, value => (double)value);
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        return EvaluateSignals(barIndex);
    }

    protected override void OnTerminate() => OnReset();

    #endregion

    #region Filters

    // Gün, saat ve seans kuralları StrategyBase'ten gelir. Özel kurallar burada override edilebilir.

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        var signals = Trader.Signals;
        bool ready = barIndex >= _period;
        bool buy = ready && buyModeIndex == 0 && signals.BuyEnabled &&
                   EntryConditions.TrendTurn(_direction[barIndex - 1], _direction[barIndex], true);
        bool sell = ready && sellModeIndex == 0 && signals.SellEnabled &&
                    EntryConditions.TrendTurn(_direction[barIndex - 1], _direction[barIndex], false);

        CaptureRawStrategySignal(buy, sell);
        TradeSignals exit = TradeSignals.None;
        if (IsExitManagedByStrategy && Position.IsOpen)
        {
            exit = EvaluateConfiguredExit(barIndex);
        }

        bool flat = false;
        if (IsFilterManagedByStrategy)
        {
            bool session = signals.SessionEndFilterEnabled && sessionEndFilterModeIndex == 0 && Trader.SessionEnded;
            bool day = !IsTradingDay(Trader.BarCloseTime);
            bool time = !IsTradingTime(Trader.BarCloseTime);
            if (session || day || time)
            {
                buy = sell = false;
                flat = signals.FlatEnabled;
                Trader.ReportStrategyBlock(session ? EntryBlockReason.EndOfSession : day ? EntryBlockReason.Day : EntryBlockReason.Time);
            }
            else if (buy && longFilterModeIndex == 0 && !TradeParams.EnableLong)
            {
                buy = false;
                flat = signals.FlatEnabled && Position.Type == PositionType.Short;
                Trader.ReportStrategyBlock(EntryBlockReason.LongDisabled);
            }
            else if (sell && shortFilterModeIndex == 0 && !TradeParams.EnableShort)
            {
                sell = false;
                flat = signals.FlatEnabled && Position.Type == PositionType.Long;
                Trader.ReportStrategyBlock(EntryBlockReason.ShortDisabled);
            }
        }

        TradeSignals signal = TradeSignals.None;
        if (!ready && signals.SkipEnabled && skipModeIndex == 0)
            signal = TradeSignals.Skip;
        else if (flat)
            signal = TradeSignals.Flat;
        else if (exit != TradeSignals.None)
            signal = exit;
        else if (buy)
            signal = TradeSignals.Buy;
        else if (sell)
            signal = TradeSignals.Sell;

        return signal;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 10);
    public double Multiplier => GetArgument("Multiplier", 3.0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 10000),
        new("Multiplier", "Çarpan", Multiplier, 0.001, 1000),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() && Period is >= 1 and <= 10000 && Multiplier is >= 0.001 and <= 1000;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators() =>
        new() { ["SuperTrend"] = _trend };

    public override IReadOnlyList<StrategyPlot> GetPlotSeries() =>
        new StrategyPlot[] { new("SuperTrend yönü", "Yön", _direction, IsSignal: true) };

    #endregion
}

return new SuperTrendStrategy();
