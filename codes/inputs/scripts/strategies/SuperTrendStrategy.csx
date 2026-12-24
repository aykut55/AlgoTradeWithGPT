using AlgoTrade.Core.Trading.Traders;

public sealed class SuperTrendStrategy : StrategyBase
{
    private double[] _trend = Array.Empty<double>();
    private double[] _direction = Array.Empty<double>();

    public int Period => GetArgument("Period", 10);
    public double Multiplier => GetArgument("Multiplier", 3.0);

    public override IReadOnlyList<StrategyParameter> GetParameters() => new StrategyParameter[]
    {
        new("Period", "Periyot", Period, 1, 10000),
        new("Multiplier", "Çarpan", Multiplier, 0.001, 1000)
    };

    public override bool IsValidParameterCombination() =>
        Period is >= 1 and <= 10000 && Multiplier is >= 0.001 and <= 1000;

    public override Dictionary<string, double[]> GetPlotIndicators() =>
        new() { ["SuperTrend"] = _trend };

    public override IReadOnlyList<StrategyPlot> GetPlotSeries() =>
        new StrategyPlot[] { new("SuperTrend yönü", "Yön", _direction, IsSignal: true) };

    public override void Reset()
    {
        _trend = Array.Empty<double>();
        _direction = Array.Empty<double>();
    }

    public override void Init(IReadOnlyList<StockData> bars)
    {
        var result = Indicators.Trend.SuperTrend(Period, Multiplier);
        _trend = result.SuperTrend;
        _direction = Array.ConvertAll(result.Direction, value => (double)value);
    }

    public override bool AllowEntry(PositionType direction, DateTime executionTime) =>
        (!Trader.Signals.DayFilterEnabled || dayFilterModeIndex != 0 || TradeFilter.IsDayAllowed(executionTime)) &&
        (!Trader.Signals.TimeFilterEnabled || timeFilterModeIndex != 0 || TradeFilter.IsTimeAllowed(executionTime));

    public override bool ShouldCloseSession(DateTime barOpen, DateTime barClose) =>
        TradeFilter.IsSessionEnd(barOpen, barClose);

    public override TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
        var signals = Trader.Signals;
        bool ready = barIndex >= Period;
        bool buy = ready && buyModeIndex == 0 && signals.BuyEnabled &&
                   _direction[barIndex - 1] < 0 && _direction[barIndex] > 0;
        bool sell = ready && sellModeIndex == 0 && signals.SellEnabled &&
                    _direction[barIndex - 1] > 0 && _direction[barIndex] < 0;

        TradeSignals exit = TradeSignals.None;
        if (IsExitManagedByStrategy && Position.IsOpen)
        {
            var decision = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams,
                checkTakeProfit: signals.TakeProfitEnabled && takeProfitModeIndex == 0,
                checkStopLoss: signals.StopLossEnabled && stopLossModeIndex == 0);
            if (decision.HasValue)
                exit = decision.Value.Signal;
        }

        bool flat = false;
        if (IsFilterManagedByStrategy)
        {
            bool session = signals.SessionEndFilterEnabled && sessionEndFilterModeIndex == 0 && Trader.SessionEnded;
            bool day = signals.DayFilterEnabled && dayFilterModeIndex == 0 && !TradeFilter.IsDayAllowed(Trader.BarCloseTime);
            bool time = signals.TimeFilterEnabled && timeFilterModeIndex == 0 && !TradeFilter.IsTimeAllowed(Trader.BarCloseTime);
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

    public override void Terminate() => Reset();
}

return new SuperTrendStrategy();
