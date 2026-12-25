using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Optimization;

internal sealed class OptimizationPlan
{
    private sealed record Axis(string Name, ParameterRange Range, int Count,
        Action<TradeParams, JsonElement>? SetTrade, StrategyParameter? Parameter);

    private readonly List<Axis> _axes = [];
    public long Total { get; } = 1;
    public string[] Names => _axes.Select(a => a.Name).ToArray();
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public OptimizationPlan(OptimizationSettings settings, IStrategy strategy)
    {
        var parameters = strategy.GetParameters().ToDictionary(p => p.Key);
        foreach (var (key, range) in settings.StrategyParameters)
        {
            if (!parameters.TryGetValue(key, out var parameter))
                throw new InvalidDataException($"Unknown or inactive strategy parameter: {key}");
            _axes.Add(new(key, range, range.Count(key), null, parameter));
        }
        foreach (var (key, range) in settings.TradeParams)
            _axes.Add(new("TradeParams." + key, range, range.Count(key), Setter(key), null));

        if (_axes.Count == 0)
            throw new InvalidDataException("No optimization parameters.");
        foreach (var axis in _axes)
            Total = checked(Total * axis.Count);
    }

    // Özellik yolu yalnızca plan kurulurken çözülür.
    private static Action<TradeParams, JsonElement> Setter(string key)
    {
        var target = Expression.Parameter(typeof(TradeParams));
        Expression member = target;
        foreach (string part in key.Split('.'))
        {
            var property = member.Type.GetProperty(part)
                ?? throw new InvalidDataException($"Unknown TradeParams field: {key}");
            member = Expression.Property(member, property);
        }
        var type = member.Type;
        if (!(type.IsEnum || type == typeof(int) || type == typeof(bool) ||
              type == typeof(double) || type == typeof(double?)))
            throw new InvalidDataException($"Unsupported TradeParams field: {key}");
        var value = Expression.Parameter(typeof(object));
        var assign = Expression.Assign(member, Expression.Convert(value, type));
        var write = Expression.Lambda<Action<TradeParams, object>>(assign, target, value).Compile();
        return (trade, input) =>
        {
            write(trade, input.Deserialize(type, Options) ?? throw new InvalidDataException(key));
            if (key == "Signals.TakeProfitEnabled") trade.TakeProfit.Enabled = trade.Signals.TakeProfitEnabled;
            if (key == "Signals.StopLossEnabled") trade.StopLoss.Enabled = trade.Signals.StopLossEnabled;
        };
    }

    public JsonElement[] Values(long number)
    {
        var values = new JsonElement[_axes.Count];
        long index = number - 1;
        for (int i = _axes.Count - 1; i >= 0; i--)
        {
            var axis = _axes[i];
            values[i] = axis.Range.At((int)(index % axis.Count));
            index /= axis.Count;
        }
        return values;
    }

    public string Apply(SingleTrader trader, StrategyBase strategy, AppSettings profile, JsonElement[] values,
        bool estimateOnly = false)
    {
        var args = profile.StrategyArgs.EnumerateObject().ToDictionary(x => x.Name, x => x.Value);
        var trade = profile.TradeParams.Copy();
        string reason = "";
        for (int i = 0; i < values.Length; i++)
        {
            var axis = _axes[i];
            if (axis.SetTrade != null)
                axis.SetTrade(trade, values[i]);
            else if (axis.Parameter!.Accepts(values[i]))
                args[axis.Name] = values[i];
            else
                reason = $"Invalid {axis.Name}";
        }
        if (reason.Length == 0)
        {
            strategy.Arguments = JsonSerializer.SerializeToElement(args);
            try { trader.SetTradeParams(trade); }
            catch (InvalidDataException ex) { reason = ex.Message; }
            if (reason.Length == 0)
            {
                trader.SetStrategy(strategy);
                if (!estimateOnly)
                    trader.Reset();
                if (!strategy.IsValidParameterCombination())
                    reason = "IsValidParameterCombination=false";
            }
        }
        return reason;
    }
}
