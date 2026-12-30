using AlgoTrade.Core.Trading.Queries;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Scanning;

public static class QueryScannerResults
{
    private static string Root(string home) => Path.Combine(home, "outputs/queryScanner");

    public static IEnumerable<QueryScanRun> Runs(string home)
    {
        string root = Root(home);
        string archive = Path.Combine(root, "Archive");
        string[] folders = Directory.Exists(archive) ? Directory.GetDirectories(archive) : [];
        foreach (var folder in folders.Prepend(Path.Combine(root, "Current")))
        {
            string path = Path.Combine(folder, "Run.json");
            if (File.Exists(path)) yield return ScannerResults.Read<QueryScanRun>(path);
        }
    }

    public static (ScanState State, ScanActivity Activity, QueryScanRow[] Rows) Snapshot(string home, string id, int after)
    {
        if (!Guid.TryParseExact(id, "N", out _) || after < 0) throw new InvalidDataException("Geçersiz istek.");
        string current = Path.Combine(Root(home), "Current");
        string manifest = Path.Combine(current, "Run.json");
        string folder = File.Exists(manifest) && ScannerResults.Read<QueryScanRun>(manifest).Id == id
            ? current : Path.Combine(Root(home), "Archive", id);
        string checkpoint = Path.Combine(folder, "State.json");
        var state = ScannerResults.Read<ScanState>(checkpoint);
        if (state.Id != id) throw new InvalidDataException("Koşum değişti.");
        var activity = new ScanActivity(id, DateTime.MinValue, []);
        string path = Path.Combine(folder, "Activity.json");
        if (folder == current && state.Status == "Running" && File.Exists(path))
            activity = ScannerResults.Read<ScanActivity>(path);
        List<QueryScanRow> rows = [];
        if (state.Done > after)
        {
            using var stream = File.Open(Path.Combine(folder, "Rows.jsonl"), FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            for (int i = 1; i <= state.Done && rows.Count < 500; i++)
            {
                string line = reader.ReadLine() ?? throw new InvalidDataException("Eksik sorgu satırı.");
                if (i > after) rows.Add(JsonSerializer.Deserialize<QueryScanRow>(line, QueryManager.Options)!);
            }
        }
        if (activity.Id != id || ScannerResults.Read<ScanState>(checkpoint).Id != id)
            throw new InvalidDataException("Koşum değişti.");
        return (state, activity, rows.ToArray());
    }
}
