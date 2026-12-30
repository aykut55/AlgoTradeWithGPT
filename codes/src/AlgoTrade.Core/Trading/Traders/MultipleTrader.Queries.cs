using AlgoTrade.Core.Trading.Queries;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Traders;

public sealed partial class MultipleTrader
{
    private QueryGroup _queryGroup = null!;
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
            return summaries;
        }
    }

    internal void SetQueryOutput(int first, Action<string, QueryRow>? onMatch)
    {
        if (_queryGroup.Output != QueryOutput.Consensus)
            foreach (var child in Children) child.SetQueryOutput(first, onMatch);
        if (_queryGroup.Output != QueryOutput.Independent) MainTrader.SetQueryOutput(first, onMatch);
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
