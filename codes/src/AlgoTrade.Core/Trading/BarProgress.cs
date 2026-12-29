namespace AlgoTrade.Core.Trading;

// Yalnızca eşik geçildiğinde metin oluştur. Son barı her zaman bir kez bildir.
public sealed class BarProgress
{
    private readonly int _step;
    private readonly Action<string> _write;
    private int _next;

    internal int EveryPercent => _step;
    public bool SeparateBlocks { get; init; }

    public BarProgress(int everyPercent, Action<string> write)
    {
        if (everyPercent is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(everyPercent));
        _next = _step = everyPercent;
        _write = write;
    }

    public void Report(int processed, int total)
    {
        if (processed * 100L >= (long)_next * total || processed == total)
        {
            bool first = _next == _step;
            string line = $"Progress: {processed}/{total} ({100.0 * processed / total:F1}%)";
            while (_next <= 100 && processed * 100L >= (long)_next * total)
                _next += _step;

            if (SeparateBlocks)
            {
                // Son barın strateji mesajları %100 satırından önce yazılır.
                if (first || processed == total)
                    line = Environment.NewLine + line;
                if ((long)_next * total > (total - 1L) * 100)
                    line += Environment.NewLine;
            }
            _write(line);
        }
    }
}
