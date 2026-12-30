using AlgoTrade.Core.Trading.Scanning;

namespace AlgoTrade.ReportViewer;

internal static class QueryScannerViewer
{
    internal static void Map(WebApplication app, string home)
    {
        foreach (string file in new[] { "query-scanner.html", "query-scanner.js" })
        {
            string mime = file.EndsWith(".js") ? "text/javascript" : "text/html";
            app.MapGet(file == "query-scanner.html" ? "/query-scanner" : "/" + file, () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!,
                    mime + "; charset=utf-8"));
        }
        app.MapGet("/queries/runs", () => QueryScannerResults.Runs(home).OrderByDescending(x => x.Started).ToArray());
        app.MapGet("/queries/snapshot", (string id, int after) =>
        {
            var (state, activity, rows) = QueryScannerResults.Snapshot(home, id, after);
            return new { state, activity, rows };
        });
    }
}
