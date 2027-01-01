using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Trading.Reports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace AlgoTrade.LightweightCharts;

public sealed record PeriodAnalysis(TraderLists Lists, int Closed, double NetProfit,
    Action<string, ReportSettings> WriteReports, string ArchivePath = "");

public sealed class LightweightChartsPlotter
{
    private readonly Dictionary<(string Symbol, string Period), LoadedStockData> series = new();
    private readonly Dictionary<string, string> markets = new();

    private readonly LightweightChartsSettings settings;
    public AlgoTrade.Core.Trading.Analysis.ZigZagChartData? ZigZag { get; init; }
    public bool ZigZagArchive { get; init; }
    private string defaultPeriod = "";
    public Func<string, Task<PeriodAnalysis?>>? WaitForPeriod { get; set; }
    public ConfirmedSeries? Confirmation { get; init; }
    public ReplayPlaylist? Replay { get; init; }
    public MultipleTraderReport? GroupReport { get; init; }
    public IReadOnlyList<ChildSignal> ChildSignals { get; init; } = [];
    public string ArchiveDirectory { get; set; } = "";
    public string OutputDirectory { get; set; } = "";
    public string ReportDirectory { get; set; } = "";
    public ReportSettings? ConfirmedReports { get; init; }
    private ReportSettings? ChartReports => Confirmation == null ? source?.Settings.Reports : ConfirmedReports;
    private Task pendingReports = Task.CompletedTask;
    public const string MenuHint = "Grafik açık. Enter grafiği kapatır, Esc veya Ctrl+C işlemi durdurur, Q uygulamadan çıkar.";
    public Action? ExitApplication { get; set; }
    public IReadOnlyDictionary<int, Func<string>> ViewerArchives { get; set; } = new Dictionary<int, Func<string>>();
    public Action<string>? OpenViewer { get; set; }
    public AlgoTrade.Core.Scripting.ArchiveScript? ArchiveScript { get; set; }
    private readonly Dictionary<LoadedStockData, string> primaryArchives = new(ReferenceEqualityComparer.Instance);
    private sealed record ChartResult(string Id, string Kind, Action<string, ReportSettings> Write, string ArchivePath = "");
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(string, string), ChartResult> currentResults = new();
    private readonly Dictionary<LoadedStockData, Action<string, ReportSettings>> primaryReports = new(ReferenceEqualityComparer.Instance);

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

    public void SetAnalysis(LoadedStockData data, TraderLists lists, Action<string, ReportSettings>? write = null, string archivePath = "")
    {
        if (lists.BarCount > 0 && lists.DataCount == data.Bars.Count && series.Values.Any(item => ReferenceEquals(item, data)))
        {
            analyses[data] = lists;
            primaryArchives[data] = archivePath;
            if (write != null)
                primaryReports[data] = write;
        }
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
                    viewerAccounts = ViewerArchives.Keys.ToArray(),
                    confirmed = Confirmation != null,
                    replay = Replay == null ? null : new
                    {
                        labels = Replay.Tracks.Select(track => track.Label).ToArray(),
                        width = Replay.ChartPanels().Length,
                        visible = Replay.Panels.Length,
                        position = Array.IndexOf(Replay.ChartPanels(), "Position")
                    },
                    childSignals = ChildSignals.Select(child => new { id = child.Id, name = child.Name }).ToArray(),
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
        var reports = ChartReports;
        var reportOptions = reports != null && analyses.Count > 0 ? new
        {
            profiles = reports.ChartProfiles,
            files = reports.AvailableReports
        } : null;
        SingleTraderChartTemplate template = GroupReport == null
            ? new SingleTraderChartTemplate()
            : new MultipleTraderChartTemplate(GroupReport);
        template.Map(server);
        string html = template.Html()
            .Replace("__VIEWER_ENABLED__", OpenViewer != null ? "true" : "false")
            .Replace("__SCRIPT_ENABLED__", ArchiveScript is { Enabled: true } ? "true" : "false")
            .Replace("__REPORT_OPTIONS__", JsonSerializer.Serialize(reportOptions))
            .Replace("__CHART_SETTINGS__", JsonSerializer.Serialize(settings))
            .Replace("__INDICATORS__", JsonSerializer.Serialize(IndicatorRegistry.Catalog))
            .Replace("__CATALOG__", JsonSerializer.Serialize(catalog));
        if (ZigZag is { } zigzag)
        {
            var config = JsonSerializer.Serialize(new
            {
                profiles = zigzag.Settings.DeviationPercents, left = zigzag.Settings.LeftBarCount,
                right = zigzag.Settings.RightBarCount, archived = ZigZagArchive, count = zigzag.Data.Bars.Count,
                defaultVisible = zigzag.Settings.DefaultVisiblePercents, quality = zigzag.Settings.Quality
            });
            html = html.Replace("<title>AlgoTrade · Grafik</title>", "<title>AlgoTrade · ZigZag</title>")
                .Replace("</head>", "<link rel=\"stylesheet\" href=\"/zigzag.css\"></head>")
                .Replace("<script src=\"/chart.js\">",
                    $"<script id=\"zzConfig\" type=\"application/json\">{config}</script><script src=\"/zigzag.js\"></script><script src=\"/chart.js\">");
            string js = Resource("zigzag-quality.js") + "\r\n" + Resource("zigzag-analysis.js") + "\r\n" + Resource("zigzag.js"), css = Resource("zigzag.css");
            server.MapGet("/zigzag.js", () => Results.Content(js, "text/javascript; charset=utf-8"));
            server.MapGet("/zigzag.css", () => Results.Content(css, "text/css; charset=utf-8"));
            if (OutputDirectory.Length > 0)
            {
                server.MapPost("/zigzag/export", async Task<IResult> (ZigZagExportRequest request, HttpContext context) =>
                {
                    var token = context.RequestAborted;
                    IResult response;
                    if (!await executionGate.WaitAsync(0, token))
                        response = Results.Conflict("Başka bir işlem devam ediyor.");
                    else
                    {
                        try
                        {
                            string path = await Task.Run(() => ZigZagAnalysis.ExportSelection(zigzag, OutputDirectory, request, token), token);
                            ConsoleOutput.WriteLine($"[ZigZag] Export | {path}");
                            response = Results.Ok(new { path });
                        }
                        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
                        {
                            response = Results.BadRequest(ex.Message);
                        }
                        finally
                        {
                            executionGate.Release();
                        }
                    }
                    return response;
                });
            }
            async Task<IResult> Analyze(HttpContext context, Func<CancellationToken, IResult> calculate)
            {
                var token = context.RequestAborted;
                IResult response;
                if (!await executionGate.WaitAsync(0, token))
                    response = Results.Conflict("Başka bir işlem devam ediyor.");
                else
                {
                    try { response = calculate(token); }
                    catch (ArgumentException ex) { response = Results.BadRequest(ex.Message); }
                    finally { executionGate.Release(); }
                }
                return response;
            }

            ZigZagChartData ProfilesAt(int bar, double[] profiles, CancellationToken token)
            {
                if (bar < 0 || bar >= zigzag.Data.Bars.Count || profiles == null || profiles.Length != zigzag.Events.Length)
                    throw new ArgumentException("Bar veya profil sayısı geçersiz.");
                return zigzag.WithProfiles(profiles, token);
            }

            server.MapPost("/zigzag/overview", (int bar, double[] profiles, HttpContext context) =>
                Analyze(context, token => Results.Ok(ZigZagOverview.At(ProfilesAt(bar, profiles, token), bar, token))));
            server.MapPost("/zigzag/trend", (int bar, double[] profiles, HttpContext context) =>
                Analyze(context, token => Results.Ok(ZigZagTrend.At(ProfilesAt(bar, profiles, token), bar, token))));
            server.MapPost("/zigzag/quality", (ZigZagQualityRequest request, HttpContext context) =>
                Analyze(context, token => Results.Stream(ZigZagQualityFeed.Create(zigzag, request, token), "application/octet-stream")));
            server.MapPost("/zigzag/statistics", (int bar, ZigZagQualityRequest request, HttpContext context) =>
                Analyze(context, token =>
                {
                    if (request.Quality == null) throw new ArgumentException("Kalite ayarları gerekli.");
                    return Results.Ok(ZigZagStatistics.Calculate(ProfilesAt(bar, request.Profiles, token), request.Quality, bar, token));
                }));
            server.MapGet("/zigzag/reversals", (int bar, HttpContext context) =>
                Analyze(context, token => Results.Ok(ZigZagReversals.At(zigzag, bar, token))));
        }
        // HTTP isteklerinde konsolun ExecutionContext'i otomatik taşınmaz.
        var operation = RunStop.Current;
        if (operation != null)
        {
            server.Use(async (context, next) =>
            {
                using var requestStop = new RunStop(operation.CheckRequested);
                await next(context);
            });
        }
        if (source != null && source.Settings.CSharpBridge.ChartScripts.Count > 0)
        {
            string session = ChartBridge.Map(server, source.Settings);
            string ids = JsonSerializer.Serialize(source.Settings.CSharpBridge.ChartScripts.Keys);
            html = html.Replace("<head>", $"<head><meta name=\"chart-session\" content=\"{session}\">" +
                $"<script id=\"chartBridgeIds\" type=\"application/json\">{ids}</script>");
        }
        server.MapGet("/", () => Results.Content(html, "text/html; charset=utf-8"));
        server.MapGet("/symbols", () => Results.Json(markets));
        server.MapGet("/watch", Watch);
        //Aykut Boorkmark 124 - Tarayıcıdaki bar isteklerini WriteBarsAsync ile eşleştir.
        server.MapGet("/bars", WriteBarsAsync);
        server.MapPost("/indicator", WriteIndicatorAsync);
        server.MapPost("/rerun", RerunAsync);
        server.MapPost("/reports", GenerateReportsAsync);
        server.MapPost("/viewer", (HttpContext context) => UseArchiveAsync(context, false));
        if (ArchiveScript is { Enabled: true })
            server.MapPost("/archive-script", (HttpContext context) => UseArchiveAsync(context, true));
        server.MapGet("/favicon.ico", () => Results.NoContent());
        server.MapGet("/pine-worker.js", (HttpContext context) =>
        {
            // İşçi gömülü PineTS ile çalışır. Veri ve kod için dış kaynak yüklemez.
            context.Response.Headers.ContentSecurityPolicy =
                "default-src 'none'; script-src 'unsafe-eval'; connect-src 'none'; worker-src 'none'";
            return Results.Content(Resource("vendor.pinets.min.js") + "\r\n" + Resource("pine-worker.js"),
                "text/javascript; charset=utf-8");
        });
        server.MapGet("/pine-license", () => Results.Text(Resource("vendor.pinets-LICENSE.txt")));
        foreach (string file in new[] { "chart.js", "chart.css", "vendor/lightweight-charts.js", "vendor/drawing.js" })
        {
            string mime = file.EndsWith(".css") ? "text/css" : "text/javascript";
            string content = file == "chart.js" ? template.Script() : Resource(file.Replace('/', '.'));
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
            ConsoleOutput.WriteLine();
            ConsoleOutput.WriteLine($"Grafik {url}");
            if (ZigZag != null)
                LogManager.LogRaw($"[ZigZag] Grafik hazır | {url} | OpenBrowser={openBrowser}", LogSinks.Log | LogSinks.Debug);
            if (openBrowser)
            {
                try
                {
                    //Aykut Boorkmark 126 - OpenBrowser etkinse tarayıcıyı aç.
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (System.ComponentModel.Win32Exception ex) when (ZigZag != null)
                {
                    string message = $"[ZigZag] Tarayıcı açılamadı. Adresi elle açın | {url} | {ex.Message}";
                    ConsoleOutput.WriteLine(message);
                    LogManager.LogRaw(message, LogSinks.Log | LogSinks.Debug);
                }
            }

            ConsoleOutput.WriteLine(ExitApplication == null ? "Grafiği kapatmak için Enter tuşuna basın." : MenuHint);
            //Aykut Boorkmark 127 - Grafik açıkken konsol tuşlarını bekle.
            if (Console.IsInputRedirected || ExitApplication == null)
            {
                onStarted?.Invoke();
                await Console.In.ReadLineAsync(server.Lifetime.ApplicationStopping);
            }
            else
            {
                var stop = RunStop.Current;
                if (stop != null) stop.PollingPaused = true;
                try
                {
                    onStarted?.Invoke();
                    ConsoleKey key = default;
                    while (stop?.IsRequested != true && key is not (ConsoleKey.Enter or ConsoleKey.Escape or ConsoleKey.Q))
                    {
                        if (Console.KeyAvailable)
                            key = Console.ReadKey(intercept: true).Key;
                        else
                            await Task.Delay(50, server.Lifetime.ApplicationStopping);
                    }
                    if (key == ConsoleKey.Escape && stop != null) stop.Request();
                    if (key == ConsoleKey.Q) ExitApplication();
                    ConsoleOutput.WriteLine(stop?.IsRequested == true ? "Grafik kapatılıyor. İşlem durduruluyor." :
                        "Grafik kapatılıyor. Bekleyen raporlar tamamlanacak.");
                }
                finally
                {
                    if (stop != null) stop.PollingPaused = false;
                }
            }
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

    internal static string Resource(string name)
    {
        using var stream = typeof(LightweightChartsPlotter).Assembly
            .GetManifestResourceStream("AlgoTrade.LightweightCharts.Web." + name)
            ?? throw new FileNotFoundException(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private sealed record IndicatorRequest(string Symbol, string Tf, string Id, Dictionary<string, string> Inputs, string[] Outputs);
    private readonly SemaphoreSlim indicatorGate = new(1, 1);

    private async Task WriteIndicatorAsync(HttpContext context)
    {
        var response = context.Response;
        var token = context.RequestAborted;
        try
        {
            var request = await context.Request.ReadFromJsonAsync<IndicatorRequest>(token);
            if (request == null || request.Inputs == null || request.Outputs == null ||
                !series.TryGetValue((request.Symbol, request.Tf), out var data))
                throw new ArgumentException("Gösterge isteği veya veri seçimi geçersiz.");

            await indicatorGate.WaitAsync(token);
            try
            {
                var lines = IndicatorRegistry.Calculate(data, request.Id, request.Inputs, request.Outputs);
                response.ContentType = "application/octet-stream";
                response.ContentLength = (long)lines.Length * data.Bars.Count * sizeof(double);
                byte[] buffer = new byte[65536];
                foreach (var line in lines)
                {
                    for (int offset = 0; offset < line.Length; offset += buffer.Length / sizeof(double))
                    {
                        int count = Math.Min(buffer.Length / sizeof(double), line.Length - offset);
                        System.Runtime.InteropServices.MemoryMarshal.AsBytes(line.AsSpan(offset, count)).CopyTo(buffer);
                        await response.Body.WriteAsync(buffer.AsMemory(0, count * sizeof(double)), token);
                    }
                }
            }
            finally
            {
                indicatorGate.Release();
            }
        }
        catch (Exception error) when (!response.HasStarted && error is ArgumentException or JsonException or
            InvalidOperationException or System.Reflection.TargetInvocationException)
        {
            response.StatusCode = StatusCodes.Status400BadRequest;
            await response.WriteAsync(error.GetBaseException().Message, token);
        }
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
        await ChartFrame.WriteAsync(context, data.Bars, markets[key.Item1] == "CRP" ? 8 : 2, lists, childSignals: ChildSignals, confirmation: Confirmation);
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
                        RegisterResult(key, response, "Chart", prepared.WriteReports, prepared.ArchivePath);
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
                        RegisterResult(key, response, "Chart", ArchiveWriter(saved.ArchivePath,
                            saved.Results.GetProperty("RunStart").GetDateTime()), saved.ArchivePath);
                        response.Headers["X-Run-Source"] = "archive";
                        response.Headers["X-Closed"] = saved.Results.GetProperty("Statistics").GetProperty("All")
                            .GetProperty("TotalTrades").GetRawText();
                        response.Headers["X-Net-Profit"] = saved.Results.GetProperty("Metrics").GetProperty("NetProfit").GetRawText();
                        await ChartFrame.WriteAsync(context, data.Bars, 2, saved.Lists, analysisOnly: true);
                    }
                    else
                    {
                        response.Headers["X-Run-Source"] = "strategy";
                        var outputOptions = ReadChartOutput(request, profile.Reports);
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
                        SingleTraderBinary snapshot = null!;
                        try
                        {
                            engine.Run(context.RequestAborted);
                            if (outputOptions.Save && !RunStop.Check())
                                snapshot = new SingleTraderBinary(trader, profile);
                        }
                        finally
                        {
                            engine.Terminate();
                        }
                        if (RunStop.Check()) return;
                        context.RequestAborted.ThrowIfCancellationRequested();
                        if (!trader.AnalysisCompleted || trader.Lists.PlotIndicators.Count != original.PlotIndicators.Count ||
                            (defaults && !trader.Lists.PlotIndicators.Keys.SequenceEqual(original.PlotIndicators.Keys)) ||
                            !trader.Lists.PlotSeries.Select(p => (p.Panel, p.Name, p.IsSignal))
                                .SequenceEqual(original.PlotSeries.Select(p => (p.Panel, p.Name, p.IsSignal))))
                            throw new InvalidOperationException("Koşumun grafik serileri değişti. Grafiği yeniden açın.");
                        string kind = defaults ? "Chart" : "ChartCustom";
                        string directory = ChartDirectory(key, kind);
                        await pendingReports;
                        context.RequestAborted.ThrowIfCancellationRequested();
                        Action<string, ReportSettings> writer;
                        string archivePath = "";
                        if (snapshot != null && OutputDirectory.Length > 0 && ArchiveDirectory.Length > 0)
                        {
                            string stem = Path.GetFileNameWithoutExtension(profile.Reports.BinaryFileName);
                            string file = $"{stem}_{kind}_{key.Item1}_{key.Item2}.stb";
                            string input = Path.Combine(ArchiveDirectory, file);
                            snapshot.SaveBinary(Path.Combine(OutputDirectory, file), input);
                            if (RunStop.Check()) return;
                            archivePath = input;
                            writer = profile.Reports.LoadBinary
                                ? ArchiveWriter(input, snapshot.StartTime)
                                : trader.CreateReportWriter(data);
                        }
                        else
                            writer = trader.CreateReportWriter(data);
                        RegisterResult(key, response, kind, writer, archivePath);
                        if (outputOptions.Files.HasReports && ReportDirectory.Length > 0)
                            pendingReports = WriteReportsAsync(writer, directory, outputOptions.Files);
                        response.Headers["X-Closed"] = trader.TradeHistory.Count.ToString();
                        response.Headers["X-Net-Profit"] = trader.Metrics.NetProfit.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        await ChartFrame.WriteAsync(context, data.Bars, 2, trader.Lists, analysisOnly: true);
                    }
                }
            }
            catch (Exception ex) when (!response.HasStarted && !context.RequestAborted.IsCancellationRequested)
            {
                ConsoleOutput.Error($"SingleTrader: {ex.Message}");
                response.StatusCode = ex is JsonException or ArgumentException ? 400 : 500;
                await response.WriteAsync("Koşum tamamlanamadı. Parametreleri ve konsol kaydını kontrol edin.");
            }
            finally
            {
                executionGate.Release();
            }
        }
    }

    private void RegisterResult((string, string) key, HttpResponse response, string kind, Action<string, ReportSettings> write, string archivePath)
    {
        var result = new ChartResult(Guid.NewGuid().ToString("N"), kind, write, archivePath);
        currentResults[key] = result;
        response.Headers["X-Run-Id"] = result.Id;
    }

    // Yalnızca sunucunun kaydettiği dosyayı kullan. Yeni koşum eskisinin üzerine yazılmış olabilir.
    private static Action<string, ReportSettings> ArchiveWriter(string path, DateTime start) => (directory, reports) =>
    {
        var saved = SingleTraderBinary.LoadBinary(path);
        if (saved.Results.GetProperty("RunStart").GetDateTime() != start)
            throw new InvalidDataException("Koşum arşivi değişti. Periyodu yeniden yükleyin.");
        saved.WriteReports(directory, reports);
    };

    private string ChartDirectory((string Symbol, string Period) key, string kind)
    {
        foreach (var name in new[] { key.Symbol, key.Period })
            if (name.TrimEnd(' ', '.').Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new InvalidDataException("Geçersiz grafik dosya adı.");
        return Path.Combine(ReportDirectory, key.Symbol, key.Period, kind);
    }

    private static Task<bool> WriteReportsAsync(Action<string, ReportSettings> writer, string directory, ReportSettings files)
    {
        return Task.Run(() =>
        {
            try
            {
                if (!RunStop.Check()) writer(directory, files);
                return !RunStop.Check();
            }
            catch (Exception ex)
            {
                ConsoleOutput.Error($"Grafik raporu yazılamadı: {ex.Message}");
                return false;
            }
        });
    }

    // İstemci yalnızca hesap numarası seçebilir. Arşiv yolunu sunucu belirler.
    internal async Task UseArchiveAsync(HttpContext context, bool script)
    {
        var request = context.Request;
        var response = context.Response;
        var key = (request.Query["symbol"].ToString(), request.Query["tf"].ToString());
        string id = request.Query["run"].ToString();
        var open = OpenViewer;
        if (open == null || request.Headers.Origin != "http://" + request.Host ||
            !request.HasJsonContentType() || request.ContentLength is null or > 32)
            response.StatusCode = 403;
        else if (ChildSignals.Count > 0 || Confirmation != null)
        {
            if (script || id.Length != 0 || !series.ContainsKey(key) ||
                !int.TryParse(request.Query["account"].ToString(), out int index) ||
                !ViewerArchives.TryGetValue(index, out var prepare))
            {
                response.StatusCode = 400;
                await response.WriteAsync("Hesap seçimi geçersiz veya STB kaydı kapalı.");
            }
            else
            {
                await executionGate.WaitAsync(context.RequestAborted);
                try
                {
                    string archive = await Task.Run(prepare, context.RequestAborted);
                    if (Confirmation != null && archive.Length == 0)
                    {
                        response.StatusCode = 409;
                        await response.WriteAsync("Bu koşumun arşivi henüz hazır değil. Dosyalar hazır olduğunda tekrar deneyin.");
                    }
                    else
                    {
                        if (!File.Exists(archive))
                            throw new IOException("Hesap arşivi oluşturulamadı.");
                        await Task.Run(() => open(archive), context.RequestAborted);
                        response.StatusCode = 202;
                    }
                }
                catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested)
                {
                    ConsoleOutput.Error(ex.Message);
                    response.StatusCode = 500;
                    await response.WriteAsync("Report Viewer açılamadı. Konsol kaydını kontrol edin.");
                }
                finally
                {
                    executionGate.Release();
                }
            }
        }
        else
        {
            string path = "";
            if (id.Length == 0 && series.TryGetValue(key, out var data))
                path = primaryArchives.GetValueOrDefault(data, "");
            else if (id.Length > 0 && currentResults.TryGetValue(key, out var result) && result.Id == id)
                path = result.ArchivePath;

            if (!File.Exists(path))
            {
                response.StatusCode = 409;
                await response.WriteAsync("Bu koşumun STB kaydı bulunamadı.");
            }
            else
            {
                try
                {
                    if (script)
                    {
                        var text = await ArchiveScript!.ExecuteAsync(path, context.RequestAborted);
                        response.ContentType = "text/plain; charset=utf-8";
                        await response.WriteAsync(text, context.RequestAborted);
                    }
                    else
                    {
                        await Task.Run(() => open(path), context.RequestAborted);
                        response.StatusCode = 202;
                    }
                }
                catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested)
                {
                    ConsoleOutput.Error(ex.Message);
                    response.StatusCode = 500;
                    await response.WriteAsync(script ? "Script çalıştırılamadı. Konsol kaydını kontrol edin." : "Report Viewer açılamadı. Konsol kaydını kontrol edin.");
                }
            }
        }
    }

    internal async Task GenerateReportsAsync(HttpContext context)
    {
        var request = context.Request;
        var response = context.Response;
        var key = (request.Query["symbol"].ToString(), request.Query["tf"].ToString());
        string id = request.Query["run"].ToString();
        var reports = ChartReports;
        if (reports == null || ReportDirectory.Length == 0 || request.Headers.Origin != "http://" + request.Host ||
            !request.HasJsonContentType() || request.ContentLength is null or > 32)
            response.StatusCode = 403;
        else if (!series.TryGetValue(key, out var data))
            response.StatusCode = 404;
        else
        {
            try
            {
                var files = ReadChartOutput(request, reports).Files;
                if (!files.HasReports)
                    throw new ArgumentException("En az bir rapor seçin.");
                Task<bool> writing;
                await executionGate.WaitAsync(context.RequestAborted);
                try
                {
                    ChartResult result;
                    if (id.Length == 0 && primaryReports.TryGetValue(data, out var primary))
                        result = new ChartResult("", "Chart", primary);
                    else if (id.Length > 0 && currentResults.TryGetValue(key, out var active) && active.Id == id)
                        result = active;
                    else
                        throw new InvalidOperationException("Görüntülenen koşum değişti. Periyodu yeniden yükleyin.");
                    await pendingReports;
                    writing = WriteReportsAsync(result.Write, ChartDirectory(key, result.Kind), files);
                    pendingReports = writing;
                }
                finally
                {
                    executionGate.Release();
                }
                if (await writing)
                    await response.WriteAsJsonAsync(new { count = files.AvailableReports.Count() * (Confirmation == null ? 1 : 2) });
                else
                {
                    response.StatusCode = 500;
                    await response.WriteAsync("Rapor yazılamadı. Konsol kaydını kontrol edin.");
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                response.StatusCode = ex is ArgumentException ? 400 : 409;
                await response.WriteAsync(ex.Message);
            }
        }
    }

    private (bool Save, ReportSettings Files) ReadChartOutput(HttpRequest request, ReportSettings reports)
    {
        var options = settings.StrategyExecution;
        string choice = request.Query["reports"].ToString();
        int id = options.ReportProfileId;
        bool off = choice == "off" || (choice == "" && !options.WriteReports);
        string[]? custom = off ? [] : choice == "custom" ? request.Query["files"].ToString().Split(',') : null;
        if (custom == null && choice.Length > 0 && !int.TryParse(choice, out id))
            throw new ArgumentException("Geçersiz rapor profili.");
        return (options.SaveBinary && reports.SaveBinary, reports.SelectChartReports(id, custom));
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
