using AlgoTrade.Core;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Analysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class ZigZagTrendTests
{
    private static ZigZagChartData Sample()
    {
        int[] prices = [90, 100, 95, 105, 101, 106, 107, 94, 99, 91, 95];
        var bars = prices.Select(price => new StockData { High = price, Low = price, Close = price }).ToList();
        return new(new LoadedStockData(bars, new Dictionary<string, string>()),
            new ZigZagSettings([1, 2], true, true, true, true),
            [[-1, 1, 2, 2, -3, 3, 4, 4, -5, -1], [2, 2, -3, 3, 9, 9, -10, 10]]);
    }

    [TestMethod]
    public void TrendStartsOnlyAtConfirmationAndIgnoresOpenEnd()
    {
        var chart = Sample();
        Assert.AreEqual("", ZigZagTrend.At(chart, 3)[0].Direction);
        Assert.AreEqual(new ZigZagTrend(1, "HH", "HL", "Up", 1, "", null), ZigZagTrend.At(chart, 4)[0]);
        Assert.AreEqual(new ZigZagTrend(2, "LH", "LL", "Down", 1, "", null), ZigZagTrend.At(chart, 10)[1]);
        Assert.AreEqual(7, ZigZagTrend.At(chart, 10)[0].Duration);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZigZagTrend.At(chart, 11));
    }

    [TestMethod]
    public void BreakIsRecordedOncePerLevelAndOppositeBreakChangesCharacter()
    {
        var chart = Sample();
        var up = ZigZagTrend.At(chart, 6)[0];
        Assert.AreEqual("BOS ↑", up.LastBreak);
        Assert.AreEqual(5, up.BreakBar);
        var down = ZigZagTrend.At(chart, 7)[0];
        Assert.AreEqual("CHoCH ↓", down.LastBreak);
        Assert.AreEqual(7, down.BreakBar);
    }

    [TestMethod]
    public void MixedStructureIsFlatAndSimultaneousConfirmationsAreGrouped()
    {
        var chart = Sample() with { Events = [[-1, 1, 2, 2, -3, 4, 5, 4, -8, 9], []] };
        var result = ZigZagTrend.At(chart, 9);
        Assert.AreEqual("HH", result[0].Peak);
        Assert.AreEqual("LL", result[0].Dip);
        Assert.AreEqual("Flat", result[0].Direction);
        Assert.AreEqual(1, result[0].Duration);
        Assert.AreEqual(0, result[1].Duration);
    }
}
