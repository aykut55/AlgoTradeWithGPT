extern alias report;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Reports;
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
    private void PreparePortfolio(int count = 1, int limit = 0, double capital = 1000000, double stop = 0,
        bool multiple = false, string sizing = "Fixed")
    {
        string source = RegressionFile("VIP-X030-T.csv");
        App["DataDirectories"]!["CsvFilesDir"] = Path.GetDirectoryName(source)!;
        var read = App["ReadData"]!;
        read["ReadMode"] = "SingleData";
        read["ReadSingleData"]!["SingleData"]!["StockDataFile"] = source;
        read["DefaultFilter"]!["FilterMode"] = "All";
        var accounts = new JsonArray();
        for (int i = 0; i < count; i++)
        {
            var item = new JsonObject
            {
                ["Key"] = "vip" + i, ["File"] = Path.GetFileName(source),
                ["SizeMode"] = sizing, ["AllocationPercent"] = 100
            };
            if (multiple) item["MultipleTraderId"] = 0;
            else item["Strategy"] = "SimpleStrategy";
            accounts.Add(item);
        }
        App["PortfolioTraderConfig"]!["Args"] = new JsonObject
        {
            ["Accounts"] = accounts, ["InitialCapital"] = capital, ["MaxOpenPositions"] = limit,
            ["MaxDrawdownPercent"] = stop
        };
        File.WriteAllText(ConfigPath, _config.ToJsonString());
    }

    [TestMethod]
    [DataRow(false, "NextBarOpen")]
    [DataRow(false, "CurrentBarClose")]
    [DataRow(true, "NextBarOpen")]
    public void PortfolioFixedMatchesStandalone(bool group, string mode)
    {
        PreparePortfolio(multiple: group);
        App["TradeParamsConfig"]!["Args"]!["ExecutionMode"] = mode;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        SingleTrader account;
        if (group) account = engine.ConfigureMultipleTrader().MainTrader;
        else
        {
            engine.ConfigureSingleTraders(1);
            account = engine.TraderManager.GetSingleTrader(0);
        }
        engine.Init();
        try { engine.Run(); }
        finally { engine.Terminate(); }
        using var portfolio = new PortfolioTrader(_home);
        var trades = new List<(int, int, double, double, double)>();
        portfolio.Closed += (_, _, _, t) => trades.Add((t.EntryBarIndex, t.ExitBarIndex, t.EntryPrice, t.ExitPrice, t.NetProfit));
        var result = portfolio.Run(_ => { }, default);
        Assert.IsTrue(trades.Count > 0);
        CollectionAssert.AreEqual(account.TradeHistory.Select(t =>
            (t.EntryBarIndex, t.ExitBarIndex, t.EntryPrice, t.ExitPrice, t.NetProfit)).ToArray(), trades);
        Assert.AreEqual(account.Metrics.TotalCommission, result.Commission, 0.00001);
        Assert.AreEqual(account.TradeHistory.ClosedNetProfit + (account.Position.IsOpen ?
            account.Position.UnrealizedProfit - account.Position.EntryCommission : 0),
            result.Final.Equity - result.Settings.InitialCapital, 0.00001);
    }

    [TestMethod]
    [DataRow(1, "Fixed")]
    [DataRow(0, "Allocation")]
    public void PortfolioUsesSharedBudgetAndPriority(int limit, string sizing)
    {
        PreparePortfolio(2, limit, sizing: sizing);
        using var portfolio = new PortfolioTrader(_home);
        DateTime last = default;
        portfolio.Point += p =>
        {
            Assert.IsTrue(last < p.Time);
            last = p.Time;
            Assert.IsTrue(p.OpenPositions <= 1);
            Assert.AreEqual(p.Equity, 1000000 + p.Realized + p.Unrealized, 0.000001);
        };
        var result = portfolio.Run(_ => { }, default);
        Assert.IsTrue(result.Accounts[0].Closed > 0);
        Assert.IsTrue(result.Accounts[1].Blocked > 0);
        Assert.AreEqual(0, result.Accounts[1].Closed);
        portfolio.Reset();
        Assert.AreEqual(default, portfolio.Current);
        last = default;
        Assert.AreEqual(result.Final, portfolio.Run(_ => { }, default).Final);
    }

    [TestMethod]
    public void PortfolioRejectsAmbiguousInputs()
    {
        PreparePortfolio(2);
        var second = App["PortfolioTraderConfig"]!["Args"]!["Accounts"]![1]!;
        using var trader = new PortfolioTrader(_home);
        second["Key"] = "VIP0";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidDataException>(() => trader.Init());
        second["Key"] = "vip1";
        second["MultipleTraderId"] = 0;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidDataException>(() => trader.Init());
        second.AsObject().Remove("MultipleTraderId");
        second["AllocationPercent"] = 101;
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        Assert.ThrowsExactly<InvalidDataException>(() => trader.Init());
        PreparePortfolio();
        Assert.IsTrue(trader.Run(_ => { }, default).Closed > 0);
    }

    [TestMethod]
    public void PortfolioRiskAndCancelledArchive()
    {
        PreparePortfolio(stop: 0.00001);
        using var portfolio = new PortfolioTrader(_home);
        var stopped = portfolio.Run(_ => { }, default);
        Assert.IsTrue(stopped.EntryHalted);
        Assert.IsTrue(stopped.Accounts.Single().Blocked > 0);
        PreparePortfolio(capital: 1);
        var result = portfolio.Run(_ => { }, default);
        Assert.AreEqual(0, result.Closed);
        Assert.AreEqual(1.0, result.Final.Equity);
        using var cancel = new CancellationTokenSource();
        Assert.ThrowsExactly<OperationCanceledException>(() => PortfolioArchive.Run(_home, _ => cancel.Cancel(), cancel.Token));
        Assert.AreEqual(0, Directory.GetDirectories(PortfolioArchive.Root(_home)).Length);
    }

    [TestMethod]
    public void PortfolioLongBarUsesCloseOnlyWhenComplete()
    {
        PreparePortfolio(2);
        var folder = Directory.CreateDirectory(Path.Combine(_home, "series")).FullName;
        string file = RegressionFile("VIP-X030-T.csv");
        File.Copy(file, Path.Combine(folder, "VIP-X030-T.csv"));
        App["DataDirectories"]!["CsvFilesDir"] = folder;
        var accounts = App["PortfolioTraderConfig"]!["Args"]!["Accounts"]!;
        Directory.CreateDirectory(Path.Combine(folder, "05"));
        accounts[0]!["File"] = "05/VIP-X030-T.csv";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var lines = File.ReadAllLines(file);
        var time = new DateTime(2013, 7, 12, 7, 0, 0);
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("# GrafikPeriyot")) lines[i] = "# GrafikPeriyot    : 5";
            if (!lines[i].StartsWith('#') && lines[i].Length > 0)
            {
                var fields = lines[i].Split(';');
                var stamp = time.AddMinutes(5 * int.Parse(fields[0]));
                fields[1] = stamp.ToString("yyyy.MM.dd");
                fields[2] = stamp.ToString("HH:mm:ss");
                lines[i] = string.Join(';', fields);
            }
        }
        using var portfolio = new PortfolioTrader(_home);
        var points = new List<PortfolioPoint>();
        portfolio.Point += points.Add;
        List<PortfolioPoint> Scenario()
        {
            File.WriteAllLines(Path.Combine(folder, "05/VIP-X030-T.csv"), lines);
            points.Clear();
            portfolio.Run(_ => { }, default);
            return [.. points];
        }
        var before = Scenario();
        int row = Array.FindIndex(lines, x => x.StartsWith("103;"));
        var changed = lines[row].Split(';');
        changed[4] = changed[6] = "1200";
        lines[row] = string.Join(';', changed);
        var after = Scenario();
        DateTime close = time.AddMinutes(104 * 5);
        Assert.AreEqual(4, before.Count(p => p.Time > close.AddMinutes(-5) && p.Time < close));
        CollectionAssert.AreEqual(before.Where(p => p.Time < close).ToArray(), after.Where(p => p.Time < close).ToArray());
        Assert.AreNotEqual(before.First(p => p.Time == close).Equity, after.First(p => p.Time == close).Equity);
    }

    [TestMethod]
    public async Task PortfolioMenuScriptAndViewer()
    {
        PreparePortfolio();
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var keys = new Queue<string>(["18", "0"]);
        new global::Program(engine, _home).Start(keys.Dequeue);
        string menu = Directory.GetDirectories(PortfolioArchive.Root(_home)).Single();
        string script = Execute("13_RunPortfolioTrader.csx").GetString()!;
        foreach (var file in new[] { "Equity.csv", "Trades.csv" })
            CollectionAssert.AreEqual(File.ReadAllBytes(Path.Combine(menu, file)), File.ReadAllBytes(Path.Combine(script, file)));

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        await using var server = builder.Build();
        report::AlgoTrade.ReportViewer.Viewer.Map(server, _home);
        await server.StartAsync();
        using var http = new HttpClient { BaseAddress = new Uri(server.Urls.Single()) };
        var runs = await http.GetFromJsonAsync<string[]>("/portfolio/runs");
        Assert.AreEqual(2, runs!.Length);
        Assert.AreEqual(Path.GetFileName(script), runs[0]);
        foreach (var url in new[] { "/portfolio", "/portfolio.js", "/portfolio/" + runs[1] + "/Report.txt",
            "/portfolio/" + runs[0] + "/Trades.csv", "/portfolio/" + runs[1] + "/Summary.json" })
            Assert.IsTrue((await http.GetStringAsync(url)).Length > 100);
        using var denied = await http.GetAsync("/portfolio/" + runs[0] + "/AppConfig.json");
        Assert.AreEqual(System.Net.HttpStatusCode.NotFound, denied.StatusCode);
        await server.StopAsync();
    }
}
