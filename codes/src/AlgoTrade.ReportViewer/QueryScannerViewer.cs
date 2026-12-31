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
        app.MapPost("/queries/replay", (HttpContext context, string id, int number, CancellationToken token) =>
        {
            if (context.Request.Headers.Origin != "http://" + context.Request.Host ||
                context.Request.Headers["X-Query-Replay"] != "1") return Results.StatusCode(403);
            string alias = QueryScannerResults.Replay(home, id, number, token);
            return Results.Ok(new { alias });
        });
        app.MapGet("/queries/runs", () => QueryScannerResults.Runs(home).OrderByDescending(x => x.Started).ToArray());
        app.MapGet("/queries/snapshot", (string id, int after) =>
        {
            var (state, activity, rows) = QueryScannerResults.Snapshot(home, id, after);
            return new { state, activity, rows };
        });
    }
}
