using AlgoTrade.Core.Trading.Indicators;

namespace AlgoTrade.Core.Trading.Analysis;

public readonly record struct ReversalPoint(int Bar, int Confirmation, int Direction, double Price);
public readonly record struct PivotZone(double Price, int Count);
public sealed record ReversalMethod(string Name, ReversalPoint? Latest, int Vote);
public sealed record ZigZagReversals(List<ReversalMethod> Methods, PivotZone? Support, PivotZone? Resistance,
    double? Atr, double? ChannelLow, double? ChannelHigh, double? VolumeRatio, int Score)
{
    // Sadece seçilen kapanışa kadar veri al. Sağ bar gerektiren yöntemlerde teyit tarihi ayrıdır.
    public static ZigZagReversals At(ZigZagChartData chart, int bar, CancellationToken token = default)
    {
        if (bar < 0 || bar >= chart.Data.Bars.Count) throw new ArgumentOutOfRangeException(nameof(bar));
        var bars = chart.Data.Bars.Take(bar + 1).ToList();
        using var manager = new IndicatorManager(bars);
        var atr = manager.Volatility.ATR(14);
        var close = manager.GetClosePrices();
        var rsi = manager.Momentum.RSI(close, 14).Values;
        var macd = manager.Momentum.MACD(close, 12, 26, 9).MACD;
        var methods = new List<ReversalMethod>();
        void Add(string name, ReversalPoint? point)
        {
            int vote = point is ReversalPoint p && bar - p.Confirmation < 20 ? p.Direction : 0;
            methods.Add(new(name, point, vote));
        }

        // Eşit uçlar tekil bir dönüş sayılmaz. Aynı mum iki yönü de bildirebilir.
        List<ReversalPoint> Swings(int radius)
        {
            var points = new List<ReversalPoint>();
            for (int i = Math.Max(radius, bar - 249); i <= bar - radius; i++)
            {
                bool peak = true, dip = true;
                for (int j = i - radius; j <= i + radius; j++)
                {
                    if (j == i) continue;
                    peak &= bars[j].High < bars[i].High;
                    dip &= bars[j].Low > bars[i].Low;
                }
                if (dip) points.Add(new(i, i + radius, 1, bars[i].Low));
                if (peak) points.Add(new(i, i + radius, -1, bars[i].High));
            }
            return points;
        }

        static ReversalPoint? Latest(List<ReversalPoint> points)
        {
            ReversalPoint? result = points.Count > 0 ? points[^1] : null;
            if (points.Count > 1 && points[^2].Confirmation == points[^1].Confirmation)
                result = points[^1] with { Direction = 0 };
            return result;
        }

        var fractals = Swings(2);
        Add("Fractal ±2", Latest(fractals));
        Add("Swing ±5", Latest(Swings(5)));
        Add("ZigZag 2 × ATR(14)", AtrPivot(bars, atr, token));

        double? floor = null, ceiling = null, ratio = null;
        ReversalPoint? breakout = null, volume = null;
        if (bar >= 20)
        {
            var previous = bars.GetRange(bar - 20, 20);
            floor = previous.Min(b => b.Low);
            ceiling = previous.Max(b => b.High);
            var mean = previous.Average(b => (double)b.Volume);
            if (mean > 0) ratio = bars[bar].Volume / mean;
            if (ratio >= 1.5 && close[bar] != close[bar - 1])
                volume = new(bar, bar, Math.Sign(close[bar] - close[bar - 1]), close[bar]);
            if (close[bar] > ceiling || close[bar] < floor)
                breakout = new(bar, bar, close[bar] > ceiling ? 1 : -1, close[bar]);
        }
        Add("Donchian (20)", breakout);

        ReversalPoint? Divergence(double[] indicator)
        {
            var hits = new List<ReversalPoint>();
            int lastLow = -1, lastHigh = -1;
            foreach (var point in fractals)
            {
                int i = point.Bar;
                bool dip = point.Direction > 0;
                int prior = dip ? lastLow : lastHigh;
                if (prior >= 0 && (dip
                    ? point.Price < bars[prior].Low && indicator[i] > indicator[prior]
                    : point.Price > bars[prior].High && indicator[i] < indicator[prior]))
                    hits.Add(point);
                if (dip) lastLow = i;
                else lastHigh = i;
            }
            return Latest(hits);
        }
        Add("RSI (14) uyumsuzluğu", Divergence(rsi));
        Add("MACD (12,26) uyumsuzluğu", Divergence(macd));
        Add("Hacim ≥ 1,5 × ortalama", volume);

        double? currentAtr = double.IsFinite(atr[bar]) ? atr[bar] : null;
        double width = (currentAtr ?? 0) / 2;
        var support = NearestZone(fractals, 1, close[bar], width);
        var resistance = NearestZone(fractals, -1, close[bar], width);
        bool atLow = support.HasValue && bars[bar].Low <= support.Value.Price + width;
        bool atHigh = resistance.HasValue && bars[bar].High >= resistance.Value.Price - width;
        ReversalPoint? touch = null;
        if (atLow != atHigh) touch = new(bar, bar, atLow ? 1 : -1, atLow ? support!.Value.Price : resistance!.Value.Price);
        Add("Destek / direnç teması", touch);
        return new(methods, support, resistance, currentAtr, floor, ceiling, ratio, methods.Sum(m => m.Vote));
    }

    private static PivotZone? NearestZone(List<ReversalPoint> points, int side, double close, double width)
    {
        var prices = points.Where(p => p.Direction == side).Select(p => p.Price).Order().ToArray();
        PivotZone? best = null;
        for (int i = 0; i < prices.Length;)
        {
            int first = i;
            double sum = 0;
            do { sum += prices[i++]; } while (i < prices.Length && prices[i] - prices[first] <= width);
            double level = sum / (i - first);
            if (i - first >= 2 && (close - level) * side >= 0 &&
                (!best.HasValue || Math.Abs(close - level) < Math.Abs(close - best.Value.Price)))
                best = new(level, i - first);
        }
        return best;
    }

    private static ReversalPoint? AtrPivot(List<StockData> bars, double[] atr, CancellationToken token)
    {
        ReversalPoint? latest = null;
        int direction = 0, extreme = -1;
        for (int i = 0; i < bars.Count; i++)
        {
            if ((i & 8191) == 0) token.ThrowIfCancellationRequested();
            double threshold = 2 * atr[i];
            if (!double.IsFinite(threshold) || threshold <= 0) continue;
            if (extreme < 0) extreme = i;
            if (direction == 0)
            {
                double move = bars[i].Close - bars[extreme].Close;
                if (Math.Abs(move) >= threshold) { direction = Math.Sign(move); extreme = i; }
            }
            else if (direction > 0)
            {
                if (bars[i].High > bars[extreme].High) extreme = i;
                if (bars[extreme].High - bars[i].Close >= threshold)
                {
                    latest = new(extreme, i, -1, bars[extreme].High);
                    direction = -1;
                    extreme = i;
                }
            }
            else
            {
                if (bars[i].Low < bars[extreme].Low) extreme = i;
                if (bars[i].Close - bars[extreme].Low >= threshold)
                {
                    latest = new(extreme, i, 1, bars[extreme].Low);
                    direction = 1;
                    extreme = i;
                }
            }
        }
        return latest;
    }
}
