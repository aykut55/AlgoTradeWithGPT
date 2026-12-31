using AlgoTrade.Core.Trading.Queries;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Traders;

public sealed partial class MultipleTrader
{
    private QueryGroup _queryGroup = null!;
    private (SingleTrader Observer, SingleTrader? Source)[] _observations = [];
    private SingleTrader _groupObserver = null!;
    private SingleTrader[] _published = [];

    internal void ObserveQueries(AlgoTrader engine, QueryGroup group, JsonElement accounts)
    {
        if (accounts.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Object))
            throw new InvalidDataException("Accounts bir nesne olmalı.");
        if (accounts.ValueKind == JsonValueKind.Object &&
            accounts.EnumerateObject().Any(x => !group.Members.Any(q => q.Alias == x.Name)))
            throw new InvalidDataException("Accounts içinde bilinmeyen sorgu adı.");
        SingleTrader Create(IQuery query)
        {
            var observer = new SingleTrader();
            observer.SetData(Data);
            observer.SetIndicators(engine.Indicators, engine.GetIndicators);
            observer.SetQuery(query);
            return observer;
        }

        _observations = group.Members.Select(q =>
        {
            string name = accounts.ValueKind == JsonValueKind.Object && accounts.TryGetProperty(q.Alias, out var item)
                ? item.GetString() ?? "" : "Main";
            SingleTrader? source = name switch
            {
                "Main" => MainTrader,
                "QueryOnly" => null,
                _ => Children[Enumerable.Range(0, Results.Count).Single(i => Results[i].Id == name)]
            };
            return (Create(q), source);
        }).ToArray();
        var observers = _observations.Select(o => o.Observer).ToArray();
        _published = group.Output == QueryOutput.Consensus ? [] : observers;
        _accounts = [.. _accounts, .. observers];
        if (group.Output != QueryOutput.Independent)
        {
            var combined = new GroupQuery(observers, group.Rule);
            combined.Configure("Group", JsonSerializer.SerializeToElement(new { }));
            _groupObserver = Create(combined);
            _accounts = [.. _accounts, _groupObserver];
            _published = [.. _published, _groupObserver];
        }
    }

    private void RunObservers(int index, bool first, bool last)
    {
        foreach (var (observer, source) in _observations)
            observer.Observe(new QueryContext(index, Data.Bars[index], first, last,
                source?.StrategySignal, source?.AppliedCommand));
        if (_groupObserver != null)
            _groupObserver.Observe(new QueryContext(index, Data.Bars[index], first, last,
                MainTrader.StrategySignal, MainTrader.AppliedCommand));
    }

    public IReadOnlyList<QuerySummary> QuerySummaries
    {
        get
        {
            List<QuerySummary> summaries = [];
            if (_queryGroup != null)
            {
                if (_queryGroup.Output != QueryOutput.Consensus)
                    foreach (var child in Children) summaries.AddRange(child.QuerySummaries);
                if (_queryGroup.Output != QueryOutput.Independent)
                    summaries.AddRange(MainTrader.QuerySummaries);
            }
            else
                foreach (var observer in _published) summaries.AddRange(observer.QuerySummaries);
            return summaries;
        }
    }

    internal void SetQueryOutput(int first, Action<string, QueryRow>? onMatch, Action<QueryRow>? plot = null)
    {
        if (_queryGroup == null)
        {
            foreach (var observer in _published) observer.SetQueryOutput(first, onMatch, plot);
        }
        else
        {
            if (_queryGroup.Output != QueryOutput.Consensus)
                foreach (var child in Children) child.SetQueryOutput(first, onMatch, plot);
            if (_queryGroup.Output != QueryOutput.Independent) MainTrader.SetQueryOutput(first, onMatch, plot);
        }
    }

    internal void ConfigureQueries(AlgoTrader engine, QueryGroup group)
    {
        _queryGroup = group;
        SetData(engine.GetData());
        _parallel.MaxDegreeOfParallelism = 1;
        void Bind(SingleTrader trader, IQuery query)
        {
            trader.SetData(Data);
            trader.SetIndicators(engine.Indicators, engine.GetIndicators);
            trader.SetQuery(query);
        }
        Children = group.Members.Select(query =>
        {
            var child = new SingleTrader();
            Bind(child, query);
            return child;
        }).ToArray();
        if (group.Output == QueryOutput.Independent) _accounts = Children.ToArray();
        else
        {
            var combined = new GroupQuery(Children, group.Rule);
            combined.Configure("Group", JsonSerializer.SerializeToElement(new { }));
            Bind(MainTrader, combined);
            _accounts = [.. Children, MainTrader];
        }
    }
}
