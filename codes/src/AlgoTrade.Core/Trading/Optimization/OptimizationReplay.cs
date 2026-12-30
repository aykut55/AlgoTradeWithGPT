using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Optimization;

// Arşivden kod yüklenmez. Etkin profil ve mevcut veri ile tek bir aday çalıştırılır.
public static class OptimizationReplay
{
    public static void Save(AppConfig config, string fingerprint, string sourceIdentity, long number,
        double?[] expected, string path, CancellationToken cancellation)
    {
        using var engine = new AlgoTrader(config);
        var read = engine.Settings.ReadData;
        if (read.ReadMode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod)
            engine.LoadData();
        else
        {
            var multi = read.ReadMultipleData;
            var files = engine.ScanFiles(multi.Symbols, multi.Periods);
            var loaded = engine.LoadMultipleData(files);
            if (loaded.Loaded != files.Count) throw new InvalidDataException("Veri dosyaları eksik.");
        }
        if (!engine.IsDataReady) throw new InvalidDataException("Aktif seri bulunamadı.");
        var data = engine.GetData();
        var original = engine.Settings.ForSymbol(engine.SymbolName);
        AppSettings profile;
        Func<IStrategy> factory;
        if (sourceIdentity is ConfirmedOptimization.Identity or ConfirmedOptimization.MultipleIdentity)
            (profile, factory) = ConfirmedOptimization.Prepare(engine, original, cancellation, _ => { },
                sourceIdentity == ConfirmedOptimization.MultipleIdentity);
        else
        {
            profile = OptimizationPlan.PrepareProfile(original);
            factory = engine.StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs);
        }
        var strategy = (StrategyBase)factory();
        var plan = new OptimizationPlan(profile.Optimization, strategy, original.StrategyArgs);
        var results = new OptimizationResults(profile.Optimization, plan.Names, data.Bars);
        var keys = OptimizationStore.Identities(profile, data, strategy.ScriptSource, results, sourceIdentity);
        if ((fingerprint != keys.Compact && fingerprint != keys.Detailed) || number < 1 || number > plan.Total)
            throw new InvalidDataException("Güncel veri, strateji veya ayarlar kayıtla eşleşmiyor.");
        var trader = new SingleTrader { ValidateTrader = profile.ValidateTrader };
        trader.SetData(data);
        trader.SetIndicators(engine.Indicators, engine.GetIndicators);
        string error = plan.Apply(trader, strategy, profile, plan.Values(number));
        if (error.Length > 0) throw new InvalidDataException(error);
        profile = profile with { StrategyArgs = strategy.Arguments, TradeParams = trader.TradeParams, Reports = new ReportSettings(new()) };
        try
        {
            trader.Init();
            for (int i = 0; i < data.Bars.Count; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                trader.Run(i, i == 0, i == data.Bars.Count - 1);
            }
        }
        finally
        {
            trader.Terminate();
        }
        if (!trader.AnalysisCompleted || !results.Read(trader).SequenceEqual(expected))
            throw new InvalidDataException("Metrikler kayıtla eşleşmedi. Özel CSX adımlarını kontrol edin.");
        cancellation.ThrowIfCancellationRequested();
        // Tarama kaydında sanal grup tanımlanır. Tekrarın STB dosyası gerçek hesaba aittir.
        if (sourceIdentity == ConfirmedOptimization.MultipleIdentity)
            profile = profile with { StrategyId = nameof(ConfirmationStrategy), StrategyVersion = "", StrategyVersionName = "" };
        new SingleTraderBinary(trader, profile, cacheable: false).SaveBinary(path);
    }
}
