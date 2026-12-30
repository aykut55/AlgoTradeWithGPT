using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Queries;

public enum QueryOutput { Independent, Consensus, Both }
public enum QueryRule { Any, All, Majority }
public sealed record QueryGroup(QueryOutput Output, QueryRule Rule, IReadOnlyList<IQuery> Members);

internal sealed class GroupQuery(IReadOnlyList<SingleTrader> children, QueryRule rule) : QueryBase<QueryParameters>
{
    public override QuerySchema Schema { get; } = new(new("Matches", "Eşleşen"), new("Members", "Toplam"));
    public override bool IsValidParameterCombination() => children.Count > 0;
    protected override void OnInit(QueryIndicators indicators) { }
    protected override void OnReset() { }

    protected override QueryResult OnStep(in QueryContext context)
    {
        int matches = 0, ready = 0;
        var direction = QueryDirection.None;
        for (int i = 0; i < children.Count; i++)
        {
            var row = children[i].CurrentQuery;
            if (row.Index != context.Index) throw new InvalidOperationException("Çocuk sorgu barları farklı.");
            if (row.Result.Ready) ready++;
            if (row.Result.Matched)
            {
                matches++;
                direction |= row.Result.Direction;
            }
        }
        bool allReady = ready == children.Count;
        int minimum = rule switch
        {
            QueryRule.Any => 1,
            QueryRule.All => children.Count,
            QueryRule.Majority => children.Count / 2 + 1,
            _ => throw new InvalidOperationException()
        };
        if (!allReady || matches < minimum) direction = QueryDirection.None;
        else if ((direction & QueryDirection.Mixed) != 0) direction &= QueryDirection.Mixed;
        return new(allReady, direction, !allReady ? "Warmup" : direction.ToString(), matches, children.Count);
    }
}
