using AlgoTrade.Core.Trading.Reports;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Queries;

internal static class QueryMatchTable
{
    private sealed record Match(string Alias, QueryRow Row);
    private static readonly string[] Columns = ["Bar", "Date", "Time", "Query", "Close", "Direction",
        "Reason", "Indicator1", "Value1", "Indicator2", "Value2", "StrategySignal", "AppliedCommand"];

    private static string Text(string value) => value.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');

    private static string Csv(string value)
    {
        if (value.Contains(';') || value.Contains('"'))
            value = "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }

    private static string[] Fields(Match match, QuerySchema schema)
    {
        var row = match.Row;
        var result = row.Result;
        var culture = CultureInfo.InvariantCulture;
        return [
            row.Index.ToString(culture), row.Time.ToString("yyyy-MM-dd", culture), row.Time.ToString("HH:mm:ss", culture),
            Text(match.Alias), row.Close.ToString("0.00##############", culture), result.Direction.ToString(),
            Text(result.Reason), Text(schema.First.Label), result.First.ToString("R", culture),
            Text(schema.Second.Label), result.Second.ToString("R", culture),
            row.StrategySignal.ToString() ?? "", row.AppliedCommand.ToString() ?? ""
        ];
    }

    internal static void Write(string source, string folder, QueryArchive.Summary summary)
    {
        var results = summary.Results;
        var schemas = results.ToDictionary(s => s.Alias, s => s.Schema);
        int[] widths = [7, 10, 8, 12, 10, 9, 12, 12, 14, 12, 14, 14, 14];
        // Sütun genişliklerini tüm dosyadan ölçerken yalnızca bir satırı bellekte tut.
        using var spool = new FileStream(Path.Combine(folder, "Matches.tmp"), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 65536, FileOptions.DeleteOnClose);
        using (var buffer = new StreamWriter(spool, new UTF8Encoding(false), 65536, leaveOpen: true) { NewLine = "\r\n" })
        using (var csv = new StreamWriter(Path.Combine(folder, "Matches.csv")) { NewLine = "\r\n" })
        {
            csv.WriteLine(string.Join(';', Columns));
            foreach (string line in File.ReadLines(Path.Combine(source, "Matches.jsonl")))
            {
                var match = JsonSerializer.Deserialize<Match>(line, QueryManager.Options)
                    ?? throw new InvalidDataException("Geçersiz sorgu eşleşmesi.");
                var fields = Fields(match, schemas[match.Alias]);
                csv.WriteLine(string.Join(';', fields.Select(Csv)));
                fields[1] = fields[1].Replace('-', '.');
                fields[8] = match.Row.Result.First.ToString("F4", CultureInfo.InvariantCulture);
                fields[10] = match.Row.Result.Second.ToString("F4", CultureInfo.InvariantCulture);
                if (fields[11].Length == 0) fields[11] = "-";
                if (fields[12].Length == 0) fields[12] = "-";
                for (int i = 0; i < fields.Length; i++)
                    widths[i] = Math.Max(widths[i], fields[i].Length);
                buffer.WriteLine(string.Join('\t', fields));
            }
        }
        spool.Position = 0;
        using var reader = new StreamReader(spool);
        using var txt = new StreamWriter(Path.Combine(folder, "Matches.txt")) { NewLine = "\r\n" };
        txt.WriteLine($"QUERY MATCHES - {string.Join(", ", results.Select(s => Text(s.Alias)))} ({summary.SymbolName}, {summary.SymbolPeriod})");
        txt.WriteLine($"Generated: {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
        string range = summary.Start.HasValue ? $"  |  {summary.Start:yyyy.MM.dd HH:mm:ss} — {summary.End:yyyy.MM.dd HH:mm:ss}" : "";
        txt.WriteLine($"BarSayisi: {summary.BarCount ?? results.Max(r => r.Bars)}{range}");
        int width = widths.Sum() + (widths.Length - 1) * 3;
        var reportLine = new ReportLine();
        txt.WriteLine(new string('=', width));
        reportLine.Write(txt, Columns, widths);
        txt.WriteLine(new string('-', width));
        while (reader.ReadLine() is string row)
            reportLine.Write(txt, row.Split('\t'), widths);
    }
}
