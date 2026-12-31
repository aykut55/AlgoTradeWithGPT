using System.Text.Json;

namespace AlgoTrade.Core.Configuration;

// Her katmanı birleştirmeden önce dönüştür. Eski Args yeni profildeki aynı eşiği ezebilmeli.
internal static class ConfirmationNames
{
    private static string Current(string name) => name switch
    {
        "Adverse" => "LossConfirmationThreshold",
        "Favorable" => "ProfitConfirmationThreshold",
        "Buy.Adverse" => "Buy.LossConfirmationThreshold",
        "Buy.Favorable" => "Buy.ProfitConfirmationThreshold",
        "Sell.Adverse" => "Sell.LossConfirmationThreshold",
        "Sell.Favorable" => "Sell.ProfitConfirmationThreshold",
        _ => name
    };

    internal static JsonElement Normalize(JsonElement source, string field = "")
    {
        var result = source;
        if (source.ValueKind == JsonValueKind.Object)
        {
            var values = new Dictionary<string, JsonElement>();
            foreach (var property in source.EnumerateObject())
            {
                string key = Current(property.Name);
                string context = property.Name == "Values" && field is "Buy.Trigger" or "Sell.Trigger"
                    ? "Trigger" : key;
                if (!values.TryAdd(key, Normalize(property.Value, context)))
                    throw new InvalidDataException($"Teyit ayarı iki kez tanımlandı: {key}");
            }
            result = JsonSerializer.SerializeToElement(values);
        }
        else if (source.ValueKind == JsonValueKind.Array && field is "CustomFields" or "Trigger")
            result = JsonSerializer.SerializeToElement(source.EnumerateArray().Select(item => Normalize(item, field)));
        else if (source.ValueKind == JsonValueKind.String && field is "Trigger" or "CustomFields")
        {
            string value = source.GetString()!;
            string name = field == "CustomFields" ? Current(value) : value switch
            {
                "FirstReached" => "Both",
                "AdverseOnly" => "LossOnly",
                "FavorableOnly" => "ProfitOnly",
                _ => value
            };
            result = JsonSerializer.SerializeToElement(name);
        }
        return result;
    }
}
