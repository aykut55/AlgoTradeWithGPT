using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace AlgoTrade.LightweightCharts;

public sealed record PeriodAnalysis(TraderLists Lists, int Closed, double NetProfit);

public sealed class LightweightChartsPlotter
{
    private readonly Dictionary<(string Symbol, string Period), LoadedStockData> series = new();
    private readonly Dictionary<string, string> markets = new();

    private readonly LightweightChartsSettings settings;
    private string defaultPeriod = "";
    public Func<string, Task<PeriodAnalysis?>>? WaitForPeriod { get; set; }
    public string ArchiveDirectory { get; set; } = "";
    public string OutputDirectory { get; set; } = "";
    public string ReportDirectory { get; set; } = "";
    private Task pendingReports = Task.CompletedTask;

    private readonly AlgoTrader? source;
    private readonly SemaphoreSlim executionGate = new(1, 1);

    private bool HasPeriodStrategy(string symbol) =>
        source != null && defaultPeriod.Length > 0 &&
        source.Settings.ReadData.ReadMode is ReadMode.SingleSymbolMultiPeriod or ReadMode.MultiSymbolMultiPeriod &&
        series.TryGetValue((symbol, defaultPeriod), out var primary) && analyses.ContainsKey(primary);

    public LightweightChartsPlotter(LightweightChartsSettings settings, AlgoTrader? source = null)
    {
        this.source = source;
        this.settings = settings;
    }

    //Aykut Boorkmark 121 - Sembol ve periyodu grafik kataloğuna ekle.
    public void Add(LoadedStockData data)
    {
        if (data.Bars.Count == 0)
            throw new ArgumentException("Grafik verisi boş.");

        string fullName = data.Metadata["GrafikSembol"];
        int separator = fullName.IndexOf('\'');
        string symbol = fullName[(separator + 1)..];
        string market = separator < 0 ? "" : fullName[..separator];
        string period = StockPeriod.Normalize(data.Metadata["GrafikPeriyot"]);
        if (markets.TryGetValue(symbol, out var previous) && previous != market)
            throw new InvalidDataException($"Birden fazla piyasada aynı sembol bulundu. {symbol}");

        markets[symbol] = market;
        series.Add((symbol, period), data);
    }

    private readonly Dictionary<LoadedStockData, TraderLists> analyses = new(ReferenceEqualityComparer.Instance);

    public void SetAnalysis(LoadedStockData data, TraderLists lists)
    {
        if (lists.BarCount > 0 && lists.DataCount == data.Bars.Count && series.Values.Any(item => ReferenceEquals(item, data)))
            analyses[data] = lists;
    }

    public void AddMultiple(AlgoTrader trader) => AddMultiple(trader, trader.GetData());

    public void AddMultiple(AlgoTrader trader, LoadedStockData primary)
    {
        var original = trader.GetData();
        var settings = trader.Settings.ReadData.ReadMultipleData;
        defaultPeriod = settings.DefaultPeriod;
        // Grafik ilk katalog kaydıyla açılır.
        foreach (var symbol in settings.Symbols.OrderByDescending(s => s == settings.DefaultSymbol))
        {
            foreach (var period in settings.Periods)
            {
                var data = trader.GetData(symbol, period);
                Add(ReferenceEquals(data, original) ? primary : data);
            }
        }
    }

    //Aykut Boorkmark 123 - Grafik sayfası ve veri yollarını hazırla.
    public async Task ShowAsync(bool openBrowser = true, int port = 18765, Action? onStarted = null)
    {
        if (series.Count == 0)
            throw new InvalidOperationException("Grafiğe veri eklenmedi.");

        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(LightweightChartsPlotter).Assembly.GetName().Name,
            ContentRootPath = AppContext.BaseDirectory
        });
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, port));
        await using var server = builder.Build();
        server.Use(async (context, next) =>
        {
            var request = context.Request;
            string host = "127.0.0.1:" + context.Connection.LocalPort;
            string origin = request.Headers.Origin.ToString();
            if (request.Host.Value != host || (origin != "" && origin != "http://" + host) ||
                request.Headers["Sec-Fetch-Site"].ToString() is "cross-site" or "same-site")
            {
                context.Response.StatusCode = 403;
                return;
            }
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
            await next(context);
        });

        var catalog = markets.Select(pair => new
        {
            symbol = pair.Key,
            market = pair.Value,
            defaultPeriod,
            hasAnalysis = analyses.Count > 0,
            periodStrategy = HasPeriodStrategy(pair.Key),
            indicators = series.Where(item => item.Key.Symbol == pair.Key && analyses.ContainsKey(item.Value))
                .ToDictionary(item => item.Key.Period, item => new
                {
                    strategyName = analyses[item.Value].StrategyName,
                    canRun = source != null && analyses[item.Value].StrategyParameters.Count > 0,
                    parameters = analyses[item.Value].StrategyParameters.Select(p => new
                    {
                        p.Key, p.Label, p.Value, p.Min, p.Max, p.Choices, p.AverageIndex,
                        Integer = p.Value is int
                    }).ToArray(),
                    names = analyses[item.Value].PlotIndicators.Keys.ToArray(),
                    plots = analyses[item.Value].PlotSeries.Select(plot => new
                    {
                        panel = plot.Panel,
                        name = plot.Name,
                        signal = plot.IsSignal
                    }).ToArray()
                }),
            periods = series.Keys.Where(k => k.Symbol == pair.Key).Select(k => k.Period)
        });
        string html = Resource("Chart.html")
            .Replace("__CHART_SETTINGS__", JsonSerializer.Serialize(settings))
            .Replace("__CATALOG__", JsonSerializer.Serialize(catalog));
        server.MapGet("/", () => Results.Content(html, "text/html; charset=utf-8"));
        server.MapGet("/symbols", () => Results.Json(markets));
        server.MapGet("/watch", Watch);
        //Aykut Boorkmark 124 - Tarayıcıdaki bar isteklerini WriteBarsAsync ile eşleştir.
        server.MapGet("/bars", WriteBarsAsync);
        server.MapPost("/rerun", RerunAsync);
        server.MapGet("/favicon.ico", () => Results.NoContent());
        foreach (string file in new[] { "chart.js", "chart.css", "vendor/lightweight-charts.js", "vendor/drawing.js" })
        {
            string mime = file.EndsWith(".css") ? "text/css" : "text/javascript";
            string content = Resource(file.Replace('/', '.'));
            server.MapGet("/" + file, () => Results.Content(content, mime + "; charset=utf-8"));
        }

        try
        {
            //Aykut Boorkmark 125 - Sunucuyu dinlemeye başlat.
            await server.StartAsync();
        }
        catch (IOException ex) when (port != 0 && ex.InnerException is AddressInUseException)
        {
            await ShowAsync(openBrowser, port: 0, onStarted: onStarted);
            return;
        }
        try
        {
            string url = server.Urls.Single();
            Console.WriteLine();
            Console.WriteLine($"Grafik {url}");
            if (openBrowser)
                //Aykut Boorkmark 126 - OpenBrowser etkinse tarayıcıyı aç.
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

            Console.WriteLine("Grafiği kapatmak için Enter tuşuna basın.");
            onStarted?.Invoke();
            //Aykut Boorkmark 127 - Enter beklenirken tarayıcı bar isteği gönderebilir.
            await Console.In.ReadLineAsync(server.Lifetime.ApplicationStopping);
        }
        catch (OperationCanceledException) when (server.Lifetime.ApplicationStopping.IsCancellationRequested)
        {
        }
        finally
        {
            //Aykut Boorkmark 131 - Enter sonrasında sunucuyu durdur.
            await server.StopAsync();
            await pendingReports;
        }
    }

    private static string Resource(string name)
    {
        using var stream = typeof(LightweightChartsPlotter).Assembly
            .GetManifestResourceStream("AlgoTrade.LightweightCharts.Web." + name)
            ?? throw new FileNotFoundException(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    //Aykut Boorkmark 128 - Tarayıcı /bars istediğinde ilgili seriyi bul.
    private async Task WriteBarsAsync(HttpContext context)
    {
        var query = context.Request.Query;
        var key = (query["symbol"].ToString(), query["tf"].ToString());
        if (!series.TryGetValue(key, out var data))
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("Bu sembol ve periyot bellekte yok.");
            return;
        }

        //Aykut Boorkmark 129 - Seriyi grafik yanıtına dönüştür.
        analyses.TryGetValue(data, out var lists);
        await ChartFrame.WriteAsync(context, data.Bars, markets[key.Item1] == "CRP" ? 8 : 2, lists);
    }

    private async Task RerunAsync(HttpContext context)
    {
        var request = context.Request;
        var response = context.Response;
        var key = (request.Query["symbol"].ToString(), request.Query["tf"].ToString());
        if (source == null || request.Headers.Origin != "http://" + request.Host ||
            !request.HasJsonContentType() || request.ContentLength is null or > 2048)
            response.StatusCode = 403;
        else if (!series.TryGetValue(key, out var data) ||
                 (!analyses.TryGetValue(data, out var original) &&
                  (!HasPeriodStrategy(key.Item1) || !analyses.TryGetValue(series[(key.Item1, defaultPeriod)], out original))))
            response.StatusCode = 404;
        else
        {
            await executionGate.WaitAsync(context.RequestAborted);
            try
            {
                var selection = await request.ReadFromJsonAsync<Dictionary<string, JsonElement>>();
                var parameters = original.StrategyParameters;
                bool defaults = request.Query["defaults"] == "1" && HasPeriodStrategy(key.Item1);
                if (defaults)
                    selection = parameters.ToDictionary(p => p.Key, p => JsonSerializer.SerializeToElement(p.Value));
                if (selection == null || selection.Count != parameters.Count ||
                    parameters.Any(p => !selection.TryGetValue(p.Key, out var value) || !p.Accepts(value)))
                {
                    response.StatusCode = 400;
                    await response.WriteAsync("Strateji parametreleri eksik veya geçersiz.");
                }
                else
                {
                    // Yalnızca stratejinin bildirdiği alanları bu koşumun kopyasında değiştir.
                    var profile = source.Settings.ForSymbol(key.Item1);
                    // Yalnız varsayılan parametrelerle periyot seçimi arşivi kullanır.
                    // Açıkça yeniden hesapla denildiğinde her zaman stratejiye git.
                    var prepared = defaults && WaitForPeriod != null
                        ? await WaitForPeriod(key.Item2).WaitAsync(context.RequestAborted) : null;
                    var saved = defaults && prepared == null ? RunCache.Find(ArchiveDirectory, data, profile) : null;
                    if (prepared != null)
                    {
                        response.Headers["X-Run-Source"] = "memory";
                        response.Headers["X-Closed"] = prepared.Closed.ToString();
                        response.Headers["X-Net-Profit"] = prepared.NetProfit.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        await ChartFrame.WriteAsync(context, data.Bars, 2, prepared.Lists, analysisOnly: true);
                    }
                    else if (saved != null && saved.Lists.BarCount == data.Bars.Count &&
                        saved.Lists.PlotIndicators.Keys.SequenceEqual(original.PlotIndicators.Keys) &&
                        saved.Lists.PlotSeries.Select(p => (p.Panel, p.Name, p.IsSignal))
                            .SequenceEqual(original.PlotSeries.Select(p => (p.Panel, p.Name, p.IsSignal))))
                    {
                        response.Headers["X-Run-Source"] = "archive";
                        response.Headers["X-Closed"] = saved.Results.GetProperty("Statistics").GetProperty("All")
                            .GetProperty("TotalTrades").GetRawText();
                        response.Headers["X-Net-Profit"] = saved.Results.GetProperty("Metrics").GetProperty("NetProfit").GetRawText();
                        await ChartFrame.WriteAsync(context, data.Bars, 2, saved.Lists, analysisOnly: true);
                    }
                    else
                    {
                        response.Headers["X-Run-Source"] = "strategy";
                        var args = profile.StrategyArgs.ValueKind == JsonValueKind.Object
                            ? profile.StrategyArgs.Deserialize<Dictionary<string, JsonElement>>()!
                            : new Dictionary<string, JsonElement>();
                        foreach (var parameter in parameters)
                            args[parameter.Key] = selection[parameter.Key];
                        // Özel parametreler yalnızca bu koşuma ve onun arşivine aittir.
                        if (!defaults)
                            profile = profile with { StrategyArgs = JsonSerializer.SerializeToElement(args) };
                        var strategy = source.StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs)();
                        if (!strategy.IsValidParameterCombination())
                            throw new ArgumentException("Geçersiz strateji parametreleri.");

                        using var engine = new AlgoTrader();
                        engine.SetData(data);
                        var trader = engine.TraderManager.CreateSingleTrader();
                        engine.Configure((bars, _) =>
                        {
                            trader.SetData(bars);
                            trader.SetTradeParams(profile.TradeParams.Copy());
                            trader.SetStrategy(strategy);
                        });
                        engine.Reset();
                        engine.Init();
                        engine.Run(context.RequestAborted);
                        // Terminate öncesinde veri ve strateji bağlantıları hâlâ geçerli.
                        var output = PrepareChartOutput(trader, profile, key.Item1, key.Item2, defaults);
                        engine.Terminate();
                        context.RequestAborted.ThrowIfCancellationRequested();
                        if (!trader.AnalysisCompleted || trader.Lists.PlotIndicators.Count != original.PlotIndicators.Count ||
                            (defaults && !trader.Lists.PlotIndicators.Keys.SequenceEqual(original.PlotIndicators.Keys)) ||
                            !trader.Lists.PlotSeries.Select(p => (p.Panel, p.Name, p.IsSignal))
                                .SequenceEqual(original.PlotSeries.Select(p => (p.Panel, p.Name, p.IsSignal))))
                            throw new InvalidOperationException("Koşumun grafik serileri değişti. Grafiği yeniden açın.");
                        if (output != null)
                        {
                            await pendingReports;
                            context.RequestAborted.ThrowIfCancellationRequested();
                            output.Save();
                            if (output.Reports != null)
                                pendingReports = Task.Run(output.WriteReports);
                        }
                        response.Headers["X-Closed"] = trader.TradeHistory.Count.ToString();
                        response.Headers["X-Net-Profit"] = trader.Metrics.NetProfit.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        await ChartFrame.WriteAsync(context, data.Bars, 2, trader.Lists, analysisOnly: true);
                    }
                }
            }
            catch (Exception ex) when (!response.HasStarted && !context.RequestAborted.IsCancellationRequested)
            {
                Console.Error.WriteLine($"SingleTrader: {ex.Message}");
                response.StatusCode = ex is JsonException or ArgumentException ? 400 : 500;
                await response.WriteAsync("Koşum tamamlanamadı. Parametreleri ve konsol kaydını kontrol edin.");
            }
            finally
            {
                executionGate.Release();
            }
        }
    }

    private sealed record ChartOutput(Action Save, Action? Reports)
    {
        public void WriteReports()
        {
            try
            {
                if (Reports != null)
                    Reports();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Grafik raporu yazılamadı: {ex.Message}");
            }
        }
    }

    private ChartOutput? PrepareChartOutput(SingleTrader trader, AppSettings profile, string symbol, string period, bool defaults)
    {
        var options = settings.StrategyExecution;
        var reports = profile.Reports;
        bool save = options.SaveBinary && reports.SaveBinary && OutputDirectory.Length > 0 && ArchiveDirectory.Length > 0;
        bool write = options.WriteReports && reports.HasReports && ReportDirectory.Length > 0;
        ChartOutput output = null!;
        if (save || write)
        {
            // Yollar yalnızca katalogda bulunan, güvenli sembol ve periyot adlarından oluşur.
            foreach (var name in new[] { symbol, period })
                if (name.TrimEnd(' ', '.').Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    throw new InvalidDataException("Geçersiz grafik dosya adı.");

            string kind = defaults ? "Chart" : "ChartCustom";
            string file = $"{Path.GetFileNameWithoutExtension(reports.BinaryFileName)}_{kind}_{symbol}_{period}.stb";
            string input = Path.Combine(ArchiveDirectory, file);
            string directory = Path.Combine(ReportDirectory, symbol, period, kind);
            Action persist = () => { };
            if (save)
            {
                var snapshot = new SingleTraderBinary(trader, profile);
                persist = () => snapshot.SaveBinary(Path.Combine(OutputDirectory, file), input);
            }
            Action export = null!;
            if (write)
            {
                if (save && reports.LoadBinary)
                    export = () => SingleTraderBinary.LoadBinary(input).WriteReports(directory, reports);
                else
                    export = trader.PrepareLogExport(directory, reports);
            }
            output = new ChartOutput(persist, export);
        }
        return output;
    }

    private IResult Watch(HttpRequest request)
    {
        var result = new Dictionary<string, object[]>();
        foreach (var symbol in request.Query["symbol"].Take(50))
        {
            if (symbol == null || !series.TryGetValue((symbol, "G"), out var data))
                continue;

            var bars = data.Bars;
            var last = bars[^1];
            double? previous = bars.Count > 1 ? bars[^2].Close : null;
            result[symbol] = [last.Close, JsonSerializer.SerializeToElement(previous),
                last.Size, bars.TakeLast(30).Average(b => b.Size), last.DateTime.ToString("dd.MM.yyyy")];
        }
        return Results.Json(result);
    }
}
