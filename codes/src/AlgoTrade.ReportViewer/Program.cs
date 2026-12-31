using AlgoTrade.Core.Logging;
using System.Diagnostics;
using System.Net;
using AlgoTrade.ReportViewer;

// [9g] geçici kopyayı konsolun veri kökünde çalıştırır.
var location = new DirectoryInfo(AppContext.BaseDirectory);
bool menuCopy = location.Name.StartsWith("AlgoTrade.ReportViewer-", StringComparison.Ordinal);
var root = location;
while (root.Parent != null && !File.Exists(Path.Combine(root.FullName, "AlgoTrade.sln")))
    root = root.Parent;

string home = File.Exists(Path.Combine(root.FullName, "AlgoTrade.sln")) ? root.FullName : AppContext.BaseDirectory;
if (menuCopy)
    home = Environment.CurrentDirectory;
string config = Path.Combine(home, "inputs/configs/appConfig/AppConfig.json");
if (File.Exists(config))
{
    try { ConsoleOutput.Configure(AlgoTrade.Core.Configuration.AppConfigLoader.LoadConsoleColors(config)); }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException
        or InvalidDataException or KeyNotFoundException or InvalidOperationException)
    {
        ConsoleOutput.Error($"Konsol renkleri yüklenemedi. {ex.Message}");
    }
}
var builder = WebApplication.CreateSlimBuilder();
builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
var app = builder.Build();
Viewer.Map(app, home);
await app.StartAsync();
string url = app.Urls.Single();
ConsoleOutput.WriteLine($"SingleTrader Report Viewer   {url}\n{home}\nKapatmak için Ctrl+C");
try
{
    string selection = Path.Combine(location.FullName, "AlgoTrade.ReportViewer.selection");
    if (menuCopy && File.Exists(selection))
    {
        string target = File.ReadAllText(selection);
        url += target is "/optimization" or "/confirmed-optimization" or "/confirmed-multiple-optimization" or "/portfolio" or "/portfolio?archive=1" or "/walk-forward" or "/strategy-comparison" or "/strategy-scanner" or "/query-scanner" or "/query-report"
            or "/query-report?kind=single&source=current" or "/query-report?kind=single&source=archive"
            or "/query-report?kind=multiple&source=current" or "/query-report?kind=multiple&source=archive" ? target : "#" + Uri.EscapeDataString(target);
    }
    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
}
catch (Exception e)
{
    ConsoleOutput.WriteLine($"Bağlantıyı tarayıcıda açın. {e.Message}");
}
await app.WaitForShutdownAsync();
