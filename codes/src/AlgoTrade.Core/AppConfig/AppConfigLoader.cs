using AlgoTrade.Core.Trading.Traders;
using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;
using AlgoTrade.Core.Data;
using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    private static ConsoleColorSettings ReadConsoleColors(JsonElement settings) =>
        settings.TryGetProperty("ConsoleColors", out var colors)
            ? colors.Deserialize<ConsoleColorSettings>(TradeOptions) ?? throw new InvalidDataException("Invalid ConsoleColors.")
            : new ConsoleColorSettings();

    // Arşiv görüntüleyicisi için veri dizinlerinin veya stratejilerin hazır olması gerekmez.
    public static ConsoleColorSettings LoadConsoleColors(string path)
    {
        using var stream = File.OpenRead(path);
        using var doc = JsonDocument.Parse(stream, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
        });
        return ReadConsoleColors(doc.RootElement.GetProperty("AppSettings"));
    }

    //Aykut Boorkmark 009 - JSON dosyasını aç.
    public static AppConfig Load(string configPath) => Load(configPath, default);

    public static AppConfig Load(string configPath, JsonElement overrides) =>
        LoadBytes(configPath, overrides, File.ReadAllBytes(configPath));

    internal static AppConfig LoadBytes(string configPath, JsonElement overrides, byte[] bytes)
    {
        var files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        files.Add(Path.GetFileName(configPath), bytes);
        using var stream = new MemoryStream(bytes, false);
        using var config = JsonDocument.Parse(stream, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        //Aykut Boorkmark 010 - AppSettings altındaki okuma ayarlarını çöz.
        var settings = config.RootElement.GetProperty("AppSettings");
        if (overrides.ValueKind != JsonValueKind.Undefined)
        {
            foreach (var field in overrides.EnumerateObject())
                if (field.Name is not ("ReadData" or "MultipleQueryConfig" or "QueryConfig" or "TradeParamsConfig" or "StrategyConfig" or "MultipleTraderConfig" or "OptimizationConfig"
                    or "MarketConfig" or "ChartConfig" or "ReportConfig" or "SingleTraderCount" or "SingleTraderProgressEveryPercent" or "ValidateTrader"))
                    throw new InvalidDataException($"Unsupported script setting: {field.Name}");
            settings = Overlay(settings, overrides, recursive: true);
            files[Path.GetFileName(configPath)] = JsonSerializer.SerializeToUtf8Bytes(new { AppSettings = settings });
        }
        var directories = ReadDirectories(settings.GetProperty("DataDirectories"), configPath);
        var readData = settings.GetProperty("ReadData");
        var mode = ReadMode.SingleSymbolMultiPeriod;
        if (readData.TryGetProperty("ReadMode", out var value))
        {
            if (value.ValueKind != JsonValueKind.String ||
                !Enum.TryParse(value.GetString(), ignoreCase: true, out mode) ||
                !Enum.IsDefined(mode) || !mode.ToString().Equals(value.GetString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"ReadData.ReadMode must be one of: {string.Join(", ", Enum.GetNames<ReadMode>())}.");
        }

        // Modun kendi alanları ortak filtre değerlerinden önceliklidir.
        JsonElement WithFilter(JsonElement profile) =>
            readData.TryGetProperty("DefaultFilter", out var defaults) ? Overlay(defaults, profile) : profile;

        var singleProfiles = readData.GetProperty("ReadSingleData");
        var single = new ReadSingleDataConfig(
            ReadSingleSettings(WithFilter(singleProfiles.GetProperty("SingleData"))),
            ReadSymbolSettings(WithFilter(singleProfiles.GetProperty("SingleSymbolSinglePeriod"))));

        var profiles = readData.GetProperty("ReadMultipleData");
        var multipleMode = mode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod
            ? ReadMode.MultiSymbolMultiPeriod : mode;
        var multiple = ReadMultipleSettings(WithFilter(profiles.GetProperty(multipleMode.ToString())), multipleMode);

        ValidateSelection(multipleMode, multiple);

        //Aykut Boorkmark 011 - Grafik, menü, trader sayısı ve strateji ayarlarını oku.
        foreach (string key in new[] { "TradeParamsConfig", "StrategyConfig", "ChartConfig", "MarketConfig", "ReportConfig" })
        {
            if (!settings.TryGetProperty(key, out var link) || link.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"Missing AppSettings.{key} profile link.");
        }
        foreach (string key in new[] { "TradeParams", "StrategyFile", "ChartSettings", "ContractMultipliers" })
        {
            if (settings.TryGetProperty(key, out _))
                throw new InvalidDataException($"AppSettings.{key} has moved to the separate configuration files.");
        }
        int timeout = 5;
        if (settings.TryGetProperty("MenuTimeoutSeconds", out var seconds) &&
            (seconds.ValueKind != JsonValueKind.Number || !seconds.TryGetInt32(out timeout) || timeout < 0))
            throw new InvalidDataException("AppSettings.MenuTimeoutSeconds must be a non-negative integer.");

        int singleTraderCount = 1;
        if (settings.TryGetProperty("SingleTraderCount", out var count) &&
            (count.ValueKind != JsonValueKind.Number || !count.TryGetInt32(out singleTraderCount) || singleTraderCount < 1))
            throw new InvalidDataException("AppSettings.SingleTraderCount must be a positive integer.");

        int progressStep = 5;
        if (settings.TryGetProperty("SingleTraderProgressEveryPercent", out var step) &&
            (step.ValueKind != JsonValueKind.Number || !step.TryGetInt32(out progressStep) || progressStep is < 1 or > 100))
            throw new InvalidDataException("SingleTraderProgressEveryPercent must be an integer from 1 to 100.");

        if (settings.TryGetProperty("ValidateTrader", out var validateTrader) &&
            validateTrader.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            throw new InvalidDataException("AppSettings.ValidateTrader must be true or false.");

        var selection = new ReadDataConfig(mode, single, multiple);
        //Aykut Boorkmark 012 - AppConfig nesnesini Program.LoadConfig metoduna döndür.
        var app = new AppSettings(directories, selection, new ChartSettings(), timeout, ReadRunMode(settings), singleTraderCount)
        {
            ConsoleColors = ReadConsoleColors(settings),
            SingleTraderProgressEveryPercent = progressStep,
            ValidateTrader = validateTrader.ValueKind == JsonValueKind.True,
            CSharpBridge = settings.TryGetProperty("CSharpBridge", out var bridge)
                ? bridge.Deserialize<Scripting.BridgeSettings>(TradeOptions) ?? throw new InvalidDataException("Invalid CSharpBridge.")
                : new Scripting.BridgeSettings(),
            ScriptConfig = settings.TryGetProperty("ScriptConfig", out var script)
                ? script.Deserialize<ScriptSettings>(TradeOptions) ?? throw new InvalidDataException("Invalid ScriptConfig.")
                : new ScriptSettings(),
            WalkForward = settings.TryGetProperty("WalkForward", out var walk)
                ? walk.Deserialize<WalkForwardSettings>(TradeOptions) ?? throw new InvalidDataException("Invalid WalkForward.")
                : new WalkForwardSettings(),
            Optimization = ReadOptimization(files, settings, Path.GetFullPath(configPath)),
            ConfigLinks = settings.EnumerateObject()
                .Where(p => p.Name is "MultipleQueryConfig" or "QueryConfig" or "TradeParamsConfig" or "MarketConfig" or "StrategyConfig" or "MultipleTraderConfig" or "OptimizationConfig" or "ConfirmedOptimizationConfig" or "ConfirmedMultipleOptimizationConfig" or "ConfirmedTraderConfig" or "ChartConfig" or "ReportConfig")
                .ToDictionary(p => p.Name, p => p.Value.Clone()).AsReadOnly(),
            ConfigPath = Path.GetFullPath(configPath),
            ConfigFiles = files,
            Reports = ReadReports(files, settings, Path.GetFullPath(configPath)),
            TradeParams = ReadTradeParams(files, settings, Path.GetFullPath(configPath), out var tradeOverrides)
        };
        _ = app.CSharpBridge.Timeout();
        if (app.ScriptConfig.Args.ValueKind != JsonValueKind.Object || string.IsNullOrWhiteSpace(app.ScriptConfig.File))
            throw new InvalidDataException("ScriptConfig requires a file and an Args object.");
        if (app.RunMode == RunMode.Automatic && app.ScriptConfig.RunOnAutomatic && app.Optimization.RunOnAutomatic)
            throw new InvalidDataException("Select only one automatic job: ScriptConfig or OptimizationConfig.");
        if (app.RunMode == RunMode.Automatic && app.ConfigLinks.ContainsKey("ConfirmedOptimizationConfig") &&
            ReadConfirmedOptimization(app, new()).RunOnAutomatic)
        {
            if (app.ScriptConfig.RunOnAutomatic || app.Optimization.RunOnAutomatic)
                throw new InvalidDataException("Otomatik koşum için yalnız bir görev seçin.");
            app = app with { RunConfirmedOptimizationOnAutomatic = true };
        }
        if (app.RunMode == RunMode.Automatic && app.ConfigLinks.ContainsKey("ConfirmedMultipleOptimizationConfig") &&
            ReadConfirmedOptimization(app, new(), multiple: true).RunOnAutomatic)
        {
            if (app.ScriptConfig.RunOnAutomatic || app.Optimization.RunOnAutomatic || app.RunConfirmedOptimizationOnAutomatic)
                throw new InvalidDataException("Otomatik koşum için yalnız bir görev seçin.");
            app = app with { RunConfirmedMultipleOptimizationOnAutomatic = true };
        }
        return new AppConfig(LoadProfiles(app, settings, Path.GetFullPath(configPath), tradeOverrides));
    }

    private static ReportSettings ReadReports(Dictionary<string, byte[]> sources, JsonElement settings, string configPath)
    {
        var profiles = new ProfileFile(sources, settings.GetProperty("ReportConfig"), configPath, "Reports");
        return ReadReports(profiles);
    }

    private static ReportSettings ReadReports(ProfileFile profiles)
    {
        var profile = profiles.Selected;
        if (profiles.Args.ValueKind == JsonValueKind.Object && profiles.Args.EnumerateObject().Any())
            profile = Overlay(profile, profiles.Args, recursive: true);

        static bool Enabled(JsonElement item, string key)
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("Enabled", out var flag) ||
                flag.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw new InvalidDataException($"ReportConfig.{key}.Enabled must be true or false.");
            return flag.GetBoolean();
        }

        var files = new Dictionary<string, string>();
        bool writeReports = Enabled(profile, "Reports");
        var defaults = ReportSettings.Default;
        bool save = false, load = false, keepHistory = false;
        string inputDirectory = defaults.BinaryInputDirectory;
        string directory = defaults.BinaryDirectory, fileName = defaults.BinaryFileName, filePath = "";
        if (writeReports || profile.TryGetProperty("SingleTrader", out _))
        {
            if (!profile.TryGetProperty("SingleTrader", out var reports) || reports.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("ReportConfig requires a SingleTrader object.");

            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var keys = new HashSet<string>();
            foreach (var item in reports.EnumerateObject())
            {
                if (!keys.Add(item.Name))
                    throw new InvalidDataException($"Duplicate SingleTrader report: {item.Name}.");
                if (item.Name == "SaveBinary")
                {
                    save = writeReports && Enabled(item.Value, item.Name);
                    if (item.Value.TryGetProperty("KeepHistory", out var keep))
                        keepHistory = keep.GetBoolean();
                    if (item.Value.TryGetProperty("Directory", out _))
                        directory = Required(item.Value, "Directory");
                    if (item.Value.TryGetProperty("FileName", out _))
                        fileName = Required(item.Value, "FileName");
                    if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                        !Path.GetExtension(fileName).Equals(".stb", StringComparison.OrdinalIgnoreCase) ||
                        string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(fileName)))
                        throw new InvalidDataException("Invalid SaveBinary.FileName.");
                    continue;
                }
                if (item.Name == "LoadBinary")
                {
                    load = Enabled(item.Value, item.Name);
                    if (item.Value.TryGetProperty("Directory", out _))
                        inputDirectory = Required(item.Value, "Directory");
                    if (item.Value.TryGetProperty("FilePath", out var path))
                        filePath = path.GetString() ?? "";
                    continue;
                }
                if (!writeReports)
                    continue;
                if (!ReportSettings.Formats.TryGetValue(item.Name, out var format))
                    throw new InvalidDataException($"Unknown or duplicate SingleTrader report: {item.Name}.");

                if (Enabled(item.Value, item.Name))
                {
                    string name = Required(item.Value, "FileName");
                    if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name != Path.GetFileName(name) ||
                        !Path.GetExtension(name).Equals(Path.GetExtension(format), StringComparison.OrdinalIgnoreCase) ||
                        string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(name)))
                        throw new InvalidDataException($"Invalid ReportConfig.{item.Name}.FileName: {name}.");
                    if (!names.Add(name))
                        throw new InvalidDataException($"Duplicate SingleTrader report file: {name}.");
                    files.Add(format, name);
                }
            }
        }
        var chartProfiles = new List<ChartReportProfile>();
        if (profile.TryGetProperty("ChartProfiles", out var definitions))
        {
            if (definitions.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("ReportConfig.ChartProfiles must be an array.");
            foreach (var definition in definitions.EnumerateArray())
            {
                if (!definition.TryGetProperty("Id", out var number) || number.ValueKind != JsonValueKind.Number ||
                    !number.TryGetInt32(out int id) || id < 0 || chartProfiles.Any(p => p.Id == id))
                    throw new InvalidDataException("Invalid or duplicate ChartProfiles.Id.");
                var keys = ReadList(definition, "ChartProfiles", "Include");
                if (keys is ["*"])
                    keys = ReportSettings.Formats.Keys.ToArray();
                if (keys.Distinct().Count() != keys.Length || keys.Any(k => !ReportSettings.Formats.ContainsKey(k)))
                    throw new InvalidDataException($"Invalid ChartProfiles.Include for Id {id}.");
                var formats = keys.Select(k => ReportSettings.Formats[k]).Where(files.ContainsKey);
                chartProfiles.Add(new ChartReportProfile(id, Required(definition, "Name"), formats.ToArray()));
            }
        }
        else
            chartProfiles.Add(new ChartReportProfile(0, "Full", files.Keys.ToArray()));

        string GroupFile(string key, string extension)
        {
            string name = "";
            if (writeReports && profile.TryGetProperty("MultipleTrader", out var group) &&
                group.TryGetProperty(key, out var item) && Enabled(item, key))
            {
                name = Required(item, "FileName");
                if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name != Path.GetFileName(name) ||
                    !Path.GetExtension(name).Equals(extension, StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(name)))
                    throw new InvalidDataException($"Invalid ReportConfig.MultipleTrader.{key}.FileName: {name}");
            }
            return name;
        }

        bool export = profile.TryGetProperty("SignalExport", out var signals) && Enabled(signals, "SignalExport");
        string mode = export ? Required(signals, "RecordMode") : "Sparse";
        if (mode is not ("Sparse" or "Full"))
            throw new InvalidDataException("SignalExport.RecordMode için Sparse veya Full bekleniyor.");
        return new ReportSettings(files)
        {
            ExportSignals = writeReports && export, FullSignals = mode == "Full",
            MultipleTraderListsCsv = GroupFile("ListsCsv", ".csv"),
            MultipleTraderListsTxt = GroupFile("ListsTxt", ".txt"),
            ChartProfiles = chartProfiles.AsReadOnly(),
            SaveBinary = save, KeepHistory = keepHistory, LoadBinary = load, BinaryDirectory = directory,
            BinaryFileName = fileName, BinaryInputDirectory = inputDirectory, BinaryFilePath = filePath
        };
    }

    private static readonly JsonSerializerOptions TradeOptions = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    private static TradeParams ReadTradeParams(Dictionary<string, byte[]> files, JsonElement settings, string configPath,
        out Dictionary<string, TradeParams> tradeOverrides)
    {
        var profiles = new ProfileFile(files, settings.GetProperty("TradeParamsConfig"), configPath, "TradeParams");
        return ReadTradeParams(profiles, out tradeOverrides);
    }

    private static TradeParams ReadTradeParams(ProfileFile profiles, out Dictionary<string, TradeParams> tradeOverrides)
    {
        var (defaults, groups) = profiles.ResolveTradeParams();

        TradeParams Resolve(JsonElement section)
        {
            var merged = Overlay(section, profiles.Args, recursive: true);
            var parameters = merged.Deserialize<TradeParams>(TradeOptions)
                ?? throw new InvalidDataException("Trade parameters must be an object.");
            if (parameters.PositionSizing == null || parameters.Signals == null ||
                parameters.TradeFilter == null || parameters.TradeFilter.Days == null ||
                parameters.StopLoss == null || parameters.TakeProfit == null ||
                parameters.TrailingStop == null || parameters.SteppedExit == null)
                throw new InvalidDataException("Position sizing, signals, filters and exit rules cannot be null.");
            return parameters;
        }

        var common = Resolve(defaults);
        tradeOverrides = new Dictionary<string, TradeParams>(StringComparer.OrdinalIgnoreCase);
        if (groups.ValueKind != JsonValueKind.Undefined)
        {
            if (groups.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("Params.Overrides must be an array.");

            foreach (var group in groups.EnumerateArray())
            {
                if (group.ValueKind != JsonValueKind.Object || !group.TryGetProperty("Symbols", out var symbols) ||
                    symbols.ValueKind != JsonValueKind.Array || symbols.GetArrayLength() == 0)
                    throw new InvalidDataException("Params.Overrides requires a non-empty Symbols array.");

                // İç içe nesnelerde yalnızca belirtilen alanları değiştir. Dizileri bütün olarak al.
                var fields = group.EnumerateObject().Where(field => field.Name != "Symbols")
                    .ToDictionary(field => field.Name, field => field.Value);
                var parameters = Resolve(Overlay(defaults, JsonSerializer.SerializeToElement(fields), recursive: true));
                foreach (var item in symbols.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(item.GetString()))
                        throw new InvalidDataException("Params.Overrides.Symbols requires non-empty symbol names.");
                    string key = AppSettings.SymbolKey(item.GetString()!);
                    if (key.Length == 0 || !tradeOverrides.TryAdd(key, parameters))
                        throw new InvalidDataException($"Invalid or duplicate symbol '{key}' in Params.Overrides.");
                }
            }
        }
        return common;
    }

    private static RunMode ReadRunMode(JsonElement settings)
    {
        if (!settings.TryGetProperty("RunMode", out var value))
            return RunMode.Interactive;

        if (value.ValueKind == JsonValueKind.String)
        {
            string mode = value.GetString() ?? "";
            if (mode.Equals("Interactive", StringComparison.OrdinalIgnoreCase))
                return RunMode.Interactive;
            if (mode.Equals("Automatic", StringComparison.OrdinalIgnoreCase))
                return RunMode.Automatic;
        }

        throw new InvalidDataException("AppSettings.RunMode must be Interactive or Automatic.");
    }

    private static ChartSettings ValidateChart(ChartSettings options)
    {
        if (options.Enabled is not (0 or 1))
            throw new InvalidDataException("AppSettings.ChartSettings.Enabled must be 0 or 1.");

        if (options.Enabled == 1 && options.Provider != "LightweightCharts")
            throw new InvalidDataException($"Unsupported chart provider: {options.Provider}");

        if (options.Charts == null || options.Charts.LightweightCharts == null ||
            options.Charts.LightweightCharts.ShowWatermark is not (0 or 1))
            throw new InvalidDataException("ChartSettings.Charts.LightweightCharts.ShowWatermark must be 0 or 1.");

        if (options.Charts.LightweightCharts.OpenBrowser is not (0 or 1))
            throw new InvalidDataException("ChartSettings.Charts.LightweightCharts.OpenBrowser must be 0 or 1.");

        var view = options.Charts.LightweightCharts.ViewRange;
        if (view == null || view.Mode is not ("Default" or "FitToScreen (Normal)" or "FitToScreen (Wide)" or
            "FitToScreen (Ultra)" or "Full Data" or "Last N Data" or "First N Data" or "Range"))
            throw new InvalidDataException("ChartConfig.json: Invalid ViewRange.Mode.");
        if (view.FirstN < 1 || view.LastN < 1 || view.RangeStart < 0 || view.RangeCount < 0)
            throw new InvalidDataException("ViewRange: FirstN and LastN must be positive, RangeStart and RangeCount cannot be negative.");
        foreach (double width in new[] { view.NormalBarWidth, view.WideBarWidth, view.UltraBarWidth })
            if (!double.IsFinite(width) || width <= 0)
                throw new InvalidDataException("ViewRange: FitToScreen bar widths must be positive.");

        var execution = options.Charts.LightweightCharts.StrategyExecution;
        if (execution == null || execution.Mode is not ("DefaultOnly" or "OnDemand" or "Manual" or "SelectedPeriods" or "AllPeriods"))
            throw new InvalidDataException("ChartConfig.json: Invalid StrategyExecution.Mode.");

        var pan = options.Charts.LightweightCharts.PanStep;
        if (pan == null || pan.Mode is not ("VisibleScreenWidth" or "10 Bar" or "50 Bar" or "100 Bar" or
            "500 Bar" or "1000 Bar" or "UserDefined"))
            throw new InvalidDataException("ChartConfig.json: Invalid PanStep.Mode.");
        if (pan.UserDefined < 1)
            throw new InvalidDataException("PanStep.UserDefined must be positive.");

        var layout = options.Charts.LightweightCharts.PanelLayout;
        if (layout == null || layout.Default == null || layout.Overrides == null ||
            !double.IsFinite(layout.Default.HeightWeight) || layout.Default.HeightWeight <= 0 || layout.Default.MinHeight <= 0)
            throw new InvalidDataException("ChartConfig.json: Invalid PanelLayout.Default.");

        var panels = new HashSet<string>(StringComparer.Ordinal)
        {
            "OHLC", "RSI", "MACD", "Stochastic", "Momentum", "Signals", "PnL", "PnLPercent",
            "RealizedPnL", "RealizedPnLPercent", "NetReturn", "NetReturnPercent", "GrossReturn",
            "GrossReturnPercent", "TotalCommission", "StrategyIndicators"
        };
        foreach (var item in layout.Overrides)
        {
            if (item == null || !panels.Remove(item.Panel) || item.MinHeight is <= 0 ||
                (item.HeightWeight is double weight && (!double.IsFinite(weight) || weight <= 0)) ||
                (item.Panel == "OHLC" && item.Visible == false))
                throw new InvalidDataException($"ChartConfig.json: Invalid or duplicate PanelLayout override '{item?.Panel}'.");
        }

        return options;
    }

    private static void ValidateSelection(ReadMode mode, ReadMultipleDataSettings settings)
    {
        int symbols = settings.Symbols.Count;
        int periods = settings.Periods.Count;
        if (mode == ReadMode.SingleSymbolMultiPeriod && symbols != 1)
            throw new InvalidDataException($"{mode} requires exactly one symbol in ReadMultipleData.{mode}.Symbol.");
        if (mode != ReadMode.SingleSymbolMultiPeriod && symbols < 2)
            throw new InvalidDataException($"{mode} requires at least two distinct symbols in ReadMultipleData.{mode}.Symbols.");

        if (mode == ReadMode.MultiSymbolSinglePeriod && periods != 1)
            throw new InvalidDataException($"{mode} requires exactly one period in ReadMultipleData.{mode}.Periods.");
        if (mode != ReadMode.MultiSymbolSinglePeriod && periods < 2)
            throw new InvalidDataException($"{mode} requires at least two distinct periods in ReadMultipleData.{mode}.Periods.");
    }

    private static IReadOnlyDictionary<string, string> ReadDirectories(JsonElement data, string configPath)
    {
        var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var setting in data.EnumerateObject())
        {
            if (!setting.Name.EndsWith("Dir", StringComparison.OrdinalIgnoreCase))
                continue;

            var path = setting.Value.GetString();
            if (string.IsNullOrWhiteSpace(path))
                throw new InvalidDataException($"Invalid AppSettings.DataDirectories.{setting.Name} in {configPath}");

            paths.Add(setting.Name, path);
        }

        if (!paths.ContainsKey("CsvFilesDir") || !paths.ContainsKey("ConfigDir"))
            throw new InvalidDataException($"AppSettings.DataDirectories requires CsvFilesDir and ConfigDir in {configPath}");

        return paths.AsReadOnly();
    }

    private static ReadDataSettings ReadSingleSettings(JsonElement data)
    {
        var file = data.GetProperty("StockDataFile").GetString();
        if (string.IsNullOrWhiteSpace(file))
            throw new InvalidDataException("AppSettings.ReadData.ReadSingleData.SingleData.StockDataFile is required.");

        var (mode, n1, n2, dt1, dt2, p1, p2) = ReadFilters(data, "ReadData.ReadSingleData.SingleData");
        return new ReadDataSettings(file, mode, n1, n2, dt1, dt2, p1, p2);
    }

    private static SingleSymbolSettings ReadSymbolSettings(JsonElement data)
    {
        var symbol = data.GetProperty("Symbol").GetString();
        var period = data.GetProperty("Period").GetString();
        if (string.IsNullOrWhiteSpace(symbol) || string.IsNullOrWhiteSpace(period))
            throw new InvalidDataException("ReadSingleData.SingleSymbolSinglePeriod requires Symbol and Period.");

        var (mode, n1, n2, dt1, dt2, p1, p2) = ReadFilters(data, "ReadData.ReadSingleData.SingleSymbolSinglePeriod");
        return new SingleSymbolSettings(symbol.Trim(), StockPeriod.Normalize(period.Trim()), mode, n1, n2, dt1, dt2, p1, p2);
    }

    private static ReadMultipleDataSettings ReadMultipleSettings(JsonElement data, ReadMode readMode)
    {
        var section = $"ReadData.ReadMultipleData.{readMode}";
        var symbols = readMode == ReadMode.SingleSymbolMultiPeriod
            ? ReadList(data, section, "Symbol")
            : ReadList(data, section, "Symbols").Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        string[] periods;
        if (readMode == ReadMode.MultiSymbolSinglePeriod && data.TryGetProperty("Period", out var period))
        {
            if (data.TryGetProperty("Periods", out _) || period.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(period.GetString()))
                throw new InvalidDataException($"{section} requires a single Period string without Periods.");
            periods = [StockPeriod.Normalize(period.GetString()!.Trim())];
        }
        else
            periods = ReadList(data, section, "Periods").Select(StockPeriod.Normalize).Distinct().ToArray();
        var (mode, n1, n2, dt1, dt2, p1, p2) = ReadFilters(data, section);
        var settings = new ReadMultipleDataSettings(symbols, periods, mode, n1, n2, dt1, dt2, p1, p2);
        string defaultSymbol = symbols[0];
        if (data.TryGetProperty("DefaultSymbol", out var selected))
        {
            if (selected.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(selected.GetString()))
                throw new InvalidDataException($"{section}.DefaultSymbol must be a non-empty string.");
            defaultSymbol = symbols.FirstOrDefault(s => s.Equals(selected.GetString()!.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidDataException($"{section}.DefaultSymbol must be listed in Symbols.");
        }

        string defaultPeriod = periods[0];
        if (data.TryGetProperty("DefaultPeriod", out var value))
        {
            if (value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
                throw new InvalidDataException($"{section}.DefaultPeriod must be a non-empty string.");

            defaultPeriod = StockPeriod.Normalize(value.GetString()!.Trim());
            if (!periods.Contains(defaultPeriod))
                throw new InvalidDataException($"{section}.DefaultPeriod must be listed in Periods.");
        }

        bool useDefault = true;
        if (readMode is ReadMode.SingleSymbolMultiPeriod or ReadMode.MultiSymbolMultiPeriod &&
            data.TryGetProperty("UseDefaultPeriod", out var flag))
        {
            if (flag.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw new InvalidDataException($"{section}.UseDefaultPeriod must be true or false.");
            useDefault = flag.GetBoolean();
        }
        return settings with { DefaultSymbol = defaultSymbol, DefaultPeriod = defaultPeriod, UseDefaultPeriod = useDefault };
    }

    private static string[] ReadList(JsonElement data, string section, string key)
    {
        var values = data.GetProperty(key).EnumerateArray()
            .Select(item => key == "Symbols" && item.ValueKind == JsonValueKind.Object
                ? Required(item, "Symbol") : item.GetString() ?? "")
            .ToArray();
        if (values.Length == 0 || values.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException($"{section}.{key} requires a non-empty list.");

        return values.Select(value => value.Trim()).ToArray();
    }

    private static (FilterMode Mode, int N1, int N2, DateTime? Dt1, DateTime? Dt2, decimal P1, decimal P2)
        ReadFilters(JsonElement data, string section)
    {
        var name = data.TryGetProperty("FilterMode", out var filter) ? filter.GetString() : "All";
        if (!Enum.TryParse<FilterMode>(name, true, out var mode) || !Enum.IsDefined(mode))
            throw new InvalidDataException($"Invalid {section}.FilterMode: {name}");

        DateTime ReadDate(string key) => DateTime.ParseExact(
            data.GetProperty(key).GetString() ?? "", "yyyy.MM.dd HH:mm:ss", CultureInfo.InvariantCulture);

        decimal ReadPercent(string key)
        {
            if (!data.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.Number ||
                !value.TryGetDecimal(out decimal percent))
                throw new InvalidDataException($"{section}.{key} must be a percentage.");
            return percent;
        }

        decimal p1 = mode is FilterMode.FirstPercent or FilterMode.LastPercent or FilterMode.PercentRange
            ? ReadPercent("P1") : 0;
        decimal p2 = mode == FilterMode.PercentRange ? ReadPercent("P2") : 0;
        StockDataReader.StockDataReader.ValidatePercentages(mode, p1, p2, section);

        int n1 = mode is FilterMode.FirstN or FilterMode.LastN or FilterMode.IndexRange
            ? data.GetProperty("N1").GetInt32() : 0;
        int n2 = mode == FilterMode.IndexRange ? data.GetProperty("N2").GetInt32() : 0;
        DateTime? dt1 = mode is FilterMode.AfterDateTime or FilterMode.DateTimeRange ? ReadDate("Dt1") : null;
        DateTime? dt2 = mode is FilterMode.BeforeDateTime or FilterMode.DateTimeRange ? ReadDate("Dt2") : null;

        if (n1 < 0 || (mode == FilterMode.IndexRange && n2 < n1) || dt2 < dt1)
            throw new InvalidDataException($"Invalid {section} range for {mode}.");

        return (mode, n1, n2, dt1, dt2, p1, p2);
    }
}
