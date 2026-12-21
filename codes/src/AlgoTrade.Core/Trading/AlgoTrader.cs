using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader : IDisposable
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private readonly Dictionary<string, Dictionary<string, LoadedStockData>> _symbols = new(StringComparer.OrdinalIgnoreCase);
    private bool _disposed;
#nullable disable
    private readonly AppConfig _appConfig;
    private ReadDataSettings _lastSingleSettings = null;
#nullable restore

    public AppSettings Settings
    {
        get
        {
            if (_appConfig == null)
                throw new InvalidOperationException("Create AlgoTrader with AppConfig before loading data.");

            return _appConfig.AppSettings;
        }
    }

    public DataDirectoryScanner Data { get; } = new();
    public LoadedStockData LoadedData { get; private set; } = LoadedStockData.Empty;
    public bool IsDataReady => Bars.Count > 0;
    public IReadOnlyList<StockData> Bars => LoadedData.Bars;
    public IReadOnlyDictionary<string, string> Metadata => LoadedData.Metadata;
    public string SymbolName => Metadata.GetValueOrDefault("GrafikSembol", "N/A");
    public string SymbolPeriod => Metadata.GetValueOrDefault("GrafikPeriyot", "N/A");
    public IReadOnlyList<FileInfo> InputFiles => Data.FilesByDirectory.GetValueOrDefault("CsvFilesDir") ?? [];
    public IReadOnlyList<FileInfo> ConfigFiles => Data.FilesByDirectory.GetValueOrDefault("ConfigDir") ?? [];

    public AlgoTrader()
    {
        _logger.WriteLine("AlgoTrader created.");
    }

    public AlgoTrader(AppConfig appConfig) : this()
    {
        ArgumentNullException.ThrowIfNull(appConfig);
        _appConfig = appConfig;
    }

    public void SetData(LoadedStockData data)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(data);
        _lastSingleSettings = null;
        LoadedData = data;
        if (data.Bars.Count == 0)
        {
            _symbols.Clear();
            return;
        }

        if (!data.Metadata.TryGetValue("GrafikSembol", out var symbol) ||
            !data.Metadata.TryGetValue("GrafikPeriyot", out var period))
            return;

        var shortName = symbol[(symbol.IndexOf('\'') + 1)..];
        if (!_symbols.TryGetValue(shortName, out var periods))
        {
            periods = new Dictionary<string, LoadedStockData>(StringComparer.OrdinalIgnoreCase);
            _symbols.Add(shortName, periods);
        }

        _symbols[symbol] = periods;
        periods[StockPeriod.Normalize(period)] = data;
    }

    public LoadedStockData GetData() => LoadedData;

    public bool HasData(string symbol, params string[] periods)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return _symbols.TryGetValue(symbol, out var loaded) &&
            periods.All(period => loaded.ContainsKey(StockPeriod.Normalize(period)));
    }

    public LoadedStockData GetData(string symbol, string period)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_symbols.TryGetValue(symbol, out var loaded) &&
            loaded.TryGetValue(StockPeriod.Normalize(period), out var data))
            return data;

        throw new KeyNotFoundException($"No loaded data for {symbol} / {period}.");
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        if (_reader.IsValueCreated)
        {
            _reader.Value.DetachBars();
            _reader.Value.Dispose();
        }
        _lastSingleSettings = null;
        _symbols.Clear();
        LoadedData = LoadedStockData.Empty;
        _logger.WriteLine("AlgoTrader disposed.");
    }
}
