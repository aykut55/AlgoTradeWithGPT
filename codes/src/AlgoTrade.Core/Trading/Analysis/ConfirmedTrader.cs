using System.Text.Json;
using System.Text.Json.Serialization;
using AlgoTrade.Core.Trading.Reports;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ConfirmedSettings(int Id, EntryRules Buy, EntryRules Sell);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EntryRules(string Trigger, MovementThreshold LossConfirmationThreshold, MovementThreshold ProfitConfirmationThreshold,
    int MaxWaitBars = 12, int MaxWaitMinutes = 0)
{
    internal void Validate()
    {
        if (MaxWaitBars < 0 || MaxWaitMinutes < 0 || Trigger is not ("Both" or "LossOnly" or "ProfitOnly"))
            throw new InvalidDataException("ConfirmedTraderConfig Trigger / MaxWaitBars / MaxWaitMinutes");
        LossConfirmationThreshold.Validate();
        ProfitConfirmationThreshold.Validate();
    }
}

public class ConfirmedTrader
{
    private readonly Trader source;
    public string RunId { get; private set; } = "";
    public virtual string OutputName => "confirmedTrader";
    public MultipleTraderReport? GroupReport { get; private set; }
    public SingleTrader Virtual { get; }
    public SingleTrader Actual { get; }
    public sbyte[] Waiting { get; }
    internal ConfirmedSettings Settings { get; }
    private readonly ConfirmationStrategy confirmation;
    private readonly AlgoTrade.Core.Configuration.AppSettings profile;

    public ConfirmedTrader(AlgoTrader engine, ConfirmedSettings settings)
        : this(engine, settings, CreateVirtual(engine, engine.Settings.ForSymbol(engine.SymbolName)))
    {
    }

    private protected ConfirmedTrader(AlgoTrader engine, ConfirmedSettings settings, Trader source)
    {
        this.source = source;
        Settings = settings;
        profile = engine.Settings.ForSymbol(engine.SymbolName);
        var data = engine.GetData();
        Waiting = new sbyte[data.Bars.Count];
        Virtual = source is MultipleTrader group ? group.MainTrader : (SingleTrader)source;
        profile = profile with { TradeParams = Virtual.TradeParams, Reports = Virtual.Reports };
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

    public void Run(string root, CancellationToken token, BarProgress? progress = null,
        Action<Action>? showChart = null, Action<string>? log = null)
    {
        GroupReport = null;
        Array.Clear(Waiting);
        using var output = new RunOutput(root, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}");
        RunId = output.RunId;
        Directory.CreateDirectory(output.Pending);
        var format = new AnalysisSettings { Logs = new() { ["Bars"] = ["Csv"] } };
        using (var barsLog = new AnalysisLog(output.Pending, format, "Bars",
            "Bar Time Close VirtualSide State Target ActualSide VirtualPnLPercent ActualPnLPercent VirtualPnL ActualPnL VirtualRealizedPercent ActualRealizedPercent VirtualRealized ActualRealized " +
            "VirtualNetReturn ActualNetReturn VirtualNetReturnPercent ActualNetReturnPercent " +
            "VirtualGrossReturn ActualGrossReturn VirtualGrossReturnPercent ActualGrossReturnPercent"))
        {
            source.Reset();
            Actual.Reset();
            try
            {
                source.Init();
                Actual.Init();
                try
                {
                    for (int i = 0; i < Waiting.Length; i++)
                    {
                        if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
                        token.ThrowIfCancellationRequested();
                        source.Run(i, i == 0, i == Waiting.Length - 1);
                        Actual.RunOneStep(i);
                        Waiting[i] = Actual.Position.IsOpen ? (sbyte)0 : confirmation.Waiting;
                        var bar = Virtual.Data.Bars[i];
                        var v = Virtual.Lists;
                        var a = Actual.Lists;
                        barsLog.Write(i, bar.DateTime, bar.Close, Virtual.Position.Type, confirmation.State, confirmation.Target, Actual.Position.Type,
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
            finally { source.Terminate(); }
        }
        token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException();
        if (source is MultipleTrader group)
            GroupReport = new MultipleTraderReport(Virtual.Data, group);
        Actual.Lists.PlotIndicators = Virtual.Lists.PlotIndicators;
        Actual.Lists.PlotSeries = Virtual.Lists.PlotSeries;

        void Publish()
        {
            long started = Environment.TickCount64;
            log?.Invoke("[Teyit] Raporlar ve koşum dosyaları hazırlanıyor...");
            try
            {
                int step = progress != null ? progress.EveryPercent : profile.SingleTraderProgressEveryPercent;
                var files = new ConfirmedFileProgress(output.Pending, step, log, token);
                files.Write(["Config.json"], _ =>
                    File.WriteAllText(Path.Combine(output.Pending, "Config.json"), JsonSerializer.Serialize(Settings) + "\r\n"));
                void ExportSignals(SingleTrader account, string folder)
                {
                    if (account.Reports.ExportSignals)
                    {
                        var save = account.PrepareSignalExport(Path.Combine(output.Pending, folder));
                        files.Write([Path.Combine(folder, "Signals.csv")], _ => save());
                    }
                }
                ExportSignals(Virtual, "Virtual");
                ExportSignals(Actual, "Actual");
                if (source is MultipleTrader multiple)
                    for (int i = 0; i < multiple.Children.Count; i++)
                        ExportSignals(multiple.Children[i], Path.Combine("Children", multiple.Results[i].Id));
                if (profile.Reports.SaveBinary)
                    ConfirmedArchive.Save(output.Pending, this, profile, files);
                if (GroupReport != null)
                {
                    string[] names = new[] { profile.Reports.MultipleTraderListsCsv, profile.Reports.MultipleTraderListsTxt }
                        .Where(name => name.Length > 0).ToArray();
                    if (names.Length > 0)
                        files.Write(names, bars => GroupReport.Save(output.Pending, profile.Reports, bars));
                }
                token.ThrowIfCancellationRequested();
                if (RunStop.Check()) throw new OperationCanceledException();
                output.Publish();
                log?.Invoke($"[Teyit] Dosyalar hazır · {Environment.TickCount64 - started} ms · {output.Current}");
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                log?.Invoke($"[Teyit] Dosyalar yazılamadı · {error.Message}");
                throw;
            }
        }

        // Grafik sunucusu hazır olduğunda başlat. Grafik kapalıysa veya başlatılamazsa
        // aynı çıktıyı burada tamamla. Yazıcı bitmeden RunOutput serbest bırakılmaz.
        Task writing = Task.CompletedTask;
        bool startedWriting = false;
        void StartWriting()
        {
            if (!startedWriting)
            {
                startedWriting = true;
                writing = Task.Run(Publish);
            }
        }

        try
        {
            if (showChart != null)
                showChart(StartWriting);
        }
        finally
        {
            if (startedWriting)
                writing.GetAwaiter().GetResult();
            else
                Publish();
        }
    }
}
