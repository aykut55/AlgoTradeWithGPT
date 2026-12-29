using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

// Bir sanal işlem en çok bir teyitli emir üretebilir. Gerçek stop sonrası aynı işlem tekrar açılmaz.
internal sealed class ConfirmationStrategy(SingleTrader source, ConfirmedSettings settings) : StrategyBase
{
    private int start = -1;
    private int observed;
    public string State { get; private set; } = "Flat";
    public sbyte Waiting { get; private set; }

    public TradeSignals Target { get; private set; }
    internal override bool ReturnsPositionTarget => true;

    protected override void OnReset()
    {
        start = -1;
        observed = 0;
        State = "Flat";
        Waiting = 0;
        Target = TradeSignals.None;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        OnReset();
        if (ReferenceEquals(source, Trader) || !ReferenceEquals(source.Data.Bars, bars))
            throw new InvalidOperationException("Teyit için aynı barları kullanan ayrı bir sanal hesap gerekli.");
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        if (source.CurrentBarIndex != barIndex)
            throw new InvalidOperationException("Teyit öncesinde sanal hesap aynı barı işlemeli.");

        Target = Evaluate(barIndex);
        return Target;
    }

    protected override void OnTerminate() { }

    private TradeSignals Evaluate(int i)
    {
        var position = source.Position;
        bool next = source.TradeParams.ExecutionMode == ExecutionMode.NextBarOpen;
        bool closing = next && source.LastSignal switch
        {
            TradeSignals.Buy => position.Type == PositionType.Short,
            TradeSignals.Sell => position.Type == PositionType.Long,
            TradeSignals.Flat or TradeSignals.TakeProfit or TradeSignals.StopLoss => true,
            _ => false
        };
        TradeSignals command = TradeSignals.None;
        Waiting = 0;
        if (position.Type == PositionType.Flat || closing)
        {
            if (closing && State == "Waiting") Waiting = (sbyte)position.Type;
            State = "Flat";
            command = TradeSignals.Flat;
        }
        else
        {
            if (start != position.EntryBarIndex)
            {
                start = position.EntryBarIndex;
                observed = 0;
                State = "Waiting";
            }
            if (State == "Waiting")
            {
                Waiting = (sbyte)position.Type;
                if (next || i > start)
                {
                    var rules = position.Type == PositionType.Long ? settings.Buy : settings.Sell;
                    double points = (source.Data.Bars[i].Close - position.EntryPrice) * (int)position.Type;
                    var barOpen = source.Data.Bars[i].DateTime;
                    int period = (int)(source.BarCloseTime - barOpen).TotalMinutes;
                    var window = ConfirmationWindow.Check(rules.MaxWaitBars, rules.MaxWaitMinutes, ++observed,
                        source.Data.Bars[start].DateTime, barOpen, period, source.TradeParams.ExecutionMode);
                    if (window == WindowPoint.Expired) Waiting = 0;
                    string hit = window == WindowPoint.Expired ? "" : AnalysisSettings.EvaluateMovement(
                        rules.Trigger, rules.Adverse, rules.Favorable, points, position.EntryPrice, position.Quantity);
                    if (hit.Length > 0)
                    {
                        State = hit;
                        command = position.Type == PositionType.Long ? TradeSignals.Buy : TradeSignals.Sell;
                    }
                    else if (window != WindowPoint.Inside)
                        State = "Timeout";
                }
            }
        }
        return command;
    }
}
