namespace AlgoTrade.Core.Trading.Traders;

public sealed record PerformanceRow(TradeRecord Trade, int ValuationBar, DateTime ValuationTime,
    double Price, double GrossPoints, double GrossProfit, double CumulativePoints, double Equity, double ReturnPercent)
{
    public bool IsOpen => Trade.IsOpen;
    public double RawChangePercent => Position.CalculatePercent(Price - Trade.EntryPrice, Trade.EntryPrice);
    public double DirectionalChangePercent => RawChangePercent * (int)Trade.Direction;
    public double NetProfit => GrossProfit - Trade.Commission;
    public double NetPoints => GrossPoints - Trade.CommissionPoints;
}

public sealed record PeriodResult(DateTime Start, DateTime End, double StartCapital, double EndCapital)
{
    public double Profit => EndCapital - StartCapital;
    public double? ReturnPercent => StartCapital > 0 ? 100 * Profit / StartCapital : null;
}

public sealed class Performances
{
    public IReadOnlyList<PerformanceRow> Rows { get; } = [];
    public IReadOnlyList<PeriodResult> Daily { get; } = [];
    public IReadOnlyList<PeriodResult> Weekly { get; } = [];
    public IReadOnlyList<PeriodResult> Monthly { get; } = [];
    public IReadOnlyList<PeriodResult> Yearly { get; } = [];

    internal Performances() { }

    internal Performances(SingleTrader trader)
    {
        var history = trader.TradeHistory;
        double initial = trader.TradeParams.InitialCapital;
        double equity = initial, points = 0;
        var rows = new List<PerformanceRow>(history.Count + 1);
        void Append(TradeRecord trade, int bar, DateTime time, double price)
        {
            double change = (price - trade.EntryPrice) * (int)trade.Direction;
            double gross = change * trade.Quantity;
            equity += gross - trade.Commission;
            points += change - trade.CommissionPoints;
            rows.Add(new(trade, bar, time, price, change, gross, points, equity, 100 * (equity - initial) / initial));
        }

        foreach (var trade in history)
            Append(trade, trade.ExitBarIndex, trade.ExitTime, trade.ExitPrice);

        // Açık işlem için çıkış ve çıkış komisyonu üretme.
        if (history.OpenTrade != null)
            Append(history.OpenTrade, trader.CurrentBarIndex, trader.CurrentBar.DateTime, trader.CurrentBar.Close);
        Rows = rows.AsReadOnly();

        var days = new List<PeriodResult>();
        var bars = trader.Data.Bars;
        var lists = trader.Lists;
        int first = lists.FirstBarIndex;
        double startCapital = initial;
        for (int i = first; i <= lists.LastBarIndex; i++)
        {
            if (i == lists.LastBarIndex || bars[i].DateTime.Date != bars[i + 1].DateTime.Date)
            {
                double endCapital = lists.NetEquityAmountList[i];
                days.Add(new(bars[first].DateTime, bars[i].DateTime, startCapital, endCapital));
                startCapital = endCapital;
                first = i + 1;
            }
        }
        Daily = days.AsReadOnly();
        Weekly = GroupDays(t => t.Date.AddDays(-((int)t.DayOfWeek + 6) % 7));
        Monthly = GroupDays(t => new DateTime(t.Year, t.Month, 1));
        Yearly = GroupDays(t => new DateTime(t.Year, 1, 1));
    }

    private IReadOnlyList<PeriodResult> GroupDays(Func<DateTime, DateTime> key)
    {
        var periods = new List<PeriodResult>();
        foreach (var group in Daily.GroupBy(day => key(day.Start)))
        {
            var first = group.First();
            var last = group.Last();
            periods.Add(new(first.Start, last.End, first.StartCapital, last.EndCapital));
        }
        return periods.AsReadOnly();
    }
}
