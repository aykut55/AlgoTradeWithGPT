using System.Text;

namespace AlgoTrade.Core.Trading.Optimization;

// Tanı kaydı durum dosyasından bağımsızdır. Yazılamazsa optimizasyon devam eder.
internal sealed class OptimizationPerformanceLog : IDisposable
{
    private readonly Action<string> _progress;
    private readonly StreamWriter _writer = StreamWriter.Null;
    private bool _enabled;

    public OptimizationPerformanceLog(string folder, bool enabled, Action<string> progress)
    {
        _progress = progress;
        if (enabled)
        {
            try
            {
                string path = Path.Combine(folder, "OptimizationPerformance.csv");
                _writer = new StreamWriter(path, true, new UTF8Encoding(true));
                _writer.NewLine = "\r\n";
                _writer.AutoFlush = true;
                if (_writer.BaseStream.Length <= 3)
                    _writer.WriteLine("CombNo;Status;TraderTime(ms);StatsTime(ms);WriteTime(ms);SortTime(ms);OtherTime(ms);TotalTime(ms)");
                _enabled = true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Disable(ex);
            }
        }
    }

    public void Write(long number, string status, double trader, double stats, double write, double sort, double execution)
    {
        if (_enabled)
        {
            double other = Math.Max(0, execution - trader - stats);
            double total = execution + write + sort;
            try
            {
                _writer.WriteLine(FormattableString.Invariant(
                    $"{number};{status};{trader:F3};{stats:F3};{write:F3};{sort:F3};{other:F3};{total:F3}"));
            }
            catch (IOException ex)
            {
                Disable(ex);
            }
        }
    }

    private void Disable(Exception error)
    {
        _enabled = false;
        _progress($"OptimizationPerformance.csv yazılamadı: {error.Message}");
    }

    public void Dispose()
    {
        try
        {
            _writer.Dispose();
        }
        catch (IOException ex)
        {
            if (_enabled) Disable(ex);
        }
    }
}
