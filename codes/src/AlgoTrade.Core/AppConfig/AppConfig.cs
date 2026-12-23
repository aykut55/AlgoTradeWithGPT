using System.Text.Json;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Configuration;

public sealed record AppConfig(AppSettings AppSettings);

public sealed record AppSettings(
    IReadOnlyDictionary<string, string> DataDirectories,
    ReadDataConfig ReadData,
    ChartSettings ChartSettings,
    int MenuTimeoutSeconds = 5,
    RunMode RunMode = RunMode.Interactive,
    int SingleTraderCount = 1,
    string StrategyFile = "")
{
    public IReadOnlyDictionary<string, JsonElement> ConfigLinks { get; init; } = new Dictionary<string, JsonElement>();
    public string OverrideGroup { get; init; } = "";
    public string MarketId { get; init; } = "";
    public string StrategyId { get; init; } = "";
    public string ChartId { get; init; } = "";
    public JsonElement StrategyArgs { get; init; }
    internal IReadOnlyDictionary<string, AppSettings> Profiles { get; init; } = new Dictionary<string, AppSettings>();

    internal static string SymbolKey(string symbol) => symbol[(symbol.LastIndexOf('\'') + 1)..].Trim();

    public AppSettings ForSymbol(string symbol)
    {
        var result = this;
        if (Profiles.Count > 0 && !Profiles.TryGetValue(SymbolKey(symbol), out result))
            throw new InvalidDataException($"No configuration for symbol '{symbol}'. Check AppConfig.ReadData and MarketId.");
        return ReferenceEquals(result, this) ? this : result with { Profiles = Profiles };
    }

    public TradeParams TradeParams { get; init; } = new();
    public IReadOnlyDictionary<string, double> ContractMultipliers { get; init; } = new Dictionary<string, double>();

    public TradeParams CreateTradeParams(string symbol)
    {
        var profile = ForSymbol(symbol);
        var parameters = profile.TradeParams.Copy();
        if (profile.ContractMultipliers.TryGetValue(symbol, out double multiplier) ||
            profile.ContractMultipliers.TryGetValue(SymbolKey(symbol), out multiplier))
            parameters.ContractMultiplier = multiplier;

        return parameters;
    }
}

public enum RunMode
{
    Interactive,
    Automatic
}

public sealed record ChartSettings
{
    public int Enabled { get; init; }
    public string Provider { get; init; } = "LightweightCharts";
    public ChartProviders Charts { get; init; } = new();
}

public sealed record ChartProviders
{
    public LightweightChartsSettings LightweightCharts { get; init; } = new();
    public DearImGuiBundleDataPlotterSettings DearImGuiBundleDataPlotter { get; init; } = new();
    public DearPyGuiDataPlotterSettings DearPyGuiDataPlotter { get; init; } = new();
}

public sealed record LightweightChartsSettings
{
    public int OpenBrowser { get; init; } = 1;
    public int ShowWatermark { get; init; }
}

public sealed record DearImGuiBundleDataPlotterSettings;

public sealed record DearPyGuiDataPlotterSettings;

public enum ReadMode
{
    SingleData,
    SingleSymbolSinglePeriod,
    SingleSymbolMultiPeriod,
    MultiSymbolSinglePeriod,
    MultiSymbolMultiPeriod
}

public sealed record ReadDataConfig(
    ReadMode ReadMode,
    ReadSingleDataConfig ReadSingleData,
    ReadMultipleDataSettings ReadMultipleData);

public sealed record ReadSingleDataConfig(
    ReadDataSettings SingleData,
    SingleSymbolSettings SingleSymbolSinglePeriod);
