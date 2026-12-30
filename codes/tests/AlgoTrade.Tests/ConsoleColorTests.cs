using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Optimization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class ConsoleColorTests
{
    private readonly ConsoleColorSettings original = ConsoleOutput.Colors;

    [TestInitialize]
    public void Setup() => ConsoleOutput.Configure(new());

    [TestCleanup]
    public void Cleanup() => ConsoleOutput.Configure(original);

    [TestMethod]
    public void ConfigSelectsModeAndPalette()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(path, """{"AppSettings":{}}""");
            Assert.AreEqual(TableColorMode.Cell, AppConfigLoader.LoadConsoleColors(path).TableColorMode);
            File.WriteAllText(path, """{"AppSettings":{"ConsoleColors":{"TableColorMode":"Row","Negative":"DarkRed"}}}""");
            var config = AppConfigLoader.LoadConsoleColors(path);
            Assert.AreEqual(TableColorMode.Row, config.TableColorMode);
            Assert.AreEqual(ConsoleColor.DarkRed, config.Negative);
            File.WriteAllText(path, """{"AppSettings":{"ConsoleColors":{"TableColorMode":"Bad"}}}""");
            Assert.ThrowsExactly<System.Text.Json.JsonException>(() => AppConfigLoader.LoadConsoleColors(path));
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void CellUsesMetricThresholdsOnly()
    {
        foreach (string field in new[] { "Net Profit", "Net PnL", "Return%", "Net Return %", "Gross Profit", "Delta Return", "Delta PnL" })
        {
            Assert.AreEqual(ConsoleColor.Green, OptimizationTable.CellColor(field, "123.45"));
            Assert.AreEqual(ConsoleColor.Red, OptimizationTable.CellColor(field, "-0.01"));
            Assert.IsNull(OptimizationTable.CellColor(field, "0.00"));
            Assert.IsNull(OptimizationTable.CellColor(field, "N/A"));
        }
        foreach (string field in new[] { "PF", "PF Brüt", "PFNet" })
        {
            Assert.AreEqual(ConsoleColor.Red, OptimizationTable.CellColor(field, "0.95"));
            Assert.AreEqual(ConsoleColor.Green, OptimizationTable.CellColor(field, "1.01"));
            Assert.IsNull(OptimizationTable.CellColor(field, "1.00"));
        }
        foreach (string field in new[] { "TF", "Trades", "MaxDD%", "Win%", "Commission", "ms" })
            Assert.IsNull(OptimizationTable.CellColor(field, "2.00"));
    }

    [TestMethod]
    [DataRow(160)]
    [DataRow(37)]
    [DataRow(7)]
    public void WrappedRowsKeepTextAndCellBoundaries(int width)
    {
        var table = new OptimizationTable(["Symbol", "Net Profit", "Net Return %", "PFNet", "Trades"],
            [10, 13, 12, 7, 7], width);
        var colors = new List<(string Text, ConsoleColor Color)>();
        var lines = new List<string>();
        void Capture(string line)
        {
            lines.Add(line);
            Assert.IsFalse(line.Contains('\x1b'));
            foreach (var span in ConsoleOutput.Resolve(line))
                colors.Add((line.Substring(span.Start, span.Length), span.Color));
        }
        void Write() => table.WriteRow(Capture, ["THYAO", "-12345.67", "-3.40", "1.40", "137"], "Completed", "", -12345.67);
        Write();
        var plain = lines.ToArray();
        Assert.AreEqual("-12345.67-3.40", string.Concat(colors.Where(c => c.Color == ConsoleColor.Red).Select(c => c.Text)));
        Assert.AreEqual("1.40", string.Concat(colors.Where(c => c.Color == ConsoleColor.Green).Select(c => c.Text)));
        foreach (var mode in new[] { TableColorMode.Row, TableColorMode.None })
        {
            lines.Clear();
            colors.Clear();
            ConsoleOutput.Configure(new() { TableColorMode = mode });
            Write();
            CollectionAssert.AreEqual(plain, lines);
            if (mode == TableColorMode.None) Assert.AreEqual(0, colors.Count);
            else
            {
                CollectionAssert.AreEqual(plain, colors.Select(c => c.Text).ToArray());
                Assert.IsTrue(colors.All(c => c.Color == ConsoleColor.Red));
            }
        }
    }

    [TestMethod]
    public void SummariesSignalsAndDiagnosticsUseIndependentColors()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            string line = "[Teyit] Net fark -1.234,56 · PnL=32,00 | Return=0,00 | PF=0.85 | Signal=Buy";
            var spans = ConsoleOutput.Resolve(line);
            CollectionAssert.AreEqual(new[] { "-1.234,56", "32,00", "0.85", "Buy" },
                spans.Select(s => line.Substring(s.Start, s.Length)).ToArray());
            CollectionAssert.AreEqual(new[] { ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Red, ConsoleColor.Green },
                spans.Select(s => s.Color).ToArray());
            Assert.AreEqual(ConsoleColor.Yellow, ConsoleOutput.Resolve("warning", LogLevel.Warning).Single().Color);
            Assert.AreEqual(ConsoleColor.Red, ConsoleOutput.Resolve("error", LogLevel.Error).Single().Color);
            Assert.AreEqual(ConsoleColor.Blue, ConsoleOutput.Resolve("Progress: 12/100").Single().Color);
            Assert.AreEqual(ConsoleColor.Magenta, ConsoleOutput.Resolve(@"Output: D:\logs\results.csv").Single().Color);
            ConsoleOutput.Configure(new() { Enabled = false });
            Assert.AreEqual(0, ConsoleOutput.Resolve(line).Count);
        }
        finally { CultureInfo.CurrentCulture = culture; }
    }

    [TestMethod]
    public void RedirectedLogStaysPlain()
    {
        var previous = Console.Out;
        using var buffer = new StringWriter();
        try
        {
            Console.SetOut(buffer);
            ConsoleOutput.WriteLine("Net Profit: -1.00");
            ConsoleOutput.WriteLine("Signal=Sell");
        }
        finally { Console.SetOut(previous); }
        Assert.AreEqual($"Net Profit: -1.00{Environment.NewLine}Signal=Sell{Environment.NewLine}", buffer.ToString());
    }
}
