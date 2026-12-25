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

    //Aykut Boorkmark 037 - SingleData için yapılandırılmış CSV ayarlarını döndür.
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

    //Aykut Boorkmark 040 - Olayları alan ReadData metodu.
    public Reader ReadData(
        ReadDataSettings settings,
        Action<Reader, ConcurrentDictionary<string, string>> onReadMetaData,
        Action<Reader, int, bool> onProgress,
        Action<Reader, List<StockData>, long> onReadData)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var reader = _reader.Value;

        //Aykut Boorkmark 041 - Okuyucu olaylarını bu okuma için bağla.
        reader.OnReadMetaData += onReadMetaData;
        reader.OnProgress += onProgress;
        reader.OnReadData += onReadData;

        try
        {
            //Aykut Boorkmark 042 - Okuyucu ve ayarlarla okumaya geç.
            ReadData(reader, settings);
            return reader;
        }
        finally
        {
            //Aykut Boorkmark 059 - Okuyucunun geçici olay aboneliklerini kaldır.
            reader.OnReadMetaData -= onReadMetaData;
            reader.OnProgress -= onProgress;
            reader.OnReadData -= onReadData;
        }
    }

    //Aykut Boorkmark 043 - Okuma öncesi parametreleri doğrula.
    public void ReadData(Reader reader, ReadDataSettings settings)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(settings);

        //Aykut Boorkmark 044 - CSV okuma işlemini başlat.
        ReadStockData(reader, settings);
        if (!reader.IsDataReady && !RunStop.Check())
            _logger.WriteWarning($"No bars available for {settings.StockDataFile}");
    }

    //Aykut Boorkmark 061 - Okuyucunun listesini kopyalamadan paylaş.
    public void SetData(Reader reader, ReadDataSettings settings) => SetData(ShareData(reader), settings);

    //Aykut Boorkmark 063 - Veriyi ve kullanılan okuma ayarlarını sakla.
    public void SetData(LoadedStockData data, ReadDataSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        SetData(data);
        _lastSingleSettings = settings with { StockDataFile = Path.GetFullPath(settings.StockDataFile) };
    }
}
