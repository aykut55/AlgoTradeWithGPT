using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Traders;
using System.Globalization;

namespace AlgoTrade.Core.Trading.Optimization;

internal sealed class OptimizationConsole
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private sealed record Column(string Title, string Description, int Width, string Format,
        Func<SingleTrader, long, double?> Read);

    internal static Func<SingleTrader, string> StatisticsReader(string name)
    {
        var column = Field(name == "ClosedNet.ProfitFactor" ? "ProfitFactor" : name);
        return trader => column.Read(trader, 0)?.ToString(column.Format, Invariant) ?? "N/A";
    }

    private static Column Field(string key)
    {
        Column Metric(string title, string description, int width = 10, string format = "F2")
        {
            var get = OptimizationResults.Resolve(key);
            return new(title, description, width, format, (t, _) => get(t));
        }

        return key switch
        {
            "NetScore" => new("Net Score", "Net Return % / GetiriMaxDD(Net) %", 11, "F2",
                (t, _) => t.Metrics.MaximumDrawdownPercent > 0
                    ? t.Metrics.TotalReturnPercent / t.Metrics.MaximumDrawdownPercent : 0),
            "NetReturnPercent" => Metric("Net Return %", "Net getiri, komisyon dahil"),
            "GrossReturnPercent" => new("Gross Return %", "Brüt getiri, komisyon hariç", 12, "F2",
                (t, _) => t.Lists.CumulativeReturnPercent),
            "PointsReturnPercent" => new("Score Return %", "Brüt puan getirisi (%)", 12, "F2",
                (t, _) => t.Lists.GrossReturnPointsPercentList[t.Lists.LastBarIndex]),
            "Trades" => new("Trades", "Toplam pozisyon değişimi", 7, "F0",
                (t, _) => t.Lists.TradeCountList[t.Lists.LastBarIndex]),
            "WinRate" => Metric("Win%", "Net kârla kapanan işlemlerin oranı (%)", 7),
            "GrossProfitFactor" => Metric("PF Brüt", "Kapanan işlemlerde brüt kazanç / mutlak brüt kayıp", 7),
            "ProfitFactor" => Metric("PFNet", "Kapanan işlemlerde net kazanç / mutlak net kayıp", 7),
            "MaxDrawdownPercent" => Metric("GetiriMaxDD(Net) %", "Net özsermayenin zirveden en büyük düşüşü (%)"),
            "GrossMaxDrawdownPercent" => new("GetiriMaxDD(Brut) %", "Brüt özsermayenin zirveden en büyük düşüşü (%)",
                10, "F2", (t, _) => t.Lists.MaxDrawdownPercent),
            "CommissionCount" => new("Comm Count", "Komisyon kesilen işlem bacağı sayısı", 10, "F0",
                (t, _) => t.Lists.CommissionTradeCountList[t.Lists.LastBarIndex]),
            "Commission" => Metric("Commission", "Toplam komisyon tutarı", 12),
            "Milliseconds" => new("ExecTime(ms)", "Kombinasyonun çalışma süresi (ms)", 12, "F0", (_, ms) => ms),
            "DeltaPnL" => Metric("Delta PnL", "Teyitli net kâr ile sanal net kâr farkı", 13),
            "DeltaReturn" => Metric("Delta Return", "Net getiri farkı (yüzde puan)", 12),
            "Entries" => Metric("Entries", "Açık pozisyon dahil giriş sayısı", 8, "F0"),
            "CoveragePercent" => Metric("Coverage %", "Sanal girişlerin teyitli hesaba yansıma oranı (%)"),
            "MissedEntries" => Metric("Missed Entries", "Sanal ve teyitli giriş sayıları arasındaki fark", 14, "F0"),
            "ClosedTrades" => Metric("Closed", "Kapanan işlem sayısı", 7, "F0"),
            "GrossProfit" => Metric("Gross Profit", "Brüt portföy kârı", 13),
            "NetProfit" => Metric("Net Profit", "Net portföy kârı", 13),
            "MaxDrawdown" => Metric("Net MaxDD", "Net maksimum düşüş tutarı", 13),
            "FinalCapital" => Metric("Final Capital", "Son net özsermaye", 13),
            _ => Metric(key, key)
        };
    }

    private readonly OptimizationSettings _settings;
    private readonly Action<string> _write;
    private readonly long _total;
    private readonly Column[] _columns;
    private readonly string[] _names;
    private readonly int[] _widths;
    private readonly string[] _titles;
    private int _windowWidth;
    private OptimizationTable _table;
    private readonly List<(string Title, string Description, int Width)> _progressFields = [];

    public OptimizationConsole(OptimizationSettings settings, OptimizationPlan plan, Action<string> write)
    {
        _settings = settings;
        _write = write;
        _total = plan.Total;
        _names = plan.Names;
        string[] keys = settings.ConsoleFields.Length > 0 ? settings.ConsoleFields : [.. settings.ResultFields, "Milliseconds"];
        if (keys.Distinct().Count() != keys.Length)
            throw new InvalidDataException("Duplicate ConsoleFields.");
        _columns = keys.Select(Field).ToArray();
        if (settings.ShowProgressBar)
            _progressFields.Add(("Progress %", "Seçili aralıkta kaydı tamamlanan aday yüzdesi", 10));
        if (settings.ShowElapsedTime)
            _progressFields.Add(("Elapsed", "Önceki oturumlar dahil etkin süre", 10));
        if (settings.ShowRemainingTime)
            _progressFields.Add(("Remaining", "Tahmini kalan süre", 10));
        if (settings.ShowEstimatedEndTime)
            _progressFields.Add(("ETA", "Tahmini bitiş, yerel tarih ve saat", 14));
        if (settings.ShowAverageExecutionTime)
            _progressFields.Add(("Avg(ms)", "Başarılı koşumların ortalama süresi", 9));
        if (settings.ShowMemoryUsage)
            _progressFields.Add(("RAM(MB)", "Uygulamanın fiziksel bellek kullanımı", 8));
        int digits = _total.ToString(Invariant).Length;
        int number = Math.Max(4, digits);
        _widths = [number, Math.Max(11, 2 * digits + 3), .. _columns.Select(c => Math.Max(c.Width, c.Title.Length)),
            .. _names.Select(n => Math.Max(8, n.Length)), number, .. _progressFields.Select(f => f.Width)];
        _titles = ["#", "[cur/tot]", .. _columns.Select(c => c.Title), .. _names, "#", .. _progressFields.Select(f => f.Title)];
        _windowWidth = WindowWidth();
        _table = new OptimizationTable(_titles, _widths, _windowWidth);
    }

    internal static int WindowWidth()
    {
        int width = 0;
        if (!Console.IsOutputRedirected)
        {
            try { width = Console.WindowWidth; }
            catch (IOException) { width = 0; }
        }
        return width;
    }

    public void Start(AlgoTrader engine, AppSettings profile, string folder, long start, long end, string startDecision)
    {
        _write("");
        _write(_settings.ConfirmedMultiple ? "Running Confirmed MultipleTrader Optimization" :
            _settings.Reference == null ? "Running SingleTraderOptimization" : "Running Confirmed Optimization");
        _write($"Strategy   : {profile.StrategyId} {profile.StrategyVersion} | Optimization {_settings.Version} | {startDecision}");
        _write($"Symbol     : {engine.SymbolName} | Period {engine.SymbolPeriod}");
        _write($"Total Bars : {engine.Bars.Count}");
        _write($"Start Date : {engine.Bars[0].DateTime:yyyy-MM-dd HH:mm:ss}");
        _write($"End Date   : {engine.Bars[^1].DateTime:yyyy-MM-dd HH:mm:ss}");
        _write($"Output     : {folder}");
        foreach (string line in _settings.FixedHeaders())
            _write(line);
        if (_settings.ShowProgress)
        {
            _write("");
            _write("Sütun açıklamaları");
            foreach (var column in _columns)
                _write($"  {column.Title,-21} : {column.Description}");
            foreach (var field in _progressFields)
                _write($"  {field.Title,-21} : {field.Description}");
        }
        _write("");
        _write($"Total combinations: {_total}");
        _write(start <= end ? $"Starting optimization: {_total} combinations total, running [{start}-{end}]"
            : $"No pending combinations. Last={start - 1} End={end}");
        var ranges = _settings.StrategyParameters.Values.Concat(_settings.TradeParams.Values);
        foreach (var (name, range) in _names.Zip(ranges))
        {
            string description = range.Values != null
                ? "[" + string.Join(", ", range.Values.Select(v => v.GetRawText())) + "]"
                : FormattableString.Invariant($"{range.Min} to {range.Max} (step: {range.Step})");
            _write($"  - {name}: {description}");
        }
        if (_settings.ShowProgress && start <= end)
        {
            _write("");
            _table.WriteHeader(_write);
        }
    }

    private IEnumerable<string> ProgressValues(OptimizationProgress progress, long number, long end)
    {
        static string Duration(TimeSpan time) =>
            FormattableString.Invariant($"{(long)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}");

        if (_settings.ShowProgressBar)
            yield return progress.Percent(number, end).ToString("F2", Invariant) + "%";
        if (_settings.ShowElapsedTime)
            yield return Duration(TimeSpan.FromMilliseconds(progress.ElapsedMilliseconds));
        if (_settings.ShowRemainingTime || _settings.ShowEstimatedEndTime)
        {
            var remaining = progress.Remaining(number, end);
            if (_settings.ShowRemainingTime)
                yield return remaining.HasValue ? Duration(remaining.Value) : "-";
            if (_settings.ShowEstimatedEndTime)
            {
                var now = DateTime.Now;
                yield return remaining.HasValue && remaining.Value <= DateTime.MaxValue - now
                    ? (now + remaining.Value).ToString("dd.MM HH:mm:ss", Invariant) : "-";
            }
        }
        if (_settings.ShowAverageExecutionTime)
            yield return progress.AverageMilliseconds?.ToString("F0", Invariant) ?? "-";
        if (_settings.ShowMemoryUsage)
            yield return (Environment.WorkingSet / 1048576.0).ToString("F0", Invariant);
    }

    public OptimizationRow Capture(OptimizationRow row, SingleTrader trader, long start, long end, OptimizationProgress progress)
    {
        string cells = "";
        long n = row.Number;
        if (_settings.ShowProgress && (n == start || n == end || n % _settings.ShowProgressEveryN == 0 || row.Status == "Error"))
        {
            string number = n.ToString(Invariant);
            string Value(Column column)
            {
                string text = "-";
                if (row.Status == "Completed" || column.Title == "ExecTime(ms)")
                    text = column.Read(trader, row.Milliseconds)?.ToString(column.Format, Invariant) ?? "N/A";
                return text;
            }
            string[] values = [number, $"[{n}/{_total}]", .. _columns.Select(Value),
                .. row.Parameters, number, .. ProgressValues(progress, n, end)];
            cells = string.Join('\t', values);
        }
        else if (row.Status == "Error")
            cells = $"[{n}/{_total}]";
        return row with { ConsoleCells = cells, ConsoleTitles = n == start ? _titles : null };
    }

    public void Write(OptimizationRow row, double netProfit)
    {
        if (!string.IsNullOrEmpty(row.ConsoleCells) && _settings.ShowProgress)
        {
            int width = WindowWidth();
            if (width != _windowWidth)
            {
                _windowWidth = width;
                _table = new OptimizationTable(_titles, _widths, width);
                _table.WriteHeader(_write);
            }
            _table.WriteRow(_write, row.ConsoleCells.Split('\t'), row.Status, row.Message, netProfit);
        }
        else if (row.Status == "Error")
            _write($"{row.ConsoleCells} Error | {row.Message.ReplaceLineEndings(" ")}");
    }
}
