using System.Text;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Optimization;

// Tanı kaydı durum dosyasından bağımsızdır. Yazılamazsa optimizasyon devam eder.
internal sealed class OptimizationPerformanceLog : IDisposable
{
    private readonly Action<string> _progress;
    private readonly StreamWriter _writer = StreamWriter.Null;
    private readonly StreamWriter _phases = StreamWriter.Null;
    private bool _enabled, _phasesEnabled;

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
            try
            {
                _phases = new StreamWriter(Path.Combine(folder, "OptimizationPhases.csv"), true, new UTF8Encoding(true));
                _phases.NewLine = "\r\n";
                _phases.AutoFlush = true;
                if (_phases.BaseStream.Length <= 3)
                    _phases.WriteLine("CombNo;Init(ms);RunAndOther(ms);FinalizeLists(ms);Validation(ms);Statistics(ms);Performances(ms);Metrics(ms);TraderTime(ms)");
                _phasesEnabled = true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _progress($"OptimizationPhases.csv: {ex.Message}");
            }
        }
    }

    public void Write(long number, string status, double trader, double stats, double write, double sort, double execution, SingleTrader.PhaseTimes phases = default)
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
        if (_phasesEnabled && status == "Completed")
        {
            try
            {
                double remaining = Math.Max(0, trader - phases.Total);
                _phases.WriteLine(FormattableString.Invariant(
                    $"{number};{phases.Init:F3};{remaining:F3};{phases.FinalizeLists:F3};{phases.Validation:F3};{phases.Statistics:F3};{phases.Performances:F3};{phases.Metrics:F3};{trader:F3}"));
            }
            catch (IOException ex)
            {
                _phasesEnabled = false;
                _progress($"OptimizationPhases.csv: {ex.Message}");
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
            _phases.Dispose();
        }
        catch (IOException ex)
        {
            _progress($"OptimizationPhases.csv: {ex.Message}");
        }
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
