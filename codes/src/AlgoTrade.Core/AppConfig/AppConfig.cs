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

    public ReportSettings Reports { get; init; } = ReportSettings.Default;
    public TradeParams TradeParams { get; init; } = new();
    public TradeParams CreateTradeParams(string symbol) => ForSymbol(symbol).TradeParams.Copy();
}

public sealed class ReportSettings
{
    // JSON anahtarları dosya adından bağımsızdır. Değerler yazıcıların biçim kimlikleridir.
    internal static readonly IReadOnlyDictionary<string, string> Formats = new Dictionary<string, string>
    {
        ["StatisticsCsv"] = "Statistics.csv",
        ["StatisticsTxt"] = "Statistics.txt",
        ["PerformansCsv"] = "Performans.csv",
        ["PerformansTxt"] = "Performans.txt",
        ["TradeHistoryCsv"] = "TradeHistory.csv",
        ["TradeHistoryTxt"] = "TradeHistory.txt",
        ["MetricsCsv"] = "Metrics.csv",
        ["MetricsTxt"] = "Metrics.txt",
        ["StatisticsMinimalCsv"] = "StatisticsMinimal.csv",
        ["StatisticsMinimalTxt"] = "StatisticsMinimal.txt",
        ["StatisticsFormattedTxt"] = "StatisticsFormatted.txt",
        ["StatisticsMinimalFormattedTxt"] = "StatisticsMinimalFormatted.txt",
        ["StatisticsGridTxt"] = "StatisticsGrid.txt",
        ["StatisticsMinimalGridTxt"] = "StatisticsMinimalGrid.txt",
        ["ListsCsv"] = "Lists.csv",
        ["ListsTxt"] = "Lists.txt",
        ["ListsMinimalCsv"] = "ListsMinimal.csv",
        ["ListsMinimalTxt"] = "ListsMinimal.txt",
        ["BundleNpz"] = "Bundle.npz",
        ["BundleViewJson"] = "Bundle.view.json",
        ["BundleReportsJson"] = "Bundle.reports.json"
    }.AsReadOnly();

    internal static ReportSettings Default { get; } = new(
        Formats.Values.ToDictionary(key => key, key => "SingleTrader" + key));

    internal IReadOnlyDictionary<string, string> Files { get; }
    public int EnabledCount => Files.Count;
    public bool Enabled => EnabledCount > 0;

    internal ReportSettings(Dictionary<string, string> files) => Files = files.AsReadOnly();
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
