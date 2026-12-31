extern alias report;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Traders;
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
    [TestMethod]
    public async Task StrategyComparisonUsesSavedMetricsAndDailyEquity()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        await using var server = builder.Build();
        report::AlgoTrade.ReportViewer.Viewer.Map(server, _home);
        await server.StartAsync();
        using var http = new HttpClient { BaseAddress = new Uri(server.Urls.Single()) };
        Assert.AreEqual(0, (await Read("/comparison/runs")).GetProperty("items").GetArrayLength());
        StringAssert.Contains(await http.GetStringAsync("/strategy-comparison"), "Strategy Comparison");
        StringAssert.Contains(await http.GetStringAsync("/comparison.js"), "LightweightCharts");
        string dir = Directory.CreateDirectory(Path.Combine(_home, "inputs/binaries")).FullName;
        File.WriteAllText(Path.Combine(dir, "invalid.stb"), "invalid");
        foreach (var (symbol, strategy) in new[] { ("VIP-X030-T", "SimpleStrategy"),
            ("VIP-X030-T", "SuperTrendStrategy"), ("THYAO", "SimpleStrategy") })
        {
            var read = App["ReadData"]!;
            read["ReadMode"] = "SingleData";
            read["ReadSingleData"]!["SingleData"]!["StockDataFile"] = RegressionFile(symbol + ".csv");
            read["DefaultFilter"]!["FilterMode"] = "All";
            App["StrategyConfig"]!["Id"] = strategy;
            App["StrategyConfig"]!["Args"] = new JsonObject();
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            engine.LoadData();
            engine.ConfigureSingleTraders(1);
            engine.Init();
            var trader = engine.TraderManager.GetSingleTrader(0);
            var snapshot = new SingleTraderBinary(trader, engine.Settings.ForSymbol(engine.SymbolName));
            try { engine.Run(); }
            finally { engine.Terminate(); }
            snapshot.SaveGroupAccount(Path.Combine(dir, symbol + "-" + strategy + ".stb"));
        }
        var listing = await Read("/comparison/runs");
        Assert.AreEqual(1, listing.GetProperty("unreadable").GetInt32());
        var items = listing.GetProperty("items").EnumerateArray().ToArray();
        Assert.AreEqual(3, items.Length);
        foreach (var row in items)
        {
            string id = row.GetProperty("id").GetString()!;
            var result = await Read("/comparison/run/" + id);
            var baseline = await Read("/run/" + id);
            Assert.AreEqual(1024, row.GetProperty("bars").GetInt32());
            Assert.IsFalse(string.IsNullOrWhiteSpace(row.GetProperty("strategy").GetString()));
            Assert.AreEqual(baseline.GetProperty("metrics").GetRawText(), result.GetProperty("metrics").GetRawText());
            Assert.AreEqual(baseline.GetProperty("stats").GetProperty("All").GetProperty("Net").GetRawText(),
                result.GetProperty("net").GetRawText());
            var days = result.GetProperty("daily");
            Assert.IsTrue(days.GetArrayLength() >= 2);
            Assert.AreEqual(baseline.GetProperty("daily").GetArrayLength(), days.GetArrayLength());
            int i = 0;
            foreach (var original in baseline.GetProperty("daily").EnumerateArray())
            {
                Assert.AreEqual(original.GetProperty("End").GetString()![..10], days[i].GetProperty("date").GetString());
                Assert.AreEqual(original.GetProperty("EndCapital").GetDouble(), days[i++].GetProperty("equity").GetDouble());
            }
        }
        string vip = items.First(x => x.GetProperty("symbol").GetString()!.EndsWith("VIP-X030-T")).GetProperty("id").GetString()!;
        string endpoint = "/comparison/benchmark/" + vip;
        string market = Directory.CreateDirectory(Path.Combine(_home, "csv/IMKBX/G")).FullName;
        App["DataDirectories"]!["CsvFilesDir"] = Path.Combine(_home, "csv");
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var missing = await Read(endpoint);
        Assert.AreEqual(2, missing.GetProperty("warnings").GetArrayLength());
        Assert.AreEqual(936.75, missing.GetProperty("series").GetProperty("hold").GetProperty("2013-07-16").GetDouble());
        foreach (string code in new[] { "XU100", "XU030" })
        {
            File.WriteAllLines(Path.Combine(market, code + ".csv"), [
                "# GrafikSembol : IMKBX'" + code, "# GrafikPeriyot : G", "# BarCount : 3",
                "0;2013.07.11;00:00:00;99;99;99;99;1;1",
                "1;2013.07.12;00:00:00;100;100;100;100;1;1",
                "2;2013.07.16;00:00:00;105;105;105;105;1;1"
            ]);
        }
        var prices = await Read(endpoint);
        Assert.AreEqual(0, prices.GetProperty("warnings").GetArrayLength());
        foreach (string code in new[] { "XU100", "XU030" })
        {
            var daily = prices.GetProperty("series").GetProperty(code);
            Assert.AreEqual(2, daily.EnumerateObject().Count());
            Assert.AreEqual(105, daily.GetProperty("2013-07-16").GetDouble());
            Assert.IsFalse(daily.TryGetProperty("2013-07-15", out _));
        }
        var first = items[0];
        File.AppendAllText(Path.Combine(dir, first.GetProperty("name").GetString()!), "changed");
        using var stale = await http.GetAsync("/comparison/run/" + first.GetProperty("id").GetString());
        Assert.AreEqual(System.Net.HttpStatusCode.Conflict, stale.StatusCode);
        await server.StopAsync();

        async Task<JsonElement> Read(string path) => await http.GetFromJsonAsync<JsonElement>(path);
    }
}
