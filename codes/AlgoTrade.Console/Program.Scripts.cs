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
        ArchiveScript = new ArchiveScript(rootDirectory, algoTrader.Settings.ScriptConfig)
    };

    internal IWorkflowSession CreateWorkflow(ChartManager? charts = null) => new ConsoleWorkflow(this, charts ?? CreateChartManager(), token);

    private void RunScript(ChartManager charts)
    {
        var settings = algoTrader.Settings.ScriptConfig;
        var output = OutputFolder(rootDirectory, "scripts").FullName;
        Directory.CreateDirectory(output);
        var destination = Path.Combine(output, "LastRun.json");
        var id = Guid.NewGuid().ToString("N");
        var timer = Stopwatch.StartNew();
        using var stop = new CancellationTokenSource();
        void Cancel(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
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
            Console.Error.WriteLine($"[Script] {status} | {error}");
            if (algoTrader.Settings.RunMode == RunMode.Automatic) Environment.ExitCode = exitCode;
        }

        Save("Running", "", null);
        Console.CancelKeyPress += Cancel;
        try
        {
            Console.WriteLine($"[Script] {settings.File} | Ctrl+C");
            var session = new Program(algoTrader, rootDirectory, stop.Token);
            var run = session.CreateWorkflow(charts);
            var value = WorkflowScript.ExecuteAsync(Path.Combine(rootDirectory, "inputs", "scripts", "runs"),
                settings, run, Console.WriteLine, stop.Token).GetAwaiter().GetResult();
            Save("Completed", "", value);
            Console.WriteLine($"[Script] Completed | {timer.ElapsedMilliseconds} ms | {destination}");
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
        private AlgoTrader Engine => app.Engine;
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
            if (!app.ReadData()) throw new InvalidDataException("Data could not be loaded.");
            RequireData();
            return new DataSummary(Engine.SymbolName, Engine.SymbolPeriod, Engine.Bars.Count);
        });

        public IReadOnlyList<TraderSummary> SingleTrader() => Execute(() =>
        {
            RequireData();
            app.RunSingleTrader(charts);
            return Engine.TraderManager.GetTraders().OfType<SingleTrader>().Select(t =>
                new TraderSummary(t.Id, Engine.SymbolName, Engine.SymbolPeriod, t.Lists.BarCount, t.TradeHistory.Count,
                    t.Metrics.NetProfit, t.Metrics.TotalReturnPercent, t.Metrics.MaximumDrawdownPercent,
                    t.Metrics.TotalCommission, t.Metrics.FinalCapital)).ToArray();
        });

        public OptimizationSummary Optimize(string startMode = "") => Execute(() =>
        {
            RequireData();
            return app.Optimize(charts, startMode, cancellation);
        });

        public void MultipleTrader() => Execute(() =>
        {
            RequireData();
            app.RunMultipleTrader();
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

        public T WithSettings<T>(object settings, Func<IWorkflowSession, T> action) => Execute(() =>
        {
            string path = Path.Combine(app.Home, "inputs", "configs", "appConfig", "AppConfig.json");
            var config = AppConfigLoader.Load(path, JsonSerializer.SerializeToElement(settings));
            using var worker = new AlgoTrader(config);
            var child = new Program(worker, app.Home, cancellation);
            var view = child.CreateChartManager();
            view.Interactive = charts.Interactive;
            var result = action(child.CreateWorkflow(view));
            if (view.ExitRequested) charts.RequestExit();
            return result;
        });

        public void Exit() => Execute(charts.RequestExit);
    }
}
