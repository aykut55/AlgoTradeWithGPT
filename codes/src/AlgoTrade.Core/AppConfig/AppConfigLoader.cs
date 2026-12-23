using AlgoTrade.Core.Trading.Traders;
using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;
using AlgoTrade.Core.Data;
using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Configuration;

public static class AppConfigLoader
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

        var singleProfiles = readData.GetProperty("ReadSingleData");
        var single = new ReadSingleDataConfig(
            ReadSingleSettings(singleProfiles.GetProperty("SingleData")),
            ReadSymbolSettings(singleProfiles.GetProperty("SingleSymbolSinglePeriod")));

        var profiles = readData.GetProperty("ReadMultipleData");
        var multipleMode = mode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod
            ? ReadMode.MultiSymbolMultiPeriod : mode;
        var multiple = ReadMultipleSettings(profiles.GetProperty(multipleMode.ToString()), multipleMode);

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
        return new AppConfig(new AppSettings(directories, selection, chartSettings, timeout, ReadRunMode(settings), singleTraderCount, strategyFile)
        {
            TradeParams = ReadTradeParams(settings),
            ContractMultipliers = ReadContractMultipliers(settings)
        });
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

    private static TradeParams ReadTradeParams(JsonElement settings)
    {
        var parameters = new TradeParams();
        if (settings.TryGetProperty("TradeParams", out var section))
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

        parameters.Validate();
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
        if (options == null || options.Enabled is not (0 or 1))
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
        var periods = ReadList(data, section, "Periods").Select(StockPeriod.Normalize).Distinct().ToArray();
        var (mode, n1, n2, dt1, dt2) = ReadFilters(data, section);
        var settings = new ReadMultipleDataSettings(symbols, periods, mode, n1, n2, dt1, dt2);
        if (readMode != ReadMode.SingleSymbolMultiPeriod)
            return settings;

        string defaultPeriod = periods[0];
        if (data.TryGetProperty("DefaultPeriod", out var value))
        {
            if (value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
                throw new InvalidDataException($"{section}.DefaultPeriod must be a non-empty string.");

            defaultPeriod = StockPeriod.Normalize(value.GetString()!.Trim());
            if (!periods.Contains(defaultPeriod))
                throw new InvalidDataException($"{section}.DefaultPeriod must be listed in Periods.");
        }

        return settings with { DefaultPeriod = defaultPeriod };
    }

    private static string[] ReadList(JsonElement data, string section, string key)
    {
        var values = data.GetProperty(key).Deserialize<string[]>();
        if (values == null || values.Length == 0 || values.Any(string.IsNullOrWhiteSpace))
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
