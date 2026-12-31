using AlgoTrade.Core.Trading.Queries;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Scanning;

public static class QueryScannerResults
{
    private static string Root(string home) => Path.Combine(home, "outputs/queryScanner");

    public static string Replay(string home, string id, int number, CancellationToken token)
    {
        if (!Guid.TryParseExact(id, "N", out _) || number < 1)
            throw new InvalidDataException("Koşum ve satır seçilmeli.");
        string root = Directory.CreateDirectory(Path.Combine(home, "outputs", "queries", "replay")).FullName;
        using var claim = File.Open(Path.Combine(root, "Replay.lock"), FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        var run = Runs(home).Single(r => r.Id == id);
        var plan = new QueryScanPlan(home);
        if (plan.Fingerprint != run.Fingerprint)
            throw new InvalidDataException("Veri, derleme veya sorgu profili değişti. Aynı ayarlarla yeni bir tarama başlatın.");
        var row = Snapshot(home, id, number - 1).Rows.FirstOrDefault();
        if (row == null || row.Number != number || row.Status != "OK" || row.Summary == null || number > run.Total)
            throw new InvalidDataException("Yalnız tamamlanan ve başarılı sonuçlar çalıştırılabilir.");
        using var activity = new ScanActivityWriter(root, id);
        var batch = plan.Execute((number - 1) / plan.Width, 1, activity, token, home, row);
        if (!batch.Contains(row)) throw new InvalidDataException("Tekrar koşum sonucu farklı.");
        return row.Alias;
    }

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
