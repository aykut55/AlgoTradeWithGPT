using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Data;

public sealed record ReadDataSettings(
    string StockDataFile, FilterMode Mode, int N1, int N2, DateTime? Dt1, DateTime? Dt2, decimal P1 = 0, decimal P2 = 0);

public sealed record SingleSymbolSettings(
    string Symbol, string Period,
    FilterMode Mode, int N1, int N2, DateTime? Dt1, DateTime? Dt2, decimal P1 = 0, decimal P2 = 0)
{
    public ReadDataSettings ForFile(string filePath) =>
        new(filePath, Mode, N1, N2, Dt1, Dt2, P1, P2);
}

public sealed record ReadMultipleDataSettings(
    IReadOnlyList<string> Symbols, IReadOnlyList<string> Periods,
    FilterMode Mode, int N1, int N2, DateTime? Dt1, DateTime? Dt2, decimal P1 = 0, decimal P2 = 0)
{
    public string DefaultSymbol { get; init; } = Symbols.FirstOrDefault() ?? "";
    public string DefaultPeriod { get; init; } = "";
    public bool UseDefaultPeriod { get; init; } = true;

    public ReadDataSettings ForFile(string filePath) =>
        new(filePath, Mode, N1, N2, Dt1, Dt2, P1, P2);
}

public static class StockPeriod
{
    public static string Normalize(string period) =>
        int.TryParse(period, out int minutes) ? minutes.ToString("D2") : period.ToUpperInvariant();
}
