using System.Text.Json;


namespace AlgoTrade.Core.Configuration;

public sealed record SortRule(string Field, string Direction, int TopN = -1, bool Enabled = true);

public sealed record OptimizationSettings
{
    public string Id { get; init; } = "";
    public string Version { get; init; } = "";
    public string Side { get; init; } = "Both";
    internal Trading.Optimization.ConfirmationReference? Reference { get; init; }
    internal bool ConfirmedMultiple { get; init; }
    internal string DirectoryName => ConfirmedMultiple ? "confirmedMultipleOptimization"
        : Reference == null ? "optimization" : "confirmedOptimization";
    public bool RunOnAutomatic { get; init; }
    public string StartMode { get; init; } = "Auto";
    public long OptimizationFrom { get; init; } = 1;
    public long OptimizationTo { get; init; } = -1;
    public bool ParallelEnabled { get; init; }
    public int ThreadCount { get; init; } = 2;
    public bool ContinueOnError { get; init; } = true;
    public bool ShowProgress { get; init; } = true;
    public int ShowProgressEveryN { get; init; } = 1;
    public bool ShowProgressBar { get; init; } = true;
    public bool ShowElapsedTime { get; init; } = true;
    public bool ShowRemainingTime { get; init; } = true;
    public bool ShowEstimatedEndTime { get; init; } = true;
    public bool ShowAverageExecutionTime { get; init; } = true;
    public bool ShowMemoryUsage { get; init; } = true;
    public bool WriteRunLogs { get; init; }
    public bool ValidateTrader { get; init; }
    public bool SaveReports { get; init; }
    public bool ShowChart { get; init; }
    public bool SaveTxt { get; init; } = true;
    public bool SaveCsv { get; init; } = true;
    public bool SaveBinary { get; init; }
    public bool SaveReturnCurves { get; init; }
    public int ReturnCurveSampleCount { get; init; } = 512;
    public string[] ConsoleFields { get; init; } = [];
    public string[] CustomFields { get; init; } = [];
    public bool SavePerformanceLog { get; init; }
    public bool IncludeStatistics { get; init; }
    public string StatisticsProfile { get; init; } = "";
    internal string[] StatisticsFields { get; init; } = ["*"];
    public string[] ResultFields { get; init; } = [];
    public int SortEveryN { get; init; }
    public int SortIntervalSeconds { get; init; }
    public SortRule[] Sorting { get; init; } = [];
    public Dictionary<string, JsonElement> FixedStrategyParameters { get; init; } = [];
    public Dictionary<string, JsonElement> FixedTradeParams { get; init; } = [];
    public Dictionary<string, ParameterRange> StrategyParameters { get; init; } = [];
    public Dictionary<string, ParameterRange> TradeParams { get; init; } = [];

    internal IEnumerable<string> FixedHeaders()
    {
        if (FixedStrategyParameters.Count > 0)
            yield return "FixedStrategyParameters " + JsonSerializer.Serialize(FixedStrategyParameters);
        if (FixedTradeParams.Count > 0)
            yield return "FixedTradeParams " + JsonSerializer.Serialize(FixedTradeParams);
    }
}

public sealed record ParameterRange(decimal? Min, decimal? Max, decimal? Step, JsonElement[]? Values)
{
    internal int Count(string key)
    {
        int count;
        if (Values != null && Values.Length > 0 && Min == null && Max == null && Step == null)
            count = Values.Length;
        else if (Values == null && Min.HasValue && Max >= Min && Step > 0)
            count = checked((int)decimal.Floor((Max.Value - Min.Value) / Step.Value) + 1);
        else
            throw new InvalidDataException($"Invalid range {key}. Use Min/Max/Step or nonempty Values.");
        return count;
    }

    internal JsonElement At(int index)
    {
        JsonElement result;
        if (Values != null)
            result = Values[index];
        else
        {
            decimal number = Min!.Value + Step!.Value * index;
            result = number == decimal.Truncate(number) && number is >= int.MinValue and <= int.MaxValue
                ? JsonSerializer.SerializeToElement((int)number)
                : JsonSerializer.SerializeToElement(number);
        }
        return result;
    }
}

public static partial class AppConfigLoader
{
    internal static OptimizationSettings ReadConfirmedOptimization(AppSettings profile, Dictionary<string, byte[]> files, bool multiple = false)
    {
        string key = multiple ? "ConfirmedMultipleOptimizationConfig" : "ConfirmedOptimizationConfig";
        if (!profile.ConfigLinks.TryGetValue(key, out var link))
            throw new InvalidDataException($"{key} bulunamadı.");
        var settings = JsonSerializer.SerializeToElement(new { OptimizationConfig = link });
        var options = ReadOptimization(files, settings, profile.ConfigPath, confirmed: true);
        if (options.Id != "ConfirmationStrategy" || options.Side is not ("Both" or "BuyOnly" or "SellOnly") ||
            options.TradeParams.Count + options.FixedTradeParams.Count + options.FixedStrategyParameters.Count > 0)
            throw new InvalidDataException("Teyit OPT için ConfirmationStrategy, Side ve yalnız StrategyParameters kullanın.");
        if (options.CustomFields.Distinct().Count() != options.CustomFields.Length)
            throw new InvalidDataException("CustomFields içinde tekrarlanan sütun var.");
        foreach (string field in options.CustomFields)
        {
            if (!options.ResultFields.Contains(field) && field is not ("Milliseconds" or "Message" or "GrossProfit" or "GrossProfitFactor" or "NetProfit"
                or "Buy.Trigger" or "Buy.LossConfirmationThreshold" or "Buy.ProfitConfirmationThreshold" or "Buy.MaxWaitBars"
                or "Sell.Trigger" or "Sell.LossConfirmationThreshold" or "Sell.ProfitConfirmationThreshold" or "Sell.MaxWaitBars"))
                throw new InvalidDataException($"CustomFields için ResultFields içinde bulunmayan sütun: {field}");
        }
        var axes = new Dictionary<string, ParameterRange>();
        foreach (var (name, range) in options.StrategyParameters)
        {
            string[] parts = name.Split('.');
            if (parts.Length != 2 || parts[0] is not ("Buy" or "Sell") ||
                parts[1] is not ("Trigger" or "LossConfirmationThreshold" or "ProfitConfirmationThreshold" or "MaxWaitBars"))
                throw new InvalidDataException($"Geçersiz teyit parametresi: {name}");
            if (options.Side == "Both" || options.Side == parts[0] + "Only")
                axes.Add(name, range);
        }
        return options with { StrategyParameters = axes, ConfirmedMultiple = multiple };
    }

    private static OptimizationSettings ReadOptimization(Dictionary<string, byte[]> files, JsonElement settings, string path, bool confirmed = false)
    {
        var options = new OptimizationSettings();
        if (settings.TryGetProperty("OptimizationConfig", out var link))
        {
            var file = new ProfileFile(files, link, path, "Optimizations");
            JsonElement Normalize(JsonElement value) => confirmed ? ConfirmationNames.Normalize(value) : value;
            var merged = Normalize(file.OptimizationDefaults);
            foreach (var layer in new[] { file.Selected.GetProperty("Overrides"), file.VersionOverrides, file.Args })
            {
                if (layer.ValueKind == JsonValueKind.Undefined)
                    continue;
                // Aynı aralık yeniden tanımlandığında Values ile Min/Max/Step birbirine karışmasın.
                var fields = Normalize(layer).EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
                foreach (var group in new[] { "FixedStrategyParameters", "FixedTradeParams", "StrategyParameters", "TradeParams" })
                {
                    if (!fields.TryGetValue(group, out var changes)) continue;
                    if (changes.ValueKind != JsonValueKind.Object)
                        throw new InvalidDataException($"{group} must be an object.");
                    // Boş nesne grubu, null ise yalnızca belirtilen anahtarı kaldırır.
                    var combined = changes.EnumerateObject().Any() && merged.TryGetProperty(group, out var previous)
                        ? Overlay(previous, changes) : changes;
                    fields[group] = JsonSerializer.SerializeToElement(combined.EnumerateObject()
                        .Where(p => p.Value.ValueKind != JsonValueKind.Null).ToDictionary(p => p.Name, p => p.Value));
                }
                merged = Overlay(merged, JsonSerializer.SerializeToElement(fields));
            }
            options = merged.Deserialize<OptimizationSettings>(TradeOptions)! with
            {
                Id = Required(file.Selected, "Id"), Version = file.Version
            };
            if (options.IncludeStatistics && options.StatisticsProfile.Length > 0)
            {
                const string name = "OptimizationStatisticsConfig.json";
                var bytes = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(file.FileName)!, name));
                files.Add(name, bytes);
                using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions
                {
                    CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
                });
                var profiles = document.RootElement.GetProperty("Profiles");
                if (!profiles.TryGetProperty(options.StatisticsProfile, out var selected) ||
                    selected.ValueKind != JsonValueKind.Array || selected.GetArrayLength() == 0)
                    throw new InvalidDataException($"Missing or empty statistics profile: {options.StatisticsProfile}");
                var columns = selected.Deserialize<string[]>()!;
                if (columns.Any(string.IsNullOrWhiteSpace) || columns.Distinct().Count() != columns.Length)
                    throw new InvalidDataException($"Empty or duplicate statistics field in {options.StatisticsProfile}");
                options = options with { StatisticsFields = columns };
            }
        }
        return options;
    }
}
