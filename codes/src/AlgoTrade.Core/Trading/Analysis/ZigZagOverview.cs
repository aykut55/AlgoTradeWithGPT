namespace AlgoTrade.Core.Trading.Analysis;

public sealed record ConfirmedTurn(int Bar, bool Peak, double Price, double Profile, double? Strength);
public sealed record ZigZagOverview(double Close, ZigZagTrend[] Trends, List<ConfirmedTurn> Turns,
    PivotZone? Support, PivotZone? Resistance, int Score, int MethodCount)
{
    public static ZigZagOverview At(ZigZagChartData chart, int bar, CancellationToken token = default)
    {
        var trends = ZigZagTrend.At(chart, bar, token);
        var reversals = ZigZagReversals.At(chart, bar, token);
        var bars = chart.Data.Bars;
        var profiles = chart.Settings.DeviationPercents;
        var turns = new List<ConfirmedTurn>();
        double total = profiles.Sum();
        double Price(int code) => code > 0 ? bars[code - 1].High : bars[-code - 1].Low;

        // Arşivdeki sonradan gelen teyitleri ortaklık hesabına katma.
        var fresh = new List<(int Code, int Profile, int Previous)>();
        for (int k = 0; k < profiles.Length; k++)
        {
            var events = chart.Events[k];
            for (int j = 0; j < events.Length; j += 2)
            {
                if (events[j + 1] == bar)
                    fresh.Add((events[j], k, j > 0 ? events[j - 2] : 0));
            }
        }
        foreach (var group in fresh.GroupBy(x => x.Code))
        {
            int code = group.Key, count = 0;
            double weight = 0;
            for (int k = 0; k < profiles.Length; k++)
            {
                token.ThrowIfCancellationRequested();
                var events = chart.Events[k];
                for (int j = 0; j < events.Length; j += 2)
                {
                    if (events[j] == code && events[j + 1] >= 0 && events[j + 1] <= bar)
                    {
                        count++;
                        weight += profiles[k];
                        break;
                    }
                }
            }
            double price = Price(code);
            foreach (var item in group)
            {
                double prior = item.Previous == 0 ? 0 : Price(item.Previous);
                double profile = profiles[item.Profile];
                double? strength = prior == 0 ? null : ZigZagQuality.Strength(count, profiles.Length,
                    100 * (weight / total), 100 * (price - prior) / Math.Abs(prior), profile);
                turns.Add(new(Math.Abs(code) - 1, code > 0, price, profile, strength));
            }
        }
        return new(bars[bar].Close, trends, turns, reversals.Support, reversals.Resistance,
            reversals.Score, reversals.Methods.Count);
    }
}
