using AlgoTrade.Core;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Analysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class ZigZagReportTests
{
    private static ZigZagChartData Chart(double[] prices)
    {
        var bars = prices.Select((value, i) => new StockData
        {
            Id = i, DateTime = new DateTime(2026, 1, 1).AddMinutes(i),
            Open = value, High = value, Low = value, Close = value, Volume = 100
        }).ToList();
        return new(new LoadedStockData(bars, new Dictionary<string, string>()),
            new ZigZagSettings([1, 5], true, true, true, true), [[], []]);
    }

    private static ZigZagChartData Example() =>
        Chart([100, 110, 105, 101, 104, 102, 109, 113, 108, 100]) with
        {
            Events = [[-1, 1, 2, 2, -4, 4, 8, 8, -10, -1], [-1, 2, 2, 2, -4, 6, 8, 9]]
        };

    [TestMethod]
    public void OverviewSeparatesOriginFromConfirmationAndExcludesFutureVotes()
    {
        var chart = Example();
        var early = ZigZagOverview.At(chart, 4);
        var dip = early.Turns.Single();
        Assert.IsFalse(dip.Peak);
        Assert.AreEqual(3, dip.Bar);
        Assert.AreEqual(101.0, dip.Price);
        Assert.AreEqual(104.0, early.Close);
        Assert.AreEqual(25 + 25.0 / 6 + 25, dip.Strength!.Value, 1e-10);
        var later = ZigZagOverview.At(chart, 6).Turns.Single();
        Assert.AreEqual(5.0, later.Profile);
        Assert.AreEqual(3, later.Bar);
        Assert.IsTrue(later.Strength > dip.Strength);
        Assert.AreEqual(0, ZigZagOverview.At(chart, 5).Turns.Count);
        var both = ZigZagOverview.At(chart, 2).Turns;
        Assert.AreEqual(2, both.Count(t => t.Peak && t.Bar == 1));
        Assert.AreEqual(1, both.Count(t => !t.Peak && t.Bar == 0));
    }

    [TestMethod]
    public void OverviewIgnoresUnconfirmedAndFutureData()
    {
        var chart = Example();
        var actual = ZigZagOverview.At(chart, 4);
        var prefix = Chart([100, 110, 105, 101, 104]) with { Events = [[-1, 1, 2, 2, -4, 4], [-1, 2, 2, 2]] };
        var expected = ZigZagOverview.At(prefix, 4);
        CollectionAssert.AreEqual(expected.Turns, actual.Turns);
        CollectionAssert.AreEqual(expected.Trends, actual.Trends);
        Assert.AreEqual(expected.Score, actual.Score);
        Assert.AreEqual(0, ZigZagOverview.At(chart, 0).Turns.Count);
        Assert.AreEqual(1, ZigZagOverview.At(chart, 9).Turns.Count);
    }

    [TestMethod]
    public void OutcomesStartAtConfirmationAndRequireFullWindow()
    {
        var result = ZigZagStatistics.Calculate(Example(), new() { ForwardBars = 2 }, 9);
        var row = result.Profiles[0];
        Assert.AreEqual(4, row.Count);
        Assert.AreEqual(3, row.Evaluated);
        // 110 → 101 dip için başarısız, 105 → 104 tepe ve 104 → 109 dip için başarılı.
        Assert.AreEqual(2, row.Successes);
        Assert.AreEqual(7.0 / 3, row.Distance!.Value, 1e-10);
        Assert.AreEqual(1.0, row.Delay);
        Assert.AreEqual(1300.0 / 113, row.Mfe90!.Value, 1e-10);
        Assert.AreEqual(6, result.StrengthGroups.Sum(r => r.Count));
        Assert.AreEqual(1, result.Profiles[1].Successes);
    }

    [TestMethod]
    public void EarlyAlertsUseOnlyStrictlyEarlierConfirmationsAndIgnoreQuality()
    {
        var chart = Example();
        var result = ZigZagStatistics.Calculate(chart, new() { MfePct = new(5000) }, 6);
        Assert.AreEqual(0, result.Profiles[0].Count);
        Assert.IsNull(result.Profiles[0].Mfe50);
        Assert.AreEqual(new ZigZagEarlyRow(1, 5, 3, 3, 2, 1.5), result.Early.Single());
        Assert.AreEqual(0, result.Alerts.Count);
        Assert.AreEqual(0, ZigZagStatistics.Calculate(chart, new(), 2).Alerts.Count);
        var prior = ZigZagStatistics.Calculate(chart, new(), 4);
        Assert.AreEqual(new ZigZagEarlyRow(1, 5, 3, 2, 1, 1), prior.Early.Single());
        Assert.AreEqual(new ZigZagAlert(1, 3, 4, false, 5), prior.Alerts.Single());
        var truncated = chart with { Events = [[-1, 1, 2, 2, -4, 4], [-1, 2, 2, 2]] };
        var same = ZigZagStatistics.Calculate(truncated, new(), 4);
        CollectionAssert.AreEqual(prior.Alerts, same.Alerts);
        CollectionAssert.AreEqual(prior.Early, same.Early);
    }

    [TestMethod]
    public void SameBarOppositeSignalsDoNotMatch()
    {
        var chart = Example() with { Events = [[2, 2, -4, 4], [-2, 3, -5, 6]] };
        var row = ZigZagStatistics.Calculate(chart, new(), 9).Early.Single();
        Assert.AreEqual(0, row.Matches);
        Assert.IsNull(row.Lead);
    }

    [TestMethod]
    public void SwingRequiresRightBarsAndZoneRequiresTwoTouches()
    {
        var chart = Chart([110, 109, 105, 109, 110, 107, 105, 108, 109]);
        var first = ZigZagReversals.At(chart, 0);
        Assert.IsNull(first.Atr);
        Assert.IsNull(first.Methods[0].Latest);
        Assert.IsNull(ZigZagReversals.At(chart, 3).Methods[0].Latest);
        Assert.AreEqual(new ReversalPoint(2, 4, 1, 105), ZigZagReversals.At(chart, 4).Methods[0].Latest);
        Assert.IsNull(ZigZagReversals.At(chart, 7).Support);
        Assert.AreEqual(new PivotZone(105, 2), ZigZagReversals.At(chart, 8).Support);
    }

    [TestMethod]
    public void ReversalsUseOnlySelectedPrefixAndPreviousChannel()
    {
        var prices = Enumerable.Range(0, 140).Select(i => 100 + 8 * Math.Sin(i * .25)).ToArray();
        prices[100] = 120;
        var before = ZigZagReversals.At(Chart(prices), 100);
        Assert.AreEqual(prices[80..100].Max(), before.ChannelHigh);
        Assert.AreEqual(prices[80..100].Min(), before.ChannelLow);
        Assert.AreEqual(1, before.Methods[3].Vote);
        Assert.AreEqual(1.0, before.VolumeRatio);
        Assert.IsNotNull(before.Methods[2].Latest);
        Assert.AreEqual(8, before.Methods.Count);
        Assert.AreEqual(before.Methods.Sum(m => m.Vote), before.Score);
        Assert.IsTrue(before.Methods.All(m => m.Latest == null || m.Latest.Value.Confirmation <= 100));
        Array.Fill(prices, 99999.0, 101, 39);
        var after = ZigZagReversals.At(Chart(prices), 100);
        CollectionAssert.AreEqual(before.Methods, after.Methods);
        Assert.AreEqual(before.Support, after.Support);
        Assert.AreEqual(before.Resistance, after.Resistance);
        Assert.AreEqual(before.Score, after.Score);
    }
}
