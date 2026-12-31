using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

// Bir sanal işlem en çok bir teyitli emir üretebilir. Gerçek stop sonrası aynı işlem tekrar açılmaz.
internal sealed class ConfirmationStrategy : StrategyBase
{
    internal readonly record struct Frame(PositionType Type, int EntryBarIndex, double EntryPrice, double Quantity, bool Closing);

    internal static Frame Capture(SingleTrader source)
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
        return new(position.Type, position.EntryBarIndex, position.EntryPrice, position.Quantity, closing);
    }

    private readonly Func<int, Frame> read;
    private readonly ConfirmedSettings defaults;
    private ConfirmedSettings settings;
    private readonly IReadOnlyList<StockData> sourceBars;

    internal ConfirmationStrategy(SingleTrader source, ConfirmedSettings rules)
        : this(source.Data.Bars, rules, i =>
        {
            if (source.CurrentBarIndex != i)
                throw new InvalidOperationException("Teyit öncesinde sanal hesap aynı barı işlemeli.");
            return Capture(source);
        }) { }

    internal ConfirmationStrategy(IReadOnlyList<StockData> bars, ConfirmedSettings rules, Func<int, Frame> reader)
    {
        sourceBars = bars;
        defaults = settings = rules;
        read = reader;
    }

    public override IReadOnlyList<StrategyParameter> GetParameters()
    {
        var parameters = new List<StrategyParameter>();
        void Add(string side, EntryRules rules)
        {
            parameters.Add(new(side + ".Trigger", side + " Trigger", rules.Trigger,
                Choices: ["Both", "LossOnly", "ProfitOnly"]));
            if (rules.LossConfirmationThreshold.Rules.Length == 1)
                parameters.Add(new(side + ".LossConfirmationThreshold", side + " LossConfirmationThreshold", rules.LossConfirmationThreshold.Rules[0].Value, double.Epsilon));
            if (rules.ProfitConfirmationThreshold.Rules.Length == 1)
                parameters.Add(new(side + ".ProfitConfirmationThreshold", side + " ProfitConfirmationThreshold", rules.ProfitConfirmationThreshold.Rules[0].Value, double.Epsilon));
            parameters.Add(new(side + ".MaxWaitBars", side + " MaxWaitBars", rules.MaxWaitBars, 0));
        }
        Add("Buy", settings.Buy);
        Add("Sell", settings.Sell);
        return parameters;
    }

    private EntryRules Resolve(string side, EntryRules rules)
    {
        MovementThreshold Threshold(string key, MovementThreshold value) =>
            value.Rules.Length == 1 ? value with
            {
                Rules = [value.Rules[0] with { Value = GetArgument(side + key, value.Rules[0].Value) }]
            } : value;
        return rules with
        {
            Trigger = GetArgument(side + ".Trigger", rules.Trigger),
            LossConfirmationThreshold = Threshold(".LossConfirmationThreshold", rules.LossConfirmationThreshold),
            ProfitConfirmationThreshold = Threshold(".ProfitConfirmationThreshold", rules.ProfitConfirmationThreshold),
            MaxWaitBars = GetArgument(side + ".MaxWaitBars", rules.MaxWaitBars)
        };
    }

    internal Optimization.ConfirmationReference? Reference { get; init; }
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
        settings = defaults with { Buy = Resolve("Buy", defaults.Buy), Sell = Resolve("Sell", defaults.Sell) };
        if (!ReferenceEquals(sourceBars, bars))
            throw new InvalidOperationException("Teyit için aynı barları kullanan ayrı bir sanal hesap gerekli.");
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        Target = Evaluate(barIndex);
        return Target;
    }

    protected override void OnTerminate() { }

    private TradeSignals Evaluate(int i)
    {
        var position = read(i);
        bool closing = position.Closing;
        bool next = Trader.TradeParams.ExecutionMode == ExecutionMode.NextBarOpen;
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
                    double points = (Trader.Data.Bars[i].Close - position.EntryPrice) * (int)position.Type;
                    var barOpen = Trader.Data.Bars[i].DateTime;
                    int period = (int)(Trader.BarCloseTime - barOpen).TotalMinutes;
                    var window = ConfirmationWindow.Check(rules.MaxWaitBars, rules.MaxWaitMinutes, ++observed,
                        Trader.Data.Bars[start].DateTime, barOpen, period, Trader.TradeParams.ExecutionMode);
                    if (window == WindowPoint.Expired) Waiting = 0;
                    string hit = window == WindowPoint.Expired ? "" : AnalysisSettings.EvaluateMovement(
                        rules.Trigger, rules.LossConfirmationThreshold, rules.ProfitConfirmationThreshold, points, position.EntryPrice, position.Quantity);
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
