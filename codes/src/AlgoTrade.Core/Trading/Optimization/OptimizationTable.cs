namespace AlgoTrade.Core.Trading.Optimization;

// Yalnızca konsol yerleşimi değişir. Sütun sırası ve sayısal hassasiyet korunur.
internal sealed class OptimizationTable
{
    private readonly string[] _titles;
    private readonly int[] _widths;
    private readonly string _separator;
    private readonly int _limit;
    private readonly int _breakBefore = -1;

    public OptimizationTable(string[] titles, int[] widths, int windowWidth)
    {
        _limit = windowWidth > 1 ? windowWidth - 1 : int.MaxValue;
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
        foreach (string line in Lines(_titles))
            write(line);
        write(new string('-', Math.Min(_limit, Length())));
    }

    public void WriteRow(Action<string> write, string[] cells, string status, string message)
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
        foreach (string line in Lines(cells, note))
            write(line);
    }

    private IEnumerable<string> Lines(string[] cells, string note = "")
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
            while (cell.Length > _limit)
            {
                yield return cell[.._limit];
                cell = cell[_limit..];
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
