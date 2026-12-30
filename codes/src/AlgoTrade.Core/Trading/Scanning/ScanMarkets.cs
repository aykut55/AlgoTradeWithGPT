using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Scanning;

// Kısa listeler ve önceki AutoDiscover/List biçimi aynı seçime dönüşür.
internal sealed class ScanSelectionConverter : JsonConverter<ScanSelection>
{
    [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
    private sealed record Legacy(bool AutoDiscover, string[] List);

    public override ScanSelection Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        ScanSelection selection;
        if (reader.TokenType == JsonTokenType.StartArray)
        {
            var names = JsonSerializer.Deserialize<string[]>(ref reader, options)!;
            selection = names is ["*"] ? new(true, []) : new(false, names);
        }
        else
        {
            var old = JsonSerializer.Deserialize<Legacy>(ref reader, options)!;
            selection = new(old.AutoDiscover, old.List);
        }
        return selection;
    }

    public override void Write(Utf8JsonWriter writer, ScanSelection value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value.AutoDiscover ? new[] { "*" } : value.List, options);
}

internal static class ScanMarkets
{
    private static readonly Dictionary<string, string> Folders = new(StringComparer.OrdinalIgnoreCase)
    {
        ["BistHisse"] = "IMKBH", ["BistEndeks"] = "IMKBX", ["Viop"] = "VIP",
        ["FxParite"] = "FX", ["FxEndex"] = "DFN", ["FxMetal"] = "KIYM", ["Crypto"] = "CRP"
    };
    private static readonly string[] Contracts = ["ViopEndex", "ViopHisse", "ViopMetal", "ViopParite"];

    private static string Name(string key)
    {
        var names = Folders.Keys.Concat(Contracts);
        return names.FirstOrDefault(n => n.Equals(key, StringComparison.OrdinalIgnoreCase))
            ?? Folders.FirstOrDefault(p => p.Value.Equals(key, StringComparison.OrdinalIgnoreCase)).Key
            ?? throw new InvalidDataException($"Bilinmeyen tarama piyasası: {key}");
    }

    internal static string[] Selected(ScannerSettings settings)
    {
        var keys = settings.Markets ?? throw new InvalidDataException("Markets geçersiz.");
        if (keys.Length == 0 && !string.IsNullOrWhiteSpace(settings.Market)) keys = [settings.Market];
        if (keys.Length == 0) throw new InvalidDataException("Market veya Markets seçin.");
        string[] markets = keys.Length == 1 && string.Equals(keys[0], "All", StringComparison.OrdinalIgnoreCase)
            ? Folders.Keys.ToArray() : keys.Select(Name).Distinct().ToArray();
        return markets.Where(m => !markets.Contains("Viop") || !Contracts.Contains(m)).ToArray();
    }

    internal static ScanSeries[] Discover(AppSettings app, ScannerSettings settings)
    {
        var markets = Selected(settings);
        var changes = new Dictionary<string, ScanOverride>();
        foreach (var pair in settings.Overrides ?? throw new InvalidDataException("Overrides geçersiz."))
        {
            if (pair.Value == null || !changes.TryAdd(Name(pair.Key), pair.Value))
                throw new InvalidDataException($"Tekrarlı veya boş piyasa ayarı: {pair.Key}");
        }

        string root = app.DataDirectories["CsvFilesDir"];
        var resolve = AppConfigLoader.ScanMarketResolver(app);
        var result = new List<ScanSeries>();
        var seen = new HashSet<(string Market, string Symbol, string Period)>();
        // VİOP alt türlerine özel seçim varsa aileyi birer kez alt türlerine aç.
        if (markets.Contains("Viop") && Contracts.Any(changes.ContainsKey))
            markets = markets.SelectMany(x => x == "Viop" ? Contracts : new[] { x }).Distinct().ToArray();
        foreach (string market in markets)
        {
            bool contract = Contracts.Contains(market);
            string family = contract ? "Viop" : market;
            string folder = Folders[family];
            var symbols = settings.Symbols;
            var periods = settings.TimeFrames;
            var excludeSymbols = settings.ExcludeSymbols;
            var excludeFrames = settings.ExcludeTimeFrames;
            foreach (string key in new[] { family, market }.Distinct())
            {
                if (changes.TryGetValue(key, out var change))
                {
                    symbols = change.Symbols ?? symbols;
                    periods = change.TimeFrames ?? periods;
                    excludeSymbols = change.ExcludeSymbols ?? excludeSymbols;
                    excludeFrames = change.ExcludeTimeFrames ?? excludeFrames;
                }
            }
            foreach (var axis in new[] { symbols, periods })
            {
                if (axis == null || axis.List == null || axis.AutoDiscover != (axis.List.Length == 0))
                    throw new InvalidDataException($"{market} için [\"*\"] veya dolu bir liste kullanın.");
                foreach (string value in axis.List) ScanPlan.CheckPart(value);
            }
            string path = Path.Combine(root, folder);
            var cmp = StringComparer.OrdinalIgnoreCase;
            if (excludeSymbols == null || excludeFrames == null)
                throw new InvalidDataException($"{market} için hariç tutulanları liste olarak girin.");
            foreach (string value in excludeSymbols.Concat(excludeFrames)) ScanPlan.CheckPart(value);
            var blockedSymbols = excludeSymbols.ToHashSet(cmp);
            var blockedFrames = excludeFrames.Select(StockPeriod.Normalize).ToHashSet(cmp);
            IEnumerable<string> frames = periods.AutoDiscover
                ? Directory.Exists(path) ? Directory.EnumerateDirectories(path).Select(p => Path.GetFileName(p))
                    .Where(p => !p.StartsWith('_') && !p.StartsWith('.')).Order(cmp) : []
                : periods.List.Select(StockPeriod.Normalize).Distinct(cmp);
            foreach (var frame in frames)
            {
                string period = StockPeriod.Normalize(frame);
                if (blockedFrames.Contains(period)) continue;
                string dir = Path.Combine(path, frame);
                IEnumerable<string> names = symbols.AutoDiscover
                    ? Directory.Exists(dir) ? Directory.EnumerateFiles(dir, "*.csv")
                        .Select(f => Path.GetFileNameWithoutExtension(f)).Order(cmp) : []
                    : symbols.List.Distinct(cmp);
                foreach (string symbol in names)
                {
                    if (blockedSymbols.Contains(symbol)) continue;
                    ScanPlan.CheckPart(symbol);
                    var file = new FileInfo(Path.Combine(dir, symbol + ".csv"));
                    if (!file.Exists && periods.AutoDiscover) continue;
                    string id = family == "Viop" && (file.Exists || contract) ? resolve(symbol) : market;
                    if (contract && id != market) continue;
                    if (!seen.Add((id, symbol.ToUpperInvariant(), period)))
                        throw new InvalidDataException($"Tekrarlı tarama serisi: {id} / {symbol} / {period}");
                    result.Add(new(id, folder, symbol, period, file.FullName, file.Exists ? file.Length : -1,
                        file.Exists ? file.LastWriteTimeUtc.Ticks : 0));
                }
            }
        }
        return result.ToArray();
    }
}
