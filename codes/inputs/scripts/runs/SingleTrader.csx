// Menü 5. Args.ReadData false ise menü 2 gibi bellekteki veriyi kullanır.
if (!Args.TryGetProperty("ReadData", out var read) || read.GetBoolean())
    Log($"Data: {Run.ReadData()}");

var results = Run.SingleTrader();
foreach (var trader in results)
    Log($"Trader {trader.Id} | NetProfit={trader.NetProfit} | ClosedTrades={trader.ClosedTrades}");
return results;
