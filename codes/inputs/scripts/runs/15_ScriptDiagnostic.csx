// Varsayılan olarak mevcut oturumu inceler. ReadData=true ayrı motorda veri okur.
if (Args.TryGetProperty("ReadData", out var read) && read.GetBoolean())
    return Run.WithSettings(new { }, session => { session.ReadData(); return Inspect(session); });
return Inspect(Run);

object Inspect(IWorkflowSession session)
{
    Token.ThrowIfCancellationRequested();
    var engine = session.Engine;
    Log($"[CSX] {session.Home} | .NET {Environment.Version} | {engine.Settings.RunMode}");
    if (!engine.IsDataReady)
    {
        Log("Bellekte veri yok. Menü [1] ile veri yüklenebilir.");
        return new { Ready = false, Bars = 0 };
    }
    var bars = engine.GetData().Bars;
    var first = bars[0];
    var last = bars[bars.Count - 1];
    Log($"{engine.SymbolName} / {engine.SymbolPeriod} | {bars.Count} bar");
    Log($"İlk {first.DateTime:yyyy-MM-dd HH:mm:ss} | {first.Close}");
    Log($"Son {last.DateTime:yyyy-MM-dd HH:mm:ss} | {last.Close}");
    return new { Ready = true, engine.SymbolName, engine.SymbolPeriod, Bars = bars.Count,
        First = first.DateTime, Last = last.DateTime, FirstClose = first.Close, LastClose = last.Close };
}
