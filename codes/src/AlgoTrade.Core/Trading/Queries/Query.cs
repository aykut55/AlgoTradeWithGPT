using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Queries;

// Emir fiyatını belirleyen TradeParams.ExecutionMode ile karıştırılmamalı.
public enum TraderRunMode { StrategyOnly, QueryOnly, StrategyAndQuery }
[Flags]
public enum QueryDirection { None = 0, Buy = 1, Sell = 2, Mixed = Buy | Sell, Neutral = 4 }

public readonly record struct QueryContext(int Index, StockData Bar, bool IsFirst, bool IsLast,
    TradeSignals? StrategySignal, TradeSignals? AppliedCommand);

public sealed record QueryColumn(string Name, string Label);
public sealed record QuerySchema(QueryColumn First, QueryColumn Second);

public readonly record struct QueryResult(bool Ready, QueryDirection Direction, string Reason,
    double First, double Second)
{
    public bool Matched => Ready && Direction != QueryDirection.None;
}

public readonly record struct QueryRow(int Index, DateTime Time, double Close, QueryResult Result,
    TradeSignals? StrategySignal, TradeSignals? AppliedCommand);

public sealed record QuerySummary(string Alias, QuerySchema Schema, int Bars, int ReadyBars, int Matches,
    QueryRow? FirstMatch, QueryRow? LastMatch, QueryRow? LastBar)
{
    public double? MatchPercent => ReadyBars == 0 ? null : 100.0 * Matches / ReadyBars;
    public int? BarsSinceMatch => LastBar.HasValue && LastMatch.HasValue
        ? LastBar.Value.Index - LastMatch.Value.Index : null;
    public bool LastBarMatched => LastBar.HasValue && LastBar.Value.Result.Matched;
}

public interface IQuery
{
    string Alias { get; }
    void Configure(string alias, JsonElement args);
    QuerySchema Schema { get; }
    void Reset();
    void Init(QueryIndicators indicators);
    QueryResult Run(in QueryContext context);
    void Terminate();
    JsonElement GetParameters();
    bool IsValidParameterCombination();
}

public abstract class QueryBase<T> : IQuery where T : QueryParameters, new()
{
    protected T Parameters { get; private set; } = new();
    public string Alias { get; private set; } = "";
    public abstract QuerySchema Schema { get; }
    private bool initialized;
    private int minutes;

    public void Configure(string alias, JsonElement args)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        if (initialized) throw new InvalidOperationException("Etkin sorgu değiştirilemez.");
        Alias = alias;
        Parameters = args.Deserialize<T>(QueryManager.Options) ?? throw new InvalidDataException(alias);
        if (!IsValidParameterCombination()) throw new InvalidDataException($"Geçersiz sorgu parametreleri: {alias}");
    }

    public JsonElement GetParameters() => JsonSerializer.SerializeToElement(Parameters, QueryManager.Options);
    public abstract bool IsValidParameterCombination();
    public void Reset()
    {
        initialized = false;
        OnReset();
    }

    public void Init(QueryIndicators indicators)
    {
        Reset();
        if (!IsValidParameterCombination()) throw new InvalidDataException($"Geçersiz sorgu: {Alias}");
        minutes = indicators.Minutes;
        OnInit(indicators);
        initialized = true;
    }

    public QueryResult Run(in QueryContext context)
    {
        if (!initialized) throw new InvalidOperationException("Sorgu başlatılmadı.");
        var result = OnStep(context);
        if (result.Matched)
        {
            var filter = Parameters.Filter;
            var time = context.Bar.DateTime;
            var block = filter.IsSessionEnd(time, time.AddMinutes(minutes))
                ? EntryBlockReason.EndOfSession : filter.CheckTime(time);
            if (block != EntryBlockReason.None)
                result = result with { Direction = QueryDirection.None, Reason = block.ToString() };
        }
        return result;
    }

    public void Terminate()
    {
        if (initialized)
        {
            initialized = false;
            OnTerminate();
        }
    }

    protected QueryResult Evaluate(in QueryContext bar, int first, double a, double b, bool buy, bool sell)
    {
        bool ready = bar.Index >= first && double.IsFinite(a) && double.IsFinite(b);
        var direction = QueryDirection.None;
        if (ready && bar.Index >= Parameters.FirstSignalBarIndex)
        {
            if (buy && Parameters.BuyEnabled) direction |= QueryDirection.Buy;
            if (sell && Parameters.SellEnabled) direction |= QueryDirection.Sell;
        }
        string reason = !ready ? "Warmup" : bar.Index < Parameters.FirstSignalBarIndex ? "FirstSignalBarIndex"
            : direction switch { QueryDirection.Buy => "AL", QueryDirection.Sell => "SAT",
                QueryDirection.Mixed => "AL+SAT", _ => "NoMatch" };
        return new(ready, direction, reason, double.IsFinite(a) ? a : 0, double.IsFinite(b) ? b : 0);
    }

    protected abstract void OnReset();
    protected abstract void OnInit(QueryIndicators indicators);
    protected abstract QueryResult OnStep(in QueryContext context);
    protected virtual void OnTerminate() => OnReset();
}

// Sorgu yalnızca okuma görünümü alır. Ortak gösterge dizileri ve hesap durumu dışarı verilmez.
public sealed class QueryIndicators(IndicatorManager indicators, string period = "")
{
    internal Data.LoadedStockData Data { get; init; } = AlgoTrade.Core.Data.LoadedStockData.Empty;
    internal IndicatorManager Manager => indicators;
    public int Minutes { get; } = int.TryParse(period, out int n) && n is > 0 and < 1440 ? n : 0;
    public ReadOnlyMemory<double> Prices(Indicators.Base.PriceSource source) =>
        indicators.Trend.ResolvePriceSource(source);

    public ReadOnlyMemory<double> Average(Indicators.Base.PriceSource source, Indicators.Base.MAMethod method, int period) =>
        indicators.MA.Calculate(indicators.Trend.ResolvePriceSource(source), method, period);

    public (ReadOnlyMemory<double> Line, ReadOnlyMemory<double> Average) Most(int period, double percent,
        Indicators.Base.MAMethod method, Indicators.Base.PriceSource source)
    {
        var (line, average) = indicators.Trend.MOST(period, percent, method, source);
        return (line, average);
    }

    public (ReadOnlyMemory<double> Line, ReadOnlyMemory<double> Direction) SuperTrend(int period, double multiplier)
    {
        var result = indicators.Trend.SuperTrend(period, multiplier);
        return (result.SuperTrend, Array.ConvertAll(result.Direction, x => (double)x));
    }
}
