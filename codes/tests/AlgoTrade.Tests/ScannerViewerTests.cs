extern alias report;
using AlgoTrade.Core.Trading.Scanning;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod, TestCategory("QueryAcceptance")]
    public async Task ScannerViewersReadLiveAndReplayArchivedRows()
    {
        PrepareScan();
        App["QueryScannerConfig"]!["Id"] = 0;
        App["QueryScannerConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Market = "VIP", Symbols = new[] { "VIP-X030-T" }, TimeFrames = new[] { "01" }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        await using var server = builder.Build();
        report::AlgoTrade.ReportViewer.Viewer.Map(server, _home);
        await server.StartAsync();
        string origin = server.Urls.Single();
        using var http = new HttpClient { BaseAddress = new Uri(origin), Timeout = TimeSpan.FromSeconds(30) };
        http.DefaultRequestHeaders.Add("Origin", origin);
        http.DefaultRequestHeaders.Add("X-Query-Replay", "1");
        foreach (string path in new[] { "/strategy-scanner", "/scanner.js", "/scanner.css", "/query-scanner",
            "/query-scanner.js", "/query-report", "/query-report.js", "/lightweight-charts.js", "/" })
            Assert.IsTrue((await http.GetStringAsync(path)).Length > 100, path);

        var strategy = StrategyScanner.Run(_home, "New", _ => { }, default);
        var query = QueryScanner.Run(_home, "New", _ => { }, default);
        bool sawLive = false;
        var current = QueryScanner.Run(_home, "New", line =>
        {
            if (line.StartsWith("[1/"))
            {
                CheckLive().GetAwaiter().GetResult();
                sawLive = true;
            }
        }, default);
        Assert.IsTrue(sawLive);
        Assert.AreNotEqual(query.Id, current.Id);
        var next = StrategyScanner.Run(_home, "New", _ => { }, default);
        Assert.AreNotEqual(strategy.Id, next.Id);
        Assert.AreEqual(2, (await Read("/scanner/runs")).GetArrayLength());
        Assert.AreEqual(2, (await Read("/queries/runs")).GetArrayLength());
        var archived = await Read($"/queries/snapshot?id={query.Id}&after=0");
        var entry = archived.GetProperty("rows")[0];
        Assert.AreEqual("OK", entry.GetProperty("status").GetString());
        var replay = await Replay($"/queries/replay?id={query.Id}&number=1");
        Assert.AreEqual(entry.GetProperty("alias").GetString(), replay.GetProperty("alias").GetString());
        var run = (await Read("/query-report/runs")).EnumerateArray().Single(r => r.GetProperty("kind").GetString() == "replay");
        string reportId = run.GetProperty("id").GetString()!;
        var matches = await http.GetStringAsync($"/query-report/matches?id={reportId}");
        Assert.IsTrue(matches.Length > 0);
        var chart = await Read($"/query-report/chart?id={reportId}&start=0&count=50&column=0");
        Assert.IsTrue(chart.GetRawText().Length > 200);
        var rows = await Read($"/scanner/rows?id={strategy.Id}&after=0");
        Assert.AreEqual(2, rows.GetArrayLength());
        var result = await Replay($"/scanner/replay?id={strategy.Id}&number=1");
        var reportItem = (await Read("/catalog")).EnumerateArray().Single(r =>
            r.GetProperty("name").GetString() == result.GetProperty("path").GetString());
        var summary = await Read("/run/" + reportItem.GetProperty("id").GetString());
        Assert.IsTrue(summary.GetRawText().Length > 100);
        await server.StopAsync();

        async Task CheckLive()
        {
            var latest = (await Read("/queries/runs"))[0].GetProperty("id").GetString();
            var state = await Read($"/queries/snapshot?id={latest}&after=0");
            Assert.AreEqual("Running", state.GetProperty("state").GetProperty("status").GetString());
            Assert.AreEqual(1, state.GetProperty("rows").GetArrayLength());
        }

        async Task<JsonElement> Read(string path) => await http.GetFromJsonAsync<JsonElement>(path);

        async Task<JsonElement> Replay(string path)
        {
            using var content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            using var response = await http.PostAsync(path, content);
            string body = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(response.IsSuccessStatusCode, $"{path} {response.StatusCode} {body}");
            return JsonSerializer.Deserialize<JsonElement>(body);
        }
    }
}
