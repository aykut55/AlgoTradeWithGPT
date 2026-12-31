using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class PositionAnalysisTests
{
    [TestMethod]
    public void LossEpisodesIncludeRelapseAndUnrecoveredLoss()
    {
        var tracker = new LossTracker();
        var episodes = new List<(int, int, int?, double, int)>();
        void Add(int a, int b, int? c, double d, int e) => episodes.Add((a, b, c, d, e));
        double[] series = [-1, -2, 0, 1, -3];
        for (int i = 0; i < series.Length; i++) tracker.Observe(i, series[i], Add);
        tracker.Finish(null, Add);
        Assert.AreEqual(3, tracker.Count);
        Assert.AreEqual(2, tracker.Longest);
        Assert.AreEqual((0, 2, (int?)2, -2d, 1), episodes[0]);
        Assert.AreEqual((4, 1, (int?)null, -3d, 4), episodes[1]);
    }

    [TestMethod]
    public void ConfirmationWindowUsesElapsedTimeAndIncludesDeadline()
    {
        var start = new DateTime(2026, 12, 29, 10, 0, 0);
        var next = ExecutionMode.NextBarOpen;
        Assert.AreEqual(WindowPoint.Inside, ConfirmationWindow.Check(0, 0, 500, start, start.AddDays(2), 5, next));
        Assert.AreEqual(WindowPoint.Last, ConfirmationWindow.Check(12, 0, 12, start, start.AddMinutes(55), 5, next));
        Assert.AreEqual(WindowPoint.Last, ConfirmationWindow.Check(1, 10, 2, start, start.AddMinutes(5), 5, next));
        Assert.AreEqual(WindowPoint.Expired, ConfirmationWindow.Check(12, 10, 1, start, start, 15, next));
        Assert.AreEqual(WindowPoint.Expired, ConfirmationWindow.Check(12, 20, 2, start, start.AddHours(1), 5, next));
        Assert.AreEqual(WindowPoint.Last, ConfirmationWindow.Check(0, 20, 4, start, start.AddMinutes(20), 5,
            ExecutionMode.CurrentBarClose));
    }

    [TestMethod]
    public void MinuteDeadlineAllowsHitButRejectsLateClose()
    {
        var settings = new AnalysisSettings { Logs = [], MaxWaitBars = 1, MaxWaitMinutes = 10 };
        var trade = JsonSerializer.Deserialize<TradeRecord>(
            """{"EntryTime":"2026-12-29T10:00:00","EntryPrice":100,"UnitCount":1,"ContractMultiplier":10}""")!;
        var bars = Enumerable.Range(0, 4).Select(i => new AlgoTrade.Core.StockData
            { DateTime = trade.EntryTime.AddMinutes(i * 5), Open = 98 }).ToArray();
        var entry = new VirtualEntry(settings, new TradeParams(), 5);
        entry.Observe(0, bars, trade, 0);
        Assert.AreEqual("Waiting", entry.State);
        entry.Observe(1, bars, trade, -2);
        Assert.AreEqual("Pending", entry.State);
        entry.Observe(2, bars, trade, 0);
        Assert.AreEqual("Filled", entry.State);
        var late = new VirtualEntry(settings, new TradeParams(), 5);
        late.Observe(0, bars, trade, 0);
        late.Observe(2, bars, trade, -2);
        Assert.AreEqual("Timeout", late.State);
        Assert.IsNull(late.Hit);
        var unlimited = new VirtualEntry(settings with { MaxWaitBars = 0, MaxWaitMinutes = 0 }, new TradeParams(), 5);
        for (int i = 0; i < bars.Length; i++) unlimited.Observe(i, bars, trade, 0);
        Assert.AreEqual("Waiting", unlimited.State);
        unlimited.End(false);
        Assert.AreEqual("SourceExit", unlimited.State);
    }

    [TestMethod]
    public void ConfirmationUsesNextOpenAndHonorsExpiry()
    {
        var settings = new AnalysisSettings { Logs = [], MaxWaitBars = 1,
            LossConfirmationThreshold = new("All", [new("Percent", 2), new("Amount", 20)]) };
        Assert.AreEqual("", settings.Evaluate(-2, 100, 5));
        Assert.AreEqual("LossConfirmationThreshold", settings.Evaluate(-2, 100, 10));
        Assert.AreEqual("ProfitConfirmationThreshold", settings.Evaluate(1, 100, 10));
        var trade = JsonSerializer.Deserialize<TradeRecord>("""{"EntryPrice":100,"UnitCount":1,"ContractMultiplier":10}""")!;
        var bars = new AlgoTrade.Core.StockData[] { new() { Open = 100 }, new() { Open = 95 } };
        var entry = new VirtualEntry(settings, new TradeParams(), 5);
        entry.Observe(0, bars, trade, -2);
        Assert.IsNull(entry.Price);
        entry.Observe(1, bars, trade, 0);
        Assert.AreEqual(95d, entry.Price);
        var timeout = new VirtualEntry(settings, new TradeParams(), 5);
        timeout.Observe(0, bars, trade, -1);
        Assert.AreEqual("Timeout", timeout.State);
        var pending = new VirtualEntry(settings, new TradeParams(), 5);
        pending.Observe(0, bars, trade, 1);
        pending.End(false);
        Assert.AreEqual("SourceExit", pending.State);
        Assert.IsNull(pending.Fill);
    }
}
