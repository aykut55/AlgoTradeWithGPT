using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Optimization;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.Core.Trading;

public enum WalkForwardMode { Single, ConfirmedSingle, ConfirmedMultiple }

public sealed record WindowPerformance(DateTime From, DateTime To, double ReturnPercent, double NetProfit,
    double DrawdownPercent, int Trades, double Commission, double? Sharpe);

public sealed record WalkForwardWindow(int Number, long Candidate, long Eligible, Dictionary<string, JsonElement> Parameters,
    WindowPerformance Training, WindowPerformance Test);

public sealed record WalkForwardReport(string Id, string Symbol, string Period, string Strategy, WalkForwardSettings Settings,
    long First, long Last, List<WalkForwardWindow> Windows)
{
    public string Mode { get; init; } = "Single";
    public int Workers { get; init; } = 1;
}

internal sealed record WalkCheckpoint(string Key, WalkForwardReport Report, long Next, long Best,
    long Eligible, WindowPerformance? Winner);

public partial class AlgoTrader
{
    public WalkForwardReport RunWalkForward(string root, Action<string> progress, CancellationToken token = default,
        WalkForwardMode mode = WalkForwardMode.Single)
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_state != RunState.Idle || GetData().Bars.Count == 0)
                throw new InvalidOperationException("Önce veriyi yükleyin ve etkin koşumu tamamlayın.");
            _state = RunState.Optimizing;
        }
        try
        {
            return EvaluateWindows(root, progress, token, mode);
        }
        finally
        {
            lock (_lifecycleLock) _state = RunState.Idle;
        }
    }

    private WalkForwardReport EvaluateWindows(string root, Action<string> progress, CancellationToken token, WalkForwardMode mode)
    {
        var original = Settings.ForSymbol(SymbolName);
        Check();
        var w = Settings.WalkForward;
        var source = GetData();
        long required = w.TrainingBars + (long)w.TestBars * w.Windows;
        if (w.TrainingBars < 2 || w.TestBars < 2 || w.Windows < 1 || w.MinimumTrades < 0 || required > source.Bars.Count)
            throw new InvalidDataException($"WalkForward ayarlarını kontrol edin. Gereken bar {required}, mevcut {source.Bars.Count}.");
        if (!Enum.IsDefined(mode) || w.StartMode is not ("New" or "Auto" or "Continue") ||
            w.Metric is not ("NetReturnPercent" or "NetProfit" or "SharpeRatio" or "MaxDrawdownPercent"))
            throw new InvalidDataException("WalkForward türü, StartMode veya Metric geçersiz.");

        string folder = Directory.CreateDirectory(Path.Combine(root, "outputs", "walkForward")).FullName;
        string checkpoint = Path.Combine(folder, mode + ".pending");
        using var lease = new FileStream(checkpoint + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, 1,
            FileOptions.DeleteOnClose);
        WalkCheckpoint saved = null!;
        if (w.StartMode != "New" && File.Exists(checkpoint))
            saved = JsonSerializer.Deserialize<WalkCheckpoint>(File.ReadAllBytes(checkpoint))
                ?? throw new InvalidDataException("Walk-Forward devam kaydı okunamadı.");
        else if (w.StartMode == "Continue")
            throw new InvalidDataException("Bu türde yarım koşum yok. WalkForward.StartMode için Auto veya New seçin.");

        var empty = new LoadedStockData([], source.Metadata);
        if (saved != null && (saved.Report == null || saved.Report.Windows == null ||
            saved.Report.Mode != mode.ToString() || string.IsNullOrEmpty(saved.Report.Id) ||
            saved.Report.Windows.Where((x,i) => x == null || x.Number != i+1).Any()))
            throw new InvalidDataException("Walk-Forward devam kaydının içeriği geçersiz.");
        int start = saved == null ? 0 : saved.Report.Windows.Count;
        if (start >= w.Windows) throw new InvalidDataException("Pencere sayısı değişti. Yeni koşum için StartMode = New seçin.");
        int begin = source.Bars.Count - (int)required;
        var training = Slice(begin + start * w.TestBars, w.TrainingBars);
        string signature = "";
        var (profile,factory) = Prepare(training);
        var options = profile.Optimization;
        if ((mode == WalkForwardMode.Single && options.Id != profile.StrategyId) || options.ThreadCount < 1)
            throw new InvalidDataException("Optimizasyon stratejisini ve ThreadCount değerini kontrol edin.");
        var initial = (StrategyBase)factory();
        var plan = new OptimizationPlan(options, initial, original.StrategyArgs);
        long first = options.OptimizationFrom, last = options.OptimizationTo == -1 ? plan.Total : options.OptimizationTo;
        if (first < 1 || last < first || last > plan.Total || last == long.MaxValue)
            throw new InvalidDataException($"Geçersiz optimizasyon aralığı. Toplam {plan.Total}.");
        int width = options.ParallelEnabled ? (int)Math.Min(last-first+1, options.ThreadCount) : 1;
        signature = OptimizationStore.Fingerprint(profile, empty, initial.ScriptSource);
        string key = JsonSerializer.Serialize(new { Version = 1, mode, w.TrainingBars, w.TestBars, w.Windows,
            w.MinimumTrades, w.Metric, first, last, options.ValidateTrader,
            Input = OptimizationStore.Fingerprint(profile, source, initial.ScriptSource) });
        if (saved != null && (saved.Key != key || saved.Next < first || saved.Next > last+1 ||
            saved.Eligible < 0 || saved.Eligible > saved.Next-first ||
            (saved.Eligible == 0 ? saved.Best != 0 || saved.Winner != null :
                saved.Best < first || saved.Best >= saved.Next || saved.Winner == null) ||
            !System.Text.RegularExpressions.Regex.IsMatch(saved.Report.Id, @"\A[0-9]{8}_[0-9]{6}_[0-9]{7}\z")))
            throw new InvalidDataException("Walk-Forward girdileri değişti. Yarım koşum korundu. Yeni koşum için StartMode = New seçin.");
        var report = saved == null
            ? new WalkForwardReport(DateTime.Now.ToString("yyyyMMdd_HHmmss_fffffff", CultureInfo.InvariantCulture),
                SymbolName, source.Metadata.GetValueOrDefault("GrafikPeriyot", ""), profile.StrategyId, w, first, last, [])
                { Mode = mode.ToString(), Workers = width }
            : saved.Report with { Workers = width, Settings = w };
        progress($"[Walk-Forward] {mode} · {SymbolName} · {profile.StrategyId} · {w.Windows} pencere · {first}–{last} · {w.Metric} · {width} çalışan");
        if (saved != null) progress($"[Devam] Pencere {start+1} · Tamamlanan aday {saved.Next-first}/{last-first+1}");
        for (int i = start; i < w.Windows; i++)
        {
            int offset = begin + i * w.TestBars;
            if (i != start)
            {
                training = Slice(offset, w.TrainingBars);
                (profile,factory) = Prepare(training);
            }
            long best = saved == null ? 0 : saved.Best, eligible = saved == null ? 0 : saved.Eligible;
            WindowPerformance winner = saved == null ? null! : saved.Winner!;
            double score = winner == null ? double.NegativeInfinity : Score(winner);
            long next = saved == null ? first : saved.Next;
            if (saved == null) Save(next,best,eligible,winner);
            var workers = new List<SingleTrader>();
            try
            {
                long interval = Math.Max(width,(last-first+1)/100);
                long written = next, displayed = next;
                while (next <= last)
                {
                    Check();
                    int count = (int)Math.Min(width,last-next+1);
                    while (workers.Count < count)
                        workers.Add(Create(training,new IndicatorManager(training)));
                    long batch = next;
                    var results = width == 1 ? new[] { Evaluate(workers[0],batch) }
                        : Task.WhenAll(Enumerable.Range(0,count).Select(j =>
                            Task.Run(() => Evaluate(workers[j],batch+j),token))).GetAwaiter().GetResult();
                    // Aday numarası sırasıyla birleştir. Eşit puanda ilk aday korunur.
                    foreach (var result in results)
                    {
                        if (result != null && result.Trades >= w.MinimumTrades &&
                            (w.Metric != "SharpeRatio" || result.Sharpe.HasValue))
                        {
                            double value = Score(result);
                            eligible++;
                            if (value > score)
                            {
                                winner = result;
                                score = value;
                                best = next;
                            }
                        }
                        next++;
                    }
                    if (next > last || next-written >= interval)
                    {
                        Save(next,best,eligible,winner);
                        written = next;
                    }
                    if (next > last || next-displayed >= Math.Max(1,(last-first+1)/20))
                    {
                        progress($"[Eğitim {i+1}/{w.Windows}] {next-first}/{last-first+1} · Uygun {eligible} · Lider #{best}");
                        displayed = next;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Save(next,best,eligible,winner);
                throw;
            }
            finally
            {
                foreach (var worker in workers)
                {
                    worker.Indicators.Dispose();
                    worker.ReleaseRunData();
                }
            }
            Check();
            if (best == 0 || winner == null) throw new InvalidDataException($"Pencere {i+1} için uygun aday yok. MinimumTrades ve aralıkları kontrol edin.");
            var test = Slice(offset + w.TrainingBars, w.TestBars);
            (profile,factory) = Prepare(test);
            using var testIndicators = new IndicatorManager(test);
            var actual = Evaluate(Create(test, testIndicators), best) ?? throw new InvalidDataException("Sınama adayı geçersiz.");
            var parameters = plan.Names.Zip(plan.Values(best)).ToDictionary(x => x.First, x => x.Second);
            report.Windows.Add(new(i+1, best, eligible, parameters, winner, actual));
            saved = null!;
            if (i+1 < w.Windows) Save(first,0,0,null);
            progress(FormattableString.Invariant($"[Sınama {i+1}/{w.Windows}] #{best} · Eğitim %{winner.ReturnPercent:F2} · Sınama %{actual.ReturnPercent:F2} · Düşüş %{actual.DrawdownPercent:F2} · İşlem {actual.Trades}"));
        }
        Check();
        string path = Path.Combine(folder, report.Id);
        var csv = new StringBuilder("Window;Candidate;Eligible;Phase;From;To;ReturnPercent;NetProfit;DrawdownPercent;Trades;Commission;Sharpe;Parameters;Mode;Workers\r\n");
        foreach (var window in report.Windows)
        {
            string args = JsonSerializer.Serialize(window.Parameters).Replace("\"", "\"\"");
            foreach (var (phase,p) in new[] { ("Training",window.Training), ("Test",window.Test) })
                csv.Append(FormattableString.Invariant($"{window.Number};{window.Candidate};{window.Eligible};{phase};{p.From:O};{p.To:O};{p.ReturnPercent:R};{p.NetProfit:R};{p.DrawdownPercent:R};{p.Trades};{p.Commission:R};{p.Sharpe:R};\"{args}\";{report.Mode};{report.Workers}\r\n"));
        }
        File.WriteAllText(path + ".csv.tmp", csv.ToString(), new UTF8Encoding(true));
        File.WriteAllBytes(path + ".json.tmp", JsonSerializer.SerializeToUtf8Bytes(report));
        // CSV taşındıktan sonra kapanan süreç aynı koşum kimliğiyle yeniden yayımlayabilsin.
        if (File.Exists(path + ".json"))
            throw new InvalidDataException("Bu koşum zaten arşivlenmiş. Yeni koşum için StartMode = New seçin.");
        File.Move(path + ".csv.tmp", path + ".csv", true);
        File.Move(path + ".json.tmp", path + ".json");
        File.Delete(checkpoint);
        progress("[Walk-Forward] " + path + ".json");
        return report;

        void Save(long next, long best, long eligible, WindowPerformance? winner)
        {
            var state = new WalkCheckpoint(key,report,next,best,eligible,winner);
            File.WriteAllBytes(checkpoint + ".tmp", JsonSerializer.SerializeToUtf8Bytes(state));
            File.Move(checkpoint + ".tmp", checkpoint, true);
        }

        double Score(WindowPerformance result) => w.Metric switch
        {
            "NetProfit" => result.NetProfit,
            "SharpeRatio" => result.Sharpe.GetValueOrDefault(),
            "MaxDrawdownPercent" => -result.DrawdownPercent,
            _ => result.ReturnPercent
        };

        (AppSettings,Func<IStrategy>) Prepare(LoadedStockData data)
        {
            Check();
            AppSettings prepared;
            Func<IStrategy> build;
            if (mode == WalkForwardMode.Single)
            {
                prepared = OptimizationPlan.PrepareProfile(original);
                build = StrategyManager.Load(prepared.StrategyFile,prepared.StrategyArgs);
            }
            else
            {
                using var engine = new AlgoTrader(new AppConfig(Settings)) { StrategyManager = StrategyManager };
                engine.SetData(data);
                (prepared,build) = ConfirmedOptimization.Prepare(engine,original,token,progress,mode == WalkForwardMode.ConfirmedMultiple);
            }
            if (signature.Length > 0 && signature != OptimizationStore.Fingerprint(prepared, empty, ((StrategyBase)build()).ScriptSource))
                throw new InvalidDataException("Koşum sırasında optimizasyon profili değişti.");
            return (prepared,build);
        }

        void Check()
        {
            token.ThrowIfCancellationRequested();
            if (RunStop.Check()) throw new OperationCanceledException("Walk-Forward durduruldu.");
        }

        LoadedStockData Slice(int start, int length)
        {
            var bars = new List<StockData>(length);
            for (int j = 0; j < length; j++)
            {
                var bar = source.Bars[start+j];
                bar.Id = j;
                bars.Add(bar);
            }
            if (start > 0 && bars[0].DateTime <= source.Bars[start-1].DateTime)
                throw new InvalidDataException("Pencere sınırında tekrarlı veya sırasız zaman.");
            for (int j = 1; j < length; j++)
                if (bars[j].DateTime <= bars[j-1].DateTime) throw new InvalidDataException("Bar zamanları artan sırada olmalı.");
            var metadata = new Dictionary<string,string>(source.Metadata)
            {
                ["BarCount"] = length.ToString(CultureInfo.InvariantCulture),
                ["Baslangic_Tarihi"] = bars[0].DateTime.ToString("yyyy.MM.dd HH:mm:ss", CultureInfo.InvariantCulture),
                ["Bitis_Tarihi"] = bars[^1].DateTime.ToString("yyyy.MM.dd HH:mm:ss", CultureInfo.InvariantCulture)
            };
            return new LoadedStockData(bars, metadata);
        }

        SingleTrader Create(LoadedStockData data, IndicatorManager manager)
        {
            var trader = new SingleTrader { OptEnabled = true, ValidateTrader = options.ValidateTrader };
            trader.SetData(data);
            trader.SetIndicators(manager);
            trader.SetTradeParams(profile.TradeParams.Copy());
            return trader;
        }

        WindowPerformance? Evaluate(SingleTrader account, long n)
        {
            account.Indicators.ClearCache();
            WindowPerformance result = null!;
            if (plan.Apply(account, (StrategyBase)factory(), profile, plan.Values(n)).Length == 0)
            {
                SingleTraderOptimizer.RunCandidate(account, token);
                Check();
                if (!account.AnalysisCompleted) throw new InvalidDataException("SingleTrader analizi tamamlanamadı.");
                var m = account.Metrics;
                var bars = account.Data.Bars;
                result = new(bars[0].DateTime, bars[^1].DateTime, m.TotalReturnPercent, m.NetProfit,
                    m.MaximumDrawdownPercent, account.TradeHistory.Count, m.TotalCommission, m.SharpeRatio);
            }
            return result;
        }
    }
}
