// Her deneme ayrı bir oturum açar. Ana AppConfig ve menüdeki seçim değişmez.
var results = new List<TraderSummary>();
foreach (var item in Args.GetProperty("Modes").EnumerateArray())
{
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
        return session.SingleTrader().First();
    });
    results.Add(trial);
    Log($"Mode={mode} | NetProfit={trial.NetProfit} | ClosedTrades={trial.ClosedTrades}");
}
return results;
