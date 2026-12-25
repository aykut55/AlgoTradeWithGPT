using System.Globalization;
using System.Reflection;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Indicators.Base;

namespace AlgoTrade.Core.Trading.Indicators;

public sealed record IndicatorInput(string Name, string Type, string Value, string[] Choices);
public sealed record IndicatorDefinition(string Id, string Group, string Name, IndicatorInput[] Inputs, string[] Outputs);

/// <summary>Grafiğe açılan hesaplayıcılar ve bar bazlı çıktıları.</summary>
public static class IndicatorRegistry
{
    private sealed record Entry(PropertyInfo Group, MethodInfo Method, IndicatorDefinition Definition);
    private static readonly Dictionary<string, Entry> Entries = Discover();
    public static IReadOnlyList<IndicatorDefinition> Catalog { get; } =
        Entries.Values.Select(e => e.Definition).OrderBy(d => d.Group).ThenBy(d => d.Name).ToArray();

    private static Dictionary<string, Entry> Discover()
    {
        var entries = new Dictionary<string, Entry>();
        string[] groups = ["MA", "Trend", "Momentum", "Volatility", "VolumeInd", "PriceAction", "SupportResistance", "Utils"];
        foreach (string name in groups)
        {
            var group = typeof(IndicatorManager).GetProperty(name)!;
            var methods = group.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var method in methods)
            {
                if (method.IsSpecialName || method.Name is "Calculate" or "CalculateBulk" or "ResolvePriceSource")
                    continue;

                var type = method.ReturnType;
                string[] outputs = type == typeof(double[]) ? [method.Name] : type.GetProperties()
                    .Where(p => p.PropertyType == typeof(double[]) || p.PropertyType == typeof(bool[]) ||
                        p.PropertyType == typeof(int[]) || (method.Name == "FibonacciRetracement" && p.Name.StartsWith("Level_")))
                    .Select(p => p.Name).ToArray();
                if (method.Name == "DeMarkPivotPoints")
                    outputs = ["Pivot", "R1", "S1"];
                if (outputs.Length > 0)
                {
                    var inputs = method.GetParameters().Select(Input).ToArray();
                    if (name == "Utils" && method.Name is "HY" or "LY" or "HHLL")
                        inputs = [new("source", "PriceSource", "Close", Enum.GetNames<PriceSource>()), new("period", "Int32", "20", [])];
                    string id = name + "." + method.Name;
                    var definition = new IndicatorDefinition(id, name, method.Name, inputs, outputs);
                    entries.Add(id, new Entry(group, method, definition));
                }
            }
        }
        return entries;
    }

    private static IndicatorInput Input(ParameterInfo parameter)
    {
        string name = parameter.Name!;
        Type type = parameter.ParameterType;
        if (type == typeof(double[]))
            type = typeof(PriceSource);
        string[] choices = type.IsEnum ? Enum.GetNames(type) : type == typeof(bool) ? ["true", "false"] : [];
        string value = parameter.HasDefaultValue
            ? Convert.ToString(parameter.DefaultValue, CultureInfo.InvariantCulture)!
            : type == typeof(int) ? "20" : type == typeof(PriceSource) ? name switch
            {
                "high" or "hhv" => "High",
                "low" or "llv" => "Low",
                _ => "Close"
            } : "";
        if (type == typeof(bool))
            value = value.ToLowerInvariant();
        return new IndicatorInput(name, type.Name, value, choices);
    }

    public static double[][] Calculate(LoadedStockData data, string id, Dictionary<string, string> inputs, string[] outputs)
    {
        if (!Entries.TryGetValue(id, out var entry) || outputs.Length == 0 ||
            outputs.Distinct().Count() != outputs.Length || outputs.Except(entry.Definition.Outputs).Any() ||
            inputs.Keys.Except(entry.Definition.Inputs.Select(i => i.Name)).Any())
            throw new ArgumentException("Gösterge, parametre veya çıktı geçersiz.");

        using var manager = new IndicatorManager(data);
        var parameters = entry.Method.GetParameters();
        bool range = id is "Utils.HY" or "Utils.LY" or "Utils.HHLL";
        var args = new object[parameters.Length];
        for (int i = 0; i < args.Length; i++)
        {
            var field = entry.Definition.Inputs[i];
            string text = inputs.GetValueOrDefault(field.Name, field.Value);
            Type type = range && i == 1 ? typeof(int) : parameters[i].ParameterType;
            if (field.Choices.Length > 0 && !field.Choices.Contains(text))
                throw new ArgumentException($"Geçersiz seçim: {field.Name}");
            if (type == typeof(double[]))
                args[i] = manager.Trend.ResolvePriceSource(Enum.Parse<PriceSource>(text));
            else if (type.IsEnum)
                args[i] = Enum.Parse(type, text);
            else if (type == typeof(bool))
                args[i] = bool.Parse(text);
            else if (type == typeof(int) && int.TryParse(text, CultureInfo.InvariantCulture, out int n)
                && n >= 1 && n <= Math.Min(manager.BarCount, 10000))
                args[i] = n;
            else if (type == typeof(double) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
                && double.IsFinite(d))
                args[i] = d;
            else
                throw new ArgumentException($"Geçersiz değer: {field.Name}. Periyot bar sayısını ve 10000 değerini aşamaz.");
        }
        if (range)
        {
            var source = (double[])args[0];
            int period = (int)args[1];
            args[0] = id == "Utils.HHLL" ? manager.Utils.HHV(source, period) : source;
            args[1] = id == "Utils.HY" ? manager.Utils.HHV(source, period) : manager.Utils.LLV(source, period);
        }
        object result = entry.Method.Invoke(entry.Group.GetValue(manager), args)!;
        var values = new double[outputs.Length][];
        for (int i = 0; i < outputs.Length; i++)
        {
            object series = result is double[] ? result : result.GetType().GetProperty(outputs[i])!.GetValue(result)!;
            values[i] = series switch
            {
                double[] line => line,
                int[] integers => Array.ConvertAll(integers, x => (double)x),
                bool[] flags => Array.ConvertAll(flags, x => x ? 1d : 0d),
                double level => Enumerable.Repeat(level, manager.BarCount).ToArray(),
                _ => throw new InvalidOperationException($"Geçersiz seri: {outputs[i]}")
            };
            if (values[i].Length != manager.BarCount)
                throw new InvalidOperationException($"Seri uzunluğu uyuşmuyor: {outputs[i]}");
        }
        return values;
    }
}
