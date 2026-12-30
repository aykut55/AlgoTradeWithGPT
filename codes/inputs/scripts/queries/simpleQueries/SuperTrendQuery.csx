using AlgoTrade.Core.Trading.Strategies;

public sealed class SuperTrendQuery : QueryBase<TrendQueryParameters>
{
    #region Identity
    public override QuerySchema Schema { get; } = new(new("SuperTrend", "SuperTrend"), new("Direction", "Direction"));
    #endregion

    #region Fields
    private ReadOnlyMemory<double> line, direction;
    #endregion

    #region Lifecycle
    protected override void OnReset() => line = direction = default;
    protected override void OnInit(QueryIndicators indicators)
    {
        var p = Parameters;
        (line, direction) = indicators.SuperTrend(p.Period, p.Multiplier);
    }
    protected override QueryResult OnStep(in QueryContext context) => Turn(context);
    protected override void OnTerminate() => OnReset();
    #endregion

    #region Filters
    // Gün, saat ve seans filtreleri QueryBase üzerinden uygulanır.
    #endregion

    #region Query Logic
    private QueryResult Turn(in QueryContext context)
    {
        int i = context.Index;
        double current = direction.Span[i];
        double previous = i == 0 ? 0 : direction.Span[i - 1];
        return Evaluate(context, Parameters.Period, line.Span[i], current,
            Parameters.BuyModeIndex == 0 && EntryConditions.TrendTurn(previous, current, true),
            Parameters.SellModeIndex == 0 && EntryConditions.TrendTurn(previous, current, false));
    }
    #endregion

    #region Parameters
    public override bool IsValidParameterCombination()
    {
        var p = Parameters;
        return p.Valid(0) && p.Period is >= 1 and <= 10000 && p.Multiplier is >= 0.001 and <= 1000;
    }
    #endregion

    #region Indicators & Plots
    #endregion
}

return new SuperTrendQuery();
