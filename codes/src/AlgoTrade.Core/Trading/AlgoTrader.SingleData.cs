using System.Collections.Concurrent;
using AlgoTrade.Core.Data;
using Reader = AlgoTrade.Core.StockDataReader.StockDataReader;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    private readonly Lazy<TraderDataReader> _reader = new();

    private sealed class TraderDataReader : Reader
    {
        // Clear ve Dispose, daha önce paylaşılan barları silmesin.
        public void DetachBars() => _data = [];
    }

    public ReadDataSettings GetSingleDataSettings()
    {
        var readData = Settings.ReadData;
        if (readData.ReadMode != Configuration.ReadMode.SingleSymbolSinglePeriod)
            return readData.ReadSingleData.SingleData;

        var settings = readData.ReadSingleData.SingleSymbolSinglePeriod;
        var file = ScanFiles([settings.Symbol], [settings.Period]).Single();
        return settings.ForFile(file.FullName);
    }

    public void LoadData(string stockDataFile = "")
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var settings = stockDataFile == ""
            ? GetSingleDataSettings()
            : Settings.ReadData.ReadSingleData.SingleData with { StockDataFile = stockDataFile };

        SetData(LoadedStockData.Empty);
        var reader = ReadData(settings);
        if (reader.IsDataReady)
            SetData(reader, settings);
    }

    public Reader ReadData(ReadDataSettings settings)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var reader = _reader.Value;
        ReadData(reader, settings);
        return reader;
    }

    public Reader ReadData(
        ReadDataSettings settings,
        Action<Reader, ConcurrentDictionary<string, string>> onReadMetaData,
        Action<Reader, int, bool> onProgress,
        Action<Reader, List<StockData>, long> onReadData)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var reader = _reader.Value;

        reader.OnReadMetaData += onReadMetaData;
        reader.OnProgress += onProgress;
        reader.OnReadData += onReadData;

        try
        {
            ReadData(reader, settings);
            return reader;
        }
        finally
        {
            reader.OnReadMetaData -= onReadMetaData;
            reader.OnProgress -= onProgress;
            reader.OnReadData -= onReadData;
        }
    }

    public void ReadData(Reader reader, ReadDataSettings settings)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(settings);

        ReadStockData(reader, settings);
        if (!reader.IsDataReady)
            _logger.WriteWarning($"No bars available for {settings.StockDataFile}");
    }

    public void SetData(Reader reader, ReadDataSettings settings) => SetData(ShareData(reader), settings);

    public void SetData(LoadedStockData data, ReadDataSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        SetData(data);
        _lastSingleSettings = settings with { StockDataFile = Path.GetFullPath(settings.StockDataFile) };
    }
}
