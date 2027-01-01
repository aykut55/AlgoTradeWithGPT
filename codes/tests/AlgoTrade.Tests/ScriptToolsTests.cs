using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Scripting;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Trading.Strategies;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod]
    public async Task ScriptToolsPlaylists()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var session = new global::Program(engine, _home).CreateWorkflow();
        const string editor = "17_EditReplayPlaylist.csx";
        var batch = await RunTool(session, "16_GenerateReplaySamples.csx", new { });
        var file = batch.GetProperty("File").GetString()!;
        var original = File.ReadAllBytes(file);
        var names = await RunTool(session, editor, new { });
        Assert.AreEqual(1, names.GetArrayLength());
        string[] lists = [Path.GetFileName(file)];
        var one = await RunTool(session, editor, new { Lists = lists, Name = "one", Order = new[] { 2 } });
        var second = await RunTool(session, editor, new { Lists = lists, Name = "two", Order = new[] { 1 } });
        var args = new { Lists = new[] { "one.json", "two.json" }, Name = "joined",
            Labels = new[] { "A", "B" }, Panels = new[] { "Signal" } };
        var merged = await RunTool(session, editor, args);
        var result = ReplayPlaylist.Read(merged.GetProperty("File").GetString()!);
        Assert.AreEqual("Signal", result.Panels.Single());
        Assert.AreEqual("A", result.Tracks[0].Label);
        Assert.AreEqual(ReplayPlaylist.Read(file).Tracks[1].Sha256, result.Tracks[0].Sha256);
        Assert.AreNotEqual(result.Tracks[0].Sha256, result.Tracks[1].Sha256);
        await Assert.ThrowsExactlyAsync<IOException>(() => RunTool(session, editor, args));
        await Assert.ThrowsExactlyAsync<InvalidDataException>(() => RunTool(session, editor,
            new { Lists = lists, Order = new[] { 1, 1 } }));
        CollectionAssert.AreEqual(original, File.ReadAllBytes(file));
        Assert.IsFalse(engine.IsDataReady);
    }

    [TestMethod]
    [DataRow("First")]
    [DataRow("All")]
    [DataRow("Weighted")]
    public void ScriptToolsConsensus(string mode)
    {
        CopyRealData();
        App["MultipleTraderConfig"]!["Args"] = JsonSerializer.SerializeToNode(new
        {
            Consensus = new { File = "../../scripts/consensus/CustomConsensus.csx",
                Args = new { Mode = mode, Weights = new[] { 3, 1, 1 } } }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        new global::Program(engine, _home).CreateWorkflow().ReadData();
        var group = engine.ConfigureMultipleTrader();
        engine.Init();
        engine.Run();
        engine.Terminate();
        Assert.AreEqual(512, group.ProcessedBarCount);
        Assert.IsTrue(group.MainTrader.AnalysisCompleted);
        for (int i = 0; i < group.ProcessedBarCount; i++)
        {
            var positions = group.Children.Select(t => (int)t.Lists.PositionsList[i]).ToArray();
            int score = mode switch
            {
                "First" => positions[0],
                "All" => positions.Distinct().Count() == 1 ? positions[0] : 0,
                _ => 3 * positions[0] + positions[1] + positions[2]
            };
            var expected = score > 0 ? TradeSignals.Buy : score < 0 ? TradeSignals.Sell : TradeSignals.Flat;
            Assert.AreEqual(expected, group.Decisions[i].Consensus, $"Bar {i}");
        }
    }

    private async Task<JsonElement> RunTool(IWorkflowSession session, string file, object args)
    {
        var settings = new ScriptSettings { File = file, Args = JsonSerializer.SerializeToElement(args) };
        var result = await WorkflowScript.ExecuteAsync(Runs, settings, session, Console.WriteLine);
        return JsonSerializer.SerializeToElement(result);
    }

    [TestMethod]
    public async Task ScriptToolsBridgeAndDiagnostic()
    {
        CopyRealData();
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var session = new global::Program(engine, _home).CreateWorkflow();
        var diagnostic = await RunTool(session, "15_ScriptDiagnostic.csx", new { });
        Assert.AreEqual(0, diagnostic.GetProperty("Bars").GetInt32());
        var check = await CSharpBridge.ExecuteAsync(session, SampleRequest("diagnostic") with
        {
            Args = JsonSerializer.SerializeToElement(new { ReadData = true })
        }, Console.WriteLine);
        Assert.IsTrue(check.Success, check.Error);
        Assert.AreEqual(512, JsonSerializer.SerializeToElement(check.Result).GetProperty("Bars").GetInt32());
        Assert.IsFalse(engine.IsDataReady);
        session.ReadData();
        var loaded = engine.GetData();
        var reply = await CSharpBridge.ExecuteAsync(session, SampleRequest("pipeline") with
        {
            Args = JsonSerializer.SerializeToElement(new { ReadData = false, WriteToDisk = true, CreateBundle = true })
        }, Console.WriteLine);
        Assert.IsTrue(reply.Success, reply.Error);
        var result = JsonSerializer.SerializeToElement(reply.Result);
        var dir = result.GetProperty("Folder").GetString()!;
        Assert.IsTrue(File.Exists(Path.Combine(dir, "summary.json")));
        Assert.IsTrue(File.ReadAllLines(Path.Combine(dir, "signals.csv")).Length > 1);
        Assert.AreEqual(512, SingleTraderBinary.LoadBinary(Path.Combine(dir, "Run.stb")).Data.Bars.Count);
        var signal = await RunTool(session, "14_BridgePipeline.csx", new { Filter = false, Calculate = false });
        Assert.AreEqual(signal.GetProperty("Generated").GetInt32(), signal.GetProperty("Accepted").GetInt32());
        Assert.AreEqual("", signal.GetProperty("Folder").GetString());
        Assert.IsTrue((await RunTool(session, "15_ScriptDiagnostic.csx", new { })).GetProperty("Ready").GetBoolean());
        Assert.AreSame(loaded, engine.GetData());
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => RunTool(session, "14_BridgePipeline.csx",
            new { Calculate = false, CreateBundle = true }));
    }
}
