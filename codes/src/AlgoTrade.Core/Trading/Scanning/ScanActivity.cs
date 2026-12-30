namespace AlgoTrade.Core.Trading.Scanning;

public sealed record ScanWork(int Slot, int First, int Last, string Market, string Symbol, string Period,
    string Strategy, string Stage, DateTime Started);
public sealed record ScanActivity(string Id, DateTime Updated, ScanWork[] Workers);

internal sealed class ScanActivityWriter : IDisposable
{
    private readonly Dictionary<int, ScanWork> workers = new();
    private readonly Lock gate = new();
    private readonly System.Threading.Timer timer;
    private readonly string path;
    private readonly string run;
    private bool closed;

    internal ScanActivityWriter(string folder, string id)
    {
        path = Path.Combine(folder, "Activity.json");
        run = id;
        timer = new System.Threading.Timer(_ => Flush(), null, 0, 400);
    }

    internal void Set(ScanWork work)
    {
        lock (gate) workers[work.Slot] = work;
    }

    internal void Clear(int slot)
    {
        lock (gate) workers.Remove(slot);
    }

    internal void Progress(int slot, string stage)
    {
        lock (gate) workers[slot] = workers[slot] with { Stage = stage };
    }

    private void Flush()
    {
        lock (gate)
        {
            if (!closed) Write();
        }
    }

    private void Write()
    {
        var snapshot = new ScanActivity(run, DateTime.UtcNow, workers.Values.OrderBy(w => w.Slot).ToArray());
        try { ScannerStore.Write(path, snapshot); }
        // Canlı önizlemenin kilitlenmesi hesaplamayı veya kalıcı sonuçları kesmemeli.
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Logging.LogManager.GetInstance().WriteDetail("[Scanner] " + e.Message);
        }
    }

    public void Dispose()
    {
        timer.Dispose();
        lock (gate)
        {
            closed = true;
            workers.Clear();
            Write();
        }
    }
}
