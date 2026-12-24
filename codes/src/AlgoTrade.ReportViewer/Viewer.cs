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

        foreach (string file in new[] { "index.html", "viewer.css", "viewer.js", "lightweight-charts.js" })
        {
            string type = file.EndsWith(".js") ? "text/javascript" : file.EndsWith(".css") ? "text/css" : "text/html";
            app.MapGet(file == "index.html" ? "/" : "/" + file, () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!, type + "; charset=utf-8"));
        }

        app.MapGet("/catalog", catalog.Scan);
        app.MapGet("/run/{id}", (string id) => cache.Read(catalog.Find(id, true)).Summary());
        app.MapGet("/curves/{id}", (string id) => cache.Curves(catalog.Find(id, true)));
        app.MapGet("/trades/{id}", (string id, int page, string side, string result, string search) =>
            cache.Read(catalog.Find(id, true)).Trades(page, side, result, search));
        app.MapGet("/log/{id}", (string id, long offset) => Preview(catalog.Find(id, false), offset));
    }

    // Bayt imleciyle ilerle. Çok büyük listelerde önceki sayfaları tarama.
    private static object Preview(FileInfo file, long offset)
    {
        using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        if (offset < 0 || offset > stream.Length)
            throw new InvalidDataException("Sayfa geçersiz.");
        stream.Position = offset;
        byte[] buffer = new byte[512 * 1024];
        int count = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        int end = 0, lines = 0;
        for (int i = 0; i < count && lines < 100; i++)
        {
            if (buffer[i] == '\n')
            {
                lines++;
                end = i + 1;
            }
        }
        if (lines < 100 && stream.Position == stream.Length)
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

    public object Scan()
    {
        var items = new List<object>();
        var found = new Dictionary<string, FileInfo>();
        foreach (bool archive in new[] { true, false })
        {
            var folder = new DirectoryInfo(Path.Combine(home, archive ? "inputs/binaries" : "outputs/logs"));
            var options = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
            if (folder.Exists && folder.LinkTarget == null && folder.Parent!.LinkTarget == null)
            {
                foreach (var file in folder.EnumerateFiles("*", options).OrderByDescending(f => f.LastWriteTimeUtc))
                {
                    string ext = file.Extension.ToLowerInvariant();
                    if (archive ? ext == ".stb" : ext is ".csv" or ".txt")
                    {
                        string name = Path.GetRelativePath(folder.FullName, file.FullName).Replace('\\','/');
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
                        string signature = archive ? $"{file.FullName}:{file.LastWriteTimeUtc.Ticks}:{file.Length}" : file.FullName;
                        string id = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(signature)));
                        found[id] = file;
                        items.Add(new { id, name, archive, size, writing, modified = file.LastWriteTime });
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
            (archive && (file.Length != original.Length || file.LastWriteTimeUtc != original.LastWriteTimeUtc)) || archive != file.Extension.Equals(".stb", StringComparison.OrdinalIgnoreCase))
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


    private byte[]? curves;

    public IResult Curves(FileInfo file)
    {
        lock (gate)
        {
            Read(file);
            curves ??= ReturnCurves.Build(file.FullName);
            return Results.Bytes(curves, "application/octet-stream");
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
                curves = null;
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

    public object Trades(int page, string side, string result, string search)
    {
        const int size = 50;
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
            return status && (side == "all" || t.GetProperty("Direction").GetString() == side) &&
                (search.Length == 0 || t.GetProperty("TradeId").ToString() == search ||
                t.GetProperty("EntryTime").ToString().StartsWith(search, StringComparison.Ordinal));
        }).ToArray();
        int index = Math.Clamp(page, 0, Math.Max(0, (matches.Length - 1) / size));
        return new { total = matches.Length, page = index, size, rows = matches.Reverse().Skip(index * size).Take(size).ToArray() };
    }
}
