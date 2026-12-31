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
    private sealed record Block(long End, int[] Counts, int[] First);
    private readonly List<Block> _blocks = [];
    public long Total { get; } = 1;
    public string[] Names => _axes.Select(a => a.Name).ToArray();
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    // Sabit değerleri bir kez ve yalnızca optimizasyona ait kopyaya uygula.
    internal static AppSettings PrepareProfile(AppSettings profile)
    {
        var settings = profile.Optimization;
        var args = profile.StrategyArgs.EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
        var trade = profile.TradeParams.Copy();
        foreach (var (name, value) in settings.FixedStrategyParameters)
        {
            if (settings.StrategyParameters.ContainsKey(name))
                throw new InvalidDataException($"Fixed and scanned strategy parameter: {name}");
            if (value.ValueKind is JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Null)
                throw new InvalidDataException($"Expected a scalar FixedStrategyParameters value: {name}");
            args[name] = value;
        }
        foreach (var (name, value) in settings.FixedTradeParams)
        {
            if (settings.TradeParams.ContainsKey(name))
                throw new InvalidDataException($"Fixed and scanned TradeParams field: {name}");
            try
            {
                Setter(name)(trade, value);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Invalid FixedTradeParams value: {name} = {value}", ex);
            }
        }
        return profile with
        {
            StrategyArgs = settings.FixedStrategyParameters.Count == 0 ? profile.StrategyArgs : JsonSerializer.SerializeToElement(args),
            TradeParams = trade
        };
    }

    public OptimizationPlan(OptimizationSettings settings, IStrategy strategy, JsonElement inheritedArgs)
    {
        var parameters = strategy.GetParameters().ToDictionary(p => p.Key);
        foreach (var (key, value) in settings.FixedStrategyParameters)
        {
            // MaType gibi ortak varsayılanlar strateji argümanıdır, tarama ekseni olmayabilir.
            bool valid = parameters.TryGetValue(key, out var field)
                ? field.Accepts(value)
                : inheritedArgs.TryGetProperty(key, out var original) &&
                  (original.ValueKind == value.ValueKind ||
                   (original.ValueKind is JsonValueKind.True or JsonValueKind.False &&
                    value.ValueKind is JsonValueKind.True or JsonValueKind.False));
            if (!valid)
                throw new InvalidDataException($"Unknown or invalid fixed strategy parameter: {key} = {value}");
        }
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
        if (strategy is ConfirmationStrategy)
        {
            BuildConfirmationBlocks(parameters);
            Total = _blocks[^1].End;
        }
        else
        {
            foreach (var axis in _axes)
                Total = checked(Total * axis.Count);
        }
    }

    // Her tetikleyici çifti için yalnız etkin eşikleri çarp. Aday numarası devam ve replay için kararlıdır.
    private void BuildConfirmationBlocks(Dictionary<string, StrategyParameter> parameters)
    {
        foreach (var axis in _axes)
        {
            int checks = axis.Range.Values != null ? axis.Count : Math.Min(axis.Count, 2);
            for (int i = 0; i < checks; i++)
                if (!axis.Parameter!.Accepts(axis.Range.At(i)))
                    throw new InvalidDataException($"Geçersiz teyit değeri: {axis.Name}");
            if (!axis.Parameter!.Accepts(axis.Range.At(axis.Count - 1)))
                throw new InvalidDataException($"Geçersiz teyit aralığı: {axis.Name}");
        }

        string[] Modes(string key)
        {
            var axis = _axes.Find(a => a.Name == key);
            var modes = axis == null ? new[] { (string)parameters[key].Value }
                : axis.Range.Values!.Select(v => v.GetString()!).ToArray();
            if (modes.Distinct().Count() != modes.Length)
                throw new InvalidDataException($"Tekrarlanan tetikleyici: {key}");
            return modes;
        }

        string[] buys = Modes("Buy.Trigger"), sells = Modes("Sell.Trigger");
        long end = 0;
        for (int buy = 0; buy < buys.Length; buy++)
        for (int sell = 0; sell < sells.Length; sell++)
        {
            int[] counts = new int[_axes.Count], first = new int[_axes.Count];
            long size = 1;
            for (int i = 0; i < counts.Length; i++)
            {
                var axis = _axes[i];
                var parts = axis.Name.Split('.');
                bool isBuy = parts[0] == "Buy";
                string mode = isBuy ? buys[buy] : sells[sell];
                bool trigger = parts[1] == "Trigger";
                bool inactive = (mode == "LossOnly" && parts[1] == "ProfitConfirmationThreshold") ||
                    (mode == "ProfitOnly" && parts[1] == "LossConfirmationThreshold");
                counts[i] = trigger || inactive ? 1 : axis.Count;
                if (trigger) first[i] = isBuy ? buy : sell;
                size = checked(size * counts[i]);
            }
            end = checked(end + size);
            _blocks.Add(new(end, counts, first));
        }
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
              type == typeof(double) || type == typeof(double?) || type == typeof(TimeOnly)))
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
        int block = _blocks.FindIndex(b => number <= b.End);
        if (block > 0) index -= _blocks[block - 1].End;
        for (int i = _axes.Count - 1; i >= 0; i--)
        {
            var axis = _axes[i];
            int count = block < 0 ? axis.Count : _blocks[block].Counts[i];
            int first = block < 0 ? 0 : _blocks[block].First[i];
            values[i] = axis.Range.At(first + (int)(index % count));
            index /= count;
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
