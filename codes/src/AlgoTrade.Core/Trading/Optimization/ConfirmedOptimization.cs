using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Optimization;

internal sealed record ConfirmationReference(double Profit, double ReturnPercent, int Count,
    Dictionary<string, double?> Metrics, double Capital, double[] Net, double[] Gross, string Side, string[] CustomFields)
{
    internal static int Entries(SingleTrader trader) => trader.TradeHistory.Count + (trader.Position.IsOpen ? 1 : 0);

    internal static ConfirmationReference From(SingleTrader trader, OptimizationSettings options)
    {
        var lists = trader.Lists;
        int count = options.SaveReturnCurves ? Math.Min(lists.BarCount, options.ReturnCurveSampleCount) : 0;
        var net = new double[count];
        var gross = new double[count];
        for (int i = 0; i < count; i++)
        {
            int bar = lists.FirstBarIndex + (int)((long)i * (lists.BarCount - 1) / Math.Max(1, count - 1));
            gross[i] = lists.GrossReturnAmountList[bar];
            net[i] = gross[i] - lists.TotalCommissionAmountList[bar];
        }
        var metrics = options.ResultFields.ToDictionary(key => key, key => OptimizationResults.Resolve(key)(trader));
        return new(trader.Metrics.NetProfit, trader.Metrics.TotalReturnPercent, Entries(trader),
            metrics, lists.InitialCapital, net, gross, options.Side, options.CustomFields);
    }
}

// Sanal hesabı yalnız hazırlıkta çalıştır. İşçiler aynı bar dizisini okur, kendi teyit durumlarını tutar.
internal static class ConfirmedOptimization
{
    internal const string Identity = "ConfirmedTrader:v1";
    internal const string MultipleIdentity = "ConfirmedMultipleTrader:v1";

    // Continue ve Viewer tekrarında bileşke, etkin çocuklar ve işlem kuralları aynı olmalı.
    private static AppSettings GroupProfile(MultipleTraderProfile setup, MultipleTrader group,
        AppSettings original, Dictionary<string, byte[]> files)
    {
        var children = setup.Children.Select((child, index) =>
        {
            var strategy = (StrategyBase)group.Children[index].Strategy;
            byte[] source = System.Text.Encoding.UTF8.GetBytes(strategy.ScriptSource);
            files[$"Child_{index + 1}_{Path.GetFileName(child.File)}"] = source;
            return new
            {
                child.Id, child.Name, child.StrategyId, child.Version, child.Arguments, child.Account.Parameters,
                SourceHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(source))
            };
        }).ToArray();
        return original with
        {
            StrategyFile = setup.ConsensusFile,
            StrategyId = "MultipleTrader",
            StrategyVersion = setup.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),
            StrategyVersionName = setup.Name,
            StrategyArgs = JsonSerializer.SerializeToElement(new
            {
                setup.Id, setup.Name, setup.ConsensusArgs, setup.ReEntry, Children = children
            }),
            TradeParams = group.MainTrader.TradeParams,
            Reports = group.MainTrader.Reports
        };
    }

    internal static (AppSettings Profile, Func<IStrategy> Factory) Prepare(AlgoTrader engine,
        AppSettings original, CancellationToken token, Action<string> progress, bool multiple = false)
    {
        var files = new Dictionary<string, byte[]>();
        var options = AppConfigLoader.ReadConfirmedOptimization(original, files, multiple);
        var rules = AppConfigLoader.LoadConfirmedTrader(original.ConfigPath);
        string name = original.ConfigLinks["ConfirmedTraderConfig"].GetProperty("File").GetString()!;
        files[name] = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(original.ConfigPath)!, name));
        foreach (var file in original.ConfigFiles)
            files.TryAdd(file.Key, file.Value);

        var bars = engine.GetData().Bars;
        var frames = new ConfirmationStrategy.Frame[bars.Count];
        Trader runner;
        SingleTrader source;
        string script;
        if (multiple)
        {
            var snapshot = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            var setup = AppConfigLoader.ReadMultipleTrader(original, engine.SymbolName, snapshot);
            foreach (var (path, content) in snapshot)
                files[Path.GetFileName(path)] = content;
            progress($"[Confirmed MultipleTrader OPT] {setup.Name} · {setup.Children.Count} strateji · {options.Side} · Sanal hesap hazırlanıyor ({bars.Count} bar)");
            var group = new MultipleTrader();
            group.Configure(engine, setup);
            original = GroupProfile(setup, group, original, files);
            script = File.ReadAllText(setup.ConsensusFile);
            runner = group;
            source = group.MainTrader;
        }
        else
        {
            progress($"[Teyit OPT] {original.StrategyId} · {options.Side} · Sanal hesap hazırlanıyor ({bars.Count} bar)");
            source = ConfirmedTrader.CreateVirtual(engine, original);
            script = ((StrategyBase)source.Strategy).ScriptSource;
            runner = source;
        }
        var preparation = new BarProgress(original.SingleTraderProgressEveryPercent, line => progress($"[Sanal] {line}"));
        source.SuppressSignalExport = true;
        if (runner is MultipleTrader batch)
            foreach (var child in batch.Children) child.SuppressSignalExport = true;
        runner.Reset();
        try
        {
            runner.Init();
            for (int i = 0; i < frames.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
                runner.Run(i, i == 0, i == frames.Length - 1);
                frames[i] = ConfirmationStrategy.Capture(source);
                if (multiple) preparation.Report(i + 1, frames.Length);
            }
        }
        finally { runner.Terminate(); }
        if (!source.AnalysisCompleted) throw new InvalidDataException("Sanal koşum tamamlanamadı.");
        var reference = ConfirmationReference.From(source, options);
        progress(FormattableString.Invariant($"[Sanal] Net PnL {reference.Profit:F2} · Getiri %{reference.ReturnPercent:F2} · Giriş {reference.Count}"));
        runner.ReleaseRunData();

        var trade = original.TradeParams.Copy();
        ConfirmedTrader.ConfigureActual(trade);
        var profile = original with
        {
            ConfigFiles = files,
            TradeParams = trade,
            StrategyArgs = JsonSerializer.SerializeToElement(new
            {
                VirtualArgs = original.StrategyArgs, VirtualTrade = original.TradeParams, Confirmation = rules, options.Side
            }),
            Optimization = options with { Reference = reference }
        };
        ConfirmationStrategy.Frame Read(int i) => frames[i];
        IStrategy Factory() => new ConfirmationStrategy(bars, rules, Read) { ScriptSource = script, Reference = reference };
        return (profile, Factory);
    }
}
