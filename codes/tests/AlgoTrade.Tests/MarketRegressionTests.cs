extern alias report;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Queries;
using AlgoTrade.Core.Trading.Scanning;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    public TestContext TestContext { get; set; } = null!;
    private static string RegressionFile(string file) => Path.Combine(AppContext.BaseDirectory, "Regression", file);

    [TestMethod, TestCategory("RealDataRegression")]
    public void ViopMarketRegression() => MarketRegression("VIP", "VIP-X030-T", "01", "AD1A40307ED8C85CE593C33B061140A79161E01E66E2BEAB2F70F99EDD064C0B");

    [TestMethod, TestCategory("RealDataRegression")]
    public void BistMarketRegression() => MarketRegression("IMKBH", "THYAO", "05", "C14D65448258A3CA1A7E0F0B1047C311EADD4AFB43AE414D6B203057D51A6DE1");

    private void MarketRegression(string market, string symbol, string period, string hash)
    {
        string source = RegressionFile(symbol + ".csv");
        Assert.AreEqual(hash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))), "Sabit CSV değişti.");
        string csv = Path.Combine(_home, "csv");
        string file = Path.Combine(Directory.CreateDirectory(Path.Combine(csv, market, period)).FullName, symbol + ".csv");
        File.Copy(source, file);
        App["DataDirectories"]!["CsvFilesDir"] = csv;
        var read = App["ReadData"]!;
        read["ReadMode"] = "SingleData";
        read["DefaultFilter"]!["FilterMode"] = "All";
        read["ReadSingleData"]!["SingleData"]!["StockDataFile"] = file;
        App["QueryConfig"]!["Id"] = "SimpleQuery";
        App["QueryConfig"]!["Version"] = "v1";
        App["QueryConfig"]!["Args"] = new JsonObject();
        foreach (string key in new[] { "MultipleTraderConfig", "ConfirmedTraderConfig" })
        {
            App[key]!["Id"] = 0;
            App[key]!["Args"] = new JsonObject();
        }
        App["OptimizationConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            OptimizationFrom = 1, OptimizationTo = 1, RunOnAutomatic = false, ParallelEnabled = false,
            StrategyParameters = new { FastEmaPeriod = new { Values = new[] { 20 } }, SlowEmaPeriod = new { Values = new[] { 50 } } },
            TradeParams = new { }, FixedStrategyParameters = new { }, FixedTradeParams = new { }
        });
        var thresholds = new Dictionary<string, object>();
        foreach (string side in new[] { "Buy", "Sell" })
        {
            thresholds[side + ".Trigger"] = new { Values = new[] { "Both" } };
            thresholds[side + ".ProfitConfirmationThreshold"] = new { Values = new[] { 0.75 } };
            thresholds[side + ".LossConfirmationThreshold"] = new { Values = new[] { 0.75 } };
            thresholds[side + ".MaxWaitBars"] = new { Values = new[] { 0 } };
        }
        foreach (string key in new[] { "ConfirmedOptimizationConfig", "ConfirmedMultipleOptimizationConfig" })
            App[key]!["Args"] = JsonSerializer.SerializeToNode(new
            {
                Side = "Both", OptimizationFrom = 1, OptimizationTo = 1, ParallelEnabled = false,
                RunOnAutomatic = false, StrategyParameters = thresholds
            });
        App["StrategyScannerConfig"]!["Id"] = 0;
        App["StrategyScannerConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Market = market, Symbols = new[] { symbol }, TimeFrames = new[] { period },
            Strategies = new[] { new { Key = "ema", Id = "SimpleStrategy", Version = "v1", Enabled = true,
                Args = new { FastEmaPeriod = 20, SlowEmaPeriod = 50 } } }
        });
        App["QueryScannerConfig"]!["Id"] = 0;
        App["QueryScannerConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Markets = new[] { market }, Symbols = new[] { symbol }, TimeFrames = new[] { period }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var actual = MarketTrace();
        string report = Path.Combine(TestContext.TestRunResultsDirectory!, symbol + ".actual.tsv");
        Directory.CreateDirectory(Path.GetDirectoryName(report)!);
        File.WriteAllText(report, string.Join("\r\n", actual) + "\r\n");
        if (Environment.GetEnvironmentVariable("ALGOTRADE_REGRESSION_RESULTS") is { Length: > 0 } results)
        {
            string run = Path.Combine(results, "Bars-" + Path.GetFileName(TestContext.TestRunDirectory!));
            Directory.CreateDirectory(run);
            File.Copy(report, Path.Combine(run, Path.GetFileName(report)), true);
        }
        else
        {
            TestContext.AddResultFile(report);
        }
        string baseline = RegressionFile(symbol + ".tsv");
        Assert.IsTrue(File.Exists(baseline), $"Beklenen sonuç dosyası eksik: {baseline}");
        CompareTrace(symbol, File.ReadAllLines(baseline), actual);
    }

    [TestMethod, TestCategory("RealDataRegression")]
    public void RegressionReportsFirstChangedBar()
    {
        string[] expected = ["Bar\tTime\tQuery", "41\t09:30\tBuy", "42\t09:31\tNone"];
        string[] actual = [expected[0], "41\t09:30\tSell", "42\t09:31\tBuy"];
        var mismatch = Assert.ThrowsExactly<AssertFailedException>(() => CompareTrace("TEST", expected, actual));
        StringAssert.Contains(mismatch.Message, "41 · 09:30 · Query · beklenen Buy · alınan Sell");
    }

    private static void CompareTrace(string symbol, string[] expected, string[] actual)
    {
        for (int i = 0; i < Math.Min(expected.Length, actual.Length); i++)
        {
            if (expected[i] == actual[i]) continue;
            string[] left = expected[i].Split('\t'), right = actual[i].Split('\t');
            int field = 0;
            while (field < left.Length && field < right.Length && left[field] == right[field]) field++;
            string name = i > 0 && int.TryParse(left[0], out _) ? expected[0].Split('\t').ElementAtOrDefault(field) ?? "?" : $"#{field}";
            Assert.Fail($"{symbol} · ilk fark · {left[0]} · {left.ElementAtOrDefault(1)} · {name} · beklenen {left.ElementAtOrDefault(field)} · alınan {right.ElementAtOrDefault(field)}");
        }
        Assert.AreEqual(expected.Length, actual.Length, $"{symbol} · kayıt sayısı");
    }

    private string[] MarketTrace()
    {
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        Assert.AreEqual(1024, engine.Bars.Count);
        var single = engine.ConfigureQuery(TraderRunMode.StrategyAndQuery);
        var queries = new string[engine.Bars.Count];
        engine.Init();
        try
        {
            for (int i = 0; i < queries.Length; i++)
            {
                single.RunOneStep(i);
                var q = single.CurrentQuery.Result;
                queries[i] = q.Ready ? q.Direction.ToString() : "Warmup";
            }
        }
        finally { engine.Terminate(); }
        var summary = single.QuerySummaries.Single();
        var rules = AppConfigLoader.LoadConfirmedTrader(ConfigPath);
        var pair = new ConfirmedTrader(engine, rules);
        pair.Run(Path.Combine(_home, "confirmed"), default);
        var group = new ConfirmedMultipleTrader(engine, rules);
        group.Run(Path.Combine(_home, "group"), default);
        var accounts = new Dictionary<string, SingleTrader>
        {
            ["Single"] = single, ["Confirmed"] = pair.Actual,
            ["Multiple"] = group.Virtual, ["ConfirmedMultiple"] = group.Actual
        };
        static string Number(double value) => value.ToString("F8", CultureInfo.InvariantCulture);
        static string Bar(SingleTrader trader, int i)
        {
            var l = trader.Lists;
            return $"{l.OrderCommandList[i]}/{l.EffectiveCommandList[i]}/{l.AppliedCommandList[i]}/{l.PositionsList[i]}/{Number(l.NetReturnAmountList[i])}";
        }
        var trace = new List<string> { "Bar\tTime\tQuery\tSingle\tConfirmed\tMultiple\tConfirmedMultiple" };
        for (int i = 0; i < queries.Length; i++)
        {
            string time = engine.Bars[i].DateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            trace.Add($"{i}\t{time}\t{queries[i]}\t" + string.Join('\t', accounts.Values.Select(t => Bar(t, i))));
        }
        foreach (var (key, trader) in accounts)
        {
            var metrics = trader.Metrics;
            trace.Add($"Summary\t{key}\t{trader.TradeHistory.Count}\t{Number(metrics.NetProfit)}\t{Number(metrics.TotalCommission)}\t{Number(metrics.MaximumDrawdownPercent)}");
            foreach (var trade in trader.TradeHistory)
                trace.Add($"Trade\t{key}\t{trade.Direction}\t{trade.EntryBarIndex}\t{Number(trade.EntryPrice)}\t{trade.ExitBarIndex}\t{Number(trade.ExitPrice)}");
        }
        trace.Add($"Query\t{summary.ReadyBars}\t{summary.Matches}\t{summary.FirstMatch?.Index}\t{summary.LastMatch?.Index}");
        var scan = StrategyScanner.Run(_home, "New", _ => { }, default);
        var row = ScannerResults.Rows(_home, scan.Id).Single();
        Assert.AreEqual("OK", row.Status, row.Message);
        Assert.AreEqual(single.Metrics.NetProfit, row.Metrics!.Net, 1e-8);
        Assert.AreEqual(single.TradeHistory.Count, row.Metrics.Trades);
        var queryScan = QueryScanner.Run(_home, "New", _ => { }, default);
        var result = QueryScannerResults.Snapshot(_home, queryScan.Id, 0).Rows.Single();
        Assert.AreEqual("OK", result.Status, result.Message);
        Assert.AreEqual(summary.Matches, result.Summary!.Matches);
        Assert.AreEqual(summary.LastMatch?.Index, result.Summary.LastMatch?.Index);
        CheckCandidate(engine, single, false, false);
        CheckCandidate(engine, pair.Actual, true, false);
        CheckCandidate(engine, group.Actual, false, true);
        return trace.ToArray();
    }

    private void CheckCandidate(AlgoTrader engine, SingleTrader expected, bool confirmed, bool multiple)
    {
        var opt = engine.RunOptimization(_home, _ => { }, _ => { }, startMode: "New",
            confirmed: confirmed, confirmedMultiple: multiple);
        Assert.AreEqual(1L, opt.Completed);
        Assert.AreEqual(0L, opt.Errors);
        report::AlgoTrade.ReportViewer.OptimizationViewer viewer = multiple
            ? new report::AlgoTrade.ReportViewer.ConfirmedMultipleOptimizationViewer(_home)
            : confirmed ? new report::AlgoTrade.ReportViewer.ConfirmedOptimizationViewer(_home)
            : new report::AlgoTrade.ReportViewer.OptimizationViewer(_home);
        var snapshot = JsonSerializer.SerializeToElement(viewer.Read("Current", 0, 0));
        var fields = snapshot.GetProperty("selected").Deserialize<string[]>()!;
        var values = snapshot.GetProperty("rows")[0].GetProperty("values");
        Assert.AreEqual(expected.Metrics.NetProfit, values[Array.IndexOf(fields, "NetProfit")].GetDouble(), 1e-8);
        Assert.AreEqual(expected.TradeHistory.Count, values[Array.IndexOf(fields, "ClosedTrades")].GetInt32());
    }
}
