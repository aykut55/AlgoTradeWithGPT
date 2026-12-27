using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Diagnostics;

namespace AlgoTrade.Core.Trading.Optimization;

internal sealed class OptimizationProgress
{
    private readonly Stopwatch _clock = new();
    private long _previousMs, _rowMs, _completedMs, _completed, _first;
    private long _sampleStart, _sampleLength;
    private int[] _remainingValid = [];

    public long ElapsedMilliseconds => _previousMs + _clock.ElapsedMilliseconds;
    public double? AverageMilliseconds => _completed > 0 ? (double)_completedMs / _completed : null;

    public void Record(OptimizationRow row)
    {
        _rowMs += row.Milliseconds;
        if (row.Status == "Completed")
        {
            _completed++;
            _completedMs += row.Milliseconds;
        }
    }

    public void Start(long first, long previousMs)
    {
        _first = first;
        // Eski durum dosyalarında etkin süre yoktur. JSONL satırlarındaki süreler kullanılabilir.
        _previousMs = previousMs > 0 ? previousMs : _rowMs;
        _clock.Start();
    }

    public int Workers { get; set; } = 1;

    public double Percent(long number, long end) => 100.0 * (number - _first + 1) / (end - _first + 1);

    public void EstimateWork(OptimizationPlan plan, SingleTrader trader, StrategyBase probe, AppSettings profile,
        long start, long end, CancellationToken token)
    {
        // Küçük taramalarda tam sayım, büyüklerde eşit aralıklı örnekler. Bar döngüsü ve OnReset çalışmaz.
        _sampleStart = start;
        _sampleLength = end - start + 1;
        int samples = (int)Math.Min(2048, _sampleLength);
        _remainingValid = new int[samples + 1];
        using var quiet = LogManager.GetInstance().SuppressRunLogs();
        for (int i = samples - 1; i >= 0 && !RunStop.Check(); i--)
        {
            token.ThrowIfCancellationRequested();
            long number = start + (long)((i + 0.5m) * _sampleLength / samples);
            try
            {
                bool valid = plan.Apply(trader, probe, profile, plan.Values(number), estimateOnly: true).Length == 0;
                _remainingValid[i] = _remainingValid[i + 1] + (valid ? 1 : 0);
            }
            catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException))
            {
                // Tahmin hatası asıl adayın çalışmasını veya hata kaydını engellemesin.
                _remainingValid = [];
                break;
            }
        }
    }

    public TimeSpan? Remaining(long number, long end)
    {
        double left = end - number;
        if (_remainingValid.Length > 1)
        {
            int samples = _remainingValid.Length - 1;
            int index = (int)((decimal)(number - _sampleStart + 1) * samples / _sampleLength);
            if (index < samples)
                left *= (double)_remainingValid[index] / (samples - index);
        }

        double overhead = (double)Math.Max(0, ElapsedMilliseconds - _completedMs / Workers) / (number - _first + 1);
        double? ms = left == 0 ? 0 : Math.Ceiling(left / Workers) * AverageMilliseconds;
        ms += overhead * (end - number);
        TimeSpan? result = null;
        if (ms.HasValue && ms.Value < TimeSpan.MaxValue.TotalMilliseconds)
            result = TimeSpan.FromMilliseconds(ms.Value);
        return result;
    }
}
