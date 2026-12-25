using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Scripting;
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
public sealed class WorkflowTests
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
        App["ScriptConfig"] = JsonSerializer.SerializeToNode(new { File = "SingleTrader.csx", RunOnAutomatic = true, Args = new { } });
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
        string original = single["StockDataFile"]!.GetValue<string>();
        if (!File.Exists(original)) Assert.Inconclusive($"Missing real CSV: {original}");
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

    private JsonElement Execute(string file, string expected = "Completed")
    {
        App["ScriptConfig"]!["File"] = file;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        int code = Environment.ExitCode;
        try
        {
            Environment.ExitCode = 0;
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            var keys = new Queue<string>(["8", "0"]);
            new global::Program(engine, _home).Start(keys.Dequeue);
            var result = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(_home, "outputs/scripts/LastRun.json")));
            Assert.AreEqual(expected, result.GetProperty("Status").GetString(), result.GetProperty("Error").GetString());
            Assert.AreEqual(expected == "Completed" ? 0 : 1, Environment.ExitCode);
            return result.GetProperty("Result");
        }
        finally { Environment.ExitCode = code; }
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
        Execute("SingleTrader.csx", "Failed");
    }

    [TestMethod]
    public void SingleTraderAndOptimizationUseSameDataAndResults()
    {
        CopyRealData();
        var single = Execute("SingleTrader.csx")[0];
        Assert.AreEqual(512, single.GetProperty("Bars").GetInt32());
        var args = App["OptimizationConfig"]!["Args"]!;
        args["OptimizationFrom"] = 130;
        args["OptimizationTo"] = 130;
        var opt = Execute("SingleTraderOptimization.csx");
        Assert.AreEqual(1L, opt.GetProperty("Completed").GetInt64());
        string index = Path.Combine(_home, "outputs/optimization/Current/Results.jsonl");
        var row = JsonSerializer.Deserialize<JsonElement>(File.ReadLines(index).Single());
        Assert.AreEqual(single.GetProperty("NetProfit").GetDouble(), row.GetProperty("Metrics")[0].GetDouble());
        args["OptimizationTo"] = 131;
        App["ScriptConfig"]!["Args"]!["StartMode"] = "Continue";
        Assert.AreEqual(131L, Execute("SingleTraderOptimization.csx").GetProperty("First").GetInt64());
        Assert.AreEqual(2, File.ReadLines(index).Count());
    }

    [TestMethod]
    public void NewOptimizationRecordsSkippedAndCompletedRows()
    {
        CopyRealData();
        App["ScriptConfig"]!["Args"]!["StartMode"] = "New";
        var result = Execute("SingleTraderOptimization.csx");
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
        var first = Execute("CompareModes.csx");
        Assert.AreEqual(2, first.GetArrayLength());
        Assert.AreNotEqual(first[0].GetProperty("ClosedTrades").GetInt32(), first[1].GetProperty("ClosedTrades").GetInt32());
        App["RunMode"] = "Interactive";
        var normal = Execute("SingleTrader.csx");
        Assert.AreEqual(first[0].GetProperty("NetProfit").GetDouble(), normal[0].GetProperty("NetProfit").GetDouble());
    }

    [TestMethod]
    public async Task ArchiveScriptAndReportExportUseRealStb()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        App["ScriptConfig"]!["ArchiveFile"] = "ArchiveSummary.csx";
        Execute("SingleTrader.csx");
        string root = Path.Combine(_home, "inputs", "binaries");
        string path = Path.Combine(root, "SingleTrader.stb");
        var script = ArchiveScript.ForViewer(_home);
        Assert.IsTrue(script.Enabled);
        var summary = await script.ExecuteAsync(path, CancellationToken.None);
        StringAssert.Contains(summary, "512 bar");
        App["ScriptConfig"]!["Args"] = new JsonObject { ["Path"] = "SingleTrader.stb", ["Action"] = "WriteReports" };
        Execute("Archive.csx");
        Assert.IsTrue(File.Exists(Path.Combine(_home, "outputs/logs/replay/Run_SingleTrader/SingleTraderMetrics.csv")));
    }

    [TestMethod]
    public void AutomaticJobsMustNotConflict()
    {
        App["OptimizationConfig"]!["Args"]!["RunOnAutomatic"] = true;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidDataException>(() => AppConfigLoader.Load(ConfigPath));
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
        new global::Program(engine, _home).Start(keys.Dequeue);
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
