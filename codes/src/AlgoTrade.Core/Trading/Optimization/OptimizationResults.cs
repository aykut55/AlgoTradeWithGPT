using AlgoTrade.Core.Configuration;
using static AlgoTrade.Core.Trading.Optimization.OptimizationStatisticsColumns;
using AlgoTrade.Core.Trading.Traders;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;


namespace AlgoTrade.Core.Trading.Optimization;

internal sealed record OptimizationRow(long Number, string Status, string[] Parameters, double?[] Metrics,
    long Milliseconds, string Message, LogRange? Csv = null, LogRange? Txt = null)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? GrossProfit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? GrossProfitFactor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? NetProfit { get; init; }

    // null eski kayıt, boş metin konsol sıklığı nedeniyle yazılmayan aday.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ConsoleCells { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? ConsoleTitles { get; init; }
}

internal sealed record LogRange(long Offset, int Length);

internal sealed class OptimizationResults
{
    private static readonly Dictionary<string, Func<SingleTrader, double?>> Fields = new()
    {
        ["Entries"] = t => ConfirmationReference.Entries(t),
        ["DeltaPnL"] = t => t.Strategy is Strategies.ConfirmationStrategy { Reference: { } r }
            ? t.Metrics.NetProfit - r.Profit : null,
        ["DeltaReturn"] = t => t.Strategy is Strategies.ConfirmationStrategy { Reference: { } r }
            ? t.Metrics.TotalReturnPercent - r.ReturnPercent : null,
        ["MissedEntries"] = t => t.Strategy is Strategies.ConfirmationStrategy { Reference: { } r }
            ? r.Count - ConfirmationReference.Entries(t) : null,
        ["CoveragePercent"] = t => t.Strategy is Strategies.ConfirmationStrategy { Reference: { Count: > 0 } r }
            ? 100.0 * ConfirmationReference.Entries(t) / r.Count : null,
        ["NetProfit"] = t => t.Metrics.NetProfit,
        ["GrossProfit"] = t => t.Lists.GrossReturnAmountList[t.Lists.LastBarIndex],
        ["NetReturnPercent"] = t => t.Metrics.TotalReturnPercent,
        ["MaxDrawdown"] = t => t.Metrics.MaximumDrawdown,
        ["MaxDrawdownPercent"] = t => t.Metrics.MaximumDrawdownPercent,
        ["ProfitFactor"] = t => t.Statistics.All.Net.ProfitFactor,
        ["GrossProfitFactor"] = t => t.Statistics.All.Gross.ProfitFactor,
        ["WinRate"] = t => t.Statistics.All.Net.WinRate,
        ["ClosedTrades"] = t => t.TradeHistory.Count,
        ["Commission"] = t => t.Metrics.TotalCommission,
        ["SharpeRatio"] = t => t.Metrics.SharpeRatio,
        ["SortinoRatio"] = t => t.Metrics.SortinoRatio,
        ["RecoveryFactor"] = t => t.Metrics.RecoveryFactor,
        ["FinalCapital"] = t => t.Metrics.FinalCapital,
        ["Sqn"] = t => t.Metrics.Sqn
    };

    internal static Func<SingleTrader, double?> Resolve(string name) =>
        Fields.TryGetValue(name, out var read) ? read : throw new InvalidDataException($"Unknown metric: {name}");

    private readonly Func<SingleTrader, double?>[] _read;
    private readonly OptimizationSettings _settings;
    private readonly List<OptimizationRow> _completed = [];
    private readonly SortRule[] _rules;
    private readonly Stopwatch _sinceSort = Stopwatch.StartNew();
    private int _pending;
    public string[] Header { get; }
    private readonly string _barInfo;
    private readonly string[] _titles;
    private readonly int[] _widths;
    private readonly int[] _extraMetrics;
    public bool Detailed { get; private set; }
    public OptimizationStatistics Statistics { get; }

    internal void ResumeCompactLog() => Detailed = false;

    public OptimizationResults(OptimizationSettings settings, string[] names, IReadOnlyList<StockData> bars)
    {
        _settings = settings;
        Detailed = settings.IncludeStatistics && (settings.SaveCsv || settings.SaveTxt);
        var first = bars[0].DateTime;
        var last = bars[^1].DateTime;
        double days = (last - first).TotalDays;
        _barInfo = FormattableString.Invariant($"BarSayisi: {bars.Count}  |  {first:yyyy.MM.dd HH:mm:ss} — {last:yyyy.MM.dd HH:mm:ss} | {days / 365.25:F1} Yil | {days:F0} Gun");
        Header = ["Number", "Status", .. names, .. settings.ResultFields, "Milliseconds", "Message"];
        _read = settings.ResultFields.Select(Resolve).ToArray();
        Statistics = new OptimizationStatistics(settings.StatisticsFields);
        _extraMetrics = Statistics.Full
            ? Enumerable.Range(0, _read.Length).Where(i => settings.ResultFields[i] != "ClosedTrades").ToArray()
            : [];
        var extraNames = _extraMetrics.Select(i => settings.ResultFields[i] == "ProfitFactor"
            ? "ClosedNet.ProfitFactor" : settings.ResultFields[i]).ToArray();
        string[] additional = Statistics.Full ? Additional : [];
        int Width(string name)
        {
            int index = Array.IndexOf(Primary, name);
            return index >= 0 ? Widths[index] : Math.Max(20, name.Length);
        }
        _titles = Detailed
            ? ["CombNo", .. names, .. Statistics.Fields, "ExecTime(ms)", .. additional, .. extraNames, "Status", "Message"]
            : Header;
        _widths = [8, .. names.Select(n => Math.Max(11, n.Length)), .. Statistics.Fields.Select(Width), 12,
            .. additional.Concat(extraNames).Select(n => Math.Max(20, n.Length)), 9, 7];
        if (Detailed && (Primary.Length != Widths.Length || _titles.Length != _widths.Length))
            throw new InvalidDataException("Check optimization log column widths.");
        if (_titles.Distinct().Count() != _titles.Length)
            throw new InvalidDataException("Duplicate optimization column name.");
        _rules = settings.Sorting.Where(s => s.Enabled).ToArray();
        if (_read.Length == 0 || Header.Distinct().Count() != Header.Length ||
            _rules.DistinctBy(s => s.Field).Count() != _rules.Length ||
            (settings.SaveReturnCurves && settings.ReturnCurveSampleCount is < 2 or > 4096) ||
            settings.ShowProgressEveryN < 1 || settings.SortEveryN < 0 || settings.SortIntervalSeconds < 0 ||
            !(settings.SaveCsv || settings.SaveTxt || settings.SaveBinary))
            throw new InvalidDataException("Check optimization fields, intervals and output settings.");
        foreach (var rule in _rules)
            if (!settings.ResultFields.Contains(rule.Field) || rule.Direction is not ("Ascending" or "Descending") ||
                (rule.TopN != -1 && rule.TopN <= 0))
                throw new InvalidDataException($"Check sort rule and ResultFields: {rule.Field}");
    }

    public double?[] Read(SingleTrader trader) => _read.Select(get => get(trader)).ToArray();

    public string[] Columns(OptimizationRow row) =>
        [row.Number.ToString(CultureInfo.InvariantCulture), row.Status, .. row.Parameters,
         .. row.Metrics.Select(x => x?.ToString("R", CultureInfo.InvariantCulture) ?? ""),
         row.Milliseconds.ToString(CultureInfo.InvariantCulture), row.Message];

    public string[] LogColumns(OptimizationRow row, IReadOnlyDictionary<string, string> statistics)
    {
        string Stat(string title) => row.Status == "Completed" ? statistics[Key(title)] : "";
        var culture = CultureInfo.InvariantCulture;
        return Detailed
            ? [row.Number.ToString(culture), .. row.Parameters, .. Statistics.Fields.Select(Stat),
               row.Milliseconds.ToString(culture), .. (Statistics.Full ? Additional.Select(Stat) : []),
               .. _extraMetrics.Select(i => row.Metrics[i]?.ToString("R", culture) ?? ""), row.Status, row.Message]
            : Columns(row);
    }

    public string Format(string[] values, bool csv)
    {
        static string Clean(string s) => s.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        static string Quote(string s) => s.IndexOfAny([';', '"']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        var cells = values.Select(Clean);
        return csv ? string.Join(';', cells.Select(Quote)) : string.Join(" | ",
            cells.Select((v, i) => Detailed ? v.Replace('|', ' ').PadLeft(_widths[i]) : v.PadRight(20)));
    }

    public string FileHeader(bool csv, string sortField = "")
    {
        string columns = Format(Detailed ? _titles : Header, csv);
        string fixedLines = string.Concat(_settings.FixedHeaders().Select(line =>
            (csv ? "# " : "") + line + "\r\n"));
        string header;
        if (csv)
            header = (sortField.Length == 0 ? "" : $"# {_barInfo}\r\n") + fixedLines + columns;
        else
        {
            string order = sortField.Length == 0 ? "" : $" (sorted by {sortField})";
            string title = FormattableString.Invariant($"OPTIMIZATION RESULTS{order} - {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
            if (sortField.Length > 0 || !Detailed) title += "\r\n" + _barInfo;
            int width = Detailed ? 1360 : columns.Length;
            header = string.Join("\r\n", title, fixedLines + new string('=', width),
                columns, new string('-', width));
        }
        return header;
    }

    public void Remember(OptimizationRow row)
    {
        if (_rules.Length > 0 && row.Status == "Completed" && (_settings.SaveCsv || _settings.SaveTxt))
            _completed.Add(row);
    }

    // Geniş satırların kopyasını bellekte tutmadan ana dosyadan aynen aktar.
    private void WriteSorted(string directory, string path, bool csv, string field, OptimizationRow[] rows)
    {
        string source = Path.Combine(directory, csv ? "Optimization.csv" : "Optimization.txt");
        using var input = File.Open(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var output = File.Create(path);
        output.Write(Encoding.UTF8.GetPreamble());
        output.Write(Encoding.UTF8.GetBytes(FileHeader(csv, field) + "\r\n"));
        byte[] buffer = new byte[32768];
        foreach (var row in rows)
        {
            var range = (csv ? row.Csv : row.Txt) ?? throw new InvalidDataException("Missing log range.");
            if (buffer.Length < range.Length) buffer = new byte[range.Length];
            input.Position = range.Offset;
            input.ReadExactly(buffer, 0, range.Length);
            output.Write(buffer, 0, range.Length);
        }
    }

    public double Update(string directory, bool final)
    {
        double milliseconds = 0;
        if (!final) _pending++;
        if (final || (_settings.SortEveryN > 0 && _pending >= _settings.SortEveryN) ||
            (_settings.SortIntervalSeconds > 0 && _sinceSort.Elapsed.TotalSeconds >= _settings.SortIntervalSeconds))
        {
            long started = Stopwatch.GetTimestamp();
            foreach (var rule in _rules)
            {
                int i = Array.IndexOf(_settings.ResultFields, rule.Field);
                var ordered = _completed.OrderBy(row => !row.Metrics[i].HasValue);
                var sorted = (rule.Direction == "Descending" ? ordered.ThenByDescending(row => row.Metrics[i])
                    : ordered.ThenBy(row => row.Metrics[i])).ThenBy(row => row.Number);
                var rows = (rule.TopN < 0 ? sorted.AsEnumerable() : sorted.Take(rule.TopN)).ToArray();
                foreach (bool csv in new[] { true, false })
                {
                    if (csv ? !_settings.SaveCsv : !_settings.SaveTxt) continue;
                    string folder = Directory.CreateDirectory(Path.Combine(directory, "Sorted")).FullName;
                    string file = Path.Combine(folder, "Optimization_SortedBy" + rule.Field + (csv ? ".csv" : ".txt"));
                    if (Detailed)
                        WriteSorted(directory, file + ".tmp", csv, rule.Field, rows);
                    else
                    {
                        using var writer = new StreamWriter(file + ".tmp", false, new UTF8Encoding(false)) { NewLine = "\r\n" };
                        writer.WriteLine(FileHeader(csv, rule.Field));
                        foreach (var row in rows) writer.WriteLine(Format(Columns(row), csv));
                    }
                    File.Move(file + ".tmp", file, true);
                }
            }
            if (_rules.Length > 0 && (_settings.SaveCsv || _settings.SaveTxt))
                milliseconds = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            _pending = 0;
            _sinceSort.Restart();
        }
        return milliseconds;
    }
}
