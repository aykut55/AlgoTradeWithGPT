using AlgoTrade.Core.Trading.Queries;

// Tek bir seri ve tek bar döngüsü. Çocuklar aynı gösterge önbelleğini kullanır.
bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
using (var engine = new AlgoTrader(Run.LoadConfig(new { })))
{
    if (!readData) Run.Engine.ShareDataWith(engine);
    return Run.WithEngine(engine, ExecuteGroup);
}

object ExecuteGroup(IWorkflowSession session)
{
    var worker = session.Engine;
    if (readData) session.ReadData();
    if (RunStop.Check()) throw new OperationCanceledException();
    var mode = Args.TryGetProperty("Mode", out var selected) ? selected.GetString() : "QueryOnly";
    Args.TryGetProperty("Accounts", out var accounts);
    var group = mode switch
    {
        "QueryOnly" => worker.ConfigureMultipleQueries(),
        "StrategyAndQuery" => worker.ConfigureMultipleTraderWithQueries(accounts),
        _ => throw new ArgumentException("Mode: QueryOnly / StrategyAndQuery")
    };
    using var report = new QueryReport(session.Home, worker, group);
    try
    {
        Log($"[Query] {worker.SymbolName} · {worker.SymbolPeriod} · {worker.Bars.Count} bar · {group.QuerySummaries.Count} sorgu · {mode}");
        worker.Init();
        worker.Run(Token, new BarProgress(worker.Settings.SingleTraderProgressEveryPercent, Log));
    }
    finally { worker.Terminate(); }
    if (RunStop.Check()) throw new OperationCanceledException();
    Log("[Query] Eşleşmeler TXT ve CSV dosyalarına yazılıyor...");
    var folder = report.Publish(group.QuerySummaries);
    Log($"[Query] {folder} · Matches.txt | Matches.csv | Matches.jsonl");
    var results = group.QuerySummaries;
    foreach (var item in results)
    {
        var last = item.LastMatch is QueryRow row ? $"#{row.Index} · {row.Time:yyyy-MM-dd HH:mm} · {row.Result.Reason}" : "Yok";
        var current = item.LastBar is QueryRow end ? end.Result.Reason : "Yok";
        Log($"[Query] {item.Alias} · Hazır {item.ReadyBars} · Eşleşme {item.Matches} · Son eşleşme {last} · Son bar {current}");
    }
    if (mode == "StrategyAndQuery")
        return new { worker.SymbolName, worker.SymbolPeriod, Queries = results,
            ClosedTrades = group.TradeHistory.Count, group.Metrics.NetProfit, group.Metrics.TotalCommission };
    return new { worker.SymbolName, worker.SymbolPeriod, Queries = results };
}
