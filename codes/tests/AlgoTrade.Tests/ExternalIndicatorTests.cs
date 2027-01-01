using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod]
    [DataRow("20", 4)]
    [DataRow("20a", 1)]
    [DataRow("20b", 1)]
    [DataRow("20c", 1)]
    [DataRow("20d", 1)]
    [DataRow("8", 4)]
    public void ExternalIndicatorMenu(string menu, int count)
    {
        App["RunMode"] = "Interactive";
        File.WriteAllText(ConfigPath, _config.ToJsonString() + "\r\n");
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        var inputs = new Queue<string>(menu == "8" ? ["8", "1", "0", "3", "0", "2", "1", "", "0"] : [menu, "0"]);
        new global::Program(engine, _home).Start(inputs.Dequeue);
        var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(_home, "outputs/scripts/LastRun.json"))).RootElement;
        Assert.AreEqual("Completed", json.GetProperty("Status").GetString(), json.GetProperty("Error").GetString());
        Assert.AreEqual(count, json.GetProperty("Result").GetArrayLength());
        foreach (var row in json.GetProperty("Result").EnumerateArray())
        {
            Assert.AreEqual(167.159611319, row.GetProperty("Ema").GetDouble(), 1e-6);
            Assert.AreEqual(167.125, row.GetProperty("Sma").GetDouble(), 1e-6);
        }
    }
}
