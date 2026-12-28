using System.Text.Json;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

internal sealed partial class SingleTraderReport
{
    private readonly ReportRun Trader;
    private readonly string directory;
    private readonly LoadedStockData Data;
    private readonly string StrategyName;
    private readonly LogManager logger = LogManager.GetInstance();
    private TraderLists Lists => Trader.Lists;
    private int Last => Lists.LastBarIndex;
    private int latest = -1, previous = -1, buy = -1, sell = -1, flat = -1;

    internal SingleTraderReport(ReportRun trader, string outputDirectory)
    {
        Trader = trader;
        directory = outputDirectory;
        Data = trader.Data;
        StrategyName = trader.Lists.StrategyName;
    }

    internal Dictionary<string, string> CalculateSelected(Optimization.OptimizationStatistics selection)
    {
        if (selection.Executions) FindLastExecutions();
        Hesapla(Last, selection);
        return StatisticsMap;
    }

    // Optimizasyon satırındaki istatistikler eksiksiz hesaplanır. Dosya raporu kesilebilir.
    private bool exporting;
    private bool StopReport(int processed) => exporting && RunStop.AtBoundary(processed);

    private void FindLastExecutions()
    {
        for (int i = 0; i <= Last && !StopReport(i); i++)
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
    private bool Enabled(string suffix) => Trader.Reports.Files.ContainsKey(suffix);
    private readonly string pending = "." + Guid.NewGuid().ToString("N") + ".partial";
    private string Destination(string key) => Path.Combine(directory, Trader.Reports.Files[key]);
    private string FileName(string suffix) => Destination(suffix) + pending;

    internal void Save()
    {
        if (!Lists.IsFinalized || Lists.BarCount == 0 || Data.Bars.Count != Lists.DataCount)
            throw new InvalidOperationException("Export requires the completed run and its original data.");

        exporting = true;
        var target = new DirectoryInfo(Path.GetFullPath(directory));
        for (var parent = target; parent != null; parent = parent.Parent)
        {
            if (parent.Exists && parent.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new IOException($"Unsafe report directory: {parent.FullName}");
        }
        target.Create();
        if (target.EnumerateFileSystemInfos().Any(f => f.Attributes.HasFlag(FileAttributes.ReparsePoint) &&
            Trader.Reports.Files.Values.Contains(f.Name, StringComparer.OrdinalIgnoreCase)))
            throw new IOException($"Unsafe report file in {directory}");
        logger.WriteDetail($"[WriteTraderDataToFilesAsync] SingleTrader #{Trader.Id} | Saving statistics to files... {directory}");
        logger.WriteSection($"SingleTrader #{Trader.Id} reports");
        logger.WriteLine($"        Directory        : {directory}");
        if (Enabled("Bundle.npz") || Enabled("Metrics.csv") || Enabled("Metrics.txt") ||
            Trader.Reports.Files.Keys.Any(key => key.StartsWith("Statistics", StringComparison.Ordinal)))
        {
            if (!RunStop.Check()) FindLastExecutions();
            if (!RunStop.Check()) Hesapla(Last);
        }

        var files = new List<string>();
        string section = "";
        void WriteGroup(string title, Action save, params string[] keys)
        {
            var active = keys.Where(Enabled).ToArray();
            if (active.Length > 0 && !RunStop.Check())
            {
                if (section != title)
                {
                    section = title;
                    logger.WriteSection("        " + title);
                }

                logger.WriteLine();
                foreach (string key in active)
                {
                    string category = key switch
                    {
                        "Performans.csv" or "Performans.txt" => "performance",
                        "TradeHistory.csv" or "TradeHistory.txt" => "trade history",
                        "Metrics.csv" or "Metrics.txt" => "metrics",
                        "Bundle.npz" => "chart data",
                        "Bundle.view.json" => "chart settings",
                        "Bundle.reports.json" => "report index",
                        _ when key.StartsWith("Lists", StringComparison.Ordinal) => "bar lists",
                        _ => "statistics"
                    };
                    logger.WriteLine($"\tSaving {category} to {Trader.Reports.Files[key]}...");
                }
                long started = Environment.TickCount64;
                save();
                // Yazıcılar kapandı. Yarım gruplar önceki geçerli dosyaların üzerine taşınmaz.
                if (RunStop.Check()) return;
                foreach (string key in active)
                    File.Move(FileName(key), Destination(key), true);
                if (title == "Bar lists")
                    logger.WriteLine($"        {GrafikSembol} / {GrafikPeriyot} · Bar listeleri tamamlandı · %100 · {Last + 1:N0} bar · {Environment.TickCount64 - started:N0} ms");
                foreach (string key in active)
                {
                    logger.WriteLine($"\t{Trader.Reports.Files[key]} saved.");
                    if (key.EndsWith(".txt") || key.EndsWith(".csv"))
                        files.Add(key);
                }
            }
        }

        const string stats = "Statistics";
        const string trades = "Performance, trade history and metrics";
        const string summary = "Summary and grid reports";
        const string bundle = "Chart bundle and report index";
        void WriteStatistics(string title, string key, Action<string> save) =>
            WriteGroup(title, () => save(FileName(key)), key);

        WriteStatistics(stats, "Statistics.csv", SaveToCsv);
        WriteStatistics(stats, "Statistics.txt", SaveToTxt);
        WriteGroup(trades, SaveTrades, "Performans.csv", "Performans.txt", "TradeHistory.csv", "TradeHistory.txt");
        WriteGroup(trades, SaveMetrics, "Metrics.csv", "Metrics.txt");
        WriteStatistics(summary, "StatisticsMinimal.csv", SaveToCsvMinimal);
        WriteStatistics(summary, "StatisticsMinimal.txt", SaveToTxtMinimal);
        WriteStatistics(summary, "StatisticsFormatted.txt", SaveToTxtFormatted);
        WriteStatistics(summary, "StatisticsMinimalFormatted.txt", SaveToTxtMinimalFormatted);
        WriteStatistics(summary, "StatisticsGrid.txt", SaveToTxtGrid);
        WriteStatistics(summary, "StatisticsMinimalGrid.txt", SaveToTxtMinimalGrid);
        WriteGroup("Bar lists", SaveBars, "Lists.csv", "Lists.txt", "ListsMinimal.csv", "ListsMinimal.txt");
        WriteGroup(bundle, SaveBundle, "Bundle.npz");
        WriteGroup(bundle, SaveView, "Bundle.view.json");
        WriteGroup(bundle, () => WriteReportIndex(files), "Bundle.reports.json");
        if (!RunStop.Check()) logger.WriteDetail("[WriteTraderDataToFilesAsync] File writing completed.");
    }

    private void WriteReportIndex(List<string> files)
    {
        var index = new
        {
            Bundle = Trader.Reports.Files.GetValueOrDefault("Bundle.npz", ""),
            TraderType = "SingleTrader",
            GeneratedAt = DateTimeOffset.Now,
            Files = files.Select(key => new
            {
                Name = Path.GetFileNameWithoutExtension(Trader.Reports.Files[key]),
                Type = key.StartsWith("Performans", StringComparison.Ordinal) ? "performance"
                    : key.StartsWith("Statistics", StringComparison.Ordinal) || key.StartsWith("Metrics", StringComparison.Ordinal)
                        ? "statistics" : "trade-list",
                Format = Path.GetExtension(key).TrimStart('.'),
                Path = Trader.Reports.Files[key]
            })
        };
        string json = JsonSerializer.Serialize(index, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FileName("Bundle.reports.json"), json.ReplaceLineEndings("\r\n"));
    }
}
