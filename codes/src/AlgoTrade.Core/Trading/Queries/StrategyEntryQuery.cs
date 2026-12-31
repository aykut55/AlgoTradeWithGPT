using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Queries;

public sealed record EntryQueryParameters : QueryParameters
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement> StrategyArguments { get; init; } = [];
}

// Ayrı hesap yalnızca StrategyBase bağlamını sağlar. İşlem hesaplarına veya emirlerine yazılmaz.
public class StrategyEntryQuery(string strategyName) : QueryBase<EntryQueryParameters>
{
    internal string StrategyName => strategyName;
    private readonly SingleTrader context = new();
    private KeyValuePair<string, double[]>[] plots = [];
    public override QuerySchema Schema => new(
        new("First", plots.Length > 0 ? plots[0].Key : "Close"),
        new("Second", plots.Length > 1 ? plots[1].Key : "Close"));

    internal void Bind(IStrategy strategy) => context.SetStrategy(strategy);

    public override bool IsValidParameterCombination() =>
        Parameters.Valid(7) && context.Strategy is StrategyBase && context.Strategy.IsValidParameterCombination();

    protected override void OnReset()
    {
        plots = [];
        context.Strategy.Reset();
    }

    protected override void OnInit(QueryIndicators indicators)
    {
        context.SetData(indicators.Data);
        context.SetIndicators(indicators.Manager);
        var signals = context.Signals;
        signals.BuyEnabled = Parameters.BuyEnabled;
        signals.SellEnabled = Parameters.SellEnabled;
        signals.BuyModeIndex = Parameters.BuyModeIndex;
        signals.SellModeIndex = Parameters.SellModeIndex;
        signals.FlatEnabled = signals.SkipEnabled = signals.TakeProfitEnabled = signals.StopLossEnabled = false;
        context.Strategy.Init(context.Data.Bars);
        plots = context.Strategy.GetPlotIndicators().Where(p => p.Value.Length == context.Data.Bars.Count).Take(2).ToArray();
    }

    protected override QueryResult OnStep(in QueryContext bar)
    {
        var raw = context.ReadEntry(bar);
        double a = plots.Length > 0 ? plots[0].Value[bar.Index] : bar.Bar.Close;
        double b = plots.Length > 1 ? plots[1].Value[bar.Index] : bar.Bar.Close;
        return Evaluate(bar, raw.HasValue ? 0 : int.MaxValue,
            double.IsFinite(a) ? a : 0, double.IsFinite(b) ? b : 0,
            raw == TradeSignals.Buy && Parameters.BuyModeIndex >= 0,
            raw == TradeSignals.Sell && Parameters.SellModeIndex >= 0);
    }

    protected override void OnTerminate()
    {
        context.Strategy.Terminate();
        // Özet şemasında adlar kalır, büyük diziler bırakılır.
        plots = plots.Select(p => KeyValuePair.Create(p.Key, Array.Empty<double>())).ToArray();
        context.SetData(Data.LoadedStockData.Empty);
    }
}
