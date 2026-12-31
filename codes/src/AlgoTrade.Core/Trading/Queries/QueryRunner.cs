namespace AlgoTrade.Core.Trading.Queries;

internal sealed class QueryRunner(IQuery query)
{
    public IQuery Query => query;
    public QueryRow Current => current ?? throw new InvalidOperationException("Sorgu henüz çalıştırılmadı.");
    public int ReportFrom { get; set; }
    public Action<string, QueryRow>? WriteMatch { get; set; }
    public Action<QueryRow>? Plot { get; set; }
    private int bars, ready, matches;
    private QueryRow? first, last, current;
    public QuerySummary Summary => new(query.Alias, query.Schema, bars, ready, matches, first, last, current);

    public void Reset()
    {
        ClearSummary();
        query.Reset();
    }

    public void ClearSummary()
    {
        bars = ready = matches = 0;
        first = last = current = null;
    }

    public void Run(in QueryContext context)
    {
        var result = query.Run(context);
        var row = new QueryRow(context.Index, context.Bar.DateTime, context.Bar.Close,
            result, context.StrategySignal, context.AppliedCommand);
        current = row;
        if (Plot != null) Plot(row);
        if (row.Index >= ReportFrom) bars++;
        if (row.Index >= ReportFrom && result.Ready) ready++;
        if (row.Index >= ReportFrom && result.Matched)
        {
            matches++;
            first ??= row;
            last = row;
            if (WriteMatch != null) WriteMatch(query.Alias, row);
        }
    }
}
