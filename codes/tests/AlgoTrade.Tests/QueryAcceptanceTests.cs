using AlgoTrade.Core.Configuration;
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
    [TestMethod, TestCategory("QueryAcceptance")]
    public void LegacyStrategyWithoutQueryFiles()
    {
        CopyRealData();
        var original = Measure();
        foreach (string key in new[] { "QueryConfig", "MultipleQueryConfig", "QueryScannerConfig" })
        {
            App.AsObject().Remove(key);
            File.Delete(Path.Combine(Path.GetDirectoryName(ConfigPath)!, key + ".json"));
        }
        Directory.Delete(Path.Combine(_home, "inputs/scripts/queries"), true);
        Assert.AreEqual(original, Measure());

        (int Bars, int Trades, double Net, double Commission) Measure()
        {
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            var config = AppConfigLoader.Load(ConfigPath);
            Assert.IsTrue(global::ConfigLog.Lines(config.AppSettings).Any(x => x.StartsWith("Resolved Symbol")));
            using var engine = new AlgoTrader(config);
            engine.LoadData();
            engine.ConfigureSingleTraders(1);
            var trader = engine.TraderManager.GetSingleTrader(0);
            engine.Init();
            try { engine.Run(); }
            finally { engine.Terminate(); }
            Assert.IsTrue(trader.TradeHistory.Count > 0);
            Assert.AreEqual(0, trader.QuerySummaries.Count);
            return (trader.ProcessedBarCount, trader.TradeHistory.Count, trader.Metrics.NetProfit, trader.Metrics.TotalCommission);
        }
    }

    [TestMethod, TestCategory("QueryAcceptance")]
    public void QueryOnlyMemoryAndReset()
    {
        string source = RegressionFile("Long/VIP-X030-T.csv");
        if (!File.Exists(source)) source = RegressionFile("VIP-X030-T.csv");
        var read = App["ReadData"]!;
        read["ReadMode"] = "SingleData";
        read["DefaultFilter"]!["FilterMode"] = "All";
        read["ReadSingleData"]!["SingleData"]!["StockDataFile"] = source;
        App["QueryConfig"]!["Id"] = "SimpleQuery";
        App["QueryConfig"]!["Version"] = "v1";
        App["QueryConfig"]!["Args"] = new JsonObject();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var counts = new List<int>();
        for (int iteration = 1; iteration <= 4; iteration++)
        {
            var trader = engine.ConfigureQuery();
            engine.Init();
            int count = engine.Bars.Count;
            long start = GC.GetAllocatedBytesForCurrentThread();
            try
            {
                for (int i = 0; i < count; i++) trader.RunOneStep(i);
            }
            finally { engine.Terminate(); }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
            counts.Add(trader.QuerySummaries.Single().Matches);
            Assert.AreEqual(count, trader.ProcessedBarCount);
            Assert.AreEqual(0, trader.Lists.BarCount);
            Assert.AreEqual(0, trader.TradeHistory.Count);
            TestContext.WriteLine($"MEMORY {iteration} bars={count} matches={counts.Last()} allocated={allocated} managed={GC.GetTotalMemory(true)}");
        }
        Assert.IsTrue(counts.First() > 0);
        Assert.AreEqual(1, counts.Distinct().Count());
    }

    [TestMethod, TestCategory("QueryAcceptance")]
    [DataRow("v1")]
    [DataRow("v2")]
    public void HylySlopeTriggersBothDirections(string version)
    {
        CopyRealData();
        App["StrategyConfig"]!["Id"] = "SimpleHYLYStrategy";
        App["StrategyConfig"]!["Version"] = version;
        App["StrategyConfig"]!["Args"] = new JsonObject();
        App["QueryConfig"]!["Id"] = "SimpleHYLYQuery";
        App["QueryConfig"]!["Version"] = version;
        App["QueryConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { BuyModeIndex = 2, SellModeIndex = 2 });
        var signals = App["TradeParamsConfig"]!["Args"]!["Signals"]!;
        signals["BuyModeIndex"] = 2;
        signals["SellModeIndex"] = 2;
        signals["FlatModeIndex"] = -1;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var trader = engine.ConfigureQuery(TraderRunMode.StrategyAndQuery);
        engine.Init();
        var seen = QueryDirection.None;
        try
        {
            for (int i = 0; i < engine.Bars.Count; i++)
            {
                trader.RunOneStep(i);
                var direction = trader.CurrentQuery.Result.Direction;
                Assert.AreEqual(trader.RawStrategySignal == TradeSignals.Buy, direction == QueryDirection.Buy);
                Assert.AreEqual(trader.RawStrategySignal == TradeSignals.Sell, direction == QueryDirection.Sell);
                seen |= direction;
            }
        }
        finally { engine.Terminate(); }
        Assert.AreEqual(QueryDirection.Mixed, seen);
    }

    // 102 numaralı barın açılışı 15:34, kapanışı 15:35. Ham SAT ilk kez bu barda oluşur.
    [TestMethod, TestCategory("QueryAcceptance")]
    [DataRow("15:34:00", "16:00:00", true, false, true, true)]
    [DataRow("15:34:00", "16:00:00", false, false, false, true)]
    [DataRow("15:35:00", "16:00:00", true, false, false, true)]
    [DataRow("14:00:00", "15:35:00", true, false, true, false)]
    [DataRow("14:00:00", "15:35:00", true, true, true, true)]
    [DataRow("19:00:00", "10:00:00", true, true, false, false)]
    [DataRow("15:00:00", "10:00:00", true, false, true, true)]
    public void FilterClockBoundary(string start, string end, bool includeStart, bool includeEnd,
        bool queryMatch, bool strategyMatch)
    {
        CopyRealData();
        var filter = new { FilterTime = true, Start = start, End = end, IncludeStart = includeStart, IncludeEnd = includeEnd };
        App["QueryConfig"]!["Id"] = "SimpleQuery";
        App["QueryConfig"]!["Version"] = "v1";
        App["QueryConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { Filter = filter });
        var trade = App["TradeParamsConfig"]!["Args"]!;
        trade["TradeFilter"] = JsonSerializer.SerializeToNode(filter);
        trade["FilterManagementMode"] = "Strategy";
        trade["Signals"]!["TimeFilterEnabled"] = true;
        trade["Signals"]!["TimeFilterModeIndex"] = 0;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var trader = engine.ConfigureQuery(TraderRunMode.StrategyAndQuery);
        engine.Init();
        try
        {
            for (int i = 0; i <= 102; i++) trader.RunOneStep(i);
            Assert.AreEqual(TradeSignals.Sell, trader.RawStrategySignal);
            Assert.AreEqual(queryMatch, trader.CurrentQuery.Result.Matched);
            Assert.AreEqual(strategyMatch, trader.StrategySignal == TradeSignals.Sell);
        }
        finally { engine.Terminate(); }
    }

    public static IEnumerable<object[]> QueryProfiles()
    {
        string config = Path.Combine(AppContext.BaseDirectory, "inputs/configs/appConfig/QueryConfig.json");
        var queries = JsonNode.Parse(File.ReadAllText(config))!["Queries"]!.AsArray();
        Assert.AreEqual(34, queries.Count);
        foreach (var query in queries)
        {
            string id = query!["Id"]!.GetValue<string>();
            foreach (var version in query["Versions"]!.AsArray())
                yield return [id, version!["Id"]!.GetValue<string>()];
        }
    }

    [TestMethod, DynamicData(nameof(QueryProfiles)), TestCategory("QueryAcceptance")]
    public void VerifyQueryProfile(string id, string version)
    {
        string folder = RegressionFile("Long");
        string[] files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.csv") : [RegressionFile("VIP-X030-T.csv")];
        Assert.IsTrue(files.Length > 0);
        foreach (string file in files)
        {
            var read = App["ReadData"]!;
            read["ReadMode"] = "SingleData";
            read["DefaultFilter"]!["FilterMode"] = "All";
            read["ReadSingleData"]!["SingleData"]!["StockDataFile"] = file;
            App["StrategyConfig"]!["Id"] = id.Replace("Query", "Strategy");
            App["QueryConfig"]!["Id"] = id;
            foreach (string key in new[] { "StrategyConfig", "QueryConfig" })
            {
                App[key]!["Version"] = version;
                App[key]!["Args"] = new JsonObject();
            }
            var filtered = JsonSerializer.SerializeToNode(new
            {
                Filter = new
                {
                    FilterDays = true, Days = new[] { "Monday", "Wednesday", "Friday" },
                    FilterTime = true, Start = "10:00:00", End = "16:00:00",
                    IncludeStart = true, IncludeEnd = false, CloseAtSessionEnd = true, SessionEnd = "17:00:00"
                }
            })!;
            var trade = App["TradeParamsConfig"]!["Args"]!;
            trade["TradeFilter"] = filtered["Filter"]!.DeepClone();
            trade["FilterManagementMode"] = "Strategy";
            foreach (string key in new[] { "Day", "Time", "SessionEnd" })
            {
                trade["Signals"]![key + "FilterEnabled"] = true;
                trade["Signals"]![key + "FilterModeIndex"] = 0;
            }
            trade["Signals"]!["FlatModeIndex"] = -1;
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            engine.LoadData();
            Assert.IsTrue(engine.Bars.Count >= 1024);
            var trader = engine.ConfigureQuery(TraderRunMode.StrategyAndQuery);
            engine.Init();
            var trace = new QueryResult[engine.Bars.Count];
            var allowed = new bool[trace.Length];
            var strategy = (StrategyBase)trader.Strategy;
            var plots = strategy.GetPlotIndicators().Values.Where(x => x.Length == trace.Length).Take(2).ToArray();
            if (id == "SimpleMostQuery") Array.Reverse(plots);
            if (id == "SuperTrendQuery") plots = [plots[0], strategy.GetPlotSeries().First().Values];
            try
            {
                for (int i = 0; i < trace.Length; i++)
                {
                    trader.RunOneStep(i);
                    trace[i] = trader.CurrentQuery.Result;
                    var raw = trader.RawStrategySignal switch
                    {
                        TradeSignals.Buy => QueryDirection.Buy,
                        TradeSignals.Sell => QueryDirection.Sell,
                        _ => QueryDirection.None
                    };
                    if (trace[i].Ready)
                    {
                        double first = plots.Length > 0 ? plots[0][i] : trader.CurrentQuery.Close;
                        double second = plots.Length > 1 ? plots[1][i] : trader.CurrentQuery.Close;
                        if ((double.IsFinite(first) ? first : 0) != trace[i].First ||
                            (double.IsFinite(second) ? second : 0) != trace[i].Second)
                            Assert.Fail($"{id} {version} bar {i} plot={first}/{second} query={trace[i]}");
                    }
                    if (raw != QueryDirection.None)
                    {
                        var side = raw == QueryDirection.Buy ? PositionType.Long : PositionType.Short;
                        var open = trader.CurrentQuery.Time;
                        allowed[i] = strategy.AllowEntry(side, open) && !strategy.ShouldCloseSession(open, trader.BarCloseTime);
                    }
                    if (trace[i].Direction != raw)
                        Assert.Fail($"{file} {id} {version} bar {i} strategy={raw} query={trace[i]}");
                }
            }
            finally { engine.Terminate(); }
            var summary = trader.QuerySummaries.Single();
            Assert.IsTrue(summary.ReadyBars > 0);
            trader = engine.ConfigureQuery();
            engine.Init();
            try
            {
                for (int i = 0; i < trace.Length; i++)
                {
                    trader.RunOneStep(i);
                    if (trace[i] != trader.CurrentQuery.Result)
                        Assert.Fail($"{id} {version} bar {i} combined={trace[i]} only={trader.CurrentQuery.Result}");
                }
            }
            finally { engine.Terminate(); }
            Assert.AreEqual(0, trader.TradeHistory.Count);
            var only = trader.QuerySummaries.Single();
            Assert.AreEqual(summary.Matches, only.Matches);
            Assert.AreEqual(summary.ReadyBars, only.ReadyBars);
            Assert.AreEqual(summary.FirstMatch?.Index, only.FirstMatch?.Index);
            Assert.AreEqual(summary.LastMatch?.Index, only.LastMatch?.Index);
            App["QueryConfig"]!["Args"] = filtered;
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            trader = engine.ConfigureQuery();
            trader.SetQuery(AppConfigLoader.LoadQuery(AppConfigLoader.Load(ConfigPath).AppSettings));
            int blocked = 0;
            int minutes = int.Parse(engine.SymbolPeriod, System.Globalization.CultureInfo.InvariantCulture);
            engine.Init();
            try
            {
                for (int i = 0; i < trace.Length; i++)
                {
                    trader.RunOneStep(i);
                    var row = trader.CurrentQuery;
                    var expected = trace[i];
                    if (expected.Matched)
                    {
                        var open = row.Time;
                        var reason = open.AddMinutes(minutes).TimeOfDay >= TimeSpan.FromHours(17) ? "EndOfSession"
                            : open.DayOfWeek is not (DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday) ? "Day"
                            : open.Hour is < 10 or >= 16 ? "Time" : "";
                        if (reason.Length != 0)
                        {
                            expected = expected with { Direction = QueryDirection.None, Reason = reason };
                            blocked++;
                        }
                    }
                    if (allowed[i] != row.Result.Matched)
                        Assert.Fail($"{id} {version} bar {i} strategy allows={allowed[i]} filtered={row.Result}");
                    if (expected != row.Result)
                        Assert.Fail($"{id} {version} bar {i} {row.Time} expected={expected} filtered={row.Result}");
                }
            }
            finally { engine.Terminate(); }
            Assert.AreEqual(only.Matches - blocked, trader.QuerySummaries.Single().Matches);
            TestContext.WriteLine($"FILTER {id} {version} {blocked}");
            TestContext.WriteLine($"PROFILE {Path.GetFileName(file)} {id} {version} {trace.Length} {only.ReadyBars} {only.Matches} {only.FirstMatch?.Index} {only.LastMatch?.Index}");
        }
    }
}
