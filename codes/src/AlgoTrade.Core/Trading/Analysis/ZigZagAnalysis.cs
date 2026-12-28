using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Analysis;

public sealed record ZigZagSettings(double[] DeviationPercents, bool IncludeUnconfirmedLastPivot,
    bool WriteTxt, bool WriteCsv, bool WritePivotCsv, bool WritePivotTxt = true,
    int LeftBarCount = 2, int RightBarCount = 2,
    bool WriteNeighborTxt = true, bool WriteNeighborCsv = true, bool SaveBinary = true)
{
    public double[] DefaultVisiblePercents { get; init; } = [1, 2, 3, 4, 5];
    public ZigZagQualitySettings Quality { get; init; } = new();
}

public sealed record ZigZagSummary(string Symbol, string Period, int Bars, int Profiles,
    long Troughs, long Peaks, string Folder);

public static partial class ZigZagAnalysis
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly string[] OutputFiles = ["ZigZagConfig.json", "ZigZagPivots.csv", "ZigZagPivots.txt",
        "ZigZagPivotLists.txt", "ZigZagPivotLists.csv", "ZigZagNeighbors.txt", "ZigZagNeighbors.csv", ZigZagChartData.FileName, "Summary.json"];
    private const byte Trough = 1, Peak = 2;
    private static readonly string[] Labels = ["0", "-1", "1", "2"];

    private static string Counts(string label, long dips, long tops) =>
        string.Create(Invariant, $"[ZigZag] {label,8} | Dip = {dips,7} | Tepe = {tops,7}");

    public static ZigZagSettings Load(string home)
    {
        string path = Path.Combine(home, "inputs", "configs", "appConfig", "ZigZagConfig.json");
        var settings = JsonSerializer.Deserialize<ZigZagSettings>(File.ReadAllBytes(path), new JsonSerializerOptions
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            RespectRequiredConstructorParameters = true
        }) ?? throw new InvalidDataException(path);
        var values = settings.DeviationPercents;
        if (values == null || values.Length == 0 || values.Any(x => !double.IsFinite(x) || x <= 0)
            || values.Distinct().Count() != values.Length)
            throw new InvalidDataException("DeviationPercents must contain distinct positive numbers.");
        if (settings.DefaultVisiblePercents == null || settings.DefaultVisiblePercents.Any(x => !double.IsFinite(x) || x <= 0))
            throw new InvalidDataException("DefaultVisiblePercents must contain positive numbers.");
        if (settings.LeftBarCount < 0 || settings.RightBarCount < 0)
            throw new InvalidDataException("LeftBarCount and RightBarCount must be non-negative.");
        if (!(settings.WriteCsv || settings.WriteTxt || settings.WritePivotCsv || settings.WritePivotTxt
            || settings.WriteNeighborTxt || settings.WriteNeighborCsv || settings.SaveBinary))
            throw new InvalidDataException("Enable at least one ZigZag output.");
        if (settings.Quality == null) throw new InvalidDataException("Quality ayarları geçersiz.");
        settings.Quality.Validate(values.Length);
        return settings;
    }

    public static ZigZagSummary? Export(AlgoTrader engine, string home, ZigZagSettings settings,
        Action<string> log, CancellationToken token, Action<ZigZagChartData> show)
    {
        if (!engine.IsDataReady) throw new InvalidOperationException("Load data before ZigZag analysis.");
        string root = Path.Combine(home, "outputs", "zigzag");
        using var output = new RunOutput(root, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}");
        string folder = output.Current;
        string temp = output.Pending;
        Directory.CreateDirectory(temp);
        var values = settings.DeviationPercents;
        var events = new List<int[]>();
        long troughs = 0, peaks = 0;
        bool stopped = false;
        ZigZagSummary result = null!;
        File.WriteAllText(Path.Combine(temp, "ZigZagConfig.json"),
            JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true })
                .ReplaceLineEndings("\r\n") + "\r\n");
        foreach (double deviation in values)
        {
            token.ThrowIfCancellationRequested();
            if (RunStop.Check()) { stopped = true; break; }
            string percent = deviation.ToString("R", Invariant);
            var points = new List<int>();
            int dips = 0, tops = 0;
            engine.Indicators.PriceAction.ZigZag(deviation, (index, direction, _, confirmation) =>
            {
                if (confirmation >= 0 || settings.IncludeUnconfirmedLastPivot)
                {
                    bool high = direction > 0;
                    points.Add(high ? index + 1 : -index - 1);
                    points.Add(confirmation);
                    if (high) tops++;
                    else dips++;
                }
            });
            events.Add(points.ToArray());
            troughs += dips;
            peaks += tops;
            log(Counts(percent + "%", dips, tops));
        }
        var chart = new ZigZagChartData(engine.GetData(), settings, events.ToArray());
        if (!stopped)
            stopped = !WriteTables(chart, temp, 0, engine.Bars.Count - 1, token);
        token.ThrowIfCancellationRequested();
        if (!stopped && !RunStop.Check())
        {
            result = new(engine.SymbolName, engine.SymbolPeriod, engine.Bars.Count, values.Length, troughs, peaks, folder);
            File.WriteAllText(Path.Combine(temp, "Summary.json"),
                JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true })
                    .ReplaceLineEndings("\r\n") + "\r\n");
            if (settings.SaveBinary) chart.Save(Path.Combine(temp, ZigZagChartData.FileName));
            output.Publish();
            if (settings.SaveBinary)
            {
                try
                {
                    string backup = Directory.CreateDirectory(Path.Combine(home, "inputs", "binaries", "zigzag")).FullName;
                    string path = Path.Combine(backup, output.RunId + ".zzb");
                    File.Copy(Path.Combine(folder, ZigZagChartData.FileName), path + ".tmp");
                    File.Move(path + ".tmp", path);
                    log($"[ZigZag] Backup | {path}");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    log($"[ZigZag] Yedek yazılamadı | {ex.Message}");
                }
            }
            log(Counts("Toplam", troughs, peaks) + " | " + folder);
            if (!RunStop.Check()) show(chart);
        }
        return result;
    }

    private static TextWriter Writer(string folder, string file, bool enabled) => enabled
        ? new StreamWriter(Path.Combine(folder, file), false, new UTF8Encoding(file.EndsWith(".csv")), 65536)
            { NewLine = "\r\n" }
        : TextWriter.Null;

    private static bool WriteMatrix(ZigZagChartData chart, string folder, int from, int to,
        List<byte[]> columns, CancellationToken token)
    {
        var settings = chart.Settings;
        var data = chart.Data;
        using var txt = Writer(folder, "ZigZagPivotLists.txt", settings.WriteTxt);
        using var csv = Writer(folder, "ZigZagPivotLists.csv", settings.WriteCsv);
        string[] profiles = settings.DeviationPercents.Select(v => "ZZ " + v.ToString("R", Invariant) + "%").ToArray();
        using var neighborTxt = Writer(folder, "ZigZagNeighbors.txt", settings.WriteNeighborTxt);
        using var neighborCsv = Writer(folder, "ZigZagNeighbors.csv", settings.WriteNeighborCsv);
        bool includeNeighbors = settings.WriteNeighborTxt || settings.WriteNeighborCsv;
        string[] titles = ["BarNo", "Date", "Time", "Open", "High", "Low", "Close", "Volume", "Size",
            .. profiles, "Dip", "Tepe", "Result", "Score", "DipPct", "TepePct", "DipPrice", "TepePrice"];
        int[] widths = [9, 10, 8, 12, 12, 12, 12, 14, 10, .. profiles.Select(t => t.Length),
            4, 4, 10, 6, 7, 7, 12, 12];
        const int firstProfile = 9;
        int summary = firstProfile + profiles.Length;
        int window = includeNeighbors ? checked(settings.LeftBarCount + settings.RightBarCount + 1) : 0;
        int sideWidth = checked(3 * window);
        var prices = new string[sideWidth];
        var neighbors = new string[checked(2 * sideWidth * profiles.Length)];
        void WriteNeighbors(string[] prefix)
        {
            if (settings.WriteNeighborCsv)
            {
                neighborCsv.Write(string.Join(';', prefix));
                neighborCsv.Write(';');
                neighborCsv.WriteLine(string.Join(';', neighbors));
            }
            if (settings.WriteNeighborTxt)
            {
                neighborTxt.Write(string.Join('\t', prefix));
                neighborTxt.Write('\t');
                neighborTxt.WriteLine(string.Join('\t', neighbors));
            }
        }
        if (includeNeighbors)
        {
            int index = 0;
            foreach (string profile in profiles)
            foreach (string side in new[] { "Dip", "Tepe" })
            for (int offset = -settings.LeftBarCount; offset <= settings.RightBarCount; offset++)
            {
                string name = profile + " " + side + offset.ToString("+0;-0;0", Invariant);
                neighbors[index++] = name + " Low";
                neighbors[index++] = name + " Close";
                neighbors[index++] = name + " High";
            }
            WriteNeighbors(titles);
        }
        var percentages = Enumerable.Range(0, profiles.Length + 1)
            .Select(n => (100.0 * n / profiles.Length).ToString("0.00", Invariant)).ToArray();
        var fields = new string[titles.Length];
        var line = new StringBuilder(512);
        void Write(string[] cells)
        {
            if (settings.WriteCsv) csv.WriteLine(string.Join(';', cells));
            if (settings.WriteTxt)
            {
                line.Clear();
                for (int k = 0; k < cells.Length; k++)
                {
                    if (k > 0) line.Append(" | ");
                    line.Append(' ', Math.Max(0, widths[k] - cells[k].Length)).Append(cells[k]);
                }
                txt.WriteLine(line);
            }
        }

        txt.WriteLine($"ZigZag | {data.Metadata["GrafikSembol"]} | {data.Metadata["GrafikPeriyot"]} | {to - from + 1} bar");
        txt.WriteLine("Dip = -1 | Tepe = 1 | Yok = 0 | Aynı barda dip ve tepe = 2 | Score = Tepe - Dip");
        Write(titles);
        txt.WriteLine(new string('-', line.Length));
        int i = from;
        for (; i <= to && !RunStop.AtBoundary(i); i++)
        {
            token.ThrowIfCancellationRequested();
            var bar = data.Bars[i];
            fields[0] = i.ToString(Invariant);
            fields[1] = bar.DateTime.ToString("yyyy.MM.dd", Invariant);
            fields[2] = bar.DateTime.ToString("HH:mm:ss", Invariant);
            fields[3] = bar.Open.ToString("R", Invariant);
            fields[4] = bar.High.ToString("R", Invariant);
            fields[5] = bar.Low.ToString("R", Invariant);
            fields[6] = bar.Close.ToString("R", Invariant);
            fields[7] = bar.Volume.ToString(Invariant);
            fields[8] = bar.Size.ToString(Invariant);
            int dips = 0, tops = 0;
            for (int k = 0; k < columns.Count; k++)
            {
                byte mask = columns[k][i - from];
                if ((mask & Trough) != 0) dips++;
                if ((mask & Peak) != 0) tops++;
                fields[firstProfile + k] = Labels[mask];
            }
            fields[summary] = dips.ToString(Invariant);
            fields[summary + 1] = tops.ToString(Invariant);
            fields[summary + 2] = dips > 0 && tops > 0 ? $"{dips}D,{tops}T" : dips > 0 ? $"{dips}D" : tops > 0 ? $"{tops}T" : "";
            fields[summary + 3] = (tops - dips).ToString(Invariant);
            fields[summary + 4] = percentages[dips];
            fields[summary + 5] = percentages[tops];
            fields[summary + 6] = dips > 0 ? fields[5] : "";
            fields[summary + 7] = tops > 0 ? fields[4] : "";
            Write(fields);
            if (includeNeighbors)
            {
                // Fiyatları bir kez hazırla. Sadece dönüş bildiren profil ve yönleri doldur.
                Array.Clear(neighbors);
                if (dips > 0 || tops > 0)
                {
                    int first = Math.Max(from, i - settings.LeftBarCount);
                    int last = i + Math.Min(settings.RightBarCount, to - i);
                    int start = 3 * (first - i + settings.LeftBarCount);
                    int length = 3 * (last - first + 1);
                    for (int j = first; j <= last; j++)
                    {
                        int column = 3 * (j - i + settings.LeftBarCount);
                        var neighbor = data.Bars[j];
                        prices[column] = neighbor.Low.ToString("R", Invariant);
                        prices[column + 1] = neighbor.Close.ToString("R", Invariant);
                        prices[column + 2] = neighbor.High.ToString("R", Invariant);
                    }
                    for (int k = 0; k < columns.Count; k++)
                    {
                        byte mask = columns[k][i - from];
                        int target = k * 2 * sideWidth + start;
                        if ((mask & Trough) != 0) Array.Copy(prices, start, neighbors, target, length);
                        if ((mask & Peak) != 0) Array.Copy(prices, start, neighbors, target + sideWidth, length);
                    }
                }
                WriteNeighbors(fields);
            }
        }
        return i > to;
    }
}
