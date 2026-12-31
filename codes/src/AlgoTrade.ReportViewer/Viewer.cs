using AlgoTrade.Core.Trading.Analysis;
using System.IO.Compression;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.ReportViewer;

public static class Viewer
{
    public static void Map(WebApplication app, string home)
    {
        var catalog = new Catalog(home);
        var cache = new RunCache();
        app.Use(async (context, next) =>
        {
            var request = context.Request;
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; style-src 'self' 'unsafe-inline'; frame-ancestors 'none'; object-src 'none'; base-uri 'none'";
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            if (request.Host.Host != "127.0.0.1" || request.Headers["Sec-Fetch-Site"] == "cross-site")
                context.Response.StatusCode = 403;
            else
            {
                try { await next(); }
                catch (Exception e) when (!context.Response.HasStarted && e is IOException or InvalidDataException
                    or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
                {
                    context.Response.StatusCode = 409;
                    await context.Response.WriteAsJsonAsync(new { error = "Dosya okunamadı. Kayıt tamamlanınca yenileyin. " + e.Message });
                }
            }
        });

        foreach (string file in new[] { "index.html", "viewer.css", "viewer.js", "history.js", "trade-tools.js", "lightweight-charts.js" })
        {
            string type = file.EndsWith(".js") ? "text/javascript" : file.EndsWith(".css") ? "text/css" : "text/html";
            app.MapGet(file == "index.html" ? "/" : "/" + file, () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!, type + "; charset=utf-8"));
        }

        OptimizationViewer.Map(app, home);
        StrategyScannerViewer.Map(app, home);
        PortfolioViewer.Map(app, home);
        StrategyComparisonViewer.Map(app, catalog, cache, home);
        WalkForwardViewer.Map(app, home);
        QueryScannerViewer.Map(app, home);
        QueryReportViewer.Map(app, home);
        var script = AlgoTrade.Core.Scripting.ArchiveScript.ForViewer(home);
        app.MapGet("/archive-script/enabled", () => Results.Json(script.Enabled));
        if (script.Enabled)
        {
            app.MapPost("/archive-script/{id}", async (HttpContext context, string id) =>
            {
                var request = context.Request;
                if (request.Headers.Origin != "http://" + request.Host || !request.HasJsonContentType()
                    || request.ContentLength is null or > 32)
                    return Results.StatusCode(403);

                var file = catalog.Find(id, true);
                try
                {
                    string text = await script.ExecuteAsync(file.FullName, context.RequestAborted);
                    return Results.Text(text, "text/plain; charset=utf-8");
                }
                catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested)
                {
                    AlgoTrade.Core.Logging.ConsoleOutput.Error(ex.ToString());
                    return Results.Text("Script çalıştırılamadı. Konsol kaydını kontrol edin.", statusCode: 409);
                }
            });
        }

        app.MapGet("/catalog", catalog.Scan);
        app.MapGet("/run/{id}", (string id) => cache.Read(catalog.Find(id, true)).Summary());
        app.MapGet("/curves/{id}", async (string id) =>
            Results.Bytes(await cache.Details(catalog.Find(id, true)).Curves, "application/octet-stream"));
        app.MapGet("/risk/{id}", (string id) => cache.Details(catalog.Find(id, true)).Risk);
        app.MapGet("/performance-file/{id}", (string id) =>
        {
            var file = catalog.Find(id, false);
            if (!file.Name.Equals("SingleTraderPerformans.txt", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Performans dosyası seçin.");
            return Results.Stream(file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete),
                "text/plain; charset=utf-8");
        });
        app.MapGet("/history/{id}", (string id) => cache.Read(catalog.Find(id, true)).History());
        app.MapGet("/ohlc/{id}", async (string id, int first, int last) =>
        {
            var bars = (await cache.Details(catalog.Find(id, true)).Prices).Bars;
            if (first < 0 || last < first || last >= bars.Count)
                throw new InvalidDataException("Geçersiz bar aralığı.");
            int start = Math.Max(0, first - 60), end = Math.Min(bars.Count - 1, last + 60);
            return Enumerable.Range(start, end - start + 1).Select(i =>
            {
                var b = bars[i];
                return new { time = (b.DateTime.Ticks - DateTime.UnixEpoch.Ticks) / TimeSpan.TicksPerSecond,
                    open = b.Open, high = b.High, low = b.Low, close = b.Close, index = i };
            });
        });
        app.MapGet("/trades/{id}", (string id, int page, string side, string result, string search,
            DateTime? start, DateTime? end, string subset = "all", int limit = 100) =>
            cache.Read(catalog.Find(id, true)).Trades(page, side, result, search, start, end, subset, limit));
        app.MapGet("/log/{id}/decisions", (string id, int bar) => DecisionPage(catalog.Find(id, false), bar));
        app.MapGet("/log/{id}/pages", (string id, CancellationToken token) => CountPages(catalog.Find(id, false), token));
        app.MapGet("/log/{id}", (string id, long offset) => Preview(catalog.Find(id, false), offset));
    }

    // BarNo sıralı ortak logda aranan satıra, dosyanın tamamını belleğe almadan yaklaş.
    internal static object DecisionPage(FileInfo file, int bar)
    {
        using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream, Encoding.UTF8, true, 4096, leaveOpen: true);
        char separator = file.Extension.Equals(".txt", StringComparison.OrdinalIgnoreCase) ? '\t' : ';';
        string header = reader.ReadLine() ?? "";
        bool aligned = separator == '\t' && header.StartsWith("BAR-BY-BAR TRADING DATA", StringComparison.Ordinal);
        long dataStart = 0;
        string Normalize(string line) => aligned ? string.Join('\t', line.Split('|', StringSplitOptions.TrimEntries)) : line;
        if (aligned)
        {
            // Yeni TXT başlığı altı CRLF satırıdır. Eski sekmeli TXT de okunabilir.
            dataStart = Encoding.UTF8.GetByteCount(header) + 2;
            for (int i = 2; i <= 6; i++)
            {
                string line = reader.ReadLine() ?? throw new InvalidDataException("Eksik tablo başlığı.");
                dataStart += Encoding.UTF8.GetByteCount(line) + 2;
                if (i == 5)
                    header = Normalize(line);
            }
            separator = '|';
        }
        char headerSeparator = aligned ? '\t' : separator;
        if (!header.StartsWith($"BarNo{headerSeparator}Date{headerSeparator}Time{headerSeparator}", StringComparison.Ordinal) ||
            !header.Contains($"{headerSeparator}MainTrader_Sinyal{headerSeparator}", StringComparison.Ordinal))
            throw new InvalidDataException("Ortak bar raporu bulunamadı.");

        static int Number(string row, char separator)
        {
            int end = row.IndexOf(separator);
            if (end <= 0 || !int.TryParse(row.AsSpan(0, end), out int index))
                throw new InvalidDataException("Geçersiz bar numarası.");
            return index;
        }

        void Seek(long offset)
        {
            reader.DiscardBufferedData();
            stream.Position = Math.Max(dataStart, offset);
            if (offset > dataStart || !aligned)
                reader.ReadLine(); // Başlık veya ortasından girilen satır.
        }

        int first = Number(reader.ReadLine() ?? "", separator);
        int target = Math.Max(first, bar);
        // Sona Git için yalnızca dosyanın sonundaki satırlardan son barı bul.
        if (bar == -1)
        {
            long offset = Math.Max(0, stream.Length - 16384);
            Seek(offset);
            while (reader.EndOfStream && offset > 0)
            {
                offset = Math.Max(0, offset - 16384);
                Seek(offset);
            }
            int last = first;
            while (reader.ReadLine() is string tail)
                last = Number(tail, separator);
            target = first + (last - first) / PageLines * PageLines;
        }
        long low = 0, high = stream.Length;
        while (high - low > 16384)
        {
            long middle = low + (high - low) / 2;
            Seek(middle);
            var line = reader.ReadLine();
            if (line != null && Number(line, separator) <= target)
                low = middle;
            else
                high = middle;
        }

        Seek(low);
        var rows = new List<string>(PageLines);
        while (rows.Count < PageLines && reader.ReadLine() is string row)
        {
            if (Number(row, separator) >= target)
                rows.Add(Normalize(row));
        }
        return new { header, first, rows, more = !reader.EndOfStream };
    }

    private const int PageBytes = 512 * 1024;
    private const int PageLines = 100;

    // Önizlemeyi bekletmeden aynı satır ve bayt sınırlarıyla sayfaları say.
    private static async Task<long> CountPages(FileInfo file, CancellationToken token)
    {
        using var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
        byte[] buffer = new byte[PageBytes];
        long remaining = stream.Length, pages = 0;
        int bytes = 0, lines = 0, pending = 0;
        void AddLine()
        {
            if (pending > PageBytes)
                throw new InvalidDataException("Satır 512 KB sınırını aşıyor.");
            if (lines == PageLines || bytes + pending > PageBytes)
            {
                pages++;
                lines = 0;
                bytes = 0;
            }
            lines++;
            bytes += pending;
            pending = 0;
        }
        while (remaining > 0)
        {
            token.ThrowIfCancellationRequested();
            int size = (int)Math.Min(remaining, buffer.Length);
            await stream.ReadExactlyAsync(buffer.AsMemory(0, size), token);
            remaining -= size;
            int start = 0;
            while (start < size)
            {
                int next = Array.IndexOf(buffer, (byte)'\n', start, size - start);
                if (next < 0)
                {
                    pending += size - start;
                    if (pending > PageBytes)
                        throw new InvalidDataException("Satır 512 KB sınırını aşıyor.");
                    break;
                }
                pending += next + 1 - start;
                AddLine();
                start = next + 1;
            }
        }
        if (pending > 0)
            AddLine();
        return pages + (lines > 0 ? 1 : 0);
    }

    // Bayt imleciyle ilerle. Çok büyük listelerde önceki sayfaları tarama.
    private static object Preview(FileInfo file, long offset)
    {
        using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        if (offset < 0 || offset > stream.Length)
            throw new InvalidDataException("Sayfa geçersiz.");
        stream.Position = offset;
        byte[] buffer = new byte[PageBytes];
        int count = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        int end = 0, lines = 0;
        for (int i = 0; i < count && lines < PageLines; i++)
        {
            if (buffer[i] == '\n')
            {
                lines++;
                end = i + 1;
            }
        }
        if (lines < PageLines && stream.Position == stream.Length)
            end = count;
        if (end == 0 && count > 0)
            throw new InvalidDataException("Satır 512 KB sınırını aşıyor.");
        long next = offset + end;
        return new { text = Encoding.UTF8.GetString(buffer, 0, end).TrimStart('\uFEFF'), next, more = next < stream.Length };
    }
}

internal sealed class Catalog(string home)
{
    private readonly Lock gate = new();
    private Dictionary<string, FileInfo> files = new();

    internal sealed record Item(string id, string name, bool archive, string runId, long size, bool writing, DateTime modified);

    public List<Item> Scan()
    {
        var items = new List<Item>();
        var found = new Dictionary<string, FileInfo>();
        foreach (bool inputs in new[] { true, false })
        {
            var folder = new DirectoryInfo(Path.Combine(home, inputs ? "inputs/binaries" : "outputs/logs"));
            var options = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
            if (folder.Exists && folder.LinkTarget == null && folder.Parent!.LinkTarget == null)
            {
                foreach (var file in folder.EnumerateFiles("*", options).OrderByDescending(f => f.LastWriteTimeUtc))
                {
                    string ext = file.Extension.ToLowerInvariant();
                    string name = Path.GetRelativePath(folder.FullName, file.FullName).Replace('\\','/');
                    if (name.StartsWith("multipleTrader/.pending-") || name.StartsWith("singleTrader/.pending-") ||
                        name.StartsWith("confirmedTrader/.pending-") || name.StartsWith("confirmedMultipleTrader/.pending-"))
                        continue;
                    bool confirmed = !inputs && ext == ".stb" &&
                        name.Split('/') is ["confirmedTrader" or "confirmedMultipleTrader", "Current", "Virtual.stb" or "Actual.stb"]
                            or ["confirmedTrader" or "confirmedMultipleTrader", "Archive", _, "Virtual.stb" or "Actual.stb"] &&
                        ConfirmedArchive.IsComplete(file.DirectoryName!);
                    bool archive = inputs || confirmed;
                    if (archive ? ext == ".stb" : ext is ".csv" or ".txt")
                    {
                        if (confirmed) name = ConfirmedArchive.ViewerName(file.FullName);
                        string runId = "";
                        if (!archive && name.StartsWith("multipleTrader/Current/") && name.Count(c => c == '/') == 2)
                            runId = AlgoTrade.Core.Trading.RunOutput.ReadId(file.DirectoryName!);
                        long size = file.Length;
                        bool writing = false;
                        if (!archive)
                        {
                            try
                            {
                                // Windows dizin listesinde açık dosyanın boyutu sıfır kalabilir.
                                using var handle = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                                size = handle.Length;
                                writing = size != file.Length || size == 0;
                            }
                            catch (IOException) { writing = true; }
                        }
                        string signature = archive || runId.Length > 0 ? $"{file.FullName}:{file.LastWriteTimeUtc.Ticks}:{file.Length}" : file.FullName;
                        string id = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(signature)));
                        found[id] = file;
                        items.Add(new(id, name, archive, runId, size, writing, file.LastWriteTime));
                    }
                }
            }
        }
        lock (gate) files = found;
        return items;
    }

    public FileInfo Find(string id, bool archive)
    {
        FileInfo original;
        lock (gate) original = files[id];
        var file = new FileInfo(original.FullName);
        if (!file.Exists || file.LinkTarget != null ||
            ((archive || original.DirectoryName == Path.Combine(home, "outputs", "logs", "multipleTrader", "Current")) &&
             (file.Length != original.Length || file.LastWriteTimeUtc != original.LastWriteTimeUtc)) || archive != file.Extension.Equals(".stb", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Dosya değişti.");
        for (var parent = file.Directory; parent != null && parent.FullName != home; parent = parent.Parent)
            if (parent.LinkTarget != null)
                throw new InvalidDataException("Bağlantı dizinleri desteklenmiyor.");
        return file;
    }
}

// Özet ve bar grafikleri ayrı isteklerle yüklenir.
internal sealed class RunCache
{
    private readonly Lock gate = new();
    private Analysis? current;

    // Rapor adlarını koşum sırasında arşivlenen profilden al.
    private static Dictionary<string, string> ReportNames(ZipArchive archive)
    {
        var names = new Dictionary<string, string>();
        JsonElement Config(string name)
        {
            var entry = archive.GetEntry("configs/" + name);
            JsonElement config = default;
            if (entry != null && entry.Length <= 4 * 1024 * 1024)
            {
                using var stream = entry.Open();
                using var reader = new StreamReader(stream);
                config = JsonSerializer.Deserialize<JsonElement>(reader.ReadToEnd(), new JsonSerializerOptions
                {
                    AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip
                });
            }
            return config;
        }

        try
        {
            var app = Config("AppConfig.json");
            if (app.ValueKind == JsonValueKind.Object)
            {
                var reference = app.GetProperty("AppSettings").GetProperty("ReportConfig");
                var config = Config(Path.GetFileName(reference.GetProperty("File").ToString()));
                foreach (var profile in config.GetProperty("Reports").EnumerateArray())
                {
                    if (profile.GetProperty("Id").ToString() == reference.GetProperty("Id").ToString())
                    {
                        foreach (var item in profile.GetProperty("SingleTrader").EnumerateObject())
                        {
                            if (item.Value.ValueKind == JsonValueKind.Object && item.Value.TryGetProperty("FileName", out var name))
                                names[item.Name] = name.ToString();
                        }
                    }
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            // Eski arşivlerde rapor ayarları eksik olabilir. Analiz yine de açılabilir.
            names.Clear();
        }
        return names;
    }


    private ReturnCurves.Details? details;

    public ReturnCurves.Details Details(FileInfo file)
    {
        lock (gate)
        {
            Read(file);
            if (details == null || details.Curves.IsFaulted || details.Risk.IsFaulted)
                details = ReturnCurves.Start(file.FullName);
            return details;
        }
    }

    public Analysis Read(FileInfo file)
    {
        lock (gate)
        {
            string key = $"{file.FullName}:{file.LastWriteTimeUtc.Ticks}:{file.Length}";
            if (current == null || current.Key != key)
            {
                using var archive = ZipFile.OpenRead(file.FullName);
                JsonElement ReadJson(string path, long limit)
                {
                    var entry = archive.GetEntry(path);
                    if (entry == null || entry.Length < 1 || entry.Length > limit)
                        throw new InvalidDataException($"Geçersiz STB bölümü: {path}");
                    using var stream = entry.Open();
                    return JsonSerializer.Deserialize<JsonElement>(stream);
                }
                var header = ReadJson("manifest.json", 4 * 1024 * 1024);
                if (header.GetProperty("Version").GetInt32() != 2)
                    throw new InvalidDataException("STB sürüm 2 gerekiyor.");
                details = null;
                current = new Analysis(key, header.GetProperty("Metadata"), ReadJson("results.json", 512L * 1024 * 1024), ReportNames(archive));
            }
            return current;
        }
    }
}

internal sealed class Analysis(string key, JsonElement metadata, JsonElement data, Dictionary<string, string> reportNames)
{
    public string Key => key;
    private JsonElement Performance => data.GetProperty("Performances");
    private JsonElement Rows => Performance.GetProperty("Rows");

    // Seçili hesapların işlem geçmişini veya bar dizilerini tarayıcıya taşımadan karşılaştır.
    public double[] ClosedProfits() => Rows.EnumerateArray()
        .Where(row => !row.GetProperty("IsOpen").GetBoolean())
        .Select(row => row.GetProperty("NetProfit").GetDouble()).ToArray();

    public object Comparison() => new
    {
        strategy = data.GetProperty("StrategyId"),
        version = data.TryGetProperty("StrategyVersion", out var version) ? version.GetString() : "",
        args = data.GetProperty("StrategyArgs"), settings = data.GetProperty("TradeParams"),
        metrics = data.GetProperty("Metrics"), net = data.GetProperty("Statistics").GetProperty("All").GetProperty("Net"),
        start = data.GetProperty("RunStart"), daily = Performance.GetProperty("Daily").EnumerateArray()
            .Select(day => new { date = day.GetProperty("End").GetDateTime().ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                equity = day.GetProperty("EndCapital").GetDouble() }).ToArray()
    };

    public object Summary() => new
    {
        reportNames, metadata, start = data.GetProperty("RunStart"), strategy = data.GetProperty("StrategyId"),
        args = data.GetProperty("StrategyArgs"), market = data.GetProperty("MarketId"),
        settings = data.GetProperty("TradeParams"), position = data.GetProperty("Position"),
        signals = data.GetProperty("SignalCounts"), metrics = data.GetProperty("Metrics"),
        stats = data.GetProperty("Statistics"), daily = Performance.GetProperty("Daily"),
        monthly = Performance.GetProperty("Monthly"), yearly = Performance.GetProperty("Yearly"),
        recent = Rows.EnumerateArray().TakeLast(5).Reverse().ToArray()
    };

    // Geçmiş sekmesi açıldığında yalnızca analiz ve dışa aktarım alanları gönderilir.
    public IEnumerable<object> History()
    {
        double initial = data.GetProperty("Metrics").GetProperty("InitialCapital").GetDouble();
        double grossTotal = 0;
        foreach (var row in Rows.EnumerateArray())
        {
            var t = row.GetProperty("Trade");
            double gross = row.GetProperty("GrossProfit").GetDouble();
            grossTotal += gross;
            double price = t.GetProperty("EntryPrice").GetDouble();
            yield return new
            {
                id = t.GetProperty("TradeId"), side = t.GetProperty("Direction"), quantity = t.GetProperty("Quantity"),
                first = t.GetProperty("EntryBarIndex"), entry = t.GetProperty("EntryTime"), price,
                last = row.GetProperty("ValuationBar"), exit = row.GetProperty("ValuationTime"), close = row.GetProperty("Price"),
                raw = row.GetProperty("RawChangePercent"), change = row.GetProperty("DirectionalChangePercent"),
                gross, grossTotal, grossBalance = initial + grossTotal,
                grossPercent = initial == 0 ? 0 : 100 * grossTotal / initial,
                open = row.GetProperty("IsOpen"), bars = t.GetProperty("BarsInPosition"),
                commission = t.GetProperty("Commission"), net = row.GetProperty("NetProfit"),
                netPercent = price == 0 ? 0 : 100 * row.GetProperty("NetPoints").GetDouble() / price,
                mae = t.GetProperty("MaePercent"), mfe = t.GetProperty("MfePercent"), reason = t.GetProperty("ExitReason"),
                equity = row.GetProperty("Equity"), netTotal = row.GetProperty("Equity").GetDouble() - initial
            };
        }
    }

    public object Trades(int page, string side, string result, string search, DateTime? start, DateTime? end, string subset, int limit)
    {
        const int size = 50;
        if (start > end || limit < 1 || subset is not ("all" or "first" or "last"))
            throw new InvalidDataException("İşlem filtresi geçersiz.");
        var matches = Rows.EnumerateArray().Where(row =>
        {
            var t = row.GetProperty("Trade");
            bool open = row.GetProperty("IsOpen").GetBoolean();
            double profit = row.GetProperty("NetProfit").GetDouble();
            bool status = result switch
            {
                "win" => !open && profit > 0, "loss" => !open && profit < 0,
                "flat" => !open && profit == 0, "open" => open, _ => true
            };
            bool inRange = true;
            if (start.HasValue || end.HasValue)
            {
                DateTime entry = t.GetProperty("EntryTime").GetDateTime();
                inRange = !(entry < start || entry > end);
            }
            return inRange && status && (side == "all" || t.GetProperty("Direction").GetString() == side) &&
                (search.Length == 0 || t.GetProperty("TradeId").ToString() == search ||
                t.GetProperty("EntryTime").ToString().StartsWith(search, StringComparison.Ordinal));
        }).ToArray();
        int total = subset == "all" ? matches.Length : Math.Min(limit, matches.Length);
        int index = Math.Clamp(page, 0, Math.Max(0, (total - 1) / size));
        IEnumerable<JsonElement> ordered = subset == "first" ? matches : matches.Reverse();
        return new { total, page = index, size, rows = ordered.Take(total).Skip(index * size).Take(size).ToArray() };
    }
}
