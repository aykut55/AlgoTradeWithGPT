namespace AlgoTrade.Core.Trading.Traders;

public sealed partial class TraderLists
{
    // Üç sonuç serisi için yalnızca o ana kadarki en yüksek brüt equity değerini sakla.
    private readonly List<double> _peaks = new();

    public bool IsFinalized { get; private set; }
    public IReadOnlyList<double> GrossDrawdownAmountList { get; }                      // Brüt özsermayenin zirvesinden düşüş tutarı.
    public IReadOnlyList<double> GrossDrawdownPercentList { get; }                     // Brüt özsermaye düşüşünün zirveye oranı (%).
    public IReadOnlyList<double> NormalizedGrossEquityList { get; }                    // Başlangıç değeri 100 olan brüt özsermaye.

    public double CumulativeReturnPercent { get; private set; }
    public double MaxDrawdownAmount { get; private set; }
    public double MaxDrawdownPercent { get; private set; }

    private void ResetFinalLists()
    {
        _peaks.Clear();
        IsFinalized = false;
        CumulativeReturnPercent = 0;
        MaxDrawdownAmount = 0;
        MaxDrawdownPercent = 0;
    }

    internal void FinalizeLists()
    {
        if (!IsFinalized && BarCount > 0)
        {
            _peaks.EnsureCapacity(BarCount);
            double peak = _capital;

            for (int i = FirstBarIndex; i <= LastBarIndex; i++)
            {
                double balance = GrossEquityAmountList[i];
                peak = Math.Max(peak, balance);
                _peaks.Add(peak);

                double drawdown = peak - balance;
                MaxDrawdownAmount = Math.Max(MaxDrawdownAmount, drawdown);
                MaxDrawdownPercent = Math.Max(MaxDrawdownPercent, Percent(drawdown, peak));
            }

            CumulativeReturnPercent = GrossReturnAmountPercentList[LastBarIndex];
            IsFinalized = true;
        }
    }
}
