using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;
using System.IO;

ChildSummary[] RunConfirmed(bool multiple)
{
    // 1. Menü ve script aynı profilleri ve ScriptConfig.Args ayarlarını kullanır.
    var config = Run.LoadConfig(new { });
    bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
    int step = Args.TryGetProperty("ProgressEveryPercent", out var frequency)
        ? frequency.GetInt32() : config.AppSettings.SingleTraderProgressEveryPercent;
    var progress = new BarProgress(step, Log);
    var settings = AppConfigLoader.LoadConfirmedTrader(Path.Combine(Run.Home, "inputs/configs/appConfig/AppConfig.json"));

    // 2. Yeni motor, istenirse menüde daha önce yüklenmiş barları paylaşır.
    using (var engine = new AlgoTrader(config))
    {
        if (!readData)
        {
            if (!Run.Engine.IsDataReady)
                throw new InvalidOperationException("Önce [1] ile veri okuyun veya ReadData=true kullanın.");
            Run.Engine.ShareDataWith(engine);
        }
        return Run.WithEngine(engine, ExecuteConfirmed);
    }

    ChildSummary[] ExecuteConfirmed(IWorkflowSession session)
    {
        var engine = session.Engine;
        Log(readData ? "[Teyit] Veri okunuyor..." : "[Teyit] Yüklü veri kullanılıyor.");
        if (readData)
            session.ReadData();
        Token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException();

        // 3. Sanal hesap seçili stratejiyi, gerçek hesap ConfirmationStrategy'yi çalıştırır.
        var bars = engine.GetData().Bars;
        if (bars.Count == 0) throw new InvalidOperationException("Teyit için bar bulunamadı.");
        ConfirmedTrader pair = multiple
            ? new ConfirmedMultipleTrader(engine, settings)
            : new ConfirmedTrader(engine, settings);
        Log($"[Teyit] {engine.SymbolName} · {engine.SymbolPeriod} · {bars.Count} bar");
        Log($"[Teyit] {bars[0].DateTime:yyyy-MM-dd HH:mm} – {bars[bars.Count - 1].DateTime:yyyy-MM-dd HH:mm}");
        if (pair is ConfirmedMultipleTrader confirmed)
        {
            Log($"[Sanal] #{pair.Virtual.Id} · MainTrader · {confirmed.Group.Name} · {confirmed.Group.Children.Count} strateji");
            foreach (var child in confirmed.Group.Results)
                Log($"[Çocuk] {child.Id} · {child.Name}");
        }
        else
            Log($"[Sanal] #{pair.Virtual.Id} · {pair.Virtual.Strategy.GetType().Name}");
        Log($"[Gerçek] #{pair.Actual.Id} · {pair.Actual.Strategy.GetType().Name}");
        LogRules("AL", settings.Buy);
        LogRules("SAT", settings.Sell);

        // 4. Her barda önce sanal hesap, sonra teyitli hesap işlenir.
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        string root = Path.Combine(session.Home, "outputs/logs", pair.OutputName);

        // 5. Grafik açılmadan önce sonuçları yaz. İki özet LastRun.json içine döner.
        ChildSummary Summary(string name, SingleTrader trader)
        {
            var metrics = trader.Metrics;
            Log($"[{name}] {trader.TradeHistory.Count} kapalı işlem · Komisyon {metrics.TotalCommission:N2} · Net {metrics.NetProfit:N2}");
            return new ChildSummary(name, name, new TraderSummary(trader.Id, engine.SymbolName, engine.SymbolPeriod,
                trader.ProcessedBarCount, trader.TradeHistory.Count, metrics.NetProfit, metrics.TotalReturnPercent,
                metrics.MaximumDrawdownPercent, metrics.TotalCommission, metrics.FinalCapital));
        }
        ChildSummary[] results = Array.Empty<ChildSummary>();
        pair.Run(root, Token, progress, startWriting =>
        {
            elapsed.Stop();
            results = new[] { Summary("Sanal", pair.Virtual), Summary("Gerçek", pair.Actual) };
            Log($"[Teyit] Net fark {pair.Actual.Metrics.NetProfit - pair.Virtual.Metrics.NetProfit:N2} · Hesaplama {elapsed.ElapsedMilliseconds} ms");
            session.ConfirmedChart(pair, startWriting);
        }, Log);
        return results;
    }

    void LogRules(string side, EntryRules rules)
    {
        string Threshold(MovementThreshold threshold) =>
            threshold.Match + " (" + string.Join(", ", threshold.Rules.Select(r => FormattableString.Invariant($"{r.Value} {r.Unit}"))) + ")";
        string wait = rules.MaxWaitMinutes > 0 ? $"{rules.MaxWaitMinutes} dakika"
            : rules.MaxWaitBars > 0 ? $"{rules.MaxWaitBars} bar" : "sınırsız";
        Log($"[{side}] {rules.Trigger} · Zarar eşiği {Threshold(rules.LossConfirmationThreshold)} · Kâr eşiği {Threshold(rules.ProfitConfirmationThreshold)} · Bekleme {wait}");
    }
}
