namespace AlgoTrade.Core.Trading.Analysis;

public sealed record ZigZagStatsRow(double Profile, int Count, int Evaluated, int Successes,
    double? Rise, double? Fall, double? Distance, double? Delay,
    double? Mfe50, double? Mfe90, double? Mae50, double? Mae90);
public sealed record ZigZagEarlyRow(double Source, double Target, int Alerts, int Targets, int Matches, double? Lead);
public sealed record ZigZagAlert(double Profile, int Bar, int Confirmation, bool Peak, double Target);
public sealed record ZigZagStatistics(ZigZagStatsRow[] Profiles, ZigZagStatsRow[] StrengthGroups,
    List<ZigZagEarlyRow> Early, List<ZigZagAlert> Alerts)
{
    private sealed class Group
    {
        private int count, evaluated, hits, rises, falls, distances;
        private double rise, fall, distance, delay;
        private readonly List<double> mfe = [], mae = [];

        internal void Add(in PivotQuality q, double? outcome)
        {
            count++;
            delay += q.ConfirmationDelay!.Value;
            if (q.BarDistance is int n) { distance += n; distances++; }
            if (q.PriceChangePct is double change)
            {
                if (change > 0) { rise += change; rises++; }
                if (change < 0) { fall += change; falls++; }
            }
            if (q.MfePct is double good && q.MaePct is double bad)
            {
                mfe.Add(good);
                mae.Add(bad);
            }
            if (outcome.HasValue)
            {
                evaluated++;
                if (outcome > 0) hits++;
            }
        }

        internal ZigZagStatsRow Finish(double key)
        {
            static double? Mean(double total, int n) => n > 0 ? total / n : null;
            static double? Percentile(List<double> sorted, double p) =>
                sorted.Count == 0 ? null : sorted[(int)Math.Ceiling(sorted.Count * p) - 1];
            mfe.Sort();
            mae.Sort();
            return new(key, count, evaluated, hits, Mean(rise, rises), Mean(fall, falls),
                Mean(distance, distances), Mean(delay, count), Percentile(mfe, .5), Percentile(mfe, .9),
                Percentile(mae, .5), Percentile(mae, .9));
        }
    }

    public static ZigZagStatistics Calculate(ZigZagChartData chart, ZigZagQualitySettings settings,
        int selectedBar, CancellationToken token = default)
    {
        var bars = chart.Data.Bars;
        if (selectedBar < 0 || selectedBar >= bars.Count) throw new ArgumentOutOfRangeException(nameof(selectedBar));
        var quality = new ZigZagQuality(chart, settings, token);
        var profiles = chart.Settings.DeviationPercents;
        var rows = new ZigZagStatsRow[profiles.Length];
        Group[] bands = [new(), new(), new(), new()];
        var early = new List<ZigZagEarlyRow>();
        var alerts = new List<ZigZagAlert>();
        for (int k = 0; k < profiles.Length; k++)
        {
            var group = new Group();
            var events = chart.Events[k];
            for (int j = 0; j < events.Length; j += 2)
            {
                if ((j & 4095) == 0) token.ThrowIfCancellationRequested();
                int confirm = events[j + 1];
                if (confirm < 0) continue;
                var q = quality.Measure(events, j, profiles[k]);
                if (!settings.Accepts(q)) continue;
                double? outcome = null;
                if (settings.ForwardBars < bars.Count - confirm)
                {
                    double delta = bars[confirm + settings.ForwardBars].Close - bars[confirm].Close;
                    outcome = events[j] > 0 ? -delta : delta;
                }
                group.Add(q, outcome);
                if (q.Strength is double score) bands[Math.Min(3, (int)(score / 25))].Add(q, outcome);
            }
            rows[k] = group.Finish(profiles[k]);

            // Erken uyarı yolunda ileri pencere, ağırlık ve kalite filtreleri kullanılmaz.
            // Aynı yönde ve aynı bardaki ham dönüşler sonradan karşılaştırılır.
            var fresh = new List<int>();
            var confirmations = new Dictionary<int, int>(events.Length / 2);
            for (int j = 0; j < events.Length; j += 2)
            {
                int code = events[j], confirm = events[j + 1];
                if (confirm >= 0 && confirm <= selectedBar && confirmations.TryAdd(code, confirm)
                    && confirm == selectedBar)
                    fresh.Add(code);
            }
            for (int t = 0; t < profiles.Length; t++)
            {
                if (profiles[t] <= profiles[k]) continue;
                token.ThrowIfCancellationRequested();
                var target = chart.Events[t];
                var candidates = new List<int>(fresh);
                int total = 0, matched = 0;
                double lead = 0;
                for (int j = 0; j < target.Length; j += 2)
                {
                    int confirmation = target[j + 1];
                    if (confirmation < 0 || confirmation > selectedBar) continue;
                    total++;
                    if (candidates.Count > 0) candidates.Remove(target[j]);
                    if (confirmations.TryGetValue(target[j], out int first) && first < confirmation)
                    {
                        matched++;
                        lead += confirmation - first;
                    }
                }
                foreach (int code in candidates)
                    alerts.Add(new(profiles[k], Math.Abs(code) - 1, selectedBar, code > 0, profiles[t]));
                early.Add(new(profiles[k], profiles[t], confirmations.Count, total, matched,
                    matched > 0 ? lead / matched : null));
            }
        }
        return new(rows, bands.Select((g, i) => g.Finish(i * 25)).ToArray(), early, alerts);
    }
}
