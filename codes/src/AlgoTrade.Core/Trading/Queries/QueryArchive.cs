using System.Text.Json;

namespace AlgoTrade.Core.Trading.Queries;

public static class QueryArchive
{
    internal sealed record Summary(string RunId, string SymbolName, string SymbolPeriod, QuerySummary[] Results,
        int? BarCount = null, DateTime? Start = null, DateTime? End = null, int ChartVersion = 0);
    public sealed record Candle(int Index, long Time, double Open, double High, double Low, double Close,
        double? First, double? Second);

    private static string FileIn(string folder, string name)
    {
        string path = Path.Combine(folder, name);
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Bağlantılı arşiv dosyası kullanılamaz.");
        return path;
    }

    private static Summary Read(string folder)
    {
        var summary = JsonSerializer.Deserialize<Summary>(File.ReadAllBytes(FileIn(folder, "Summary.json")), QueryManager.Options)
            ?? throw new InvalidDataException("Özet bulunamadı.");
        if (summary.RunId != RunOutput.ReadId(folder) || summary.Results is not { Length: > 0 })
            throw new InvalidDataException("Koşum kimliği veya sonuçlar geçersiz.");
        return summary;
    }

    public static Candle[] Window(string folder, int start, int count, int column)
    {
        var summary = Read(folder);
        int total = summary.BarCount ?? 0;
        if (summary.ChartVersion != 1 || start < 0 || start >= total || count is < 1 or > 3000 ||
            column < 0 || column >= summary.Results.Length)
            throw new InvalidDataException("Grafik veya aralık kullanılamıyor.");
        long stride = 40L + 16L * summary.Results.Length;
        using var input = File.Open(FileIn(folder, "Chart.bin"), FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        if (input.Length != stride * total) throw new InvalidDataException("Eksik grafik verisi.");
        using var reader = new BinaryReader(input);
        var rows = new Candle[Math.Min(count, total - start)];
        for (int i = 0; i < rows.Length; i++)
        {
            input.Position = (start + i) * stride;
            long time = (reader.ReadInt64() - DateTime.UnixEpoch.Ticks) / TimeSpan.TicksPerSecond;
            double open = reader.ReadDouble(), high = reader.ReadDouble(), low = reader.ReadDouble(), close = reader.ReadDouble();
            input.Position += 16L * column;
            double first = reader.ReadDouble(), second = reader.ReadDouble();
            rows[i] = new(start + i, time, open, high, low, close, double.IsFinite(first) ? first : null,
                double.IsFinite(second) ? second : null);
        }
        return rows;
    }

    // Önceki raporlar ve asıl JSONL arşivi korunur.
    public static int WriteReports(string home, bool multiple, Action<string> log)
    {
        string root = Path.Combine(home, "outputs", "queries", multiple ? "multiple" : "single", "Archive");
        int written = 0;
        if (Directory.Exists(root) && !File.GetAttributes(root).HasFlag(FileAttributes.ReparsePoint))
        {
            foreach (var folder in Directory.EnumerateDirectories(root))
            {
                if (RunStop.Check()) throw new OperationCanceledException();
                if (File.GetAttributes(folder).HasFlag(FileAttributes.ReparsePoint)) continue;
                string temp = Path.Combine(folder, ".reports-" + Guid.NewGuid().ToString("N"));
                try
                {
                    var summary = Read(folder);
                    FileIn(folder, "Matches.jsonl");
                    Directory.CreateDirectory(temp);
                    QueryMatchTable.Write(folder, temp, summary);
                    string target = Path.Combine(folder, "Reports-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff"));
                    Directory.Move(temp, target);
                    written++;
                    log(target);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or
                    InvalidDataException or KeyNotFoundException or ArgumentException)
                {
                    log($"Atlandı · {folder} · {e.Message}");
                }
                finally
                {
                    if (Directory.Exists(temp)) Directory.Delete(temp, true);
                }
            }
        }
        return written;
    }
}
