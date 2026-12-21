namespace AlgoTrade.Core.Data;

public sealed class LoadedStockData
{
    public static LoadedStockData Empty { get; } = new([], new Dictionary<string, string>());

    private readonly List<StockData> _bars;

    internal bool SharesBars(List<StockData> bars) => ReferenceEquals(_bars, bars);

    public IReadOnlyList<StockData> Bars { get; }
    public IReadOnlyDictionary<string, string> Metadata { get; }

    internal LoadedStockData(List<StockData> bars, IReadOnlyDictionary<string, string> metadata)
    {
        _bars = bars;
        Bars = bars.AsReadOnly();
        Metadata = new Dictionary<string, string>(metadata).AsReadOnly();
    }
}
