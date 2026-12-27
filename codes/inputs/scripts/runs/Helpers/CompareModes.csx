// Her deneme ayrı bir oturum açar. Ana AppConfig ve menüdeki seçim değişmez.
var results = new List<TraderSummary>();
foreach (var item in Args.GetProperty("Modes").EnumerateArray())
{
    if (RunStop.Check()) break;
    Token.ThrowIfCancellationRequested();
    int mode = item.GetInt32();
    var trial = Run.WithSettings(new
    {
        TradeParamsConfig = new { Args = new { Signals = new { BuyModeIndex = mode, SellModeIndex = mode } } },
        ChartConfig = new { Enabled = 0 },
        ReportConfig = new { Args = new { Enabled = false } }
    }, session =>
    {
        session.ReadData();
        return session.SingleTrader();
    });
    if (RunStop.Check()) break;
    var result = trial.First();
    results.Add(result);
    Log($"Mode={mode} | NetProfit={result.NetProfit} | ClosedTrades={result.ClosedTrades}");
}
return results;
