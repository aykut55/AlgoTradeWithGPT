using AlgoTrade.Core.Trading;

// Yalnızca menü seçildikten sonra yaşar. Tuş bekleyen bir okuyucu iş parçacığı yoktur.
internal sealed class ConsoleStop : IDisposable
{
    private readonly RunStop stop;
    private readonly object gate = new();
    private long nextPoll;

    internal Action? OpenViewer { get; set; }

    internal ConsoleStop(bool interactive, Action? openViewer = null)
    {
        OpenViewer = openViewer;
        stop = new RunStop(interactive && !Console.IsInputRedirected ? Poll : null);
        Console.CancelKeyPress += Cancel;
    }

    private void Cancel(object? sender, ConsoleCancelEventArgs e)
    {
        e.Cancel = true;
        stop.Request();
    }

    private bool Poll()
    {
        lock (gate)
        {
            if (!stop.PollingPaused && Environment.TickCount64 >= nextPoll)
            {
                nextPoll = Environment.TickCount64 + 40;
                while (!stop.IsRequested && Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    var openViewer = OpenViewer;
                    if (key.Key == ConsoleKey.V && key.Modifiers == 0 && openViewer != null)
                    {
                        try { openViewer(); }
                        catch (Exception ex) { ConsoleOutput.Error($"Viewer açılamadı. {ex.Message}"); }
                    }
                    if (key.Key == ConsoleKey.Escape ||
                        (key.Key == ConsoleKey.C && key.Modifiers.HasFlag(ConsoleModifiers.Control)))
                        stop.Request();
                }
            }
        }
        return stop.IsRequested;
    }

    public void Dispose()
    {
        Console.CancelKeyPress -= Cancel;
        stop.Dispose();
        if (stop.IsRequested)
            ConsoleOutput.WriteLine("İşlem durduruldu.");
    }
}
