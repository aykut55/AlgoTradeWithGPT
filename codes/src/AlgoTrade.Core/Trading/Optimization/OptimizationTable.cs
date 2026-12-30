using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using System.Globalization;

namespace AlgoTrade.Core.Trading.Optimization;

// Yalnızca konsol yerleşimi değişir. Sütun sırası ve sayısal hassasiyet korunur.
internal sealed class OptimizationTable
{
    private readonly string[] _fields;
    private readonly string[] _titles;
    private readonly int[] _widths;
    private readonly string _separator;
    private readonly int _limit;
    private readonly int _breakBefore = -1;

    public OptimizationTable(string[] titles, int[] widths, int windowWidth)
    {
        _limit = windowWidth > 1 ? windowWidth - 1 : int.MaxValue;
        _fields = titles;
        _titles = titles;
        _widths = widths;
        _separator = " | ";
        if (Length() > _limit)
        {
            var compact = titles.Select((title, i) => Compact(title, widths[i])).ToArray();
            _titles = compact.Select(c => c.Title).ToArray();
            _widths = compact.Select(c => Math.Max(c.Width, c.Title.Length)).ToArray();
            if (Length() > _limit)
                _separator = "|";
            // Dar ekranda süre ve bellek alanlarını aynı satırda tut.
            int progress = Array.LastIndexOf(titles, "#") + 1;
            if (Length() > _limit && progress < titles.Length)
            {
                int suffix = _widths.Skip(progress).Sum() + titles.Length - progress - 1;
                int prefix = Length() - suffix - 1;
                if (suffix <= _limit && prefix <= _limit)
                    _breakBefore = progress;
            }
        }
    }

    private int Length() => _widths.Sum() + (_widths.Length - 1) * _separator.Length;

    private static (string Title, int Width) Compact(string title, int width) => title switch
    {
        "Net Score" => ("Score", 7),
        "Net Return %" => ("Net%", 9),
        "Gross Return %" => ("Gross%", 9),
        "Score Return %" => ("Pts%", 8),
        "Win%" => ("Win%", 6),
        "PFNet" => ("PFNet", 6),
        "GetiriMaxDD(Net) %" => ("DD Net%", 8),
        "GetiriMaxDD(Brut) %" => ("DD Brüt%", 8),
        "Comm Count" => ("Comm#", 7),
        "Commission" => ("Comm", 11),
        "ExecTime(ms)" => ("ms", 6),
        "FastEmaPeriod" => ("Fast", 5),
        "SlowEmaPeriod" => ("Slow", 5),
        "Progress %" => ("Done%", 7),
        "Elapsed" => ("Elapsed", 8),
        "Remaining" => ("Left", 8),
        "Avg(ms)" => ("Avg ms", 6),
        "RAM(MB)" => ("RAM MB", 6),
        _ => (title, width)
    };

    public void WriteHeader(Action<string> write)
    {
        foreach (string line in Lines(_titles).Append(new string('-', Math.Min(_limit, Length()))))
            ConsoleOutput.TableLine(write, line, ConsoleOutput.Whole(line, HeaderColor));
    }

    private static ConsoleColor? HeaderColor => ConsoleOutput.Colors.TableColorMode == TableColorMode.None
        ? null : ConsoleOutput.Colors.Header;

    internal static ConsoleColor? CellColor(string field, string value)
    {
        ConsoleColor? color = null;
        if (field is "[cur/tot]" or "Progress" or "Progress %")
            color = ConsoleOutput.Colors.Progress;
        else if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) && double.IsFinite(number))
            color = field switch
            {
                "Net Profit" or "Gross Profit" or "Net PnL" or "Net Return %" or "Gross Return %" or
                "Score Return %" or "Return%" or "Delta PnL" or "Delta Return" or "Net Score" => ConsoleOutput.Compare(number),
                "PF" or "PFNet" or "PF Brüt" => ConsoleOutput.Compare(number, 1),
                _ => null
            };
        return color;
    }

    public void WriteRow(Action<string> write, string[] cells, string status, string message, double? netProfit = null)
    {
        string note = status == "Completed" ? "" : $" | {status} {message.ReplaceLineEndings(" ")}";
        if (note.Length > 0 && Length() + note.Length > _limit)
        {
            // Elenen adaylarda boş metrik hücresini kullan. Tam neden dosyada da yer alır.
            int index = Array.FindIndex(cells, 2, c => c == "-");
            if (index >= 0 && status == "Skipped" && _widths[index] >= status.Length)
            {
                cells[index] = status;
                note = "";
            }
        }
        var theme = ConsoleOutput.Colors;
        bool cellMode = theme.TableColorMode == TableColorMode.Cell && status == "Completed";
        ConsoleColor? rowColor = theme.TableColorMode == TableColorMode.None ? null : status switch
        {
            "Error" => theme.Error,
            "Skipped" => theme.Warning,
            _ => theme.TableColorMode == TableColorMode.Row ? ConsoleOutput.Compare(netProfit) : null
        };
        var parts = new List<ColorSpan>();
        foreach (string line in Lines(cells, note, cellMode ? parts : null))
        {
            ConsoleOutput.TableLine(write, line, cellMode ? parts : ConsoleOutput.Whole(line, rowColor));
            parts.Clear();
        }
    }

    private IEnumerable<string> Lines(string[] cells, string note = "", List<ColorSpan>? parts = null)
    {
        var line = new System.Text.StringBuilder();
        for (int i = 0; i < cells.Length; i++)
        {
            string cell = cells[i].PadLeft(Math.Min(_widths[i], _limit));
            if (line.Length > 0 && (i == _breakBefore || line.Length + _separator.Length + cell.Length > _limit))
            {
                yield return line.ToString();
                line.Clear();
            }
            if (line.Length > 0)
                line.Append(_separator);
            ConsoleColor? tint = parts == null ? null : CellColor(_fields[i], cells[i]);
            while (cell.Length > _limit)
            {
                if (tint.HasValue) parts!.Add(new(0, _limit, tint.Value));
                yield return cell[.._limit];
                cell = cell[_limit..];
            }
            if (tint.HasValue)
            {
                int padding = cell.Length - cell.TrimStart().Length;
                parts!.Add(new(line.Length + padding, cell.Length - padding, tint.Value));
            }
            line.Append(cell);
        }
        if (line.Length + note.Length > _limit)
        {
            yield return line.ToString();
            line.Clear();
            note = note.TrimStart(' ', '|');
        }
        while (note.Length > _limit)
        {
            yield return note[.._limit];
            note = note[_limit..];
        }
        line.Append(note);
        if (line.Length > 0)
            yield return line.ToString();
    }
}
