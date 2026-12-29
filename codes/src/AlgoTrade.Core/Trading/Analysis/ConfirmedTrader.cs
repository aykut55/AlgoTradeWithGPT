using System.Text.Json;
using System.Text.Json.Serialization;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ConfirmedSettings(int Id, EntryRules Buy, EntryRules Sell);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EntryRules(string Trigger, MovementThreshold Adverse, MovementThreshold Favorable,
    int MaxWaitBars = 12, int MaxWaitMinutes = 0)
{
    internal void Validate()
    {
        if (MaxWaitBars < 0 || MaxWaitMinutes < 0 || Trigger is not ("FirstReached" or "AdverseOnly" or "FavorableOnly"))
            throw new InvalidDataException("ConfirmedTraderConfig Trigger / MaxWaitBars / MaxWaitMinutes");
        Adverse.Validate();
        Favorable.Validate();
    }
}

public sealed class ConfirmedTrader
{
    public SingleTrader Virtual { get; }
    public SingleTrader Actual { get; }
    public sbyte[] Waiting { get; }
    private readonly ConfirmedSettings settings;
    private readonly ConfirmationStrategy confirmation;
    private readonly AlgoTrade.Core.Configuration.AppSettings profile;

    public ConfirmedTrader(AlgoTrader engine, ConfirmedSettings settings)
    {
        this.settings = settings;
        profile = engine.Settings.ForSymbol(engine.SymbolName);
        var data = engine.GetData();
        Waiting = new sbyte[data.Bars.Count];
        Virtual = CreateVirtual(engine, profile);
        Actual = Account(engine, profile);
        confirmation = new ConfirmationStrategy(Virtual, settings);
        Actual.SetStrategy(confirmation);
        ConfigureActual(Actual.TradeParams);
    }

    private static SingleTrader Account(AlgoTrader engine, Configuration.AppSettings profile)
    {
        var trader = new SingleTrader(profile.Reports) { ValidateTrader = profile.ValidateTrader };
        trader.SetData(engine.GetData());
        trader.SetIndicators(engine.Indicators, engine.GetIndicators);
        trader.SetTradeParams(profile.TradeParams.Copy());
        return trader;
    }

    internal static SingleTrader CreateVirtual(AlgoTrader engine, Configuration.AppSettings profile)
    {
        var trader = Account(engine, profile);
        trader.SetStrategy(engine.StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs)());
        return trader;
    }

    internal static void ConfigureActual(TradeParams trade)
    {
        trade.ExitManagementMode = ManagementMode.Central;
        trade.FilterManagementMode = ManagementMode.Central;
    }

    public void Run(string root, CancellationToken token, BarProgress? progress = null)
    {
        Array.Clear(Waiting);
        using var output = new RunOutput(root, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}");
        Directory.CreateDirectory(output.Pending);
        var format = new AnalysisSettings { Logs = new() { ["Bars"] = ["Csv"] } };
        using (var log = new AnalysisLog(output.Pending, format, "Bars",
            "Bar Time Close VirtualSide State Target ActualSide VirtualPnLPercent ActualPnLPercent VirtualPnL ActualPnL VirtualRealizedPercent ActualRealizedPercent VirtualRealized ActualRealized " +
            "VirtualNetReturn ActualNetReturn VirtualNetReturnPercent ActualNetReturnPercent " +
            "VirtualGrossReturn ActualGrossReturn VirtualGrossReturnPercent ActualGrossReturnPercent"))
        {
            Virtual.Reset();
            Actual.Reset();
            Virtual.Init();
            try
            {
                Actual.Init();
                try
                {
                    for (int i = 0; i < Waiting.Length; i++)
                    {
                        if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
                        token.ThrowIfCancellationRequested();
                        Virtual.RunOneStep(i);
                        Actual.RunOneStep(i);
                        Waiting[i] = Actual.Position.IsOpen ? (sbyte)0 : confirmation.Waiting;
                        var bar = Virtual.Data.Bars[i];
                        var v = Virtual.Lists;
                        var a = Actual.Lists;
                        log.Write(i, bar.DateTime, bar.Close, Virtual.Position.Type, confirmation.State, confirmation.Target, Actual.Position.Type,
                            v.GrossUnrealizedProfitPercentList[i], a.GrossUnrealizedProfitPercentList[i],
                            v.GrossUnrealizedProfitAmountList[i], a.GrossUnrealizedProfitAmountList[i],
                            v.GrossRealizedProfitPercentList[i], a.GrossRealizedProfitPercentList[i],
                            v.GrossRealizedProfitAmountList[i], a.GrossRealizedProfitAmountList[i],
                            v.NetReturnAmountList[i], a.NetReturnAmountList[i],
                            v.NetReturnAmountPercentList[i], a.NetReturnAmountPercentList[i],
                            v.GrossReturnAmountList[i], a.GrossReturnAmountList[i],
                            v.GrossReturnAmountPercentList[i], a.GrossReturnAmountPercentList[i]);
                        if (progress != null)
                            progress.Report(i + 1, Waiting.Length);
                    }
                }
                finally { Actual.Terminate(); }
            }
            finally { Virtual.Terminate(); }
        }
        Actual.Lists.PlotIndicators = Virtual.Lists.PlotIndicators;
        Actual.Lists.PlotSeries = Virtual.Lists.PlotSeries;
        File.WriteAllText(Path.Combine(output.Pending, "Config.json"), JsonSerializer.Serialize(settings) + "\r\n");
        if (profile.Reports.Enabled && profile.Reports.SaveBinary)
            ConfirmedArchive.Save(output.Pending, this, profile, token);
        token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException();
        output.Publish();
    }
}
