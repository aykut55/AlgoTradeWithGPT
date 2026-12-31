using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Queries;

// Eşleşmeler akış halinde yazılır. İptalde önceki Current korunur.
public sealed class QueryReport : IDisposable
{
    private readonly RunOutput output;
    private readonly StreamWriter writer;
    private readonly BinaryWriter chart;
    private int previous = -1;
    private readonly AlgoTrader engine;
    private readonly Trader trader;

    public QueryReport(string home, AlgoTrader engine, Trader trader) : this(home, engine, trader, 0, false) { }

    private readonly int first;
    internal QueryReport(string home, AlgoTrader engine, Trader trader, int first, bool replay)
    {
        this.first = first;
        this.engine = engine;
        this.trader = trader;
        string kind = replay ? "replay" : trader is MultipleTrader ? "multiple" : "single";
        output = new RunOutput(Path.Combine(home, "outputs", "queries", kind));
        Directory.CreateDirectory(output.Pending);
        writer = new StreamWriter(Path.Combine(output.Pending, "Matches.jsonl")) { NewLine = "\r\n" };
        chart = new BinaryWriter(new FileStream(Path.Combine(output.Pending, "Chart.bin"), FileMode.CreateNew,
            FileAccess.Write, FileShare.None, 65536));
        SetWriter(Write);
    }

    private void SetWriter(Action<string, QueryRow>? write)
    {
        Action<QueryRow>? plot = write == null ? null : Plot;
        if (trader is MultipleTrader group) group.SetQueryOutput(first, write, plot);
        else ((SingleTrader)trader).SetQueryOutput(first, write, plot);
    }

    // Sıralı sorgu hesapları aynı bar için OHLC'yi yalnızca bir kez kaydeder.
    private void Plot(QueryRow row)
    {
        if (row.Index != previous)
        {
            if (row.Index != previous + 1) throw new InvalidDataException("Sorgu bar sırası bozuk.");
            previous = row.Index;
            var bar = engine.Bars[row.Index];
            chart.Write(bar.DateTime.Ticks);
            chart.Write(bar.Open);
            chart.Write(bar.High);
            chart.Write(bar.Low);
            chart.Write(bar.Close);
        }
        chart.Write(row.Result.Ready ? row.Result.First : double.NaN);
        chart.Write(row.Result.Ready ? row.Result.Second : double.NaN);
    }

    private void Write(string alias, QueryRow row) =>
        writer.WriteLine(JsonSerializer.Serialize(new { Alias = alias, Row = row }, QueryManager.Options));

    public string Publish(IReadOnlyList<QuerySummary> results)
    {
        writer.Dispose();
        chart.Flush();
        var bars = engine.Bars;
        if (chart.BaseStream.Position != (40L + 16L * results.Count) * bars.Count)
            throw new InvalidDataException("Sorgu grafiğinin bar sayısı tutarsız.");
        chart.Dispose();
        var report = new QueryArchive.Summary(output.RunId, engine.SymbolName, engine.SymbolPeriod,
            results.ToArray(), bars.Count, bars.Count > 0 ? bars[0].DateTime : null,
            bars.Count > 0 ? bars[^1].DateTime : null, 1);
        File.WriteAllText(Path.Combine(output.Pending, "Summary.json"),
            JsonSerializer.Serialize(report, QueryManager.Options) + "\r\n");
        QueryMatchTable.Write(output.Pending, output.Pending, report);
        output.Publish();
        return output.Current;
    }

    public void Dispose()
    {
        SetWriter(null);
        chart.Dispose();
        writer.Dispose();
        output.Dispose();
    }
}
