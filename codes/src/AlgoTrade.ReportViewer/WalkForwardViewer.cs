using System.Text.RegularExpressions;

namespace AlgoTrade.ReportViewer;

internal static class WalkForwardViewer
{
    internal static void Map(WebApplication app, string home)
    {
        string folder = Path.Combine(home, "outputs", "walkForward");
        foreach (string file in new[] { "walk-forward.html", "walk-forward.js" })
            app.MapGet(file.EndsWith(".js") ? "/" + file : "/walk-forward", () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!,
                    file.EndsWith(".js") ? "text/javascript; charset=utf-8" : "text/html; charset=utf-8"));

        bool Valid(string id) => Regex.IsMatch(id, @"\A[0-9]{8}_[0-9]{6}_[0-9]{7}\z");
        app.MapGet("/walk-forward/runs", () => Directory.Exists(folder)
            ? new DirectoryInfo(folder).EnumerateFiles("*.json").Select(f => Path.GetFileNameWithoutExtension(f.Name))
                .Where(Valid).OrderDescending(StringComparer.Ordinal).ToArray() : Array.Empty<string>());
        app.MapGet("/walk-forward/run/{id}", (string id, bool csv = false) =>
        {
            string file = Path.Combine(folder, id + (csv ? ".csv" : ".json"));
            IResult result = Results.NotFound();
            if (Valid(id) && File.Exists(file) && !File.GetAttributes(file).HasFlag(FileAttributes.ReparsePoint))
                result = Results.File(Path.GetFullPath(file), csv ? "text/csv" : "application/json", csv ? id + ".csv" : null);
            return result;
        });
    }
}
