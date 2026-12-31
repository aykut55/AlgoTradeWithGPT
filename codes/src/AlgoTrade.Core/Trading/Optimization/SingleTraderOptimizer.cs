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

// Evaluate tek adayı sıralı işler. EvaluateAll yapılandırılan eşzamanlılık sınırını uygular.
public sealed class OptimizationLoop
{
    private readonly Func<long, Action<SingleTrader>, bool> _evaluate;
    private readonly Func<long, Action<SingleTrader>, long> _evaluateAll;
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private bool _active = true;
    private bool _busy;
    public long First { get; }
    public long Last { get; }
    public long Next { get; private set; }

    internal OptimizationLoop(long first, long last, Func<long, Action<SingleTrader>, bool> evaluate,
        Func<long, Action<SingleTrader>, long> evaluateAll)
    {
        First = Next = first;
        Last = last;
        _evaluate = evaluate;
        _evaluateAll = evaluateAll;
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

    public void EvaluateAll(Action<SingleTrader> run)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (!_active || _busy || Environment.CurrentManagedThreadId != _thread)
            throw new InvalidOperationException("Invalid optimization loop context.");
        _busy = true;
        try
        {
            Next = _evaluateAll(Next, run);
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
        Action<OptimizationLoop>? loop = null, string sourceIdentity = "", bool confirmed = false, bool confirmedMultiple = false)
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
            var inheritedArgs = profile.StrategyArgs;
            Func<IStrategy> factory;
            if (confirmed || confirmedMultiple)
            {
                (profile, factory) = ConfirmedOptimization.Prepare(this, profile, cancellationToken, progress, confirmedMultiple);
                sourceIdentity = confirmedMultiple ? ConfirmedOptimization.MultipleIdentity : ConfirmedOptimization.Identity;
            }
            else
            {
                profile = OptimizationPlan.PrepareProfile(profile);
                factory = StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs);
            }
            // Menü seçimi yalnızca o koşumun profil kopyasına uygulanır.
            if (startMode.Length > 0)
                profile = profile with { Optimization = profile.Optimization with { StartMode = startMode } };
            var options = profile.Optimization;
            if ((options.Reference == null && options.Id != profile.StrategyId) || options.StartMode is not ("New" or "Continue" or "Auto"))
                throw new InvalidDataException("Check OptimizationConfig.Id and StartMode.");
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

    private sealed record Candidate(OptimizationRow Row, string Details, IReadOnlyDictionary<string, string> Statistics,
        double TraderMs, double StatsMs, double TotalMs, bool Interrupted);

    private sealed class Worker : IDisposable
    {
        public SingleTrader Trader { get; }
        private readonly Dictionary<(string, string), IndicatorManager> _other = new();

        public Worker(AlgoTrader engine, AppSettings profile)
        {
            var data = engine.GetData();
            Trader = new SingleTrader { OptEnabled = true, ValidateTrader = profile.Optimization.ValidateTrader };
            Trader.SetData(data);
            Trader.SetTradeParams(profile.TradeParams.Copy());
            if (profile.Optimization.SaveReports) Trader.Reports = profile.Reports;
            Trader.SetIndicators(new IndicatorManager(data), (symbol, period) =>
            {
                if (!_other.TryGetValue((symbol, period), out var manager))
                {
                    manager = new IndicatorManager(engine.GetData(symbol, period));
                    _other.Add((symbol, period), manager);
                }
                return manager;
            });
        }

        public void Dispose()
        {
            foreach (var manager in _other.Values) manager.Dispose();
            Trader.Indicators.Dispose();
            Trader.ReleaseRunData();
        }
    }

    internal OptimizationSummary Run(string root, Action<string> progress, Action<SingleTrader> showChart, CancellationToken token,
        Action<OptimizationLoop>? loop, string sourceIdentity)
    {
        if (_options.ThreadCount < 1)
            throw new InvalidDataException("OptimizationConfig.ThreadCount must be positive.");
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
        int width = _options.ParallelEnabled ? (int)Math.Min(_options.ThreadCount, Math.Max(1, end - store.Next + 1)) : 1;
        store.Progress.Workers = width;
        progress($"Optimization | ParallelEnabled={_options.ParallelEnabled} ThreadCount={_options.ThreadCount} Workers={width}");
        table.Start(engine, profile, store.Folder, store.Next, end, store.StartDecision);
        using var performance = new OptimizationPerformanceLog(store.Folder, _options.SavePerformanceLog, progress);
        bool finalSortStarted = false;
        long start = store.Next;
        long completed = 0, skipped = 0, errors = 0;
        var range = new OptimizationLoop(start, end, Evaluate, EvaluateAll);
        try
        {
            if (start <= end && _options.ShowProgress && (_options.ShowRemainingTime || _options.ShowEstimatedEndTime))
                store.Progress.EstimateWork(plan, _trader, initial, profile, start, end, token);

            if (loop == null)
            {
                void RunDefault(SingleTrader trader) => RunCandidate(trader, token);
                range.EvaluateAll(RunDefault);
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

        bool Evaluate(long n, Action<SingleTrader> run) => Publish(_trader, Calculate(_trader, n, run));

        long EvaluateAll(long first, Action<SingleTrader> run)
        {
            if (width == 1)
            {
                for (long n = first; n <= end && !RunStop.Check(); n++)
                    if (!Evaluate(n, run)) break;
            }
            else
            {
                // Trader yeniden kullanılmadan önce tüm çıktıları tek yazıcıya sırayla aktar.
                var workers = new List<Worker>();
                try
                {
                    for (long n = first; n <= end && !RunStop.Check();)
                    {
                        token.ThrowIfCancellationRequested();
                        int count = (int)Math.Min(width, end - n + 1);
                        while (workers.Count < count) workers.Add(new Worker(engine, profile));
                        long batchStart = n;
                        var jobs = Enumerable.Range(0, count).Select(i =>
                            Task.Run(() => Calculate(workers[i].Trader, batchStart + i, run), token)).ToArray();
                        var batch = Task.WhenAll(jobs).GetAwaiter().GetResult();
                        for (int i = 0; i < count; i++)
                        {
                            token.ThrowIfCancellationRequested();
                            if (!Publish(workers[i].Trader, batch[i])) break;
                            n++;
                        }
                        if (n - batchStart < count) break;
                    }
                }
                finally
                {
                    foreach (var worker in workers) worker.Dispose();
                }
            }
            return store.Next;
        }

        Candidate Calculate(SingleTrader trader, long n, Action<SingleTrader> run)
        {
            token.ThrowIfCancellationRequested();
            var cache = trader.Indicators;
            bool interrupted = false;
            var values = plan.Values(n);
            var timer = Stopwatch.StartNew();
            double traderMs = 0, statsMs = 0;
            string status = "Completed", message = "", details = "";
            IReadOnlyDictionary<string, string> statistics = new Dictionary<string, string>();
            double?[] metrics = new double?[_options.ResultFields.Length];
            try
            {
                using var scope = _options.WriteRunLogs ? null : LogManager.GetInstance().SuppressRunLogs();
                if (cache.GetCacheStats()["CacheSize"] >= 8)
                    cache.ClearCache();
                message = plan.Apply(trader, (StrategyBase)factory(), profile, values);
                if (message.Length > 0)
                {
                    status = "Skipped";
                }
                else
                {
                    long phase = Stopwatch.GetTimestamp();
                    try
                    {
                        run(trader);
                        interrupted = !trader.AnalysisCompleted && RunStop.Check();
                        if (!trader.AnalysisCompleted && !interrupted)
                            throw new InvalidOperationException("Incomplete SingleTrader analysis.");
                    }
                    finally
                    {
                        traderMs = Stopwatch.GetElapsedTime(phase).TotalMilliseconds;
                    }
                    if (!interrupted)
                    {
                        phase = Stopwatch.GetTimestamp();
                        try
                        {
                            metrics = results.Read(trader);
                            if (results.Detailed)
                                statistics = results.Statistics.Calculate(trader);
                        }
                        finally
                        {
                            statsMs = Stopwatch.GetElapsedTime(phase).TotalMilliseconds;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException))
            {
                status = "Error";
                message = ex.Message;
                details = ex.ToString();
                cache.ClearCache();
            }
            timer.Stop();
            var row = new OptimizationRow(n, status, values.Select(v => v.GetRawText()).ToArray(),
                metrics, timer.ElapsedMilliseconds, message);
            return new Candidate(row, details, statistics, traderMs, statsMs, timer.Elapsed.TotalMilliseconds, interrupted);
        }

        bool Publish(SingleTrader trader, Candidate candidate)
        {
            bool saved = !candidate.Interrupted;
            if (saved)
            {
                var row = candidate.Row;
                long n = row.Number;
                if (row.Status == "Completed" && _options.SaveReports && !RunStop.Check())
                {
                    try
                    {
                        using var scope = _options.WriteRunLogs ? null : LogManager.GetInstance().SuppressRunLogs();
                        trader.SaveLogs(Path.Combine(store.Folder, "Reports", n.ToString()));
                    }
                    catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException))
                    {
                        row = row with { Status = "Error", Message = ex.Message };
                        candidate = candidate with { Details = ex.ToString() };
                    }
                }
                string status = row.Status;
                if (status == "Completed") completed++;
                else if (status == "Skipped") skipped++;
                else errors++;
                long writeStart = Stopwatch.GetTimestamp();
                store.Progress.Record(row);
                row = table.Capture(row, trader, start, end, store.Progress);
                store.Append(row, trader, candidate.Details, candidate.Statistics);
                double writeMs = Stopwatch.GetElapsedTime(writeStart).TotalMilliseconds;
                finalSortStarted = n == end || (status == "Error" && !_options.ContinueOnError);
                double sortMs = results.Update(store.Folder, finalSortStarted);
                performance.Write(n, status, candidate.TraderMs, candidate.StatsMs, writeMs, sortMs, candidate.TotalMs, trader.Timings);
                table.Write(row, trader.Metrics.NetProfit);
                if (status == "Error" && !_options.ContinueOnError)
                    throw new InvalidOperationException($"Optimization stopped at {n}: {row.Message}");
                if (!RunStop.Check() && status == "Completed" && _options.ShowChart && profile.ChartSettings.Enabled == 1)
                    showChart(trader);
            }
            return saved;
        }
    }

    internal static void RunCandidate(SingleTrader trader, CancellationToken token)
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
