using System.Text.Json;
using AlgoTrade.Core.StockDataReader;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.ReportViewer;

internal static class Benchmark
{
    public static object Read(string home, string file, CancellationToken token)
    {
        var closes = SingleTraderBinary.ReadDailyCloses(file, token);
        var warnings = new List<string>();
        var series = new Dictionary<string, SortedDictionary<DateOnly, double>> { ["hold"] = closes };
        foreach (string symbol in new[] { "XU100", "XU030" })
        {
            token.ThrowIfCancellationRequested();
            try
            {
                string config = Path.Combine(home, "inputs/configs/appConfig/AppConfig.json");
                using var json = JsonDocument.Parse(File.ReadAllBytes(config),
                    new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                string root = json.RootElement.GetProperty("AppSettings").GetProperty("DataDirectories")
                    .GetProperty("CsvFilesDir").GetString() ?? "";
                if (string.IsNullOrWhiteSpace(root)) throw new InvalidDataException();
                string path = Path.Combine(root, "IMKBX", "G", symbol + ".csv");
                using var reader = new StockDataReader();
                var meta = reader.ReadMetaData(path);
                if (meta["GrafikSembol"] != "IMKBX'" + symbol || meta["GrafikPeriyot"] != "G")
                    throw new InvalidDataException();
                var prices = new SortedDictionary<DateOnly, double>();
                foreach (var bar in reader.ReadDataFast(path, shouldStop: () => token.IsCancellationRequested))
                {
                    var date = DateOnly.FromDateTime(bar.DateTime);
                    if (closes.ContainsKey(date) && (!(bar.Close > 0) || !double.IsFinite(bar.Close) || !prices.TryAdd(date, bar.Close)))
                        throw new InvalidDataException();
                }
                token.ThrowIfCancellationRequested();
                if (prices.Count >= 2) series.Add(symbol, prices);
                else warnings.Add(symbol + " için iki ortak gün bulunamadı.");
            }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException or InvalidOperationException
                or KeyNotFoundException or UnauthorizedAccessException or ArgumentException or FormatException)
            {
                warnings.Add(symbol + " okunamadı. CsvFilesDir altında IMKBX/G/" + symbol + ".csv dosyasını kontrol edin.");
            }
        }
        return new { series, warnings };
    }
}
