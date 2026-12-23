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

    public EntryBlockReason CheckTime(DateTime executionTime)
    {
        EntryBlockReason reason = EntryBlockReason.None;
        if (!IsDayAllowed(executionTime))
            reason = EntryBlockReason.Day;
        else if (!IsTimeAllowed(executionTime))
            reason = EntryBlockReason.Time;
        return reason;
    }

    // Gece yarısını geçen aralıkta sabah bölümü önceki günün seansına aittir.
    public bool IsDayAllowed(DateTime executionTime)
    {
        var day = executionTime.DayOfWeek;
        if (FilterTime && Start > End && TimeOnly.FromDateTime(executionTime) <= End)
            day = (DayOfWeek)(((int)day + 6) % 7);

        return !FilterDays || Days.Contains(day);
    }

    public bool IsTimeAllowed(DateTime executionTime)
    {
        bool allowed = true;
        if (FilterTime)
        {
            var time = TimeOnly.FromDateTime(executionTime);
            bool afterStart = time > Start || (IncludeStart && time == Start);
            bool beforeEnd = time < End || (IncludeEnd && time == End);
            allowed = Start > End ? afterStart || beforeEnd : afterStart && beforeEnd;
        }
        return allowed;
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
