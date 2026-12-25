using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Trading.Indicators;

// 1. AppConfig.json ve seçili profiller. Yalnızca bu koşum için istediğin satırları aç.
Log("Loading AppConfig and profiles...");
var config = Run.LoadConfig(new
{
    // StrategyConfig = new { Args = new { FastEmaPeriod = 10, SlowEmaPeriod = 40 } },
    // TradeParamsConfig = new { Args = new { Signals = new { GeneralModeIndex = 1 } } },
    // ChartConfig = new { Enabled = 0 },
    // ReportConfig = new { Args = new { Enabled = true, SaveBinary = true } },
});
int updatePercent = Args.TryGetProperty("ProgressEveryPercent", out var frequency) ? frequency.GetInt32() : config.AppSettings.SingleTraderProgressEveryPercent;
if (updatePercent < 1 || updatePercent > 100)
    throw new ArgumentOutOfRangeException("ProgressEveryPercent");

// 2. Her veri okuması için yeni motor. ReadData=false ise menüdeki barları kopyalamadan kullan.
bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
using (var algoTrader = new AlgoTrader(config))
{
    if (!readData)
        Run.Engine.ShareDataWith(algoTrader);
    return Run.WithEngine(algoTrader, ExecuteTrader);
}

TraderSummary[] ExecuteTrader(IWorkflowSession session)
{
    var algoTrader = session.Engine;
    Log(readData ? "Reading data..." : "Using loaded data.");
    if (readData)
        session.ReadData();
    if (RunStop.Check()) return Array.Empty<TraderSummary>();
    if (!algoTrader.IsDataReady)
        throw new InvalidOperationException("Önce menü 1 ile veri oku veya ReadData=true kullan.");

    var data = algoTrader.GetData();
    var profile = algoTrader.Settings.ForSymbol(algoTrader.SymbolName);
    int totalBars = data.Bars.Count;
    Log($"{algoTrader.SymbolName} / {algoTrader.SymbolPeriod} | {profile.StrategyId} {profile.StrategyVersion}");

    Log($"Total Bars : {totalBars}");
    Log($"Start Date : {data.Bars[0].DateTime:yyyy-MM-dd HH:mm:ss}");
    Log($"End Date   : {data.Bars[totalBars - 1].DateTime:yyyy-MM-dd HH:mm:ss}");

    // 3. Göstergeler ortak, strateji ve işlem ayarları her trader için bağımsız.
    var elapsed = System.Diagnostics.Stopwatch.StartNew();
    Log("Creating indicators...");
    IndicatorManager indicators = algoTrader.Indicators;
    Log("Creating strategy...");
    var createStrategy = algoTrader.StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs);
    Log("Creating SingleTrader...");
    var traders = new SingleTrader[algoTrader.Settings.SingleTraderCount];
    for (int index = 0; index < traders.Length; index++)
    {
        var strategy = createStrategy();
        var tradeParams = profile.TradeParams.Copy();

        // 4. Sinyalleri ve modları burada özelleştirebilirsin.
        var signals = tradeParams.Signals;
        // signals.BuyEnabled = true;
        // signals.SellEnabled = true;
        // signals.BuyModeIndex = index;
        // signals.SellModeIndex = index;
        // signals.GeneralModeIndex = 1;

        var trader = new SingleTrader(profile.Reports) { ValidateTrader = profile.ValidateTrader };
        trader.SetData(data);
        trader.SetTradeParams(tradeParams);
        trader.SetIndicators(indicators, algoTrader.GetIndicators);
        trader.SetStrategy(strategy);
        algoTrader.TraderManager.Add(trader);
        traders[index] = trader;
        Log($"Trader {trader.Id} | Buy={signals.BuyModeIndex} Sell={signals.SellModeIndex} General={signals.GeneralModeIndex}");
    }

    // 5. Reset, Init, bar döngüsü ve kapanış.
    int started = 0;
    try
    {
        foreach (var trader in traders)
        {
            trader.Reset();
            Log($"Trader {trader.Id} | Reset() completed.");
        }
        foreach (var trader in traders)
        {
            started++;
            trader.Init();
            Log($"Trader {trader.Id} | Init() completed.");
        }

        Log("Run() started.");
        var progress = new BarProgress(updatePercent, Log);
        for (int i = 0; i < totalBars && !RunStop.AtBoundary(i); i++)
        {
            if (Token.IsCancellationRequested && RunStop.Current == null) Token.ThrowIfCancellationRequested();
            foreach (var trader in traders)
            {
                BeforeBar(trader, i);
                trader.Run(i, i == 0, i == totalBars - 1);
                AfterBar(trader, i);
            }

            progress.Report(i + 1, totalBars);
        }
    }
    finally
    {
        // Terminate tamamlanan koşumun istatistik, performans ve metriklerini hesaplar.
        Log("Terminate() | Finalizing traders...");
        var errors = new List<Exception>();
        for (int i = 0; i < started; i++)
        {
            try { traders[i].Terminate(); }
            catch (Exception error) { errors.Add(error); }
        }
        if (errors.Count > 0) throw new AggregateException(errors);
    }

    if (RunStop.Check()) return Array.Empty<TraderSummary>();

    // 6. Sonuçları incele. Dönüş değerleri LastRun.json içine yazılır.
    elapsed.Stop();
    Log("SingleTrader finished.");
    Log($"Processed Bars   : {traders[0].ProcessedBarCount}");
    Log($"Elapsed Time     : {elapsed.ElapsedMilliseconds} ms");
    var results = new List<TraderSummary>();
    foreach (var trader in traders)
    {
        var metrics = trader.Metrics;
        Log($"SingleTrader #{trader.Id}");
        Log($"Closed Trades    : {trader.TradeHistory.Count}");
        Log($"Total Commission : {metrics.TotalCommission:F2}");
        Log($"Net Profit       : {metrics.NetProfit:F2}");
        Log($"Net Equity       : {metrics.FinalCapital:F2}");
        results.Add(new TraderSummary(trader.Id, algoTrader.SymbolName, algoTrader.SymbolPeriod,
            trader.ProcessedBarCount, trader.TradeHistory.Count, metrics.NetProfit, metrics.TotalReturnPercent,
            metrics.MaximumDrawdownPercent, metrics.TotalCommission, metrics.FinalCapital));
    }

    // 7. STB, CSV/TXT raporları ve grafik. Profil seçimlerine göre tüm işler bitene kadar bekler.
    if (Token.IsCancellationRequested && RunStop.Current == null) Token.ThrowIfCancellationRequested();
    Log($"Outputs | Reports={profile.Reports.Enabled} | SaveBinary={profile.Reports.SaveBinary} | Chart={profile.ChartSettings.Enabled}");
    session.Publish(traders);
    if (!RunStop.Check()) Log("Output processing completed.");
    return results.ToArray();
}

// 8. Özel denemeler için bu iki fonksiyonun gövdesini düzenle.
void BeforeBar(SingleTrader trader, int i)
{
    // Örnek: if (i == 500) trader.Signals.GeneralModeIndex = 1;
}

void AfterBar(SingleTrader trader, int i)
{
    // Örnek: if (i == 500) Log($"Bar {i} | Sinyal={trader.LastSignal}");
}
