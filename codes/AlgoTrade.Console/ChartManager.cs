using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Trading;
using AlgoTrade.LightweightCharts;

internal sealed class ChartManager
{
    private readonly AlgoTrader trader;

    public bool Enabled { get; }

#nullable disable
    private WeakReference<LoadedStockData> analysisData;
    private TraderLists analysisLists;
#nullable restore

    private string archivePath = "";

    public void SetAnalysis(LoadedStockData data, TraderLists lists, string inputFile)
    {
        analysisData = new WeakReference<LoadedStockData>(data);
        analysisLists = lists;
        archivePath = inputFile;
    }

    //Aykut Boorkmark 018 - Grafik etkinliğini JSON ayarından al.
    public ChartManager(AlgoTrader trader)
    {
        this.trader = trader;
        Enabled = trader.Settings.ChartSettings.Enabled == 1;
    }

    //Aykut Boorkmark 117 - Veriyi ve grafik sağlayıcısını kontrol et.
    public void Show(Action? onStarted = null)
    {
        if (!Enabled)
        {
            Console.WriteLine("Charts are disabled.");
            return;
        }

        if (!trader.IsDataReady)
        {
            Console.WriteLine("Read data first with [1].");
            return;
        }

        var settings = trader.Settings.ForSymbol(trader.SymbolName).ChartSettings;
        switch (settings.Provider)
        {
            case "LightweightCharts":
                //Aykut Boorkmark 118 - LightweightCharts sağlayıcısını çalıştır.
                ShowLightweightCharts(settings.Charts.LightweightCharts, onStarted);
                break;
            default:
                throw new NotSupportedException($"Unsupported chart provider: {settings.Provider}");
        }
    }

    //Aykut Boorkmark 119 - Grafik nesnesini oluştur.
    private void ShowLightweightCharts(LightweightChartsSettings settings, Action? onStarted)
    {
        var chart = new LightweightChartsPlotter(settings, trader);
        var mode = trader.Settings.ReadData.ReadMode;
        var primary = trader.GetData();
        if (analysisData != null && analysisData.TryGetTarget(out var data) && ReferenceEquals(data, primary))
        {
            var lists = analysisLists;
            if (archivePath.Length > 0)
            {
                Console.WriteLine($"Loading binary: {archivePath}");
                var run = SingleTraderBinary.LoadBinary(archivePath);
                primary = run.Data;
                lists = run.Lists;
            }
            if (mode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod)
                chart.Add(primary);
            else
                chart.AddMultiple(trader, primary);
            chart.SetAnalysis(primary, lists);
        }
        else if (mode is ReadMode.SingleData or ReadMode.SingleSymbolSinglePeriod)
            chart.Add(primary);
        else
            chart.AddMultiple(trader);

        //Aykut Boorkmark 122 - Yerel sunucuyu başlat ve kapanmasını bekle.
        chart.ShowAsync(settings.OpenBrowser == 1, onStarted: onStarted).GetAwaiter().GetResult();
    }
}
