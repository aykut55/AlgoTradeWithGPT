using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Queries;

// Eşleşmeler akış halinde yazılır. İptalde önceki Current korunur.
public sealed class QueryReport : IDisposable
{
    private readonly RunOutput output;
    private readonly StreamWriter writer;
    private readonly AlgoTrader engine;
    private readonly Trader trader;

    public QueryReport(string home, AlgoTrader engine, Trader trader)
    {
        this.engine = engine;
        this.trader = trader;
        string kind = trader is MultipleTrader ? "multiple" : "single";
        output = new RunOutput(Path.Combine(home, "outputs", "queries", kind));
        Directory.CreateDirectory(output.Pending);
        writer = new StreamWriter(Path.Combine(output.Pending, "Matches.jsonl")) { NewLine = "\r\n" };
        SetWriter(Write);
    }

    private void SetWriter(Action<string, QueryRow>? write)
    {
        if (trader is MultipleTrader group) group.SetQueryOutput(0, write);
        else ((SingleTrader)trader).SetQueryOutput(0, write);
    }

    private void Write(string alias, QueryRow row) =>
        writer.WriteLine(JsonSerializer.Serialize(new { Alias = alias, Row = row }, QueryManager.Options));

    public string Publish(IReadOnlyList<QuerySummary> results)
    {
        writer.Dispose();
        var report = new { output.RunId, engine.SymbolName, engine.SymbolPeriod, Results = results };
        File.WriteAllText(Path.Combine(output.Pending, "Summary.json"),
            JsonSerializer.Serialize(report, QueryManager.Options) + "\r\n");
        QueryMatchTable.Write(output.Pending, results, engine);
        output.Publish();
        return output.Current;
    }

    public void Dispose()
    {
        SetWriter(null);
        writer.Dispose();
        output.Dispose();
    }
}
