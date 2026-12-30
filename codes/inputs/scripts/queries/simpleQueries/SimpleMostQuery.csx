using AlgoTrade.Core.Trading.Strategies;

public sealed class SimpleMostQuery : LineQuery<MostQueryParameters>
{
    #region Identity
    public override QuerySchema Schema { get; } = new(new("Exmov", "Exmov"), new("MOST", "MOST"));
    #endregion

    #region Fields

    #endregion

    #region Lifecycle
    protected override void OnReset() => base.OnReset();
    protected override void OnInit(QueryIndicators indicators)
    {
        var p = Parameters;
        Price = indicators.Prices(p.PriceSource);
        (Line, Average) = indicators.Most(p.Period, p.Percent, p.MostMaMethod, p.PriceSource);
    }
    protected override QueryResult OnStep(in QueryContext context) => Match(context, Parameters.Period, true);
    protected override void OnTerminate() => OnReset();
    #endregion

    #region Filters
    // Gün, saat ve seans filtreleri QueryBase üzerinden uygulanır.
    #endregion

    #region Query Logic
    #endregion

    #region Parameters
    public override bool IsValidParameterCombination()
    {
        var p = Parameters;
        return p.ValidLine() && p.Period is >= 1 and <= 1000000 && double.IsFinite(p.Percent)
            && p.Percent > 0 && p.BandThreshold > 0 && p.ConfirmBars <= 1000000
            && p.SlopeLookback <= 1000000 && p.RetestLookback <= 1000000;
    }
    #endregion

    #region Indicators & Plots
    #endregion
}

return new SimpleMostQuery();
