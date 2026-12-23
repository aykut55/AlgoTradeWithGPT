namespace AlgoTrade.Core.Trading.Traders;

public enum EntryBlockReason : byte
{
    None, Day, Time, LongDisabled, ShortDisabled, Strategy, EndOfSession, InsufficientBudget
}

public sealed record TradeFilter
{
    public bool FilterDays { get; set; }
    public DayOfWeek[] Days { get; set; } = [];
    public bool FilterTime { get; set; }
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }
    public bool IncludeStart { get; set; } = true;
    public bool IncludeEnd { get; set; }
    public bool CloseAtSessionEnd { get; set; }
    public TimeOnly SessionEnd { get; set; }

    internal void Validate()
    {
        if (Days == null || (FilterDays && Days.Length == 0) || Days.Any(day => !Enum.IsDefined(day)))
            throw new InvalidDataException("TradeFilter.Days must contain valid trading days when enabled.");
        if (FilterTime && Start == End)
            throw new InvalidDataException("TradeFilter.Start and End must differ when FilterTime is enabled.");
    }

    // Gece yarısını geçen aralıkta sabah bölümü önceki günün seansına aittir.
    public EntryBlockReason CheckTime(DateTime executionTime)
    {
        EntryBlockReason reason = EntryBlockReason.None;
        var time = TimeOnly.FromDateTime(executionTime);
        bool overnight = FilterTime && Start > End;
        var day = executionTime.DayOfWeek;
        if (overnight && time <= End)
            day = (DayOfWeek)(((int)day + 6) % 7);

        if (FilterDays && !Days.Contains(day))
            reason = EntryBlockReason.Day;
        else if (FilterTime)
        {
            bool afterStart = time > Start || (IncludeStart && time == Start);
            bool beforeEnd = time < End || (IncludeEnd && time == End);
            bool allowed = overnight ? afterStart || beforeEnd : afterStart && beforeEnd;
            if (!allowed)
                reason = EntryBlockReason.Time;
        }
        return reason;
    }

    // Veri kesitinin bitmesi tek başına seans kapanışı sayılmaz.
    public bool IsSessionEnd(DateTime open, DateTime close)
    {
        bool ended = false;
        if (CloseAtSessionEnd)
        {
            DateTime cutoff = open.Date + SessionEnd.ToTimeSpan();
            if (SessionEnd == TimeOnly.MinValue ||
                (FilterTime && Start > End && SessionEnd < Start && TimeOnly.FromDateTime(open) >= Start))
                cutoff = cutoff.AddDays(1);
            ended = close >= cutoff;
        }
        return ended;
    }
}
