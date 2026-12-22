using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Configuration;

public sealed record AppConfig(AppSettings AppSettings);

public sealed record AppSettings(
    IReadOnlyDictionary<string, string> DataDirectories,
    ReadDataConfig ReadData);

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
