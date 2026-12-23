using System.Text.Json;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

internal sealed partial class SingleTraderReport
{
    private readonly SingleTrader Trader;
    private readonly string directory;
    private readonly LoadedStockData Data;
    private readonly string StrategyName;
    private readonly DateTime runStart;
    private readonly LogManager logger = LogManager.GetInstance();
    private TraderLists Lists => Trader.Lists;
    private int Last => Lists.LastBarIndex;
    private int latest = -1, previous = -1, buy = -1, sell = -1, flat = -1;

    internal SingleTraderReport(SingleTrader trader, string outputDirectory)
    {
        Trader = trader;
        directory = outputDirectory;
        Data = trader.Data;
        StrategyName = trader.Strategy.GetType().Name;
        runStart = trader.RunStart;
    }

    private void FindLastExecutions()
    {
        for (int i = 0; i <= Last; i++)
        {
            string direction = Lists.DirectionList[i];
            if (direction.Length > 0)
            {
                previous = latest;
                latest = i;
                switch (direction)
                {
                    case "Long": buy = i; break;
                    case "Short": sell = i; break;
                    case "Flat": flat = i; break;
                }
            }
        }
    }

    private string Direction(int i) => i < 0 ? "" : Lists.DirectionList[i] switch
    {
        "Long" => "A", "Short" => "S", "Flat" => "F", _ => ""
    };

    private double Price(int i) => i < 0 ? 0 : Lists.ExecutionPriceList[i];
    private double Percent(double value) => Lists.InitialCapital == 0 ? 0 : 100 * value / Lists.InitialCapital;
    private string FileName(string suffix) => Path.Combine(directory, "SingleTrader" + suffix);

    internal void Save()
    {
        if (!Trader.AnalysisCompleted || Lists.BarCount == 0 || Trader.RunStart != runStart || Data.Bars.Count == 0)
            throw new InvalidOperationException("Export requires the completed run and its original data.");

        var target = new DirectoryInfo(Path.GetFullPath(directory));
        for (var parent = target; parent != null; parent = parent.Parent)
        {
            if (parent.Exists && parent.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new IOException($"Unsafe report directory: {parent.FullName}");
        }
        target.Create();
        if (target.EnumerateFileSystemInfos("SingleTrader*").Any(f => f.Attributes.HasFlag(FileAttributes.ReparsePoint)))
            throw new IOException($"Unsafe report file in {directory}");
        logger.WriteLine($"[WriteTraderDataToFilesAsync] SingleTrader #{Trader.Id} | Saving statistics to files... {directory}");
        FindLastExecutions();
        Hesapla(Last);
        var files = new List<string>();

        void WriteGroup(Action save, params string[] suffixes)
        {
            foreach (string suffix in suffixes)
                logger.WriteLine($"    Saving SingleTrader{suffix}...");
            save();
            foreach (string suffix in suffixes)
            {
                logger.WriteLine($"    SingleTrader{suffix} saved.");
                if (suffix.EndsWith(".txt") || suffix.EndsWith(".csv"))
                    files.Add("SingleTrader" + suffix);
            }
        }

        void WriteStatistics(string suffix, Action<string> save) =>
            WriteGroup(() => save(FileName(suffix)), suffix);

        WriteStatistics("Statistics.csv", SaveToCsv);
        WriteStatistics("Statistics.txt", SaveToTxt);
        WriteGroup(SaveTrades, "Performans.csv", "Performans.txt", "TradeHistory.csv", "TradeHistory.txt");
        WriteGroup(SaveMetrics, "Metrics.csv", "Metrics.txt");
        WriteStatistics("StatisticsMinimal.csv", SaveToCsvMinimal);
        WriteStatistics("StatisticsMinimal.txt", SaveToTxtMinimal);
        WriteStatistics("StatisticsFormatted.txt", SaveToTxtFormatted);
        WriteStatistics("StatisticsMinimalFormatted.txt", SaveToTxtMinimalFormatted);
        WriteStatistics("StatisticsGrid.txt", SaveToTxtGrid);
        WriteStatistics("StatisticsMinimalGrid.txt", SaveToTxtMinimalGrid);
        WriteGroup(SaveBars, "Lists.csv", "Lists.txt", "ListsMinimal.csv", "ListsMinimal.txt");
        logger.WriteLine("[WriteTraderDataToFilesAsync] File writing completed.");
        WriteGroup(SaveBundle, "Bundle.npz", "Bundle.view.json");
        WriteGroup(() => WriteReportIndex(files), "Bundle.reports.json");
        logger.WriteLine($"[BundleReports] Rapor paketi oluşturuldu: {FileName("Bundle.reports.json")}");
    }

    private void WriteReportIndex(List<string> files)
    {
        var index = new
        {
            Bundle = "SingleTraderBundle.npz",
            TraderType = "SingleTrader",
            GeneratedAt = DateTimeOffset.Now,
            Files = files.Select(file => new
            {
                Name = Path.GetFileNameWithoutExtension(file),
                Type = file.Contains("Performans") ? "performance"
                    : file.Contains("Statistics") || file.Contains("Metrics") ? "statistics" : "trade-list",
                Format = Path.GetExtension(file).TrimStart('.'),
                Path = file
            })
        };
        string json = JsonSerializer.Serialize(index, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FileName("Bundle.reports.json"), json.ReplaceLineEndings("\r\n"));
    }
}
