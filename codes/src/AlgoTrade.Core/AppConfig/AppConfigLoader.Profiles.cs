using System.Text.Json;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    private static JsonElement Overlay(JsonElement defaults, JsonElement overrides, bool recursive = false)
    {
        if (defaults.ValueKind != JsonValueKind.Object || overrides.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Object))
            throw new InvalidDataException("Profile arguments and filter settings must be JSON objects.");

        var fields = defaults.EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
        if (overrides.ValueKind != JsonValueKind.Undefined)
        {
            foreach (var field in overrides.EnumerateObject())
            {
                fields[field.Name] = recursive && field.Value.ValueKind == JsonValueKind.Object &&
                    fields.TryGetValue(field.Name, out var previous) && previous.ValueKind == JsonValueKind.Object
                    ? Overlay(previous, field.Value, true) : field.Value;
            }
        }
        return JsonSerializer.SerializeToElement(fields);
    }

    private sealed class ProfileFile
    {
        private readonly Dictionary<string, JsonElement> _items = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _marketGroups = new(StringComparer.OrdinalIgnoreCase);
        internal string MarketGroup(string id) => _marketGroups.GetValueOrDefault(id, "");
        private readonly Dictionary<string, MarketSettings> _families = new();
        internal MarketSettings SettingsFor(string id) => _families[MarketGroup(id)];
        private readonly string _defaultId;

        internal string FileName { get; }
        internal JsonElement Args { get; }
        private readonly JsonElement _strategyDefaults;

        internal string Version { get; } = "";
        internal string VersionName { get; } = "";
        private readonly JsonElement _versionOverrides;

        internal JsonElement ResolveStrategyArgs()
        {
            var result = JsonSerializer.SerializeToElement(new { });
            void Apply(JsonElement layer)
            {
                if (layer.ValueKind != JsonValueKind.Undefined)
                {
                    if (layer.ValueKind != JsonValueKind.Object)
                        throw new InvalidDataException("Strategy Args and Overrides must be objects.");
                    // Eski anahtarları katmanlar birleşmeden önce çevir.
                    var fields = layer.EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
                    void Rename(string oldKey, string key)
                    {
                        if (fields.Remove(oldKey, out var value))
                            fields.TryAdd(key, value);
                    }
                    Rename("KarAlFiyatSeviyesi", "TakeProfitPnlAmount");
                    Rename("KarAlYuzdesi", "TakeProfitPnlPercent");
                    Rename("ZararKesFiyatSeviyesi", "StopLossPnlAmount");
                    Rename("ZararKesYuzdesi", "StopLossPnlPercent");
                    result = Overlay(result, JsonSerializer.SerializeToElement(fields), recursive: true);
                }
            }

            Apply(_strategyDefaults);
            if (Selected.TryGetProperty("Args", out var declared))
                Apply(declared);
            if (Selected.TryGetProperty("Overrides", out var changes))
                Apply(changes);
            Apply(_versionOverrides);
            Apply(Args);
            if (Selected.GetProperty("Id").GetString() == "ReplaySignalStrategy")
            {
                string file = Path.GetFullPath(Required(result, "SignalFile"), Path.GetDirectoryName(FileName)!);
                result = Overlay(result, JsonSerializer.SerializeToElement(new { SignalFile = file }));
            }
            return result;
        }

        internal ProfileFile(Dictionary<string, byte[]> files, JsonElement link, string configPath, string group, bool cacheByPath = false)
        {
            FileName = Path.GetFullPath(Required(link, "File"), Path.GetDirectoryName(configPath)!);
            string ReadId(JsonElement entry)
            {
                string id;
                if (group is "TradeParams" or "Reports" or "MultipleTrader")
                {
                    if (!entry.TryGetProperty("Id", out var number) || number.ValueKind != JsonValueKind.Number ||
                        !number.TryGetInt32(out int index) || index < 0)
                        throw new InvalidDataException($"{group} Id must be a non-negative integer.");
                    id = index.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                else
                    id = Required(entry, "Id");
                return id;
            }

            _defaultId = ReadId(link);
            if (link.TryGetProperty("Args", out var args))
            {
                if (args.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException($"{group}: Args must be an object.");
                Args = args;
            }

            string name = cacheByPath ? FileName : Path.GetFileName(FileName);
            if (!files.TryGetValue(name, out var bytes) || !cacheByPath)
            {
                bytes = File.ReadAllBytes(FileName);
                if (!files.TryAdd(name, bytes))
                    files.Add(group + "/" + name, bytes);
            }
            using var stream = new MemoryStream(bytes, false);
            using var file = JsonDocument.Parse(stream, new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
            });
            var root = file.RootElement;
            if (group == "Strategies" && root.TryGetProperty("Default", out var common))
            {
                if (common.ValueKind != JsonValueKind.Object || !common.TryGetProperty("Args", out var shared) ||
                    shared.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException($"Expected Default.Args in {FileName}.");
                _strategyDefaults = shared.Clone();
            }
            if (group == "Optimizations")
                OptimizationDefaults = root.GetProperty("Default").Clone();
            string listName = group;
            if (group == "TradeParams")
            {
                if (!root.TryGetProperty("TradeParams", out var tradeParams) || tradeParams.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException($"Expected TradeParams.SingleTrader in {FileName}.");
                root = tradeParams;
                listName = "SingleTrader";
            }
            if (group == "Markets" && (root.TryGetProperty("Markets", out _) ||
                root.TryGetProperty("CommissionProfiles", out _) || root.TryGetProperty("QuantityProfiles", out _)))
                throw new InvalidDataException("Use market groups with Default and Overrides in MarketConfig.json.");
            if (group != "Markets")
            {
                if (!root.TryGetProperty(listName, out var list) || list.ValueKind != JsonValueKind.Array)
                    throw new InvalidDataException($"Expected '{listName}' array in {FileName}.");
                foreach (var item in list.EnumerateArray())
                {
                    string id = ReadId(item);
                    if (!_items.TryAdd(id, item.Clone()))
                        throw new InvalidDataException($"Duplicate Id '{id}' in {FileName}.");
                }
            }

            void AddMarkets(string family)
            {
                if (root.TryGetProperty(family, out var entries))
                {
                    var settings = new MarketSettings(family);
                    _families.Add(family, settings);
                    foreach (var item in entries.EnumerateObject())
                    {
                        string id = item.Name;
                        settings.Add(id, item.Value);
                        var market = JsonSerializer.SerializeToElement(new { Id = id });
                        if (!_items.TryAdd(id, market))
                            throw new InvalidDataException($"Duplicate MarketId '{id}' in {FileName}.");
                        _marketGroups.Add(id, family);
                    }
                }
            }
            if (group == "Markets")
            {
                foreach (string family in new[] { "Viop", "Bist", "Fx", "Crypto", "Opsiyon", "Varant" })
                    AddMarkets(family);
            }

            if (!(group == "Markets" && _defaultId == "Auto") && !_items.ContainsKey(_defaultId))
                throw new InvalidDataException($"Unknown Id '{_defaultId}' in {FileName}.");

            if ((group == "Strategies" || group == "Optimizations") && (Selected.TryGetProperty("Versions", out _) || link.TryGetProperty("Version", out _)))
            {
                string id = link.TryGetProperty("Version", out _) ? Required(link, "Version") : "v1";
                var version = FindVersion(id);
                Version = Required(version, "Id");
                VersionName = version.TryGetProperty("Name", out _) ? Required(version, "Name") : "";
                _versionOverrides = version.GetProperty("Overrides");
            }
        }

        private JsonElement FindVersion(string id)
        {
            if (!Selected.TryGetProperty("Versions", out var versions) || versions.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException($"{_defaultId}: expected a Versions array in {FileName}.");

            var entries = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in versions.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("Overrides", out var changes) ||
                    changes.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException($"{_defaultId}: each version requires an Overrides object.");
                string key = Required(item, "Id");
                if (!entries.TryAdd(key, item))
                    throw new InvalidDataException($"{_defaultId}: duplicate version '{key}'.");
            }
            if (!entries.TryGetValue(id, out var selected))
                throw new InvalidDataException($"{_defaultId}: unknown version '{id}' in {FileName}.");
            return selected;
        }

        internal JsonElement OptimizationDefaults { get; }
        internal JsonElement VersionOverrides => _versionOverrides;
        internal JsonElement Selected => _items[_defaultId];

        internal (JsonElement Defaults, JsonElement Groups) ResolveTradeParams()
        {
            var chain = new Stack<JsonElement>();
            var visited = new HashSet<string>();
            string id = _defaultId;
            var profile = Selected;
            while (profile.TryGetProperty("BaseId", out var parent))
            {
                if (!visited.Add(id))
                    throw new InvalidDataException($"TradeParams BaseId cycle at Id {id} in {FileName}.");
                if (parent.ValueKind != JsonValueKind.Number || !parent.TryGetInt32(out int baseId) || baseId < 0)
                    throw new InvalidDataException($"TradeParams Id {id} requires a non-negative integer BaseId.");
                if (profile.EnumerateObject().Any(p => p.Name is not ("Id" or "Name" or "BaseId" or "Overrides" or "SymbolOverrides")))
                    throw new InvalidDataException($"Unexpected field in derived TradeParams Id {id}.");

                chain.Push(profile);
                id = baseId.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (!_items.TryGetValue(id, out profile))
                    throw new InvalidDataException($"Unknown TradeParams BaseId {id} in {FileName}.");
            }

            if (!profile.TryGetProperty("Params", out var values) || values.ValueKind != JsonValueKind.Object ||
                !values.TryGetProperty("Default", out var defaults) || defaults.ValueKind != JsonValueKind.Object ||
                values.EnumerateObject().Any(field => field.Name is not ("Default" or "Overrides")))
                throw new InvalidDataException($"Expected Params.Default and optional Params.Overrides in {FileName}.");

            values.TryGetProperty("Overrides", out var groups);
            // Kökten seçilen profile ilerle. Sembol listesi verilmezse miras alınır, [] ile temizlenir.
            while (chain.TryPop(out var child))
            {
                if (child.TryGetProperty("Overrides", out var changes))
                    defaults = Overlay(defaults, changes, recursive: true);
                if (child.TryGetProperty("SymbolOverrides", out var symbols))
                {
                    if (symbols.ValueKind != JsonValueKind.Array)
                        throw new InvalidDataException("TradeParams.SymbolOverrides must be an array.");
                    groups = symbols;
                }
            }
            return (defaults, groups);
        }

        internal JsonElement SelectMarket(JsonElement selection, string symbol, Func<string, bool> isStock, Func<string, string> fromCsv)
        {
            string id = selection.TryGetProperty("MarketId", out _) ? Required(selection, "MarketId") : _defaultId;
            if (id.Equals("Auto", StringComparison.OrdinalIgnoreCase))
            {
                string key = AppSettings.SymbolKey(symbol);
                bool isViop = symbol.StartsWith("VIP'", StringComparison.OrdinalIgnoreCase) ||
                    key.StartsWith("VIP-", StringComparison.OrdinalIgnoreCase) || key.StartsWith("F_", StringComparison.OrdinalIgnoreCase);
                id = "Auto";
                foreach (var (family, settings) in _families)
                {
                    if (family == "Viop" || (isViop && family is not ("Opsiyon" or "Varant")))
                        continue;
                    string mapped = settings.MappedMarket(key);
                    if (mapped.Length > 0)
                    {
                        if (id != "Auto")
                            throw new InvalidDataException($"Ambiguous symbol '{symbol}' in {id} and {mapped}.");
                        id = mapped;
                    }
                }
                if (id == "Auto")
                {
                    if (isViop && _families.TryGetValue("Viop", out var viop))
                        id = viop.Resolve(symbol, isStock);
                    else
                        id = fromCsv(key);
                }
            }
            if (!_items.TryGetValue(id, out var item))
                throw new InvalidDataException($"Cannot resolve MarketId '{id}' for '{symbol}'. Check MarketConfig.json.");
            return item;
        }
    }

    private static string Required(JsonElement item, string key)
    {
        if (!item.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(value.GetString()))
            throw new InvalidDataException($"Profile requires a non-empty '{key}'.");
        return value.GetString()!.Trim();
    }

    private static void ApplyStrategyModes(JsonElement args, TradeParams parameters)
    {
        var signals = parameters.Signals;
        int Mode(string name, int current, int max = int.MaxValue)
        {
            int mode = current;
            if (args.TryGetProperty(name, out var value) &&
                (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out mode) || mode < -1 || mode > max))
                throw new InvalidDataException($"Invalid strategy {name}.");
            return mode;
        }

        signals.GeneralModeIndex = Mode(nameof(signals.GeneralModeIndex), signals.GeneralModeIndex);
        signals.BuyModeIndex = Mode(nameof(signals.BuyModeIndex), signals.BuyModeIndex);
        signals.SellModeIndex = Mode(nameof(signals.SellModeIndex), signals.SellModeIndex);
        if (parameters.ExitManagementMode == ManagementMode.Strategy)
        {
            signals.TakeProfitModeIndex = Mode(nameof(signals.TakeProfitModeIndex), signals.TakeProfitModeIndex, 6);
            signals.StopLossModeIndex = Mode(nameof(signals.StopLossModeIndex), signals.StopLossModeIndex, 6);
            if (args.TryGetProperty(nameof(signals.TakeProfitEnabled), out var tp))
                parameters.TakeProfit.Enabled = signals.TakeProfitEnabled = tp.GetBoolean();
            if (args.TryGetProperty(nameof(signals.StopLossEnabled), out var sl))
                parameters.StopLoss.Enabled = signals.StopLossEnabled = sl.GetBoolean();
        }
    }

    private static AppSettings LoadProfiles(AppSettings app, JsonElement root, string configPath,
        IReadOnlyDictionary<string, TradeParams> tradeOverrides, string[]? scanSymbols = null, string scanMarket = "")
    {
        var market = new ProfileFile(app.ConfigFiles, root.GetProperty("MarketConfig"), configPath, "Markets");
        var strategy = new ProfileFile(app.ConfigFiles, root.GetProperty("StrategyConfig"), configPath, "Strategies");
        var strategyArgs = strategy.ResolveStrategyArgs();
        var chartLink = root.GetProperty("ChartConfig");
        var chart = new ProfileFile(app.ConfigFiles, chartLink, configPath, "Charts");
        int enabled = chartLink.GetProperty("Enabled").GetInt32();

        var read = app.ReadData;
        IReadOnlyList<string> selected = scanSymbols ?? (read.ReadMode switch
        {
            ReadMode.SingleData => [Path.GetFileNameWithoutExtension(read.ReadSingleData.SingleData.StockDataFile)],
            ReadMode.SingleSymbolSinglePeriod => [read.ReadSingleData.SingleSymbolSinglePeriod.Symbol],
            _ => read.ReadMultipleData.Symbols
        });

        bool single = read.ReadMode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod;
        var mode = root.GetProperty("ReadData").GetProperty(single ? "ReadSingleData" : "ReadMultipleData")
            .GetProperty(read.ReadMode.ToString());
        var choices = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        if (read.ReadMode is ReadMode.MultiSymbolSinglePeriod or ReadMode.MultiSymbolMultiPeriod)
        {
            foreach (var entry in mode.GetProperty("Symbols").EnumerateArray())
            {
                if (entry.ValueKind == JsonValueKind.Object)
                {
                    string key = AppSettings.SymbolKey(Required(entry, "Symbol"));
                    if (!choices.TryAdd(key, entry))
                        throw new InvalidDataException($"Duplicate symbol selection '{key}'.");
                }
            }
        }

        Lazy<HashSet<string>> CsvSymbols(string folder)
        {
            string path = Path.Combine(app.DataDirectories["CsvFilesDir"], folder);
            return new Lazy<HashSet<string>>(() => Directory.Exists(path)
                ? Directory.EnumerateFiles(path, "*.csv", SearchOption.AllDirectories)
                    .Select(file => Path.GetFileNameWithoutExtension(file)).ToHashSet(StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        }
        var stocks = CsvSymbols("IMKBH");
        var indices = CsvSymbols("IMKBX");
        var crypto = CsvSymbols("CRP");
        string FromCsv(string key) => indices.Value.Contains(key) ? "BistEndeks" :
            stocks.Value.Contains(key) ? "BistHisse" : crypto.Value.Contains(key) ? "Crypto" : "Auto";

        var profiles = new Dictionary<string, AppSettings>(StringComparer.OrdinalIgnoreCase);
        foreach (var rawSymbol in selected.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            string symbol = AppSettings.SymbolKey(rawSymbol);
            var selection = scanMarket.Length == 0 ? choices.GetValueOrDefault(symbol, mode)
                : JsonSerializer.SerializeToElement(new { MarketId = scanMarket });
            var marketItem = market.SelectMarket(selection, rawSymbol, key => stocks.Value.Contains(key), FromCsv);
            string marketId = Required(marketItem, "Id");
            var parameters = tradeOverrides.GetValueOrDefault(symbol, app.TradeParams).Copy();
            string overrideGroup = ApplyAccountSettings(parameters, market, marketId, symbol, strategyArgs);

            var script = strategy.Selected;
            string scriptPath = Path.GetFullPath(Required(script, "File"), Path.GetDirectoryName(strategy.FileName)!);
            if (!scriptPath.EndsWith(".csx", StringComparison.OrdinalIgnoreCase) || !File.Exists(scriptPath))
                throw new InvalidDataException($"Invalid strategy file for '{symbol}': {scriptPath}");
            var chartItem = chart.Selected;
            var provider = chartItem.TryGetProperty("Provider", out var name)
                ? name.GetString()! : Required(chartItem, "Id");
            var options = Overlay(chartItem, chart.Args).Deserialize<LightweightChartsSettings>()!;
            if (options.PlotColors == null || options.PlotColors.Any(color =>
                color == null || color.Length != 7 || color[0] != '#' || !color.Skip(1).All(Uri.IsHexDigit)))
                throw new InvalidDataException("ChartConfig.PlotColors için #RRGGBB biçiminde renkler girin.");
            if (options.StrategyExecution != null &&
                !app.Reports.ChartProfiles.Any(p => p.Id == options.StrategyExecution.ReportProfileId))
                throw new InvalidDataException("ChartConfig.StrategyExecution.ReportProfileId bulunamadı.");
            profiles.Add(symbol, app with
            {
                MarketId = marketId,
                OverrideGroup = overrideGroup,
                TradeParams = parameters,
                StrategyId = Required(script, "Id"),
                StrategyVersion = strategy.Version,
                StrategyVersionName = strategy.VersionName,
                StrategyFile = scriptPath,
                StrategyArgs = strategyArgs,
                ChartId = Required(chartItem, "Id"),
                ChartSettings = ValidateChart(new ChartSettings
                {
                    Enabled = enabled, Provider = provider,
                    Charts = new ChartProviders { LightweightCharts = options }
                })
            });
        }
        return profiles[AppSettings.SymbolKey(selected[0])] with { Profiles = profiles.AsReadOnly() };
    }

    private static string ApplyAccountSettings(TradeParams parameters, ProfileFile market, string marketId,
        string symbol, JsonElement strategyArgs)
    {
        parameters.MarketGroup = market.MarketGroup(marketId);
        parameters.MarketType = marketId;
        parameters.Currency = "TRY";
        string overrideGroup = market.SettingsFor(marketId).Apply(marketId, symbol, parameters, market.Args);
        if (strategyArgs.TryGetProperty("TradeFilter", out var filter))
        {
            if (filter.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("Strategy TradeFilter must be an object.");
            if (filter.EnumerateObject().Any())
            {
                var inherited = JsonSerializer.SerializeToElement(parameters.TradeFilter, TradeOptions);
                parameters.TradeFilter = Overlay(inherited, filter).Deserialize<TradeFilter>(TradeOptions)
                    ?? throw new InvalidDataException("Invalid strategy TradeFilter.");
            }
        }
        ApplyStrategyModes(strategyArgs, parameters);
        parameters.Validate();
        return overrideGroup;
    }
}
