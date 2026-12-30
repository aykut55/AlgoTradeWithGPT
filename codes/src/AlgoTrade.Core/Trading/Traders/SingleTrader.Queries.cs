using AlgoTrade.Core.Trading.Queries;

namespace AlgoTrade.Core.Trading.Traders;

public partial class SingleTrader
{
    private QueryRunner[] _queries = [];
    internal QueryRow CurrentQuery => _queries[0].Current;
    public TraderRunMode RunMode { get; private set; }
    public IReadOnlyList<QuerySummary> QuerySummaries => _queries.Select(q => q.Summary).ToArray();

    internal void SetQueryOutput(int first, Action<string, QueryRow>? onMatch)
    {
        foreach (var runner in _queries)
        {
            runner.ReportFrom = first;
            runner.WriteMatch = onMatch;
        }
    }

    public void SetQuery(IQuery query, TraderRunMode mode = TraderRunMode.QueryOnly) =>
        SetQueries([query], mode);

    public void SetQueries(IEnumerable<IQuery> queries, TraderRunMode mode = TraderRunMode.QueryOnly)
    {
        ArgumentNullException.ThrowIfNull(queries);
        var items = queries.ToArray();
        if (!Enum.IsDefined(mode) || (mode == TraderRunMode.StrategyOnly) != (items.Length == 0))
            throw new ArgumentException("Çalışma modu ve sorgu listesi uyumsuz.");
        if (items.Any(q => q == null || string.IsNullOrWhiteSpace(q.Alias)) ||
            items.Select(q => q.Alias).Distinct(StringComparer.OrdinalIgnoreCase).Count() != items.Length)
            throw new ArgumentException("Her sorgunun ayrı ve dolu bir adı olmalı.");
        _queries = items.Select(q => new QueryRunner(q)).ToArray();
        RunMode = mode;
    }
}
