using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Scanning;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Queries;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod]
    public void ConfigLogHandlesMultipleQueryWithoutProfileId()
    {
        App["MultipleQueryConfig"]!.AsObject().Remove("Id");
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var settings = AppConfigLoader.Load(ConfigPath).AppSettings;
        var lines = global::ConfigLog.Lines(settings).ToArray();
        int group = Array.FindIndex(lines, line => line.StartsWith("MultipleQueryConfig"));
        Assert.IsTrue(group >= 0);
        Assert.IsFalse(lines[group + 1].TrimStart().StartsWith("Id "));
        Assert.IsTrue(lines.Any(line => line.StartsWith("Resolved Symbol")));
    }

    [TestMethod]
    [DataRow("Simple", 50, 50)]
    [DataRow("SimpleMost", 21, 14)]
    [DataRow("SuperTrend", 10, 21)]
    public void QueryMatchesRawEntriesAndLeavesHistoryIntact(string name, int warmup, int second)
    {
        CopyRealData();
        App["StrategyConfig"]!["Id"] = name + "Strategy";
        App["StrategyConfig"]!["Args"] = new JsonObject();
        App["QueryConfig"]!["Id"] = name + "Query";
        App["TradeParamsConfig"]!["Args"]!["Signals"]!["FlatModeIndex"] = -1;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        engine.ConfigureSingleTraders(1);
        var trader = engine.TraderManager.GetSingleTrader(0);
        engine.Init();
        try { engine.Run(); }
        finally { engine.Terminate(); }
        var baseline = trader.TradeHistory.Select(t => (t.EntryBarIndex, t.ExitBarIndex, t.Direction)).ToArray();
        double profit = trader.Metrics.NetProfit;
        double commission = trader.Metrics.TotalCommission;

        trader = engine.ConfigureQuery(TraderRunMode.StrategyAndQuery);
        engine.Init();
        try
        {
            for (int i = 0; i < engine.Bars.Count; i++)
            {
                trader.RunOneStep(i);
                var row = trader.CurrentQuery;
                Assert.AreEqual(i >= warmup, row.Result.Ready);
                Assert.AreEqual(i, row.Index);
                var direction = trader.RawStrategySignal switch
                {
                    TradeSignals.Buy => QueryDirection.Buy,
                    TradeSignals.Sell => QueryDirection.Sell,
                    _ => QueryDirection.None
                };
                Assert.AreEqual(direction, row.Result.Direction, $"{name} bar {i}");
            }
        }
        finally { engine.Terminate(); }
        CollectionAssert.AreEqual(baseline, trader.TradeHistory.Select(t => (t.EntryBarIndex, t.ExitBarIndex, t.Direction)).ToArray());
        Assert.AreEqual(profit, trader.Metrics.NetProfit);
        Assert.AreEqual(commission, trader.Metrics.TotalCommission);

        App["QueryConfig"]!["Version"] = "v2";
        App["QueryConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { Filter = new { FilterDays = true, Days = new[] { "Sunday" } } });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var query = AppConfigLoader.LoadQuery(AppConfigLoader.Load(ConfigPath).AppSettings);
        if (name == "Simple") Assert.AreEqual(12, query.GetParameters().GetProperty("FastEmaPeriod").GetInt32());
        trader.SetData(engine.GetData());
        trader.SetIndicators(engine.Indicators);
        trader.SetQuery(query);
        trader.Init();
        for (int i = 0; i < engine.Bars.Count; i++) trader.RunOneStep(i);
        Assert.AreEqual(engine.Bars.Count - second, trader.QuerySummaries.Single().ReadyBars);
        Assert.AreEqual(0, trader.QuerySummaries.Single().Matches);
        Assert.AreEqual(0, trader.TradeHistory.Count);
        Assert.AreEqual(0, trader.Lists.BarCount);
        Assert.IsFalse(trader.AnalysisCompleted);
        trader.Init();
        Assert.IsNull(trader.QuerySummaries.Single().LastBar);
        trader.RunOneStep(0);
        trader.Reset();
        Assert.AreEqual(0, trader.QuerySummaries.Single().Bars);
        Assert.AreSame(engine.GetData(), trader.Data);
        trader.Init();
        trader.Terminate();
    }

    [TestMethod]
    public void QueryProfileIsLazyAndRejectsInvalidParameters()
    {
        App["QueryConfig"]!["Args"]!["FastEmaPeriod"] = 50;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var settings = AppConfigLoader.Load(ConfigPath).AppSettings;
        Assert.ThrowsExactly<InvalidDataException>(() => AppConfigLoader.LoadQuery(settings));
        App["QueryConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { Unknown = 1 });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<JsonException>(() => AppConfigLoader.LoadQuery(AppConfigLoader.Load(ConfigPath).AppSettings));
        App["QueryConfig"]!["File"] = "MissingQuery.json";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var missing = AppConfigLoader.Load(ConfigPath).AppSettings;
        Assert.ThrowsExactly<FileNotFoundException>(() => AppConfigLoader.LoadQuery(missing));
    }

    [TestMethod]
    public void MultipleQueryUsesIndependentInstancesAndWaitsForEveryMember()
    {
        CopyRealData();
        App["MultipleQueryConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Output = "Both", Rule = "All",
            Members = new[]
            {
                new { Id = "SimpleQuery", Alias = "fast", Args = new { FastEmaPeriod = 2, SlowEmaPeriod = 4, BuyModeIndex = 3, SellModeIndex = 3 } },
                new { Id = "SimpleQuery", Alias = "slow", Args = new { FastEmaPeriod = 20, SlowEmaPeriod = 50, BuyModeIndex = 3, SellModeIndex = 3 } }
            }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var group = engine.ConfigureMultipleQueries();
        engine.Init();
        try
        {
            for (int i = 0; i < engine.Bars.Count; i++)
            {
                group.RunOneStep(i);
                Assert.AreEqual(i >= 50, group.MainTrader.CurrentQuery.Result.Ready);
                Assert.AreEqual(group.Children.All(child => child.CurrentQuery.Result.Matched),
                    group.MainTrader.CurrentQuery.Result.Matched);
            }
        }
        finally { engine.Terminate(); }
        var results = group.QuerySummaries;
        Assert.AreEqual(3, results.Count);
        Assert.AreEqual(508, results[0].ReadyBars);
        Assert.AreEqual(462, results[1].ReadyBars);
        Assert.AreEqual(0, group.TradeHistory.Count);
        Assert.AreEqual(0, group.Decisions.Count);
    }

    [TestMethod]
    public void QueryMenuAndWorkflowReturnSameSummary()
    {
        CopyRealData();
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        JsonNode Result(string choice)
        {
            var choices = new Queue<string>([choice, "0"]);
            new global::Program(engine, _home).Start(choices.Dequeue);
            var last = JsonNode.Parse(File.ReadAllText(Path.Combine(_home, "outputs/scripts/LastRun.json")))!;
            Assert.AreEqual("Completed", last["Status"]!.GetValue<string>());
            return last["Result"]!;
        }
        var loaded = Result("15a");
        Assert.IsTrue(JsonNode.DeepEquals(loaded, Result("15")));
        Assert.IsFalse(loaded.AsObject().ContainsKey("NetProfit"));
        App["RunMode"] = "Automatic";
        App["ScriptConfig"]!["File"] = "11_RunSingleQueryWithProgressAsync.csx";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var automatic = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(automatic, _home).Start();
        var script = JsonNode.Parse(File.ReadAllText(Path.Combine(_home, "outputs/scripts/LastRun.json")))!;
        Assert.IsTrue(JsonNode.DeepEquals(loaded, script["Result"]));
    }

    [TestMethod]
    public void QueryScannerResumesWithSameWindowAndKeepsItsOwnArchive()
    {
        PrepareScan();
        var args = JsonSerializer.SerializeToNode(new
        {
            Symbols = new[] { "VIP-X030-T", "MISSING" },
            Mode = "Both", ResultScope = "LastNBars", LastNBars = 12
        })!;
        App["QueryScannerConfig"]!["Args"] = args;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var stop = new CancellationTokenSource();
        var paused = QueryScanner.Run(_home, "New", line =>
        {
            if (line.StartsWith("[2/4]")) stop.Cancel();
        }, stop.Token);
        Assert.AreEqual("Paused", paused.Status);
        Assert.AreEqual(2, paused.Done);
        args["ParallelEnabled"] = true;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var completed = QueryScanner.Run(_home, "Continue", _ => { }, default);
        Assert.AreEqual(paused.Id, completed.Id);
        Assert.AreEqual(4, completed.Done);
        var rows = QueryScannerResults.Snapshot(_home, completed.Id, 0).Rows;
        Assert.AreEqual(2, rows.Count(x => x.Status == "Skipped"));
        Assert.AreEqual(2, rows.Count(x => x.Status == "OK" && x.Summary!.ReadyBars == 12));
        var parallel = QueryScanner.Run(_home, "New", _ => { }, default);
        CollectionAssert.AreEqual(rows, QueryScannerResults.Snapshot(_home, parallel.Id, 0).Rows);
        CollectionAssert.AreEqual(rows, QueryScannerResults.Snapshot(_home, completed.Id, 0).Rows);
        args["LastNBars"] = 13;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidOperationException>(() => QueryScanner.Run(_home, "Continue", _ => { }, default));
    }
}
