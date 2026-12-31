using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod]
    public async Task ReplayPlaylistMenuRestoresTwoArchivesWithoutRerunning()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        string root = Path.Combine(_home, "inputs/binaries");
        StandardRun(session => session.SingleTrader());
        File.Copy(Path.Combine(root, "SingleTrader.stb"), Path.Combine(root, "a.stb"));
        App["StrategyConfig"]!["Args"]!["FastEmaPeriod"] = 8;
        StandardRun(session => session.SingleTrader());
        File.Copy(Path.Combine(root, "SingleTrader.stb"), Path.Combine(root, "b.stb"));
        var sources = ReplayPlaylist.Sources(root);
        StringAssert.Contains(ReplayPlaylist.Describe(Path.Combine(root, "a.stb")), "512 bar");
        int a = Array.IndexOf(sources, "a.stb") + 1;
        int b = Array.IndexOf(sources, "b.stb") + 1;
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var keys = new Queue<string>(["9m", "N", $"{b},{a}", "EMA", "9m", "1", "0"]);
        new global::Program(engine, _home).Start(keys.Dequeue);
        Assert.IsFalse(engine.IsDataReady);
        Assert.AreEqual(0, keys.Count);
        string path = Path.Combine(_home, "outputs/replayPlaylists/EMA.json");
        var list = ReplayPlaylist.Read(path);
        Assert.ThrowsExactly<IOException>(() => list.SaveNew(path));
        Assert.AreEqual("b.stb", list.Tracks[0].File);
        Assert.AreEqual(64, list.Tracks[1].Sha256.Length);
        var run = list.Prepare(root, _ => { }, default).Primary;
        var other = SingleTraderBinary.LoadBinary(Path.Combine(root, "a.stb"));
        var plots = run.Lists.PlotSeries;
        Assert.IsFalse(plots[0].Values.SequenceEqual(plots[3].Values));
        Assert.AreEqual(3, plots.Take(6).Select(p => p.Panel).Distinct().Count());
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        using var body = new MemoryStream();
        context.Response.Body = body;
        await AlgoTrade.LightweightCharts.ChartFrame.WriteAsync(context, run.Data.Bars, 2, run.Lists);
        int column = 18 + run.Lists.PlotIndicators.Count + 3;
        for (int i = 0; i < run.Data.Bars.Count; i++)
        {
            double Value(int offset) => BitConverter.ToDouble(body.GetBuffer(),
                ((column + offset) * run.Data.Bars.Count + i) * sizeof(double));
            Assert.AreEqual(other.Lists.NetReturnAmountList[i], Value(0));
            Assert.AreEqual(other.Lists.NetReturnAmountPercentList[i], Value(1));
            Assert.AreEqual((double)other.Lists.PositionsList[i], Value(2));
        }
        var subset = list with { Tracks = [list.Tracks[1] with { Label = "EMA 20" }], Panels = ["Position", "Signal", "RealizedPnL", "OpenPnL"] };
        var selected = subset.Prepare(root, _ => { }, default).Primary.Lists.PlotSeries;
        var panel = selected[0];
        for (int i = 0; i < run.Data.Bars.Count; i++)
        {
            Assert.AreEqual((double)other.Lists.SignalsList[i], selected[1].Values[i]);
            Assert.AreEqual(other.Lists.NetRealizedProfitAmountList[i], selected[2].Values[i]);
            Assert.AreEqual(other.Lists.NetUnrealizedProfitAmountList[i], selected[3].Values[i]);
        }
        Assert.AreEqual("1 · EMA 20", panel.Name);
        Assert.AreEqual("Replay · Pozisyon", panel.Panel);
        var returnsOnly = list with { Panels = ["NetReturn"] };
        var returns = returnsOnly.Prepare(root, _ => { }, default).Primary.Lists.PlotSeries;
        CollectionAssert.AreEqual(new[] { "NetReturn" }, returnsOnly.Panels);
        CollectionAssert.AreEqual(new[] { "NetReturn", "Position" }, returnsOnly.ChartPanels());
        for (int i = 0; i < run.Data.Bars.Count; i++)
            Assert.AreEqual((double)other.Lists.PositionsList[i], returns[3].Values[i]);
        File.AppendAllText(Path.Combine(root, "a.stb"), "changed");
        Assert.ThrowsExactly<InvalidDataException>(() => list.Prepare(root, _ => { }, default));
    }

    [TestMethod]
    public void ReplayPlaylistRejectsIncompatibleBarsAndInvalidSources()
    {
        CopyRealData();
        App["ReportConfig"]!["Args"]!["Enabled"] = true;
        string root = Path.Combine(_home, "inputs/binaries");
        StandardRun(session => session.SingleTrader());
        File.Copy(Path.Combine(root, "SingleTrader.stb"), Path.Combine(root, "a.stb"));
        string csv = App["ReadData"]!["ReadSingleData"]!["SingleData"]!["StockDataFile"]!.GetValue<string>();
        var lines = File.ReadAllLines(csv);
        int i = Array.FindIndex(lines, line => line.StartsWith("100;"));
        var fields = lines[i].Split(';');
        fields[4] = "99999.00";
        lines[i] = string.Join(';', fields);
        File.WriteAllLines(csv, lines);
        StandardRun(session => session.SingleTrader());
        var list = new ReplayPlaylist([new("a.stb"), new("SingleTrader.stb")]);
        var error = Assert.ThrowsExactly<InvalidDataException>(() => list.Prepare(root, _ => { }, default));
        StringAssert.Contains(error.Message, "#100");
        foreach (string name in new[] { "a.stb", "../other.stb", "missing.stb" })
        {
            var invalid = new ReplayPlaylist([new(name), new("a.stb")]);
            Assert.ThrowsExactly<InvalidDataException>(() => invalid.Prepare(root, _ => { }, default));
        }
        Assert.ThrowsExactly<OperationCanceledException>(() => list.Prepare(root, _ => { }, new CancellationToken(true)));
    }
}
