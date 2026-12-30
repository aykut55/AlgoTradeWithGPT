using AlgoTrade.Core;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.StockDataReader;
using AlgoTrade.Core.Trading;
using System.Collections.Concurrent;
using System.Text;

internal sealed partial class Program
{
    private bool IsSingle => algoTrader.Settings.ReadData.ReadMode is
        ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod;

    //Aykut Boorkmark 032 - Program.ReadData ile okuma akışına gir.
    private bool ReadData()
    {
        //Aykut Boorkmark 033 - Önceki veri bağlantılarını temizle.
        algoTrader.ClearAllData();
        bool loaded = false;
        try
        {
            //Aykut Boorkmark 035 - SingleData için tek dosya yolunu izle.
            if (IsSingle)
                //Aykut Boorkmark 036 - Önce ayarları bul, sonra ReadSingleData çağır.
                loaded = ReadSingleData(algoTrader.GetSingleDataSettings());
            else
            {
                var settings = algoTrader.Settings.ReadData.ReadMultipleData;
                loaded = ReadMultipleData(settings);
                if (loaded)
                    algoTrader.SelectDefaultPeriod(settings);
            }

            if (!loaded && !RunStop.Check())
                ConsoleOutput.WriteLine("Data could not be loaded.");

            //Aykut Boorkmark 065 - Okuma sonucunu menüye döndür.
            return loaded;
        }
        finally
        {
            if (!loaded)
                algoTrader.ClearAllData();
        }
    }

    //Aykut Boorkmark 038 - Tek CSV dosyasını oku.
    private bool ReadSingleData(ReadDataSettings settings)
    {
        try
        {
            ConfigLog.Write(algoTrader.Settings);
            //Aykut Boorkmark 039 - Okuyucuya ayarları ve üç callback metodunu ver.
            var stockDataReader = algoTrader.ReadData(settings, OnReadMetaData, OnProgress, OnReadData);
            if (stockDataReader == null || !stockDataReader.IsDataReady)
                return false;

            //Aykut Boorkmark 060 - Okunan seriyi aktif veri olarak ata.
            algoTrader.SetData(stockDataReader, settings);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            logger.WriteError($"Could not read {settings.StockDataFile}", ex);
            return false;
        }
    }

    private void UseSingleSample()
    {
        // Aktif veriyi kullanma örneği
        var active = algoTrader.GetData();
        var bars = active.Bars;
        var metadata = active.Metadata;

        var symbol = metadata.GetValueOrDefault("GrafikSembol", "N/A");
        var period = metadata.GetValueOrDefault("GrafikPeriyot", "N/A");
        int count = bars.Count;

        /*logger.WriteLine($"{symbol} | {period} | {count} bars");

        if (count > 0)
        {
            var firstBar = bars[0];
            var lastBar = bars[count - 1];

            logger.WriteLine($"First bar: {firstBar.DateTime:yyyy.MM.dd HH:mm:ss}");
            logger.WriteLine($"Last bar : {lastBar.DateTime:yyyy.MM.dd HH:mm:ss}");

            // Son üç bar
            for (int i = Math.Max(0, count - 3); i < count; i++)
            {
                var bar = bars[i];
                logger.WriteLine($"{bar.DateTime:yyyy.MM.dd HH:mm:ss} | Open {bar.Open} | High {bar.High} | Low {bar.Low} | Close {bar.Close} | Volume {bar.Volume}");
            }
        }*/
    }

    private bool ReadMultipleData(ReadMultipleDataSettings settings)
    {
        // Çoklu sembol ve periyot okuma
        var symbols = settings.Symbols;
        var periods = settings.Periods;

        var files = algoTrader.ScanFiles(symbols, periods, skipMissing: true);
        ConfigLog.Write(algoTrader.Settings);
        int expected = symbols.Count * periods.Count;
        int loaded = 0;

        foreach (var file in files)
        {
            if (RunStop.Check()) break;
            token.ThrowIfCancellationRequested();
            var fileSettings = settings.ForFile(file.FullName);
            try
            {
                var reader = algoTrader.ReadData(fileSettings, OnReadMetaData, OnProgress, OnReadData);
                if (reader == null || !reader.IsDataReady)
                    continue;

                if (!AlgoTrader.MatchesFile(reader.GetMetaData(), file))
                {
                    logger.WriteError($"CSV symbol or period does not match {file.FullName}");
                    continue;
                }

                algoTrader.SetData(reader, fileSettings);
                loaded++;

                // İleride burada çalıştırabiliriz.
                // algoTrader.RunSingleTrader();
                // algoTrader.RunOptimization();
                // algoTrader.RunAgent();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                logger.WriteError($"Could not read {file.FullName}", ex);
            }
        }

        logger.WriteLine($"CSV files loaded: {loaded}/{expected}");
        return loaded == expected;
    }

    private void UseMultipleSample()
    {
        // Bellekteki verilere sembol ve periyot ile erişim örneği
        if (algoTrader.HasData("VIP-X030-T", "05") &&
            algoTrader.HasData("THYAO", "60") &&
            algoTrader.HasData("GARAN", "G"))
        {
            var data1 = algoTrader.GetData("VIP-X030-T", "05");
            var data2 = algoTrader.GetData("THYAO", "60");
            var data3 = algoTrader.GetData("GARAN", "G");
        }

        // Temizleme örnekleri
        algoTrader.ClearActiveData();             // Aktif seçimi bırak, serileri sakla.
        algoTrader.ClearData("VIP-X030-T", "05"); // Yalnızca 5 dakikalık seriyi kaldır.
        algoTrader.ClearData("THYAO", "60");      // Yalnızca 60 dakikalık seriyi kaldır.
        algoTrader.ClearData("GARAN");            // GARAN'ın tüm periyotlarını kaldır.

        // Kalan tüm seriler için RunOnce() içinde algoTrader.ClearAllData() çağrılıyor.
    }

    #region Okuyucu olayları

    //Aykut Boorkmark 049 - Sembol, periyot ve tarih aralığını yaz.
    private static void OnReadMetaData(StockDataReader sender, ConcurrentDictionary<string, string> metaData)
    {
        if (!sender.IsMetaDataRead) return;

        const int padding = 18;
        var sb = new StringBuilder();
        sb.AppendLine($"{"\tRecord Time".PadRight(padding)}: {metaData.GetValueOrDefault("Kayit_Zamani", "N/A")}");
        sb.AppendLine($"{"\tChart Symbol".PadRight(padding)}: {metaData.GetValueOrDefault("GrafikSembol", "N/A")}");
        sb.AppendLine($"{"\tChart Period".PadRight(padding)}: {metaData.GetValueOrDefault("GrafikPeriyot", "N/A")}");
        sb.AppendLine($"{"\tBar Count".PadRight(padding)}: {metaData.GetValueOrDefault("BarCount", "N/A")}");
        sb.AppendLine($"{"\tStart Date".PadRight(padding)}: {metaData.GetValueOrDefault("Baslangic_Tarihi", "N/A")}");
        sb.AppendLine($"{"\tEnd Date".PadRight(padding)}: {metaData.GetValueOrDefault("Bitis_Tarihi", "N/A")}");
        sb.Append($"{"\tFormat".PadRight(padding)}: {metaData.GetValueOrDefault("Format", "N/A")}");
        logger.WriteLine(sb.ToString());
    }

    //Aykut Boorkmark 055 - Ara sayacı veya son kayıt sayısını göster.
    private static void OnProgress(StockDataReader sender, int count, bool isCompleted)
    {
        var consoleLogger = LogManager.GetConsoleLogger();
        if (isCompleted)
        {
            consoleLogger.Write($"\r\tRecord count     : {count}");
            consoleLogger.WriteLine("");
        }
        else
        {
            consoleLogger.Write($"\r\tRecord no        : {count}");
        }
    }

    //Aykut Boorkmark 058 - Okuma tamamlandığında çalışan callback.
    private static void OnReadData(StockDataReader sender, List<StockData> data, long elapsedMs)
    {
        /*
        const int padding = 18;
        const string dateFormat = "yyyy.MM.dd HH:mm:ss";
        var firstBar = data.Count > 0 ? data[0].DateTime.ToString(dateFormat) : "N/A";
        var lastBar = data.Count > 0 ? data[^1].DateTime.ToString(dateFormat) : "N/A";

        var sb = new StringBuilder();
        sb.AppendLine($"{"\tBar Count".PadRight(padding)}: {data.Count}");
        sb.AppendLine($"{"\tElapsed".PadRight(padding)}: {elapsedMs} ms");
        sb.AppendLine($"{"\tFirst Bar".PadRight(padding)}: {firstBar}");
        sb.Append($"{"\tLast Bar".PadRight(padding)}: {lastBar}");
        logger.WriteLine(sb.ToString());
        */
    }

    #endregion

}
