using AlgoTrade.Core.Trading.Traders;
using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;
using AlgoTrade.Core.Data;
using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    //Aykut Boorkmark 009 - JSON dosyasını aç.
    public static AppConfig Load(string configPath)
    {
        using var stream = File.OpenRead(configPath);
        using var config = JsonDocument.Parse(stream, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        //Aykut Boorkmark 010 - AppSettings altındaki okuma ayarlarını çöz.
        var settings = config.RootElement.GetProperty("AppSettings");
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
        var chartSettings = ReadChartSettings(settings);
        int timeout = 5;
        if (settings.TryGetProperty("MenuTimeoutSeconds", out var seconds) &&
            (seconds.ValueKind != JsonValueKind.Number || !seconds.TryGetInt32(out timeout) || timeout < 0))
            throw new InvalidDataException("AppSettings.MenuTimeoutSeconds must be a non-negative integer.");

        int singleTraderCount = 1;
        if (settings.TryGetProperty("SingleTraderCount", out var count) &&
            (count.ValueKind != JsonValueKind.Number || !count.TryGetInt32(out singleTraderCount) || singleTraderCount < 1))
            throw new InvalidDataException("AppSettings.SingleTraderCount must be a positive integer.");

        string strategyFile = "";
        if (settings.TryGetProperty("StrategyFile", out var script))
        {
            if (script.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(script.GetString()) ||
                !string.Equals(Path.GetExtension(script.GetString()), ".csx", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("AppSettings.StrategyFile must be a .csx file.");

            string directory = new FileInfo(configPath).DirectoryName!;
            strategyFile = Path.GetFullPath(script.GetString()!, directory);
        }

        var selection = new ReadDataConfig(mode, single, multiple);
        //Aykut Boorkmark 012 - AppConfig nesnesini Program.LoadConfig metoduna döndür.
        var app = new AppSettings(directories, selection, chartSettings, timeout, ReadRunMode(settings), singleTraderCount, strategyFile)
        {
            ConfigLinks = settings.EnumerateObject()
                .Where(p => p.Name is "TradeParamsConfig" or "MarketConfig" or "StrategyConfig" or "ChartConfig")
                .ToDictionary(p => p.Name, p => p.Value.Clone()).AsReadOnly(),
            TradeParams = ReadTradeParams(settings, Path.GetFullPath(configPath)),
            ContractMultipliers = ReadContractMultipliers(settings)
        };
        return new AppConfig(LoadProfiles(app, settings, Path.GetFullPath(configPath)));
    }

    private static IReadOnlyDictionary<string, double> ReadContractMultipliers(JsonElement settings)
    {
        var multipliers = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        if (settings.TryGetProperty("ContractMultipliers", out var section))
        {
            foreach (var item in section.EnumerateObject())
            {
                if (!item.Value.TryGetDouble(out double value) || !double.IsFinite(value) || value <= 0)
                    throw new InvalidDataException($"Invalid contract multiplier for {item.Name}.");

                multipliers.Add(item.Name, value);
            }
        }

        return multipliers;
    }

    private static TradeParams ReadTradeParams(JsonElement settings, string configPath)
    {
        var parameters = new TradeParams();
        bool inline = settings.TryGetProperty("TradeParams", out var section);
        if (settings.TryGetProperty("TradeParamsConfig", out var link))
        {
            if (inline || link.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("Use a TradeParamsConfig object without inline TradeParams.");

            var profiles = new ProfileFile(link, configPath, "TradeParams");
            if (!profiles.Selected.TryGetProperty("Params", out var values) || values.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"Selected TradeParams profile requires a Params object in {profiles.FileName}.");
            section = Overlay(values, profiles.Args, recursive: true);
        }

        if (section.ValueKind != JsonValueKind.Undefined)
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter<ExecutionMode>(allowIntegerValues: false));
            options.Converters.Add(new JsonStringEnumConverter<DayOfWeek>(allowIntegerValues: false));
            options.Converters.Add(new JsonStringEnumConverter<SlippageMode>(allowIntegerValues: false));
            options.Converters.Add(new JsonStringEnumConverter<ExitMode>(allowIntegerValues: false));
            options.Converters.Add(new JsonStringEnumConverter<ProfitBasis>(allowIntegerValues: false));
            options.Converters.Add(new JsonStringEnumConverter<ExitTriggerMode>(allowIntegerValues: false));
            foreach (string name in new[] { "StopLoss", "TakeProfit" })
            {
                if (section.TryGetProperty(name, out var rule) &&
                    (rule.ValueKind != JsonValueKind.Object || section.TryGetProperty("Enable" + name, out _) ||
                     section.TryGetProperty(name + "Percent", out _)))
                    throw new InvalidDataException($"Use either {name} object or legacy percentage settings.");
            }
            parameters = section.Deserialize<TradeParams>(options)
                ?? throw new InvalidDataException("AppSettings.TradeParams must be an object.");

            if (!section.TryGetProperty("ContractCount", out _) && section.TryGetProperty("Quantity", out var quantity))
                parameters.ContractCount = quantity.GetDouble();
        }

        // Profil varsa miktar, sembolün piyasa türü belirlendikten sonra doğrulanır.
        if (!settings.TryGetProperty("MarketConfig", out _))
            parameters.Validate();
        else if (parameters.TradeFilter == null || parameters.TradeFilter.Days == null ||
                 parameters.StopLoss == null || parameters.TakeProfit == null ||
                 parameters.TrailingStop == null || parameters.SteppedExit == null)
            throw new InvalidDataException("TradeParams filter and exit rules cannot be null.");
        return parameters;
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

    private static ChartSettings ReadChartSettings(JsonElement settings)
    {
        if (!settings.TryGetProperty("ChartSettings", out var chart))
            return new ChartSettings();

        var options = chart.Deserialize<ChartSettings>();
        return ValidateChart(options ?? throw new InvalidDataException("ChartSettings cannot be null."));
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

        var (mode, n1, n2, dt1, dt2) = ReadFilters(data, "ReadData.ReadSingleData.SingleData");
        return new ReadDataSettings(file, mode, n1, n2, dt1, dt2);
    }

    private static SingleSymbolSettings ReadSymbolSettings(JsonElement data)
    {
        var symbol = data.GetProperty("Symbol").GetString();
        var period = data.GetProperty("Period").GetString();
        if (string.IsNullOrWhiteSpace(symbol) || string.IsNullOrWhiteSpace(period))
            throw new InvalidDataException("ReadSingleData.SingleSymbolSinglePeriod requires Symbol and Period.");

        var (mode, n1, n2, dt1, dt2) = ReadFilters(data, "ReadData.ReadSingleData.SingleSymbolSinglePeriod");
        return new SingleSymbolSettings(symbol.Trim(), StockPeriod.Normalize(period.Trim()), mode, n1, n2, dt1, dt2);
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
        var (mode, n1, n2, dt1, dt2) = ReadFilters(data, section);
        var settings = new ReadMultipleDataSettings(symbols, periods, mode, n1, n2, dt1, dt2);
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

        return settings with { DefaultSymbol = defaultSymbol, DefaultPeriod = defaultPeriod };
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

    private static (FilterMode Mode, int N1, int N2, DateTime? Dt1, DateTime? Dt2)
        ReadFilters(JsonElement data, string section)
    {
        var name = data.TryGetProperty("FilterMode", out var filter) ? filter.GetString() : "All";
        if (!Enum.TryParse<FilterMode>(name, true, out var mode) || !Enum.IsDefined(mode))
            throw new InvalidDataException($"Invalid {section}.FilterMode: {name}");

        DateTime ReadDate(string key) => DateTime.ParseExact(
            data.GetProperty(key).GetString() ?? "", "yyyy.MM.dd HH:mm:ss", CultureInfo.InvariantCulture);

        int n1 = mode is FilterMode.FirstN or FilterMode.LastN or FilterMode.IndexRange
            ? data.GetProperty("N1").GetInt32() : 0;
        int n2 = mode == FilterMode.IndexRange ? data.GetProperty("N2").GetInt32() : 0;
        DateTime? dt1 = mode is FilterMode.AfterDateTime or FilterMode.DateTimeRange ? ReadDate("Dt1") : null;
        DateTime? dt2 = mode is FilterMode.BeforeDateTime or FilterMode.DateTimeRange ? ReadDate("Dt2") : null;

        if (n1 < 0 || (mode == FilterMode.IndexRange && n2 < n1) || dt2 < dt1)
            throw new InvalidDataException($"Invalid {section} range for {mode}.");

        return (mode, n1, n2, dt1, dt2);
    }
}
