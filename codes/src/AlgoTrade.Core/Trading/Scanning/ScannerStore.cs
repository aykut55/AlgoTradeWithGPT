using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Scanning;

public sealed record ScanRun(string Id, DateTime Started, string Fingerprint, ScannerSettings Settings,
    int Total, string[] Symbols, string[] Periods, JsonElement Filter)
{
    public string[] MarketGroups => ScanMarkets.Selected(Settings);
}
public sealed record ScanState(string Id, int Done, string Status, long Milliseconds, long Json, long Csv, long Txt);

public static class ScannerResults
{
    internal static string Root(string home) => Path.Combine(home, "outputs/strategyScanner");
    internal static T Read<T>(string path)
    {
        using var file = Open(path);
        return JsonSerializer.Deserialize<T>(file) ?? throw new InvalidDataException(path);
    }
    private static FileStream Open(string path) => new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

    public static IEnumerable<ScanRun> Runs(string home)
    {
        string root = Root(home);
        string archive = Path.Combine(root, "Archive");
        string[] folders = Directory.Exists(archive) ? Directory.GetDirectories(archive).OrderDescending().ToArray() : [];
        foreach (var folder in folders.Prepend(Path.Combine(root, "Current")))
        {
            string path = Path.Combine(folder, "Run.json");
            if (File.Exists(path)) yield return Read<ScanRun>(path);
        }
    }

    internal static string Folder(string home, string id)
    {
        if (!Guid.TryParseExact(id, "N", out _)) throw new InvalidDataException("Koşum kimliği geçersiz.");
        string current = Path.Combine(Root(home), "Current");
        string path = Path.Combine(current, "Run.json");
        return File.Exists(path) && Read<ScanRun>(path).Id == id ? current : Path.Combine(Root(home), "Archive", id);
    }

    public static ScanState State(string home, string id)
    {
        var state = Read<ScanState>(Path.Combine(Folder(home, id), "State.json"));
        if (state.Id != id) throw new InvalidDataException("Koşum değişti.");
        return state;
    }

    public static ScanActivity Activity(string home, string id)
    {
        var result = new ScanActivity(id, DateTime.MinValue, []);
        string folder = Folder(home, id);
        string path = Path.Combine(folder, "Activity.json");
        if (File.Exists(path) && State(home, id).Status == "Running" &&
            string.Equals(Path.GetFileName(folder), "Current", StringComparison.Ordinal))
        {
            var snapshot = Read<ScanActivity>(path);
            if (snapshot.Id == id) result = snapshot;
        }
        return result;
    }

    public static ScanRow[] Rows(string home, string id, int after = 0)
    {
        string folder = Folder(home, id);
        var state = State(home, id);
        using var reader = new StreamReader(Open(Path.Combine(folder, "Rows.jsonl")));
        var rows = new List<ScanRow>();
        for (int i = 1; i <= state.Done; i++)
        {
            string line = reader.ReadLine() ?? throw new InvalidDataException("Eksik tarama satırı.");
            if (i > after) rows.Add(JsonSerializer.Deserialize<ScanRow>(line)!);
        }
        if (Read<ScanRun>(Path.Combine(folder, "Run.json")).Id != id) throw new InvalidDataException("Koşum değişti.");
        return rows.ToArray();
    }

    public static ScanPoint[] Curve(string home, string id, int number)
    {
        if (number < 1 || number > State(home, id).Done) throw new InvalidDataException("Geçersiz satır.");
        string folder = Folder(home, id);
        var points = Read<ScanPoint[]>(Path.Combine(folder, "Curves", number + ".json"));
        if (Read<ScanRun>(Path.Combine(folder, "Run.json")).Id != id) throw new InvalidDataException("Koşum değişti.");
        return points;
    }
}

internal sealed class ScannerStore
{
    private readonly string folder;
    private readonly string checkpoint;
    private readonly long start;
    private readonly ScannerConsole console;
    private readonly int total;
    internal ScanState State { get; private set; }

    internal ScanActivityWriter Activity { get; }

    internal static void Write<T>(string path, T value)
    {
        File.WriteAllBytes(path + ".tmp", JsonSerializer.SerializeToUtf8Bytes(value));
        File.Move(path + ".tmp", path, true);
    }

    private static readonly string[] Columns = typeof(ScanRow).GetProperties().Select(x => x.Name)
        .Where(x => x != "Metrics").Concat(typeof(ScanMetrics).GetProperties().Select(x => x.Name)).ToArray();

    internal ScannerStore(string home, ScanPlan plan, string mode, Action<string> log, int threads)
    {
        total = checked(plan.Series.Length * plan.Width);
        string root = ScannerResults.Root(home);
        folder = Path.Combine(root, "Current");
        checkpoint = Path.Combine(home, "inputs/strategyScanner/ScannerState.json");
        string path = Path.Combine(folder, "Run.json");
        var old = File.Exists(path) ? ScannerResults.Read<ScanRun>(path) : null;
        var previous = old != null && File.Exists(Path.Combine(folder, "State.json"))
            ? ScannerResults.State(home, old.Id) : null;
        bool compatible = previous != null && old != null && old.Fingerprint == plan.Fingerprint;
        if (mode == "Continue" && !compatible)
            throw new InvalidOperationException("Devam kaydı yok veya tarama planı, veri ya da ayarlar değişti.");
        if (mode == "Continue" || (mode == "Auto" && compatible && previous!.Done < old!.Total))
        {
            State = previous!;
            foreach (var (file, length) in new[] { ("Rows.jsonl", State.Json), ("Results.csv", State.Csv), ("Results.txt", State.Txt) })
            {
                using var stream = new FileStream(Path.Combine(folder, file), FileMode.Open, FileAccess.Write, FileShare.Read);
                if (stream.Length < length) throw new InvalidDataException("Eksik tarama çıktısı: " + file);
                stream.SetLength(length);
            }
        }
        else
        {
            if (Directory.Exists(folder))
            {
                Directory.CreateDirectory(Path.Combine(root, "Archive"));
                Directory.Move(folder, Path.Combine(root, "Archive", old?.Id ?? Guid.NewGuid().ToString("N")));
            }
            Directory.CreateDirectory(Path.Combine(folder, "Curves"));
            var run = new ScanRun(Guid.NewGuid().ToString("N"), DateTime.UtcNow, plan.Fingerprint, plan.Settings,
                checked(plan.Series.Length * plan.Width), plan.Series.Select(x => x.Market + " · " + x.Symbol).Distinct().ToArray(),
                plan.Series.Select(x => x.Period).Distinct().ToArray(), JsonSerializer.SerializeToElement(plan.Filter("")));
            File.WriteAllText(Path.Combine(folder, "Rows.jsonl"), "");
            State = new(run.Id, 0, "Running", 0, 0, Append("Results.csv", string.Join(';', Columns)),
                Append("Results.txt", string.Join('\t', Columns)));
            Write(Path.Combine(folder, "State.json"), State);
            Write(path, run);
        }
        start = Environment.TickCount64 - State.Milliseconds;
        Update("Running");
        log($"[Scanner] {plan.Settings.Mode} · {plan.Series.Length} seri · {State.Done}/{total} · {threads} çalışan · {folder}");
        console = new ScannerConsole(plan.Settings, total, log);
        Activity = new ScanActivityWriter(folder, State.Id);
    }

    private long Append(string file, string line)
    {
        using var stream = new FileStream(Path.Combine(folder, file), FileMode.Append, FileAccess.Write, FileShare.Read);
        stream.Write(Encoding.UTF8.GetBytes(line + "\r\n"));
        return stream.Position;
    }

    internal static string Field(object? value)
    {
        string s = value is DateTime date ? date.ToString("s", CultureInfo.InvariantCulture)
            : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        s = s.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        if (value is string && s.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@') s = "'" + s;
        return s.Contains(';') || s.Contains('"') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }

    internal void Publish(ScanResult[] batch)
    {
        var next = State;
        foreach (var result in batch)
        {
            var row = result.Row;
            if (row.Number != next.Done + 1) throw new InvalidDataException("Tarama sırası değişti.");
            if (row.Metrics != null) Write(Path.Combine(folder, "Curves", row.Number + ".json"), result.Points);
            string[] fields = typeof(ScanRow).GetProperties().Where(x => x.Name != "Metrics").Select(x => Field(x.GetValue(row)))
                .Concat(typeof(ScanMetrics).GetProperties().Select(x => row.Metrics == null ? "" : Field(x.GetValue(row.Metrics)))).ToArray();
            next = next with { Done = row.Number, Json = Append("Rows.jsonl", JsonSerializer.Serialize(row)),
                Csv = Append("Results.csv", string.Join(';', fields)), Txt = Append("Results.txt", string.Join('\t', fields)) };
        }
        State = next;
        Update("Running");
        foreach (var item in batch) console.Write(item, State.Milliseconds);
    }

    internal void Update(string status)
    {
        State = State with { Status = status, Milliseconds = Environment.TickCount64 - start };
        Write(Path.Combine(folder, "State.json"), State);
        Write(checkpoint, State);
    }
}
