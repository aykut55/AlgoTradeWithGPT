using AlgoTrade.Core.Trading.Queries;

// [15] ve [15a] hazır veriyi paylaşır. [8] ve otomatik koşum varsayılan olarak veri okur.
bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
var mode = Args.TryGetProperty("Mode", out var selected) ? selected.GetString() : "QueryOnly";
var runMode = mode switch
{
    "QueryOnly" => TraderRunMode.QueryOnly,
    "StrategyAndQuery" => TraderRunMode.StrategyAndQuery,
    _ => throw new ArgumentException("Mode: QueryOnly / StrategyAndQuery")
};

using (var engine = new AlgoTrader(Run.LoadConfig(new { })))
{
    if (!readData) Run.Engine.ShareDataWith(engine);
    return Run.WithEngine(engine, ExecuteQuery);
}

object ExecuteQuery(IWorkflowSession session)
{
    var worker = session.Engine;
    if (readData) session.ReadData();
    if (RunStop.Check()) throw new OperationCanceledException();
    var trader = worker.ConfigureQuery(runMode);
    using var report = new QueryReport(session.Home, worker, trader);
    try
    {
        Log($"[Query] {worker.SymbolName} · {worker.SymbolPeriod} · {worker.Bars.Count} bar · {runMode}");
        worker.Init();
        worker.Run(Token, new BarProgress(worker.Settings.SingleTraderProgressEveryPercent, Log));
    }
    finally { worker.Terminate(); }
    if (RunStop.Check()) throw new OperationCanceledException();
    Log("[Query] Eşleşmeler TXT ve CSV dosyalarına yazılıyor...");
    var folder = report.Publish(trader.QuerySummaries);
    Log($"[Query] {folder} · Matches.txt | Matches.csv | Matches.jsonl");
    var summary = trader.QuerySummaries.Single();
    Log($"[Query] {summary.Alias} · Hazır {summary.ReadyBars} · Eşleşme {summary.Matches}");
    void Show(string label, QueryRow? value)
    {
        if (value is QueryRow row)
        {
            var r = row.Result;
            string columns = r.Ready ? $"{summary.Schema.First.Label}={r.First:F4} · {summary.Schema.Second.Label}={r.Second:F4}" : "";
            Log($"[Query] {label} · #{row.Index} · {row.Time:yyyy-MM-dd HH:mm} · {row.Close:F2} · {r.Reason} · {columns}");
        }
        else Log($"[Query] {label} · Yok");
    }
    Show("İlk eşleşme", summary.FirstMatch);
    Show("Son eşleşme", summary.LastMatch);
    Show("Son bar", summary.LastBar);
    if (runMode == TraderRunMode.StrategyAndQuery)
    {
        Log($"[Strategy] İşlem {trader.TradeHistory.Count} · Net {trader.Metrics.NetProfit:F2}");
        return new { worker.SymbolName, worker.SymbolPeriod, Mode = mode, Query = summary,
            ClosedTrades = trader.TradeHistory.Count, trader.Metrics.NetProfit, trader.Metrics.TotalCommission };
    }
    return new { worker.SymbolName, worker.SymbolPeriod, Mode = mode, Query = summary };
}
