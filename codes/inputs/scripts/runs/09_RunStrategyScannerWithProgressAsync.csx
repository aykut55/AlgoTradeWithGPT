using AlgoTrade.Core.Trading.Scanning;

// [14] ile aynı plan, sonuç dizini ve devam kaydı.
string start = Args.TryGetProperty("StartMode", out var mode) ? mode.GetString() : "";
return StrategyScanner.Run(Run.Home, start, Log, Token);
