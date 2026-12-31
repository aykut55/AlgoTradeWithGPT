using System.Text.Json;

namespace AlgoTrade.ReportViewer;

internal static class QueryReportViewer
{
    private sealed record Run(string Id, string Kind, string Folder, DateTimeOffset Started,
        JsonElement Summary, string DirectoryPath);

    internal static void Map(WebApplication app, string home)
    {
        foreach (string file in new[] { "query-report.html", "query-report.js" })
        {
            string mime = file.EndsWith(".js") ? "text/javascript" : "text/html";
            app.MapGet(file == "query-report.html" ? "/query-report" : "/" + file, () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!,
                    mime + "; charset=utf-8"));
        }
        app.MapGet("/query-report/runs", () => Runs(home).OrderByDescending(x => x.Started)
            .Select(x => new { x.Id, x.Kind, x.Folder, x.Started, x.Summary }).ToArray());
        app.MapGet("/query-report/chart", (string id, int start, int count, int column) =>
        {
            var run = Runs(home).FirstOrDefault(r => r.Id == id) ?? throw new InvalidDataException("Koşum değişti.");
            var rows = AlgoTrade.Core.Trading.Queries.QueryArchive.Window(run.DirectoryPath, start, count, column);
            if (ReadRun(run.DirectoryPath, run.Kind)?.Id != id) throw new InvalidDataException("Koşum değişti.");
            return rows;
        });
        app.MapGet("/query-report/matches", (string id) => Matches(home, id));
    }

    private static bool Regular(string path) =>
        (File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0;

    private static IEnumerable<Run> Runs(string home)
    {
        string root = Path.Combine(home, "outputs", "queries");
        if (Directory.Exists(root) && Regular(root))
        {
            foreach (string kind in new[] { "single", "multiple", "replay" })
            {
                string path = Path.Combine(root, kind);
                if (!Directory.Exists(path) || !Regular(path)) continue;
                string archive = Path.Combine(path, "Archive");
                IEnumerable<string> folders = Directory.Exists(archive) && Regular(archive)
                    ? Directory.EnumerateDirectories(archive) : Array.Empty<string>();
                foreach (string folder in folders.Prepend(Path.Combine(path, "Current")))
                {
                    Run? run = ReadRun(folder, kind);
                    if (run != null) yield return run;
                }
            }
        }
    }

    private static Run? ReadRun(string folder, string kind)
    {
        Run? run = null;
        try
        {
            if (Directory.Exists(folder) && Regular(folder) &&
                new[] { "Run.json", "Summary.json", "Matches.jsonl" }.All(name => Regular(Path.Combine(folder, name))))
            {
                var info = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(folder, "Run.json")));
                var summary = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(folder, "Summary.json")));
                DateTimeOffset started = info.GetProperty("Started").GetDateTimeOffset();
                string name = Path.GetFileName(folder);
                if (info.GetProperty("RunId").GetString() == summary.GetProperty("RunId").GetString() &&
                    summary.GetProperty("Results").ValueKind == JsonValueKind.Array)
                    run = new Run($"{kind}-{name}-{started.UtcTicks}", kind, name, started, summary, folder);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException
            or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            // Eksik veya taşınmakta olan bir kayıt diğer raporları engellemesin.
        }
        return run;
    }

    private static IResult Matches(string home, string id)
    {
        IResult result = Results.Conflict();
        Run? run = Runs(home).FirstOrDefault(x => x.Id == id);
        if (run != null)
        {
            var stream = File.Open(Path.Combine(run.DirectoryPath, "Matches.jsonl"),
                FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            // Liste açıldıktan sonra Current arşive taşınmış olabilir.
            if (ReadRun(run.DirectoryPath, run.Kind)?.Id == id)
                result = Results.Stream(stream, "application/x-ndjson; charset=utf-8");
            else
                stream.Dispose();
        }
        return result;
    }
}
