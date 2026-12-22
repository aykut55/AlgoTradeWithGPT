using AlgoTrade.Core;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Logging.Sinks;
using AlgoTrade.Core.StockDataReader;
using AlgoTrade.Core.Trading;
using AlgoTrade.LightweightCharts;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;

internal static class Program
{
    private static readonly LogManager logger = LogManager.GetInstance();
    private static readonly string rootDirectory = GetRootDirectory();
#nullable disable
    private static AlgoTrader algoTrader = null;
#nullable restore

    private static void Main(string[] args)
    {
        try
        {
            InitializeLogger();

            AppConfig appConfig = LoadConfig();

            var readMode = appConfig.AppSettings.ReadData.ReadMode;
            if (readMode == ReadMode.SingleSymbolMultiPeriod)
            {
                var settings = appConfig.AppSettings.ReadData.ReadMultipleData;
                var symbol = settings.Symbols[0];
                var defaultPeriod = settings.DefaultPeriod;

                logger.WriteLine($"Symbol : {symbol}");
                logger.WriteLine($"Period : {defaultPeriod}");
                logger.WriteLine();
            }

            algoTrader = new AlgoTrader(appConfig);

            bool showChart = algoTrader.Settings.ChartSettings.Enabled == 1 && !args.Contains("--no-chart");
            bool openBrowser = !args.Contains("--no-browser");
            switch (readMode)
            {
                case ReadMode.SingleData:
                case ReadMode.SingleSymbolSinglePeriod:
                    RunSingleData(showChart, openBrowser);
                    break;
                case ReadMode.SingleSymbolMultiPeriod:
                case ReadMode.MultiSymbolSinglePeriod:
                case ReadMode.MultiSymbolMultiPeriod:
                    RunMultipleData(showChart, openBrowser);
                    break;
            }
        }
        catch (Exception ex)
        {
            Environment.ExitCode = 1;
            LogManager.LogError("Program error.", ex);
            if (!logger.HasSink(LogSinks.Console))
                System.Console.Error.WriteLine(ex);
        }
        finally
        {
            if (algoTrader != null)
                algoTrader.Dispose();

            logger.WriteLine();

            logger.WriteLine(1 == 1, "Program finished.");

            logger.WriteLine();
            logger.Dispose();
        }
    }

    #region Başlangıç

    private static void InitializeLogger()
    {
        var logDirectory = Path.Combine(rootDirectory, "outputs", "logs");
        ClearLogDirectory(logDirectory);

        logger.RegisterSink(new ConsoleSink());
        logger.RegisterSink(new TraceSink());
        logger.RegisterSink(new DebugSink(logDirectory));
        logger.RegisterSink(new ErrorSink(logDirectory));
        logger.RegisterSink(new LogSink(logDirectory));
    }

    private static AppConfig LoadConfig()
    {
        var configPath = Path.Combine(rootDirectory, "inputs", "configs", "appConfig", "AppConfig.json");
        return AppConfigLoader.Load(configPath);
    }

    #endregion

    private static LightweightChartsPlotter CreateChart()
    {
        var settings = algoTrader.Settings.ChartSettings;
        return settings.Provider switch
        {
            "LightweightCharts" => new LightweightChartsPlotter(settings.Charts.LightweightCharts),
            _ => throw new NotSupportedException($"Unsupported chart provider: {settings.Provider}")
        };
    }

    private static void RunSingleData(bool showChart, bool openBrowser)
    {
        try
        {
            var settings = algoTrader.GetSingleDataSettings();

            if (ReadSingleData(settings))
            {
                UseSingleSample();
                if (showChart)
                {
                    var chart = CreateChart();
                    chart.Add(algoTrader.GetData());
                    chart.ShowAsync(openBrowser).GetAwaiter().GetResult();
                }
            }
            else
                Environment.ExitCode = 1;
        }
        finally
        {
            algoTrader.ClearAllData();
        }
    }

    private static void RunMultipleData(bool showChart, bool openBrowser)
    {
        try
        {
            var settings = algoTrader.Settings.ReadData.ReadMultipleData;

            if (ReadMultipleData(settings))
            {
                algoTrader.SelectDefaultPeriod(settings);

                if (showChart)
                {
                    var chart = CreateChart();
                    chart.AddMultiple(algoTrader);
                    chart.ShowAsync(openBrowser).GetAwaiter().GetResult();
                }
                UseMultipleSample();
            }
            else
                Environment.ExitCode = 1;
        }
        finally
        {
            algoTrader.ClearAllData();
        }
    }

    private static bool ReadSingleData(ReadDataSettings settings)
    {
        try
        {
            var stockDataReader = algoTrader.ReadData(settings, OnReadMetaData, OnProgress, OnReadData);
            if (stockDataReader == null || !stockDataReader.IsDataReady)
                return false;

            algoTrader.SetData(stockDataReader, settings);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            logger.WriteError($"Could not read {settings.StockDataFile}", ex);
            return false;
        }
    }

    private static void UseSingleSample()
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

    private static bool ReadMultipleData(ReadMultipleDataSettings settings)
    {
        // Çoklu sembol ve periyot okuma
        var symbols = settings.Symbols;
        var periods = settings.Periods;

        var files = algoTrader.ScanFiles(symbols, periods, skipMissing: true);
        int expected = symbols.Count * periods.Count;
        int loaded = 0;

        foreach (var file in files)
        {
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

    private static void UseMultipleSample()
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

        // Kalan tüm seriler için Main() içinde algoTrader.ClearAllData() çağrılıyor.
    }

    #region Okuyucu olayları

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

    #region Dizin işlemleri

    private static void ClearLogDirectory(string path)
    {
        var logs = new DirectoryInfo(path);
        var outputs = logs.Parent;
        if (outputs == null || outputs.Name != "outputs" || logs.Name != "logs" ||
            (outputs.Exists && outputs.Attributes.HasFlag(FileAttributes.ReparsePoint)) ||
            (logs.Exists && logs.Attributes.HasFlag(FileAttributes.ReparsePoint)))
        {
            throw new IOException($"Unsafe log directory: {path}");
        }

        logs.Create();
        foreach (var entry in logs.EnumerateFileSystemInfos())
        {
            if (entry is DirectoryInfo directory && !entry.Attributes.HasFlag(FileAttributes.ReparsePoint))
                directory.Delete(recursive: true);
            else
                entry.Delete();
        }
    }

    private static string GetRootDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AlgoTrade.sln")))
                return directory.FullName;

            directory = directory.Parent;
        }

        return AppContext.BaseDirectory;
    }

    #endregion
}
