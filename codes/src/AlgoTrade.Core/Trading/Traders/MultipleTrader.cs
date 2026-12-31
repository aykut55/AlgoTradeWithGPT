using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Queries;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

public readonly record struct GroupBarDecision(TradeSignals Consensus, TradeSignals Target, TradeSignals Blocked,
    int Buy, int Sell, int Flat, TradeSignals Exit, bool SessionClose);

public sealed partial class MultipleTrader : Trader
{
    private MultipleTraderProfile _profile = null!;
    private Func<IConsensusStrategy> _createConsensus = null!;
    private IConsensusStrategy _consensus = null!;
    private SingleTrader[] _accounts = [];
    private int _started;
    private bool _ready;
    private readonly ReEntryGate _reEntry = new();
    private bool _rawVotes;
    private List<GroupBarDecision> _decisions = [];
    public IReadOnlyList<GroupBarDecision> Decisions => _decisions;
    public bool UsesRawVotes => _rawVotes;
    private readonly ParallelOptions _parallel = new();

    public int ProfileId => _queryGroup != null ? 0 : _profile.Id;
    public string Name => _queryGroup != null ? "Multiple Query" : _profile.Name;
    public int WorkerCount => _parallel.MaxDegreeOfParallelism;
    public IReadOnlyList<SingleTrader> Children { get; private set; } = [];
    public IReadOnlyList<ChildResult> Results { get; private set; } = [];
    public SingleTrader MainTrader { get; } = new();
    public ConsensusDecision LastDecision { get; private set; }
    public Position Position => MainTrader.Position;
    public TradeHistory TradeHistory => MainTrader.TradeHistory;
    public TraderLists Lists => MainTrader.Lists;
    public Statistics Statistics => MainTrader.Statistics;
    public Performances Performances => MainTrader.Performances;
    public Metrics Metrics => MainTrader.Metrics;
    public int ProcessedBarCount => _queryGroup != null ? Children[0].ProcessedBarCount : MainTrader.ProcessedBarCount;

    internal void Configure(AlgoTrader engine) =>
        Configure(engine, AppConfigLoader.ReadMultipleTrader(engine.Settings, engine.SymbolName));

    internal void Configure(AlgoTrader engine, MultipleTraderProfile profile, Func<IConsensusStrategy>? consensus = null)
    {
        _profile = profile;
        _parallel.MaxDegreeOfParallelism = _profile.Workers;
        _rawVotes = _profile.ConsensusArgs.TryGetProperty("Source", out var source) &&
                    source.ValueKind == System.Text.Json.JsonValueKind.String && source.GetString() == "RawStrategySignal";
        _createConsensus = consensus ?? ConsensusLoader.Compile(_profile.ConsensusFile);
        SetData(engine.GetData());

        void Bind(SingleTrader trader, AccountProfile account)
        {
            trader.Reports = account.Reports;
            trader.ValidateTrader = engine.Settings.ValidateTrader;
            trader.SetData(Data);
            trader.SetIndicators(engine.Indicators, engine.GetIndicators);
            trader.SetTradeParams(account.Parameters.Copy());
        }

        var children = new List<SingleTrader>();
        var results = new List<ChildResult>();
        foreach (var child in _profile.Children)
        {
            var trader = new SingleTrader();
            Bind(trader, child.Account);
            var factory = engine.StrategyManager.Load(child.File, child.Arguments);
            trader.SetStrategy(factory());
            children.Add(trader);
            results.Add(new ChildResult(child.Id, child.Name, trader));
        }
        Bind(MainTrader, _profile.Main);
        SetTradeParams(MainTrader.TradeParams);
        Children = children.AsReadOnly();
        Results = results.AsReadOnly();
        _accounts = [.. children, MainTrader];
    }

    public SingleTraderBinary CreateViewerSnapshot(int account, AppSettings settings)
    {
        var trader = MainTrader;
        var profile = settings with
        {
            StrategyFile = _profile.ConsensusFile,
            StrategyId = Path.GetFileNameWithoutExtension(_profile.ConsensusFile),
            StrategyArgs = _profile.ConsensusArgs,
            StrategyVersion = "",
            StrategyVersionName = ""
        };
        if (account != 0)
        {
            trader = Children[account - 1];
            var child = _profile.Children[account - 1];
            profile = settings with
            {
                StrategyFile = child.File, StrategyId = child.StrategyId, StrategyArgs = child.Arguments,
                StrategyVersion = child.Version, StrategyVersionName = child.VersionName
            };
        }
        return new SingleTraderBinary(trader, profile, cacheable: false);
    }

    public override void Reset()
    {
        EndConsensus();
        _started = 0;
        LastDecision = default;
        _reEntry.Reset();
        _decisions.Clear();
        foreach (var trader in _accounts)
            trader.Reset();
    }

    public override void Init()
    {
        if (_accounts.Length == 0 || Data.Bars.Count == 0)
            throw new InvalidOperationException("Configure MultipleTrader before Init.");
        EndConsensus();
        _started = 0;
        LastDecision = default;
        _reEntry.Reset();
        _decisions.Clear();
        if (_queryGroup == null) _decisions.EnsureCapacity(Data.Bars.Count);
        foreach (var trader in _accounts)
        {
            _started++;
            trader.Init();
        }
        if (_queryGroup == null)
        {
            MainTrader.Lists.StrategyName = Path.GetFileNameWithoutExtension(_profile.ConsensusFile);
            _consensus = _createConsensus();
            _consensus.Init(_profile.ConsensusArgs, Children.Count);
        }
        _ready = true;
    }

    public override void Run(int barIndex, bool isFirstBar, bool isLastBar) =>
        RunOneStep(barIndex, isFirstBar, isLastBar);

    public void RunOneStep(int barIndex) =>
        RunOneStep(barIndex, ProcessedBarCount == 0, barIndex == Data.Bars.Count - 1);

    private void RunOneStep(int barIndex, bool first, bool last)
    {
        if (!_ready)
            throw new InvalidOperationException("MultipleTrader is not initialized or the run has finished.");

        void Step(int index)
        {
            try
            {
                Children[index].RunOneStep(barIndex, first, last);
            }
            catch (Exception error)
            {
                string id = _queryGroup == null ? Results[index].Id.ToString() : _queryGroup.Members[index].Alias;
                throw new InvalidOperationException($"Child {id}, bar {barIndex}: {error.Message}", error);
            }
        }

        // Karar yalnızca aynı barın bütün çocuk sonuçları hazır olduğunda alınır.
        _ready = false;
        if (WorkerCount > 1)
            Parallel.For(0, Children.Count, _parallel, Step);
        else
            for (int i = 0; i < Children.Count; i++)
                Step(i);

        if (_queryGroup == null)
        {
            ApplyConsensus(barIndex, first, last);
            if (_observations.Length > 0) RunObservers(barIndex, first, last);
        }
        else if (_queryGroup.Output != QueryOutput.Independent) MainTrader.RunOneStep(barIndex, first, last);
        _ready = !last;
    }

    private void ApplyConsensus(int barIndex, bool first, bool last)
    {
        var context = new ConsensusContext(barIndex, Results);
        var decision = _consensus.EvaluateConsensusSignal(context);
        if (decision.Target is not (TradeSignals.None or TradeSignals.Buy or TradeSignals.Sell or TradeSignals.Flat))
            throw new InvalidDataException($"Invalid consensus target {decision.Target} at bar {barIndex}.");
        int closed = MainTrader.ClosedBeforeStep;
        var target = _reEntry.Apply(decision.Target);
        MainTrader.RunOneStep(barIndex, first, last, target);
        if (TradeHistory.Count > closed && !Position.IsOpen)
            _reEntry.OnClosed(TradeHistory[^1], _profile.ReEntry, decision.Target);
        var votes = context.CountVotes(_rawVotes);
        _decisions.Add(new GroupBarDecision(decision.Target, target, _reEntry.Blocked,
            votes.Buy, votes.Sell, votes.Flat,
            TradeHistory.Count > closed ? TradeHistory[^1].ExitSignal : TradeSignals.None,
            TradeHistory.Count > closed && TradeHistory[^1].AtSessionClose));
        LastDecision = decision;
    }

    private void EndConsensus()
    {
        _ready = false;
        if (_consensus != null)
        {
            var current = _consensus;
            _consensus = null!;
            current.Terminate();
        }
    }

    public override void Terminate()
    {
        List<Exception> errors = [];
        try { EndConsensus(); }
        catch (Exception error) { errors.Add(error); }
        for (int i = 0; i < _started; i++)
        {
            try { _accounts[i].Terminate(); }
            catch (Exception error) { errors.Add(error); }
        }
        _started = 0;
        if (errors.Count > 0)
            throw new AggregateException("MultipleTrader termination failed.", errors);
    }

    internal override void ReleaseRunData()
    {
        foreach (var account in _accounts)
            account.ReleaseRunData();
        base.ReleaseRunData();
    }
}

// Çocukların oyunu değiştirmeden yalnızca ana hesaba gönderilen hedefi sınırlar.
internal sealed class ReEntryGate
{
    private TradeSignals _blocked;
    private ReEntryMode _mode;
    internal TradeSignals Blocked => _blocked;

    internal void Reset()
    {
        _blocked = TradeSignals.None;
        _mode = ReEntryMode.Immediate;
    }

    internal void OnClosed(TradeRecord trade, ReEntrySettings settings, TradeSignals target)
    {
        _mode = trade.ExitSignal switch
        {
            TradeSignals.StopLoss => settings.AfterStopLoss,
            TradeSignals.TakeProfit => settings.AfterTakeProfit,
            TradeSignals.Flat when trade.AtSessionClose => settings.AfterSessionEnd,
            _ => ReEntryMode.Immediate
        };
        _blocked = trade.Direction == PositionType.Long ? TradeSignals.Buy : TradeSignals.Sell;
        // Çıkış barındaki yön değişikliği de geçerli. Aynı barda ikinci emir gönderilmez.
        Observe(target);
    }

    private void Observe(TradeSignals target)
    {
        bool opposite = (target is TradeSignals.Buy or TradeSignals.Sell) && target != _blocked;
        if (_mode == ReEntryMode.Immediate || opposite ||
            (_mode == ReEntryMode.WaitConsensusChange && target == TradeSignals.Flat))
            Reset();
    }

    internal TradeSignals Apply(TradeSignals target)
    {
        if (_blocked != TradeSignals.None)
            Observe(target);
        return target == _blocked ? TradeSignals.None : target;
    }
}
