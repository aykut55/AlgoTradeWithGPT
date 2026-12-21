using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    public void ScanConfiguredFiles(IReadOnlyDictionary<string, string> directories)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Data.ScanDirectories(directories);
    }

    public void ScanInputFiles(string directoryPath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Data.ScanDirectories(new Dictionary<string, string> { ["CsvFilesDir"] = directoryPath });
    }

    public static IReadOnlyList<FileInfo> ResolveFiles(string directory, string market, string symbol,
        params IReadOnlyList<string> periods)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ValidatePathPart(market);
        ValidatePathPart(symbol);
        var files = RequestedPeriods(periods)
            .Select(period => new FileInfo(Path.Combine(directory, market, period, symbol + ".csv")))
            .ToList();
        foreach (var file in files)
            if (!file.Exists)
                throw new FileNotFoundException($"Missing CSV file: {file.FullName}", file.FullName);

        return files.AsReadOnly();
    }

    public IReadOnlyList<FileInfo> ScanFiles(IReadOnlyList<string> symbols, params IReadOnlyList<string> periods)
    {
        return ScanFiles(symbols, periods, skipMissing: false);
    }

    public IReadOnlyList<FileInfo> ScanFiles(IReadOnlyList<string> symbols, IReadOnlyList<string> periods, bool skipMissing)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (symbols.Count == 0)
            throw new ArgumentException("Select at least one symbol.", nameof(symbols));

        var requested = periods.Count == 0 ? Array.Empty<string>() : RequestedPeriods(periods);
        var names = symbols.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        foreach (var name in names)
            ValidatePathPart(name);

        var root = Settings.DataDirectories["CsvFilesDir"];
        ScanInputFiles(root);
        var matches = InputFiles.Where(file => file.Extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
            .ToLookup(file => Path.GetFileNameWithoutExtension(file.Name), StringComparer.OrdinalIgnoreCase);
        var selected = new List<FileInfo>();
        foreach (var symbol in names)
        {
            var files = matches[symbol].ToArray();
            if (files.Length == 0)
            {
                var message = $"No CSV files for {symbol} under {root}.";
                if (!skipMissing)
                    throw new FileNotFoundException(message);

                _logger.WriteError(message);
                continue;
            }
            var roots = files.Select(f => f.Directory!.Parent!.FullName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (roots.Length > 1)
                throw new InvalidDataException($"Ambiguous symbol {symbol}: {string.Join(", ", roots)}");

            var byPeriod = files.ToDictionary(file => StockPeriod.Normalize(file.Directory!.Name));
            if (requested.Length == 0)
            {
                selected.AddRange(byPeriod.OrderBy(pair => int.TryParse(pair.Key, out var n) ? n : int.MaxValue)
                    .ThenBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => pair.Value));
                continue;
            }

            foreach (var period in requested)
            {
                if (!byPeriod.TryGetValue(period, out var file))
                {
                    var message = $"Missing period for {symbol}: {period}";
                    if (!skipMissing)
                        throw new FileNotFoundException(message);

                    _logger.WriteError(message);
                    continue;
                }

                selected.Add(file);
            }
        }

        return selected.AsReadOnly();
    }

    private static void ValidatePathPart(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value is "." or ".." ||
            value != value.Trim() || value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException($"Invalid market, symbol or period: '{value}'.");
    }

    private static string[] RequestedPeriods(IReadOnlyList<string> periods)
    {
        if (periods.Count == 0)
            throw new ArgumentException("Select at least one period.", nameof(periods));

        foreach (var period in periods)
            ValidatePathPart(period);

        return periods.Select(StockPeriod.Normalize).Distinct().ToArray();
    }
}
