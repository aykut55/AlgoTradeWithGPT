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

    public LightweightChartsPlotter(LightweightChartsSettings settings)
    {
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
