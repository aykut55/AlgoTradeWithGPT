using AlgoTrade.Core.Trading.Traders;

// 1. Varsayılan profil AppConfig.json içinden gelir. Örnek alanları ihtiyacına göre aç.
var config = Run.LoadConfig(new
{
    // OptimizationConfig = new { Args = new {
    //     OptimizationFrom = 1, OptimizationTo = 10,
    //     FixedTradeParams = new Dictionary<string, int> { ["Signals.GeneralModeIndex"] = 1 },
    //     StrategyParameters = new {
    //         FastEmaPeriod = new { Min = 5, Max = 200, Step = 5 },
    //         SlowEmaPeriod = new { Min = 5, Max = 200, Step = 5 }
    //     }
    // } },
    // ChartConfig = new { Enabled = 0 },
});
bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
string startMode = Args.TryGetProperty("StartMode", out var mode) ? mode.GetString() : "";

// 2. Ayrı motor aç veya menüde önceden okunmuş veriyi kullan.
using (var algoTrader = new AlgoTrader(config))
{
    if (!readData)
        Run.Engine.ShareDataWith(algoTrader);
    return Run.WithEngine(algoTrader, ExecuteOptimization);
}

OptimizationSummary ExecuteOptimization(IWorkflowSession session)
{
    if (readData)
        Log($"Data: {session.ReadData()}");
    if (RunStop.Check()) return new OptimizationSummary(0, 0, 0, 0, 0, 0, "", "Stopped");
    var engine = session.Engine;
    if (!engine.IsDataReady)
        throw new InvalidOperationException("Önce veri oku veya ReadData=true kullan.");
    var profile = engine.Settings.ForSymbol(engine.SymbolName);
    Log($"{engine.SymbolName} / {engine.SymbolPeriod} | {profile.StrategyId} {profile.StrategyVersion}");

    // 3. Motor planı ve kayıt dosyalarını açar. İlk numarayı New/Auto/Continue belirler.
    var result = session.Optimize(startMode, SourceIdentity, range =>
    {
        Log($"Running [{range.First}-{range.Last}]");
        for (long number = range.First; number <= range.Last && !RunStop.Check(); number++)
        {
            if (Token.IsCancellationRequested && RunStop.Current == null) Token.ThrowIfCancellationRequested();
            // Aynı trader kullanılır. Motor parametreleri bağlar, Reset yapar ve geçersiz adayı Skipped yazar.
            range.Evaluate(number, RunCandidate);
            // Bu noktada adayın sonucu ve devam kaydı disktedir.
        }
    });

    // 4. Son sıralama ve dosya kapanışı tamamlandı.
    Log($"Last={result.Last} | Completed={result.Completed} | Skipped={result.Skipped} | Errors={result.Errors}");
    return result;
}

void RunCandidate(SingleTrader trader)
{
    int totalBars = trader.Data.Bars.Count;
    try
    {
        // Parametreler ve strateji bu adaya ait. Sabit ve taranan değerleri yukarıdaki profilden yönet.
        trader.Init();
        for (int i = 0; i < totalBars && !RunStop.AtBoundary(i); i++)
        {
            if (Token.IsCancellationRequested && RunStop.Current == null) Token.ThrowIfCancellationRequested();
            // Bar öncesi özel kod.
            trader.Run(i, i == 0, i == totalBars - 1);
            // Bar sonrası özel kod. Örneğin trader.LastSignal okunabilir.
        }
    }
    finally
    {
        trader.Terminate();
    }
    // Kayıttan önce adayın trader.Metrics ve trader.Statistics değerleri hazır.
}
