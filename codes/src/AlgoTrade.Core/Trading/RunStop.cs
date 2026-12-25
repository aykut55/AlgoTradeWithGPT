namespace AlgoTrade.Core.Trading;

// Menü işlemi, CSX ve Task.Run işleri aynı isteği görür. Sonraki koşuma taşınmaz.
public sealed class RunStop : IDisposable
{
    private static readonly AsyncLocal<RunStop?> Scope = new();
    private readonly RunStop? previous = Scope.Value;
    private readonly Func<bool>? poll;
    private int requested;

    public RunStop(Func<bool>? poll = null)
    {
        this.poll = poll;
        Scope.Value = this;
    }

    public static RunStop? Current => Scope.Value;
    public bool IsRequested => Volatile.Read(ref requested) != 0;
    public void Request() => Interlocked.Exchange(ref requested, 1);

    // Grafik açıkken konsol tuşlarını grafik döngüsü okur.
    public volatile bool PollingPaused;

    public bool CheckRequested()
    {
        if (!IsRequested && !PollingPaused && poll != null && poll())
            Request();
        return IsRequested;
    }

    public static bool Check() => Current?.CheckRequested() == true;

    public const int ChunkSize = 256;
    public static bool AtBoundary(int processed) => processed % ChunkSize == 0 && Check();

    public void Dispose() => Scope.Value = previous;
}
