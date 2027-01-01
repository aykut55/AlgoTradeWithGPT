extern alias report;
using OptimizationViewer = report::AlgoTrade.ReportViewer.OptimizationViewer;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Scripting;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Optimization;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;
using System.Text.Json.Nodes;

[assembly: DoNotParallelize]

namespace AlgoTrade.Tests;

[TestClass]
public sealed class EngineTests
{
    [TestMethod]
    public void ResetAndInitKeepInputsAndClearRunState()
    {
        var trader = new SingleTrader();
        var id = trader.Id;
        var parameters = trader.TradeParams;
        var strategy = trader.Strategy;
        var data = trader.Data;
        parameters.Signals.GeneralModeIndex = 7;
        trader.ReportStrategyBlock(EntryBlockReason.Time);
        trader.Reset();
        Check();
        trader.ReportStrategyBlock(EntryBlockReason.Day);
        trader.Init();
        Check();

        void Check()
        {
            Assert.AreEqual(id, trader.Id);
            Assert.AreSame(parameters, trader.TradeParams);
            Assert.AreSame(strategy, trader.Strategy);
            Assert.AreSame(data, trader.Data);
            Assert.AreEqual(7, trader.Signals.GeneralModeIndex);
            Assert.AreEqual(EntryBlockReason.None, trader.EntryBlock);
            Assert.AreEqual(-1, trader.CurrentBarIndex);
            Assert.AreEqual(0, trader.ProcessedBarCount);
            Assert.IsFalse(trader.Position.IsOpen);
            Assert.AreEqual(0, trader.TradeHistory.Count);
        }
    }

    [TestMethod]
    public void CombinationNumberSelectsValuesDirectly()
    {
        var settings = new OptimizationSettings
        {
            TradeParams = new()
            {
                ["Signals.BuyModeIndex"] = new(0, 4, 2, null),
                ["Signals.GeneralModeIndex"] = new(null, null, null, [JsonSerializer.SerializeToElement(3), JsonSerializer.SerializeToElement(8)])
            }
        };
        var plan = new OptimizationPlan(settings, EmptyStrategy.Instance, default);
        Assert.AreEqual(6L, plan.Total);
        CollectionAssert.AreEqual(new[] { 2, 3 }, plan.Values(3).Select(x => x.GetInt32()).ToArray());
        CollectionAssert.AreEqual(new[] { 4, 8 }, plan.Values(6).Select(x => x.GetInt32()).ToArray());
    }
}

[TestClass]
public sealed partial class WorkflowTests
{
    private readonly string _home = Directory.CreateTempSubdirectory("AlgoTrade-Tests-").FullName;
    private string ConfigPath => Path.Combine(_home, "inputs/configs/appConfig/AppConfig.json");
    private string Runs => Path.Combine(_home, "inputs/scripts/runs");
    private JsonNode _config = null!;
    private JsonNode App => _config["AppSettings"]!;

    [TestInitialize]
    public void Prepare()
    {
        string source = Path.Combine(AppContext.BaseDirectory, "inputs");
        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            if (Path.GetExtension(file) is not (".json" or ".csx")) continue;
            string path = Path.Combine(_home, "inputs", Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.Copy(file, path);
        }

        _config = JsonNode.Parse(File.ReadAllText(ConfigPath))!;
        App["RunMode"] = "Automatic";
        App["ChartConfig"]!["Enabled"] = 0;
        App["SingleTraderCount"] = 1;
        App["SingleTraderProgressEveryPercent"] = 5;
        App["ScriptConfig"] = JsonSerializer.SerializeToNode(new { File = "01_RunSingleTraderWithProgressAsync.csx", RunOnAutomatic = true, Args = new { } });
        App["StrategyConfig"]!["Id"] = "SimpleStrategy";
        App["StrategyConfig"]!["Version"] = "v1";
        App["StrategyConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { FastEmaPeriod = 20, SlowEmaPeriod = 50 });
        App["TradeParamsConfig"]!["Id"] = 1;
        App["TradeParamsConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Signals = new { BuyEnabled = true, SellEnabled = true, BuyModeIndex = 0, SellModeIndex = 0 }
        });
        App["ReportConfig"]!["Id"] = 0;
        App["ReportConfig"]!["Args"] = new JsonObject();
        var optimization = App["OptimizationConfig"]!;
        optimization["Id"] = "SimpleStrategy";
        optimization["Version"] = "v1";
        // 40 sütunlu taramada 130. aday her zaman 20/50 olsun.
        var axis = new { Min = 5, Max = 200, Step = 5 };
        optimization["Args"] = JsonSerializer.SerializeToNode(new
        {
            StartMode = "Auto", OptimizationFrom = 1,
            StrategyParameters = new { FastEmaPeriod = axis, SlowEmaPeriod = axis },
            TradeParams = new { }, FixedStrategyParameters = new { }, FixedTradeParams = new { }
        });
        App["OptimizationConfig"]!["Args"]!["RunOnAutomatic"] = false;
        App["OptimizationConfig"]!["Args"]!["OptimizationTo"] = 3;
        App["ReportConfig"]!["Args"]!["Enabled"] = false;
    }

    private void CopyRealData()
    {
        var read = App["ReadData"]!;
        var single = read["ReadSingleData"]!["SingleData"]!;
        // Bu testler VIP-X030-T 01 bekler. Kullanıcının etkin dosyası veya CSV dizini değişebilir.
        string original = RegressionFile("VIP-X030-T.csv");
        string local = Path.Combine(_home, Path.GetFileName(original));
        using var reader = File.OpenText(original);
        using var writer = new StreamWriter(local) { NewLine = "\r\n" };
        int bars = 0;
        while (bars < 512 && reader.ReadLine() is string line)
        {
            if (line.StartsWith("# BarCount")) line = "# BarCount : 512";
            if (!line.StartsWith('#') && line.Length > 0) bars++;
            writer.WriteLine(line);
        }
        Assert.AreEqual(512, bars);
        read["ReadMode"] = "SingleData";
        read["DefaultFilter"]!["FilterMode"] = "All";
        single["StockDataFile"] = local;
    }

    // Menü motorunu, düzenlenebilir CSX döngüsünden bağımsız olarak karşılaştır.
    private JsonElement StandardRun<T>(Func<IWorkflowSession, T> run)
    {
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var session = new global::Program(engine, _home).CreateWorkflow();
        session.ReadData();
        return JsonSerializer.SerializeToElement(run(session));
    }

    [TestMethod]
    public void PositionAnalysisMenuWritesOfflineChartsAndRotatesRuns()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        StandardRun(session => session.SingleTrader());
        App["RunMode"] = "Interactive";
        App["EntryConfirmationConfig"]!["Args"]!["MaxWaitBars"] = 1;
        App["EntryConfirmationConfig"]!["Args"]!["Trigger"] = "AdverseOnly";
        App["EntryConfirmationConfig"]!["Args"]!["Adverse"] = JsonNode.Parse(
            """{"Rules":[{"Unit":"Percent","Value":1000}]}""");
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["11", "11", "11a", "12", "12a", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        string position = Path.Combine(_home, "outputs/positionAnalysis");
        Assert.AreEqual(1, Directory.GetDirectories(Path.Combine(position, "Archive")).Length);
        string[] trades = File.ReadAllLines(Path.Combine(position, "Current/Trades.csv"));
        Assert.IsTrue(trades.Length > 1);
        string entry = Path.Combine(_home, "outputs/entryConfirmation/Current");
        Assert.AreEqual(trades.Length, File.ReadAllLines(Path.Combine(entry, "Comparison.csv")).Length);
        Assert.IsTrue(File.ReadAllText(Path.Combine(entry, "Chart.html")).Contains("const data=[{"));
        var summary = JsonNode.Parse(File.ReadAllText(Path.Combine(entry, "Summary.json")))!["Totals"]!["All"]!;
        Assert.AreEqual(0, summary["Filled"]!.GetValue<int>());
        Assert.AreEqual(0d, summary["ScenarioNet"]!.GetValue<double>());
    }

    [TestMethod]
    public void ConfirmedSingleTraderUsesBothScriptAndMenu()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        var args = App["ConfirmedTraderConfig"]!["Args"]!;
        args["Buy"] = JsonNode.Parse("""{"Trigger":"AdverseOnly","Adverse":{"Rules":[{"Unit":"Points","Value":999999}]}}""");
        args["Sell"] = args["Buy"]!.DeepClone();
        Execute("05_RunConfirmedSingleTrader.csx");
        string root = Path.Combine(_home, "outputs/logs/confirmedTrader");
        string bars = Path.Combine(root, "Current/Bars.csv");
        var rows = File.ReadAllLines(bars).Skip(1).Select(line => line.Split(';')).ToArray();
        Assert.AreEqual(512, rows.Length);
        Assert.IsTrue(rows.Any(row => row[3] != "Flat"));
        Assert.IsTrue(rows.All(row => row[6] == "Flat"));
        args["Buy"] = JsonNode.Parse("""{"Adverse":{"Rules":[{"Unit":"Points","Value":0.001}]},"Favorable":{"Rules":[{"Unit":"Points","Value":0.001}]}}""");
        args["Sell"] = args["Buy"]!.DeepClone();
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["10", "10a", "10b", "2", "10c", "1", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        string id = RunOutput.ReadId(Path.Combine(root, "Current"));
        string replay = Path.Combine(_home, "outputs/logs/replay/confirmedTrader", id, "Current");
        foreach (string account in new[] { "Virtual", "Actual" })
            Assert.IsTrue(File.Exists(Path.Combine(replay, account, "SingleTraderMetrics.csv")));
        Assert.AreEqual(1, Directory.GetDirectories(Path.Combine(root, "Archive")).Length);
        rows = File.ReadAllLines(bars).Skip(1).Select(line => line.Split(';')).ToArray();
        int entry = Array.FindIndex(rows, row => row[6] != "Flat");
        Assert.IsTrue(entry > 0);
        Assert.IsTrue(rows[entry - 1][5] is "Buy" or "Sell");
        Assert.AreEqual(rows[entry][3], rows[entry][6]);
    }

    [TestMethod]
    public void ConfirmedGroupKeepsConsensusAndResetsBothAccounts()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var baseline = engine.ConfigureMultipleTrader();
        engine.Init();
        engine.Run();
        engine.Terminate();
        var decisions = baseline.Decisions.ToArray();
        var positions = baseline.Lists.PositionsList.ToArray();
        var rule = new MovementThreshold("Any", [new MovementRule("Points", 999999)]);
        var entry = new EntryRules("Both", rule, rule, 0, 0);
        var pair = new ConfirmedMultipleTrader(engine, new ConfirmedSettings(0, entry, entry));
        Assert.AreSame(pair.Group.MainTrader, pair.Virtual);
        Assert.AreNotSame(pair.Virtual.TradeParams, pair.Actual.TradeParams);
        Assert.AreEqual(pair.Virtual.TradeParams.ExecutionMode, pair.Actual.TradeParams.ExecutionMode);
        for (int pass = 0; pass < 2; pass++)
        {
            pair.Run(Path.Combine(_home, "outputs/logs", pair.OutputName), CancellationToken.None);
            CollectionAssert.AreEqual(decisions, pair.Group.Decisions.ToArray());
            CollectionAssert.AreEqual(positions, pair.Virtual.Lists.PositionsList.ToArray());
            Assert.IsTrue(pair.Group.Children.All(child => child.ProcessedBarCount == 512));
            Assert.IsTrue(pair.Actual.Lists.PositionsList.All(side => side == 0));
            Assert.AreEqual(512, pair.Actual.ProcessedBarCount);
        }
    }

    [TestMethod]
    public void ConfirmedChartStartsBeforePublicationAndNeverOpensPreviousRun()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var pair = new ConfirmedMultipleTrader(engine, AppConfigLoader.LoadConfirmedTrader(ConfigPath));
        string root = Path.Combine(_home, "outputs/logs", pair.OutputName);
        string current = Path.Combine(root, "Current");
        pair.Run(root, CancellationToken.None);
        string previous = RunOutput.ReadId(current);
        using var writing = new ManualResetEventSlim();
        using var resume = new ManualResetEventSlim();
        int starts = 0;
        var messages = new List<string>();
        pair.Run(root, CancellationToken.None, new BarProgress(25, _ => { }), showChart: start =>
        {
            Assert.IsTrue(pair.Actual.AnalysisCompleted && pair.Virtual.AnalysisCompleted);
            Assert.IsNotNull(pair.GroupReport);
            Assert.AreEqual(0, starts);
            var accounts = global::ChartManager.ConfirmedViewerArchives(current, pair.RunId);
            try
            {
                start();
                start();
                Assert.IsTrue(writing.Wait(TimeSpan.FromSeconds(10)));
                Assert.AreEqual(previous, RunOutput.ReadId(current));
                Assert.AreEqual("", accounts[0]());
                Assert.AreEqual("", accounts[1]());
            }
            finally { resume.Set(); }
        }, log: message =>
        {
            messages.Add(message);
            if (message.Contains("hazırlanıyor"))
            {
                Interlocked.Increment(ref starts);
                writing.Set();
                if (!resume.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException();
            }
        });
        Assert.AreEqual(1, starts);
        foreach (string file in new[] { "Virtual.stb", "Actual.stb", "MultipleTrader.mtb", "MultipleTraderLists.csv + MultipleTraderLists.txt" })
        {
            var lines = messages.Where(line => line.StartsWith($"[Teyit] {file} · ")).ToArray();
            Assert.AreEqual(4, lines.Count(line => line.Contains("Progress: ")));
            Assert.IsTrue(lines[1].Contains("128/512"));
            Assert.IsTrue(lines[^2].Contains("512/512"));
            Assert.IsTrue(lines[^1].Contains("Tamamlandı"));
        }
        Assert.AreNotEqual(previous, pair.RunId);
        Assert.AreEqual(pair.RunId, RunOutput.ReadId(current));
        Assert.IsTrue(ConfirmedArchive.IsComplete(current));
        Assert.IsTrue(File.Exists(global::ChartManager.ConfirmedViewerArchives(current, pair.RunId)[1]()));
        Assert.IsTrue(File.Exists(Path.Combine(current, "MultipleTraderLists.csv")));
    }

    [TestMethod]
    public void ConfirmedMultipleTraderScriptAndMenuKeepGroupArchiveSeparate()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        Execute("06_RunConfirmedMultipleTrader.csx");
        string root = Path.Combine(_home, "outputs/logs/confirmedMultipleTrader");
        string current = Path.Combine(root, "Current");
        Assert.IsTrue(ConfirmedArchive.IsComplete(current));
        Assert.IsNotNull(ConfirmedArchive.Load(current).GroupReport);
        string config = Path.Combine(current, "Config.json");
        string saved = File.ReadAllText(config);
        StringAssert.Contains(saved, "LossConfirmationThreshold");
        StringAssert.Contains(saved, "ProfitConfirmationThreshold");
        File.WriteAllText(config, saved.Replace("LossConfirmationThreshold", "Adverse")
            .Replace("ProfitConfirmationThreshold", "Favorable").Replace("\"Both\"", "\"FirstReached\""));
        var restored = ConfirmedArchive.Load(current).Settings;
        Assert.AreEqual("Both", restored.Buy.Trigger);
        Assert.AreEqual(0.75, restored.Sell.ProfitConfirmationThreshold.Rules.Single().Value);
        Assert.AreEqual(0.75, restored.Buy.LossConfirmationThreshold.Rules.Single().Value);
        string id = RunOutput.ReadId(current);
        string name = ConfirmedArchive.ViewerName(Path.Combine(current, "Virtual.stb"));
        Assert.AreEqual($"confirmedMultipleTrader/{id}/Virtual.stb", name);
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["13", "13a", "13b", "2", "13c", "2", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        var folder = Directory.GetDirectories(Path.Combine(root, "Archive")).Single();
        Assert.AreEqual(name, ConfirmedArchive.ViewerName(Path.Combine(folder, "Virtual.stb")));
        string replay = Path.Combine(_home, "outputs/logs/replay/confirmedMultipleTrader", id, "Current");
        foreach (string account in new[] { "Virtual", "Actual" })
            Assert.IsTrue(File.Exists(Path.Combine(replay, account, "SingleTraderMetrics.csv")));
        CollectionAssert.AreEqual(File.ReadAllLines(Path.Combine(folder, "MultipleTraderLists.csv")),
            File.ReadAllLines(Path.Combine(replay, "MultipleTraderLists.csv")));
        Assert.IsFalse(Directory.Exists(Path.Combine(_home, "outputs/logs/confirmedTrader/Current")));
        File.Delete(Path.Combine(folder, "MultipleTrader.mtb"));
        Assert.IsFalse(ConfirmedArchive.IsComplete(folder));
    }

    [TestMethod]
    public void ConfirmationStrategyClearsPendingEntryOnInitAndReset()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var rule = new MovementThreshold("Any", [new MovementRule("Points", 999999)]);
        var entry = new EntryRules("Both", rule, rule, 0, 0);
        var pair = new ConfirmedTrader(engine, new ConfirmedSettings(0, entry, entry));
        var strategy = (ConfirmationStrategy)pair.Actual.Strategy;
        foreach (bool reset in new[] { false, true })
        {
            pair.Virtual.Init();
            pair.Actual.Init();
            for (int i = 0; i < pair.Waiting.Length && strategy.State != "Waiting"; i++)
            {
                pair.Virtual.RunOneStep(i);
                pair.Actual.RunOneStep(i);
            }
            Assert.AreEqual("Waiting", strategy.State);
            Assert.AreNotEqual((sbyte)0, strategy.Waiting);
            if (reset) pair.Actual.Reset();
            else pair.Actual.Init();
            Assert.AreSame(strategy, pair.Actual.Strategy);
            Assert.AreEqual("Flat", strategy.State);
            Assert.AreEqual((sbyte)0, strategy.Waiting);
            Assert.AreEqual(TradeSignals.None, strategy.Target);
            pair.Actual.Terminate();
            pair.Virtual.Terminate();
        }
    }

    [TestMethod]
    [DataRow("AdverseOnly", "LossOnly", "LossConfirmationThreshold", "")]
    [DataRow("FavorableOnly", "ProfitOnly", "", "ProfitConfirmationThreshold")]
    [DataRow("FirstReached", "Both", "LossConfirmationThreshold", "ProfitConfirmationThreshold")]
    public void ConfirmationTriggerNamesPreserveDirection(string legacy, string current, string loss, string profit)
    {
        foreach (string trigger in new[] { legacy, current })
        {
            App["EntryConfirmationConfig"]!["Args"]!["Trigger"] = trigger;
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            var settings = AppConfigLoader.LoadAnalysis(ConfigPath, true);
            Assert.AreEqual(current, settings.Trigger);
            Assert.AreEqual(loss, settings.Evaluate(-10, 100, 1));
            Assert.AreEqual(profit, settings.Evaluate(10, 100, 1));
        }
    }

    [TestMethod]
    [DataRow("BuyOnly", 75)]
    [DataRow("SellOnly", 75)]
    [DataRow("Both", 5625)]
    public void ConfirmedOptimizationUsesOnlyActiveThresholds(string side, int count)
    {
        App["ConfirmedOptimizationConfig"]!["Args"]!["Side"] = side;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var profile = AppConfigLoader.Load(ConfigPath).AppSettings;
        var options = AppConfigLoader.ReadConfirmedOptimization(profile, new());
        var config = AppConfigLoader.LoadConfirmedTrader(ConfigPath);
        var strategy = new ConfirmationStrategy([], config, _ => default);
        var plan = new OptimizationPlan(options, strategy, profile.StrategyArgs);
        Assert.AreEqual((long)count, plan.Total);
        Assert.IsTrue(plan.Names.All(key => side == "Both" || key.StartsWith(side[..^4] + ".")));
        var unique = new HashSet<string>();
        for (long i = 1; i <= plan.Total; i++)
        {
            var values = plan.Names.Zip(plan.Values(i)).ToDictionary(x => x.First, x => x.Second.ToString());
            foreach (string prefix in new[] { "Buy.", "Sell." })
            {
                if (values.TryGetValue(prefix + "Trigger", out string? mode))
                {
                    if (mode == "LossOnly") values.Remove(prefix + "ProfitConfirmationThreshold");
                    if (mode == "ProfitOnly") values.Remove(prefix + "LossConfirmationThreshold");
                }
            }
            Assert.IsTrue(unique.Add(JsonSerializer.Serialize(values)));
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ConfirmedOptimizationMatchesPairAndResumesInSeparateFolder(bool multiple)
    {
        CopyRealData();
        string directory = multiple ? "confirmedMultipleOptimization" : "confirmedOptimization";
        string other = multiple ? "confirmedOptimization" : "confirmedMultipleOptimization";
        var args = App[multiple ? "ConfirmedMultipleOptimizationConfig" : "ConfirmedOptimizationConfig"]!["Args"]!;
        args["Side"] = "BuyOnly";
        args["OptimizationTo"] = 1;
        args["StrategyParameters"] = JsonSerializer.SerializeToNode(new Dictionary<string, object>
        {
            ["Buy.Trigger"] = new { Values = new[] { "FirstReached" } },
            ["Buy.Adverse"] = new { Values = new[] { 0.75, 1.0, 1.25 } },
            ["Buy.Favorable"] = new { Values = new[] { 0.75 } },
            ["Buy.MaxWaitBars"] = new { Values = new[] { 0 } }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var rules = AppConfigLoader.LoadConfirmedTrader(ConfigPath);
        ConfirmedTrader pair = multiple ? new ConfirmedMultipleTrader(engine, rules) : new ConfirmedTrader(engine, rules);
        pair.Run(Path.Combine(_home, "outputs/logs", pair.OutputName), CancellationToken.None);
        var first = engine.RunOptimization(_home, _ => { }, _ => { }, startMode: "New", confirmed: !multiple, confirmedMultiple: multiple);
        Assert.AreEqual(1L, first.Completed);
        OptimizationViewer viewer = multiple
            ? new report::AlgoTrade.ReportViewer.ConfirmedMultipleOptimizationViewer(_home)
            : new report::AlgoTrade.ReportViewer.ConfirmedOptimizationViewer(_home);
        var snapshot = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0));
        var keys = snapshot.GetProperty("selected").Deserialize<string[]>()!;
        var row = snapshot.GetProperty("rows")[0].GetProperty("values");
        Assert.AreEqual(pair.Virtual.Metrics.NetProfit, snapshot.GetProperty("meta").GetProperty("Reference").GetProperty("Profit").GetDouble());
        Assert.AreEqual(pair.Actual.Metrics.NetProfit, row[Array.IndexOf(keys, "NetProfit")].GetDouble());
        Assert.AreEqual(pair.Actual.TradeHistory.Count, row[Array.IndexOf(keys, "ClosedTrades")].GetInt32());
        Assert.AreEqual(pair.Actual.Metrics.MaximumDrawdownPercent, row[Array.IndexOf(keys, "MaxDrawdownPercent")].GetDouble());
        if (multiple)
        {
            string replay = viewer.Replay("Current", snapshot.GetProperty("id").GetString()!,
                snapshot.GetProperty("rows")[0].GetProperty("at").GetInt64(), 1, CancellationToken.None);
            StringAssert.StartsWith(replay, "ConfirmedMultipleOptimization/");
            var saved = SingleTraderBinary.LoadBinary(Path.Combine(_home, "inputs/binaries", replay));
            Assert.AreEqual(nameof(ConfirmationStrategy), saved.Results.GetProperty("StrategyId").GetString());
            CollectionAssert.AreEqual(pair.Actual.Lists.PositionsList.ToArray(), saved.Lists.PositionsList.ToArray());
        }
        args["OptimizationTo"] = 3;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var resumed = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(resumed, _home).CreateWorkflow().ReadData();
        var next = resumed.RunOptimization(_home, _ => { }, _ => { }, startMode: "Continue", confirmed: !multiple, confirmedMultiple: multiple);
        Assert.AreEqual(2L, next.First);
        Assert.AreEqual(2L, next.Completed);
        Assert.IsTrue(File.Exists(Path.Combine(_home, "inputs", directory, "OptimizationState.json")));
        Assert.IsFalse(File.Exists(Path.Combine(_home, "inputs", other, "OptimizationState.json")));
        Assert.IsFalse(Directory.Exists(Path.Combine(_home, "outputs", other)));
        Assert.IsFalse(File.Exists(Path.Combine(_home, "inputs/optimization/OptimizationState.json")));
        Assert.IsFalse(Directory.Exists(Path.Combine(_home, "outputs/optimization/Current")));
    }

    [TestMethod]
    public async Task ConfirmedChartMatchesSeparateAccountSeries()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var pair = new ConfirmedTrader(engine, AppConfigLoader.LoadConfirmedTrader(ConfigPath));
        string root = Path.Combine(_home, "outputs", "logs", "confirmedTrader");
        var logs = new List<string>();
        pair.Run(root, CancellationToken.None, log: logs.Add);
        foreach (string file in new[] { "Virtual.stb", "Actual.stb" })
            Assert.AreEqual(1, logs.Count(line => line.Contains($"{file} · Progress: 512/512")));
        Assert.IsFalse(logs.Any(line => line.Contains("MultipleTraderLists")));
        var bars = engine.GetData().Bars;
        var lists = pair.Actual.Lists;
        var original = pair.Virtual.Lists;
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        using var body = new MemoryStream();
        context.Response.Body = body;
        var series = new AlgoTrade.LightweightCharts.ConfirmedSeries(original, lists, pair.Waiting);
        await AlgoTrade.LightweightCharts.ChartFrame.WriteAsync(context, bars, 2, lists, confirmation: series);
        var saved = ConfirmedArchive.Load(Path.Combine(root, "Current"));
        Assert.IsInstanceOfType<ConfirmationStrategy>(pair.Actual.Strategy);
        Assert.AreEqual(nameof(ConfirmationStrategy), saved.Actual.Lists.StrategyName);
        Assert.AreEqual(original.StrategyName, saved.Virtual.Lists.StrategyName);
        CollectionAssert.AreEqual(pair.Waiting, saved.Waiting);
        var replay = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        using var replayBody = new MemoryStream();
        replay.Response.Body = replayBody;
        var restored = new AlgoTrade.LightweightCharts.ConfirmedSeries(saved.Virtual.Lists, saved.Actual.Lists, saved.Waiting);
        await AlgoTrade.LightweightCharts.ChartFrame.WriteAsync(replay, saved.Actual.Data.Bars, 2, saved.Actual.Lists, confirmation: restored);
        CollectionAssert.AreEqual(body.ToArray(), replayBody.ToArray());

        string openedArchive = "";
        string sourceFolder = Path.Combine(root, "Current");
        var catalog = new report::AlgoTrade.ReportViewer.Catalog(_home);
        var entries = JsonSerializer.SerializeToElement(catalog.Scan());
        var plotter = new AlgoTrade.LightweightCharts.LightweightChartsPlotter(saved.Actual.ChartSettings.Charts.LightweightCharts)
        {
            Confirmation = restored,
            ViewerArchives = global::ChartManager.ConfirmedViewerArchives(sourceFolder),
            OpenViewer = path => openedArchive = path,
            ConfirmedReports = pair.Actual.Reports,
            ReportDirectory = Path.Combine(_home, "chart")
        };
        plotter.Add(saved.Actual.Data);
        plotter.SetAnalysis(saved.Actual.Data, restored.Actual, (directory, files) =>
            global::ChartManager.WriteConfirmedReports(directory, files, saved.Virtual.WriteReports, saved.Actual.WriteReports));
        string symbol = AppSettings.SymbolKey(engine.SymbolName);
        string period = AlgoTrade.Core.Data.StockPeriod.Normalize(engine.SymbolPeriod);
        var request = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        request.Request.Host = new("localhost");
        request.Request.Headers.Origin = "http://localhost";
        request.Request.ContentType = "application/json";
        request.Request.ContentLength = 2;
        request.Request.QueryString = new($"?symbol={symbol}&tf={period}&reports=custom&files=Metrics.csv");
        using var response = new MemoryStream();
        request.Response.Body = response;
        await plotter.GenerateReportsAsync(request);
        Assert.AreEqual(200, request.Response.StatusCode);
        Assert.AreEqual(2, JsonDocument.Parse(response.ToArray()).RootElement.GetProperty("count").GetInt32());
        foreach (string account in new[] { "Virtual", "Actual" })
        {
            string folder = Path.Combine(plotter.ReportDirectory, symbol, period, "Chart", "Current", account);
            Assert.IsTrue(File.Exists(Path.Combine(folder, "SingleTraderMetrics.csv")));
            Assert.IsFalse(File.Exists(Path.Combine(folder, "SingleTraderStatistics.csv")));
        }
        foreach (var (index, account) in new[] { (0, "Virtual"), (1, "Actual") })
        {
            var viewer = new Microsoft.AspNetCore.Http.DefaultHttpContext();
            viewer.Request.Host = new("localhost");
            viewer.Request.Headers.Origin = "http://localhost";
            viewer.Request.ContentType = "application/json";
            viewer.Request.ContentLength = 2;
            viewer.Request.QueryString = new($"?symbol={symbol}&tf={period}&account={index}");
            await plotter.UseArchiveAsync(viewer, false);
            Assert.AreEqual(202, viewer.Response.StatusCode);
            Assert.AreEqual(Path.Combine(sourceFolder, account + ".stb"), openedArchive);
            var item = entries.EnumerateArray().Single(x => x.GetProperty("name").GetString() == ConfirmedArchive.ViewerName(openedArchive));
            Assert.IsTrue(item.GetProperty("archive").GetBoolean());
            Assert.AreEqual(openedArchive, catalog.Find(item.GetProperty("id").GetString()!, true).FullName);
        }
        int start = 18 + lists.PlotIndicators.Count + lists.PlotSeries.Count;
        Assert.AreEqual((start + 10).ToString(), context.Response.Headers["X-Columns"].ToString());
        double Value(int column, int i) => BitConverter.ToDouble(body.GetBuffer(), (column * bars.Count + i) * sizeof(double));
        Assert.IsTrue(pair.Waiting.Any(x => x != 0));
        for (int i = 0; i < bars.Count; i++)
        {
            Assert.AreEqual((double)lists.PositionsList[i], Value(7, i));
            Assert.AreEqual((double)pair.Waiting[i], Value(start, i));
            Assert.AreEqual((double)original.PositionsList[i], Value(start + 1, i));
            Assert.AreEqual(original.GrossUnrealizedProfitAmountList[i], Value(start + 2, i));
            Assert.AreEqual(original.GrossUnrealizedProfitPercentList[i], Value(start + 3, i));
            Assert.AreEqual(original.GrossRealizedProfitAmountList[i], Value(start + 4, i));
            Assert.AreEqual(original.GrossRealizedProfitPercentList[i], Value(start + 5, i));
            Assert.AreEqual(original.NetReturnAmountList[i], Value(start + 6, i));
            Assert.AreEqual(original.NetReturnAmountPercentList[i], Value(start + 7, i));
            Assert.AreEqual(original.GrossReturnAmountList[i], Value(start + 8, i));
            Assert.AreEqual(original.GrossReturnAmountPercentList[i], Value(start + 9, i));
            Assert.AreEqual(lists.NetReturnAmountList[i], Value(11, i));
            Assert.AreEqual(lists.NetReturnAmountPercentList[i], Value(12, i));
            Assert.AreEqual(lists.GrossReturnAmountList[i], Value(13, i));
            Assert.AreEqual(lists.GrossReturnAmountPercentList[i], Value(14, i));
        }
    }

    private JsonElement StandardOptimization() => StandardRun(session => session.Optimize());

    private JsonElement Execute(string file, string expected = "Completed")
    {
        App["ScriptConfig"]!["File"] = file;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        int code = Environment.ExitCode;
        try
        {
            Environment.ExitCode = 0;
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            var keys = new Queue<string>(["8", file, "", "0"]);
            new global::Program(engine, _home).Start(keys.Dequeue);
            var result = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(_home, "outputs/scripts/LastRun.json")));
            Assert.AreEqual(expected, result.GetProperty("Status").GetString(), result.GetProperty("Error").GetString());
            Assert.AreEqual(expected switch { "Completed" => 0, "Cancelled" => 130, _ => 1 }, Environment.ExitCode);
            return result.GetProperty("Result");
        }
        finally { Environment.ExitCode = code; }
    }

    [TestMethod]
    [DataRow(0, 3)]
    [DataRow(1, 5)]
    public void MultipleTraderScriptUsesSelectedGroup(int id, int count)
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Id"] = id;
        var result = Execute("02_RunMultipleTraderWithProgressAsync.csx");
        Assert.AreEqual(id, result.GetProperty("ProfileId").GetInt32());
        Assert.AreEqual(512, result.GetProperty("Main").GetProperty("Bars").GetInt32());
        var children = result.GetProperty("Children");
        Assert.AreEqual(count, children.GetArrayLength());
        foreach (var child in children.EnumerateArray())
            Assert.AreEqual(512, child.GetProperty("Result").GetProperty("Bars").GetInt32());
    }

    [TestMethod]
    public void MultipleTraderMenuPreservesSingleTraderReports()
    {
        CopyRealData();
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        string folder = Directory.CreateDirectory(Path.Combine(_home, "outputs/logs/singleTrader")).FullName;
        string existing = Path.Combine(folder, "existing.txt");
        File.WriteAllText(existing, "SingleTrader");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var menu = new Queue<string>(["6", "3", "0"]);
        new global::Program(engine, _home).Start(menu.Dequeue);
        Assert.IsTrue(engine.IsDataReady);
        Assert.AreEqual(0, engine.TraderManager.Count);
        Assert.AreEqual("SingleTrader", File.ReadAllText(existing));
        string[] runs = Directory.GetDirectories(Path.Combine(_home, "outputs/logs/multipleTrader/Archive"));
        Assert.AreEqual(1, runs.Length);
        string current = Path.Combine(_home, "outputs/logs/multipleTrader/Current");
        Assert.AreEqual(Path.GetFileName(runs[0]), RunOutput.ReadId(runs[0]));
        Assert.AreNotEqual(RunOutput.ReadId(current), RunOutput.ReadId(runs[0]));
        foreach (string run in runs.Append(current))
        {
            var histories = new HashSet<string>();
            foreach (string account in new[] { "Main", "Children/ema-fast", "Children/ema-slow", "Children/supertrend" })
            {
                string directory = Path.Combine(run, account);
                Assert.IsTrue(File.Exists(Path.Combine(directory, "SingleTraderStatistics.csv")));
                Assert.IsTrue(File.Exists(Path.Combine(directory, "SingleTraderLists.csv")));
                histories.Add(File.ReadAllText(Path.Combine(directory, "SingleTraderTradeHistory.csv")));
            }
            Assert.AreEqual(4, histories.Count);
        }
    }

    [TestMethod]
    public void MultipleTraderArchiveRestoresGroupAndChildReportsWithoutRunningStrategies()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        StandardRun(session => session.RunMultipleTrader());
        string folder = Directory.GetDirectories(Path.Combine(_home, "inputs/binaries/multipleTrader")).Single();
        string current = Path.Combine(_home, "outputs/logs/multipleTrader/Current");
        Assert.AreEqual(RunOutput.ReadId(current), Path.GetFileName(folder));
        var saved = AlgoTrade.Core.Trading.Reports.MultipleTraderReport.LoadArchive(folder);
        Assert.AreEqual(3, saved.Children.Length);
        StringAssert.Contains(AlgoTrade.Core.Trading.Reports.MultipleTraderReport.DescribeArchive(
            Path.Combine(folder, "MultipleTrader.mtb")), "512 bar");
        Assert.AreEqual(4, saved.Archives.Count);
        Assert.AreEqual(4, Directory.GetFiles(folder, "*.stb", SearchOption.AllDirectories).Length);
        var csv = File.ReadAllLines(Path.Combine(current, "MultipleTraderLists.csv"));
        Assert.AreEqual(513, csv.Length);
        for (int i = 0; i < 512; i++)
            Assert.AreEqual(csv[i + 1], string.Join(';', saved.Report.Row(i)));
        for (int i = 0; i < saved.Children.Length; i++)
        {
            var child = SingleTraderBinary.LoadBinary(saved.Archives[i + 1]);
            CollectionAssert.AreEqual(child.Lists.SignalsList.ToArray(), saved.Children[i].Signals);
            CollectionAssert.AreEqual(child.Lists.PositionsList.ToArray(), saved.Children[i].Positions);
        }
        File.Delete(saved.Archives[1]);
        var partial = AlgoTrade.Core.Trading.Reports.MultipleTraderReport.LoadArchive(folder);
        Assert.IsFalse(partial.Archives.ContainsKey(1));
        CollectionAssert.AreEqual(saved.Report.Row(511), partial.Report.Row(511));
    }

    [TestMethod]
    public void MultipleTraderArchiveMenuReplaysSelectedRunWithoutCharts()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        StandardRun(session => session.RunMultipleTrader());
        string root = Path.Combine(_home, "outputs/logs/multipleTrader");
        string first = RunOutput.ReadId(Path.Combine(root, "Current"));
        StandardRun(session => session.RunMultipleTrader());
        string current = RunOutput.ReadId(Path.Combine(root, "Current"));
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["9l", "0", "9l", "2", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        Assert.IsFalse(engine.IsDataReady);
        Assert.AreEqual(0, choices.Count);
        Assert.AreEqual(current, RunOutput.ReadId(Path.Combine(root, "Current")));
        string replay = Directory.GetDirectories(Path.Combine(_home, "outputs/logs/replay/multipleTrader")).Single();
        Assert.AreEqual(first, Path.GetFileName(replay));
        string folder = Directory.GetDirectories(replay).Single();
        string original = Path.Combine(root, "Archive", first);
        foreach (string name in new[] { "MultipleTraderLists.csv", "Main/SingleTraderLists.csv",
            "Children/ema-fast/SingleTraderLists.csv", "Children/ema-slow/SingleTraderLists.csv",
            "Children/supertrend/SingleTraderLists.csv" })
            CollectionAssert.AreEqual(File.ReadAllBytes(Path.Combine(original, name)), File.ReadAllBytes(Path.Combine(folder, name)), name);
    }

    [TestMethod]
    public void MultipleTraderScriptArchiveKeepsSignalsWhenChildBinaryDisabled()
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Args"] = JsonNode.Parse("""
            { "ChildrenById": { "ema-fast": { "ReportConfig": { "Args": { "Enabled": false } } } } }
            """);
        Execute("02_RunMultipleTraderWithProgressAsync.csx");
        string folder = Directory.GetDirectories(Path.Combine(_home, "inputs/binaries/multipleTrader")).Single();
        var saved = AlgoTrade.Core.Trading.Reports.MultipleTraderReport.LoadArchive(folder);
        Assert.AreEqual(512, saved.Children[0].Signals.Length);
        Assert.IsFalse(saved.Archives.ContainsKey(1));
        Assert.IsTrue(saved.Archives.ContainsKey(0));
        Assert.IsTrue(saved.Archives.ContainsKey(2));
        var template = new AlgoTrade.LightweightCharts.MultipleTraderChartTemplate(saved.Report);
        var page = JsonSerializer.SerializeToElement(template.Page(511));
        Assert.AreEqual(511, page.GetProperty("last").GetInt32());
        Assert.AreEqual(101, page.GetProperty("rows").GetArrayLength());
    }

    [TestMethod]
    public void ReportLinePreservesAlignmentAndLongValues()
    {
        var line = new AlgoTrade.Core.Trading.Reports.ReportLine();
        using var writer = new StringWriter { NewLine = "\r\n" };
        string value = new string('x', 5000);
        line.Write(writer, ["A", "B", value], [-3, 3, 1], true);
        line.Write(writer, ["12", "", "3"]);
        Assert.AreEqual("A   |   B | " + value + " |\r\n12;;3\r\n", writer.ToString());
    }

    [TestMethod]
    public void MultipleTraderRespectsAccountReportSettings()
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Args"] = JsonNode.Parse("""
            {
              "Main": { "ReportConfig": { "Args": { "Enabled": false } } },
              "ChildrenById": {
                "ema-fast": { "ReportConfig": { "Args": { "Enabled": false } } },
                "ema-slow": { "ReportConfig": { "Args": { "SingleTrader": {
                  "MetricsCsv": { "FileName": "SlowMetrics.csv" }
                } } } }
              }
            }
            """);
        StandardRun(session => session.RunMultipleTrader());
        string run = Path.Combine(_home, "outputs/logs/multipleTrader/Current");
        Assert.AreEqual(0, Directory.GetDirectories(Path.Combine(_home, "outputs/logs/multipleTrader/Archive")).Length);
        Assert.IsFalse(Directory.Exists(Path.Combine(run, "Main")));
        Assert.IsFalse(Directory.Exists(Path.Combine(run, "Children/ema-fast")));
        Assert.IsTrue(File.Exists(Path.Combine(run, "Children/ema-slow/SlowMetrics.csv")));
        Assert.IsTrue(File.Exists(Path.Combine(run, "Children/supertrend/SingleTraderMetrics.csv")));
    }

    [TestMethod]
    public void MultipleTraderReEntryOverridesAreIndependent()
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Args"] = JsonNode.Parse("""
            { "ReEntry": { "AfterStopLoss": "Immediate", "AfterSessionEnd": "WaitOppositeSignal" } }
            """);
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var profile = AppConfigLoader.ReadMultipleTrader(engine.Settings, engine.SymbolName);
        Assert.AreEqual(ReEntryMode.Immediate, profile.ReEntry.AfterStopLoss);
        Assert.AreEqual(ReEntryMode.WaitConsensusChange, profile.ReEntry.AfterTakeProfit);
        Assert.AreEqual(ReEntryMode.WaitOppositeSignal, profile.ReEntry.AfterSessionEnd);
    }

    [TestMethod]
    public async Task MultipleTraderViewerOpensOnlySelectedAccount()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var group = engine.ConfigureMultipleTrader();
        engine.Init();
        engine.Run();
        var archives = new Dictionary<int, Func<string>>();
        for (int i = 0; i <= group.Children.Count; i++)
        {
            string path = Path.Combine(_home, "inputs/binaries", $"account-{i}.stb");
            var snapshot = group.CreateViewerSnapshot(i, engine.Settings.ForSymbol(engine.SymbolName));
            archives.Add(i, () => { snapshot.SaveBinary(path); return path; });
        }
        engine.Terminate();
        string opened = "";
        var plotter = new AlgoTrade.LightweightCharts.LightweightChartsPlotter(engine.Settings.ChartSettings.Charts.LightweightCharts)
        {
            ChildSignals = AlgoTrade.LightweightCharts.ChildSignal.FromGroup(group),
            ViewerArchives = archives, OpenViewer = path => opened = path
        };
        plotter.Add(engine.GetData());
        plotter.SetAnalysis(engine.GetData(), group.Lists);
        string symbol = AppSettings.SymbolKey(engine.SymbolName);
        string period = AlgoTrade.Core.Data.StockPeriod.Normalize(engine.SymbolPeriod);
        async Task<int> Request(int index)
        {
            var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
            context.Request.Host = new("localhost");
            context.Request.Headers.Origin = "http://localhost";
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = 2;
            context.Request.QueryString = new($"?symbol={symbol}&tf={period}&account={index}");
            await plotter.UseArchiveAsync(context, false);
            return context.Response.StatusCode;
        }
        Assert.AreEqual(400, await Request(-1));
        Assert.AreEqual("", opened);
        for (int i = 0; i <= group.Children.Count; i++)
        {
            Assert.AreEqual(202, await Request(i));
            var saved = SingleTraderBinary.LoadBinary(opened);
            var trader = i == 0 ? group.MainTrader : group.Children[i - 1];
            Assert.AreEqual(trader.Id, saved.Results.GetProperty("Id").GetInt64());
            Assert.AreEqual(trader.Lists.StrategyName, saved.Lists.StrategyName);
            Assert.AreEqual(i == 0 ? "MajorityConsensus" : i == 3 ? "SuperTrendStrategy" : "SimpleStrategy",
                saved.Results.GetProperty("StrategyId").GetString());
        }
    }

    [TestMethod]
    public void MultipleTraderCombinedReportsUseAccountIdsAndOneRowPerBar()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        App["MultipleTraderConfig"]!["Args"] = JsonNode.Parse("""
            {
              "Consensus": { "Args": { "Source": "RawStrategySignal" } },
              "ChildrenById": { "ema-slow": { "Enabled": false } }
            }
            """);
        Execute("02_RunMultipleTraderWithProgressAsync.csx");
        string run = Path.Combine(_home, "outputs/logs/multipleTrader/Current");
        Assert.AreEqual(0, Directory.GetDirectories(Path.Combine(_home, "outputs/logs/multipleTrader/Archive")).Length);
        var catalog = new report::AlgoTrade.ReportViewer.Catalog(_home);
        var entries = JsonSerializer.SerializeToElement(catalog.Scan());
        var decisions = entries.EnumerateArray().Single(x => x.GetProperty("name").GetString() == "multipleTrader/Current/MultipleTraderLists.csv");
        Assert.AreEqual(RunOutput.ReadId(run), decisions.GetProperty("runId").GetString());
        foreach (string name in new[] { "MultipleTraderLists.csv", "MultipleTraderLists.txt" })
        {
            var file = new FileInfo(Path.Combine(run, name));
            var last = JsonSerializer.SerializeToElement(report::AlgoTrade.ReportViewer.Viewer.DecisionPage(file, -1));
            Assert.AreEqual(12, last.GetProperty("rows").GetArrayLength());
            Assert.IsTrue(last.GetProperty("rows")[11].GetString()!.StartsWith("511"));
            Assert.IsFalse(last.GetProperty("more").GetBoolean());
            foreach (int bar in new[] { 0, 101, 266, 511 })
            {
                var page = JsonSerializer.SerializeToElement(report::AlgoTrade.ReportViewer.Viewer.DecisionPage(file, bar));
                var lines = page.GetProperty("rows");
                Assert.AreEqual(Math.Min(100, 512 - bar), lines.GetArrayLength());
                Assert.AreEqual(bar.ToString(), lines[0].GetString()!.Split(';', '\t')[0]);
                Assert.AreEqual(bar + 100 < 512, page.GetProperty("more").GetBoolean());
            }
        }
        var csv = File.ReadAllLines(Path.Combine(run, "MultipleTraderLists.csv"));
        var txt = File.ReadAllLines(Path.Combine(run, "MultipleTraderLists.txt"));
        Assert.AreEqual(513, csv.Length);
        Assert.AreEqual(csv.Length + 5, txt.Length);
        StringAssert.StartsWith(txt[0], "BAR-BY-BAR TRADING DATA (MULTIPLETRADER)");
        StringAssert.StartsWith(txt[1], "Generated: ");
        StringAssert.StartsWith(txt[2], "BarSayisi: 512  |  ");
        Assert.AreEqual(new string('=', txt[4].Length), txt[3]);
        Assert.AreEqual(new string('-', txt[4].Length), txt[5]);
        int[] separators = Enumerable.Range(0, txt[4].Length).Where(i => txt[4][i] == '|').ToArray();
        string[] fields = txt[4].Split('|', StringSplitOptions.TrimEntries);
        CollectionAssert.AreEqual(csv[0].Split(';'), fields);
        for (int i = 6; i < txt.Length; i++)
        {
            Assert.AreEqual(txt[4].Length, txt[i].Length);
            Assert.IsTrue(separators.All(k => txt[i][k] == '|'));
            var cells = txt[i].Split('|', StringSplitOptions.TrimEntries);
            Assert.AreEqual((i - 6).ToString(), cells[0]);
            Assert.AreEqual(csv[i - 5].Split(';')[6], double.Parse(cells[6], System.Globalization.CultureInfo.InvariantCulture)
                .ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        string legacy = Path.Combine(run, "legacy.txt");
        File.WriteAllLines(legacy, csv.Select(line => line.Replace(';', '\t')));
        var oldPage = JsonSerializer.SerializeToElement(report::AlgoTrade.ReportViewer.Viewer.DecisionPage(new FileInfo(legacy), 250));
        StringAssert.StartsWith(oldPage.GetProperty("rows")[0].GetString()!, "250\t");
        string[] header = csv[0].Split(';');
        Assert.IsTrue(header.Contains("MainTrader_Sinyal"));
        Assert.IsTrue(header.Contains("ema-fast_Sinyal"));
        Assert.IsTrue(header.Contains("supertrend_Sinyal"));
        Assert.IsFalse(header.Contains("ema-slow_Sinyal"));
        for (int i = 0; i < csv.Length; i++)
        {
            string[] row = csv[i].Split(';');
            Assert.AreEqual(header.Length, row.Length);
            if (i > 0)
            {
                Assert.AreEqual((i - 1).ToString(), row[0]);
                Assert.AreEqual("RawStrategySignal", row[Array.IndexOf(header, "VoteSource")]);
            }
        }
    }

    [TestMethod]
    public async Task MultipleTraderChartKeepsMainPositionsAndAllSignalsAligned()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var group = engine.ConfigureMultipleTrader();
        engine.Init();
        engine.Run();
        engine.Terminate();

        var bars = engine.GetData().Bars;
        var report = new AlgoTrade.Core.Trading.Reports.MultipleTraderReport(engine.GetData(), group);
        var template = new AlgoTrade.LightweightCharts.MultipleTraderChartTemplate(report);
        var single = new AlgoTrade.LightweightCharts.SingleTraderChartTemplate();
        Assert.IsFalse(single.Html().Contains("mtMenuButton"));
        Assert.IsFalse(single.Script().Contains("/multipleTrader/bars"));
        string html = template.Html();
        int menu = html.IndexOf("id=\"mtMenuButton\"", StringComparison.Ordinal);
        int quick = html.IndexOf("id=\"quickView\"", StringComparison.Ordinal);
        int ultra = html.IndexOf("id=\"fitUltra\"", StringComparison.Ordinal);
        Assert.IsTrue(menu >= 0 && menu < quick && quick < ultra);
        Assert.IsTrue(template.Html().Contains("mtTable"));
        Assert.IsTrue(template.Script().Contains("/multipleTrader/bars"));
        foreach (int bar in new[] { 0, 233, 511 })
        {
            var page = JsonSerializer.SerializeToElement(template.Page(bar));
            int pageStart = page.GetProperty("start").GetInt32();
            var rows = page.GetProperty("rows");
            Assert.AreEqual(101, rows.GetArrayLength());
            string[] row = report.Row(bar);
            CollectionAssert.AreEqual(row, rows[bar - pageStart].Deserialize<string[]>());
            Assert.AreEqual(group.Lists.SignalsList[bar].ToString(), row[Array.IndexOf(report.Columns, "MainTrader_Sinyal")]);
            Assert.AreEqual(group.Decisions[bar].Consensus.ToString(), row[Array.IndexOf(report.Columns, "Consensus")]);
            Assert.AreEqual(group.Children.Count, group.Decisions[bar].Buy + group.Decisions[bar].Sell + group.Decisions[bar].Flat);
            for (int j = 0; j < group.Children.Count; j++)
                Assert.AreEqual(group.Children[j].Lists.PositionsList[bar].ToString(),
                    row[Array.IndexOf(report.Columns, group.Results[j].Id + "_Pozisyon")]);
        }
        var lists = group.MainTrader.Lists;
        var children = AlgoTrade.LightweightCharts.ChildSignal.FromGroup(group);
        Assert.AreEqual(group.Children.Count, children.Length);
        Assert.IsTrue(children.Length > 0);
        int start = 18 + lists.PlotIndicators.Count + lists.PlotSeries.Count;
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        using var body = new MemoryStream();
        context.Response.Body = body;
        await AlgoTrade.LightweightCharts.ChartFrame.WriteAsync(context, bars, 2, lists, childSignals: children);
        Assert.AreEqual((start + 2 * children.Length).ToString(), context.Response.Headers["X-Columns"].ToString());
        double Value(int column, int i) => BitConverter.ToDouble(body.GetBuffer(), (column * bars.Count + i) * sizeof(double));
        for (int i = 0; i < bars.Count; i++)
        {
            Assert.AreEqual((double)lists.PositionsList[i], Value(7, i));
            Assert.AreEqual((double)lists.SignalsList[i], Value(8, i));
            for (int j = 0; j < children.Length; j++)
            {
                Assert.AreEqual((double)group.Children[j].SignalsList[i], Value(start + j, i));
                Assert.AreEqual((double)group.Children[j].Lists.PositionsList[i], Value(start + children.Length + j, i));
            }
        }
    }

    [TestMethod]
    public void MultipleTraderSerialAndParallelMatchBarForBar()
    {
        CopyRealData();
        MultipleTrader Evaluate(bool parallel)
        {
            App["MultipleTraderConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
            {
                Execution = new { ParallelEnabled = parallel },
                ChildrenById = new Dictionary<string, object>
                {
                    ["ema-fast"] = new { StrategyConfig = new { Args = new { FastEmaPeriod = 8 } } }
                }
            });
            File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            new global::Program(engine, _home).CreateWorkflow().ReadData();
            var idle = engine.TraderManager.CreateSingleTrader();
            var group = engine.ConfigureMultipleTrader();
            Assert.AreEqual(parallel ? 3 : 1, group.WorkerCount);
            Assert.AreSame(engine.GetData(), group.Children[0].Data);
            Assert.AreNotSame(group.Children[0].Strategy, group.Children[1].Strategy);
            Assert.AreNotSame(group.Children[0].Signals, group.Children[1].Signals);
            Assert.AreEqual(ExecutionMode.NextBarOpen, group.MainTrader.TradeParams.ExecutionMode);
            Assert.AreEqual(ExecutionMode.CurrentBarClose, group.Children[0].TradeParams.ExecutionMode);
            engine.Reset();
            engine.Init();
            engine.Run();
            Assert.AreEqual(0, idle.ProcessedBarCount);
            Assert.AreEqual(512, group.ProcessedBarCount);
            Assert.AreEqual(8, group.Children[0].Lists.StrategyParameters.Single(p => p.Key == "FastEmaPeriod").Value);
            foreach (var trader in group.Children.Append(group.MainTrader))
            {
                Assert.AreEqual(512, trader.ProcessedBarCount);
                Assert.IsTrue(TraderValidator.Validate(trader));
            }
            engine.Terminate();
            Assert.AreEqual(1, engine.TraderManager.Count);
            Assert.IsTrue(group.MainTrader.AnalysisCompleted);
            Assert.IsTrue(group.Children.All(t => t.AnalysisCompleted));
            return group;
        }

        var serial = Evaluate(false);
        var parallel = Evaluate(true);
        Assert.IsTrue(serial.MainTrader.TradeHistory.Count > 0);
        foreach (var (left, right) in serial.Children.Append(serial.MainTrader).Zip(parallel.Children.Append(parallel.MainTrader)))
        {
            CollectionAssert.AreEqual(left.Lists.PositionsList.ToArray(), right.Lists.PositionsList.ToArray());
            CollectionAssert.AreEqual(left.Lists.AppliedCommandList.ToArray(), right.Lists.AppliedCommandList.ToArray());
            CollectionAssert.AreEqual(left.Lists.NetReturnAmountList.ToArray(), right.Lists.NetReturnAmountList.ToArray());
            CollectionAssert.AreEqual(left.Lists.TotalCommissionAmountList.ToArray(), right.Lists.TotalCommissionAmountList.ToArray());
        }
    }

    [TestMethod]
    public void MultipleTraderCustomConsensusReadsOnlyCompletedBarsAndCanRestart()
    {
        CopyRealData();
        var link = App["MultipleTraderConfig"]!;
        link["Args"] = JsonSerializer.SerializeToNode(new
        {
            Execution = new { ParallelEnabled = false },
            Consensus = new { File = "../../scripts/consensus/Test.csx" },
            ChildrenById = new Dictionary<string, object>
            {
                ["ema-fast"] = new { Enabled = false },
                ["ema-slow"] = new { Enabled = false }
            },
            Main = new
            {
                TradeParamsConfig = new
                {
                    Args = new
                    {
                        TradeFilter = new { FilterDays = false, FilterTime = false, CloseAtSessionEnd = false },
                        StopLoss = new { Enabled = false }, TakeProfit = new { Enabled = false }
                    }
                }
            }
        });
        const string script = """
            public sealed class Test : IConsensusStrategy
            {
                public void Init(JsonElement args, int count) { }
                public ConsensusDecision EvaluateConsensusSignal(ConsensusContext context)
                {
                    var child = context.Children[0];
                    int i = context.BarIndex;
                    if (child.BarIndex != i || child.Id != "supertrend")
                        throw new InvalidDataException("Child did not finish this bar.");
                    double net = child.NetReturnPercent(i);
                    var target = i switch { 0 => TradeSignals.Buy, 2 => TradeSignals.Flat, _ => TradeSignals.None };
                    return new ConsensusDecision(target, "Test");
                }
            }
            return new Test();
            """;
        string file = Path.Combine(_home, "inputs/scripts/consensus/Test.csx");
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        File.WriteAllText(file, script.Replace("NetReturnPercent(i)", "NetReturnPercent(i + 1)"));
        var failed = engine.ConfigureMultipleTrader();
        engine.Init();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => engine.Run());
        engine.Terminate();
        Assert.AreEqual(0, failed.ProcessedBarCount);
        Assert.IsFalse(failed.MainTrader.AnalysisCompleted);

        File.WriteAllText(file, script);
        var group = engine.ConfigureMultipleTrader();
        engine.Init();
        engine.Run();
        engine.Terminate();
        Assert.AreEqual(1, group.Children.Count);
        Assert.AreEqual(1, group.TradeHistory.Count);
        Assert.AreEqual(1, group.TradeHistory[0].EntryBarIndex);
        Assert.AreEqual(3, group.TradeHistory[0].ExitBarIndex);
        Assert.AreEqual(PositionType.Flat, group.Position.Type);
    }

    [TestMethod]
    public void MultipleTraderRawVoteSurvivesBlockedPosition()
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Consensus = new { Args = new { Source = "RawStrategySignal" } },
            ChildrenById = new Dictionary<string, object>
            {
                ["ema-fast"] = new { TradeParamsConfig = new { Args = new { EnableLong = false, EnableShort = false } } },
                ["ema-slow"] = new { Enabled = false },
                ["supertrend"] = new { Enabled = false }
            }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var group = engine.ConfigureMultipleTrader();
        engine.Init();
        int rawCount = 0;
        for (int i = 0; i < engine.Bars.Count; i++)
        {
            group.RunOneStep(i);
            var child = group.Results.Single();
            Assert.AreEqual(PositionType.Flat, child.Position);
            Assert.AreEqual(child.RawStrategySignal, group.LastDecision.Target);
            if (child.RawStrategySignal is TradeSignals.Buy or TradeSignals.Sell)
                rawCount++;
        }
        engine.Terminate();
        Assert.IsTrue(rawCount > 0);
        Assert.AreEqual(0, group.Children[0].TradeHistory.Count);
    }

    [TestMethod]
    public void MultipleTraderRejectsUnknownChildAndGroup()
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Id"] = 999;
        Assert.ThrowsExactly<InvalidDataException>(() => StandardRun(session => session.RunMultipleTrader()));
        App["MultipleTraderConfig"]!["Id"] = 0;
        App["MultipleTraderConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            ChildrenById = new { missing = new { Enabled = false } }
        });
        Assert.ThrowsExactly<InvalidDataException>(() => StandardRun(session => session.RunMultipleTrader()));
    }

    [TestMethod]
    public void LoadAndArgumentsAndErrors()
    {
        File.WriteAllText(Path.Combine(Runs, "Helper.csx"), "int Twice(int n) => n * 2;\r\n");
        File.WriteAllText(Path.Combine(Runs, "Test.csx"), "#load \"Helper.csx\"\r\nreturn Twice(Args.GetProperty(\"N\").GetInt32());\r\n");
        App["ScriptConfig"]!["Args"]!["N"] = 21;
        Assert.AreEqual(42, Execute("Test.csx").GetInt32());
        File.WriteAllText(Path.Combine(Runs, "Test.csx"), "#load \"Missing.csx\"\r\nreturn 1;\r\n");
        Execute("Test.csx", "CompilationFailed");
        Execute("../bad.csx", "Failed");
        App["ScriptConfig"]!["Args"]!["ReadData"] = false;
        Execute("01_RunSingleTraderWithProgressAsync.csx", "Failed");
    }

    [TestMethod]
    public void CancelledReadDiscardsPartialSeries()
    {
        CopyRealData();
        var reader = new AlgoTrade.Core.StockDataReader.StockDataReader();
        using (reader)
        {
            string path = App["ReadData"]!["ReadSingleData"]!["SingleData"]!["StockDataFile"]!.GetValue<string>();
            reader.ReadMetaData(path);
            Assert.AreEqual(0, reader.ReadDataFast(path, shouldStop: () => true).Count);
            Assert.IsFalse(reader.IsDataReady);
            Assert.AreEqual(512, reader.ReadDataFast(path).Count);
        }
    }

    [TestMethod]
    public void StoppedRunTerminatesAtChunkBoundaryAndCanRestart()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var workflow = new global::Program(engine, _home).CreateWorkflow();
        workflow.ReadData();
        using (var stop = new RunStop(() => engine.TraderManager.GetTraders().OfType<SingleTrader>().Any(t => t.ProcessedBarCount > 0)))
        {
            Assert.AreEqual(0, workflow.SingleTrader().Count);
            var trader = engine.TraderManager.GetSingleTrader(0);
            Assert.AreEqual(RunStop.ChunkSize, trader.ProcessedBarCount);
            Assert.IsFalse(trader.AnalysisCompleted);
        }
        Assert.AreEqual(1, workflow.SingleTrader().Count);
        Assert.IsTrue(engine.TraderManager.GetSingleTrader(0).AnalysisCompleted);
    }

    [TestMethod]
    public async Task InterruptedReportClosesPartialFilesAndPreservesPreviousReport()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var workflow = new global::Program(engine, _home).CreateWorkflow();
        workflow.ReadData();
        workflow.SingleTrader();
        var files = new ReportSettings(new() { ["ListsMinimal.csv"] = "bars.csv", ["ListsMinimal.txt"] = "bars.txt" });
        var run = ReportRun.FromTrader(engine.TraderManager.GetSingleTrader(0), engine.GetData(), files);
        string directory = Path.Combine(_home, "reports");
        Directory.CreateDirectory(directory);
        string final = Path.Combine(directory, "bars.csv");
        File.WriteAllText(final, "old");
        int chunks = 0;
        using (var stop = new RunStop(() => Directory.GetFiles(directory, "*.partial").Length > 0 && ++chunks == 2))
            await Task.Run(() => new AlgoTrade.Core.Trading.Reports.SingleTraderReport(run, directory).Save());
        Assert.AreEqual("old", File.ReadAllText(final));
        var partials = Directory.GetFiles(directory, "*.partial");
        Assert.AreEqual(2, partials.Length);
        foreach (var path in partials)
        {
            using var exclusive = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None);
            Assert.IsTrue(exclusive.Length > 0);
        }
        var csv = partials.Single(p => p.Contains("bars.csv."));
        Assert.AreEqual(RunStop.ChunkSize + 1, File.ReadLines(csv).Count());
        new AlgoTrade.Core.Trading.Reports.SingleTraderReport(run, directory).Save();
        Assert.AreEqual(513, File.ReadLines(final).Count());
    }

    [TestMethod]
    public void ParallelOptimizationKeepsOrderMetricsCurvesAndResumePoint()
    {
        CopyRealData();
        const string file = "03_RunSingleTraderOptWithProgressAsync.csx";
        var args = App["OptimizationConfig"]!["Args"]!;
        args["ParallelEnabled"] = false;
        args["OptimizationTo"] = 7;
        args["SaveReturnCurves"] = true;
        string folder = Path.Combine(_home, "outputs/optimization/Current");
        string curves = Path.Combine(folder, "ReturnCurves.bin");
        string[] Results() => File.ReadLines(Path.Combine(folder, "Results.jsonl")).Select(line =>
        {
            var row = JsonSerializer.Deserialize<JsonElement>(line);
            return string.Join("|", new[] { "Number", "Status", "Parameters", "Metrics" }
                .Select(key => row.GetProperty(key).GetRawText()));
        }).ToArray();

        Execute(file);
        var sequential = Results();
        var samples = File.ReadAllBytes(curves);
        args["ParallelEnabled"] = true;
        args["ThreadCount"] = 3;
        App["ScriptConfig"]!["Args"]!["StartMode"] = "New";
        var summary = Execute(file);
        Assert.AreEqual(6L, summary.GetProperty("Completed").GetInt64());
        CollectionAssert.AreEqual(sequential, Results());
        CollectionAssert.AreEqual(samples, File.ReadAllBytes(curves));
        var snapshot = JsonSerializer.SerializeToElement(new OptimizationViewer(_home).Read("Current", 0, 0));
        Assert.AreEqual(200, snapshot.GetProperty("meta").GetProperty("Ranges")
            .GetProperty("SlowEmaPeriod").GetProperty("Max").GetInt32());

        args["ThreadCount"] = 2;
        args["OptimizationTo"] = 9;
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        Assert.AreEqual(8L, Execute(file).GetProperty("First").GetInt64());
        Assert.AreEqual(9, Results().Length);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void StoppedScriptDoesNotCommitPartialCandidate(bool parallel)
    {
        CopyRealData();
        const string file = "03_RunSingleTraderOptWithProgressAsync.csx";
        string path = Path.Combine(Runs, file);
        App["OptimizationConfig"]!["Args"]!["ParallelEnabled"] = parallel;
        App["OptimizationConfig"]!["Args"]!["ThreadCount"] = 3;
        string marker = Path.Combine(_home, "stop");
        File.WriteAllText(marker, "");
        File.WriteAllText(path, File.ReadAllText(path).Replace("trader.Run(i,",
            $"if (i == 10 && System.IO.File.Exists(@\"{marker}\")) RunStop.Current.Request(); trader.Run(i,"));
        Execute(file, "Cancelled");
        string rows = Path.Combine(_home, "outputs/optimization/Current/Results.jsonl");
        Assert.AreEqual(1, File.ReadLines(rows).Count());
        File.Delete(marker);
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        Assert.AreEqual(2L, Execute(file).GetProperty("First").GetInt64());
        Assert.AreEqual(3, File.ReadLines(rows).Count());
    }

    [TestMethod]
    public void SingleTraderAndOptimizationUseSameDataAndResults()
    {
        CopyRealData();
        var single = Execute("01_RunSingleTraderWithProgressAsync.csx")[0];
        Assert.AreEqual(512, single.GetProperty("Bars").GetInt32());
        var args = App["OptimizationConfig"]!["Args"]!;
        args["OptimizationFrom"] = 130;
        args["OptimizationTo"] = 130;
        var opt = Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        Assert.AreEqual(1L, opt.GetProperty("Completed").GetInt64());
        string index = Path.Combine(_home, "outputs/optimization/Current/Results.jsonl");
        var row = JsonSerializer.Deserialize<JsonElement>(File.ReadLines(index).Single());
        Assert.AreEqual(single.GetProperty("NetProfit").GetDouble(), row.GetProperty("Metrics")[0].GetDouble());
        args["OptimizationTo"] = 131;
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        Assert.AreEqual(131L, Execute("03_RunSingleTraderOptWithProgressAsync.csx").GetProperty("First").GetInt64());
        Assert.AreEqual(2, File.ReadLines(index).Count());
    }

    [TestMethod]
    public void DetailedSingleTraderMatchesMenuEngineAndCanBeEdited()
    {
        CopyRealData();
        var normal = StandardRun(session => session.SingleTrader())[0];
        const string file = "01_RunSingleTraderWithProgressAsync.csx";
        var detailed = Execute(file)[0];
        foreach (var field in normal.EnumerateObject().Where(p => p.Name != "Id"))
            Assert.AreEqual(field.Value.GetRawText(), detailed.GetProperty(field.Name).GetRawText(), field.Name);
        string path = Path.Combine(Runs, file);
        string script = File.ReadAllText(path).Replace("// signals.BuyModeIndex = index;", "signals.BuyModeIndex = 1;")
            .Replace("// signals.SellModeIndex = index;", "signals.SellModeIndex = 1;");
        File.WriteAllText(path, script);
        var edited = Execute(file)[0];
        Assert.AreNotEqual(normal.GetProperty("ClosedTrades").GetInt32(), edited.GetProperty("ClosedTrades").GetInt32());
        Assert.AreEqual(normal.GetProperty("ClosedTrades").GetInt32(), StandardRun(session => session.SingleTrader())[0].GetProperty("ClosedTrades").GetInt32());
    }

    [TestMethod]
    public void AutoArchivesIncompatibleRunAndResumesOnlyMatchingRun()
    {
        CopyRealData();
        var filter = App["ReadData"]!["DefaultFilter"]!;
        filter["FilterMode"] = "LastPercent";
        filter["P1"] = 30;
        filter["P2"] = 30;
        const string detailed = "03_RunSingleTraderOptWithProgressAsync.csx";
        string root = Path.Combine(_home, "outputs/optimization");
        string index = Path.Combine(root, "Current/Results.jsonl");
        string state = Path.Combine(_home, "inputs/optimization/OptimizationState.json");
        StandardOptimization();

        void VerifyFreshStart(Func<JsonElement> start)
        {
            var saved = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(state));
            string id = saved.GetProperty("RunId").GetString()!;
            byte[] rows = File.ReadAllBytes(index);
            var result = start();
            Assert.AreEqual(1L, result.GetProperty("First").GetInt64());
            StringAssert.StartsWith(result.GetProperty("Decision").GetString()!, "Auto → New");
            CollectionAssert.AreEqual(rows, File.ReadAllBytes(Path.Combine(root, "Archive", id, "Results.jsonl")));
            Assert.AreEqual(4, File.ReadLines(index).Count());
        }

        filter["FilterMode"] = "All";
        App["OptimizationConfig"]!["Args"]!["OptimizationTo"] = 4;
        VerifyFreshStart(StandardOptimization);
        VerifyFreshStart(() => Execute(detailed));

        App["OptimizationConfig"]!["Args"]!["OptimizationTo"] = 5;
        Assert.AreEqual(5L, Execute(detailed).GetProperty("First").GetInt64());
        Assert.AreEqual(5, File.ReadLines(index).Count());
    }

    [TestMethod]
    public void DetailedOptimizationResumesOnlyWithSameSource()
    {
        CopyRealData();
        const string file = "03_RunSingleTraderOptWithProgressAsync.csx";
        string index = Path.Combine(_home, "outputs/optimization/Current/Results.jsonl");
        StandardOptimization();
        var normal = File.ReadLines(index).Select(line => JsonSerializer.Deserialize<JsonElement>(line)
            .GetProperty("Metrics").GetRawText()).ToArray();
        App["ScriptConfig"]!["Args"]!["StartMode"] = "New";
        var first = Execute(file);
        var detailed = File.ReadLines(index).Select(line => JsonSerializer.Deserialize<JsonElement>(line)
            .GetProperty("Metrics").GetRawText()).ToArray();
        CollectionAssert.AreEqual(normal, detailed);
        Assert.AreEqual(1L, first.GetProperty("Skipped").GetInt64());
        Assert.AreEqual(2L, first.GetProperty("Completed").GetInt64());
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        App["OptimizationConfig"]!["Args"]!["OptimizationTo"] = 4;
        var resumed = Execute(file);
        Assert.AreEqual(4L, resumed.GetProperty("First").GetInt64());
        Assert.AreEqual(1L, resumed.GetProperty("Completed").GetInt64());
        App["OptimizationConfig"]!["Args"]!["OptimizationTo"] = 5;
        File.AppendAllText(Path.Combine(Runs, file), "// changed\r\n");
        Execute(file, "Failed");
        Assert.AreEqual(4, File.ReadLines(index).Count());
    }

    [TestMethod]
    [DataRow(false, "7", "07_RunConfirmedSingleTraderOptWithProgressAsync.csx")]
    [DataRow(true, "8", "08_RunConfirmedMultipleTraderOptWithProgressAsync.csx")]
    public void ConfirmedOptimizationScriptResumesMenuRun(bool multiple, string number, string file)
    {
        CopyRealData();
        var args = App[multiple ? "ConfirmedMultipleOptimizationConfig" : "ConfirmedOptimizationConfig"]!["Args"]!;
        args["Side"] = "BuyOnly";
        args["OptimizationTo"] = 1;
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using (var first = new AlgoTrader(AppConfigLoader.Load(ConfigPath)))
        {
            var menu = new Queue<string>([multiple ? "13e" : "10e", "0"]);
            new global::Program(first, _home).Start(menu.Dequeue);
        }
        string folder = multiple ? "confirmedMultipleOptimization" : "confirmedOptimization";
        string results = Path.Combine(_home, "outputs", folder, "Current", "Results.jsonl");
        string original = File.ReadLines(results).Single();
        args["OptimizationTo"] = 2;
        App["ScriptConfig"]!["Args"] = JsonSerializer.SerializeToNode(new { StartMode = "Continue", ReadData = !multiple });
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>();
        if (multiple) choices.Enqueue("1");
        foreach (var key in new[] { "8", "", number, "", "0" }) choices.Enqueue(key);
        new global::Program(engine, _home).Start(choices.Dequeue);
        var run = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(_home, "outputs/scripts/LastRun.json")));
        Assert.AreEqual(file, run.GetProperty("File").GetString());
        Assert.AreEqual("Completed", run.GetProperty("Status").GetString(), run.GetProperty("Error").GetString());
        var result = run.GetProperty("Result");
        Assert.AreEqual(2L, result.GetProperty("First").GetInt64());
        Assert.AreEqual(1L, result.GetProperty("Completed").GetInt64());
        Assert.AreEqual(0L, result.GetProperty("Errors").GetInt64());
        string[] rows = File.ReadAllLines(results);
        Assert.AreEqual(2, rows.Length);
        Assert.AreEqual(original, rows[0]);
        Assert.AreEqual(0, choices.Count);
    }

    [TestMethod]
    public void ScriptMenuIncludesUnnumberedScriptsInAlphabeticalOrder()
    {
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        string folder = Directory.CreateDirectory(Path.Combine(Runs, "Examples")).FullName;
        File.WriteAllText(Path.Combine(folder, "Zebra.csx"), "return 3;\r\n");
        File.WriteAllText(Path.Combine(folder, "Alpha.csx"), "return 2;\r\n");
        File.WriteAllText(Path.Combine(folder, "01_Test.csx"), "return 1;\r\n");
        File.WriteAllText(Path.Combine(folder, "00_Notes.txt"), "notes\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["8", "3", "Examples", "2", "", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        var json = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(_home, "outputs/scripts/LastRun.json")));
        Assert.AreEqual("Alpha.csx", json.GetProperty("File").GetString());
        Assert.AreEqual(2, json.GetProperty("Result").GetInt32());
        Assert.AreEqual(0, choices.Count);
    }

    [TestMethod]
    public void MenuListsFilesAndReloadsSelectionFromDisk()
    {
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        string script = Path.Combine(Runs, "00_Test.csx");
        string output = Path.Combine(_home, "outputs/scripts/LastRun.json");
        File.WriteAllText(script, "return 1;\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["8", "", "1", "R", "0", "0", "0", "0"]);
        var values = new List<int>();
        string Select()
        {
            string choice = choices.Dequeue();
            if (choices.Count is 4 or 3)
            {
                values.Add(JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(output)).GetProperty("Result").GetInt32());
                if (choice == "R") File.WriteAllText(script, "return 2;\r\n");
            }
            return choice;
        }
        new global::Program(engine, _home).Start(Select);
        Assert.AreEqual(0, choices.Count);
        CollectionAssert.AreEqual(new[] { 1, 2 }, values);
        Assert.AreEqual("01_RunSingleTraderWithProgressAsync.csx", engine.Settings.ScriptConfig.File);
    }

    [TestMethod]
    public void SingleTraderMovesPreviousReportsWithoutOverwritingAnExistingArchive()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        string root = Path.Combine(_home, "outputs/logs/singleTrader");
        string current = Path.Combine(root, "Current");
        string archive = Path.Combine(root, "Archive");
        StandardRun(session => session.SingleTrader());
        Assert.IsTrue(Directory.EnumerateFiles(current, "SingleTraderMetrics.csv", SearchOption.AllDirectories).Any());
        Assert.AreEqual(0, Directory.GetDirectories(archive).Length);
        File.WriteAllText(Path.Combine(current, "Run.json"), "{\"Started\":\"2026-12-28T21:04:02\"}\r\n");
        File.WriteAllText(Path.Combine(current, "previous.txt"), "previous");
        Directory.CreateDirectory(Path.Combine(archive, "20261228_210402"));
        StandardRun(session => session.SingleTrader());
        Assert.AreEqual("previous", File.ReadAllText(Path.Combine(archive, "20261228_210402_1", "previous.txt")));
        Assert.IsFalse(File.Exists(Path.Combine(current, "previous.txt")));
        Assert.AreEqual(2, Directory.GetDirectories(archive).Length);
        App["ReportConfig"]!["Args"]!["Enabled"] = false;
        StandardRun(session => session.SingleTrader());
        Assert.AreEqual(2, Directory.GetDirectories(archive).Length);
        Assert.IsTrue(Directory.EnumerateFiles(current, "SingleTraderMetrics.csv", SearchOption.AllDirectories).Any());
        Assert.AreEqual(0, Directory.GetDirectories(root, ".pending-*").Length);
    }

    [TestMethod]
    public void DetailedScriptUsesExistingBarsAndExportsArchive()
    {
        CopyRealData();
        App["RunMode"] = "Interactive";
        App["ScriptConfig"]!["File"] = "01_RunSingleTraderWithProgressAsync.csx";
        App["ScriptConfig"]!["Args"]!["ReadData"] = false;
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["1", "8", Runs, "1", "", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        var json = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(_home, "outputs/scripts/LastRun.json")));
        Assert.AreEqual("Completed", json.GetProperty("Status").GetString(), json.GetProperty("Error").GetString());
        Assert.AreEqual("01_RunSingleTraderWithProgressAsync.csx", json.GetProperty("File").GetString());
        var saved = SingleTraderBinary.LoadBinary(Path.Combine(_home, "inputs/binaries/SingleTrader.stb"));
        Assert.AreEqual(512, saved.Data.Bars.Count);
        Assert.IsNull(RunCache.Find(Path.Combine(_home, "inputs/binaries"), engine.GetData(),
            engine.Settings.ForSymbol(engine.SymbolName)));
        Assert.AreEqual(512, engine.Bars.Count);
        Assert.AreEqual(0, engine.TraderManager.Count);
        Assert.IsTrue(Directory.EnumerateFiles(Path.Combine(_home, "outputs/logs/singleTrader/Current"), "SingleTraderMetrics.csv", SearchOption.AllDirectories).Any());
    }

    [TestMethod]
    public async Task DetailedScriptReportsStagesAndBarProgress()
    {
        CopyRealData();
        App["ScriptConfig"]!["File"] = "01_RunSingleTraderWithProgressAsync.csx";
        App["ScriptConfig"]!["Args"]!["ProgressEveryPercent"] = 25;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var messages = new List<string>();
        var session = new global::Program(engine, _home).CreateWorkflow();
        await WorkflowScript.ExecuteAsync(Runs, engine.Settings.ScriptConfig, session, messages.Add);
        var progress = messages.Where(m => m.StartsWith("Progress:")).ToArray();
        Assert.AreEqual(4, progress.Length);
        StringAssert.Contains(progress[0], "128/512");
        StringAssert.Contains(progress[3], "512/512");
        int previous = -1;
        foreach (string stage in new[] { "Total Bars", "Reset()", "Init()", "Run() started", "512/512",
            "Terminate()", "Closed Trades", "Net Profit", "Output processing completed" })
        {
            int index = messages.FindIndex(m => m.Contains(stage));
            Assert.IsTrue(index > previous, stage);
            previous = index;
        }
    }

    [TestMethod]
    public void IndependentCurvesUseCommittedCompletedRowsOnly()
    {
        CopyRealData();
        var args = App["OptimizationConfig"]!["Args"]!;
        args["SaveBinary"] = false;
        args["SaveReturnCurves"] = true;
        args["SavePerformanceLog"] = true;
        args["ValidateTrader"] = false;
        args["ReturnCurveSampleCount"] = 32;
        args["OptimizationTo"] = 2;
        Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        var viewer = new OptimizationViewer(_home);
        var phases = File.ReadAllLines(Path.Combine(_home, "outputs/optimization/Current/OptimizationPhases.csv"));
        Assert.AreEqual(2, phases.Length);
        var times = phases[1].Split(';').Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        Assert.AreEqual(2d, times[0]);
        Assert.AreEqual(0d, times[4]);
        Assert.AreEqual(times[^1], times[1..^1].Sum(), 0.005);
        var snapshot = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0));
        string id = snapshot.GetProperty("id").GetString()!;
        Assert.IsTrue(snapshot.GetProperty("hasCurves").GetBoolean());
        var bytes = viewer.Curves("Current", id, "0");
        Assert.AreEqual(16 + 32 * 16, bytes.Length);
        Assert.AreEqual(2L, BitConverter.ToInt64(bytes, 0));
        var row = snapshot.GetProperty("rows")[1];
        Assert.AreEqual(row.GetProperty("net").GetDouble(), BitConverter.ToDouble(bytes, 16 + 31 * 8), 0.00001);
        Assert.AreEqual(row.GetProperty("gross").GetDouble(), BitConverter.ToDouble(bytes, bytes.Length - 8), 0.00001);
        args["ValidateTrader"] = true;
        args["OptimizationTo"] = 3;
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        var updated = File.ReadAllLines(Path.Combine(_home, "outputs/optimization/Current/OptimizationPhases.csv"));
        Assert.AreEqual(3, updated.Length);
        Assert.IsTrue(double.Parse(updated[2].Split(';')[4], System.Globalization.CultureInfo.InvariantCulture) > 0);
        var more = viewer.Curves("Current", id, "0,1");
        Assert.AreEqual(3L, BitConverter.ToInt64(more, bytes.Length));
        CollectionAssert.AreEqual(bytes, more[..bytes.Length]);
    }

    [TestMethod]
    public void ViewerReadsOnlyCommittedRowsAndFollowsArchive()
    {
        CopyRealData();
        var viewer = new OptimizationViewer(_home);
        var args = App["OptimizationConfig"]!["Args"]!;
        args["OptimizationTo"] = 2;
        args["SaveBinary"] = false;
        Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        JsonElement Read(string run, long offset) => JsonSerializer.SerializeToElement(viewer.Read(run, offset, 0));
        var first = Read("Current", 0);
        Assert.AreEqual(2, first.GetProperty("rows").GetArrayLength());
        Assert.IsFalse(first.GetProperty("hasBinary").GetBoolean());
        var entries = first.GetProperty("rows");
        string[] titles = entries[0].GetProperty("headings").Deserialize<string[]>()!;
        string[] cells = entries[1].GetProperty("console").GetString()!.Split('\t');
        Assert.AreEqual(titles.Length, cells.Length);
        Assert.AreEqual("#", titles[0]);
        Assert.AreEqual("[cur/tot]", titles[1]);
        Assert.AreEqual("2", cells[0]);
        Assert.AreEqual("5", cells[Array.IndexOf(titles, "FastEmaPeriod")]);
        Assert.AreEqual("10", cells[Array.IndexOf(titles, "SlowEmaPeriod")]);
        Assert.IsTrue(entries[1].GetProperty("gross").GetDouble() >= entries[1].GetProperty("net").GetDouble());
        long at = first.GetProperty("offset").GetInt64();
        string path = Path.Combine(_home, "outputs/optimization/Current/Results.jsonl");
        File.AppendAllText(path, "incomplete");
        Assert.AreEqual(0, Read("Current", at).GetProperty("rows").GetArrayLength());
        using (var stream = File.OpenWrite(path)) stream.SetLength(at);
        args["OptimizationTo"] = 3;
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        Assert.AreEqual(1, Read("Current", at).GetProperty("rows").GetArrayLength());
        App["ScriptConfig"]!["Args"]!["StartMode"] = "New";
        Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        var archive = viewer.Runs().Single(s => s.StartsWith("Archive/"));
        Assert.AreEqual(3, Read(archive, 0).GetProperty("rows").GetArrayLength());
        Assert.AreNotEqual(first.GetProperty("id").GetString(), Read("Current", 0).GetProperty("id").GetString());
        var switched = JsonSerializer.SerializeToElement(viewer.Read("Current", 12, 0, previous: first.GetProperty("id").GetString()));
        Assert.AreEqual(0L, switched.GetProperty("start").GetInt64());
        Assert.AreEqual(3L, switched.GetProperty("plannedEnd").GetInt64());
    }

    [TestMethod]
    [DataRow(false, true)]
    [DataRow(true, false)]
    public void ViewerWorksWithoutCsv(bool binary, bool txt)
    {
        CopyRealData();
        var args = App["OptimizationConfig"]!["Args"]!;
        args["SaveCsv"] = false;
        args["SaveTxt"] = txt;
        args["SaveBinary"] = binary;
        args["IncludeStatistics"] = true;
        Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        var viewer = new OptimizationViewer(_home);
        var snapshot = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0));
        Assert.AreEqual(3, snapshot.GetProperty("rows").GetArrayLength());
        var fields = snapshot.GetProperty("fields").Deserialize<string[]>()!;
        var column = Array.IndexOf(fields, txt ? "GrossReturnPercent" : "NetProfit");
        Assert.IsTrue(column >= 0);
        var subset = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0, $"0,1,{column}"));
        var values = subset.GetProperty("rows")[1].GetProperty("values");
        Assert.AreEqual(3, values.GetArrayLength());
        Assert.IsTrue(values[2].ToString().Length > 0);
        foreach (string suffix in new[] { "js", "css", "html" })
            Assert.IsNotNull(typeof(OptimizationViewer).Assembly.GetManifestResourceInfo($"AlgoTrade.ReportViewer.Web.optimization.{suffix}"));
    }

    [TestMethod]
    public void ViewerLoadsSelectedBinaryCurveAndDetailedLog()
    {
        CopyRealData();
        var args = App["OptimizationConfig"]!["Args"]!;
        args["SaveBinary"] = true;
        args["SaveCsv"] = true;
        args["IncludeStatistics"] = true;
        StandardOptimization();
        var viewer = new OptimizationViewer(_home);
        var data = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0));
        var r = data.GetProperty("rows")[1];
        var detail = JsonSerializer.SerializeToElement(viewer.Read("Current", r.GetProperty("at").GetInt64(),
            r.GetProperty("binary").GetInt64(), detail: true));
        var item = detail.GetProperty("rows")[0];
        string replay = viewer.Replay("Current", data.GetProperty("id").GetString()!,
            r.GetProperty("at").GetInt64(), 2, CancellationToken.None);
        var saved = SingleTraderBinary.LoadBinary(Path.Combine(_home, "inputs/binaries", replay));
        Assert.AreEqual(512, saved.Lists.BarCount);
        var curve = item.GetProperty("analysis").GetProperty("NetReturnPercentCurve");
        Assert.AreEqual(512, curve.GetArrayLength());
        var keys = detail.GetProperty("fields").Deserialize<string[]>()!;
        var values = item.GetProperty("values");
        var grossPf = item.GetProperty("analysis").GetProperty("Statistics").GetProperty("All")
            .GetProperty("Gross").GetProperty("ProfitFactor");
        Assert.AreEqual(grossPf.GetRawText(), values[Array.IndexOf(keys, "GrossProfitFactor")].GetRawText());
        var limited = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0, "0,1,2"));
        int pfIndex = Array.IndexOf(limited.GetProperty("hidden").Deserialize<string[]>()!, "GrossProfitFactor");
        Assert.AreEqual(grossPf.GetRawText(), limited.GetProperty("rows")[1].GetProperty("supplement")[pfIndex].GetRawText());
        Assert.AreEqual(2, values[0].GetInt32());
        Assert.AreEqual(values[Array.IndexOf(keys, "NetReturnPercent")].GetDouble(), curve[511].GetDouble(), 0.00001);
        Assert.IsFalse(string.IsNullOrEmpty(values[Array.IndexOf(keys, "GrossReturnPercent")].GetString()));
    }

    [TestMethod]
    public void NewOptimizationRecordsSkippedAndCompletedRows()
    {
        CopyRealData();
        App["ScriptConfig"]!["Args"]!["StartMode"] = "New";
        var result = Execute("03_RunSingleTraderOptWithProgressAsync.csx");
        Assert.AreEqual(1L, result.GetProperty("Skipped").GetInt64());
        Assert.AreEqual(2L, result.GetProperty("Completed").GetInt64());
        string index = Path.Combine(_home, "outputs/optimization/Current/Results.jsonl");
        var rows = File.ReadAllLines(index);
        Assert.AreEqual(3, rows.Length);
        StringAssert.Contains(rows[0], "Skipped");
    }

    [TestMethod]
    public void ScriptScopesAreIndependentAndMenuCanRunScript()
    {
        CopyRealData();
        App["ScriptConfig"]!["Args"]!["Modes"] = new JsonArray(0, 1);
        var first = Execute("Helpers/CompareModes.csx");
        Assert.AreEqual(2, first.GetArrayLength());
        Assert.AreNotEqual(first[0].GetProperty("ClosedTrades").GetInt32(), first[1].GetProperty("ClosedTrades").GetInt32());
        App["RunMode"] = "Interactive";
        var normal = Execute("01_RunSingleTraderWithProgressAsync.csx");
        Assert.AreEqual(first[0].GetProperty("NetProfit").GetDouble(), normal[0].GetProperty("NetProfit").GetDouble());
    }

    [TestMethod]
    public async Task ArchiveScriptAndReportExportUseRealStb()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        App["ScriptConfig"]!["ArchiveFile"] = "Helpers/ArchiveSummary.csx";
        Execute("01_RunSingleTraderWithProgressAsync.csx");
        string root = Path.Combine(_home, "inputs", "binaries");
        string path = Path.Combine(root, "SingleTrader.stb");
        var script = ArchiveScript.ForViewer(_home);
        Assert.IsTrue(script.Enabled);
        var summary = await script.ExecuteAsync(path, CancellationToken.None);
        StringAssert.Contains(summary, "512 bar");
        App["ScriptConfig"]!["Args"] = new JsonObject { ["Path"] = "SingleTrader.stb", ["Action"] = "WriteReports" };
        Execute("Helpers/Archive.csx");
        Assert.IsTrue(File.Exists(Path.Combine(_home, "outputs/logs/replay/Run_SingleTrader/SingleTraderMetrics.csv")));
    }

    [TestMethod]
    public void ZigZagSelectionKeepsOriginalIndicesAndUsesOnlySelectedProfiles()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var settings = ZigZagAnalysis.Load(_home) with { DeviationPercents = [0.5, 1, 2] };
        var chart = new ZigZagChartData(engine.GetData(), settings, [[-11, 12, 12, 15], [11, 12], [-11, 13]]);
        string exports = Path.Combine(_home, "outputs", "zigzag", "Exports");
        var request = new ZigZagExportRequest(10, 10, [0.5, 2], true, true, true, true, false);
        string folder = ZigZagAnalysis.ExportSelection(chart, exports, request, CancellationToken.None);
        var lines = File.ReadAllLines(Path.Combine(folder, "ZigZagPivotLists.csv"));
        Assert.AreEqual(2, lines.Length);
        var row = lines[1].Split(';');
        Assert.AreEqual("10", row[0]);
        CollectionAssert.AreEqual(new[] { "-1", "-1", "2", "0", "2D", "-2", "100.00", "0.00" }, row[9..17]);
        var events = File.ReadAllLines(Path.Combine(folder, "ZigZagPivots.csv"));
        Assert.AreEqual(3, events.Length);
        Assert.AreEqual("12", events[1].Split(';')[6]);
        var neighbors = File.ReadAllLines(Path.Combine(folder, "ZigZagNeighbors.csv"))[1].Split(';');
        Assert.AreEqual(6, neighbors.Skip(row.Length).Count(v => v != ""));
        Assert.AreEqual(4, Directory.GetFiles(folder).Length);
        Assert.IsTrue(File.Exists(Path.Combine(folder, "ExportConfig.json")));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ZigZagAnalysis.ExportSelection(chart, exports, request with { EndBar = 9 }, CancellationToken.None));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ZigZagAnalysis.ExportSelection(chart, exports, request with { Profiles = [] }, CancellationToken.None));
        Assert.AreEqual(1, Directory.GetDirectories(exports).Length);
    }

    [TestMethod]
    public void ZigZagPublishesBeforeChartAndMovesOnlyPreviousRun()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var settings = ZigZagAnalysis.Load(_home);
        string root = Path.Combine(_home, "outputs/zigzag");
        string current = Path.Combine(root, "Current");
        string archive = Path.Combine(root, "Archive");
        int opened = 0;
        ZigZagAnalysis.Export(engine, _home, settings, _ => { }, CancellationToken.None, chart =>
        {
            opened++;
            Assert.AreEqual(512, chart.Data.Bars.Count);
            Assert.IsTrue(File.Exists(Path.Combine(current, "ZigZag.zzb")));
            Assert.AreEqual(0, Directory.GetDirectories(archive).Length);
        });
        Assert.AreEqual(1, opened);
        string id = RunOutput.ReadId(current);
        Assert.IsTrue(File.Exists(Path.Combine(_home, "inputs/binaries/zigzag", id + ".zzb")));
        ZigZagAnalysis.Export(engine, _home, settings with { SaveBinary = false }, _ => { }, CancellationToken.None, _ => { });
        Assert.AreNotEqual(id, RunOutput.ReadId(current));
        Assert.AreEqual(Path.Combine(archive, id), Directory.GetDirectories(archive).Single());
        Assert.IsFalse(File.Exists(Path.Combine(current, "ZigZag.zzb")));
        Assert.AreEqual(512, ZigZagChartData.Load(Path.Combine(archive, id, "ZigZag.zzb")).Data.Bars.Count);
    }

    [TestMethod]
    [DataRow(2, 2)]
    [DataRow(5, 5)]
    [DataRow(5, 2)]
    [DataRow(0, 0)]
    public void MenuNineRunsZigZagAndPublishesMatchingPivotFiles(int left, int right)
    {
        CopyRealData();
        string settingsPath = Path.Combine(_home, "inputs/configs/appConfig/ZigZagConfig.json");
        var settings = JsonNode.Parse(File.ReadAllText(settingsPath))!;
        settings["LeftBarCount"] = left;
        settings["RightBarCount"] = right;
        settings["WriteNeighborCsv"] = true;
        settings["WriteNeighborTxt"] = true;
        File.WriteAllText(settingsPath, settings.ToJsonString() + "\r\n");
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var choices = new Queue<string>(["9", "0"]);
        new global::Program(engine, _home).Start(choices.Dequeue);
        var run = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(_home, "outputs/scripts/LastRun.json")));
        Assert.AreEqual("04_ZigZagAnalysis.csx", run.GetProperty("File").GetString());
        Assert.AreEqual("Completed", run.GetProperty("Status").GetString(), run.GetProperty("Error").GetString());
        Assert.AreEqual(512, run.GetProperty("Result").GetProperty("Bars").GetInt32());
        string root = Path.Combine(_home, "outputs", "zigzag");
        string folder = Path.Combine(root, "Current");
        string archive = Path.Combine(root, "Archive");
        Assert.AreEqual(0, Directory.GetFiles(root).Length);
        Assert.AreEqual(2, Directory.GetDirectories(root).Length);
        Assert.AreEqual(0, Directory.GetDirectories(archive).Length);
        Assert.AreEqual(folder, run.GetProperty("Result").GetProperty("Folder").GetString());
        var saved = ZigZagChartData.LoadCsv(folder);
        var binary = ZigZagChartData.Load(Path.Combine(folder, ZigZagChartData.FileName));
        var backup = ZigZagChartData.Load(Directory.GetFiles(Path.Combine(_home, "inputs/binaries/zigzag"), "*.zzb").Single());
        var legacy = ZigZagChartData.LoadCsv(folder);
        Assert.AreEqual(left, binary.Settings.LeftBarCount);
        Assert.AreEqual(right, backup.Settings.RightBarCount);
        Assert.AreEqual(512, binary.Data.Bars.Count);
        CollectionAssert.AreEqual(binary.Settings.DeviationPercents, legacy.Settings.DeviationPercents);
        for (int k = 0; k < binary.Events.Length; k++)
        {
            CollectionAssert.AreEqual(binary.Events[k], saved.Events[k]);
            CollectionAssert.AreEqual(binary.Events[k], legacy.Events[k]);
            CollectionAssert.AreEqual(binary.Events[k], binary.Preview(binary.Settings.DeviationPercents[k]));
            CollectionAssert.AreEqual(binary.Events[k], backup.Events[k]);
        }
        for (int i = 0; i < binary.Data.Bars.Count; i++)
        {
            var b = binary.Data.Bars[i];
            var old = legacy.Data.Bars[i];
            Assert.AreEqual((b.DateTime, b.Open, b.High, b.Low, b.Close, b.Volume, b.Size),
                (old.DateTime, old.Open, old.High, old.Low, old.Close, old.Volume, old.Size));
        }
        var matrix = File.ReadLines(Path.Combine(folder, "ZigZagPivotLists.csv")).Select(line => line.Split(';')).ToArray();
        var text = File.ReadLines(Path.Combine(folder, "ZigZagPivotLists.txt")).Skip(2)
            .Where((_, index) => index != 1).ToArray();
        Assert.AreEqual(513, matrix.Length);
        Assert.AreEqual(matrix.Length, text.Length);
        var headers = matrix[0];
        int start = Array.IndexOf(headers, "TepePrice") + 1;
        int firstProfile = Array.IndexOf(headers, "Size") + 1;
        int endProfile = Array.IndexOf(headers, "Dip");
        Assert.AreEqual(settings["DeviationPercents"]!.AsArray().Count, endProfile - firstProfile);
        Assert.AreEqual(start, headers.Length);
        var wide = File.ReadLines(Path.Combine(folder, "ZigZagNeighbors.csv")).Select(line => line.Split(';')).ToArray();
        var wideText = File.ReadAllLines(Path.Combine(folder, "ZigZagNeighbors.txt"));
        Assert.AreEqual(matrix.Length, wide.Length);
        Assert.AreEqual(matrix.Length, wideText.Length);
        Assert.AreEqual(start + (endProfile - firstProfile) * 6 * (left + right + 1), wide[0].Length);
        for (int row = 0; row < wide.Length; row++)
        {
            CollectionAssert.AreEqual(matrix[row], wide[row][..start]);
            CollectionAssert.AreEqual(wide[row], wideText[row].Split('\t'));
        }
        for (int row = 0; row < matrix.Length; row++)
            CollectionAssert.AreEqual(matrix[row], text[row].Split('|', StringSplitOptions.TrimEntries));
        for (int profile = firstProfile; profile < endProfile; profile++)
        {
            foreach (string side in new[] { "Dip", "Tepe" })
            {
                string signal = side == "Dip" ? "-1" : "1";
                for (int offset = -left; offset <= right; offset++)
                foreach (string field in new[] { "Low", "Close", "High" })
                {
                    int price = Array.IndexOf(headers, field);
                    int index = start++;
                    Assert.AreEqual(headers[profile] + " " + side + (offset > 0 ? "+" : "") + offset + " " + field, wide[0][index]);
                    for (int row = 1; row < matrix.Length; row++)
                    {
                        int neighbor = row + offset;
                        bool pivot = matrix[row][profile] == signal || matrix[row][profile] == "2";
                        string expected = pivot && neighbor >= 1 && neighbor < matrix.Length
                            ? matrix[neighbor][price] : "";
                        Assert.AreEqual(expected, wide[row][index]);
                    }
                }
            }
        }
        var csv = File.ReadAllLines(Path.Combine(folder, "ZigZagPivots.csv"));
        var txt = File.ReadAllLines(Path.Combine(folder, "ZigZagPivots.txt"));
        CollectionAssert.AreEqual(csv, txt.Select(line => string.Join(";", line.Split('|', StringSplitOptions.TrimEntries))).ToArray());
        Assert.AreEqual("01_RunSingleTraderWithProgressAsync.csx", engine.Settings.ScriptConfig.File);
    }

    [TestMethod]
    public void MainMenuAcceptsExitKeys()
    {
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        foreach (string key in new[] { "Q", "q", "0" })
        {
            var choices = new Queue<string>([key, "0"]);
            new global::Program(engine, _home).Start(choices.Dequeue);
            Assert.AreEqual(1, choices.Count);
        }
    }

    [TestMethod]
    public void TraderAndOptimizerLoadMissingBarsAndReuseTheSameSeries()
    {
        CopyRealData();
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        foreach (string first in new[] { "2", "4" })
        {
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            var keys = new Queue<string>([first, first == "2" ? "4" : "2", "0"]);
            var series = new List<AlgoTrade.Core.Data.LoadedStockData>();
            string Select()
            {
                if (engine.IsDataReady) series.Add(engine.GetData());
                return keys.Dequeue();
            }
            new global::Program(engine, _home).Start(Select);
            Assert.AreEqual(2, series.Count);
            Assert.AreSame(series[0], series[1]);
            Assert.AreEqual(512, engine.TraderManager.GetSingleTrader(0).ProcessedBarCount);
            Assert.AreEqual(3, File.ReadLines(Path.Combine(_home, "outputs/optimization/Current/Results.jsonl")).Count());
        }
    }

    [TestMethod]
    public void AutomaticJobsMustNotConflict()
    {
        App["OptimizationConfig"]!["Args"]!["RunOnAutomatic"] = true;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidDataException>(() => AppConfigLoader.Load(ConfigPath));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void LoadedSingleTraderReportsConfiguredIntervalsAndFinalBar(bool validate)
    {
        CopyRealData();
        App["RunMode"] = "Interactive";
        App["SingleTraderProgressEveryPercent"] = 30;
        App["ValidateTrader"] = validate;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var keys = new Queue<string>(["1", "2", "0"]);
        var console = Console.Out;
        using var output = new StringWriter();
        try
        {
            Console.SetOut(output);
            new global::Program(engine, _home).Start(keys.Dequeue);
        }
        finally { Console.SetOut(console); }
        var progress = output.ToString().Split(Environment.NewLine).Where(line => line.StartsWith("Progress:")).ToArray();
        var trader = engine.TraderManager.GetSingleTrader(0);
        Assert.AreEqual(validate, trader.ValidateTrader);
        Assert.AreEqual(validate, trader.Timings.Validation > 0);
        Assert.IsTrue(trader.AnalysisCompleted);
        Assert.AreEqual(4, progress.Length);
        StringAssert.Contains(progress[0], "154/512");
        StringAssert.Contains(progress[^1], "512/512");
    }

    [TestMethod]
    public void ReuseAndMenuParity()
    {
        CopyRealData();
        File.WriteAllText(Path.Combine(Runs, "Repeat.csx"),
            "Run.ReadData();\r\nvar before = Run.SingleTrader()[0];\r\nvar after = Run.SingleTrader()[0];\r\nreturn new[] { before, after };\r\n");
        var runs = Execute("Repeat.csx");
        Assert.AreEqual(runs[0].GetRawText(), runs[1].GetRawText());
        Assert.IsTrue(runs[0].GetProperty("ClosedTrades").GetInt32() > 0);

        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var keys = new Queue<string>(["5", "0"]);
        var console = Console.Out;
        using var output = new StringWriter();
        try
        {
            Console.SetOut(output);
            new global::Program(engine, _home).Start(keys.Dequeue);
        }
        finally { Console.SetOut(console); }
        var progress = output.ToString().Split(Environment.NewLine).Where(line => line.StartsWith("Progress:")).ToArray();
        Assert.AreEqual(20, progress.Length);
        string blank = Environment.NewLine + Environment.NewLine;
        StringAssert.Contains(output.ToString(), blank + string.Join(Environment.NewLine, progress[..^1]) + blank);
        StringAssert.Contains(output.ToString(), blank + progress[^1] + blank);
        StringAssert.Contains(progress[0], "26/512");
        StringAssert.Contains(progress[^1], "512/512");
        var trader = engine.TraderManager.GetSingleTrader(0);
        Assert.AreEqual(runs[0].GetProperty("NetProfit").GetDouble(), trader.Metrics.NetProfit);
        Assert.AreEqual(runs[0].GetProperty("ClosedTrades").GetInt32(), trader.TradeHistory.Count);
    }

    [TestMethod]
    public async Task CancellationReachesRunningScript()
    {
        File.WriteAllText(Path.Combine(Runs, "Cancel.csx"),
            "Log(\"ready\");\r\nawait Task.Delay(30000, Token);\r\nreturn 0;\r\n");
        using var stop = new CancellationTokenSource();
        var settings = new ScriptSettings { File = "Cancel.csx" };
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var session = new global::Program(engine, _home, stop.Token).CreateWorkflow();
        bool started = false;
        try
        {
            await WorkflowScript.ExecuteAsync(Runs, settings, session, message =>
            {
                started = message == "ready";
                stop.Cancel();
            }, stop.Token);
            Assert.Fail("Expected cancellation.");
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            Assert.IsTrue(started);
        }
    }

    [TestCleanup]
    public void Cleanup()
    {
        Directory.Delete(_home, recursive: true);
    }
}
