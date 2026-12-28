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
            Console.WriteLine("[ZigZag] Grafik sunucusu başlatılıyor...");
            var options = trader.Settings.ChartSettings.Charts.LightweightCharts;
            var chart = new LightweightChartsPlotter(options) { ZigZag = data, ZigZagArchive = archived, OutputDirectory = ZigZagExports };
            if (Interactive) chart.ExitApplication = RequestExit;
            chart.Add(data.Data);
            chart.ShowAsync(options.OpenBrowser == 1).GetAwaiter().GetResult();
        }
        else
            Console.WriteLine("[ZigZag] Grafik kapalı (ChartConfig.Enabled = 0).");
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
            Console.WriteLine("Charts are disabled.");
            return;
        }

        if (!trader.IsDataReady)
        {
            Console.WriteLine("Read data first with [1].");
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
