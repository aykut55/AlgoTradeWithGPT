using System.IO.Compression;
using System.Text.Json;

namespace AlgoTrade.ReportViewer;

internal static class StrategyComparisonViewer
{
    internal static void Map(WebApplication app, Catalog catalog, RunCache cache, string home)
    {
        foreach (string file in new[] { "comparison.html", "comparison.js", "benchmark.js", "risk-tools.js", "simulation.js" })
            app.MapGet(file.EndsWith(".js") ? "/" + file : "/strategy-comparison", () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!,
                    file.EndsWith(".js") ? "text/javascript; charset=utf-8" : "text/html; charset=utf-8"));

        app.MapGet("/comparison/profits/{id}", (string id) => cache.Read(catalog.Find(id, true)).ClosedProfits());
        app.MapGet("/comparison/closes/{id}", (string id, CancellationToken token) =>
            Core.Trading.Traders.SingleTraderBinary.ReadDailyCloses(catalog.Find(id, true).FullName, token));
        app.MapGet("/comparison/benchmark/{id}", (string id, CancellationToken token) =>
            Benchmark.Read(home, catalog.Find(id, true).FullName, token));

        app.MapGet("/comparison/runs", (CancellationToken token) =>
        {
            var items = new List<object>();
            int unreadable = 0;
            foreach (var item in catalog.Scan().Where(x => x.archive).OrderByDescending(x => x.modified))
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    using var archive = ZipFile.OpenRead(catalog.Find(item.id, true).FullName);
                    var entry = archive.GetEntry("manifest.json");
                    if (entry == null || entry.Length is <= 0 or > 4194304)
                        throw new InvalidDataException("STB başlığı okunamadı.");
                    using var stream = entry.Open();
                    using var doc = JsonDocument.Parse(stream);
                    var header = doc.RootElement;
                    if (header.GetProperty("Version").GetInt32() != 2)
                        throw new InvalidDataException("STB sürümü desteklenmiyor.");
                    var meta = header.GetProperty("Metadata");
                    string Value(string key) => meta.TryGetProperty(key, out var field) ? field.ToString() : "";
                    items.Add(new
                    {
                        item.id, item.name, item.modified, strategy = header.GetProperty("Strategy").GetString(),
                        symbol = Value("GrafikSembol"), period = Value("GrafikPeriyot"),
                        from = Value("Baslangic_Tarihi"), to = Value("Bitis_Tarihi"), bars = header.GetProperty("Count").GetInt32()
                    });
                }
                catch (Exception e) when (e is IOException or InvalidDataException or JsonException or KeyNotFoundException
                    or InvalidOperationException or UnauthorizedAccessException or FormatException)
                {
                    unreadable++;
                }
            }
            return new { items, unreadable };
        });
        app.MapGet("/comparison/run/{id}", (string id) => cache.Read(catalog.Find(id, true)).Comparison());
    }
}
