extern alias report;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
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
    public async Task StabilityUsesSavedGridOnAllOptimizationPages()
    {
        CopyRealData();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        await using var server = builder.Build();
        report::AlgoTrade.ReportViewer.Viewer.Map(server, _home);
        await server.StartAsync();
        using var http = new HttpClient { BaseAddress = new Uri(server.Urls.Single()) };
        StringAssert.Contains(await http.GetStringAsync("/stability.js"), "stabilityGrid");
        foreach (var (config, page, api) in new[]
        {
            ("OptimizationConfig", "optimization", "opt"),
            ("ConfirmedOptimizationConfig", "confirmed-optimization", "confirmed-opt"),
            ("ConfirmedMultipleOptimizationConfig", "confirmed-multiple-optimization", "confirmed-multiple-opt")
        })
        {
            bool single = config == "OptimizationConfig";
            var args = App[config]!["Args"]!;
            args["OptimizationFrom"] = 1;
            args["OptimizationTo"] = 9;
            args["ParallelEnabled"] = false;
            if (single)
                args["StrategyParameters"] = JsonSerializer.SerializeToNode(new
                {
                    FastEmaPeriod = new { Min = 10, Max = 30, Step = 10 },
                    SlowEmaPeriod = new { Values = new[] { 40, 50, 60 } }
                });
            else
            {
                args["Side"] = "BuyOnly";
                args["StrategyParameters"] = JsonSerializer.SerializeToNode(new Dictionary<string, object>
                {
                    ["Buy.Trigger"] = new { Values = new[] { "Both" } },
                    ["Buy.LossConfirmationThreshold"] = new { Values = new[] { 0.25, 0.5, 0.75 } },
                    ["Buy.ProfitConfirmationThreshold"] = new { Values = new[] { 0.25, 0.5, 0.75 } },
                    ["Buy.MaxWaitBars"] = new { Values = new[] { 0 } }
                });
            }
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            engine.LoadData();
            engine.RunOptimization(_home, _ => { }, _ => { }, startMode: "New",
                confirmed: config == "ConfirmedOptimizationConfig", confirmedMultiple: config == "ConfirmedMultipleOptimizationConfig");
            StringAssert.Contains(await http.GetStringAsync("/" + page), "/stability.js");
            var data = await http.GetFromJsonAsync<JsonElement>($"/{api}/read?run=Current&offset=0&binary=0");
            var parameters = data.GetProperty("parameters").Deserialize<string[]>()!;
            var ranges = data.GetProperty("meta").GetProperty("Ranges");
            Assert.AreEqual(single ? 2 : 4, parameters.Length);
            foreach (var key in parameters) Assert.IsTrue(ranges.TryGetProperty(key, out _), key);
            var results = data.GetProperty("rows");
            Assert.AreEqual(9, results.GetArrayLength());
            Assert.AreEqual(5L, results[4].GetProperty("values")[0].GetInt64());
        }
        await server.StopAsync();
    }
}
