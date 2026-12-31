extern alias report;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http.Json;
using System.Text.Json;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod]
    [DataRow(WalkForwardMode.Single, "OptimizationConfig")]
    [DataRow(WalkForwardMode.ConfirmedSingle, "ConfirmedOptimizationConfig")]
    [DataRow(WalkForwardMode.ConfirmedMultiple, "ConfirmedMultipleOptimizationConfig")]
    public void WalkForwardParallelResumeMatchesSerial(WalkForwardMode mode, string config)
    {
        CopyRealData();
        var args = App[config]!["Args"]!;
        args["OptimizationFrom"] = 1;
        args["OptimizationTo"] = 9;
        if (mode == WalkForwardMode.Single)
            args["StrategyParameters"] = JsonSerializer.SerializeToNode(new {
                FastEmaPeriod = new { Values = new[] { 5,10,15 } },
                SlowEmaPeriod = new { Values = new[] { 20,30,40 } }
            });
        else
        {
            args["Side"] = "BuyOnly";
            args["StrategyParameters"] = JsonSerializer.SerializeToNode(new Dictionary<string,object> {
                ["Buy.Trigger"] = new { Values = new[] { "Both" } },
                ["Buy.LossConfirmationThreshold"] = new { Values = new[] { 0.1,0.2,0.3 } },
                ["Buy.ProfitConfirmationThreshold"] = new { Values = new[] { 0.1,0.2,0.3 } },
                ["Buy.MaxWaitBars"] = new { Values = new[] { 0 } }
            });
        }
        WalkForwardReport Run(string start, int workers, Action<string> log, string metric = "NetReturnPercent")
        {
            App["WalkForward"] = JsonSerializer.SerializeToNode(new WalkForwardSettings(256,128,2,metric,0,start));
            args["ParallelEnabled"] = workers > 1;
            args["ThreadCount"] = workers;
            File.WriteAllText(ConfigPath, _config.ToJsonString());
            using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
            engine.LoadData();
            return engine.RunWalkForward(_home, log, mode: mode);
        }

        var serial = Run("New",1,_ => {});
        using (var stop = new RunStop())
        {
            Assert.ThrowsExactly<OperationCanceledException>(() => Run("Auto",3,line =>
            {
                if (line.StartsWith("[Eğitim 2/2] 3/9")) stop.Request();
            }));
        }
        string pending = Path.Combine(_home,"outputs","walkForward",mode+".pending");
        Assert.IsTrue(File.Exists(pending));
        string source = App["ReadData"]!["ReadSingleData"]!["SingleData"]!["StockDataFile"]!.GetValue<string>();
        string text = File.ReadAllText(source);
        File.WriteAllText(source,text.Replace(";881.00;35152;", ";880.75;35152;"));
        Assert.AreNotEqual(text,File.ReadAllText(source));
        Assert.ThrowsExactly<InvalidDataException>(() => Run("Auto",2,_ => {}));
        File.WriteAllText(source,text);
        Assert.ThrowsExactly<InvalidDataException>(() => Run("Continue",2,_ => {},"NetProfit"));
        var messages = new List<string>();
        var resumed = Run("Continue",2,messages.Add);
        Assert.IsTrue(messages.Any(s=>s.Contains("[Devam] Pencere 2 · Tamamlanan aday 3/9")));
        Assert.AreEqual(2,resumed.Workers);
        Assert.AreEqual(mode.ToString(),resumed.Mode);
        Assert.AreEqual(JsonSerializer.Serialize(serial.Windows),JsonSerializer.Serialize(resumed.Windows));
        Assert.IsFalse(File.Exists(pending));
        Assert.ThrowsExactly<InvalidDataException>(() => Run("Continue",2,_ => {}));
    }

    [TestMethod]
    public async Task WalkForwardSeparatesTrainingAndTest()
    {
        CopyRealData();
        App["WalkForward"] = JsonSerializer.SerializeToNode(new WalkForwardSettings(256,128,2,"NetReturnPercent",0));
        var args = App["OptimizationConfig"]!["Args"]!;
        args["OptimizationFrom"] = 1;
        args["OptimizationTo"] = 4;
        args["StrategyParameters"] = JsonSerializer.SerializeToNode(new {
            FastEmaPeriod = new { Values = new[] { 5,10 } },
            SlowEmaPeriod = new { Values = new[] { 20,30 } }
        });
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using var engine = new AlgoTrader(AppConfigLoader.Load(ConfigPath));
        engine.LoadData();
        var original = engine.GetData();
        var first = engine.RunWalkForward(_home, _ => {});
        Assert.AreSame(original,engine.GetData());
        Assert.AreEqual(2,first.Windows.Count);
        Assert.AreEqual(4L,first.Windows[0].Eligible);
        Assert.AreEqual(original.Bars[255].DateTime,first.Windows[0].Training.To);
        Assert.AreEqual(original.Bars[256].DateTime,first.Windows[0].Test.From);
        Assert.AreEqual(original.Bars[384].DateTime,first.Windows[1].Test.From);
        Assert.AreEqual(original.Bars[^1].DateTime,first.Windows[1].Test.To);
        // Aynı sınama dilimini bağımsız SingleTrader ile yeniden hesapla.
        App["StrategyConfig"]!["Args"] = JsonSerializer.SerializeToNode(first.Windows[0].Parameters);
        File.WriteAllText(ConfigPath, _config.ToJsonString());
        using (var independent = new AlgoTrader(AppConfigLoader.Load(ConfigPath)))
        {
            independent.SetData(new LoadedStockData(original.Bars.Skip(256).Take(128).ToList(),original.Metadata));
            independent.ConfigureSingleTraders(1);
            independent.Init();
            try { independent.Run(); }
            finally { independent.Terminate(); }
            var trader = independent.TraderManager.GetSingleTrader(0);
            Assert.AreEqual(trader.Metrics.NetProfit,first.Windows[0].Test.NetProfit,1e-8);
            Assert.AreEqual(trader.Metrics.MaximumDrawdownPercent,first.Windows[0].Test.DrawdownPercent,1e-8);
            Assert.AreEqual(trader.TradeHistory.Count,first.Windows[0].Test.Trades);
        }
        var changed = original.Bars.ToList();
        for (int i = 256; i < changed.Count; i++)
        {
            var bar = changed[i];
            bar.Open = bar.Close = bar.High = bar.Low = 900 + i;
            changed[i] = bar;
        }
        engine.SetData(new LoadedStockData(changed,original.Metadata));
        using (var stop = new RunStop())
        {
            stop.Request();
            Assert.ThrowsExactly<OperationCanceledException>(() => engine.RunWalkForward(_home, _ => {}));
        }
        var second = engine.RunWalkForward(_home, _ => {});
        Assert.AreEqual(first.Windows[0].Candidate,second.Windows[0].Candidate);
        Assert.AreEqual(first.Windows[0].Training,second.Windows[0].Training);
        Assert.AreNotEqual(first.Windows[0].Test,second.Windows[0].Test);

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        await using var server = builder.Build();
        report::AlgoTrade.ReportViewer.Viewer.Map(server, _home);
        await server.StartAsync();
        using var http = new HttpClient { BaseAddress = new Uri(server.Urls.Single()) };
        var ids = await http.GetFromJsonAsync<string[]>("/walk-forward/runs");
        Assert.AreEqual(2,ids!.Length);
        Assert.AreEqual(second.Id,ids[0]);
        var saved = await http.GetFromJsonAsync<WalkForwardReport>("/walk-forward/run/"+first.Id);
        Assert.AreEqual(first.Windows[1].Test,saved!.Windows[1].Test);
        var csv = await http.GetStringAsync("/walk-forward/run/"+first.Id+"?csv=true");
        Assert.AreEqual(5,csv.Split("\r\n",StringSplitOptions.RemoveEmptyEntries).Length);
        await server.StopAsync();
    }
}
