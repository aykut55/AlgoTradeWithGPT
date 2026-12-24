namespace AlgoTrade.Core.Trading.Strategies;

public abstract partial class StrategyBase
{
    protected sealed record ExitParameters(
        int AmountStepStart,
        int AmountStepEnd,
        double AmountStepMultiplier,
        int PercentStepStart,
        int PercentStepEnd,
        double PercentStepMultiplier,
        double AmountCross,
        double PricePercent,
        double PnlAmount,
        double PnlPercent)
    {
        internal bool IsValid(int sign)
        {
            bool Steps(int start, int end, double multiplier) =>
                sign * (long)start > 0 && sign * ((long)end - start) > 0 &&
                multiplier > 0 && double.IsFinite(end * multiplier);
            bool Threshold(double value) => double.IsFinite(value) && sign * value > 0;

            return Steps(AmountStepStart, AmountStepEnd, AmountStepMultiplier) &&
                   Steps(PercentStepStart, PercentStepEnd, PercentStepMultiplier * 100) &&
                   Threshold(AmountCross) && Threshold(PricePercent) &&
                   Threshold(PnlAmount) && Threshold(PnlPercent);
        }
    }

    // Argümanlar strateji örneğinin girdisidir. Bar döngüsünde JSON okunmaz.
    private ExitParameters _profit = null!;
    private ExitParameters _loss = null!;
    protected ExitParameters TP => _profit ??= ReadExitParameters(true);
    protected ExitParameters SL => _loss ??= ReadExitParameters(false);

    private ExitParameters ReadExitParameters(bool profit)
    {
        string prefix = profit ? "TakeProfit" : "StopLoss";
        return new ExitParameters(
            GetArgument(prefix + "AmountStepStart", profit ? 5 : -1),
            GetArgument(prefix + "AmountStepEnd", profit ? 50 : -10),
            GetArgument(prefix + "AmountStepMultiplier", 1000.0),
            GetArgument(prefix + "PercentStepStart", profit ? 2 : -2),
            GetArgument(prefix + "PercentStepEnd", profit ? 10 : -10),
            GetArgument(prefix + "PercentStepMultiplier", 0.01),
            GetArgument(prefix + "AmountCross", profit ? 2000.0 : -1000.0),
            GetArgument(prefix + "PricePercent", profit ? 2.0 : -1.0),
            GetArgument(prefix + "PnlAmount", GetArgument((profit ? "KarAl" : "ZararKes") + "FiyatSeviyesi", profit ? 1000.0 : -500.0)),
            GetArgument(prefix + "PnlPercent", GetArgument((profit ? "KarAl" : "ZararKes") + "Yuzdesi", profit ? 3.0 : -2.0)));
    }

    // Grafik formunda yalnızca kullanılan yöntemin alanlarını göster.
    private static IEnumerable<StrategyParameter> ExitFields(ExitParameters p, bool profit, int mode)
    {
        string prefix = profit ? "TakeProfit" : "StopLoss";
        string label = profit ? "Kâr al" : "Zarar kes";
        switch (mode)
        {
            case 1:
                yield return new(prefix + "AmountStepStart", label + " Tutar ilk kademe", p.AmountStepStart);
                yield return new(prefix + "AmountStepEnd", label + " Tutar bitişi (hariç)", p.AmountStepEnd);
                yield return new(prefix + "AmountStepMultiplier", label + " Tutar çarpanı", p.AmountStepMultiplier);
                break;
            case 2:
                yield return new(prefix + "PercentStepStart", label + " Yüzde ilk kademe", p.PercentStepStart);
                yield return new(prefix + "PercentStepEnd", label + " Yüzde bitişi (hariç)", p.PercentStepEnd);
                yield return new(prefix + "PercentStepMultiplier", label + " Yüzde çarpanı", p.PercentStepMultiplier);
                break;
            case 3:
                yield return new(prefix + "AmountCross", label + " Tutar kesişimi", p.AmountCross);
                break;
            case 4:
                yield return new(prefix + "PricePercent", label + " Fiyat %", p.PricePercent);
                break;
            case 5:
                yield return new(prefix + "PnlAmount", label + " Pozisyon tutarı", p.PnlAmount);
                break;
            case 6:
                yield return new(prefix + "PnlPercent", label + " Pozisyon %", p.PnlPercent);
                break;
        }
    }

    public virtual IReadOnlyList<StrategyParameter> GetParameters()
    {
        var fields = new List<StrategyParameter>();
        if (HasTrader && IsExitManagedByStrategy)
        {
            if (Trader.Signals.TakeProfitEnabled && TradeParams.TakeProfit.Enabled)
                fields.AddRange(ExitFields(TP, true, takeProfitModeIndex));
            if (Trader.Signals.StopLossEnabled && TradeParams.StopLoss.Enabled)
                fields.AddRange(ExitFields(SL, false, stopLossModeIndex));
        }
        return fields;
    }

    public virtual bool IsValidParameterCombination() => TP.IsValid(1) && SL.IsValid(-1);
}
