using AlgoTrade.Core.Trading.Queries;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Scanning;

public sealed record QueryScanRun(string Id, DateTime Started, int Total, string Fingerprint, JsonElement Profile);

public static class QueryScanner
{
    public static ScanState Run(string home, string start, Action<string> log, CancellationToken token)
    {
        var plan = new QueryScanPlan(home);
        string mode = string.IsNullOrWhiteSpace(start) ? plan.Settings.StartMode : start;
        if (mode is not ("Auto" or "New" or "Continue")) throw new InvalidDataException("StartMode geçersiz.");
        string root = Directory.CreateDirectory(Path.Combine(home, "outputs/queryScanner")).FullName;
        using var claim = File.Open(Path.Combine(root, "Scanner.lock"), FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        string folder = Path.Combine(root, "Current");
        string manifest = Path.Combine(folder, "Run.json"), stateFile = Path.Combine(folder, "State.json");
        int total = checked(plan.Width * plan.Series.Length);
        int threads = plan.Settings.ParallelEnabled
            ? Math.Min(plan.Series.Length, Math.Min(plan.Settings.ThreadCount, Environment.ProcessorCount)) : 1;
        bool exists = File.Exists(manifest) && File.Exists(stateFile);
        var run = exists ? ScannerResults.Read<QueryScanRun>(manifest) : null;
        var old = exists ? ScannerResults.Read<ScanState>(stateFile) : null;
        bool compatible = run != null && old != null && run.Id == old.Id && run.Fingerprint == plan.Fingerprint
            && run.Total == total && old.Done >= 0 && old.Done <= total && old.Done % plan.Width == 0;
        if (mode == "Continue" && !compatible)
            throw new InvalidOperationException("Devam kaydı yok veya veri, sorgu, derleme ya da profil değişti.");
        ScanState state;
        long Append(string name, string line)
        {
            using var file = File.Open(Path.Combine(folder, name), FileMode.Append, FileAccess.Write, FileShare.Read);
            file.Write(Encoding.UTF8.GetBytes(line + "\r\n"));
            return file.Position;
        }
        if (mode == "Continue" || (mode == "Auto" && compatible && old!.Done < total))
        {
            state = old!;
            foreach (var (file, length) in new[] { ("Rows.jsonl", state.Json), ("Results.csv", state.Csv), ("Results.txt", state.Txt) })
            {
                using var stream = File.Open(Path.Combine(folder, file), FileMode.Open, FileAccess.Write, FileShare.Read);
                if (stream.Length < length) throw new InvalidDataException("Eksik tarama çıktısı: " + file);
                stream.SetLength(length);
            }
        }
        else
        {
            if (Directory.Exists(folder))
            {
                string archive = Directory.CreateDirectory(Path.Combine(root, "Archive")).FullName;
                string previous = run != null && Guid.TryParseExact(run.Id, "N", out _) ? run.Id : Guid.NewGuid().ToString("N");
                Directory.Move(folder, Path.Combine(archive, previous));
            }
            Directory.CreateDirectory(folder);
            run = new(Guid.NewGuid().ToString("N"), DateTime.UtcNow, total, plan.Fingerprint, plan.Profile);
            ScannerStore.Write(manifest, run);
            File.WriteAllText(Path.Combine(folder, "Rows.jsonl"), "");
            const string columns = "Number;Market;Symbol;Period;Alias;Status;Message;Bars;Ready;Matches;MatchPercent;LastMatch;BarsSince;LastBarMatched;Direction";
            state = new(run.Id, 0, "Running", 0, 0, Append("Results.csv", columns), Append("Results.txt", columns.Replace(';', '\t')));
        }
        string matches = Path.Combine(folder, "Matches");
        if (plan.MatchesOnly) Directory.CreateDirectory(matches);
        var pending = new System.Collections.Concurrent.ConcurrentDictionary<string, byte>();
        string DetailFile(int number) => Path.Combine(matches, $"{number:D8}.jsonl");
        long clock = Environment.TickCount64 - state.Milliseconds;
        void Update(string status)
        {
            state = state with { Status = status, Milliseconds = Environment.TickCount64 - clock };
            ScannerStore.Write(stateFile, state);
        }
        void Publish(QueryScanRow[] rows)
        {
            var next = state;
            foreach (var row in rows)
            {
                if (row.Number != next.Done + 1) throw new InvalidDataException("Tarama sırası değişti.");
                var s = row.Summary;
                object?[] values = [row.Number, row.Market, row.Symbol, row.Period, row.Alias, row.Status, row.Message,
                    s?.Bars, s?.ReadyBars, s?.Matches, s?.MatchPercent, s?.LastMatch?.Time, s?.BarsSinceMatch,
                    s?.LastBarMatched, s?.LastMatch?.Result.Direction];
                var fields = values.Select(ScannerStore.Field).ToArray();
                next = next with { Done = row.Number, Json = Append("Rows.jsonl", JsonSerializer.Serialize(row, QueryManager.Options)),
                    Csv = Append("Results.csv", string.Join(';', fields)), Txt = Append("Results.txt", string.Join('\t', fields)) };
            }
            if (plan.MatchesOnly && rows[0].Status == "OK")
            {
                string file = DetailFile(rows[0].Number);
                File.Move(file + ".tmp", file, true);
                pending.TryRemove(file + ".tmp", out _);
            }
            state = next;
            Update("Running");
            foreach (var row in rows)
            {
                var info = row.Summary is QuerySummary s
                    ? $"Eşleşme {s.Matches}/{s.ReadyBars} · Son bar {s.LastBarMatched} · Son eşleşme {s.LastMatch?.Time:yyyy-MM-dd HH:mm}"
                    : $"{row.Status} · {row.Message}";
                log($"[{row.Number}/{total}] {row.Market} · {row.Symbol} · {row.Period} · {row.Alias} · {info}");
            }
        }

        Update("Running");
        log($"[Query Scanner] {threads} çalışan · {state.Done}/{total} · {folder}");
        using var activity = new ScanActivityWriter(folder, state.Id);
        using var quiet = plan.Settings.ConsoleMode == "Compact" ? Logging.LogManager.GetInstance().SuppressConsole() : null;
        try
        {
            ScanBatchRunner.Run<QueryScanRow>(plan.Series.Length, plan.Width, threads, activity,
                () => state.Done, row => row.Number, Publish, slot => (index, publish, _) =>
                {
                    string path = plan.MatchesOnly ? DetailFile(index * plan.Width + 1) + ".tmp" : "";
                    if (plan.MatchesOnly) pending.TryAdd(path, 0);
                    var rows = plan.Execute(index, slot, activity, token, details: path);
                    token.ThrowIfCancellationRequested();
                    if (!RunStop.Check()) publish(rows);
                }, token);
            Update("Completed");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested || RunStop.Check()) { Update("Paused"); }
        catch { Update("Failed"); throw; }
        finally
        {
            foreach (string path in pending.Keys)
            {
                try { File.Delete(path); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    log($"[Query Scanner] Geçici dosya kaldı · {path} · {e.Message}");
                }
            }
        }
        log($"[Query Scanner] {state.Status} · {state.Done}/{total} · {state.Milliseconds} ms");
        return state;
    }
}
