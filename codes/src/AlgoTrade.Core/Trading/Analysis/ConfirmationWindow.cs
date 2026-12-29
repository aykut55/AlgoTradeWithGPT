using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

internal enum WindowPoint { Inside, Last, Expired }

internal static class ConfirmationWindow
{
    // Bar zaman damgası açılışı gösterir. Kapanıştan girilen işlemde giriş barı süreye katılmaz.
    public static WindowPoint Check(int maxBars, int maxMinutes, int observed, DateTime entryBar,
        DateTime barOpen, int period, ExecutionMode mode)
    {
        int comparison = -1;
        if (maxMinutes > 0)
        {
            if (period is <= 0 or >= 1440)
                throw new InvalidDataException("MaxWaitMinutes için dakika periyodu bilinen gün içi veri gerekir.");
            var elapsed = barOpen - entryBar;
            if (mode == ExecutionMode.NextBarOpen)
                elapsed += TimeSpan.FromMinutes(period);
            comparison = elapsed.CompareTo(TimeSpan.FromMinutes(maxMinutes));
        }
        else if (maxBars > 0)
            comparison = observed.CompareTo(maxBars);

        return comparison > 0 ? WindowPoint.Expired : comparison == 0 ? WindowPoint.Last : WindowPoint.Inside;
    }
}
