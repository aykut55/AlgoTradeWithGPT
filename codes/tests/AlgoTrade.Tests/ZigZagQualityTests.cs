using System.Text.Json;
using System.Text.Json.Nodes;
using AlgoTrade.Core;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Analysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class ZigZagQualityTests
{
    private static ZigZagChartData Sample()
    {
        int[] highs = [100, 110, 105, 108, 103, 112, 101, 100];
        int[] lows = [90, 95, 100, 96, 94, 99, 92, 90];
        var bars = highs.Select((high, i) => new StockData
        {
            Id = i, DateTime = new DateTime(2026, 1, 1).AddMinutes(i * 5),
            Open = lows[i], Low = lows[i], High = high, Close = high
        }).ToList();
        var data = new LoadedStockData(bars, new Dictionary<string, string>
        {
            ["GrafikSembol"] = "VIP'TEST", ["GrafikPeriyot"] = "5"
        });
        return new(data, new ZigZagSettings([1, 2, 5], true, true, true, true),
            [[2, 2, -3, 3, 4, 4, -5, 6, 6, -1], [-2, 3, 3, 3, -4, 5], [-5, 6]]);
    }

    [TestMethod]
    public void EachProfileVotesOnlyOncePerDirectionWithinTolerance()
    {
        var chart = Sample();
        foreach (var (tolerance, votes, weight) in new[] { (0, 1, 12.5), (1, 2, 37.5), (2, 3, 100.0), (int.MaxValue, 3, 100.0) })
        {
            var quality = new ZigZagQuality(chart, new() { ToleranceBars = tolerance, ForwardBars = 2 });
            var dip = quality.Measure(chart.Events[0], 2, 1);
            Assert.AreEqual(votes, dip.Consensus);
            Assert.AreEqual(weight, dip.WeightedConsensusPct);
            Assert.AreEqual(50.0 * votes / 3 + weight / 4 + 25, dip.Strength!.Value, 1e-10);
            Assert.AreEqual(-1000.0 / 110, dip.PriceChangePct!.Value, 1e-10);
            Assert.AreEqual(1, dip.BarDistance);
            Assert.AreEqual(1, dip.ConfirmationDelay);
            Assert.AreEqual(8, dip.MfePct!.Value, 1e-10);
            Assert.AreEqual(6, dip.MaePct!.Value, 1e-10);
        }
    }

    [TestMethod]
    public void FutureWindowExcludesOriginAndRequiresCompleteData()
    {
        var chart = Sample();
        var quality = new ZigZagQuality(chart, new() { ForwardBars = 2 });
        var first = quality.Measure(chart.Events[0], 0, 1);
        Assert.IsNull(first.PriceChangePct);
        Assert.IsNull(first.Strength);
        Assert.IsNull(first.BarDistance);
        Assert.AreEqual(1400.0 / 110, first.MfePct!.Value, 1e-10);
        Assert.AreEqual(0.0, first.MaePct);
        var peak = quality.Measure(chart.Events[0], 4, 1);
        Assert.AreEqual(1400.0 / 108, peak.MfePct!.Value, 1e-10);
        Assert.AreEqual(400.0 / 108, peak.MaePct!.Value, 1e-10);
        Assert.IsNotNull(quality.Measure(chart.Events[0], 8, 1).MfePct);
        var tail = new ZigZagQuality(chart, new() { ForwardBars = 3 }).Measure(chart.Events[0], 8, 1);
        Assert.IsNull(tail.MfePct);
        Assert.IsNull(tail.MaePct);
        Assert.IsNull(tail.ConfirmationDelay);
        Assert.IsTrue(quality.Filter.Accepts(tail));
        Assert.IsFalse((quality.Filter with { ConfirmationDelay = new(0) }).Accepts(tail));
        Assert.IsFalse((quality.Filter with { MaePct = new(null, 5) }).Accepts(tail));
    }

    [TestMethod]
    public void BoundsAreInclusiveAndChangeUsesMagnitude()
    {
        var filter = new ZigZagQualitySettings
        {
            Consensus = new(2, 2), WeightedConsensusPct = new(50, 50), PriceChangePct = new(3, 3),
            BarDistance = new(0, 0), ConfirmationDelay = new(1, 1), Strength = new(55, 55),
            MfePct = new(4, 4), MaePct = new(1, 1)
        };
        filter.Validate(3);
        var pivot = new PivotQuality(2, 50, -3, 0, 1, 55, 4, 1);
        Assert.IsTrue(filter.Accepts(pivot));
        Assert.IsTrue(filter.Accepts(pivot with { PriceChangePct = 3 }));
        Assert.IsFalse(filter.Accepts(pivot with { PriceChangePct = -4 }));
        Assert.IsFalse(filter.Accepts(pivot with { Strength = 54 }));
        Assert.IsFalse(filter.Accepts(pivot with { MfePct = null }));
    }

    [TestMethod]
    public void DecimalPriceAtExactThresholdPassesBothBounds()
    {
        var filter = new ZigZagQualitySettings { PriceChangePct = new(0.1, 0.1) };
        var pivot = new PivotQuality(1, 100, 100.1 - 100, 1, 1, 80, 2, 1);
        Assert.IsTrue(filter.Accepts(pivot));
        Assert.IsFalse(filter.Accepts(pivot with { PriceChangePct = 0.09999999 }));
    }

    [TestMethod]
    public void RejectsImpossibleWindowsAndInvalidBounds()
    {
        ZigZagQualitySettings[] invalid = [
            new() { ForwardBars = 0 }, new() { ToleranceBars = -1 }, new() { Consensus = new(4) },
            new() { Consensus = new(0) }, new() { WeightedConsensusPct = new(null, 101) },
            new() { Strength = new(66, 65) }, new() { ConfirmationDelay = new(0.1) },
            new() { MfePct = new(double.NaN) }, new() { PriceChangePct = new(-1) }
        ];
        foreach (var filter in invalid)
            Assert.ThrowsExactly<ArgumentException>(() => filter.Validate(3));
    }

    [TestMethod]
    public void SameBarOppositeEventsRetainSeparateVotesAndZeroDistance()
    {
        var chart = Sample() with { Events = [[-3, 2, 3, 3], [-3, 3], []] };
        var quality = new ZigZagQuality(chart, new());
        Assert.AreEqual(2, quality.Measure(chart.Events[0], 0, 1).Consensus);
        var peak = quality.Measure(chart.Events[0], 2, 1);
        Assert.AreEqual(1, peak.Consensus);
        Assert.AreEqual(0, peak.BarDistance);
        Assert.AreEqual(5.0, peak.PriceChangePct);
    }

    [TestMethod]
    public void FilteredExportUsesFullContextAndKeepsMatrixRows()
    {
        var dir = Directory.CreateTempSubdirectory("ZigZagExport-");
        try
        {
            var chart = Sample();
            var filter = new ZigZagQualitySettings { ToleranceBars = 1, ForwardBars = 2, Consensus = new(2), PriceChangePct = new(9) };
            var request = new ZigZagExportRequest(2, 3, [1], true, true, true, true, true, filter, [1, 2, 5]);
            var path = ZigZagAnalysis.ExportSelection(chart, dir.FullName, request, default);
            string[] Lines(string file) => File.ReadAllLines(Path.Combine(path, file));
            var pivots = Lines("ZigZagPivots.csv");
            Assert.AreEqual(2, pivots.Length);
            Assert.AreEqual("2;37.5;-9.09090909;1;1;67.70833333;8;6", string.Join(';', pivots[1].Split(';').Skip(8)));
            CollectionAssert.AreEqual(pivots[1].Split(';'), Lines("ZigZagPivots.txt")[1].Split('|', StringSplitOptions.TrimEntries));
            foreach (string table in new[] { "ZigZagPivotLists", "ZigZagNeighbors" })
            {
                var rows = Lines(table + ".csv");
                Assert.AreEqual(3, rows.Length);
                Assert.AreEqual("-1", rows[1].Split(';')[9]);
                Assert.AreEqual("0", rows[2].Split(';')[9]);
                var text = Lines(table + ".txt");
                bool matrix = table == "ZigZagPivotLists";
                int start = matrix ? 4 : 1;
                Assert.AreEqual(start + 2, text.Length);
                for (int i = 0; i < 2; i++)
                    CollectionAssert.AreEqual(rows[i + 1].Split(';'),
                        text[start + i].Split(matrix ? '|' : '\t', StringSplitOptions.TrimEntries));
            }
            var config = JsonNode.Parse(File.ReadAllText(Path.Combine(path, "ExportConfig.json")))!;
            Assert.IsTrue(config["QualityApplied"]!.GetValue<bool>());
            Assert.AreEqual(filter, config["Settings"]!["Quality"].Deserialize<ZigZagQualitySettings>());
            Assert.AreEqual(3, config["ReferenceProfiles"]!.AsArray().Count);
            path = ZigZagAnalysis.ExportSelection(chart, dir.FullName, request with { Quality = null }, default);
            Assert.AreEqual(3, Lines("ZigZagPivots.csv").Length);
            Assert.AreEqual(8, Lines("ZigZagPivots.csv")[0].Split(';').Length);
        }
        finally { dir.Delete(true); }
    }

    [TestMethod]
    public void SettingsRoundTripAndPreviewDoNotChangeOriginalProfiles()
    {
        var dir = Directory.CreateTempSubdirectory("ZigZagSettings-");
        try
        {
            var chart = Sample();
            var filter = new ZigZagQualitySettings { ToleranceBars = 2, ForwardBars = 4, Consensus = new(2, 3) };
            var settings = chart.Settings with { Quality = filter, DefaultVisiblePercents = [1, 5] };
            var folder = dir.CreateSubdirectory("inputs/configs/appConfig");
            File.WriteAllText(Path.Combine(folder.FullName, "ZigZagConfig.json"), JsonSerializer.Serialize(settings));
            var loaded = ZigZagAnalysis.Load(dir.FullName);
            Assert.AreEqual(filter, loaded.Quality);
            string file = Path.Combine(dir.FullName, "chart.zzb");
            (chart with { Settings = loaded }).Save(file);
            var saved = ZigZagChartData.Load(file);
            Assert.AreEqual(filter, saved.Settings.Quality);
            CollectionAssert.AreEqual(new double[] { 1, 5 }, saved.Settings.DefaultVisiblePercents);
            var preview = saved.WithProfiles([5, 0.75, 1], default);
            Assert.AreSame(saved.Events[2], preview.Events[0]);
            CollectionAssert.AreEqual(saved.Preview(0.75), preview.Events[1]);
            CollectionAssert.AreEqual(chart.Settings.DeviationPercents, saved.Settings.DeviationPercents);
            Assert.ThrowsExactly<ArgumentException>(() => saved.WithProfiles([1, 1], default));
        }
        finally { dir.Delete(true); }
    }

    [TestMethod]
    public void LegacyZzbWithoutQualityLoadsWithUnrestrictedDefaults()
    {
        var dir = Directory.CreateTempSubdirectory("ZigZagLegacy-");
        try
        {
            var chart = Sample();
            string file = Path.Combine(dir.FullName, "test.zzb");
            chart.Save(file);
            byte[] bytes = File.ReadAllBytes(file);
            int length = BitConverter.ToInt32(bytes, 4);
            var header = JsonNode.Parse(bytes.AsSpan(8, length))!;
            header["Settings"]!.AsObject().Remove("Quality");
            header["Settings"]!.AsObject().Remove("DefaultVisiblePercents");
            var legacy = JsonSerializer.SerializeToUtf8Bytes(header);
            using (var writer = new BinaryWriter(File.Create(file)))
            {
                writer.Write("ZZB1"u8);
                writer.Write(legacy.Length);
                writer.Write(legacy);
                writer.Write(bytes.AsSpan(8 + length));
            }
            var restored = ZigZagChartData.Load(file);
            Assert.AreEqual(new ZigZagQualitySettings(), restored.Settings.Quality);
            CollectionAssert.AreEqual(new double[] { 1, 2, 3, 4, 5 }, restored.Settings.DefaultVisiblePercents);
            for (int i = 0; i < chart.Events.Length; i++)
                CollectionAssert.AreEqual(chart.Events[i], restored.Events[i]);
        }
        finally { dir.Delete(true); }
    }
}
