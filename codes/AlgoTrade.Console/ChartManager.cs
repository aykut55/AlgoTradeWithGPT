using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Trading.Reports;
using AlgoTrade.Core.Trading;
using AlgoTrade.LightweightCharts;

internal sealed class ChartManager
{
    private readonly AlgoTrader trader;

    public required AlgoTrade.Core.Scripting.ArchiveScript ArchiveScript { get; init; }
    public required string ZigZagExports { get; init; }
    public bool Enabled { get; }
    public bool Interactive { get; set; }
    public bool ExitRequested { get; private set; }
    public void RequestExit() => ExitRequested = true;

#nullable disable
    private WeakReference<LoadedStockData> analysisData;
    private TraderLists analysisLists;
    private MultipleTraderReport groupReport;
#nullable restore

    private IReadOnlyDictionary<int, Func<string>> viewerArchives = new Dictionary<int, Func<string>>();
    private IReadOnlyList<ChildSignal> childSignals = [];
    private Lazy<SavedRun>? archive;
    private string inputPath = "";
    private readonly Func<bool, string> binaryDirectory;
    private readonly string chartLogs;
    private readonly Action<string> openViewer;

    public void ShowZigZag(AlgoTrade.Core.Trading.Analysis.ZigZagChartData data, bool archived)
    {
        if (Enabled)
        {
            ConsoleOutput.WriteLine("[ZigZag] Grafik sunucusu başlatılıyor...");
            var options = trader.Settings.ChartSettings.Charts.LightweightCharts;
            var chart = new LightweightChartsPlotter(options) { ZigZag = data, ZigZagArchive = archived, OutputDirectory = ZigZagExports };
            if (Interactive) chart.ExitApplication = RequestExit;
            chart.Add(data.Data);
            chart.ShowAsync(options.OpenBrowser == 1).GetAwaiter().GetResult();
        }
        else
            ConsoleOutput.WriteLine("[ZigZag] Grafik kapalı (ChartConfig.Enabled = 0).");
    }

    public void SetAnalysis(LoadedStockData data, TraderLists lists, Lazy<SavedRun>? saved, string inputPath)
    {
        analysisData = new WeakReference<LoadedStockData>(data);
        analysisLists = lists;
        archive = Enabled ? saved : null;
        this.inputPath = inputPath;
        groupReport = null!;
        childSignals = [];
        viewerArchives = new Dictionary<int, Func<string>>();
    }

    public void ShowSavedGroup(SavedGroup saved)
    {
        var chart = new LightweightChartsPlotter(saved.Main.ChartSettings.Charts.LightweightCharts)
        {
            ChildSignals = saved.Children.Select(c => new ChildSignal(c.Id, c.Name, c.Signals, c.Positions)).ToArray(),
            GroupReport = saved.Report,
            ViewerArchives = saved.Archives.ToDictionary(pair => pair.Key, pair => new Func<string>(() => pair.Value)),
            OpenViewer = openViewer
        };
        if (Interactive) chart.ExitApplication = RequestExit;
        chart.Add(saved.Main.Data);
        chart.SetAnalysis(saved.Main.Data, saved.Main.Lists);
        chart.ShowAsync(trader.Settings.ChartSettings.Charts.LightweightCharts.OpenBrowser == 1).GetAwaiter().GetResult();
    }

    public void ShowConfirmed(AlgoTrade.Core.Trading.Analysis.ConfirmedTrader pair, string folder, Action? onStarted = null)
    {
        var options = trader.Settings.ForSymbol(trader.SymbolName).ChartSettings.Charts.LightweightCharts;
        ShowConfirmed(folder, pair.Actual.Data, new ConfirmedSeries(pair.Virtual.Lists, pair.Actual.Lists, pair.Waiting),
            options, options.OpenBrowser == 1, pair.Actual.Reports,
            pair.Virtual.CreateReportWriter(pair.Virtual.Data), pair.Actual.CreateReportWriter(pair.Actual.Data), pair.GroupReport, pair.RunId, onStarted);
    }

    public void ShowConfirmed(AlgoTrade.Core.Trading.Analysis.ConfirmedArchive archive, string folder)
    {
        var series = new ConfirmedSeries(archive.Virtual.Lists, archive.Actual.Lists, archive.Waiting);
        ShowConfirmed(folder, archive.Actual.Data, series, archive.Actual.ChartSettings.Charts.LightweightCharts,
            trader.Settings.ChartSettings.Charts.LightweightCharts.OpenBrowser == 1,
            trader.Settings.ForSymbol(archive.Actual.Data.Metadata["GrafikSembol"]).Reports,
            archive.Virtual.WriteReports, archive.Actual.WriteReports, archive.GroupReport);
    }

    private void ShowConfirmed(string folder, LoadedStockData data, ConfirmedSeries series, LightweightChartsSettings options,
        bool openBrowser, ReportSettings reports, Action<string, ReportSettings> writeVirtual, Action<string, ReportSettings> writeActual,
        MultipleTraderReport? group, string runId = "", Action? onStarted = null)
    {
        var chart = new LightweightChartsPlotter(options)
        {
            Confirmation = series,
            ConfirmedReports = reports,
            GroupReport = group,
            ReportDirectory = Path.Combine(chartLogs, AlgoTrade.Core.Trading.Analysis.ConfirmedArchive.OutputName(folder))
        };
        if (Interactive) chart.ExitApplication = RequestExit;
        chart.Add(data);
        if (runId.Length > 0 ? reports.SaveBinary : AlgoTrade.Core.Trading.Analysis.ConfirmedArchive.IsComplete(folder))
        {
            chart.ViewerArchives = ConfirmedViewerArchives(folder, runId);
            chart.OpenViewer = openViewer;
        }
        chart.SetAnalysis(data, series.Actual, (directory, files) =>
            WriteConfirmedReports(directory, files, writeVirtual, writeActual));
        chart.ShowAsync(openBrowser, onStarted: onStarted).GetAwaiter().GetResult();
    }

    internal static IReadOnlyDictionary<int, Func<string>> ConfirmedViewerArchives(string folder, string runId = "")
    {
        string id = runId.Length > 0 ? runId : RunOutput.ReadId(folder);
        string Account(string name)
        {
            // Current yazım bitene kadar önceki koşumu gösterir.
            string path = "";
            if (id.Length > 0 && RunOutput.ReadId(folder) == id)
                path = Path.Combine(folder, name + ".stb");
            else if (runId.Length == 0)
                throw new InvalidOperationException("Teyitli koşum değişti. Grafiği arşivden açın.");
            return path;
        }

        return new Dictionary<int, Func<string>> { [0] = () => Account("Virtual"), [1] = () => Account("Actual") };
    }

    internal static void WriteConfirmedReports(string directory, ReportSettings reports,
        Action<string, ReportSettings> writeVirtual, Action<string, ReportSettings> writeActual, MultipleTraderReport? group = null)
    {
        using var output = new RunOutput(directory);
        writeVirtual(Path.Combine(output.Pending, "Virtual"), reports);
        if (RunStop.Check()) throw new OperationCanceledException();
        writeActual(Path.Combine(output.Pending, "Actual"), reports);
        if (group != null && (reports.MultipleTraderListsCsv.Length > 0 || reports.MultipleTraderListsTxt.Length > 0))
            group.Save(output.Pending, reports);
        if (RunStop.Check()) throw new OperationCanceledException();
        output.Publish();
        ConsoleOutput.WriteLine($"Sanal ve gerçek hesap raporları · {output.Current}");
    }

    public void SetMultipleAnalysis(LoadedStockData data, MultipleTrader group,
        IReadOnlyDictionary<int, Func<string>> archives, MultipleTraderReport report)
    {
        SetAnalysis(data, group.MainTrader.Lists, null, "");
        childSignals = ChildSignal.FromGroup(group);
        viewerArchives = archives;
        groupReport = report;
    }

    //Aykut Boorkmark 018 - Grafik etkinliğini JSON ayarından al.
    public ChartManager(AlgoTrader trader, Func<bool, string> binaryDirectory, string chartLogs, Action<string> openViewer)
    {
        this.binaryDirectory = binaryDirectory;
        this.chartLogs = chartLogs;
        this.openViewer = openViewer;
        this.trader = trader;
        Enabled = trader.Settings.ChartSettings.Enabled == 1;
    }

    //Aykut Boorkmark 117 - Veriyi ve grafik sağlayıcısını kontrol et.
    public void Show(Action? onStarted = null, Func<string, Task<PeriodAnalysis?>>? waitForPeriod = null)
    {
        if (!Enabled)
        {
            ConsoleOutput.WriteLine("Charts are disabled.");
            return;
        }

        if (!trader.IsDataReady)
        {
            ConsoleOutput.WriteLine("Read data first with [1].");
            return;
        }

        var settings = trader.Settings.ForSymbol(trader.SymbolName).ChartSettings;
        switch (settings.Provider)
        {
            case "LightweightCharts":
                //Aykut Boorkmark 118 - LightweightCharts sağlayıcısını çalıştır.
                ShowLightweightCharts(settings.Charts.LightweightCharts, onStarted, waitForPeriod);
                break;
            default:
                throw new NotSupportedException($"Unsupported chart provider: {settings.Provider}");
        }
    }

    //Aykut Boorkmark 119 - Grafik nesnesini oluştur.
    private void ShowLightweightCharts(LightweightChartsSettings settings, Action? onStarted, Func<string, Task<PeriodAnalysis?>>? waitForPeriod)
    {
        var primary = trader.GetData();
        bool hasAnalysis = analysisData != null && analysisData.TryGetTarget(out var data) && ReferenceEquals(data, primary);
        bool multiple = hasAnalysis && childSignals.Count > 0;
        var chart = multiple
            ? new LightweightChartsPlotter(settings) { ChildSignals = childSignals, GroupReport = groupReport }
            : new LightweightChartsPlotter(settings, trader) { WaitForPeriod = waitForPeriod };
        if (Interactive)
            chart.ExitApplication = RequestExit;
        var mode = trader.Settings.ReadData.ReadMode;
        if (multiple)
        {
            chart.ViewerArchives = viewerArchives;
            if (viewerArchives.Count > 0)
                chart.OpenViewer = openViewer;
            chart.Add(primary);
            chart.SetAnalysis(primary, analysisLists);
        }
        else if (hasAnalysis)
        {
            var lists = analysisLists;
            var reports = trader.Settings.Reports;
            bool save = reports.SaveBinary;
            if (reports.LoadBinary || save)
                chart.ArchiveDirectory = binaryDirectory(true);
            if (save)
                chart.OutputDirectory = binaryDirectory(false);
            chart.ReportDirectory = chartLogs;
            if (archive != null)
            {
                var run = archive.Value;
                primary = run.Data;
                lists = run.Lists;
            }
            if (mode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod)
                chart.Add(primary);
            else
                chart.AddMultiple(trader, primary);
            chart.OpenViewer = openViewer;
            chart.ArchiveScript = ArchiveScript;
            chart.SetAnalysis(primary, lists, archive != null
                ? archive.Value.WriteReports
                : trader.TraderManager.GetSingleTrader(0).CreateReportWriter(primary), inputPath);
        }
        else if (mode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod)
            chart.Add(primary);
        else
            chart.AddMultiple(trader);

        //Aykut Boorkmark 122 - Yerel sunucuyu başlat ve kapanmasını bekle.
        chart.ShowAsync(settings.OpenBrowser == 1, onStarted: onStarted).GetAwaiter().GetResult();
    }
}
