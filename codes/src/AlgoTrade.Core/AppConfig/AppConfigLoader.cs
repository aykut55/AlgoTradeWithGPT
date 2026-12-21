using System.Globalization;
using System.Text.Json;
using AlgoTrade.Core.Data;
using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Configuration;

public static class AppConfigLoader
{
    public static AppConfig Load(string configPath)
    {
        using var stream = File.OpenRead(configPath);
        using var config = JsonDocument.Parse(stream, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        var settings = config.RootElement.GetProperty("AppSettings");
        var directories = ReadDirectories(settings.GetProperty("DataDirectories"), configPath);
        var readData = ReadSettings(settings.GetProperty("ReadData"));
        return new AppConfig(new AppSettings(directories, readData));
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

    private static ReadDataSettings ReadSettings(JsonElement data)
    {
        var file = data.GetProperty("StockDataFile").GetString();
        if (string.IsNullOrWhiteSpace(file))
            throw new InvalidDataException("AppSettings.ReadData.StockDataFile is required.");

        var name = data.TryGetProperty("FilterMode", out var filter) ? filter.GetString() : "All";
        if (!Enum.TryParse<FilterMode>(name, true, out var mode) || !Enum.IsDefined(mode))
            throw new InvalidDataException($"Invalid ReadData.FilterMode: {name}");

        DateTime ReadDate(string key) => DateTime.ParseExact(
            data.GetProperty(key).GetString() ?? "", "yyyy.MM.dd HH:mm:ss", CultureInfo.InvariantCulture);

        int n1 = mode is FilterMode.FirstN or FilterMode.LastN or FilterMode.IndexRange
            ? data.GetProperty("N1").GetInt32() : 0;
        int n2 = mode == FilterMode.IndexRange ? data.GetProperty("N2").GetInt32() : 0;
        DateTime? dt1 = mode is FilterMode.AfterDateTime or FilterMode.DateTimeRange ? ReadDate("Dt1") : null;
        DateTime? dt2 = mode is FilterMode.BeforeDateTime or FilterMode.DateTimeRange ? ReadDate("Dt2") : null;

        if (n1 < 0 || (mode == FilterMode.IndexRange && n2 < n1) || dt2 < dt1)
            throw new InvalidDataException($"Invalid ReadData range for {mode}.");

        return new ReadDataSettings(file, mode, n1, n2, dt1, dt2);
    }
}
