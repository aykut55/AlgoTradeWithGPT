// Args.StartMode verilmediyse OptimizationConfig.StartMode kullanılır.
if (!Args.TryGetProperty("ReadData", out var read) || read.GetBoolean())
    Log($"Data: {Run.ReadData()}");

if (RunStop.Check()) return null;
var result = Run.Optimize(Args.TryGetProperty("StartMode", out var mode) ? mode.GetString() : "");
Log($"Last={result.Last} | Completed={result.Completed} | Skipped={result.Skipped} | Errors={result.Errors}");
return result;
