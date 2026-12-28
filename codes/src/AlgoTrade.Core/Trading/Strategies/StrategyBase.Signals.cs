using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

public abstract partial class StrategyBase
{
    // SimpleStrategies ailesinde saat denetimleri varsayılan olarak kapalıdır.
    protected void InitSignalWindow()
    {
        startTime = GetArgument("StartTime", new TimeOnly(10, 5));
        stopTime = GetArgument("StopTime", new TimeOnly(16, 45));
        triggerTime = GetArgument("TriggerTime", new TimeOnly(14, 7));
    }

    protected static bool CrossAbove(int i, double[] a, double[] b) =>
        i > 0 && a[i - 1] <= b[i - 1] && a[i] > b[i];

    protected static bool CrossBelow(int i, double[] a, double[] b) =>
        i > 0 && a[i - 1] >= b[i - 1] && a[i] < b[i];

    protected static bool CrossAbove(int i, double[] a, double level) =>
        i > 0 && a[i - 1] <= level && a[i] > level;

    protected static bool CrossBelow(int i, double[] a, double level) =>
        i > 0 && a[i - 1] >= level && a[i] < level;

    protected T ReadEnum<T>(string key, T fallback) where T : struct, Enum
    {
        string value = GetArgument(key, fallback.ToString());
        if (!Enum.TryParse<T>(value, true, out var result) || !Enum.IsDefined(result))
            throw new ArgumentException($"Invalid {key}: {value}");
        return result;
    }

    protected static void CheckSeries(int count, params (string Name, Array Values)[] series)
    {
        foreach (var (name, values) in series)
        {
            if (values == null || values.Length != count)
                throw new InvalidOperationException($"Seri uzunluğu uyuşmuyor. {name}, beklenen bar sayısı {count}.");
        }
    }

    // Özel filtreleri olan stratejiler ilk kararı ResolveSignals öncesinde bildirebilir.
    protected void CaptureRawStrategySignal(bool buy, bool sell, bool flat = false)
    {
        Trader.CaptureRawStrategySignal(flat ? FlatOl() : buy ? Al() : sell ? Sat() : TradeSignals.None);
    }

    // Özel giriş koşulları betikte kalır. Sinyal izinleri ve filtreler ortak uygulanır.
    protected TradeSignals ResolveSignals(int barIndex, bool buy, bool sell, bool flat = false,
        bool skip = false, double netTarget = 0)
    {
        CaptureRawStrategySignal(buy, sell, flat);
        var signals = Trader.Signals;
        buy &= signals.BuyEnabled && buyModeIndex >= 0;
        sell &= signals.SellEnabled && sellModeIndex >= 0;
        flat &= signals.FlatEnabled;
        skip &= signals.SkipEnabled;

        bool session = IsFilterManagedByStrategy && signals.SessionEndFilterEnabled &&
                       sessionEndFilterModeIndex == 0 && Trader.SessionEnded;
        bool day = !isWithinDayWindow || (IsFilterManagedByStrategy && !IsTradingDay(Trader.BarCloseTime));
        bool time = !isWithinTimeWindow || (IsFilterManagedByStrategy && !IsTradingTime(Trader.BarCloseTime));
        if (session || day || time)
        {
            buy = sell = false;
            flat = signals.FlatEnabled;
            Trader.ReportStrategyBlock(session ? EntryBlockReason.EndOfSession :
                day ? EntryBlockReason.Day : EntryBlockReason.Time);
        }
        else if (IsFilterManagedByStrategy && buy && longFilterModeIndex == 0 && !TradeParams.EnableLong)
        {
            buy = false;
            flat |= signals.FlatEnabled && Position.Type == PositionType.Short;
            Trader.ReportStrategyBlock(EntryBlockReason.LongDisabled);
        }
        else if (IsFilterManagedByStrategy && sell && shortFilterModeIndex == 0 && !TradeParams.EnableShort)
        {
            sell = false;
            flat |= signals.FlatEnabled && Position.Type == PositionType.Long;
            Trader.ReportStrategyBlock(EntryBlockReason.ShortDisabled);
        }

        TradeSignals result = TradeSignals.None;
        if (skip)
            result = PasGec();
        else if (flat)
            result = FlatOl();
        else
        {
            if (IsExitManagedByStrategy && Position.IsOpen)
            {
                if (netTarget > 0 && signals.TakeProfitEnabled && takeProfitModeIndex >= 0)
                {
                    // Hedef net tutardır. Çıkış komisyonu karar barının kapanışıyla tahmin edilir.
                    double costs = Position.EntryCommission +
                        TradeParams.CalculateCommission(Position.UnitCount, CurrentBar.Close);
                    if (TakeProfitByPnlAmount(netTarget + costs))
                        result = KarAl();
                }
                if (result == TradeSignals.None)
                    result = EvaluateConfiguredExit(barIndex, useProfileTarget: netTarget <= 0);
            }
            if (result == TradeSignals.None)
                result = buy ? Al() : sell ? Sat() : TradeSignals.None;
        }
        return result;
    }
}
