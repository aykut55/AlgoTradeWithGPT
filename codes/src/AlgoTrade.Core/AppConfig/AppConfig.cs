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
    public TradeParams TradeParams { get; init; } = new();
    public IReadOnlyDictionary<string, double> ContractMultipliers { get; init; } = new Dictionary<string, double>();

    public TradeParams CreateTradeParams(string symbol)
    {
        var parameters = TradeParams.Copy();
        if (ContractMultipliers.TryGetValue(symbol, out double multiplier))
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
