using AlgoTrade.Core.Trading.Strategies;

public sealed class SimpleQuery : LineQuery<SimpleQueryParameters>
{
    #region Identity
    public override QuerySchema Schema { get; } = new(new("FastMA", "FastMA"), new("SlowMA", "SlowMA"));
    #endregion

    #region Fields

    #endregion

    #region Lifecycle
    protected override void OnReset() => base.OnReset();
    protected override void OnInit(QueryIndicators indicators)
    {
        var p = Parameters;
        Price = indicators.Prices(p.PriceSource);
        Average = indicators.Average(p.PriceSource, p.Method(p.FastMaType), p.FastEmaPeriod);
        Line = indicators.Average(p.PriceSource, p.Method(p.SlowMaType), p.SlowEmaPeriod);
    }
    protected override QueryResult OnStep(in QueryContext context) => Match(context, Parameters.SlowEmaPeriod, false);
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
        _ = p.Method(p.FastMaType);
        _ = p.Method(p.SlowMaType);
        return p.ValidLine() && p.FastEmaPeriod > 0 && p.FastEmaPeriod < p.SlowEmaPeriod && p.SlowEmaPeriod <= 10000;
    }
    #endregion

    #region Indicators & Plots
    #endregion
}

return new SimpleQuery();
