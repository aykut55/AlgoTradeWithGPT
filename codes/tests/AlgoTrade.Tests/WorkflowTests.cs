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
        App["SingleTraderProgressEveryPercent"] = 5;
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
    public void StoppedScriptDoesNotCommitPartialCandidate()
    {
        CopyRealData();
        const string file = "03_RunSingleTraderOptWithProgressAsync.csx";
        string path = Path.Combine(Runs, file);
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
    public void DetailedSingleTraderMatchesShortScriptAndCanBeEdited()
    {
        CopyRealData();
        var normal = Execute("SingleTrader.csx")[0];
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
        Assert.AreEqual(normal.GetProperty("ClosedTrades").GetInt32(), Execute("SingleTrader.csx")[0].GetProperty("ClosedTrades").GetInt32());
    }

    [TestMethod]
    public void AutoArchivesIncompatibleRunAndResumesOnlyMatchingRun()
    {
        CopyRealData();
        var filter = App["ReadData"]!["DefaultFilter"]!;
        filter["FilterMode"] = "LastPercent";
        filter["P1"] = 30;
        filter["P2"] = 30;
        const string normal = "SingleTraderOptimization.csx";
        const string detailed = "03_RunSingleTraderOptWithProgressAsync.csx";
        string root = Path.Combine(_home, "outputs/optimization");
        string index = Path.Combine(root, "Current/Results.jsonl");
        string state = Path.Combine(_home, "inputs/optimization/OptimizationState.json");
        Execute(normal);

        void VerifyFreshStart(string file)
        {
            var saved = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(state));
            string id = saved.GetProperty("RunId").GetString()!;
            byte[] rows = File.ReadAllBytes(index);
            var result = Execute(file);
            Assert.AreEqual(1L, result.GetProperty("First").GetInt64());
            StringAssert.StartsWith(result.GetProperty("Decision").GetString()!, "Auto → New");
            CollectionAssert.AreEqual(rows, File.ReadAllBytes(Path.Combine(root, "Archive", id, "Results.jsonl")));
            Assert.AreEqual(4, File.ReadLines(index).Count());
        }

        filter["FilterMode"] = "All";
        App["OptimizationConfig"]!["Args"]!["OptimizationTo"] = 4;
        VerifyFreshStart(normal);
        VerifyFreshStart(detailed);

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
        Execute("SingleTraderOptimization.csx");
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
        var choices = new Queue<string>(["8", "Examples", "2", "", "0"]);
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
        Assert.AreEqual("SingleTrader.csx", engine.Settings.ScriptConfig.File);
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
        Assert.IsTrue(Directory.EnumerateFiles(Path.Combine(_home, "outputs/logs"), "SingleTraderMetrics.csv", SearchOption.AllDirectories).Any());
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
    public void LoadedSingleTraderReportsConfiguredIntervalsAndFinalBar()
    {
        CopyRealData();
        App["RunMode"] = "Interactive";
        App["SingleTraderProgressEveryPercent"] = 30;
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
