using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Optimization;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Diagnostics;

namespace AlgoTrade.Core.Trading;

public sealed record OptimizationSummary(long First, long Last, long Total, long Completed, long Skipped,
    long Errors, string Folder, string Decision);

// CSX döngüyü yönetir. Sıra, geçersiz adaylar, ölçüm ve dosya yazımı ortak kalır.
public sealed class OptimizationLoop
{
    private readonly Func<long, Action<SingleTrader>, bool> _evaluate;
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private bool _active = true;
    private bool _busy;
    public long First { get; }
    public long Last { get; }
    public long Next { get; private set; }

    internal OptimizationLoop(long first, long last, Func<long, Action<SingleTrader>, bool> evaluate)
    {
        First = Next = first;
        Last = last;
        _evaluate = evaluate;
    }

    public void Evaluate(long number, Action<SingleTrader> run)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (!_active || _busy || Environment.CurrentManagedThreadId != _thread || number != Next || number > Last)
            throw new InvalidOperationException($"Expected sequential combination {Next}.");
        _busy = true;
        try
        {
            if (_evaluate(number, run)) Next++;
        }
        finally
        {
            _busy = false;
        }
    }

    internal void Close() => _active = false;
}

public partial class AlgoTrader
{
    public OptimizationSummary RunOptimization(string root, Action<string> progress, Action<SingleTrader> showChart,
        CancellationToken cancellationToken = default, string startMode = "",
        Action<OptimizationLoop>? loop = null, string sourceIdentity = "")
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_state != RunState.Idle || GetData().Bars.Count == 0)
                throw new InvalidOperationException("Load data and finish the current run before optimizing.");
            _state = RunState.Optimizing;
        }
        try
        {
            var profile = Settings.ForSymbol(SymbolName);
            // Menü seçimi yalnızca o koşumun profil kopyasına uygulanır.
            if (startMode.Length > 0)
                profile = profile with { Optimization = profile.Optimization with { StartMode = startMode } };
            var options = profile.Optimization;
            if (options.Id != profile.StrategyId || options.StartMode is not ("New" or "Continue" or "Auto"))
                throw new InvalidDataException("Check OptimizationConfig.Id and StartMode.");
            var inheritedArgs = profile.StrategyArgs;
            profile = OptimizationPlan.PrepareProfile(profile);
            var factory = StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs);
            var optimizer = new SingleTraderOptimizer(this, profile, factory, inheritedArgs);
            return optimizer.Run(root, progress, showChart, cancellationToken, loop, sourceIdentity);
        }
        finally
        {
            lock (_lifecycleLock) _state = RunState.Idle;
        }
    }
}

internal sealed class SingleTraderOptimizer(AlgoTrader engine, AppSettings profile, Func<IStrategy> factory, System.Text.Json.JsonElement inheritedArgs)
{
    private readonly OptimizationSettings _options = profile.Optimization;
    private readonly SingleTrader _trader = new() { OptEnabled = true, ValidateTrader = profile.Optimization.ValidateTrader };

    internal OptimizationSummary Run(string root, Action<string> progress, Action<SingleTrader> showChart, CancellationToken token,
        Action<OptimizationLoop>? loop, string sourceIdentity)
    {
        var data = engine.GetData();
        using var indicators = new IndicatorManager(data);
        _trader.SetData(data);
        _trader.SetIndicators(indicators, engine.GetIndicators);
        _trader.SetTradeParams(profile.TradeParams.Copy());
        if (_options.SaveReports && !RunStop.Check()) _trader.Reports = profile.Reports;
        var initial = (StrategyBase)factory();
        _trader.SetStrategy(initial);
        var plan = new OptimizationPlan(_options, initial, inheritedArgs);
        long end = _options.OptimizationTo == -1 ? plan.Total : _options.OptimizationTo;
        if (end < 1 || end > plan.Total || plan.Total == long.MaxValue ||
            (_options.StartMode != "Continue" && (_options.OptimizationFrom < 1 || _options.OptimizationFrom > end)))
            throw new InvalidDataException($"Invalid optimization interval. Total={plan.Total}.");

        var results = new OptimizationResults(_options, plan.Names, data.Bars);
        var table = new OptimizationConsole(_options, plan, progress);
        using var store = new OptimizationStore(root, profile, data, initial.ScriptSource, plan.Total, results, sourceIdentity);
        table.Start(engine, profile, store.Folder, store.Next, end, store.StartDecision);
        using var performance = new OptimizationPerformanceLog(store.Folder, _options.SavePerformanceLog, progress);
        bool finalSortStarted = false;
        long start = store.Next;
        long completed = 0, skipped = 0, errors = 0;
        var range = new OptimizationLoop(start, end, Evaluate);
        try
        {
            if (start <= end && _options.ShowProgress && (_options.ShowRemainingTime || _options.ShowEstimatedEndTime))
                store.Progress.EstimateWork(plan, _trader, initial, profile, start, end, token);

            if (loop == null)
            {
                void RunDefault(SingleTrader trader) => RunCandidate(trader, token);
                for (long n = start; n <= end && !RunStop.Check(); n++)
                    range.Evaluate(n, RunDefault);
            }
            else
            {
                loop(range);
                token.ThrowIfCancellationRequested();
                if (range.Next <= end && !RunStop.Check())
                    throw new InvalidOperationException($"Missing combination {range.Next}.");
            }
        }
        finally
        {
            range.Close();
            _trader.ReleaseRunData();
            progress($"Optimization | Completed={completed} Skipped={skipped} Errors={errors} Last={store.Next - 1}");
            if (!finalSortStarted)
            {
                double sortMs = results.Update(store.Folder, true);
                if (sortMs > 0)
                    performance.Write(store.Next - 1, "FinalSort", 0, 0, 0, sortMs, 0);
            }
        }
        return new(start, store.Next - 1, plan.Total, completed, skipped, errors, store.Folder, store.StartDecision);

        bool Evaluate(long n, Action<SingleTrader> run)
        {
            token.ThrowIfCancellationRequested();
            var values = plan.Values(n);
            var timer = Stopwatch.StartNew();
            double traderMs = 0, statsMs = 0;
            string status = "Completed", message = "", details = "";
            IReadOnlyDictionary<string, string> statistics = new Dictionary<string, string>();
            double?[] metrics = new double?[_options.ResultFields.Length];
            try
            {
                using var scope = _options.WriteRunLogs ? null : LogManager.GetInstance().SuppressRunLogs();
                if (indicators.GetCacheStats()["CacheSize"] >= 8)
                    indicators.ClearCache();
                message = plan.Apply(_trader, (StrategyBase)factory(), profile, values);
                if (message.Length > 0)
                {
                    status = "Skipped";
                    skipped++;
                }
                else
                {
                    long phase = Stopwatch.GetTimestamp();
                    try
                    {
                        run(_trader);
                        if (!_trader.AnalysisCompleted && RunStop.Check()) return false;
                        if (!_trader.AnalysisCompleted)
                            throw new InvalidOperationException("Incomplete SingleTrader analysis.");
                    }
                    finally
                    {
                        traderMs = Stopwatch.GetElapsedTime(phase).TotalMilliseconds;
                    }
                    phase = Stopwatch.GetTimestamp();
                    try
                    {
                        metrics = results.Read(_trader);
                        if (results.Detailed)
                            statistics = results.Statistics.Calculate(_trader);
                    }
                    finally
                    {
                        statsMs = Stopwatch.GetElapsedTime(phase).TotalMilliseconds;
                    }
                    if (_options.SaveReports && !RunStop.Check())
                        _trader.SaveLogs(Path.Combine(store.Folder, "Reports", n.ToString()));
                    completed++;
                }
            }
            catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException))
            {
                status = "Error";
                message = ex.Message;
                details = ex.ToString();
                errors++;
                indicators.ClearCache();
            }
            timer.Stop();
            var row = new OptimizationRow(n, status, values.Select(v => v.GetRawText()).ToArray(),
                metrics, timer.ElapsedMilliseconds, message);
            long writeStart = Stopwatch.GetTimestamp();
            store.Progress.Record(row);
            row = table.Capture(row, _trader, start, end, store.Progress);
            store.Append(row, _trader, details, statistics);
            double writeMs = Stopwatch.GetElapsedTime(writeStart).TotalMilliseconds;
            finalSortStarted = n == end || (status == "Error" && !_options.ContinueOnError);
            double sortMs = results.Update(store.Folder, finalSortStarted);
            performance.Write(n, status, traderMs, statsMs, writeMs, sortMs, timer.Elapsed.TotalMilliseconds, _trader.Timings);
            table.Write(row);
            if (status == "Error" && !_options.ContinueOnError)
                throw new InvalidOperationException($"Optimization stopped at {n}: {message}");
            if (!RunStop.Check() && status == "Completed" && _options.ShowChart && profile.ChartSettings.Enabled == 1)
                showChart(_trader);
            return true;
        }
    }

    private static void RunCandidate(SingleTrader trader, CancellationToken token)
    {
        try
        {
            trader.Init();
            int count = trader.Data.Bars.Count;
            for (int i = 0; i < count && !RunStop.AtBoundary(i); i++)
            {
                token.ThrowIfCancellationRequested();
                trader.Run(i, i == 0, i == count - 1);
            }
        }
        finally
        {
            trader.Terminate();
        }
    }
}
