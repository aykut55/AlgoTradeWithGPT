using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Reports;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Scanning;

public sealed record ScanMetrics(DateTime First, DateTime Last, int Bars, double Net, double ReturnPercent,
    double Drawdown, int Trades, double Commission, double? ProfitFactor, double? WinRate,
    string Position, string Signal, DateTime? SignalTime);

public sealed record ScanRow(int Number, string Symbol, string Period, string Key, string Kind,
    string Status, string Message, ScanMetrics? Metrics, string Market = "");

public sealed record ScanPoint(DateTime Time, double Net, double Gross);
internal sealed record ScanResult(ScanRow Row, ScanPoint[] Points, long Milliseconds = 0);

internal sealed class ScanExecution(ScanPlan plan, CancellationToken token,
    ScanActivityWriter? activity = null, int slot = 1)
{
    internal void Check()
    {
        token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException("Tarama durduruldu.");
    }

    internal void Execute(int index, Action<ScanResult[]> publish, int skip = 0,
        ScanRow? replay = null, string archive = "")
    {
        var series = plan.Series[index];
        int first = index * plan.Width + 1;
        bool independent = plan.Settings.Mode == "Independent";
        ScanRow Row(int offset)
        {
            bool main = !independent && offset == plan.Width - 1;
            return new(first + offset, series.Symbol, series.Period,
                main ? "Main" : plan.Settings.Strategies[offset].Key, main ? "Consensus" : "Independent", "OK", "", null, series.Market);
        }

        Check();
        series.Verify();
        void Show(int offset, int length, string strategy, string stage)
        {
            if (activity != null)
                activity.Set(new ScanWork(slot, first + offset, first + offset + length - 1, series.Market,
                    series.Symbol, series.Period, strategy, stage, DateTime.UtcNow));
        }
        Show(skip, plan.Width - skip, "", "Veri okunuyor");
        using var source = new AlgoTrader(plan.Account(0, series));
        string problem = "";
        if (series.Size < 0) problem = "CSV bulunamadı.";
        else
        {
            try
            {
                source.LoadData();
                if (!source.IsDataReady) problem = "Filtreye uygun bar yok.";
                else if ((source.SymbolName.Contains('\'') && !source.SymbolName.StartsWith(series.Folder + "'", StringComparison.OrdinalIgnoreCase))
                    || !AppSettings.SymbolKey(source.SymbolName).Equals(series.Symbol, StringComparison.OrdinalIgnoreCase)
                    || StockPeriod.Normalize(source.SymbolPeriod) != series.Period)
                    problem = $"CSV kimliği uyuşmuyor: {source.SymbolName} / {source.SymbolPeriod}";
            }
            catch (Exception e) when (e is not OperationCanceledException && replay == null) { problem = e.Message; }
        }
        Check();
        series.Verify();
        plan.VerifySignals(series);
        if (problem != "" && replay != null) throw new InvalidDataException(problem);
        int step = independent ? 1 : plan.Width;
        for (int offset = skip; offset < plan.Width; offset += step)
        {
            Check();
            long started = Environment.TickCount64;
            var entries = Enumerable.Range(offset, step).Select(Row).ToArray();
            ScanResult[] Failed(string message) => entries.Select(r => new ScanResult(
                r with { Status = series.Size < 0 ? "Skipped" : "Error", Message = message }, [])).ToArray();
            ScanResult[] results;
            if (problem != "") results = Failed(problem);
            else
            {
                try
                {
                    var spec = plan.Settings.Strategies[offset];
                    string label = independent ? $"{spec.Id} · {spec.Key}" : "MultipleTrader · " + plan.Settings.Mode;
                    Show(offset, step, label, "Hazırlanıyor");
                    using var engine = new AlgoTrader(plan.Account(offset, series)) { StrategyManager = plan.Scripts };
                    source.ShareDataWith(engine);
                    var data = source.GetData();
                    if (independent)
                    {
                        engine.ConfigureSingleTraders(1);
                        var trader = engine.TraderManager.GetSingleTrader(0);
                        trader.SuppressSignalExport = true;
                        var binaries = Run(engine, replay != null, () => [new SingleTraderBinary(trader, engine.Settings, false)]);
                        results = [Capture(entries[0], trader, data)];
                        if (replay != null)
                        {
                            Validate(replay, results);
                            binaries[0].SaveGroupAccount(archive);
                        }
                    }
                    else
                    {
                        var group = engine.ConfigureScannerGroup(plan.Group(series), plan.Consensus);
                        group.MainTrader.SuppressSignalExport = true;
                        foreach (var child in group.Children) child.SuppressSignalExport = true;
                        var binaries = Run(engine, replay != null, () => Enumerable.Range(0, group.Children.Count + 1)
                            .Select(i => group.CreateViewerSnapshot(i, engine.Settings)).ToArray());
                        results = entries.Select((r, i) => Capture(r, r.Key == "Main" ? group.MainTrader : group.Children[i], data)).ToArray();
                        if (replay != null)
                        {
                            Validate(replay, results);
                            if (replay.Key != "Main") binaries[replay.Number - first + 1].SaveGroupAccount(archive);
                            else
                            {
                                string[] files = Enumerable.Repeat("SingleTrader.stb", binaries.Length).ToArray();
                                for (int i = 0; i < files.Length; i++)
                                {
                                    string folder = i == 0 ? "Main" : Path.Combine("Children", group.Results[i - 1].Id);
                                    binaries[i].SaveGroupAccount(Path.Combine(archive, folder, files[i]));
                                }
                                new MultipleTraderReport(data, group).SaveArchive(archive, files);
                            }
                        }
                    }
                }
                catch (Exception e) when (e is not OperationCanceledException && replay == null)
                {
                    Check();
                    results = Failed(e.GetBaseException().Message);
                }
            }
            plan.VerifySignals(series);
            long elapsed = Environment.TickCount64 - started;
            for (int i = 0; i < results.Length; i++)
                results[i] = results[i] with { Milliseconds = elapsed };
            if (activity != null) activity.Clear(slot);
            publish(results);
            if (replay != null) break;
        }
    }

    private static void Validate(ScanRow original, ScanResult[] results)
    {
        if (results.Single(x => x.Row.Number == original.Number).Row != original)
            throw new InvalidDataException("Tekrar koşumunun metrikleri kayıtla uyuşmuyor.");
    }

    private SingleTraderBinary[] Run(AlgoTrader engine, bool capture, Func<SingleTraderBinary[]> snapshot)
    {
        SingleTraderBinary[] binaries = [];
        try
        {
            engine.Reset();
            engine.Init();
            if (activity == null) engine.Run(token);
            else
            {
                activity.Progress(slot, "Hesaplanıyor");
                engine.Run(token, new BarProgress(5, line => activity.Progress(slot, line)));
                activity.Progress(slot, "Metrikler hesaplanıyor");
            }
            Check();
            if (capture) binaries = snapshot();
        }
        finally { engine.Terminate(); }
        Check();
        return binaries;
    }

    private ScanResult Capture(ScanRow row, SingleTrader trader, LoadedStockData data)
    {
        if (!trader.AnalysisCompleted) throw new InvalidOperationException("Analiz tamamlanmadı.");
        var lists = trader.Lists;
        int first = lists.FirstBarIndex, last = lists.LastBarIndex;
        int count = Math.Min(plan.Settings.CurveSamples, lists.BarCount);
        var points = new ScanPoint[count];
        for (int i = 0; i < count; i++)
        {
            int bar = first + (int)((long)i * (last - first) / Math.Max(1, count - 1));
            points[i] = new(data.Bars[bar].DateTime, lists.NetReturnAmountPercentList[bar], lists.GrossReturnAmountPercentList[bar]);
        }
        int signal = last;
        while (signal >= first && lists.OrderCommandList[signal] is (TradeSignals.None or TradeSignals.Skip)) signal--;
        var m = trader.Metrics;
        var stats = trader.Statistics.All.Net;
        var metrics = new ScanMetrics(data.Bars[first].DateTime, data.Bars[last].DateTime, lists.BarCount,
            m.NetProfit, m.TotalReturnPercent, m.MaximumDrawdownPercent, trader.TradeHistory.Count,
            m.TotalCommission, stats.ProfitFactor, stats.WinRate,
            trader.Position.Type.ToString(), signal >= first ? lists.OrderCommandList[signal].ToString() : "",
            signal >= first ? data.Bars[signal].DateTime : null);
        return new(row with { Metrics = metrics }, points);
    }
}
