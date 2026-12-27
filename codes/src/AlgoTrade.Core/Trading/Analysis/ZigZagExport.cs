using System.Text.Json;

namespace AlgoTrade.Core.Trading.Analysis;

public sealed record ZigZagExportRequest(int StartBar, int EndBar, double[] Profiles,
    bool Lists, bool Pivots, bool Neighbors, bool Csv, bool Txt);

public static partial class ZigZagAnalysis
{
    public static string ExportSelection(ZigZagChartData chart, string exports, ZigZagExportRequest request,
        CancellationToken token)
    {
        if (request.StartBar < 0 || request.EndBar < request.StartBar || request.EndBar >= chart.Data.Bars.Count)
            throw new ArgumentException("Bar aralığı geçersiz.");
        var profiles = request.Profiles;
        var source = chart.Settings.DeviationPercents;
        if (profiles == null || profiles.Length == 0 || profiles.Length > source.Length
            || profiles.Any(d => !double.IsFinite(d) || d <= 0) || profiles.Distinct().Count() != profiles.Length)
            throw new ArgumentException("Profil seçimi geçersiz.");
        if (!(request.Csv || request.Txt) || !(request.Lists || request.Pivots || request.Neighbors))
            throw new ArgumentException("En az bir tablo ve dosya biçimi seçin.");
        var settings = chart.Settings with
        {
            DeviationPercents = profiles,
            WriteCsv = request.Lists && request.Csv, WriteTxt = request.Lists && request.Txt,
            WritePivotCsv = request.Pivots && request.Csv, WritePivotTxt = request.Pivots && request.Txt,
            WriteNeighborCsv = request.Neighbors && request.Csv, WriteNeighborTxt = request.Neighbors && request.Txt,
            SaveBinary = false
        };
        var events = new int[profiles.Length][];
        for (int k = 0; k < profiles.Length; k++)
        {
            token.ThrowIfCancellationRequested();
            int index = Array.IndexOf(source, profiles[k]);
            // Yalnızca grafikte sonradan düzenlenmiş eşikler için tam seri üzerinde önizleme gerekir.
            events[k] = index >= 0 ? chart.Events[index] : chart.Preview(profiles[k]);
        }
        string symbol = chart.Data.Metadata["GrafikSembol"];
        string period = chart.Data.Metadata["GrafikPeriyot"];
        static string Safe(string value) => new(value.Take(40).Select(ch =>
            char.IsLetterOrDigit(ch) || ch == '-' ? ch : '_').ToArray());
        string ticker = symbol[(symbol.LastIndexOf('\'') + 1)..];
        string name = $"{Safe(ticker)}_{Safe(period)}_{request.StartBar}_{request.EndBar}";
        string folder = Path.Combine(exports, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}");
        string temp = folder + ".partial";
        Directory.CreateDirectory(temp);
        try
        {
            var selection = new ZigZagChartData(chart.Data, settings, events);
            if (!WriteTables(selection, temp, request.StartBar, request.EndBar, token))
                throw new OperationCanceledException(token);
            var config = new { Symbol = symbol, Period = period, request.StartBar, request.EndBar,
                Bars = request.EndBar - request.StartBar + 1, Settings = settings };
            File.WriteAllText(Path.Combine(temp, "ExportConfig.json"),
                JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true })
                    .ReplaceLineEndings("\r\n") + "\r\n");
            token.ThrowIfCancellationRequested();
            Directory.Move(temp, folder);
        }
        finally
        {
            if (Directory.Exists(temp))
            {
                foreach (string file in OutputFiles) File.Delete(Path.Combine(temp, file));
                File.Delete(Path.Combine(temp, "ExportConfig.json"));
                Directory.Delete(temp);
            }
        }
        return folder;
    }

    private static bool WriteTables(ZigZagChartData chart, string folder, int from, int to, CancellationToken token)
    {
        var settings = chart.Settings;
        bool matrix = settings.WriteCsv || settings.WriteTxt || settings.WriteNeighborCsv || settings.WriteNeighborTxt;
        var columns = new List<byte[]>();
        bool stopped = false;
        using var csv = Writer(folder, "ZigZagPivots.csv", settings.WritePivotCsv);
        using var txt = Writer(folder, "ZigZagPivots.txt", settings.WritePivotTxt);
        void WritePivot(string deviation, string bar, string date, string time, string type,
            string price, string confirmation, string confirmed)
        {
            if (settings.WritePivotCsv)
                csv.WriteLine($"{deviation};{bar};{date};{time};{type};{price};{confirmation};{confirmed}");
            if (settings.WritePivotTxt)
                txt.WriteLine($"{deviation,16} | {bar,9} | {date,10} | {time,8} | {type,-4} | {price,16} | {confirmation,17} | {confirmed,9}");
        }
        WritePivot("DeviationPercent", "BarNo", "Date", "Time", "Type", "Price", "ConfirmationBarNo", "Confirmed");
        for (int k = 0; k < chart.Events.Length && !stopped; k++)
        {
            var points = chart.Events[k];
            var column = matrix ? new byte[to - from + 1] : Array.Empty<byte>();
            string percent = settings.DeviationPercents[k].ToString("R", Invariant);
            for (int j = 0; j < points.Length; j += 2)
            {
                token.ThrowIfCancellationRequested();
                if (RunStop.AtBoundary(j)) { stopped = true; break; }
                int index = Math.Abs(points[j]) - 1;
                if (index < from) continue;
                if (index > to) break;
                bool high = points[j] > 0;
                if (matrix) column[index - from] |= high ? Peak : Trough;
                if (settings.WritePivotCsv || settings.WritePivotTxt)
                {
                    var bar = chart.Data.Bars[index];
                    int confirmation = points[j + 1];
                    WritePivot(percent, index.ToString(Invariant), bar.DateTime.ToString("yyyy.MM.dd", Invariant),
                        bar.DateTime.ToString("HH:mm:ss", Invariant), high ? "Tepe" : "Dip",
                        (high ? bar.High : bar.Low).ToString("R", Invariant),
                        confirmation >= 0 ? confirmation.ToString(Invariant) : "", confirmation >= 0 ? "1" : "0");
                }
            }
            if (matrix) columns.Add(column);
        }
        return !stopped && (!matrix || WriteMatrix(chart, folder, from, to, columns, token));
    }
}
