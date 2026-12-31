using System.Text.Json;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Configuration;

public sealed record AppConfig(AppSettings AppSettings);

public sealed record WalkForwardSettings(int TrainingBars = 20000, int TestBars = 5000, int Windows = 3,
    string Metric = "NetReturnPercent", int MinimumTrades = 1, string StartMode = "Auto");

public sealed record ScriptSettings
{
    public string File { get; init; } = "01_RunSingleTraderWithProgressAsync.csx";
    public string ArchiveFile { get; init; } = "";
    public bool RunOnAutomatic { get; init; }
    public JsonElement Args { get; init; } = JsonSerializer.SerializeToElement(new { });
}

public sealed record AppSettings(
    IReadOnlyDictionary<string, string> DataDirectories,
    ReadDataConfig ReadData,
    ChartSettings ChartSettings,
    int MenuTimeoutSeconds = 5,
    RunMode RunMode = RunMode.Interactive,
    int SingleTraderCount = 1,
    string StrategyFile = "")
{
    public WalkForwardSettings WalkForward { get; init; } = new();
    public ConsoleColorSettings ConsoleColors { get; init; } = new();
    internal string ConfigPath { get; init; } = "";
    internal Dictionary<string, byte[]> ConfigFiles { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<string, JsonElement> ConfigLinks { get; init; } = new Dictionary<string, JsonElement>();
    public string OverrideGroup { get; init; } = "";
    public string MarketId { get; init; } = "";
    public string StrategyId { get; init; } = "";
    public string StrategyVersion { get; init; } = "";
    public string StrategyVersionName { get; init; } = "";
    public string ChartId { get; init; } = "";
    public OptimizationSettings Optimization { get; init; } = new();
    public bool RunConfirmedMultipleOptimizationOnAutomatic { get; init; }
    public bool RunConfirmedOptimizationOnAutomatic { get; init; }
    public int SingleTraderProgressEveryPercent { get; init; } = 5;
    public bool ValidateTrader { get; init; }
    public ScriptSettings ScriptConfig { get; init; } = new();
    public Scripting.BridgeSettings CSharpBridge { get; init; } = new();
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

public sealed record ChartReportProfile(int Id, string Name, string[] Files);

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
    public string MultipleTraderListsCsv { get; internal init; } = "";
    public string MultipleTraderListsTxt { get; internal init; } = "";
    public bool ExportSignals { get; internal init; }
    public bool FullSignals { get; internal init; }
    public bool HasReports => Files.Count > 0;
    public IReadOnlyList<ChartReportProfile> ChartProfiles { get; internal init; } = [];
    public IEnumerable<string> AvailableReports => Files.Keys;

    // İstemci yalnızca etkin biçimleri seçebilir. Dosya adları sunucudan gelir.
    public ReportSettings SelectChartReports(int id, string[]? custom)
    {
        var selected = custom ?? ChartProfiles.FirstOrDefault(p => p.Id == id)?.Files
            ?? throw new ArgumentException($"Bilinmeyen grafik rapor profili: {id}");
        var files = new Dictionary<string, string>();
        foreach (string key in selected)
        {
            if (!Files.TryGetValue(key, out var name) || !files.TryAdd(key, name))
                throw new ArgumentException($"Geçersiz veya tekrarlanan rapor: {key}");
        }
        return new ReportSettings(files);
    }
    public bool SaveBinary { get; init; }
    public bool KeepHistory { get; init; }
    public bool LoadBinary { get; init; }
    public string BinaryDirectory { get; init; } = "outputs/binaries/singleTrader";
    public string BinaryFileName { get; init; } = "SingleTrader.stb";
    public string BinaryInputDirectory { get; init; } = "inputs/binaries";
    public string BinaryFilePath { get; init; } = "";
    public int EnabledCount => Files.Count + (ExportSignals ? 1 : 0) + (SaveBinary ? (KeepHistory ? 2 : 1) : 0);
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
    public string[] PlotColors { get; init; } = [];
    public ViewRangeSettings ViewRange { get; init; } = new();
    public StrategyExecutionSettings StrategyExecution { get; init; } = new();
    public PanStepSettings PanStep { get; init; } = new();
    public PanelLayoutSettings PanelLayout { get; init; } = new();
}

public sealed record ViewRangeSettings
{
    public string Mode { get; init; } = "Default";
    public double NormalBarWidth { get; init; } = 4;
    public double WideBarWidth { get; init; } = 2.5;
    public double UltraBarWidth { get; init; } = 1.5;
    public int LastN { get; init; } = 1000;
    public int FirstN { get; init; } = 1000;
    public int RangeStart { get; init; }
    public int RangeCount { get; init; }
}

public sealed record PanelLayoutSettings
{
    public bool VerticalScrollEnabled { get; init; } = true;
    public PanelDefaults Default { get; init; } = new();
    public PanelOverride[] Overrides { get; init; } = [];
}

public sealed record PanelDefaults
{
    public double HeightWeight { get; init; } = 1;
    public int MinHeight { get; init; } = 100;
    public bool Visible { get; init; } = true;
}

public sealed record PanelOverride
{
    public string Panel { get; init; } = "";
    public double? HeightWeight { get; init; }
    public int? MinHeight { get; init; }
    public bool? Visible { get; init; }
}

public sealed record StrategyExecutionSettings
{
    public string Mode { get; init; } = "DefaultOnly";
    public bool CacheResults { get; init; } = true;
    public bool ShowPeriodStatus { get; init; } = true;
    public bool SaveBinary { get; init; }
    public bool WriteReports { get; init; }
    public int ReportProfileId { get; init; }
}

public sealed record PanStepSettings
{
    public string Mode { get; init; } = "VisibleScreenWidth";
    public int UserDefined { get; init; } = 100;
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
