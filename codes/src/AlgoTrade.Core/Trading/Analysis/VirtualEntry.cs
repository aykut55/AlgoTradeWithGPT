using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

internal sealed class VirtualEntry(AnalysisSettings settings, TradeParams parameters, int minutes)
{
    public string State { get; private set; } = "Waiting";
    public string Trigger { get; private set; } = "";
    public int? Hit { get; private set; }
    public int? Fill { get; private set; }
    public double? Price { get; private set; }
    public int WaitBars { get; private set; }
    public double? Fee { get; private set; }

    // Önce açılış, ardından kapanış. Eşiği geçen kapanışta emir doldurulmaz.
    public void Observe(int i, IReadOnlyList<StockData> bars, TradeRecord trade, double points)
    {
        DateTime time = bars[i].DateTime;
        var filter = parameters.TradeFilter;
        DateTime SessionDay(DateTime date) => filter.FilterTime && filter.Start > filter.End &&
            TimeOnly.FromDateTime(date) <= filter.End ? date.Date.AddDays(-1) : date.Date;
        bool boundary = settings.CancelOnSessionEnd &&
            ((minutes > 0 && SessionDay(time) != SessionDay(trade.EntryTime)) ||
             filter.IsSessionEnd(time, time.AddMinutes(minutes)));
        if (boundary)
            State = "SessionEnd";
        else if (Hit.HasValue)
        {
            if (filter.CheckTime(time) != EntryBlockReason.None)
                State = "TimeFilter";
            else
            {
                State = "Filled";
                Fill = i;
                double open = bars[i].Open;
                int side = (int)trade.Direction;
                Price = !parameters.SlippageEnabled ? open : parameters.SlippageMode switch
                {
                    SlippageMode.HighLow => side > 0 ? bars[i].High : bars[i].Low,
                    SlippageMode.Fixed => open + side * parameters.Slippage,
                    SlippageMode.Percentage => open + side * Math.Abs(open) * parameters.Slippage / 100,
                    _ => throw new InvalidDataException("SlippageMode")
                };
                Fee = parameters.CalculateCommission(trade.UnitCount, Price.Value);
            }
        }
        else
        {
            var window = ConfirmationWindow.Check(settings.MaxWaitBars, settings.MaxWaitMinutes, WaitBars + 1,
                trade.EntryTime, time, minutes, parameters.ExecutionMode);
            if (window != WindowPoint.Expired)
            {
                WaitBars++;
                Trigger = settings.Evaluate(points, trade.EntryPrice, trade.Quantity);
            }
            if (Trigger.Length > 0)
            {
                State = "Pending";
                Hit = i;
            }
            else if (window != WindowPoint.Inside)
                State = "Timeout";
        }
    }

    public void End(bool open)
    {
        if (State is "Pending" or "Waiting")
            State = open ? "EndOfData" : "SourceExit";
    }
}
