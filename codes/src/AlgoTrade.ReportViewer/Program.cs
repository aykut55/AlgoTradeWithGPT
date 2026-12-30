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
var builder = WebApplication.CreateSlimBuilder();
builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
var app = builder.Build();
Viewer.Map(app, home);
await app.StartAsync();
string url = app.Urls.Single();
Console.WriteLine($"SingleTrader Report Viewer   {url}\n{home}\nKapatmak için Ctrl+C");
try
{
    string selection = Path.Combine(location.FullName, "AlgoTrade.ReportViewer.selection");
    if (menuCopy && File.Exists(selection))
    {
        string target = File.ReadAllText(selection);
        url += target is "/optimization" or "/confirmed-optimization" or "/confirmed-multiple-optimization" or "/strategy-scanner" ? target : "#" + Uri.EscapeDataString(target);
    }
    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
}
catch (Exception e)
{
    Console.WriteLine($"Bağlantıyı tarayıcıda açın. {e.Message}");
}
await app.WaitForShutdownAsync();
