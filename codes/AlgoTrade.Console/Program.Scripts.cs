using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Scripting;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.CodeAnalysis.Scripting;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

internal sealed partial class Program
{
    private ChartManager CreateChartManager() => new(algoTrader,
        input => BinaryDirectory(algoTrader.Settings.Reports, input),
        Path.Combine(rootDirectory, "outputs", "logs", "chart"), OpenReportViewer)
    {
        ZigZagExports = Path.Combine(rootDirectory, "outputs", "zigzag", "Exports"),
        ArchiveScript = new ArchiveScript(rootDirectory, algoTrader.Settings.ScriptConfig)
    };

    internal IWorkflowSession CreateWorkflow(ChartManager? charts = null) => new ConsoleWorkflow(this, charts ?? CreateChartManager(), token);

    private string RunDirectory => Path.Combine(rootDirectory, "inputs", "scripts", "runs");

    private string ExternalDirectory => Path.Combine(rootDirectory, "inputs", "scripts", "indicators", "external");

    private void SelectScript(ChartManager charts, Func<string>? inputReader, ConsoleStop keyboard)
    {
        Func<string> read = inputReader ?? MenuManager.ReadSubmenuInput;
        bool mainMenu = false;
        while (!mainMenu && !charts.ExitRequested)
        {
            MenuManager.ShowScriptManager();
            string input = read().Trim().Trim('"');
            if (input == "0")
                break;

            string path;
            if (input is "1" or "")
                path = RunDirectory;
            else if (input is "2" or "E" or "e")
                path = ExternalDirectory;
            else
            {
                if (input == "3")
                {
                    Console.Write("Script file or directory [0/Esc = Back]: ");
                    input = read().Trim().Trim('"');
                    if (input is "0" or "")
                        continue;
                }
                // Önceki menüde doğrudan girilen dosya ve dizin yollarını da kabul et.
                path = Path.GetFullPath(input, RunDirectory);
            }
            if (Directory.Exists(path))
            {
                while (!mainMenu && !charts.ExitRequested)
                {
                    var files = Directory.GetFiles(path, "*.csx")
                        .OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase).ToArray();
                    if (files.Length == 0)
                    {
                        ConsoleOutput.WriteLine($"No CSX files in {path}");
                        break;
                    }
                    ConsoleOutput.WriteLine("Available scripts:");
                    for (int i = 0; i < files.Length; i++)
                        ConsoleOutput.WriteLine($"  [{i + 1}] {Path.GetFileName(files[i])}");
                    Console.Write("Your selection [0/Esc = Back]: ");
                    string choice = read().Trim();
                    if (choice is "0" or "")
                    {
                        ConsoleOutput.WriteLine();
                        break;
                    }
                    if (int.TryParse(choice, out int number) && number >= 1 && number <= files.Length)
                        mainMenu = RunSelectedScript(files[number - 1]);
                    else
                        ConsoleOutput.WriteLine("Invalid selection.");
                }
            }
            else if (File.Exists(path) && path.EndsWith(".csx", StringComparison.OrdinalIgnoreCase))
                mainMenu = RunSelectedScript(path);
            else
                ConsoleOutput.WriteLine($"CSX file not found: {path}");
        }

        bool RunSelectedScript(string file)
        {
            keyboard.OpenViewer = Path.GetFileName(file) switch
            {
                "07_RunConfirmedSingleTraderOptWithProgressAsync.csx" => OpenConfirmedOptimizationViewer,
                "08_RunConfirmedMultipleTraderOptWithProgressAsync.csx" => OpenConfirmedMultipleOptimizationViewer,
                "09_RunStrategyScannerWithProgressAsync.csx" => OpenScannerViewer,
                "10_RunQueryScannerWithProgressAsync.csx" => OpenQueryScannerViewer,
                "13_RunPortfolioTrader.csx" => OpenPortfolioViewer,
                _ => OpenOptimizationViewer
            };
            string key = "";
            do
            {
                RunScript(charts, Path.GetDirectoryName(file)!, Path.GetFileName(file));
                if (charts.ExitRequested || RunStop.Check()) break;
                Console.Write("[Enter] Main menu   [R] Reload and run again   [0/Esc] Back: ");
                key = read();
            } while (key.Equals("r", StringComparison.OrdinalIgnoreCase));
            if (key == "0")
                ConsoleOutput.WriteLine();
            return key != "0";
        }
    }

    private void RunScript(ChartManager charts, string directory = "", string file = "", bool queryMenu = false)
    {
        var settings = algoTrader.Settings.ScriptConfig;
        if (directory.Length == 0) directory = RunDirectory;
        else settings = settings with { File = file };
        if (queryMenu)
            settings = settings with { Args = JsonSerializer.SerializeToElement(new { ReadData = false, Mode = "QueryOnly" }) };
        var output = OutputFolder(rootDirectory, "scripts").FullName;
        Directory.CreateDirectory(output);
        var destination = Path.Combine(output, "LastRun.json");
        var id = Guid.NewGuid().ToString("N");
        var timer = Stopwatch.StartNew();
        using var stop = new CancellationTokenSource();
        var operation = RunStop.Current;
        void Cancel(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            if (operation != null) operation.Request();
            stop.Cancel();
        }

        void Save(string status, string error, object? result)
        {
            var payload = new { Id = id, settings.File, Status = status, ElapsedMs = timer.ElapsedMilliseconds, Error = error, Result = result };
            string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
            string temp = destination + "." + id + ".tmp";
            File.WriteAllText(temp, json.ReplaceLineEndings("\r\n") + "\r\n", new UTF8Encoding(false));
            File.Move(temp, destination, true);
        }

        void Failed(string status, string error, int exitCode)
        {
            Save(status, error, null);
            ConsoleOutput.Error($"[Script] {status} | {error}");
            if (algoTrader.Settings.RunMode == RunMode.Automatic) Environment.ExitCode = exitCode;
        }

        Save("Running", "", null);
        Console.CancelKeyPress += Cancel;
        try
        {
            ConsoleOutput.WriteLine($"[Script] {settings.File} | Esc / Ctrl+C");
            var session = new Program(algoTrader, rootDirectory, token);
            var run = session.CreateWorkflow(charts);
            System.Reflection.Assembly[] references = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory))
                .Equals(Path.GetFullPath(ExternalDirectory), StringComparison.OrdinalIgnoreCase)
                ? [typeof(QuanTAlib.Ema).Assembly, typeof(OoplesFinance.StockIndicators.Calculations).Assembly,
                    typeof(FacioQuo.Stock.Indicators.TimeValue).Assembly, typeof(TechnicalAnalysis.Functions.TAMath).Assembly,
                    typeof(TechnicalAnalysis.Common.RetCode).Assembly, typeof(System.Diagnostics.Stopwatch).Assembly]
                : [];
            var value = WorkflowScript.ExecuteAsync(directory,
                settings, run, ConsoleOutput.WriteLine, token, stop.Token, references).GetAwaiter().GetResult();
            if (RunStop.Check())
                Save("Cancelled", "", null);
            else
            {
                Save("Completed", "", value);
                if (queryMenu)
                    ConsoleOutput.WriteLine($"[Query] TAMAMLANDI · Sonuçlar kaydedildi · {timer.ElapsedMilliseconds} ms");
                else
                    ConsoleOutput.WriteLine($"[Script] Completed | {timer.ElapsedMilliseconds} ms | {destination}");
            }
        }
        catch (OperationCanceledException) when (RunStop.Check() && !stop.IsCancellationRequested)
        {
            Save("Cancelled", "", null);
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            Failed("Cancelled", "Script cancelled.", 130);
        }
        catch (CompilationErrorException ex)
        {
            Failed("CompilationFailed", string.Join(Environment.NewLine, ex.Diagnostics), 1);
        }
        catch (Exception ex)
        {
            Failed("Failed", ex.ToString(), 1);
        }
        finally
        {
            Console.CancelKeyPress -= Cancel;
        }
    }

    private AlgoTrader Engine => algoTrader;
    private string Home => rootDirectory;

    private sealed class ConsoleWorkflow(Program app, ChartManager charts, CancellationToken cancellation) : IWorkflowSession
    {
        public string Home => app.Home;
        public string ReplayRoot => app.BinaryDirectory(Engine.Settings.Reports, true);
        public AlgoTrader Engine => app.Engine;
        private int _busy;

        private T Execute<T>(Func<T> action)
        {
            cancellation.ThrowIfCancellationRequested();
            if (Interlocked.Exchange(ref _busy, 1) != 0)
                throw new InvalidOperationException("Another script operation is still running.");
            try
            {
                var result = action();
                cancellation.ThrowIfCancellationRequested();
                return result;
            }
            finally
            {
                Volatile.Write(ref _busy, 0);
            }
        }

        private void Execute(Action action) => Execute(() => { action(); return true; });

        private void RequireData()
        {
            if (!Engine.IsDataReady) throw new InvalidOperationException("Call Run.ReadData() first.");
        }

        public DataSummary ReadData() => Execute(() =>
        {
            bool loaded = app.ReadData();
            if (RunStop.Check()) return new DataSummary("", "", 0);
            if (!loaded) throw new InvalidDataException("Data could not be loaded.");
            RequireData();
            return new DataSummary(Engine.SymbolName, Engine.SymbolPeriod, Engine.Bars.Count);
        });

        public IReadOnlyList<TraderSummary> SingleTrader() => Execute(() =>
        {
            if (RunStop.Check()) return Array.Empty<TraderSummary>();
            RequireData();
            app.RunSingleTrader(charts);
            if (RunStop.Check()) return Array.Empty<TraderSummary>();
            return Engine.TraderManager.GetTraders().OfType<SingleTrader>().Select(t =>
                new TraderSummary(t.Id, Engine.SymbolName, Engine.SymbolPeriod, t.Lists.BarCount, t.TradeHistory.Count,
                    t.Metrics.NetProfit, t.Metrics.TotalReturnPercent, t.Metrics.MaximumDrawdownPercent,
                    t.Metrics.TotalCommission, t.Metrics.FinalCapital)).ToArray();
        });

        public void Publish(IReadOnlyList<SingleTrader> traders) => Execute(() =>
        {
            RequireData();
            if (traders.Count == 0 || traders.Any(t => !t.AnalysisCompleted || t.Data != Engine.GetData()))
                throw new InvalidOperationException("Complete the analysis on the active data before publishing.");
            List<Action> binaries = [], exports = [];
            // Bar döngüsü değiştirilebilir. CSX arşivi normal grafik koşumunun önbelleğine girmemeli.
            using var output = new RunOutput(OutputFolder(Home, "logs", "singleTrader").FullName);
            app.PrepareOutputs(Engine, output, traders, false, binaries, exports, out var archive, out var inputPath, cacheable: false);
            SaveBinaries(binaries);
            if (RunStop.Check()) return;
            charts.SetAnalysis(Engine.GetData(), traders[0].Lists, archive, inputPath);
            app.ShowChartAndWriteReports(charts, exports, output);
        });

        public OptimizationSummary Optimize(string startMode, string sourceIdentity, Action<OptimizationLoop> loop) => Execute(() =>
        {
            RequireData();
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceIdentity);
            ArgumentNullException.ThrowIfNull(loop);
            return app.Optimize(charts, startMode, cancellation, loop, sourceIdentity);
        });

        public OptimizationSummary Optimize(string startMode = "") => Execute(() =>
        {
            RequireData();
            return app.Optimize(charts, startMode, cancellation);
        });

        public OptimizationSummary OptimizeConfirmed(bool multiple, string startMode = "") => Execute(() =>
        {
            RequireData();
            return app.Optimize(charts, startMode, cancellation, confirmed: !multiple, confirmedMultiple: multiple);
        });

        public void ConfirmedChart(AlgoTrade.Core.Trading.Analysis.ConfirmedTrader pair, Action? onStarted = null) => Execute(() =>
        {
            RequireData();
            if (!ReferenceEquals(pair.Actual.Data, Engine.GetData()) || !pair.Virtual.AnalysisCompleted || !pair.Actual.AnalysisCompleted)
                throw new InvalidOperationException("Teyit grafiği için etkin veride tamamlanmış iki hesap gerekli.");
            if (charts.Enabled) charts.ShowConfirmed(pair, Path.Combine(Home, "outputs/logs", pair.OutputName, "Current"), onStarted);
        });

        public void MultipleTrader() => RunMultipleTrader();

        public MultipleTraderSummary RunMultipleTrader() => Execute(() =>
        {
            RequireData();
            return app.RunMultipleTrader(charts, cancellation);
        });

        public void ZigZagChart(AlgoTrade.Core.Trading.Analysis.ZigZagChartData data) =>
            Execute(() => charts.ShowZigZag(data, false));

        public void Chart(SingleTrader trader) => Execute(() =>
        {
            RequireData();
            if (!charts.Enabled || !trader.AnalysisCompleted || trader.Data != Engine.GetData())
                throw new InvalidOperationException("Enable charts and finish analysis on the active series.");
            charts.SetAnalysis(Engine.GetData(), trader.Lists, null, "");
            charts.Show();
        });

        public void Chart() => Execute(() =>
        {
            RequireData();
            if (!charts.Enabled) throw new InvalidOperationException("Charts are disabled.");
            charts.Show();
        });

        public void LastChart() => Saved("", true, false);
        public void ArchiveChart(string path) => Saved(path, false, false);
        public void WriteReports(string path) => Saved(path, false, true);

        private void Saved(string path, bool latest, bool reports) => Execute(() =>
        {
            var options = Engine.Settings.Reports;
            if (!latest) ArgumentException.ThrowIfNullOrWhiteSpace(path);
            if (!options.LoadBinary || (reports && (!options.Enabled || !options.HasReports)) || (!reports && !charts.Enabled))
                throw new InvalidOperationException("Check LoadBinary, reports and chart settings.");
            app.ShowSavedRun(latest, charts, reports, path);
        });

        public void ReportViewer(string path = "") => Execute(() =>
        {
            string full = "";
            if (path.Length > 0)
            {
                string root = app.BinaryDirectory(Engine.Settings.Reports, true);
                full = Path.GetFullPath(path, root);
                if (!full.StartsWith(Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase) || !full.EndsWith(".stb", StringComparison.OrdinalIgnoreCase) ||
                    !File.Exists(full))
                    throw new InvalidDataException("Select a SingleTrader STB under the binary input folder.");
            }
            app.OpenReportViewer(full);
        });

        public AppConfig LoadConfig(object settings)
        {
            string path = Path.Combine(app.Home, "inputs", "configs", "appConfig", "AppConfig.json");
            return AppConfigLoader.Load(path, JsonSerializer.SerializeToElement(settings));
        }

        public T WithSettings<T>(object settings, Func<IWorkflowSession, T> action)
        {
            using var worker = new AlgoTrader(LoadConfig(settings));
            return WithEngine(worker, action);
        }

        public T WithEngine<T>(AlgoTrader engine, Func<IWorkflowSession, T> action) => Execute(() =>
        {
            var child = new Program(engine, app.Home, cancellation);
            var view = child.CreateChartManager();
            view.Interactive = charts.Interactive;
            try
            {
                return action(child.CreateWorkflow(view));
            }
            finally
            {
                if (view.ExitRequested) charts.RequestExit();
            }
        });

        public void Exit() => Execute(charts.RequestExit);
    }
}
