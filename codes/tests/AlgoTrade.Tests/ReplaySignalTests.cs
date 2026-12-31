using AlgoTrade.Core;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;
using static AlgoTrade.Core.Trading.Strategies.TradeSignals;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    private static SingleTrader ReplayAccount(ReplaySignalStrategy strategy, bool full = false)
    {
        var bars = Enumerable.Range(0, 5).Select(i => new StockData
        {
            DateTime = new DateTime(2026, 1, 5, 10, i, 0),
            Open = 100 + i, Close = 100 + i, High = 100 + i, Low = 100 + i
        }).ToList();
        var account = new SingleTrader(new ReportSettings(new()) { ExportSignals = true, FullSignals = full });
        account.SetData(new LoadedStockData(bars, new Dictionary<string, string>
        {
            ["GrafikSembol"] = "IMKBH'TEST", ["GrafikPeriyot"] = "1"
        }));
        var trade = new TradeParams { ExecutionMode = ExecutionMode.NextBarOpen };
        trade.TakeProfit.Enabled = trade.StopLoss.Enabled = false;
        account.SetTradeParams(trade);
        account.SetStrategy(strategy);
        return account;
    }

    private static void ExecuteReplay(SingleTrader account)
    {
        account.Init();
        for (int i = 0; i < 5; i++) account.Run(i, i == 0, i == 4);
        account.Terminate();
        Assert.IsTrue(account.AnalysisCompleted);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ReplayCsvRoundTripPreservesDecisionAndFillBars(bool full)
    {
        var input = new[] { Buy, None, None, Flat, None };
        var source = ReplayAccount(new ReplaySignalStrategy(input, ReplayMode.FinalSignals), full);
        input[0] = Sell;
        ExecuteReplay(source);
        var save = source.PrepareSignalExport(_home);
        source.Reset();
        save();
        string file = Path.Combine(_home, "Signals.csv");
        Assert.AreEqual(full ? 6 : 5, File.ReadAllLines(file).Length);
        var args = JsonSerializer.SerializeToElement(new
        {
            SignalFile = file, SignalMode = "FinalSignals", SignalColumn = "LastSignal",
            RecordMode = full ? "Full" : "Sparse"
        });
        string path = Path.Combine(_home, "inputs/scripts/strategies/ReplaySignalStrategy.csx");
        var strategy = (ReplaySignalStrategy)new StrategyManager().Load(path, args)();
        var account = ReplayAccount(strategy);
        account.TradeParams.ExitManagementMode = ManagementMode.Central;
        for (int n = 0; n < 2; n++)
        {
            ExecuteReplay(account);
            Assert.AreEqual(1, account.TradeHistory.Count);
            Assert.AreEqual(1, account.TradeHistory[0].EntryBarIndex);
            Assert.AreEqual(4, account.TradeHistory[0].ExitBarIndex);
            Assert.AreEqual(PositionType.Long, account.TradeHistory[0].Direction);
            Assert.AreEqual(Buy, account.Lists.AppliedCommandList[1]);
            Assert.AreEqual(Flat, account.Lists.AppliedCommandList[4]);
        }
    }

    [TestMethod]
    public void ReplaySignalArchiveUsesDecisionBarAndRejectsMismatches()
    {
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var source = ReplayAccount(new ReplaySignalStrategy([Buy, None, None, Flat, None], ReplayMode.FinalSignals));
        var path = Path.Combine(_home, "source.stb");
        ExecuteReplay(source);
        var archive = new SingleTraderBinary(source, AppConfigLoader.Load(ConfigPath).AppSettings);
        archive.SaveGroupAccount(path);
        var args = JsonSerializer.SerializeToElement(new
        {
            SignalFile = path, SignalMode = "FinalSignals", SignalColumn = "LastSignal"
        });
        var script = Path.Combine(_home, "inputs/scripts/strategies/ReplaySignalStrategy.csx");
        var trader = ReplayAccount((ReplaySignalStrategy)new StrategyManager().Load(script, args)());
        ExecuteReplay(trader);
        CollectionAssert.AreEqual(source.Lists.EffectiveCommandList.ToArray(), trader.Lists.EffectiveCommandList.ToArray());
        CollectionAssert.AreEqual(source.Lists.AppliedCommandList.ToArray(), trader.Lists.AppliedCommandList.ToArray());
        var bars = trader.Data.Bars.ToArray();
        TradeSignals[] Read(string column) => SignalReader.ReadArchive(path, bars, "TEST", "01", column, ReplayMode.FinalSignals);
        CollectionAssert.AreEqual(source.Lists.OrderCommandList.ToArray(), Read("StrategySignal"));
        Assert.ThrowsExactly<InvalidDataException>(() => Read("AppliedCommand"));
        Assert.ThrowsExactly<InvalidDataException>(() => Read("RawStrategySignal"));
        bars[0].Close++;
        Assert.ThrowsExactly<InvalidDataException>(() => Read("LastSignal"));
    }

    [TestMethod]
    public async Task ReplaySignalChartSeparatesDecisionsFromFills()
    {
        var trader = ReplayAccount(new ReplaySignalStrategy([Buy, None, None, Flat, None], ReplayMode.FinalSignals));
        ExecuteReplay(trader);
        var request = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        using var stream = new MemoryStream();
        request.Response.Body = stream;
        await AlgoTrade.LightweightCharts.ChartFrame.WriteAsync(request, trader.Data.Bars, 2, trader.Lists, true);
        using var reader = new BinaryReader(stream);
        stream.Position = 0;
        var positions = Enumerable.Range(0, 5).Select(_ => reader.ReadDouble()).ToArray();
        var decisions = Enumerable.Range(0, 5).Select(_ => reader.ReadDouble()).ToArray();
        CollectionAssert.AreEqual(new double[] { 0, 1, 1, 1, 0 }, positions);
        Assert.AreEqual(1.0, decisions[0]);
        Assert.AreEqual(0.0, decisions[3]);
    }

    [TestMethod]
    public void ReplayValidatesInputAndHonorsRawSignalPermissions()
    {
        var account = ReplayAccount(new ReplaySignalStrategy([Buy, None, None, None, Sell]));
        account.Signals.BuyEnabled = false;
        ExecuteReplay(account);
        Assert.AreEqual(0, account.TradeHistory.Count);
        account.Reset();
        account.Signals.BuyEnabled = true;
        ExecuteReplay(account);
        Assert.AreEqual(0, account.TradeHistory.Count);
        Assert.AreEqual(PositionType.Long, account.Position.Type);
        Assert.ThrowsExactly<InvalidDataException>(() => ReplayAccount(new ReplaySignalStrategy([Buy])).Init());
        Assert.ThrowsExactly<InvalidDataException>(() =>
            ReplayAccount(new ReplaySignalStrategy([Buy, (TradeSignals)99, None, None, None])).Init());
    }

    [TestMethod]
    public void ReplayRejectsAmbiguousRowsAndAppliedCommands()
    {
        var bars = ReplayAccount(new ReplaySignalStrategy()).Data.Bars;
        string path = Path.Combine(_home, "sample.csv");
        const string header = "Date;Time;Signal;Symbol;Period;AppliedCommand\r\n";
        const string row = "2026.01.05;10:01:00;AL;TEST;01;NONE\r\n";
        TradeSignals[] Read(string column = "Signal", string mode = "Sparse") =>
            SignalReader.Read(path, bars, "TEST", "01", column, mode);
        File.WriteAllText(path, header + row);
        Assert.AreEqual(Buy, Read()[1]);
        Assert.ThrowsExactly<InvalidDataException>(() => Read("AppliedCommand"));
        Assert.ThrowsExactly<InvalidDataException>(() => Read(mode: "Full"));
        foreach (string bad in new[] { row + row, row.Replace("TEST", "OTHER"), row.Replace(";01;", ";05;"),
            row.Replace("AL", "BAD"), row.Replace("10:01", "10:06"), row + row.Replace("10:01", "10:00") })
        {
            File.WriteAllText(path, header + bad);
            Assert.ThrowsExactly<InvalidDataException>(() => Read());
        }
    }

    [TestMethod]
    public void ReplayProfileUsesConfigDirectoryAndOptionalExport()
    {
        App["StrategyConfig"]!["Id"] = "ReplaySignalStrategy";
        App["ReportConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Enabled = true, SignalExport = new { Enabled = true, RecordMode = "Full" }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var settings = AppConfigLoader.Load(ConfigPath).AppSettings;
        Assert.IsTrue(settings.Reports.ExportSignals && settings.Reports.FullSignals);
        string template = settings.StrategyArgs.GetProperty("SignalFile").GetString()!;
        Assert.AreEqual(Path.Combine(_home, "inputs", "signals", "TEST_01.csv"),
            ReplaySignalStrategy.ResolveFile(template, "TEST", "01"));
    }
}
