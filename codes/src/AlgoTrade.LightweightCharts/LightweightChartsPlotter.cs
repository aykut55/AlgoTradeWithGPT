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

public sealed class LightweightChartsPlotter
{
    private readonly Dictionary<(string Symbol, string Period), LoadedStockData> series = new();
    private readonly Dictionary<string, string> markets = new();

    private readonly LightweightChartsSettings settings;
    private string defaultPeriod = "";

    private readonly AlgoTrader? source;
    private int running;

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

    public void AddMultiple(AlgoTrader trader)
    {
        var settings = trader.Settings.ReadData.ReadMultipleData;
        defaultPeriod = settings.DefaultPeriod;
        // Grafik ilk katalog kaydıyla açılır.
        foreach (var symbol in settings.Symbols.OrderByDescending(s => s == settings.DefaultSymbol))
        {
            foreach (var period in settings.Periods)
                Add(trader.GetData(symbol, period));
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
            indicators = series.Where(item => item.Key.Symbol == pair.Key && analyses.ContainsKey(item.Value))
                .ToDictionary(item => item.Key.Period, item => new
                {
                    strategyName = analyses[item.Value].StrategyName,
                    canRun = source != null && analyses[item.Value].StrategyName == "SimpleStrategy",
                    firstSignalBarIndex = FirstSignalBar(pair.Key),
                    names = analyses[item.Value].PlotIndicators.Keys.ToArray()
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

    private int FirstSignalBar(string symbol)
    {
        int index = 0;
        if (source != null)
        {
            var args = source.Settings.ForSymbol(symbol).StrategyArgs;
            if (args.ValueKind == JsonValueKind.Object && args.TryGetProperty("FirstSignalBarIndex", out var value))
                index = value.GetInt32();
        }
        return index;
    }

    private sealed record Selection(string Method, int Period)
    {
        public bool Valid => Method is "EMA" or "SMA" or "WMA" && Period is >= 1 and <= 10000;
    }

    private async Task RerunAsync(HttpContext context)
    {
        var request = context.Request;
        var response = context.Response;
        var key = (request.Query["symbol"].ToString(), request.Query["tf"].ToString());
        if (source == null || request.Headers.Origin != "http://" + request.Host ||
            !request.HasJsonContentType() || request.ContentLength is null or > 2048)
            response.StatusCode = 403;
        else if (!series.TryGetValue(key, out var data) || !analyses.TryGetValue(data, out var original) ||
                 original.StrategyName != "SimpleStrategy")
            response.StatusCode = 404;
        else if (Interlocked.Exchange(ref running, 1) != 0)
            response.StatusCode = 409;
        else
        {
            try
            {
                var selection = await request.ReadFromJsonAsync<Selection[]>();
                int firstBar = FirstSignalBar(key.Item1);
                if (request.Query.TryGetValue("firstSignalBarIndex", out var input) &&
                    (!int.TryParse(input.ToString(), out firstBar) || firstBar < 0))
                {
                    response.StatusCode = 400;
                    await response.WriteAsync("İlk sinyal barı sıfır veya pozitif bir tam sayı olmalı.");
                }
                else if (selection is not [{ Valid: true } fast, { Valid: true } slow] || fast.Period >= slow.Period)
                {
                    response.StatusCode = 400;
                    await response.WriteAsync("Geçerli iki ortalama seçin. Hızlı periyot yavaş periyottan küçük olmalı.");
                }
                else
                {
                    // İlk koşumun listeleri ve arka planda yazılan raporlar korunur.
                    var profile = source.Settings.ForSymbol(key.Item1);
                    var args = profile.StrategyArgs.ValueKind == JsonValueKind.Object
                        ? profile.StrategyArgs.Deserialize<Dictionary<string, JsonElement>>()!
                        : new Dictionary<string, JsonElement>();
                    args["FirstSignalBarIndex"] = JsonSerializer.SerializeToElement(firstBar);
                    args["FastMaType"] = JsonSerializer.SerializeToElement(fast.Method);
                    args["SlowMaType"] = JsonSerializer.SerializeToElement(slow.Method);
                    args["FastEmaPeriod"] = JsonSerializer.SerializeToElement(fast.Period);
                    args["SlowEmaPeriod"] = JsonSerializer.SerializeToElement(slow.Period);
                    var strategy = source.StrategyManager.Load(profile.StrategyFile, JsonSerializer.SerializeToElement(args))();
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
                    engine.Terminate();
                    context.RequestAborted.ThrowIfCancellationRequested();
                    if (!trader.AnalysisCompleted || trader.Lists.PlotIndicators.Count != 2)
                        throw new InvalidOperationException("Eksik analiz.");
                    response.Headers["X-Closed"] = trader.TradeHistory.Count.ToString();
                    response.Headers["X-Net-Profit"] = trader.Metrics.NetProfit.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    await ChartFrame.WriteAsync(context, data.Bars, 2, trader.Lists, analysisOnly: true);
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
                Interlocked.Exchange(ref running, 0);
            }
        }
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
