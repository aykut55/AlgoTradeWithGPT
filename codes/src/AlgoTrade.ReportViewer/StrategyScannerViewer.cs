using AlgoTrade.Core.Trading.Scanning;

namespace AlgoTrade.ReportViewer;

internal static class StrategyScannerViewer
{
    internal static void Map(WebApplication app, string home)
    {
        foreach (string file in new[] { "scanner.html", "scanner.js", "scanner.css" })
        {
            string mime = file.EndsWith(".js") ? "text/javascript" : file.EndsWith(".css") ? "text/css" : "text/html";
            app.MapGet(file == "scanner.html" ? "/strategy-scanner" : "/" + file, () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!, mime + "; charset=utf-8"));
        }

        app.MapGet("/scanner/runs", () => ScannerResults.Runs(home).OrderByDescending(x => x.Started).ToArray());
        app.MapGet("/scanner/state", (string id) => ScannerResults.State(home, id));
        app.MapGet("/scanner/activity", (string id) => ScannerResults.Activity(home, id));
        app.MapGet("/scanner/rows", (string id, int after) => ScannerResults.Rows(home, id, after));
        app.MapGet("/scanner/curve", (string id, int number) => ScannerResults.Curve(home, id, number));
        var gate = new SemaphoreSlim(1);
        app.MapPost("/scanner/replay", async (HttpContext context, string id, int number) =>
        {
            var request = context.Request;
            IResult result;
            if (request.Headers.Origin != "http://" + request.Host || !request.HasJsonContentType()
                || request.ContentLength is null or > 32)
                result = Results.StatusCode(403);
            else if (!await gate.WaitAsync(0)) result = Results.Conflict(new { error = "Tekrar koşumu sürüyor." });
            else
            {
                try
                {
                    string path = await Task.Run(() => StrategyScanner.Replay(home, id, number, context.RequestAborted));
                    result = Results.Json(new { path });
                }
                finally { gate.Release(); }
            }
            return result;
        });
    }
}
