using System.Text.Json;
using AlgoTrade.Core.Trading.Analysis;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    public static AnalysisSettings LoadAnalysis(string configPath, bool confirmation)
    {
        string key = confirmation ? "EntryConfirmationConfig" : "PositionAnalysisConfig";
        var settings = ReadAnalysisProfile<AnalysisSettings>(configPath, key);
        settings.Validate(confirmation);
        return settings;
    }

    public static ConfirmedSettings LoadConfirmedTrader(string configPath)
    {
        var settings = ReadAnalysisProfile<ConfirmedSettings>(configPath, "ConfirmedTraderConfig");
        settings.Buy.Validate();
        settings.Sell.Validate();
        return settings;
    }

    internal static Trading.Traders.PortfolioSettings ReadPortfolio(string path) =>
        ReadAnalysisProfile<Trading.Traders.PortfolioSettings>(path, "PortfolioTraderConfig");

    private static T ReadAnalysisProfile<T>(string configPath, string key)
    {
        using var app = JsonDocument.Parse(File.ReadAllBytes(configPath));
        var link = app.RootElement.GetProperty("AppSettings").GetProperty(key);
        string file = link.GetProperty("File").GetString() ?? "";
        if (Path.GetFileName(file) != file || !file.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(key + ".File");
        using var profiles = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(configPath)!, file)));
        int id = link.GetProperty("Id").GetInt32();
        var profile = profiles.RootElement.GetProperty(key).EnumerateArray().Single(p => p.GetProperty("Id").GetInt32() == id);
        link.TryGetProperty("Args", out var args);
        if (key is "ConfirmedTraderConfig" or "EntryConfirmationConfig")
        {
            profile = ConfirmationNames.Normalize(profile);
            args = ConfirmationNames.Normalize(args);
        }
        return Overlay(profile, args, recursive: true).Deserialize<T>()!;
    }
}
