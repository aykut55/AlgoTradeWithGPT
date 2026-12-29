namespace AlgoTrade.Core.Trading.Analysis;

// Yüzde bar sayısını ölçer. Dosya ancak yazıcı kapanınca tamamlandı olarak gösterilir.
internal sealed class ConfirmedFileProgress(string folder, int step, Action<string>? log, CancellationToken token)
{
    internal void Write(string[] files, Action<BarProgress?> write)
    {
        CheckStop();
        string label = string.Join(" + ", files);
        long started = Environment.TickCount64;
        log?.Invoke($"[Teyit] {label} · Yazılıyor...");
        var progress = log == null ? null : new BarProgress(step, line => log($"[Teyit] {label} · {line}"));
        write(progress);
        CheckStop();
        if (log != null)
        {
            long bytes = files.Sum(file => new FileInfo(Path.Combine(folder, file)).Length);
            log($"[Teyit] {label} · Tamamlandı · {bytes / 1_000_000.0:F2} MB · {Environment.TickCount64 - started} ms");
        }
    }

    private void CheckStop()
    {
        token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException();
    }
}
