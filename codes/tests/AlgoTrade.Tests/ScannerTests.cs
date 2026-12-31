using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Scanning;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    private JsonNode PrepareScan()
    {
        CopyRealData();
        string source = App["ReadData"]!["ReadSingleData"]!["SingleData"]!["StockDataFile"]!.GetValue<string>();
        string csv = Path.Combine(_home, "csv");
        string folder = Directory.CreateDirectory(Path.Combine(csv, "VIP", "01")).FullName;
        File.Copy(source, Path.Combine(folder, Path.GetFileName(source)));
        App["DataDirectories"]!["CsvFilesDir"] = csv;
        var args = JsonSerializer.SerializeToNode(new
        {
            Market = "VIP", Mode = "Independent", CurveSamples = 17,
            Symbols = new { AutoDiscover = false, List = new[] { Path.GetFileNameWithoutExtension(source) } },
            TimeFrames = new { AutoDiscover = false, List = new[] { "1", "01" } },
            Strategies = new[]
            {
                new { Key = "ema", Id = "SimpleStrategy", Version = "v1", Enabled = true, Args = new { FastEmaPeriod = 20, SlowEmaPeriod = 50 } },
                new { Key = "fast", Id = "SimpleStrategy", Version = "v1", Enabled = true, Args = new { FastEmaPeriod = 10, SlowEmaPeriod = 30 } }
            }
        })!;
        // Tek piyasa senaryosu kullanıcının etkin çoklu piyasa listesini devralmasın.
        App["StrategyScannerConfig"]!["Id"] = 0;
        App["StrategyScannerConfig"]!["Args"] = args;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        return args;
    }

    [TestMethod]
    public void ScannerMarketOverridesInheritUnspecifiedAxesAndKeepAccountsSeparate()
    {
        string csv = Path.Combine(_home, "csv");
        void Add(string market, string period, string name)
        {
            var dir = Directory.CreateDirectory(Path.Combine(csv, market, period));
            File.WriteAllText(Path.Combine(dir.FullName, name + ".csv"), "");
        }
        Add("IMKBH", "60", "THYAO");
        Add("IMKBH", "60", "GARAN");
        Add("IMKBH", "60", "ASELS");
        Add("IMKBH", "05", "THYAO");
        Add("IMKBX", "60", "THYAO");
        Add("VIP", "60", "VIP-X030-T");
        Add("VIP", "60", "VIP-THYAO");
        Add("VIP", "05", "VIP-THYAO");
        Add("FX", "60", "EURUSD");
        Add("DFN", "60", "GER30");
        Add("KIYM", "60", "GLD");
        Add("CRP", "60", "BTCUSDT_BNC");
        Add("CRP", "_logs", "sembolIstatistikleri");
        App["DataDirectories"]!["CsvFilesDir"] = csv;
        App["StrategyScannerConfig"]!["Id"] = 1;
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var sample = new ScanPlan(_home);
        CollectionAssert.AreEqual(new[] { "BistHisse", "Viop" }, ScanMarkets.Selected(sample.Settings));
        CollectionAssert.AreEqual(new[] { "Viop" }, ScanMarkets.Selected(sample.Settings with
            { Markets = ["VIP", "ViopHisse", "Viop"] }));
        Assert.AreEqual(4, sample.Series.Length);
        Assert.IsTrue(sample.Series.All(s => s.Symbol != "ASELS" && s.Period == "60"));
        var selection = App["StrategyScannerConfig"]!["Args"]!;
        selection["Markets"] = JsonNode.Parse("""["All"]""");
        selection["TimeFrames"] = JsonNode.Parse("""["*"]""");
        selection["Overrides"] = JsonNode.Parse("""
            {"BistHisse":{"Symbols":["THYAO"]},"Viop":{"TimeFrames":["60"]}}
            """);
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var all = new ScanPlan(_home);
        Assert.AreEqual(9, all.Series.Length);
        Assert.AreEqual(2, all.Series.Count(x => x.Market == "BistHisse"));
        Assert.AreEqual(1, all.Series.Count(x => x.Market == "ViopHisse" && x.Period == "60"));
        foreach (var series in all.Series)
            Assert.AreEqual(series.Market, all.Account(0, series).AppSettings.MarketId);
        var index = all.Settings with { Markets = ["ViopEndex"] };
        Assert.AreEqual("VIP-X030-T", ScanMarkets.Discover(all.App, index).Single().Symbol);
        Add("IMKBH", "01", "THYAO");
        Add("VIP", "01", "VIP-X030-T");
        App["StrategyScannerConfig"]!["Id"] = 2;
        App["StrategyScannerConfig"]!["Args"] = new JsonObject();
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var filtered = new ScanPlan(_home);
        Assert.AreEqual(8, filtered.Series.Length);
        Assert.AreEqual("VIP-X030-T", filtered.Series.Single(s => s.Period == "01").Symbol);
        Assert.IsTrue(filtered.Series.Any(s => s.Market == "BistHisse" && s.Period == "05"));

        var explicitList = filtered.Settings with
        {
            Markets = ["BistHisse"],
            Symbols = new(false, ["THYAO", "GARAN", "MISSING"]),
            TimeFrames = new(false, ["01", "05", "60"]),
            ExcludeTimeFrames = ["1", "5"],
            Overrides = new() { ["BistHisse"] = new(ExcludeSymbols: ["garan", "missing"]) }
        };
        var only = ScanMarkets.Discover(filtered.App, explicitList).Single();
        Assert.AreEqual("THYAO", only.Symbol);
        Assert.AreEqual("60", only.Period);
        var invalid = all.Settings with { Markets = ["Typo"] };
        Assert.ThrowsExactly<InvalidDataException>(() => ScanMarkets.Discover(all.App, invalid));
    }

    [TestMethod]
    public void ScannerScriptMatchesSingleTraderAndReplaysSelectedAccount()
    {
        var args = PrepareScan();
        args["Strategies"]![1]!["Enabled"] = false;
        var result = Execute("09_RunStrategyScannerWithProgressAsync.csx");
        string id = result.GetProperty("Id").GetString()!;
        var row = ScannerResults.Rows(_home, id).Single();
        Assert.AreEqual("OK", row.Status, row.Message);
        Assert.AreEqual(17, ScannerResults.Curve(_home, id, row.Number).Length);
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        engine.ConfigureSingleTraders(1);
        var trader = engine.TraderManager.GetSingleTrader(0);
        try { engine.Reset(); engine.Init(); engine.Run(); }
        finally { engine.Terminate(); }
        Assert.AreEqual(trader.Metrics.NetProfit, row.Metrics!.Net);
        Assert.AreEqual(trader.Metrics.TotalReturnPercent, row.Metrics.ReturnPercent);
        Assert.AreEqual(trader.Metrics.MaximumDrawdownPercent, row.Metrics.Drawdown);
        Assert.AreEqual(trader.Metrics.TotalCommission, row.Metrics.Commission);
        Assert.AreEqual(trader.TradeHistory.Count, row.Metrics.Trades);
        string path = StrategyScanner.Replay(_home, id, 1, default);
        var saved = SingleTraderBinary.LoadBinary(Path.Combine(_home, "inputs/binaries", path));
        CollectionAssert.AreEqual(trader.Lists.AppliedCommandList.ToArray(), saved.Lists.AppliedCommandList.ToArray());
    }

    [TestMethod]
    public void ScannerKeepsCommittedRowsAndChecksPlanBeforeContinue()
    {
        var args = PrepareScan();
        using var stop = new CancellationTokenSource();
        var partial = StrategyScanner.Run(_home, "New", text =>
        {
            if (text.Contains("[1/2]")) stop.Cancel();
        }, stop.Token);
        Assert.AreEqual("Paused", partial.Status);
        Assert.AreEqual(1, partial.Done);
        string csv = Path.Combine(_home, "outputs/strategyScanner/Current/Results.csv");
        File.AppendAllText(csv, "partial");
        var completed = StrategyScanner.Run(_home, "Continue", _ => { }, default);
        Assert.AreEqual(partial.Id, completed.Id);
        Assert.AreEqual(2, completed.Done);
        Assert.AreEqual(3, File.ReadAllLines(csv).Length);
        Assert.IsFalse(File.ReadAllText(csv).Contains("partial"));
        var independent = ScannerResults.Rows(_home, completed.Id);
        args["Mode"] = "Both";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        Assert.ThrowsExactly<InvalidOperationException>(() => StrategyScanner.Run(_home, "Continue", _ => { }, default));
        var both = StrategyScanner.Run(_home, "Auto", _ => { }, default);
        var rows = ScannerResults.Rows(_home, both.Id);
        Assert.AreEqual(3, rows.Length);
        Assert.IsTrue(rows.All(r => r.Status == "OK"), rows[0].Message);
        CollectionAssert.AreEqual(independent, rows.Take(2).ToArray());
        Assert.AreEqual("Main", rows[2].Key);
        CollectionAssert.AreEqual(independent, ScannerResults.Rows(_home, completed.Id));
        args["Mode"] = "Consensus";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var main = StrategyScanner.Run(_home, "New", _ => { }, default);
        Assert.AreEqual(rows[2].Metrics, ScannerResults.Rows(_home, main.Id).Single().Metrics);
    }

    [TestMethod]
    [DataRow("NextBarOpen")]
    [DataRow("CurrentBarClose")]
    public void ScannerConsensusMatchesNormalGroupAndParallelRows(string execution)
    {
        var args = PrepareScan();
        App["TradeParamsConfig"]!["Args"]!["ExecutionMode"] = execution;
        args["Mode"] = "Both";
        args["Symbols"]!["List"]!.AsArray().Add("MISSING");
        args["ParallelEnabled"] = false;
        App["MultipleTraderConfig"]!["Id"] = 0;
        App["MultipleTraderConfig"]!["Args"] = new JsonObject();
        string path = Path.Combine(_home, "inputs/configs/appConfig/MultipleTraderConfig.json");
        var catalog = JsonNode.Parse(File.ReadAllText(path))!;
        var profile = catalog["MultipleTrader"]![0]!;
        var children = profile["Children"]!.AsArray();
        while (children.Count > 2) children.RemoveAt(children.Count - 1);
        for (int i = 0; i < 2; i++)
        {
            var spec = args["Strategies"]![i]!;
            children[i]!["Id"] = spec["Key"]!.DeepClone();
            children[i]!["StrategyConfig"]!["Args"] = spec["Args"]!.DeepClone();
            children[i]!["TradeParamsConfig"] = App["TradeParamsConfig"]!.DeepClone();
            children[i]!["TradeParamsConfig"]!.AsObject().Remove("File");
        }
        File.WriteAllText(path, catalog.ToJsonString());
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var normal = engine.ConfigureMultipleTrader();
        engine.Init();
        try { engine.Run(); }
        finally { engine.Terminate(); }
        var serial = StrategyScanner.Run(_home, "New", _ => { }, default);
        var rows = ScannerResults.Rows(_home, serial.Id);
        var selected = rows.Single(row => row.Key == "Main" && row.Status == "OK");
        Assert.AreEqual(normal.MainTrader.TradeHistory.Count, selected.Metrics!.Trades);
        Assert.AreEqual(normal.Metrics.NetProfit, selected.Metrics.Net);
        Assert.AreEqual(normal.Metrics.MaximumDrawdownPercent, selected.Metrics.Drawdown);
        Assert.AreEqual(normal.Metrics.TotalCommission, selected.Metrics.Commission);
        args["ParallelEnabled"] = true;
        args["ThreadCount"] = 2;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var parallel = StrategyScanner.Run(_home, "New", _ => { }, default);
        CollectionAssert.AreEqual(rows, ScannerResults.Rows(_home, parallel.Id));
    }

    [TestMethod]
    public void ScannerShowsLiveWorkersOnlyForTheRunningScan()
    {
        var folder = Directory.CreateDirectory(Path.Combine(_home, "outputs/strategyScanner/Current")).FullName;
        string id = Guid.NewGuid().ToString("N");
        var settings = AppConfigLoader.ReadScanner(ConfigPath);
        ScannerStore.Write(Path.Combine(folder, "Run.json"), new ScanRun(id, DateTime.UtcNow, "", settings,
            4, ["THYAO", "GARAN"], ["05"], JsonSerializer.SerializeToElement(new { })));
        var state = new ScanState(id, 0, "Running", 0, 0, 0, 0);
        ScannerStore.Write(Path.Combine(folder, "State.json"), state);
        using var live = new ScanActivityWriter(folder, id);
        live.Set(new(2, 3, 3, "BistHisse", "GARAN", "05", "ema", "Hazırlanıyor", DateTime.UtcNow));
        live.Set(new(1, 1, 1, "BistHisse", "THYAO", "05", "ema", "Hazırlanıyor", DateTime.UtcNow));
        live.Progress(1, "Hesaplanıyor");
        Assert.IsTrue(SpinWait.SpinUntil(() => ScannerResults.Activity(_home, id).Workers is
            [{ Slot: 1, Stage: "Hesaplanıyor" }, { Slot: 2 }], 5000));
        live.Clear(1);
        Assert.IsTrue(SpinWait.SpinUntil(() => ScannerResults.Activity(_home, id).Workers is [{ Slot: 2 }], 5000));
        ScannerStore.Write(Path.Combine(folder, "State.json"), state with { Status = "Paused" });
        Assert.AreEqual(0, ScannerResults.Activity(_home, id).Workers.Length);
    }

    [TestMethod]
    public void ScannerDiscoversAvailablePairsAndMarksMissingFiles()
    {
        var args = PrepareScan();
        args["TimeFrames"]!["List"]!.AsArray().Add("05");
        args["ParallelEnabled"] = true;
        args["ConsoleMode"] = "Compact";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var lines = new List<string>();
        var scan = StrategyScanner.Run(_home, "New", lines.Add, default);
        Assert.IsTrue(lines.Any(line => line.Contains("[1/4]") && line.Contains("VIP-X030-T")));
        Assert.IsTrue(lines.Any(line => line.Contains("100.00%") && line.Contains("RAM")));
        Assert.IsTrue(lines.Any(line => line.Contains("Skipped")));
        var rows = ScannerResults.Rows(_home, scan.Id);
        Assert.AreEqual(4, rows.Length);
        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, rows.Select(r => r.Number).ToArray());
        Assert.AreEqual(0, ScannerResults.Activity(_home, scan.Id).Workers.Length);
        Assert.AreEqual(2, rows.Count(r => r.Status == "Skipped" && r.Metrics == null));
        foreach (string axis in new[] { "Symbols", "TimeFrames" })
        {
            args[axis]!["List"] = new JsonArray();
            args[axis]!["AutoDiscover"] = true;
            File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
            var discovered = StrategyScanner.Run(_home, "New", _ => { }, default);
            CollectionAssert.AreEqual(rows.Take(2).ToArray(), ScannerResults.Rows(_home, discovered.Id));
        }
    }
}
