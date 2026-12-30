// Tutarlar tam sayı olarak gönderilir. Dış program yalnızca JSON dizisini okur.
var language = Args.GetProperty("language").GetString();
var pnl = Args.GetProperty("pnl").EnumerateArray().Select(v => v.GetInt32()).ToArray();
if (language is not ("python" or "cpp" or "lua") || pnl.Length == 0)
    throw new ArgumentException("Dil ve işlem listesi gerekli.");

Log($"C# -> {language} | PnL = [{string.Join(", ", pnl)}]");
var stats = await CSharpBridge.RunExternalAsync(Run.Engine.Settings.CSharpBridge,
    language, JsonSerializer.SerializeToElement(pnl), Log, Token);
Log($"{language} -> C# | {stats.GetRawText()}");
if (stats.GetProperty("language").GetString() != language ||
    stats.GetProperty("count").GetInt32() != pnl.Length ||
    stats.GetProperty("wins").GetInt32() != pnl.Count(x => x > 0) ||
    stats.GetProperty("losses").GetInt32() != pnl.Count(x => x < 0) ||
    stats.GetProperty("flat").GetInt32() != pnl.Count(x => x == 0) ||
    stats.GetProperty("net").GetInt64() != pnl.Sum(x => (long)x))
    throw new InvalidOperationException("Dış programın sonucu C# hesabıyla eşleşmedi.");

Log("C# | Sonuc dogrulandi.");
return new { verified = true, stats };
