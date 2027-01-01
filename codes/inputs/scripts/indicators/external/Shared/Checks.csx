const int Period = 20;
const int Count = 256;

object Check(params (string Name, Func<double[], DateTime[], (double[] Ema, double[] Sma)> Calculate)[] providers)
{
    double[] close = Enumerable.Range(0, Count).Select(i => 100 + i * 0.25 + i * 7 % 13).ToArray();
    DateTime[] dates = Enumerable.Range(0, Count).Select(i => new DateTime(2020, 1, 1).AddDays(i)).ToArray();
    var results = new List<object>();
    var errors = new List<string>();
    Log($"[External] {Count} bar | EMA({Period}) + SMA({Period}) | Son 64 bar");
    foreach (var provider in providers)
    {
        Token.ThrowIfCancellationRequested();
        try
        {
            var input = (double[])close.Clone();
            var timer = System.Diagnostics.Stopwatch.StartNew();
            var (ema, sma) = provider.Calculate(input, (DateTime[])dates.Clone());
            timer.Stop();
            if (ema.Length != Count || sma.Length != Count)
                throw new InvalidOperationException("Beklenen seri uzunluğu 256.");
            // İlk EMA basit ortalamayla başlatılır. Farklı ilklemeler için son 64 bar sınanır.
            double expected = close.Take(Period).Average();
            double maxError = 0;
            for (int i = Period; i < Count; i++)
            {
                expected += 2.0 / (Period + 1) * (close[i] - expected);
                if (i >= Count - 64)
                {
                    double mean = close.Skip(i - Period + 1).Take(Period).Average();
                    double error = Math.Max(Math.Abs(expected - ema[i]), Math.Abs(mean - sma[i]));
                    if (!double.IsFinite(error) || error > 1e-6)
                        throw new InvalidOperationException($"Bar {i} | EMA {ema[i]} / {expected} | SMA {sma[i]} / {mean}");
                    maxError = Math.Max(maxError, error);
                }
            }
            double ms = timer.Elapsed.TotalMilliseconds;
            Log(FormattableString.Invariant($"[PASS] {provider.Name,-18} | EMA {ema.Last():F8} | SMA {sma.Last():F8} | {ms:F3} ms"));
            results.Add(new { provider.Name, Ema = ema.Last(), Sma = sma.Last(), MaxError = maxError, ElapsedMs = ms });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errors.Add(provider.Name + " | " + ex.Message);
            Log("[FAIL] " + errors.Last());
        }
    }
    Log($"[External] {results.Count}/{providers.Length} başarılı");
    if (errors.Count > 0)
        throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
    return results;
}
