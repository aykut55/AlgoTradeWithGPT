using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Scripting;
using AlgoTrade.Core.Trading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    private static BridgeRequest SampleRequest(string id = "sample") =>
        new(1, "test-01", "runWorkflow", id, JsonSerializer.SerializeToElement(new { values = new[] { 2, 3, 5 } }));

    [TestMethod]
    public async Task RegisteredWorkflowReturnsCorrelatedJson()
    {
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var session = new global::Program(engine, _home).CreateWorkflow();
        var reply = await CSharpBridge.ExecuteAsync(session, SampleRequest(), _ => { });
        Assert.IsTrue(reply.Success, reply.Error);
        var json = JsonSerializer.SerializeToElement(reply, CSharpBridge.Json);
        Assert.AreEqual("test-01", json.GetProperty("requestId").GetString());
        Assert.AreEqual(10d, json.GetProperty("result").GetProperty("sum").GetDouble());
    }

    [TestMethod]
    public async Task BridgeRejectsUnknownPathsVersionsAndCancellation()
    {
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var session = new global::Program(engine, _home).CreateWorkflow();
        foreach (var request in new[]
        {
            SampleRequest("../sample.csx"), SampleRequest() with { Version = 2 },
            SampleRequest() with { Args = default }, SampleRequest() with { Operation = "runExternal" }
        })
        {
            var failed = await CSharpBridge.ExecuteAsync(session, request, _ => { });
            Assert.IsFalse(failed.Success);
            Assert.IsNull(failed.Result);
            Assert.IsFalse(string.IsNullOrEmpty(failed.Error));
        }
        var stopped = await CSharpBridge.ExecuteAsync(session, SampleRequest(), _ => { }, new CancellationToken(true));
        Assert.IsFalse(stopped.Success);
    }

    [TestMethod]
    public async Task ChartScriptDrawsAndClearsMovingAverage()
    {
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        var settings = AppConfigLoader.Load(ConfigPath).AppSettings;
        settings.CSharpBridge.ChartScripts.Add("average", "MovingAverage.csx");
        settings.CSharpBridge.ChartScripts.Add("clear", "ClearOverlay.csx");
        List<string> calls = [];
        Task<JsonElement> Dispatch(string command, object args, CancellationToken ct)
        {
            calls.Add(command);
            var value = JsonSerializer.SerializeToElement(args);
            if (command == "setOverlay")
            {
                Assert.AreEqual(19, value.GetProperty("first").GetInt32());
                Assert.AreEqual(29, value.GetProperty("marker").GetInt32());
                Assert.AreEqual(20.5, value.GetProperty("values")[10].GetDouble());
            }
            return Task.FromResult(command switch
            {
                "getSelection" => JsonSerializer.SerializeToElement(new { first = 0, last = 29 }),
                "getCloses" => JsonSerializer.SerializeToElement(Enumerable.Range(1, 30).ToArray()),
                _ => value
            });
        }
        foreach (string script in new[] { "average", "clear" })
        {
            var request = new BridgeRequest(1, "view", "runChart", script, JsonSerializer.SerializeToElement(new { }));
            await new ChartScript(request, Dispatch, default).RunAsync(settings);
        }
        CollectionAssert.AreEqual(new[] { "getSelection", "getCloses", "setOverlay", "clearOverlay" }, calls);
    }

    [TestMethod]
    public async Task ChartScriptReceivesRangeAndCallsOnlyItsOwnTab()
    {
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        var settings = AppConfigLoader.Load(ConfigPath).AppSettings;
        settings.CSharpBridge.ChartScripts.Add("focus", "Focus.csx");
        List<string> calls = [];
        Task<JsonElement> Dispatch(string command, object args, CancellationToken ct)
        {
            calls.Add(command);
            return Task.FromResult(command == "getSelection"
                ? JsonSerializer.SerializeToElement(new { count = 1200 })
                : JsonSerializer.SerializeToElement(args));
        }
        var request = new BridgeRequest(1, "view", "runChart", "focus", JsonSerializer.SerializeToElement(new { bars = 75 }));
        var result = await new ChartScript(request, Dispatch, default).RunAsync(settings);
        var after = JsonSerializer.SerializeToElement(result).GetProperty("after");
        Assert.AreEqual(1125, after.GetProperty("first").GetInt32());
        Assert.AreEqual(1199, after.GetProperty("last").GetInt32());
        CollectionAssert.AreEqual(new[] { "getSelection", "setVisibleRange" }, calls);
    }
}
