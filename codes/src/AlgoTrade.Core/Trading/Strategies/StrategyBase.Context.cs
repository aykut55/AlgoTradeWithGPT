using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

public abstract partial class StrategyBase
{
    protected int timeframeMinutes { get; private set; }
    protected bool isOneMinute => timeframeMinutes == 1;
    protected bool isFiveMinute => timeframeMinutes == 5;
    protected bool isOneHour => timeframeMinutes == 60;
    protected bool isFourHour => timeframeMinutes == 240;
    protected bool isOneDay => timeframeMinutes == 1440;

    protected DateOnly currentDate { get; private set; }
    protected TimeOnly currentTime { get; private set; }
    protected bool isFirstOfDay { get; private set; }
    protected bool isLastOfDay { get; private set; }
    protected bool isFirstOfWeek { get; private set; }
    protected bool isFirstOfMonth { get; private set; }
    protected string sonYon { get; private set; } = "F";
    protected bool isSonYonA => sonYon == "A";
    protected bool isSonYonS => sonYon == "S";
    protected bool isSonYonF => sonYon == "F";

    protected bool isTimeEnabled { get; set; }
    protected TimeOnly startTime { get; set; }
    protected TimeOnly stopTime { get; set; } = TimeOnly.MaxValue;
    protected bool isDayEnabled { get; set; }
    protected DateOnly startDay { get; set; }
    protected DateOnly stopDay { get; set; } = DateOnly.MaxValue;
    protected bool isTriggerTimeEnabled { get; set; }
    protected TimeOnly triggerTime { get; set; }
    protected bool isWithinTimeWindow => !isTimeEnabled || (startTime <= stopTime
        ? currentTime >= startTime && currentTime <= stopTime
        : currentTime >= startTime || currentTime <= stopTime);
    protected bool isWithinDayWindow => !isDayEnabled || (currentDate >= startDay && currentDate <= stopDay);
    protected bool isTriggerTime => isTriggerTimeEnabled && currentTime == triggerTime;

    internal void ResetRunContext()
    {
        IsInitialized = false;
        timeframeMinutes = 0;
        currentDate = startDay = default;
        stopDay = DateOnly.MaxValue;
        currentTime = startTime = triggerTime = default;
        stopTime = TimeOnly.MaxValue;
        isTimeEnabled = isDayEnabled = isTriggerTimeEnabled = false;
        isFirstOfDay = isLastOfDay = isFirstOfWeek = isFirstOfMonth = false;
        sonYon = "F";
    }

    private void InitRunContext(string period)
    {
        timeframeMinutes = int.TryParse(period, out int minutes) && minutes > 0
            ? minutes
            : period.Trim().ToUpperInvariant() switch
            {
                "G" => 1440,
                "H" => 10080,
                "A" => 43200,
                "Y" => 525600,
                _ => 0
            };
        isTimeEnabled = GetArgument("IsTimeEnabled", false);
        startTime = GetArgument("StartTime", TimeOnly.MinValue);
        stopTime = GetArgument("StopTime", TimeOnly.MaxValue);
        isDayEnabled = GetArgument("IsDayEnabled", false);
        startDay = GetArgument("StartDay", DateOnly.MinValue);
        stopDay = GetArgument("StopDay", DateOnly.MaxValue);
        isTriggerTimeEnabled = GetArgument("IsTriggerTimeEnabled", false);
        triggerTime = GetArgument("TriggerTime", TimeOnly.MinValue);
    }

    // Bekleyen emirler uygulandıktan sonra, OnStep öncesinde çağrılır.
    private void ResolveRunContext(int barIndex)
    {
        var bars = Trader.Data.Bars;
        var timestamp = bars[barIndex].DateTime;
        currentDate = DateOnly.FromDateTime(timestamp);
        currentTime = TimeOnly.FromDateTime(timestamp);
        var previous = barIndex > 0 ? DateOnly.FromDateTime(bars[barIndex - 1].DateTime) : default;
        isFirstOfDay = barIndex == 0 || currentDate != previous;
        // Yalnızca takvim sınırı. Seans kapanışı kararını TradeFilter verir.
        isLastOfDay = barIndex == bars.Count - 1 || currentDate != DateOnly.FromDateTime(bars[barIndex + 1].DateTime);
        // DayNumber sıfırıncı gün olan pazartesiden başlar.
        isFirstOfWeek = barIndex == 0 || currentDate.DayNumber / 7 != previous.DayNumber / 7;
        isFirstOfMonth = barIndex == 0 || (isFirstOfDay &&
            (currentDate.Month != previous.Month || currentDate.Year != previous.Year));
        sonYon = Position.Type switch
        {
            PositionType.Long => "A",
            PositionType.Short => "S",
            _ => "F"
        };
    }
}
