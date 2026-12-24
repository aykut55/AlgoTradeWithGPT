namespace AlgoTrade.Core.Trading.Traders;

public sealed class Statistics
{
    public TradeSummary All { get; } = new();
    public TradeSummary Long { get; } = new();
    public TradeSummary Short { get; } = new();

    internal Statistics() { }

    internal Statistics(IEnumerable<TradeRecord> history)
    {
        foreach (var trade in history)
        {
            All.Add(trade);
            var side = trade.Direction == PositionType.Long ? Long : Short;
            side.Add(trade);
        }
    }
}

public sealed class TradeSummary
{
    private long _durationTicks;
    internal TradeSummary() { }

    public ProfitSummary Gross { get; } = new();
    public ProfitSummary Net { get; } = new();
    public int TotalTrades => Gross.TotalTrades;
    public double ClosedGrossProfit => Gross.Total;
    public double ClosedNetProfit => Net.Total;
    public double GrossProfit => Gross.WinningProfit;
    public double GrossLoss => Gross.LosingLoss;
    public double NetWinningProfit => Net.WinningProfit;
    public double NetLosingLoss => Net.LosingLoss;
    public double? GrossProfitFactor => Gross.ProfitFactor;
    public double? NetProfitFactor => Net.ProfitFactor;
    public double? GrossWinRate => Gross.WinRate;
    public double? NetWinRate => Net.WinRate;

    // Mevcut çağrılarda brüt/net ayrımı belirtilmeyen sonuçlar net kalır.
    public int Winners => Net.Winners;
    public int Losers => Net.Losers;
    public int Breakeven => Net.Breakeven;
    public double? BestTrade => Net.BestTrade;
    public double? WorstTrade => Net.WorstTrade;
    public int MaximumWinningStreak => Net.MaximumWinningStreak;
    public int MaximumLosingStreak => Net.MaximumLosingStreak;
    public double? WinRate => Net.WinRate;
    public double? AverageWin => Net.AverageWin;
    public double? AverageLoss => Net.AverageLoss;
    public double? ProfitFactor => Net.ProfitFactor;
    public double? PayoffRatio => Net.PayoffRatio;
    public double? Expectancy => Net.Expectancy;

    public TimeSpan MaximumTradeDuration { get; private set; }
    public TimeSpan AverageTradeDuration => TimeSpan.FromTicks(TotalTrades == 0 ? 0 : _durationTicks / TotalTrades);
    public double MaePercent { get; private set; }
    public double MfePercent { get; private set; }

    internal void Add(TradeRecord trade)
    {
        Gross.Add(trade.GrossProfit);
        Net.Add(trade.NetProfit);
        MaePercent = Math.Min(MaePercent, trade.MaePercent);
        MfePercent = Math.Max(MfePercent, trade.MfePercent);
        var duration = trade.ExitTime - trade.EntryTime;
        _durationTicks += duration.Ticks;
        if (duration > MaximumTradeDuration)
            MaximumTradeDuration = duration;
    }
}

public sealed class ProfitSummary
{
    private int _wins, _losses;
    private RunningMoments _results;
    internal ProfitSummary() { }

    public int TotalTrades => _results.Count;
    public int Winners { get; private set; }
    public int Losers { get; private set; }
    public int Breakeven => TotalTrades - Winners - Losers;
    public double Total { get; private set; }
    public double WinningProfit { get; private set; }
    public double LosingLoss { get; private set; }
    public double? BestTrade { get; private set; }
    public double? WorstTrade { get; private set; }
    public int MaximumWinningStreak { get; private set; }
    public int MaximumLosingStreak { get; private set; }
    public double? WinRate => TotalTrades > 0 ? 100.0 * Winners / TotalTrades : null;
    public double? AverageWin => Winners > 0 ? WinningProfit / Winners : null;
    public double? AverageLoss => Losers > 0 ? LosingLoss / Losers : null;
    public double? ProfitFactor => LosingLoss < 0 ? WinningProfit / -LosingLoss : null;
    public double? PayoffRatio => AverageWin / -AverageLoss;
    public double? Expectancy => TotalTrades > 0 ? Total / TotalTrades : null;
    public double? Sqn => _results.Deviation > 0 ? Math.Sqrt(TotalTrades) * _results.Mean / _results.Deviation : null;

    internal void Add(double result)
    {
        _results.Add(result);
        Total += result;
        BestTrade = Math.Max(BestTrade ?? result, result);
        WorstTrade = Math.Min(WorstTrade ?? result, result);

        // Başa baş işlem iki seriyi de keser.
        _wins = result > 0 ? _wins + 1 : 0;
        _losses = result < 0 ? _losses + 1 : 0;
        if (result > 0)
        {
            Winners++;
            WinningProfit += result;
            MaximumWinningStreak = Math.Max(MaximumWinningStreak, _wins);
        }
        else if (result < 0)
        {
            Losers++;
            LosingLoss += result;
            MaximumLosingStreak = Math.Max(MaximumLosingStreak, _losses);
        }
    }
}

internal struct RunningMoments
{
    private double _sum;
    public int Count { get; private set; }
    public double Mean { get; private set; }
    public readonly double Deviation => Count > 1 ? Math.Sqrt(_sum / (Count - 1)) : 0;

    public void Add(double value)
    {
        Count++;
        double delta = value - Mean;
        Mean += delta / Count;
        _sum += delta * (value - Mean);
    }
}
