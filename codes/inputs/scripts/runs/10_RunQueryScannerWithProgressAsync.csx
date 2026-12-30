using AlgoTrade.Core.Trading.Scanning;

// [17] ile aynı plan, arşiv ve devam kaydı.
string start = Args.TryGetProperty("StartMode", out var mode) ? mode.GetString() : "";
return QueryScanner.Run(Run.Home, start, Log, Token);
