using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

public abstract partial class StrategyBase
{
    // Ortak çıkış seçimi. İki mod da 0 ise mevcut bar içi önceliği Evaluate belirler.
    protected TradeSignals EvaluateConfiguredExit(int barIndex, bool useProfileTarget = true)
    {
        int tp = useProfileTarget && Trader.Signals.TakeProfitEnabled ? takeProfitModeIndex : -1;
        int sl = Trader.Signals.StopLossEnabled ? stopLossModeIndex : -1;
        TradeSignals signal = TradeSignals.None;
        if (tp == 0 || sl == 0)
        {
            var decision = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams,
                checkTakeProfit: tp == 0, checkStopLoss: sl == 0);
            if (decision.HasValue)
                signal = decision.Value.Signal;
        }

        if (signal == TradeSignals.None)
        {
            bool takeProfit = tp switch
            {
                1 => TakeProfitAmountSteps(TP.AmountStepStart, TP.AmountStepEnd, TP.AmountStepMultiplier),
                2 => TakeProfitPercentSteps(TP.PercentStepStart, TP.PercentStepEnd, TP.PercentStepMultiplier),
                3 => TakeProfitAmountCross(TP.AmountCross),
                4 => TakeProfitPricePercent(TP.PricePercent),
                5 => TakeProfitByPnlAmount(TP.PnlAmount),
                6 => TakeProfitByPnlPercent(TP.PnlPercent),
                _ => false
            };
            bool stopLoss = sl switch
            {
                1 => StopLossAmountSteps(SL.AmountStepStart, SL.AmountStepEnd, SL.AmountStepMultiplier),
                2 => StopLossPercentSteps(SL.PercentStepStart, SL.PercentStepEnd, SL.PercentStepMultiplier),
                3 => StopLossAmountCross(SL.AmountCross),
                4 => StopLossPricePercent(SL.PricePercent),
                5 => StopLossByPnlAmount(SL.PnlAmount),
                6 => StopLossByPnlPercent(SL.PnlPercent),
                _ => false
            };
            if (takeProfit)
                signal = TradeSignals.TakeProfit;
            else if (stopLoss)
                signal = TradeSignals.StopLoss;
        }
        return signal;
    }

    protected bool TakeProfitAmountSteps(int start, int end, double multiplier) =>
        CrossSteps(TradeSignals.TakeProfit, ExitMode.Amount, start, end, multiplier);

    protected bool StopLossAmountSteps(int start, int end, double multiplier) =>
        CrossSteps(TradeSignals.StopLoss, ExitMode.Amount, start, end, multiplier);

    protected bool TakeProfitPercentSteps(int start, int end, double multiplier) =>
        CrossSteps(TradeSignals.TakeProfit, ExitMode.Percent, start, end, multiplier * 100);

    protected bool StopLossPercentSteps(int start, int end, double multiplier) =>
        CrossSteps(TradeSignals.StopLoss, ExitMode.Percent, start, end, multiplier * 100);

    protected bool TakeProfitAmountCross(double threshold) =>
        CrossAmount(TradeSignals.TakeProfit, threshold);

    protected bool StopLossAmountCross(double threshold) =>
        CrossAmount(TradeSignals.StopLoss, threshold);

    protected bool TakeProfitPricePercent(double percent) =>
        CheckExit(TradeSignals.TakeProfit, ExitMode.Percent, percent, Position.UnrealizedProfitPercent > percent);

    protected bool StopLossPricePercent(double percent) =>
        CheckExit(TradeSignals.StopLoss, ExitMode.Percent, percent, Position.UnrealizedProfitPercent < percent);

    protected bool TakeProfitByPnlAmount(double amount) =>
        CheckExit(TradeSignals.TakeProfit, ExitMode.Amount, amount, Position.UnrealizedProfit >= amount);

    protected bool StopLossByPnlAmount(double amount) =>
        CheckExit(TradeSignals.StopLoss, ExitMode.Amount, amount, Position.UnrealizedProfit <= amount);

    protected bool TakeProfitByPnlPercent(double percent) =>
        CheckExit(TradeSignals.TakeProfit, ExitMode.Percent, percent, Position.UnrealizedProfitPercent >= percent);

    protected bool StopLossByPnlPercent(double percent) =>
        CheckExit(TradeSignals.StopLoss, ExitMode.Percent, percent, Position.UnrealizedProfitPercent <= percent);

    // Giriş barında önceki pozisyonun kârını taşımamak için sıfırdan başla.
    private double PreviousProfit(ExitMode mode)
    {
        int i = Trader.CurrentBarIndex;
        double previous = 0;
        if (i > 0 && i > Position.EntryBarIndex)
        {
            double points = (Closes[i - 1] - Position.EntryPrice) * (int)Position.Type;
            previous = mode == ExitMode.Amount
                ? points * Position.Quantity
                : Position.CalculatePercent(points, Position.EntryPrice);
        }
        return previous;
    }

    // Her iki yönde de kâr pozitif. Kademeli çıkışta yukarıdan aşağı kesiş aranır.
    private bool CrossSteps(TradeSignals signal, ExitMode mode, int start, int end, double multiplier)
    {
        int direction = signal == TradeSignals.TakeProfit ? 1 : -1;
        if (start * (long)direction <= 0 || ((long)end - start) * direction <= 0 ||
            !double.IsFinite(multiplier) || multiplier <= 0)
            throw new ArgumentException("Invalid exit steps.");

        double previous = PreviousProfit(mode);
        double current = mode == ExitMode.Amount ? Position.UnrealizedProfit : Position.UnrealizedProfitPercent;
        double threshold = start * multiplier;
        bool hit = false;
        if (current < previous && (direction > 0 ? previous >= threshold : current < threshold))
        {
            // İlk kesilen kademeyi bul. Aralık dışarıdan çok geniş verilebilir.
            long low = 0;
            long high = Math.Abs((long)end - start);
            while (low < high)
            {
                long mid = low + (high - low) / 2;
                double level = (start + direction * mid) * multiplier;
                if (direction > 0 ? level <= current : level > previous)
                    low = mid + 1;
                else
                    high = mid;
            }
            long step = start + direction * low;
            threshold = step * multiplier;
            hit = step != end && previous >= threshold && current < threshold;
        }
        return CheckExit(signal, mode, threshold, hit);
    }

    private bool CrossAmount(TradeSignals signal, double threshold)
    {
        double previous = PreviousProfit(ExitMode.Amount);
        double current = Position.UnrealizedProfit;
        bool hit = signal == TradeSignals.TakeProfit
            ? previous <= threshold && current > threshold
            : previous >= threshold && current < threshold;
        return CheckExit(signal, ExitMode.Amount, threshold, hit);
    }

    private bool CheckExit(TradeSignals signal, ExitMode mode, double threshold, bool hit)
    {
        if (!double.IsFinite(threshold) || (signal == TradeSignals.TakeProfit ? threshold <= 0 : threshold >= 0))
            throw new ArgumentOutOfRangeException(nameof(threshold));
        bool enabled = signal == TradeSignals.TakeProfit ? TradeParams.TakeProfit.Enabled : TradeParams.StopLoss.Enabled;
        return TakeProfitStopLoss.RecordCloseDecision(signal, Position, Trader.CurrentBarIndex, CurrentBar.Close,
            mode, threshold, Position.IsOpen && enabled && hit);
    }
}
