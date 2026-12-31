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
    [DataRow("SimpleADXStrategy", "SimpleADXQuery")]
    [DataRow("SimpleAlphaTrendStrategy", "SimpleAlphaTrendQuery")]
    [DataRow("SimpleATRStrategy", "SimpleATRQuery")]
    [DataRow("SimpleBollingerStrategy", "SimpleBollingerQuery")]
    [DataRow("SimpleCMFStrategy", "SimpleCMFQuery")]
    [DataRow("SimpleComboStrategy", "SimpleComboQuery")]
    [DataRow("SimpleComboStrategyRule001", "SimpleComboQueryRule001")]
    [DataRow("SimpleComboStrategyRule002", "SimpleComboQueryRule002")]
    [DataRow("SimpleComboStrategyRule003", "SimpleComboQueryRule003")]
    [DataRow("SimpleDIStrategy", "SimpleDIQuery")]
    [DataRow("SimpleHHVLLVStrategy", "SimpleHHVLLVQuery")]
    [DataRow("SimpleHYLYStrategy", "SimpleHYLYQuery")]
    [DataRow("SimpleIchimokuStrategy", "SimpleIchimokuQuery")]
    [DataRow("SimpleKairiStrategy", "SimpleKairiQuery")]
    [DataRow("SimpleMACDStrategy", "SimpleMACDQuery")]
    [DataRow("SimpleMAStrategy", "SimpleMAQuery")]
    [DataRow("SimpleMavilimWStrategy", "SimpleMavilimWQuery")]
    [DataRow("SimpleMFIStrategy", "SimpleMFIQuery")]
    [DataRow("SimpleMomentumStrategy", "SimpleMomentumQuery")]
    [DataRow("SimpleOTTStrategy", "SimpleOTTQuery")]
    [DataRow("SimpleParabolicSARStrategy", "SimpleParabolicSARQuery")]
    [DataRow("SimplePMaxStrategy", "SimplePMaxQuery")]
    [DataRow("SimpleRSIStrategy", "SimpleRSIQuery")]
    [DataRow("SimpleStochasticStrategy", "SimpleStochasticQuery")]
    [DataRow("SimpleSuperTrendStrategy", "SimpleSuperTrendQuery")]
    [DataRow("SimpleTillsonT3Strategy", "SimpleTillsonT3Query")]
    [DataRow("SimpleWaveTrendStrategy", "SimpleWaveTrendQuery")]
    [DataRow("Strategy001_BarAcilisi", "Query001_BarAcilisi")]
    [DataRow("Strategy002_MaDamar", "Query002_MaDamar")]
    [DataRow("Strategy003_SaatReferansi", "Query003_SaatReferansi")]
    [DataRow("Strategy004_MAStrategy", "Query004_MAQuery")]
    public void QueryCatalogReadsStrategyEntryWithoutTrading(string strategy, string query)
    {
        CopyRealData();
        App["StrategyConfig"]!["Id"] = strategy;
        App["StrategyConfig"]!["Args"] = new JsonObject();
        App["QueryConfig"]!["Id"] = query;
        App["QueryConfig"]!["Args"] = new JsonObject();
        App["TradeParamsConfig"]!["Args"]!["Signals"]!["FlatModeIndex"] = -1;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var trader = engine.ConfigureQuery(TraderRunMode.StrategyAndQuery);
        engine.Init();
        try
        {
            for (int i = 0; i < engine.Bars.Count; i++)
            {
                trader.RunOneStep(i);
                var direction = trader.RawStrategySignal switch
                {
                    TradeSignals.Buy => QueryDirection.Buy,
                    TradeSignals.Sell => QueryDirection.Sell,
                    _ => QueryDirection.None
                };
                Assert.AreEqual(direction, trader.CurrentQuery.Result.Direction, $"{query} bar {i}");
            }
        }
        finally { engine.Terminate(); }
        var expected = trader.QuerySummaries.Single();
        Assert.IsTrue(expected.ReadyBars > 0);
        trader = engine.ConfigureQuery();
        engine.Init();
        try { engine.Run(); }
        finally { engine.Terminate(); }
        static QueryRow? WithoutOrders(QueryRow? r) => r is QueryRow row
            ? row with { StrategySignal = null, AppliedCommand = null } : null;
        Assert.AreEqual(expected with { FirstMatch = WithoutOrders(expected.FirstMatch),
            LastMatch = WithoutOrders(expected.LastMatch), LastBar = WithoutOrders(expected.LastBar) },
            trader.QuerySummaries.Single());
        Assert.AreEqual(0, trader.TradeHistory.Count);
        App["QueryConfig"]!["Version"] = "v2";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.IsTrue(AppConfigLoader.LoadQuery(AppConfigLoader.Load(ConfigPath).AppSettings).IsValidParameterCombination());
    }

    [TestMethod]
    public void QueryRestartsClearPendingMatchesWithoutChangingInputs()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var trader = engine.ConfigureQuery();
        var source = trader.Data;
        var id = trader.Id;
        var parameters = trader.TradeParams;
        trader.Init();
        for (int i = 0; i < engine.Bars.Count; i++) trader.RunOneStep(i);
        var summary = trader.QuerySummaries.Single();
        Assert.IsTrue(summary.Matches > 0);
        foreach (bool reset in new[] { false, true })
        {
            if (reset) trader.Reset();
            trader.Init();
            Assert.AreEqual(id, trader.Id);
            Assert.AreSame(parameters, trader.TradeParams);
            Assert.AreSame(source, trader.Data);
            Assert.AreEqual(0, trader.ProcessedBarCount);
            Assert.AreEqual(0, trader.QuerySummaries.Single().Matches);
            Assert.IsNull(trader.QuerySummaries.Single().LastBar);
            for (int i = 0; i < engine.Bars.Count; i++) trader.RunOneStep(i);
            Assert.AreEqual(summary, trader.QuerySummaries.Single());
        }
        trader.Terminate();
    }

    [TestMethod]
    public void QueryObserversPreserveConsensusAndMainTrades()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var original = engine.ConfigureMultipleTrader();
        engine.Init();
        try { engine.Run(); }
        finally { engine.Terminate(); }
        var decisions = original.Decisions.ToArray();
        var trades = original.Lists.AppliedCommandList.ToArray();
        var accounts = JsonSerializer.SerializeToElement(new { ema = original.Results[0].Id, trend = "QueryOnly" });
        var mixed = engine.ConfigureMultipleTraderWithQueries(accounts);
        using var output = new QueryReport(_home, engine, mixed);
        engine.Init();
        try { engine.Run(); }
        finally { engine.Terminate(); }
        output.Publish(mixed.QuerySummaries);
        CollectionAssert.AreEqual(decisions, mixed.Decisions.ToArray());
        CollectionAssert.AreEqual(trades, mixed.Lists.AppliedCommandList.ToArray());
        Assert.AreEqual(3, mixed.QuerySummaries.Count);
        Assert.IsNull(mixed.QuerySummaries[1].LastBar!.Value.StrategySignal);
        Assert.AreEqual(mixed.Children[0].StrategySignal, mixed.QuerySummaries[0].LastBar!.Value.StrategySignal);
        Assert.AreEqual(mixed.MainTrader.StrategySignal, mixed.QuerySummaries[2].LastBar!.Value.StrategySignal);
    }

    [TestMethod]
    public void QueryChartsRetainCandlesAndArchiveReports()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        for (int pass = 0; pass < 2; pass++)
        {
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            engine.LoadData();
            var group = engine.ConfigureMultipleQueries();
            using var report = new QueryReport(_home, engine, group);
            engine.Init();
            engine.Run(default, new BarProgress(5, _ => { }));
            engine.Terminate();
            string folder = report.Publish(group.QuerySummaries);
            foreach (var pair in group.QuerySummaries.Select((s, i) => (s, i)))
            {
                int index = engine.Bars.Count - 1;
                var last = QueryArchive.Window(folder, index, 300, pair.i).Single();
                Assert.AreEqual(engine.Bars[index].Close, last.Close);
                Assert.AreEqual(pair.s.LastBar!.Value.Result.First, last.First);
            }
            Assert.ThrowsExactly<InvalidDataException>(() => QueryArchive.Window(folder, -1, 5, 0));
        }
        string exported = "";
        Assert.AreEqual(1, QueryArchive.WriteReports(_home, true, s => exported = s));
        foreach (var file in new[] { "Matches.txt", "Matches.csv" })
            Assert.IsTrue(File.Exists(Path.Combine(exported, file)));
    }

    [TestMethod]
    public void QueryScriptsRunFromMenuWithAndWithoutTrading()
    {
        PrepareScan();
        App["QueryScannerConfig"]!["Id"] = 0;
        App["QueryScannerConfig"]!["Args"] = new JsonObject();
        App["ScriptConfig"]!["Args"] = new JsonObject();
        var scan = Execute("10_RunQueryScannerWithProgressAsync.csx");
        Assert.AreEqual(1, scan.GetProperty("Done").GetInt32());
        var single = Execute("11_RunSingleQueryWithProgressAsync.csx");
        Assert.AreEqual("QueryOnly", single.GetProperty("Mode").GetString());
        const string multiple = "12_RunMultipleQueryWithProgressAsync.csx";
        var pure = Execute(multiple);
        Assert.IsFalse(pure.TryGetProperty("ClosedTrades", out _));
        App["ScriptConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { Mode = "StrategyAndQuery" });
        var mixed = Execute(multiple);
        Assert.IsTrue(mixed.GetProperty("ClosedTrades").GetInt32() >= 0);
        Assert.AreEqual(pure.GetProperty("Queries").GetArrayLength(), mixed.GetProperty("Queries").GetArrayLength());
    }

    [TestMethod]
    public void QueryScanAxesAndOptionalMatchFiles()
    {
        PrepareScan();
        App["QueryScannerConfig"]!["Id"] = 0;
        string source = Path.Combine(_home, "csv", "VIP", "01", "VIP-X030-T.csv");
        string sample = File.ReadAllText(source);
        string[] symbols = ["VIP-X030-T", "VIP-X10XB"];
        string[] periods = ["01", "05"];
        // Aynı örnekle yalnızca seri seçimini ve kayıtların ayrılmasını kontrol et.
        foreach (string symbol in symbols)
        foreach (string period in periods)
        {
            string dir = Directory.CreateDirectory(Path.Combine(_home, "csv", "VIP", period)).FullName;
            File.WriteAllText(Path.Combine(dir, symbol + ".csv"), sample.Replace(symbols[0], symbol)
                .Replace("# GrafikPeriyot    : 1", "# GrafikPeriyot    : " + period[1]));
        }
        var queries = new[] { "SimpleQuery", "SuperTrendQuery" }
            .Select(id => new { Id = id, Version = "v1", Alias = id, Enabled = true, Args = new { } }).ToArray();
        foreach (int n in new[] { 1, 2 })
        foreach (int m in new[] { 1, 2 })
        foreach (int q in new[] { 1, 2 })
        {
            bool details = q == 2;
            App["QueryScannerConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
            {
                Symbols = symbols.Take(n), TimeFrames = periods.Take(m), Queries = queries.Take(q),
                MatchesOnly = details, ParallelEnabled = true
            });
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            var run = QueryScanner.Run(_home, "New", _ => { }, default);
            var rows = QueryScannerResults.Snapshot(_home, run.Id, 0).Rows;
            Assert.AreEqual(n * m * q, run.Done);
            Assert.AreEqual(run.Done, rows.Count(r => r.Status == "OK"), string.Join(",", rows.Select(x => x.Message)));
            string folder = Path.Combine(_home, "outputs/queryScanner/Current/Matches");
            Assert.AreEqual(details, Directory.Exists(folder));
            if (details)
            {
                Assert.AreEqual(n * m, Directory.GetFiles(folder).Length);
                foreach (var group in rows.Chunk(q))
                {
                    string file = Path.Combine(folder, $"{group[0].Number:D8}.jsonl");
                    var records = File.ReadLines(file).Select(s => JsonSerializer.Deserialize<JsonElement>(s)).ToArray();
                    foreach (var row in group)
                        Assert.AreEqual(row.Summary!.Matches, records.Count(x => x.GetProperty("Alias").GetString() == row.Alias));
                }
            }
        }
    }

    [TestMethod]
    public void QueryScannerResumesWithSameWindowAndKeepsItsOwnArchive()
    {
        PrepareScan();
        App["QueryScannerConfig"]!["Id"] = 0;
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
        var selected = rows.First(r => r.Status == "OK");
        Assert.AreEqual(selected.Alias, QueryScannerResults.Replay(_home, completed.Id, selected.Number, default));
        var replay = Path.Combine(_home, "outputs/queries/replay/Current");
        Assert.IsTrue(File.Exists(Path.Combine(replay, "Chart.bin")));
        Assert.IsFalse(Directory.Exists(Path.Combine(_home, "outputs/queries/multiple/Current")));
        args["LastNBars"] = 13;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidDataException>(() => QueryScannerResults.Replay(_home, completed.Id, selected.Number, default));
        Assert.ThrowsExactly<InvalidOperationException>(() => QueryScanner.Run(_home, "Continue", _ => { }, default));
    }
}
