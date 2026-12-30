using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Queries;

public abstract class LineQuery<T> : QueryBase<T> where T : LineParameters, new()
{
    protected ReadOnlyMemory<double> Price, Average, Line;
    protected override void OnReset() => Price = Average = Line = default;

    protected QueryResult Match(in QueryContext context, int first, bool most)
    {
        int i = context.Index;
        bool buy = false, sell = false;
        if (i >= first && i >= Parameters.FirstSignalBarIndex)
        {
            buy = Test(context, Parameters.BuyModeIndex, true, most);
            sell = Test(context, Parameters.SellModeIndex, false, most);
        }
        return Evaluate(context, first, Average.Span[i], Line.Span[i], buy, sell);
    }

    private bool Test(in QueryContext context, int mode, bool buy, bool most) =>
        EntryConditions.Line(context.Index, buy, mode, most, context.Bar.Low, context.Bar.High,
            Price.Span, Average.Span, Line.Span, Parameters.BandThreshold, Parameters.RetestLookback,
            Parameters.ConfirmBars, Parameters.SlopeLookback);
}
