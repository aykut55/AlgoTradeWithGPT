namespace AlgoTrade.Core.Trading.Analysis;

public readonly record struct ZigZagTrend(double Profile, string Peak, string Dip, string Direction,
    int Duration, string LastBreak, int? BreakBar)
{
    // Yalnızca seçilen barın kapanışına kadar teyit edilmiş ham dönüşler kullanılır.
    public static ZigZagTrend[] At(ZigZagChartData chart, int bar, CancellationToken token = default)
    {
        var bars = chart.Data.Bars;
        if (bar < 0 || bar >= bars.Count) throw new ArgumentOutOfRangeException(nameof(bar));
        var result = new ZigZagTrend[chart.Events.Length];
        for (int k = 0; k < result.Length; k++)
        {
            var events = chart.Events[k];
            int next = 0, since = 0;
            double peak = double.NaN, dip = double.NaN;
            bool peakBroken = false, dipBroken = false;
            string high = "", low = "", trend = "", lastBreak = "";
            int? breakBar = null;
            for (int i = 0; i <= bar; i++)
            {
                if ((i & 8191) == 0) token.ThrowIfCancellationRequested();
                // Kapanış önceki barda bilinen seviyeyi ilk kez aşınca kırılımı kaydet.
                double close = bars[i].Close;
                bool up = !peakBroken && close > peak;
                bool down = !dipBroken && close < dip;
                peakBroken |= up;
                dipBroken |= down;
                if ((up || down) && trend is "Up" or "Down")
                {
                    lastBreak = (up == (trend == "Up") ? "BOS" : "CHoCH") + (up ? " ↑" : " ↓");
                    breakBar = i;
                }
                if (next >= events.Length || events[next + 1] != i) continue;
                while (next < events.Length && events[next + 1] == i)
                {
                    int code = events[next];
                    if (code > 0)
                    {
                        double value = bars[code - 1].High;
                        high = double.IsNaN(peak) ? "" : value > peak ? "HH" : value < peak ? "LH" : "EQH";
                        peak = value;
                        peakBroken = false;
                    }
                    else
                    {
                        double value = bars[-code - 1].Low;
                        low = double.IsNaN(dip) ? "" : value > dip ? "HL" : value < dip ? "LL" : "EQL";
                        dip = value;
                        dipBroken = false;
                    }
                    next += 2;
                }
                string direction = high == "" || low == "" ? "" : (high, low) switch
                {
                    ("HH", "HL") => "Up",
                    ("LH", "LL") => "Down",
                    _ => "Flat"
                };
                if (direction != trend)
                {
                    trend = direction;
                    since = i;
                }
            }
            result[k] = new(chart.Settings.DeviationPercents[k], high, low, trend,
                trend == "" ? 0 : bar - since + 1, lastBreak, breakBar);
        }
        return result;
    }
}
