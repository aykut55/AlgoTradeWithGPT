using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Data;

public sealed record ReadDataSettings(
    string StockDataFile, FilterMode Mode, int N1, int N2, DateTime? Dt1, DateTime? Dt2);

public static class StockPeriod
{
    public static string Normalize(string period) =>
        int.TryParse(period, out int minutes) ? minutes.ToString("D2") : period.ToUpperInvariant();
}
