using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Configuration;

public sealed record AppConfig(AppSettings AppSettings);

public sealed record AppSettings(
    IReadOnlyDictionary<string, string> DataDirectories,
    ReadDataSettings ReadData);
