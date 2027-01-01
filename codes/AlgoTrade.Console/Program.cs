global using ConsoleOutput = AlgoTrade.Core.Logging.ConsoleOutput;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Logging.Sinks;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Scripting;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Trading.Reports;
using System.Text;
using AlgoTrade.LightweightCharts;

internal sealed partial class Program(AlgoTrader algoTrader, string rootDirectory, CancellationToken token = default)
{
    private static readonly LogManager logger = LogManager.GetInstance();
    private static void Main()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;

            //Aykut Boorkmark 001 - Başlangıçta loglamayı hazırla.
            string rootDirectory = GetRootDirectory();
            InitializeLogger(rootDirectory);

            //Aykut Boorkmark 006 - JSON ayarlarını yükle.
            AppConfig appConfig = LoadConfig(rootDirectory);

            //Aykut Boorkmark 013 - AlgoTrader nesnesini oluştur.
            using var engine = new AlgoTrader(appConfig);
            new Program(engine, rootDirectory).Start();
        }
        catch (Exception ex)
        {
            Environment.ExitCode = 1;
            LogManager.LogError("Program error.", ex);
            if (!logger.HasSink(LogSinks.Console))
                ConsoleOutput.Error(ex.ToString());
        }
        finally
        {
            logger.WriteLine();

            logger.WriteLine(1 == 1, "Program finished.");

            logger.WriteLine();
            //Aykut Boorkmark 136 - Log hedeflerini kapat ve uygulamayı bitir.
            logger.Dispose();
        }
    }

    internal void Start(Func<string>? select = null)
    {
        var charts = CreateChartManager();
        if (algoTrader.Settings.RunMode == RunMode.Automatic)
        {
            using var keyboard = new ConsoleStop(false);
            RunOnce(charts);
            if (RunStop.Check()) Environment.ExitCode = 130;
        }
        else
            RunMenu(select ?? new MenuManager(algoTrader.Settings.MenuTimeoutSeconds).ShowMainMenu, charts, select);
    }

    //Aykut Boorkmark 023 - Program.RunMenu içinde seçimleri işle.
    private void RunMenu(Func<string> select, ChartManager chartManager, Func<string>? readScriptInput)
    {
        chartManager.Interactive = true;
        while (!chartManager.ExitRequested)
        {
            //Aykut Boorkmark 024 - Menüyü göster ve seçimi al.
            string selection = select();
            using var keyboard = new ConsoleStop(readScriptInput == null,
                selection is "17" or "17a" or "17b" ? OpenQueryScannerViewer :
                selection is "14" or "14a" or "14b" ? OpenScannerViewer :
                selection is "13d" or "13e" or "13f" ? OpenConfirmedMultipleOptimizationViewer :
                selection is "10d" or "10e" or "10f" ? OpenConfirmedOptimizationViewer :
                selection is "4" or "4a" or "4b" or "7" or "7a" or "7b" or "8" ? OpenOptimizationViewer : null);
            try
            {
                LogManager.LogRaw($"[Menu] Selection={selection}", LogSinks.Log);
                if (selection is "1" or "2" or "5" or "9a" or "9d" or "9e" or "9f")
                    ClearSingleTraderBinaries();

                //Aykut Boorkmark 029 - Seçime göre ilgili dala geç.
                switch (selection)
                {
                    case "1":
                        ReadData();
                        break;
                    case "2":
                        if (EnsureData())
                            RunSingleTrader(chartManager);
                        break;
                    case "3":
                        if (HasData())
                            RunMultipleTrader(chartManager, token);
                        break;
                    //Aykut Boorkmark 030 - [5] Veriyi oku ve SingleTrader çalıştır.
                    case "5":
                        //Aykut Boorkmark 031 - Okuma başarılı olursa devam et.
                        if (ReadData())
                        {
                            //Aykut Boorkmark 066 - [5] Okuma başarılı. SingleTrader akışını başlat.
                            RunSingleTrader(chartManager);
                        }
                        //Aykut Boorkmark 132 - [5] bitti. Menü döngüsüne dön.
                        break;
                    case "6":
                        if (ReadData())
                            RunMultipleTrader(chartManager, token);
                        break;
                    case "9d":
                    case "9e":
                    case "9f":
                        ShowSavedRun(selection == "9d", chartManager, selection == "9f");
                        break;
                    case "9m":
                        ShowReplayPlaylist(chartManager, readScriptInput ?? MenuManager.ReadSubmenuInput);
                        break;
                    case "9j":
                    case "9k":
                    case "9l":
                        SelectMultipleTraderArchive(chartManager, readScriptInput ?? MenuManager.ReadSubmenuInput,
                            latest: selection == "9k", reportsOnly: selection == "9l");
                        break;
                    case "11" or "11a" or "11b" or "12" or "12a" or "12b":
                        AnalyzePositions(selection, readScriptInput ?? MenuManager.ReadSubmenuInput);
                        break;
                    case "10" or "13":
                        RunScript(chartManager, RunDirectory, selection == "13"
                            ? "06_RunConfirmedMultipleTrader.csx" : "05_RunConfirmedSingleTrader.csx");
                        break;
                    case "10a" or "10b" or "10c" or "13a" or "13b" or "13c":
                        OpenConfirmedRun(selection, chartManager, readScriptInput ?? MenuManager.ReadSubmenuInput);
                        break;
                    case "14" or "14a" or "14b":
                        RunStrategyScanner(selection);
                        break;
                    case "19" or "19b" or "19c":
                        if (ReadData() && !RunStop.Check())
                        {
                            algoTrader.RunWalkForward(rootDirectory, ConsoleOutput.WriteLine, token, selection switch
                            {
                                "19b" => WalkForwardMode.ConfirmedSingle,
                                "19c" => WalkForwardMode.ConfirmedMultiple,
                                _ => WalkForwardMode.Single
                            });
                            if (readScriptInput == null) WaitForQueryResult(() => LaunchViewer("", true, "/walk-forward"));
                        }
                        break;
                    case "19a":
                        LaunchViewer("", true, "/walk-forward");
                        break;
                    case "18":
                        PortfolioArchive.Run(rootDirectory, ConsoleOutput.WriteLine, token);
                        if (readScriptInput == null) WaitForQueryResult(OpenPortfolioViewer);
                        break;
                    case "18a":
                        OpenPortfolioViewer();
                        break;
                    case "18b":
                        LaunchViewer("", true, "/portfolio?archive=1");
                        break;
                    case "17c":
                        OpenQueryScannerViewer();
                        break;
                    case "17" or "17a" or "17b":
                        RunQueryScanner(selection);
                        if (readScriptInput == null) WaitForQueryResult(OpenQueryScannerViewer);
                        break;
                    case "15b" or "15c" or "16b" or "16c":
                        string kind = selection[1] == '5' ? "single" : "multiple";
                        string source = selection.EndsWith('b') ? "current" : "archive";
                        LaunchViewer("", true, $"/query-report?kind={kind}&source={source}");
                        break;
                    case "15d" or "16d":
                        int written = AlgoTrade.Core.Trading.Queries.QueryArchive.WriteReports(rootDirectory,
                            selection[1] == '6', ConsoleOutput.WriteLine);
                        ConsoleOutput.WriteLine($"[Query] Rapor yazılan arşiv · {written}");
                        break;
                    case "16g":
                        LaunchViewer("", true, "/query-report");
                        break;
                    case "15" or "15a" or "16" or "16a":
                        if (selection.EndsWith('a') ? ReadData() : EnsureData())
                        {
                            RunScript(chartManager, RunDirectory, selection.StartsWith("15", StringComparison.Ordinal)
                                ? "11_RunSingleQueryWithProgressAsync.csx"
                                : "12_RunMultipleQueryWithProgressAsync.csx", queryMenu: true);
                            if (readScriptInput == null) WaitForQueryResult(() => LaunchViewer("", true, "/query-report"));
                        }
                        break;
                    case "14c":
                        OpenScannerViewer();
                        break;
                    case "13g":
                        OpenConfirmedMultipleOptimizationViewer();
                        break;
                    case "10g":
                        OpenConfirmedOptimizationViewer();
                        break;
                    case "9i":
                        SelectZigZagArchive(chartManager, readScriptInput ?? MenuManager.ReadSubmenuInput);
                        break;
                    case "9n":
                        LaunchViewer("", true, "/strategy-comparison");
                        break;
                    case "9h":
                        OpenOptimizationViewer();
                        break;
                    case "9g":
                        OpenReportViewer();
                        break;
                    case "9a":
                        chartManager.Show();
                        break;
                    case "4":
                    case "4a":
                    case "4b":
                    case "7":
                    case "7a":
                    case "7b":
                    case "10d" or "10e" or "10f" or "13d" or "13e" or "13f":
                        if (selection[0] == '4' ? EnsureData() : ReadData())
                        {
                            string startMode = selection switch
                            {
                                "4a" or "7a" or "10e" or "13e" => "New",
                                "4b" or "7b" or "10f" or "13f" => "Continue",
                                _ => "Auto"
                            };
                            RunOptimization(chartManager, startMode, confirmed: selection.StartsWith("10"),
                                confirmedMultiple: selection.StartsWith("13"));
                        }
                        break;
                    case "20" or "20a" or "20b" or "20c" or "20d":
                        RunScript(chartManager, ExternalDirectory, selection switch
                        {
                            "20a" => "01_QuanTAlib.csx",
                            "20b" => "02_OoplesFinance.csx",
                            "20c" => "03_StockIndicators.csx",
                            "20d" => "04_TaLibStandard.csx",
                            _ => "00_All.csx"
                        });
                        break;
                    case "8":
                        SelectScript(chartManager, readScriptInput, keyboard);
                        break;
                    case "9":
                        RunScript(chartManager, RunDirectory, "04_ZigZagAnalysis.csx");
                        break;
                    case "9c":
                    case "9b":
                        ConsoleOutput.WriteLine("This option is not implemented yet.");
                        break;
                    //Aykut Boorkmark 133 - 0, Esc veya Q ile menüden çık.
                    case "q" or "Q" or "0":
                        return;
                    default:
                        ConsoleOutput.WriteLine("Invalid selection.");
                        break;
                }
            }
            catch (OperationCanceledException) when (RunStop.Check())
            {
                ConsoleOutput.WriteLine("Run cancelled.");
            }
            catch (Exception ex)
            {
                LogManager.LogError("Menu action failed.", ex);
            }
        }
    }

    private static void WaitForQueryResult(Action open)
    {
        if (!Console.IsInputRedirected && !Console.IsOutputRedirected && !RunStop.Check())
        {
            ConsoleOutput.WriteLine("V · Kayıtlı sonuçları aç    Enter / Esc · Menüye dön");
            ConsoleKey key;
            do
            {
                key = Console.ReadKey(true).Key;
            } while (key is not (ConsoleKey.Enter or ConsoleKey.Escape or ConsoleKey.V));
            if (key == ConsoleKey.V) open();
        }
    }

    // [9g] çalışan görüntüleyicinin derleme çıktılarını kilitlemesini önle.
    internal void OpenReportViewer(string archivePath = "") => LaunchViewer(archivePath, false);

    private void OpenOptimizationViewer() => LaunchViewer("", true);

    private void OpenConfirmedOptimizationViewer() => LaunchViewer("", true, "/confirmed-optimization");

    private void OpenConfirmedMultipleOptimizationViewer() => LaunchViewer("", true, "/confirmed-multiple-optimization");

    private void LaunchViewer(string archivePath, bool optimization, string page = "/optimization")
    {
        var info = PrepareReportViewer(AppContext.BaseDirectory, rootDirectory);
        try
        {
            if (optimization)
                File.WriteAllText(Path.ChangeExtension(info.FileName, ".selection"), page);
            else if (archivePath.Length > 0)
            {
                string logs = Path.Combine(rootDirectory, "outputs", "logs");
                bool IsUnder(string name) => Path.GetFullPath(archivePath).StartsWith(
                    Path.Combine(logs, name) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
                string relative = IsUnder("confirmedTrader") || IsUnder("confirmedMultipleTrader")
                    ? AlgoTrade.Core.Trading.Analysis.ConfirmedArchive.ViewerName(archivePath)
                    : Path.GetRelativePath(Path.Combine(rootDirectory, "inputs", "binaries"), archivePath);
                File.WriteAllText(Path.ChangeExtension(info.FileName, ".selection"), relative.Replace('\\', '/'));
            }
            var viewer = System.Diagnostics.Process.Start(info);
            if (viewer == null)
                throw new InvalidOperationException("Report Viewer başlatılamadı.");
            int pid = viewer.Id;
            _ = CleanupAfterViewerExit(viewer, info.FileName);
            logger.WriteLine($"{(page.StartsWith("/query-report", StringComparison.Ordinal) ? "Query Report" : page == "/query-scanner" ? "Query Scanner" : page == "/walk-forward" ? "Walk-Forward" : page == "/strategy-comparison" ? "Strategy Comparison" : page == "/strategy-scanner" ? "Strategy Scanner" : page.StartsWith("/portfolio", StringComparison.Ordinal) ? "Portfolio" : optimization ? "Optimization" : "SingleTrader Report")} Viewer started (PID {pid}).");
        }
        catch
        {
            RemoveViewerCopy(info.FileName);
            throw;
        }
    }

    private static readonly string[] ViewerLibraries = ["AlgoTrade.Core.dll", "Microsoft.CodeAnalysis.dll",
        "Microsoft.CodeAnalysis.CSharp.dll", "Microsoft.CodeAnalysis.Scripting.dll", "Microsoft.CodeAnalysis.CSharp.Scripting.dll"];
    private static readonly string[] ViewerExtensions = [".exe", ".dll", ".deps.json", ".runtimeconfig.json"];

    private static System.Diagnostics.ProcessStartInfo PrepareReportViewer(string source, string home)
    {
        const string name = "AlgoTrade.ReportViewer";
        var folder = Directory.CreateTempSubdirectory("AlgoTrade.ReportViewer-");
        string target = Path.Combine(folder.FullName, name);
        try
        {
            foreach (string library in ViewerLibraries)
                File.Copy(Path.Combine(source, library), Path.Combine(folder.FullName, library));
            foreach (string extension in ViewerExtensions)
                File.Copy(Path.Combine(source, name + extension), target + extension);
        }
        catch
        {
            RemoveViewerCopy(target + ".exe");
            throw;
        }

        return new System.Diagnostics.ProcessStartInfo(target + ".exe")
        {
            WorkingDirectory = home,
            UseShellExecute = true
        };
    }

    private static async Task CleanupAfterViewerExit(System.Diagnostics.Process viewer, string executable)
    {
        using (viewer)
        {
            await viewer.WaitForExitAsync();
            RemoveViewerCopy(executable);
        }
    }

    private static void RemoveViewerCopy(string executable)
    {
        var folder = new FileInfo(executable).Directory!;
        if (folder.Name.StartsWith("AlgoTrade.ReportViewer-", StringComparison.Ordinal) &&
            folder.Parent!.FullName.Equals(Path.TrimEndingDirectorySeparator(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase) &&
            folder.LinkTarget == null)
        {
            try
            {
                foreach (string extension in ViewerExtensions)
                    File.Delete(Path.Combine(folder.FullName, "AlgoTrade.ReportViewer" + extension));
                File.Delete(Path.ChangeExtension(executable, ".selection"));
                foreach (string library in ViewerLibraries)
                    File.Delete(Path.Combine(folder.FullName, library));
                folder.Delete();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
    }

    //Aykut Boorkmark 067 - Program.RunSingleTrader içinde veriyi kontrol et.
    private void RunSingleTrader(ChartManager chartManager)
    {
        if (!RunStop.Check() && HasData())
        {
            var data = algoTrader.GetData();
            logger.WriteSection("Running SingleTrader AlgoTrader");
            logger.WriteLine($"        Total Bars       : {data.Bars.Count}");
            logger.WriteLine($"        Start Date       : {data.Bars[0].DateTime:yyyy-MM-dd HH:mm:ss}");
            logger.WriteLine($"        End Date         : {data.Bars[^1].DateTime:yyyy-MM-dd HH:mm:ss}");
            var elapsed = System.Diagnostics.Stopwatch.StartNew();
            var manager = algoTrader.TraderManager;
            int targetCount = algoTrader.Settings.SingleTraderCount;
            //Aykut Boorkmark 076 - Göstergeleri, stratejileri ve SingleTrader grubunu sırayla hazırla.
            algoTrader.ConfigureSingleTraders(targetCount);

            var progress = new BarProgress(algoTrader.Settings.SingleTraderProgressEveryPercent, ConsoleOutput.WriteLine)
            {
                SeparateBlocks = true
            };
            using var output = new RunOutput(OutputFolder(rootDirectory, "logs", "singleTrader").FullName);
            var exports = RunTraders(algoTrader, output, "SingleTrader", out Lazy<SavedRun>? archive, out string inputPath,
                progress: progress);
            if (RunStop.Check()) return;
            elapsed.Stop();
            logger.WriteDetail($"RunSingleTrader elapsed time: {elapsed.ElapsedMilliseconds} msec.");

            // İlk trader'ın son işlenen barını incele.
            var firstTrader = manager.GetSingleTrader(0);
            var lists = firstTrader.GetLists();
            chartManager.SetAnalysis(algoTrader.GetData(), lists, archive, inputPath);

            if (lists.BarCount > 0)
            {
                int i = lists.LastBarIndex;
                var signal = lists.SignalsList[i];
                var position = lists.PositionsList[i];
                var points = lists.GrossUnrealizedProfitPointsList[i];
                var percent = lists.GrossUnrealizedProfitPercentList[i];
                var contractPoints = lists.GrossUnrealizedProfitContractPointsList[i];
                var profit = lists.GrossUnrealizedProfitAmountList[i];
                var grossBalance = lists.GrossBalanceAmountList[i];
                var netBalance = lists.NetBalanceAmountList[i];
                var grossEquity = lists.GrossEquityAmountList[i];
                var netEquity = lists.NetEquityAmountList[i];

                logger.WriteDetail($"SingleTrader #{firstTrader.Id} | Bar={lists.BarIndexList[i]} | Signal={signal} | Position={position} | OpenPoints={points} | OpenPercent={percent:F2}% | OpenContractPoints={contractPoints} | GrossOpenProfit={profit}");
                logger.WriteDetail($"Commission={lists.CommissionAmountList[i]:F2} | TotalCommission={lists.TotalCommissionAmountList[i]:F2} ({lists.TotalCommissionPercentList[i]:F4}%)");
                logger.WriteDetail($"GrossBalance={grossBalance:F2} ({lists.GrossBalancePercentList[i]:F2}%) | NetBalance={netBalance:F2} ({lists.NetBalancePercentList[i]:F2}%)");
                logger.WriteDetail($"GrossEquity={grossEquity:F2} ({lists.GrossEquityPercentList[i]:F2}%) | NetEquity={netEquity:F2} ({lists.NetEquityPercentList[i]:F2}%)");
            }
            logger.WriteSection("SingleTrader finished.");
            logger.WriteLine($"        Processed Bars   : {lists.BarCount}");
            logger.WriteLine($"        Elapsed Time     : {elapsed.ElapsedMilliseconds} ms");
            foreach (var trader in manager.GetTraders().OfType<SingleTrader>())
            {
                if (targetCount > 1)
                    logger.WriteSection($"SingleTrader #{trader.Id}");
                logger.WriteLine($"        Closed Trades    : {trader.TradeHistory.Count}");
                logger.WriteLine($"        Total Commission : {trader.Metrics.TotalCommission:F2}");
                logger.WriteLine($"        Net Profit       : {trader.Metrics.NetProfit:F2}");
                logger.WriteLine($"        Net Equity       : {trader.Metrics.FinalCapital:F2}");
            }
            //Aykut Boorkmark 115 - Grafik hazır olduğunda raporları arka planda yaz.
            ShowChartAndWriteReports(chartManager, exports, output);
        }
    }

    private void ShowChartAndWriteReports(ChartManager chartManager, List<Action> exports, RunOutput output)
    {
        // Önce varsayılan grafik, ardından diğer periyotlar. Kuyruğa yalnızca arşiv okuma işleri girer.
        var settings = algoTrader.Settings;
        var read = settings.ReadData;
        var reports = settings.Reports;
        var periods = new Dictionary<string, TaskCompletionSource<PeriodAnalysis?>>(StringComparer.OrdinalIgnoreCase);
        bool fromArchive = reports.SaveBinary && reports.LoadBinary;
        if (read.ReadMode is ReadMode.SingleSymbolMultiPeriod or ReadMode.MultiSymbolMultiPeriod &&
            !read.ReadMultipleData.UseDefaultPeriod)
        {
            foreach (var period in read.ReadMultipleData.Periods)
            {
                if (period != read.ReadMultipleData.DefaultPeriod)
                    periods.Add(period, new TaskCompletionSource<PeriodAnalysis?>(TaskCreationOptions.RunContinuationsAsynchronously));
            }
        }
        using var jobs = new System.Collections.Concurrent.BlockingCollection<Action>();
        foreach (var export in exports)
            jobs.Add(export);
        Task writing = Task.CompletedTask;
        Task publishing = Task.CompletedTask;
        async Task PublishAsync(Task running, Task writingReports)
        {
            await Task.WhenAll(running, writingReports).ConfigureAwait(false);
            if (!RunStop.Check() && !token.IsCancellationRequested)
                output.Publish();
        }
        bool started = false;
        bool chartOpen = chartManager.Enabled && chartManager.Interactive;
        void StartWriting()
        {
            if (!started && (exports.Count > 0 || periods.Count > 0))
            {
                started = true;
                writing = WriteTraderDataToFilesAsync(jobs.GetConsumingEnumerable(), () => Volatile.Read(ref chartOpen));
                Task running = Task.Run(() =>
                {
                    try
                    {
                        if (periods.Count > 0)
                        {
                            using var worker = new AlgoTrader(new AppConfig(settings));
                            foreach (var (period, ready) in periods)
                            {
                                if (RunStop.Check()) break;
                                var data = algoTrader.GetData(algoTrader.SymbolName, period);
                                worker.SetData(data);
                                worker.ConfigureSingleTraders(settings.SingleTraderCount);
                                var tasks = RunTraders(worker, output, $"SingleTrader {period}", out _, out string periodPath, perPeriod: true);
                                if (RunStop.Check()) break;
                                if (!fromArchive && chartManager.Enabled)
                                {
                                    // Yeniden kullanılacak trader bu listeleri sıfırlamamalı.
                                    var result = worker.TraderManager.GetSingleTrader(0);
                                    ready.TrySetResult(new PeriodAnalysis(result.Lists, result.TradeHistory.Count, result.Metrics.NetProfit,
                                        result.CreateReportWriter(data), periodPath));
                                    worker.TraderManager.Clear();
                                }
                                else
                                    ready.TrySetResult(null);
                                foreach (var task in tasks)
                                {
                                    if (fromArchive)
                                        jobs.Add(task);
                                    else
                                        task();
                                }
                                worker.ClearAllData();
                            }
                        }
                    }
                    finally
                    {
                        // Hata halinde bekleyen grafik isteği normal OnDemand yoluna dönebilir.
                        foreach (var ready in periods.Values)
                            ready.TrySetResult(null);
                        jobs.CompleteAdding();
                    }
                });
                publishing = PublishAsync(running, writing);
            }
        }

        try
        {
            if (chartManager.Enabled)
                //Aykut Boorkmark 116 - Grafik sunucusu hazır olduğunda yazımı başlat.
                chartManager.Show(StartWriting, period => periods.TryGetValue(period, out var ready) ? ready.Task : Task.FromResult<PeriodAnalysis?>(null));
        }
        finally
        {
            Volatile.Write(ref chartOpen, false);
            // Grafik devre dışıysa veya açılamadıysa da raporları tamamla.
            // Sonraki koşum aynı listeleri Reset ile temizlemeden önce yazım bitmeli.
            StartWriting();
            publishing.GetAwaiter().GetResult();
        }
    }

    private static Task WriteTraderDataToFilesAsync(IEnumerable<Action> exports, Func<bool> chartOpen, Action? onCompleted = null)
    {
        logger.WriteSection("[Background] SingleTrader statistics and auxiliary bundles started.");
        return Task.Run(() =>
        {
            List<Exception> errors = [];
            foreach (var export in exports)
            {
                if (RunStop.Check()) break;
                try
                {
                    export();
                }
                catch (Exception ex)
                {
                    LogManager.LogError("[Background] SingleTrader report export failed.", ex);
                    errors.Add(ex);
                }
            }

            if (errors.Count > 0)
                throw new AggregateException("SingleTrader report export failed.", errors);
            if (RunStop.Check()) return;
            if (onCompleted != null)
                onCompleted();
            logger.WriteSection("[Background] SingleTrader statistics and auxiliary bundles completed.");
            if (chartOpen())
                logger.WriteLine(AlgoTrade.LightweightCharts.LightweightChartsPlotter.MenuHint);
        });
    }

    private MultipleTraderSummary RunMultipleTrader(ChartManager chartManager, CancellationToken cancellation)
    {
        var group = algoTrader.ConfigureMultipleTrader();
        var viewerArchives = new Dictionary<int, Func<string>>();
        string runId = $"{DateTime.Now:yyyyMMdd-HHmmss-fff}-{group.ProfileId}-{Guid.NewGuid():N}";
        using var output = new RunOutput(OutputFolder(rootDirectory, "logs", "multipleTrader").FullName, runId);
        string archiveFolder = Path.Combine(BinaryDirectory(group.MainTrader.Reports, true), "multipleTrader", runId);
        string[] files = Enumerable.Repeat("", group.Children.Count + 1).ToArray();
        string run = output.Pending;
        var exports = new List<Action>();
        try
        {
            logger.WriteLine($"MultipleTrader {group.ProfileId} | {group.Name} | Children={group.Children.Count} | Workers={group.WorkerCount}");
            algoTrader.Reset();
            algoTrader.Init();
            var progress = new BarProgress(algoTrader.Settings.SingleTraderProgressEveryPercent, ConsoleOutput.WriteLine);
            var timer = System.Diagnostics.Stopwatch.StartNew();
            algoTrader.Run(cancellation, progress);
            timer.Stop();
            logger.WriteLine($"MultipleTrader | Workers={group.WorkerCount} | RunMs={timer.ElapsedMilliseconds}");
            // PrepareLogExport, Terminate veriyi bırakmadan önce ilgili hesabın girdilerini alır.
            void AddReport(int index, SingleTrader account, string folder)
            {
                if (account.Reports.SaveBinary)
                {
                    files[index] = account.Reports.BinaryFileName;
                    string path = Path.Combine(archiveFolder, folder, files[index]);
                    var snapshot = group.CreateViewerSnapshot(index, algoTrader.Settings.ForSymbol(algoTrader.SymbolName));
                    // Grafik ve rapor kuyruğu aynı STB dosyasını aynı anda isteyebilir.
                    var saved = new Lazy<string>(() =>
                    {
                        snapshot.SaveGroupAccount(path);
                        return path;
                    });
                    viewerArchives.Add(index, () => saved.Value);
                }
                if (account.Reports.ExportSignals)
                    exports.Add(account.PrepareSignalExport(Path.Combine(run, folder)));
                if (account.Reports.Enabled && account.Reports.HasReports)
                    exports.Add(account.PrepareLogExport(Path.Combine(run, folder)));
            }
            AddReport(0, group.MainTrader, "Main");
            for (int i = 0; i < group.Children.Count; i++)
                AddReport(i + 1, group.Children[i], Path.Combine("Children", group.Results[i].Id));
        }
        finally
        {
            algoTrader.Terminate();
        }

        if (!group.MainTrader.AnalysisCompleted)
            throw new OperationCanceledException("MultipleTrader stopped before completing the series.");

        TraderSummary Summary(string name, SingleTrader trader)
        {
            var metrics = trader.Metrics;
            logger.WriteLine($"{name} | Bars={trader.ProcessedBarCount} | Trades={trader.TradeHistory.Count} | Net={metrics.NetProfit:F2} | Commission={metrics.TotalCommission:F2}");
            return new TraderSummary(trader.Id, algoTrader.SymbolName, algoTrader.SymbolPeriod,
                trader.ProcessedBarCount, trader.TradeHistory.Count, metrics.NetProfit, metrics.TotalReturnPercent,
                metrics.MaximumDrawdownPercent, metrics.TotalCommission, metrics.FinalCapital);
        }

        var report = new MultipleTraderReport(algoTrader.GetData(), group);
        var options = algoTrader.Settings.Reports;
        if (options.MultipleTraderListsCsv.Length > 0 || options.MultipleTraderListsTxt.Length > 0)
        {
            exports.Insert(0, () =>
            {
                logger.WriteLine($"MultipleTrader | Bar decisions | {output.Current}");
                long started = Environment.TickCount64;
                report.Save(run, options);
                if (!RunStop.Check())
                    logger.WriteLine($"MultipleTrader | Bar decisions | {group.Lists.BarCount:N0} bar | {Environment.TickCount64 - started:N0} ms");
            });
        }
        if (viewerArchives.Count > 0)
        {
            exports.Insert(0, () =>
            {
                foreach (var save in viewerArchives.Values)
                {
                    if (RunStop.Check() || cancellation.IsCancellationRequested) break;
                    save();
                }
                if (files[0].Length > 0 && !RunStop.Check() && !cancellation.IsCancellationRequested)
                {
                    report.SaveArchive(archiveFolder, files);
                    logger.WriteLine($"MultipleTrader | [9j] | {archiveFolder}");
                }
            });
        }
        var main = Summary("Main", group.MainTrader);
        var children = group.Results.Select((child, i) =>
            new ChildSummary(child.Id, child.Name, Summary(child.Id, group.Children[i]))).ToArray();
        bool chartOpen = chartManager.Enabled && chartManager.Interactive;
        Task writing = Task.CompletedTask;
        bool started = false;
        void StartReports()
        {
            if (!started && exports.Count > 0)
            {
                started = true;
                writing = WriteTraderDataToFilesAsync(exports, () => Volatile.Read(ref chartOpen),
                    () =>
                    {
                        if (!cancellation.IsCancellationRequested)
                            output.Publish();
                    });
            }
        }
        try
        {
            if (chartManager.Enabled)
            {
                chartManager.SetMultipleAnalysis(algoTrader.GetData(), group, viewerArchives, report);
                chartManager.Show(StartReports);
            }
        }
        finally
        {
            Volatile.Write(ref chartOpen, false);
            StartReports();
            writing.GetAwaiter().GetResult();
        }
        return new MultipleTraderSummary(group.ProfileId, group.Name, group.WorkerCount, main, children,
            group.LastDecision.Target.ToString());
    }

    private List<Action> RunTraders(AlgoTrader engine, RunOutput output, string runName, out Lazy<SavedRun>? archive, out string inputPath, bool perPeriod = false,
        BarProgress? progress = null)
    {
        var binaries = new List<Action>();
        var exports = new List<Action>();
        try
        {
            logger.WriteSection($"Running {runName}...");
            engine.Reset();
            logger.WriteLine("        Reset() completed.");

            engine.Init();
            logger.WriteLine("        Init() completed.");

            logger.WriteLine("        Run() started.");
            //Aykut Boorkmark 095 - Bar döngüsünü başlat.
            engine.Run(token, progress);

            archive = null;
            inputPath = "";
            if (!RunStop.Check())
                PrepareOutputs(engine, output, engine.TraderManager.GetTraders().OfType<SingleTrader>(), perPeriod,
                    binaries, exports, out archive, out inputPath);
        }
        finally
        {
            //Aykut Boorkmark 106 - Döngü bittiğinde veya hata durumunda kapanışı başlat.
            engine.Terminate();
        }

        SaveBinaries(binaries);
        return exports;
    }

    private static void SaveBinaries(List<Action> binaries)
    {
        // Grafik ilk trader'ın güncel girdi kopyasını açmadan önce iki kayıt da hazır olmalı.
        foreach (var save in binaries)
        {
            if (RunStop.Check()) break;
            save();
        }
    }

    private void PrepareOutputs(AlgoTrader engine, RunOutput output, IEnumerable<SingleTrader> traders, bool perPeriod,
        List<Action> binaries, List<Action> exports, out Lazy<SavedRun>? archive, out string inputPath, bool cacheable = true)
    {
        archive = null;
        inputPath = "";
        string logs = output.Pending;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var trader in traders)
        {
            if (RunStop.Check()) break;
            string symbol = trader.Data.Metadata.GetValueOrDefault("GrafikSembol", "Unknown").Split('\'')[^1];
            string period = AlgoTrade.Core.Data.StockPeriod.Normalize(trader.Data.Metadata.GetValueOrDefault("GrafikPeriyot", "Unknown"));
            string directory = Path.Combine(logs, FolderName(symbol), FolderName(period));
            if (!seen.Add(directory))
                directory = Path.Combine(directory, $"Trader-{trader.Id}");
            if (trader.Reports.Enabled && trader.Lists.BarCount > 0 && trader.Lists.IsFinalized)
            {
                var options = trader.Reports;
                Lazy<SavedRun>? saved = null;
                if (options.SaveBinary)
                {
                    var snapshot = new SingleTraderBinary(trader, engine.Settings.ForSymbol(symbol), cacheable);
                    string fileName = options.BinaryFileName;
                    if (perPeriod)
                        fileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{FolderName(symbol)}_{FolderName(period)}.stb";
                    if (binaries.Count > 0)
                        fileName = $"{Path.GetFileNameWithoutExtension(fileName)}_Trader{binaries.Count + 1}.stb";
                    string path = Path.Combine(BinaryDirectory(options, false), fileName);
                    string copy = Path.Combine(BinaryDirectory(options, true), fileName);
                    if (binaries.Count == 0)
                        inputPath = copy;
                    if (options.LoadBinary)
                    {
                        saved = new Lazy<SavedRun>(() => SingleTraderBinary.LoadBinary(copy));
                        if (binaries.Count == 0)
                            archive = saved;
                    }
                    binaries.Add(() =>
                    {
                        logger.WriteLine($"        Saving binary    : {path}");
                        snapshot.SaveBinary(path, copy);
                        if (!RunStop.Check()) logger.WriteLine($"        Input copy       : {copy}");
                    });
                }
                if (options.ExportSignals)
                    exports.Add(trader.PrepareSignalExport(directory));
                if (trader.Reports.HasReports)
                {
                    // Grafik ve rapor aynı arşivi yalnızca bir kez çözer.
                    if (saved != null)
                        exports.Add(() => saved.Value.WriteReports(directory, options));
                    else
                        exports.Add(trader.PrepareLogExport(directory));
                }
            }
        }

        static string FolderName(string value)
        {
            string name = value.Trim().TrimEnd('.', ' ');
            if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new InvalidDataException($"Invalid report directory name: {value}");
            return name;
        }
    }

    private string BinaryDirectory(ReportSettings settings, bool input)
    {
        string path = Path.GetFullPath(input ? settings.BinaryInputDirectory : settings.BinaryDirectory, rootDirectory);
        string root = Path.Combine(rootDirectory, input ? "inputs" : "outputs", "binaries");
        if (!Path.TrimEndingDirectorySeparator(path).Equals(root, StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"STB klasörü {root} altında olmalı.");
        return path;
    }

    private void SelectMultipleTraderArchive(ChartManager charts, Func<string> read, bool latest, bool reportsOnly)
    {
        if (!reportsOnly && !charts.Enabled)
            ConsoleOutput.WriteLine("Charts are disabled.");
        else
        {
            var root = new DirectoryInfo(Path.Combine(rootDirectory, "inputs", "binaries"));
            var options = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
            var files = root.Exists && root.LinkTarget == null
                ? root.EnumerateFiles(MultipleTraderReport.ArchiveName, options)
                    .Where(f => string.Equals(f.Directory?.Parent?.Name, "multipleTrader", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(f => f.Directory!.Name, StringComparer.Ordinal).ToArray()
                : [];
            if (files.Length == 0)
                ConsoleOutput.WriteLine("Grup arşivi yok. Main SaveBinary açıkken [6] ile koşum yapın.");
            else
            {
                string choice = "1";
                if (!latest)
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        string summary;
                        try
                        {
                            summary = MultipleTraderReport.DescribeArchive(files[i].FullName);
                        }
                        catch (Exception ex) when (ex is IOException or InvalidDataException or System.Text.Json.JsonException or UnauthorizedAccessException)
                        {
                            summary = $"Okunamadı | {ex.Message}";
                        }
                        ConsoleOutput.WriteLine($"[{i + 1}] {files[i].Directory!.Name} | {summary}");
                    }
                    Console.Write("MultipleTrader [Enter = son koşum, 0 = geri]: ");
                    choice = read().Trim();
                    if (choice.Length == 0) choice = "1";
                }
                if (int.TryParse(choice, out int index) && index >= 1 && index <= files.Length)
                {
                    var folder = files[index - 1].Directory!;
                    ConsoleOutput.WriteLine($"MultipleTrader | {folder.Name}");
                    var saved = MultipleTraderReport.LoadArchive(folder.FullName);
                    if (reportsOnly)
                        WriteMultipleTraderArchiveReports(saved, folder.Name);
                    else
                        charts.ShowSavedGroup(saved);
                }
                else if (choice != "0")
                    ConsoleOutput.WriteLine("Geçersiz koşum numarası.");
            }
        }
    }

    private void WriteMultipleTraderArchiveReports(SavedGroup saved, string runId)
    {
        var settings = algoTrader.Settings.Reports;
        bool common = settings.MultipleTraderListsCsv.Length > 0 || settings.MultipleTraderListsTxt.Length > 0;
        if (!common && !settings.HasReports)
            ConsoleOutput.WriteLine("ReportConfig.json içinde raporlar kapalı.");
        else
        {
            // Tekli arşivdeki gibi güncel rapor seçimlerini kullan. Canlı koşumun Current dizinine dokunma.
            string directory = Path.Combine(OutputFolder(rootDirectory, "logs").FullName, "replay", "multipleTrader",
                runId, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff", System.Globalization.CultureInfo.InvariantCulture));
            if (common)
                saved.Report.Save(directory, settings);
            if (settings.HasReports && !RunStop.Check())
            {
                saved.Main.WriteReports(Path.Combine(directory, "Main"), settings);
                for (int i = 0; i < saved.Children.Length && !RunStop.Check(); i++)
                {
                    string id = saved.Children[i].Id;
                    if (saved.Archives.TryGetValue(i + 1, out string? path))
                    {
                        var child = SingleTraderBinary.LoadBinary(path);
                        child.WriteReports(Path.Combine(directory, "Children", id), settings);
                    }
                    else
                        ConsoleOutput.WriteLine($"MultipleTrader | {id} | STB yok, hesap raporları atlandı.");
                }
            }
            if (!RunStop.Check())
                ConsoleOutput.WriteLine($"MultipleTrader | Raporlar yazıldı | {directory}");
        }
    }

    private void ShowSavedRun(bool latest, ChartManager chartManager, bool reportsOnly, string? scriptPath = null)
    {
        var settings = algoTrader.Settings.Reports;
        if (!settings.LoadBinary)
            ConsoleOutput.WriteLine("ReportConfig.json içinde LoadBinary.Enabled kapalı.");
        else if (!reportsOnly && !chartManager.Enabled)
            ConsoleOutput.WriteLine("Charts are disabled.");
        else
        {
            string root = BinaryDirectory(settings, true);
            string path = scriptPath ?? settings.BinaryFilePath;
            if (latest || string.IsNullOrWhiteSpace(path))
            {
                var files = Directory.Exists(root)
                    ? new DirectoryInfo(root).EnumerateFiles(latest ? settings.BinaryFileName : "*.stb", new EnumerationOptions
                      {
                          RecurseSubdirectories = !latest, AttributesToSkip = FileAttributes.ReparsePoint
                      }).OrderByDescending(f => f.LastWriteTimeUtc).ToArray()
                    : [];
                if (latest)
                    path = files.Length == 0 ? "" : files[0].FullName;
                else
                {
                    for (int i = 0; i < files.Length; i++)
                        ConsoleOutput.WriteLine($"[{i + 1}] {Path.GetRelativePath(root, files[i].FullName)}  {files[i].LastWriteTime:yyyy-MM-dd HH:mm:ss}");
                    Console.Write("Dosya numarası veya .stb yolu (Enter/Esc iptal): ");
                    path = MenuManager.ReadSubmenuInput().Trim('"');
                    if (int.TryParse(path, out int index))
                        path = index >= 1 && index <= files.Length ? files[index - 1].FullName : "";
                }
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                if (scriptPath != null) throw new FileNotFoundException("No matching SingleTrader archive.");
                if (latest) ConsoleOutput.WriteLine("Kayıtlı SingleTrader koşumu bulunamadı.");
            }
            else
            {
                path = Path.GetFullPath(path, root);
                if (!path.StartsWith(Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"STB dosyası {root} altında olmalı.");
                ConsoleOutput.WriteLine($"Loading binary: {path}");
                var run = SingleTraderBinary.LoadBinary(path);
                ConsoleOutput.WriteLine($"{run.Lists.StrategyName} | {run.Data.Metadata["GrafikSembol"]} | {run.Lists.BarCount} bars");
                if (reportsOnly)
                {
                    string directory = Path.Combine(rootDirectory, "outputs", "logs", "replay",
                        "Run_" + Path.GetFileNameWithoutExtension(path));
                    if (settings.Enabled && settings.HasReports)
                        run.WriteReports(directory, settings);
                    else
                        ConsoleOutput.WriteLine("ReportConfig.json içinde raporlar kapalı.");
                }
                else
                {
                    var chart = new AlgoTrade.LightweightCharts.LightweightChartsPlotter(run.ChartSettings.Charts.LightweightCharts);
                    chart.Add(run.Data);
                    chart.ExitApplication = chartManager.RequestExit;
                    chart.OpenViewer = OpenReportViewer;
                    chart.ArchiveScript = chartManager.ArchiveScript;
                    chart.SetAnalysis(run.Data, run.Lists, archivePath: run.ArchivePath);
                    chart.ShowAsync(algoTrader.Settings.ChartSettings.Charts.LightweightCharts.OpenBrowser == 1)
                        .GetAwaiter().GetResult();
                }
            }
        }
    }

    private bool EnsureData() => algoTrader.IsDataReady || ReadData();

    private bool HasData()
    {
        if (algoTrader.IsDataReady)
            return true;

        ConsoleOutput.WriteLine("Read data first with [1].");
        return false;
    }

    private OptimizationSummary Optimize(ChartManager chartManager, string startMode, CancellationToken cancellation,
        Action<OptimizationLoop>? loop = null, string sourceIdentity = "", bool confirmed = false, bool confirmedMultiple = false)
    {
        if (chartManager.Interactive)
        {
            string viewer = confirmedMultiple ? "Confirmed MultipleTrader Optimization" : confirmed ? "Confirmed Optimization" : "Optimization";
            ConsoleOutput.WriteLine($"[V] {viewer} Viewer    [Esc / Ctrl+C] Stop");
        }
        return algoTrader.RunOptimization(rootDirectory, ConsoleOutput.WriteLine, trader =>
            {
                var options = algoTrader.Settings.ForSymbol(algoTrader.SymbolName).ChartSettings.Charts.LightweightCharts;
                var chart = new LightweightChartsPlotter(options);
                chart.Add(trader.Data);
                chart.ExitApplication = chartManager.RequestExit;
                chart.SetAnalysis(trader.Data, trader.Lists);
                chart.ShowAsync(options.OpenBrowser == 1).GetAwaiter().GetResult();
            }, cancellation, startMode, loop, sourceIdentity, confirmed, confirmedMultiple);
    }

    private void RunOptimization(ChartManager chartManager, string startMode, bool confirmed = false, bool confirmedMultiple = false)
    {
        if (!RunStop.Check()) Optimize(chartManager, startMode, token, confirmed: confirmed, confirmedMultiple: confirmedMultiple);
        if (RunStop.Check())
            ConsoleOutput.WriteLine("Use Continue to resume from the last saved result.");
    }

    private void RunOnce(ChartManager chartManager)
    {
        try
        {
            if (algoTrader.Settings.ScriptConfig.RunOnAutomatic)
            {
                RunScript(chartManager);
                return;
            }

            if (!ReadData())
            {
                Environment.ExitCode = 1;
                return;
            }

            if (algoTrader.Settings.RunConfirmedMultipleOptimizationOnAutomatic)
            {
                RunOptimization(chartManager, "", confirmedMultiple: true);
                return;
            }
            if (algoTrader.Settings.RunConfirmedOptimizationOnAutomatic)
            {
                RunOptimization(chartManager, "", confirmed: true);
                return;
            }
            if (algoTrader.Settings.Optimization.RunOnAutomatic)
            {
                RunOptimization(chartManager, algoTrader.Settings.Optimization.StartMode);
                return;
            }
            if (chartManager.Enabled)
                chartManager.Show();

            if (IsSingle)
                UseSingleSample();
            else
                UseMultipleSample();
        }
        finally
        {
            algoTrader.ClearAllData();
        }
    }

    #region Başlangıç

    //Aykut Boorkmark 002 - Log ayarlarını burada kur.
    private static void InitializeLogger(string rootDirectory)
    {
        //Aykut Boorkmark 005 - Ortak log hedeflerini bağla.
        logger.RegisterSink(new ConsoleSink());
        logger.RegisterSink(new TraceSink());
        //Aykut Boorkmark 003 - Uygulama günlüklerini yalnızca açılışta temizle.
        var logs = OutputFolder(rootDirectory, "logs");
        ClearContents(logs, preserveTraderLogs: true);
        ClearContents(OutputFolder(rootDirectory, "binaries", "singleTrader"));
        string logDirectory = logs.FullName;
        logger.RegisterSink(new DebugSink(logDirectory));
        logger.RegisterSink(new ErrorSink(logDirectory));
        logger.RegisterSink(new LogSink(logDirectory));
    }

    //Aykut Boorkmark 007 - AppConfig.json yolunu belirle.
    private static AppConfig LoadConfig(string rootDirectory)
    {
        var configPath = Path.Combine(rootDirectory, "inputs", "configs", "appConfig", "AppConfig.json");
        //Aykut Boorkmark 008 - Dosyayı merkezi yükleyiciye ver.
        var config = AppConfigLoader.Load(configPath);
        ConsoleOutput.Configure(config.AppSettings.ConsoleColors);
        logger.WriteLine("Application started", ConsoleOutput.Colors.Success);
        string logDirectory = Path.Combine(rootDirectory, "outputs", "logs");
        logger.WriteSection($"{logDirectory} cleared (singleTrader, multipleTrader, confirmedTrader and confirmedMultipleTrader preserved)...");
        logger.WriteLine();
        logger.WriteLine($"[AppConfig] Loaded: {configPath}");
        logger.WriteLine();
        var data = config.AppSettings.ReadData;
        if (data.ReadMode == ReadMode.SingleData)
            logger.WriteLine($"[AppConfig] StockDataFile: {data.ReadSingleData.SingleData.StockDataFile}");
        else if (data.ReadMode == ReadMode.SingleSymbolMultiPeriod)
        {
            logger.WriteLine($"Symbol : {data.ReadMultipleData.Symbols[0]}");
            logger.WriteLine($"Period : {data.ReadMultipleData.DefaultPeriod}");
        }

        return config;
    }

    #endregion

    #region Dizin işlemleri

    //Aykut Boorkmark 004 - Menü geçişinde uygulama günlüklerine dokunma.
    private void ClearSingleTraderBinaries()
    {
        ClearContents(OutputFolder(rootDirectory, "binaries", "singleTrader"));
    }

    private static DirectoryInfo OutputFolder(string rootDirectory, string category, string child = "")
    {
        if ((category, child) is not (("scripts", "") or ("logs", "") or ("logs", "singleTrader") or ("logs", "multipleTrader") or ("binaries", "singleTrader")))
            throw new IOException("Invalid output folder.");

        var folder = new DirectoryInfo(rootDirectory);
        foreach (string part in new[] { "outputs", category, child })
        {
            folder = new DirectoryInfo(Path.Combine(folder.FullName, part));
            if (folder.LinkTarget != null || (folder.Exists && folder.Attributes.HasFlag(FileAttributes.ReparsePoint)))
                throw new IOException($"Unsafe output directory: {folder.FullName}");
        }

        return folder;
    }

    private static void ClearContents(DirectoryInfo folder, bool preserveTraderLogs = false)
    {
        folder.Create();
        foreach (var entry in folder.EnumerateFileSystemInfos())
        {
            if (preserveTraderLogs && entry is DirectoryInfo &&
                (entry.Name.Equals("multipleTrader", StringComparison.OrdinalIgnoreCase) ||
                 entry.Name.Equals("confirmedTrader", StringComparison.OrdinalIgnoreCase) ||
                 entry.Name.Equals("confirmedMultipleTrader", StringComparison.OrdinalIgnoreCase) ||
                 entry.Name.Equals("singleTrader", StringComparison.OrdinalIgnoreCase)))
                continue;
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
