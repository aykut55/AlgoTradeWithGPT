using AlgoTrade.Core.Trading.Scanning;
using System.Text.Json;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    internal static JsonElement ReadQueryScanner(string path) =>
        ReadAnalysisProfile<JsonElement>(path, "QueryScannerConfig");

    internal static ScannerSettings ReadScanner(string path) =>
        ReadAnalysisProfile<ScannerSettings>(path, "StrategyScannerConfig");

    internal static Func<string, string> ScanMarketResolver(AppSettings app)
    {
        var market = new ProfileFile(new(), app.ConfigLinks["MarketConfig"], app.ConfigPath, "Markets");
        var stocks = new Lazy<HashSet<string>>(() =>
        {
            string folder = Path.Combine(app.DataDirectories["CsvFilesDir"], "IMKBH");
            return Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*.csv", SearchOption.AllDirectories)
                .Select(file => Path.GetFileNameWithoutExtension(file)).ToHashSet(StringComparer.OrdinalIgnoreCase) : [];
        });
        return symbol => market.SettingsFor("ViopEndex").Resolve(symbol, key => stocks.Value.Contains(key));
    }

    // Tarama sembollerini tek seferde çöz. Menüdeki StrategyConfig.Args alanlarını
    // başka bir stratejiye taşımadan mevcut piyasa ve işlem ayarlarını uygula.
    internal static AppSettings ScanProfiles(AppSettings app, ScanStrategy strategy, string[] symbols, string marketId)
    {
        using var doc = JsonDocument.Parse(app.ConfigFiles[Path.GetFileName(app.ConfigPath)],
            new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        var root = doc.RootElement.GetProperty("AppSettings");
        var link = new
        {
            File = Required(root.GetProperty("StrategyConfig"), "File"),
            strategy.Id, strategy.Version, strategy.Args
        };
        root = Overlay(root, JsonSerializer.SerializeToElement(new { StrategyConfig = link }));
        var files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var trade = ReadTradeParams(files, root, app.ConfigPath, out var overrides);
        var profiles = LoadProfiles(app with { ConfigFiles = files, TradeParams = trade },
            root, app.ConfigPath, overrides, symbols, marketId);
        return profiles;
    }
}
