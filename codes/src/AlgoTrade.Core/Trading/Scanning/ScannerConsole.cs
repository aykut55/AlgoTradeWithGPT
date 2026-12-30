using AlgoTrade.Core.Trading.Optimization;
using System.Globalization;

namespace AlgoTrade.Core.Trading.Scanning;

internal sealed class ScannerConsole
{
    private readonly Action<string> write;
    private readonly int total;
    private readonly bool compact;
    private readonly Dictionary<string, string> names;
    private OptimizationTable table = null!;
    private int width = -1;
    private long lastProgress;

    internal ScannerConsole(ScannerSettings settings, int total, Action<string> write)
    {
        this.write = write;
        this.total = total;
        compact = settings.ConsoleMode == "Compact";
        names = settings.Strategies.ToDictionary(s => s.Key, s => s.Id);
        names.Add("Main", "Main");
        if (compact)
        {
            write("[Scanner] " + string.Join(" · ", settings.Strategies.Select(s => $"{s.Key} = {s.Id} {s.Version}")));
            Layout();
        }
    }

    private void Layout()
    {
        int current = OptimizationConsole.WindowWidth();
        if (current != width)
        {
            width = current;
            int digits = total.ToString(CultureInfo.InvariantCulture).Length;
            table = new OptimizationTable(
                ["Progress", "Market", "Symbol", "TF", "Strategy", "Net PnL", "Return%", "MaxDD%", "PF", "Trades", "Win%", "ms"],
                [Math.Max(8, digits * 2 + 3), 10, 12, 3, 18, 12, 9, 8, 6, 6, 6, 6], width);
            table.WriteHeader(write);
        }
    }

    private static string Format(double? n) => n?.ToString("F2", CultureInfo.InvariantCulture) ?? "-";

    internal void Write(ScanResult result, long elapsed)
    {
        var r = result.Row;
        var m = r.Metrics;
        string count = $"[{r.Number}/{total}]";
        if (compact)
        {
            Layout();
            string strategy = names[r.Key];
            if (names.Values.Count(name => name == strategy) > 1) strategy = r.Key;
            string[] cells = [count, r.Market, r.Symbol, r.Period, strategy, Format(m?.Net), Format(m?.ReturnPercent),
                Format(m?.Drawdown), Format(m?.ProfitFactor), m == null ? "-" : m.Trades.ToString(CultureInfo.InvariantCulture),
                Format(m?.WinRate), result.Milliseconds.ToString(CultureInfo.InvariantCulture)];
            bool colors = !Console.IsOutputRedirected;
            var original = colors ? Console.ForegroundColor : ConsoleColor.Gray;
            try
            {
                if (colors)
                    Console.ForegroundColor = r.Status switch
                    {
                        "Error" => ConsoleColor.Magenta,
                        "Skipped" => ConsoleColor.Yellow,
                        _ => m?.Net switch { > 0 => ConsoleColor.Green, < 0 => ConsoleColor.Red, _ => original }
                    };
                table.WriteRow(write, cells, r.Status == "OK" ? "Completed" : r.Status, r.Message);
            }
            finally
            {
                if (colors) Console.ForegroundColor = original;
            }

            if (r.Number == 1 || r.Number == total || r.Number % 25 == 0 || elapsed - lastProgress >= 10000)
            {
                lastProgress = elapsed;
                var remaining = TimeSpan.FromMilliseconds((double)elapsed / r.Number * (total - r.Number));
                var finish = DateTime.Now + remaining;
                write(FormattableString.Invariant($"{100.0 * r.Number / total:F2}% | {Duration(TimeSpan.FromMilliseconds(elapsed))} | ETA {Duration(remaining)} | Bitiş {finish:dd.MM HH:mm:ss} | RAM {Environment.WorkingSet / 1048576} MB"));
            }
        }
        else
        {
            string detail = m == null ? r.Message : FormattableString.Invariant($"Net {m.Net:F2} · {m.ReturnPercent:F2}%");
            write($"[Scanner] {count} · {r.Market} / {r.Symbol} / {r.Period} · {r.Key} · {r.Status} · {detail}");
        }
    }

    private static string Duration(TimeSpan time) =>
        FormattableString.Invariant($"{(long)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}");
}
