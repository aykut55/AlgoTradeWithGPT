namespace AlgoTrade.Core.Trading.Traders;

public sealed class Statistics
{
    public TradeSummary All { get; } = new();
    public TradeSummary Long { get; } = new();
    public TradeSummary Short { get; } = new();

    internal Statistics() { }

    internal Statistics(TradeHistory history)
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
    private int _wins, _losses;
    private long _durationTicks;
    internal TradeSummary() { }
    public int TotalTrades { get; private set; }
    public int Winners { get; private set; }
    public int Losers { get; private set; }
    public int Breakeven => TotalTrades - Winners - Losers;
    public double ClosedGrossProfit { get; private set; }
    public double ClosedNetProfit { get; private set; }
    public double GrossProfit { get; private set; }
    public double GrossLoss { get; private set; }
    public double? BestTrade { get; private set; }
    public double? WorstTrade { get; private set; }
    public int MaximumWinningStreak { get; private set; }
    public int MaximumLosingStreak { get; private set; }
    public TimeSpan MaximumTradeDuration { get; private set; }
    public TimeSpan AverageTradeDuration => TimeSpan.FromTicks(TotalTrades == 0 ? 0 : _durationTicks / TotalTrades);
    public double MaePercent { get; private set; }
    public double MfePercent { get; private set; }
    public double? WinRate => TotalTrades > 0 ? 100.0 * Winners / TotalTrades : null;
    public double? AverageWin => Winners > 0 ? GrossProfit / Winners : null;
    public double? AverageLoss => Losers > 0 ? GrossLoss / Losers : null;
    public double? ProfitFactor => GrossLoss < 0 ? GrossProfit / -GrossLoss : null;
    public double? PayoffRatio => AverageWin / -AverageLoss;
    public double? Expectancy => TotalTrades > 0 ? ClosedNetProfit / TotalTrades : null;

    internal void Add(TradeRecord trade)
    {
        double result = trade.NetProfit;
        TotalTrades++;
        ClosedGrossProfit += trade.GrossProfit;
        ClosedNetProfit += result;
        BestTrade = Math.Max(BestTrade ?? result, result);
        WorstTrade = Math.Min(WorstTrade ?? result, result);
        MaePercent = Math.Min(MaePercent, trade.MaePercent);
        MfePercent = Math.Max(MfePercent, trade.MfePercent);
        var duration = trade.ExitTime - trade.EntryTime;
        _durationTicks += duration.Ticks;
        if (duration > MaximumTradeDuration)
            MaximumTradeDuration = duration;

        // Başa baş işlem iki seriyi de keser.
        _wins = result > 0 ? _wins + 1 : 0;
        _losses = result < 0 ? _losses + 1 : 0;
        if (result > 0)
        {
            Winners++;
            GrossProfit += result;
            MaximumWinningStreak = Math.Max(MaximumWinningStreak, _wins);
        }
        else if (result < 0)
        {
            Losers++;
            GrossLoss += result;
            MaximumLosingStreak = Math.Max(MaximumLosingStreak, _losses);
        }
    }
}
