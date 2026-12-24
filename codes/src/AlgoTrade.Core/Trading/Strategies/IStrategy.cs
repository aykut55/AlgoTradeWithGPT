using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

// Aynı panel adını taşıyan seriler ortak eksende çizilir. Sinyal çizimi emir üretmez.
public sealed record StrategyPlot(string Panel, string Name, double[] Values, bool IsSignal = false);

// Value ilk koşumdaki değerdir. Türü grafik formunun giriş türünü belirler.
public sealed record StrategyParameter(string Key, string Label, object Value,
    double? Min = null, double? Max = null, string[]? Choices = null, int? AverageIndex = null)
{
    public bool Accepts(System.Text.Json.JsonElement input)
    {
        bool valid = Value switch
        {
            int => input.ValueKind == System.Text.Json.JsonValueKind.Number && input.TryGetInt32(out int i)
                && i >= (Min ?? int.MinValue) && i <= (Max ?? int.MaxValue),
            double => input.ValueKind == System.Text.Json.JsonValueKind.Number && input.TryGetDouble(out double d)
                && double.IsFinite(d) && d >= (Min ?? double.MinValue) && d <= (Max ?? double.MaxValue),
            bool => input.ValueKind is System.Text.Json.JsonValueKind.True or System.Text.Json.JsonValueKind.False,
            string => input.ValueKind == System.Text.Json.JsonValueKind.String && Choices != null && Choices.Contains(input.GetString()),
            _ => false
        };
        return valid;
    }
}

public interface IStrategy
{
    bool IsValidParameterCombination() => true;
    Dictionary<string, double[]> GetPlotIndicators() => new();
    IReadOnlyList<StrategyPlot> GetPlotSeries() => [];
    IReadOnlyList<StrategyParameter> GetParameters() => [];
    void Reset();
    void Init(IReadOnlyList<StockData> bars);
    TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar);
    void Terminate();
}

// CSX stratejileri sahiplik ve bağlantı temizliğini tekrar yazmadan Trader'a erişir.
public abstract class StrategyBase : IStrategy
{
    private Trader _owner = null!;
    internal string ScriptSource { get; set; } = "";
    internal System.Text.Json.JsonElement Arguments { get; set; }

    protected int buyModeIndex => Trader.Signals.BuyModeIndex;
    protected int sellModeIndex => Trader.Signals.SellModeIndex;
    protected int takeProfitModeIndex => Trader.Signals.TakeProfitModeIndex;
    protected int stopLossModeIndex => Trader.Signals.StopLossModeIndex;
    protected int flatModeIndex => Trader.Signals.FlatModeIndex;
    protected int skipModeIndex => Trader.Signals.SkipModeIndex;

    protected int dayFilterModeIndex => Trader.Signals.DayFilterModeIndex;
    protected int timeFilterModeIndex => Trader.Signals.TimeFilterModeIndex;
    protected int sessionEndFilterModeIndex => Trader.Signals.SessionEndFilterModeIndex;
    protected int longFilterModeIndex => Trader.Signals.LongFilterModeIndex;
    protected int shortFilterModeIndex => Trader.Signals.ShortFilterModeIndex;

    protected T GetArgument<T>(string name, T fallback)
    {
        T value = fallback;
        if (Arguments.ValueKind == System.Text.Json.JsonValueKind.Object && Arguments.TryGetProperty(name, out var arg))
            value = System.Text.Json.JsonSerializer.Deserialize<T>(arg)
                ?? throw new InvalidDataException($"Strategy argument '{name}' cannot be null.");
        return value;
    }

    public SingleTrader Trader => _owner as SingleTrader
        ?? throw new InvalidOperationException("This strategy is not attached to a SingleTrader.");

    // Yalnızca sinyal üretir. Emri uygulama ve fiyat seçimi SingleTrader'a aittir.
    protected static TradeSignals Al() => TradeSignals.Buy;
    protected static TradeSignals Sat() => TradeSignals.Sell;
    protected static TradeSignals FlatOl() => TradeSignals.Flat;
    protected static TradeSignals PasGec() => TradeSignals.Skip;
    protected static TradeSignals KarAl() => TradeSignals.TakeProfit;
    protected static TradeSignals ZararKes() => TradeSignals.StopLoss;

    protected TradeParams TradeParams => Trader.TradeParams;
    protected Position Position => Trader.Position;
    protected StockData CurrentBar => Trader.CurrentBar;
    protected TradeFilter TradeFilter => TradeParams.TradeFilter;
    protected TakeProfitStopLoss TakeProfitStopLoss => Trader.TakeProfitStopLoss;
    protected bool IsExitManagedByStrategy => TradeParams.ExitManagementMode == ManagementMode.Strategy;
    protected bool IsFilterManagedByStrategy => TradeParams.FilterManagementMode == ManagementMode.Strategy;

    protected IndicatorManager Indicators => Trader.Indicators;
    protected IndicatorManager GetIndicators(string symbol, string period) => Trader.GetIndicators(symbol, period);

    // Paylaşılan diziler yalnızca okunur. Değiştirmesi gereken strateji kendi kopyasını alır.
    protected double[] Opens => Indicators.Opens;
    protected double[] Highs => Indicators.Highs;
    protected double[] Lows => Indicators.Lows;
    protected double[] Closes => Indicators.Closes;

    internal void Attach(Trader owner)
    {
        if (_owner != null && !ReferenceEquals(_owner, owner))
            throw new InvalidOperationException($"Strategy already belongs to trader #{_owner.Id}.");

        _owner = owner;
    }

    internal void Detach()
    {
        _owner = null!;
    }

    // Yalnızca yeni girişte çağrılır. Ters işlemde mevcut pozisyonun kapanmasını engellemez.
    public virtual bool AllowEntry(PositionType direction, DateTime executionTime) => true;
    public virtual bool ShouldCloseSession(DateTime barOpen, DateTime barClose) => false;

    // Optimizasyon, Init çağırmadan önce parametreleri sınayabilir.
    public virtual bool IsValidParameterCombination() => true;
    public virtual Dictionary<string, double[]> GetPlotIndicators() => new();
    public virtual IReadOnlyList<StrategyPlot> GetPlotSeries() => [];
    public virtual IReadOnlyList<StrategyParameter> GetParameters() => [];

    public abstract void Reset();
    public abstract void Init(IReadOnlyList<StockData> bars);
    public abstract TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar);
    public abstract void Terminate();
}

internal sealed class EmptyStrategy : IStrategy
{
    public static EmptyStrategy Instance { get; } = new();

    public void Reset() { }
    public void Init(IReadOnlyList<StockData> bars) { }
    public TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar) => TradeSignals.None;
    public void Terminate() { }
}
