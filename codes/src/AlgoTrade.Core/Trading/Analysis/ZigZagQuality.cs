namespace AlgoTrade.Core.Trading.Analysis;

public sealed record ZigZagRange(double? Min = null, double? Max = null)
{
    // Ondalık fiyat farklarında (örneğin 100,1 - 100) ikili yuvarlama tam sınırı dışlamasın.
    internal bool Contains(double? value)
    {
        const double epsilon = 1e-12;
        return (!Min.HasValue || value >= Min - epsilon) && (!Max.HasValue || value <= Max + epsilon);
    }

    internal static void Validate(ZigZagRange range, string name, double max, bool integer = false)
    {
        bool Invalid(double? value) => value is double v &&
            (!double.IsFinite(v) || v < 0 || v > max || (integer && Math.Truncate(v) != v));

        if (range == null || Invalid(range.Min) || Invalid(range.Max) || range.Min > range.Max)
            throw new ArgumentException($"Geçersiz aralık ({name}).");
    }
}

public sealed record ZigZagQualitySettings
{
    public int ToleranceBars { get; init; }
    public int ForwardBars { get; init; } = 20;
    public ZigZagRange Consensus { get; init; } = new(1);
    public ZigZagRange WeightedConsensusPct { get; init; } = new();
    public ZigZagRange PriceChangePct { get; init; } = new();
    public ZigZagRange BarDistance { get; init; } = new();
    public ZigZagRange ConfirmationDelay { get; init; } = new();
    public ZigZagRange Strength { get; init; } = new();
    public ZigZagRange MfePct { get; init; } = new();
    public ZigZagRange MaePct { get; init; } = new();

    public void Validate(int profiles)
    {
        if (ToleranceBars < 0 || ForwardBars < 1)
            throw new ArgumentException("Tolerans negatif olamaz. İleri pencere en az 1 bar olmalı.");
        ZigZagRange.Validate(Consensus, nameof(Consensus), profiles, true);
        if (Consensus.Min is < 1 || Consensus.Max is < 1)
            throw new ArgumentException("Ortak profil sayısı en az 1 olmalı.");
        ZigZagRange.Validate(WeightedConsensusPct, nameof(WeightedConsensusPct), 100);
        ZigZagRange.Validate(PriceChangePct, nameof(PriceChangePct), double.MaxValue);
        ZigZagRange.Validate(BarDistance, nameof(BarDistance), int.MaxValue, true);
        ZigZagRange.Validate(ConfirmationDelay, nameof(ConfirmationDelay), int.MaxValue, true);
        ZigZagRange.Validate(Strength, nameof(Strength), 100);
        ZigZagRange.Validate(MfePct, nameof(MfePct), double.MaxValue);
        ZigZagRange.Validate(MaePct, nameof(MaePct), double.MaxValue);
    }

    public bool Accepts(in PivotQuality q) =>
        Consensus.Contains(q.Consensus) && WeightedConsensusPct.Contains(q.WeightedConsensusPct)
        && PriceChangePct.Contains(q.PriceChangePct is double change ? Math.Abs(change) : null)
        && BarDistance.Contains(q.BarDistance) && ConfirmationDelay.Contains(q.ConfirmationDelay)
        && Strength.Contains(q.Strength) && MfePct.Contains(q.MfePct) && MaePct.Contains(q.MaePct);
}

public readonly record struct PivotQuality(int Consensus, double WeightedConsensusPct, double? PriceChangePct,
    int? BarDistance, int? ConfirmationDelay, double? Strength, double? MfePct, double? MaePct);

// Tüm seride bir kez hazırlanan değerler hem ekranda hem de dışa aktarımda kullanılır.
public sealed class ZigZagQuality
{
    private readonly IReadOnlyList<StockData> bars;
    private readonly int profileCount;
    private readonly double totalWeight;
    private readonly int[] votes;
    private readonly double[] weights;
    private readonly double[] futureHigh;
    private readonly double[] futureLow;
    public ZigZagQualitySettings Filter { get; }

    public ZigZagQuality(ZigZagChartData chart, ZigZagQualitySettings filter, CancellationToken token = default)
    {
        profileCount = chart.Events.Length;
        filter.Validate(profileCount);
        Filter = filter;
        bars = chart.Data.Bars;
        votes = new int[checked(2 * bars.Count)];
        weights = new double[votes.Length];
        totalWeight = chart.Settings.DeviationPercents.Sum();
        if (!(totalWeight > 0) || !double.IsFinite(totalWeight))
            throw new ArgumentException("Profil ağırlıkları geçersiz.");
        for (int k = 0; k < profileCount; k++)
        {
            token.ThrowIfCancellationRequested();
            AddVotes(chart.Events[k], chart.Settings.DeviationPercents[k], token);
        }
        futureHigh = new double[bars.Count];
        futureLow = new double[bars.Count];
        if (filter.ForwardBars < bars.Count)
        {
            int[] queue = new int[bars.Count];
            FillExtremes(futureHigh, queue, true, token);
            FillExtremes(futureLow, queue, false, token);
        }
    }

    // Bir profil aynı yönde üst üste gelen tolerans aralıklarında yalnızca bir oy verir.
    private void AddVotes(int[] events, double weight, CancellationToken token)
    {
        int nextDip = 0, nextPeak = 0;
        for (int j = 0; j < events.Length; j += 2)
        {
            if ((j & 4095) == 0) token.ThrowIfCancellationRequested();
            bool high = events[j] > 0;
            int bar = Math.Abs(events[j]) - 1;
            int offset = high ? bars.Count : 0;
            int start = Math.Max(high ? nextPeak : nextDip, bar - Filter.ToleranceBars);
            int end = bar + Math.Min(Filter.ToleranceBars, bars.Count - 1 - bar);
            for (int i = start; i <= end; i++)
            {
                votes[offset + i]++;
                weights[offset + i] += weight;
            }
            if (high) nextPeak = end + 1;
            else nextDip = end + 1;
        }
    }

    // Tek yönlü kuyruk ile her bar yalnızca bir kez eklenir ve en fazla bir kez çıkarılır.
    private void FillExtremes(double[] output, int[] queue, bool high, CancellationToken token)
    {
        double Value(int index) => high ? bars[index].High : bars[index].Low;
        int head = 0, tail = 0;
        for (int i = 1; i < bars.Count; i++)
        {
            if ((i & 4095) == 0) token.ThrowIfCancellationRequested();
            int origin = i - Filter.ForwardBars;
            while (head < tail && queue[head] <= origin) head++;
            double value = Value(i);
            while (head < tail && (high ? Value(queue[tail - 1]) <= value : Value(queue[tail - 1]) >= value))
                tail--;
            queue[tail++] = i;
            if (origin >= 0) output[origin] = Value(queue[head]);
        }
    }

    // Deneysel puan. Hareket, profil eşiğinin iki katında doygunluğa ulaşır.
    internal static double Strength(int votes, int count, double weighted, double change, double deviation) =>
        50.0 * votes / count + 0.25 * weighted + 25 * Math.Min(1, Math.Abs(change) / deviation / 2);

    private double Price(int code) => code > 0 ? bars[code - 1].High : bars[-code - 1].Low;

    // offset, [±(BarNo+1), teyit] çiftinin ilk elemanının indeksidir.
    public PivotQuality Measure(int[] events, int offset, double deviation)
    {
        int code = events[offset], index = Math.Abs(code) - 1;
        bool high = code > 0;
        int slot = high ? index + bars.Count : index;
        double price = Price(code);
        int consensus = votes[slot];
        double weighted = Math.Min(100, 100 * (weights[slot] / totalWeight));
        int? delay = events[offset + 1] < 0 ? null : events[offset + 1] - index;
        int? distance = null;
        double? change = null, strength = null, mfe = null, mae = null;
        if (offset >= 2)
        {
            int previous = events[offset - 2];
            distance = index - (Math.Abs(previous) - 1);
            double basis = Price(previous);
            if (basis != 0)
            {
                change = (price - basis) / Math.Abs(basis) * 100;
                strength = Strength(consensus, profileCount, weighted, change.Value, deviation);
            }
        }
        if (price != 0 && Filter.ForwardBars < bars.Count - index)
        {
            double up = Math.Max(0, futureHigh[index] - price) / Math.Abs(price) * 100;
            double down = Math.Max(0, price - futureLow[index]) / Math.Abs(price) * 100;
            mfe = high ? down : up;
            mae = high ? up : down;
        }
        return new PivotQuality(consensus, weighted, change, distance, delay, strength, mfe, mae);
    }
}
