using AlgoTrade.Core.Trading.Reports;

namespace AlgoTrade.ReportViewer;

internal static class PortfolioViewer
{
    internal static void Map(WebApplication app, string home)
    {
        string root = PortfolioArchive.Root(home);
        static bool Regular(string path) => !File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint);
        static bool Valid(string id) => DateTime.TryParseExact(id, "yyyyMMdd_HHmmss_fffffff",
            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);
        foreach (string file in new[] { "portfolio.html", "portfolio.js" })
            app.MapGet(file.EndsWith(".js") ? "/portfolio.js" : "/portfolio", () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!,
                    file.EndsWith(".js") ? "text/javascript; charset=utf-8" : "text/html; charset=utf-8"));
        app.MapGet("/portfolio/runs", () => Directory.Exists(root) && Regular(root)
            ? Directory.EnumerateDirectories(root).Where(Regular).Select(d => Path.GetFileName(d))
                .Where(Valid).OrderDescending(StringComparer.Ordinal).ToArray() : Array.Empty<string>());
        app.MapGet("/portfolio/{id}/{file}", (string id, string file) =>
        {
            IResult response = Results.NotFound();
            if (Valid(id) && file is "Summary.json" or "Trades.csv" or "Equity.csv" or "Report.txt")
            {
                var path = Path.Combine(root, id, file);
                if (File.Exists(path) && Regular(root) && Regular(Path.Combine(root, id)) && Regular(path))
                    response = file == "Summary.json" ? Results.File(path, "application/json") :
                        Results.File(path, file.EndsWith(".csv") ? "text/csv" : "text/plain", file);
            }
            return response;
        });
    }
}
