using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Queries;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AlgoTrade.Core.Trading.Scanning;

internal sealed class QueryScanPlan
{
    internal readonly ScannerSettings Settings;
    internal readonly ScanSeries[] Series;
    internal readonly JsonElement Profile;
    internal readonly string[] Names;
    internal readonly string Fingerprint;
    internal int Width => Names.Length;
    private readonly AppSettings app;
    private readonly List<Func<IQuery>> factories = [];
    private readonly QueryOutput output;
    private readonly QueryRule rule;
    private readonly int window;
    internal readonly bool MatchesOnly;

    internal QueryScanPlan(string home)
    {
        string path = Path.Combine(home, "inputs/configs/appConfig/AppConfig.json");
        app = AppConfigLoader.Load(path).AppSettings;
        Profile = AppConfigLoader.ReadQueryScanner(path);
        var axes = JsonNode.Parse(Profile.GetRawText())!.AsObject();
        MatchesOnly = axes["MatchesOnly"]?.GetValue<bool>() ?? false;
        foreach (string field in new[] { "MatchesOnly", "Queries", "Rule", "ResultScope", "LastNBars" }) axes.Remove(field);
        axes["Strategies"] = new JsonArray();
        Settings = axes.Deserialize<ScannerSettings>()!;
        if (Settings.ThreadCount < 1 || Settings.ConsoleMode is not ("Compact" or "Detailed"))
            throw new InvalidDataException("QueryScannerConfig ThreadCount veya ConsoleMode geçersiz.");
        output = Profile.GetProperty("Mode").Deserialize<QueryOutput>(QueryManager.Options);
        rule = Profile.GetProperty("Rule").Deserialize<QueryRule>(QueryManager.Options);
        window = Profile.GetProperty("ResultScope").GetString() switch
        {
            "AllBars" => int.MaxValue,
            "LastBar" => 1,
            "LastNBars" => Profile.GetProperty("LastNBars").GetInt32(),
            _ => throw new InvalidDataException("ResultScope geçersiz.")
        };
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(window);
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Group" };
        List<string> names = [];
        List<object> versions = [];
        foreach (var item in Profile.GetProperty("Queries").EnumerateArray())
        {
            if (item.TryGetProperty("Enabled", out var enabled) && !enabled.GetBoolean()) continue;
            var link = JsonNode.Parse(item.GetRawText())!.AsObject();
            link["File"] = app.ConfigLinks["QueryConfig"].GetProperty("File").GetString();
            var factory = AppConfigLoader.CompileQuery(app, JsonSerializer.SerializeToElement(link));
            var query = factory.Create();
            ScanPlan.CheckPart(query.Alias);
            if (!keys.Add(query.Alias)) throw new InvalidDataException($"Tekrarlanan sorgu: {query.Alias}");
            if (output != QueryOutput.Consensus) names.Add(query.Alias);
            factories.Add(factory.Create);
            versions.Add(new { item, factory.Source, query.Schema, Parameters = query.GetParameters() });
        }
        if (factories.Count == 0) throw new InvalidDataException("En az bir etkin sorgu gerekli.");
        if (output != QueryOutput.Independent) names.Add("Group");
        Names = names.ToArray();
        Series = ScanMarkets.Discover(app, Settings);
        if (Series.Length == 0) throw new InvalidDataException("Taranacak seri yok.");
        var identity = new { Series, versions, output, rule, window, MatchesOnly, Filter = ScanPlan.Filter(app, ""),
            Build = typeof(QueryScanPlan).Module.ModuleVersionId };
        Fingerprint = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(identity)));
    }

    internal QueryScanRow[] Execute(int index, int slot, ScanActivityWriter activity, CancellationToken token,
        string replayHome = "", QueryScanRow? expected = null, string details = "")
    {
        var series = Series[index];
        int first = checked(index * Width + 1);
        var started = DateTime.UtcNow;
        void Stage(string text) => activity.Set(new ScanWork(slot, first, first + Width - 1, series.Market,
            series.Symbol, series.Period, string.Join(", ", Names), text, started));
        QueryScanRow Row(int offset, string status, string message, QuerySummary? result) =>
            new(first + offset, series.Market, series.Symbol, series.Period, Names[offset], status, message, result);
        QueryScanRow[] rows;
        series.Verify();
        try
        {
            Stage("Veri okunuyor");
            var read = app.ReadData with { ReadMode = ReadMode.SingleData,
                ReadSingleData = app.ReadData.ReadSingleData with { SingleData = ScanPlan.Filter(app, series.File) } };
            using var worker = new AlgoTrader(new AppConfig(app with { ReadData = read }));
            if (series.Size >= 0) worker.LoadData();
            if (!worker.IsDataReady)
            {
                string reason = series.Size < 0 ? "CSV bulunamadı." : "Filtreye uygun bar yok.";
                rows = Names.Select((_, i) => Row(i, "Skipped", reason, null)).ToArray();
            }
            else
            {
                if ((worker.SymbolName.Contains((char)39) && !worker.SymbolName.StartsWith(series.Folder + "'", StringComparison.OrdinalIgnoreCase))
                    || !AppSettings.SymbolKey(worker.SymbolName).Equals(series.Symbol, StringComparison.OrdinalIgnoreCase)
                    || StockPeriod.Normalize(worker.SymbolPeriod) != series.Period)
                    throw new InvalidDataException("CSV sembolü veya periyodu uyuşmuyor.");
                Stage("Sorgular hazırlanıyor");
                var group = worker.ConfigureMultipleQueries(new(output, rule, factories.Select(f => f()).ToArray()));
                int from = Math.Max(0, worker.Bars.Count - window);
                using var report = expected == null ? null : new QueryReport(replayHome, worker, group, from, true);
                try
                {
                    using var matches = details.Length == 0 ? null : new StreamWriter(details) { NewLine = "\r\n" };
                    if (report == null)
                    {
                        group.SetQueryOutput(from, matches == null ? null : (alias, row) =>
                            matches.WriteLine(JsonSerializer.Serialize(new { Alias = alias, Row = row }, QueryManager.Options)));
                    }
                    worker.Init();
                    worker.Run(token, new BarProgress(5, Stage));
                }
                finally { worker.Terminate(); }
                rows = group.QuerySummaries.Select((result, i) => Row(i, "OK", "", result)).ToArray();
                if (report != null)
                {
                    token.ThrowIfCancellationRequested();
                    series.Verify();
                    if (!rows.Contains(expected)) throw new InvalidDataException("Tekrar koşum özeti kayıtla uyuşmuyor.");
                    report.Publish(group.QuerySummaries);
                }
            }
        }
        catch (Exception e) when (expected == null && e is not OperationCanceledException)
        {
            rows = Names.Select((_, i) => Row(i, "Error", e.Message, null)).ToArray();
        }
        finally { activity.Clear(slot); }
        series.Verify();
        return rows;
    }
}

public sealed record QueryScanRow(int Number, string Market, string Symbol, string Period,
    string Alias, string Status, string Message, QuerySummary? Summary);
