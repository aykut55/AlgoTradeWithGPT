using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Optimization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AlgoTrade.ReportViewer;

// Dosya tanıtıcıları istek süresince tutulur. Current klasörünü motor taşıyabilir.
public class OptimizationViewer(string home)
{
    protected virtual string DirectoryName => "optimization";
    protected virtual string ConfigKey => "OptimizationConfig";
    protected virtual string ReplayFolder => "Optimization";
    protected virtual string Api => "/opt";
    protected virtual string Page => "/optimization";
    private string root => Path.Combine(home, "outputs", DirectoryName);
    private static readonly Regex Id = new(@"\A\d{8}_\d{6}_[0-9a-f]{32}\z");
    private const string Index = "Results.jsonl", Binary = "Optimization.stb";
    private const string Csv = "Optimization.csv", Txt = "Optimization.txt";

    public static void Map(WebApplication app, string home)
    {
        new OptimizationViewer(home).MapRoutes(app);
        new ConfirmedOptimizationViewer(home).MapRoutes(app);
        new ConfirmedMultipleOptimizationViewer(home).MapRoutes(app);
    }

    private void MapRoutes(WebApplication app)
    {
        foreach (var file in new[] { "optimization.html", "optimization.css", "metric-comparison.js", "stability.js", "optimization.js" })
        {
            if (Page != "/optimization" && !file.EndsWith("html")) continue;
            string type = file.EndsWith("js") ? "text/javascript" : file.EndsWith("css") ? "text/css" : "text/html";
            app.MapGet(file.EndsWith("html") ? Page : "/" + file, () =>
                Results.Stream(typeof(Viewer).Assembly.GetManifestResourceStream("AlgoTrade.ReportViewer.Web." + file)!, type + "; charset=utf-8"));
        }
        var replay = new SemaphoreSlim(1);
        app.MapPost(Api + "/replay", async (HttpContext context, string run, string id, long offset, long number) =>
        {
            var request = context.Request;
            if (request.Headers.Origin != "http://" + request.Host || !request.HasJsonContentType()
                || request.ContentLength is null or > 32)
                return Results.StatusCode(403);
            if (!replay.Wait(0)) return Results.Conflict(new { error = "Diğer aday hâlâ çalışıyor." });
            try
            {
                string file = await Task.Run(() => Replay(run, id, offset, number, context.RequestAborted));
                return Results.Json(new { file });
            }
            catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested)
            {
                return Results.Conflict(new { error = ex.Message });
            }
            finally { replay.Release(); }
        });
        app.MapGet(Api + "/curves", (string run, string id, string indexes) =>
            Results.Bytes(Curves(run, id, indexes), "application/octet-stream"));
        app.MapGet(Api + "/runs", () => Results.Json(Runs()));
        app.MapGet(Api + "/read", (string run, long offset, long binary, string? columns, bool? detail, string? previous) =>
            Results.Json(Read(run, offset, binary, columns, detail == true, previous)));
    }

    private static bool Regular(string path) =>
        (Directory.Exists(path) || File.Exists(path)) && !File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint);

    public string[] Runs()
    {
        List<string> names = [];
        if (Regular(root))
        {
            foreach (string parent in new[] { root, Path.Combine(root, "Archive") })
            {
                if (!Regular(parent)) continue;
                foreach (var folder in new DirectoryInfo(parent).EnumerateDirectories())
                {
                    if (!Regular(folder.FullName) || !Id.IsMatch(folder.Name)) continue;
                    if (Regular(Path.Combine(folder.FullName, Index)))
                        names.Add((parent == root ? "" : "Archive/") + folder.Name);
                }
            }
        }
        return ["Current", .. names.OrderByDescending(Path.GetFileName)];
    }

    private static FileStream Open(string path)
    {
        if (!Regular(path)) throw new IOException("Kayıt henüz hazır değil.");
        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    }

    private static JsonElement Json(string path)
    {
        using var stream = Open(path);
        if (stream.Length > 8388608) throw new InvalidDataException("Geçersiz üst bilgi.");
        return JsonSerializer.Deserialize<JsonElement>(stream);
    }

    private static string[] Cells(string line, bool csv)
    {
        if (!csv) return line.Split('|', StringSplitOptions.TrimEntries);
        if (!line.Contains('"')) return line.Split(';');
        List<string> fields = [];
        var value = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"') { value.Append(c); i++; }
                else quoted = !quoted;
            }
            else if (c == ';' && !quoted) { fields.Add(value.ToString()); value.Clear(); }
            else value.Append(c);
        }
        fields.Add(value.ToString());
        return fields.ToArray();
    }

    private static string[] Titles(FileStream? log, bool csv)
    {
        string[] titles = [];
        if (log != null)
        {
            using var reader = new StreamReader(log, leaveOpen: true);
            while (reader.ReadLine() is string line)
            {
                if (line.StartsWith('#') || line.Length == 0) continue;
                var cells = Cells(line, csv);
                if (cells[0] is "CombNo" or "Number") { titles = cells; break; }
            }
        }
        return titles;
    }

    private static JsonElement Block(FileStream file, long limit, bool read)
    {
        if (file.Position + 4 > limit) throw new InvalidDataException("Eksik OPT1 kaydı.");
        Span<byte> bytes = stackalloc byte[4];
        file.ReadExactly(bytes);
        int size = System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(bytes);
        if (size is <= 0 or > 33554432 || file.Position + size > limit)
            throw new InvalidDataException("Geçersiz OPT1 kayıt boyutu.");
        JsonElement result = default;
        if (read)
        {
            byte[] payload = new byte[size];
            file.ReadExactly(payload);
            result = JsonSerializer.Deserialize<JsonElement>(payload);
        }
        else file.Position += size;
        return result;
    }

    private sealed record Range(long Offset, int Length);
    private sealed record Row(long Number, string Status, string[] Parameters, double?[] Metrics,
        long Milliseconds, string Message, Range? Csv, Range? Txt, string? ConsoleCells, string[]? ConsoleTitles, double? NetProfit, double? GrossProfit, double? GrossProfitFactor);

    // İlk sürümde JSONL içinde konsol yoktu. Sadece dosyada bulunan değerleri göster.
    private string[] LegacyKeys(string folder, string[] available)
    {
        string config = Path.Combine(folder, "Config");
        string path = Path.Combine(config, ConfigKey + ".json");
        string app = Path.Combine(config, "AppConfig.json");
        string[] keys = [];
        if (Regular(config) && Regular(path))
        {
            var root = Json(path);
            if (root.TryGetProperty("Default", out var defaults) && defaults.TryGetProperty("ConsoleFields", out var fields))
                keys = fields.Deserialize<string[]>() ?? [];
            if (Regular(app) && Json(app).TryGetProperty("AppSettings", out var settings) &&
                settings.TryGetProperty(ConfigKey, out var opt) && opt.TryGetProperty("Args", out var args) &&
                args.TryGetProperty("ConsoleFields", out var custom))
                keys = custom.Deserialize<string[]>() ?? [];
        }
        return keys.Length > 0 ? keys : available;
    }

    private string Folder(string run)
    {
        bool current = run == "Current";
        bool archived = run.StartsWith("Archive/", StringComparison.Ordinal);
        string name = archived ? run[8..] : run;
        string parent = archived ? Path.Combine(root, "Archive") : root;
        if ((!current && !Id.IsMatch(name)) || !Regular(root) || !Regular(parent))
            throw new InvalidDataException("Koşum bulunamadı.");
        string folder = Path.Combine(parent, name);
        if (!Regular(folder)) throw new IOException("Optimizasyon bekleniyor.");
        return folder;
    }

    // Başarılı adaylar Results.jsonl sırasındadır. Bir istekte en fazla 64 eğri okunur.
    public byte[] Curves(string run, string id, string indexes)
    {
        string folder = Folder(run);
        string identity = Path.Combine(folder, "Run.json");
        if (Json(identity).GetProperty("RunId").GetString() != id)
            throw new IOException("Tarama değişti.");
        const string name = "ReturnCurves.bin";
        using var input = Open(Path.Combine(folder, name));
        long end = input.Length;
        if (run == "Current")
        {
            var state = Json(Path.Combine(home, "inputs", DirectoryName, "OptimizationState.json"));
            if (state.GetProperty("RunId").GetString() != id) throw new IOException("Tarama değişti.");
            end = state.GetProperty("Files").GetProperty(name).GetProperty("Length").GetInt64();
        }
        Span<byte> header = stackalloc byte[8];
        input.ReadExactly(header);
        int samples = System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(header[4..]);
        string[] entries = indexes.Split(',');
        if (!header[..4].SequenceEqual("CRV1"u8) || samples is < 1 or > 4096 || entries.Length > 64)
            throw new InvalidDataException("Geçersiz eğri isteği.");
        int stride = 16 + samples * 16;
        byte[] output = new byte[entries.Length * stride];
        for (int i = 0; i < entries.Length; i++)
        {
            if (!long.TryParse(entries[i], out long index) || index < 0 || index >= (end - 8) / stride)
                throw new InvalidDataException("Eğri henüz kaydedilmedi.");
            long pos = 8 + index * stride;
            if (input.Position != pos) input.Position = pos;
            input.ReadExactly(output.AsSpan(i * stride, stride));
        }
        if (Json(identity).GetProperty("RunId").GetString() != id)
            throw new IOException("Tarama değişti.");
        return output;
    }

    public string Replay(string run, string id, long offset, long number, CancellationToken token)
    {
        string folder = Folder(run);
        var manifest = Json(Path.Combine(folder, "Run.json"));
        if (manifest.GetProperty("RunId").GetString() != id || !Id.IsMatch(id) || offset < 0)
            throw new InvalidDataException("Tarama değişti. Yenileyin.");
        string info = Path.Combine(folder, "Viewer.json");
        string source = Regular(info) && Json(info).TryGetProperty("SourceIdentity", out var value)
            ? value.GetString() ?? "" : "";
        using var index = Open(Path.Combine(folder, Index));
        long end = index.Length;
        if (run == "Current")
        {
            var state = Json(Path.Combine(home, "inputs", DirectoryName, "OptimizationState.json"));
            if (state.GetProperty("RunId").GetString() != id) throw new IOException("Tarama değişti.");
            end = state.GetProperty("Files").GetProperty(Index).GetProperty("Length").GetInt64();
        }
        if (offset >= end) throw new InvalidDataException("Aday kaydedilmemiş.");
        index.Position = offset;
        using var reader = new StreamReader(index);
        string line = reader.ReadLine() ?? "";
        var row = JsonSerializer.Deserialize<Row>(line);
        if (row == null || row.Status != "Completed" || row.Number != number || offset + Encoding.UTF8.GetByteCount(line) + 2 > end)
            throw new InvalidDataException("Yalnızca tamamlanan adaylar çalıştırılabilir.");
        string folderOut = home;
        foreach (string part in new[] { "inputs", "binaries", ReplayFolder })
        {
            folderOut = Path.Combine(folderOut, part);
            if (Directory.CreateDirectory(folderOut).Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("Geçersiz arşiv klasörü.");
        }
        string filename = $"{id}_{number}_{Guid.NewGuid():N}.stb";
        var config = AppConfigLoader.Load(Path.Combine(home, "inputs", "configs", "appConfig", "AppConfig.json"));
        OptimizationReplay.Save(config, manifest.GetProperty("fingerprint").GetString()!, source,
            number, row.Metrics, Path.Combine(folderOut, filename), token);
        return ReplayFolder + "/" + filename;
    }

    // Eski arşivlerde yalnızca taramayla birlikte saklanmış profili kullan.
    private Dictionary<string, JsonElement> ArchivedRanges(string folder, JsonElement meta)
    {
        var ranges = new Dictionary<string, JsonElement>();
        string app = Path.Combine(folder, "AppConfig.json");
        string config = Path.Combine(folder, ConfigKey + ".json");
        if (Regular(app) && Regular(config))
        {
            try
            {
                var link = Json(app).GetProperty("AppSettings").GetProperty(ConfigKey);
                var root = Json(config);
                var profile = root.GetProperty("Optimizations").EnumerateArray()
                    .First(p => p.GetProperty("Id").GetString() == link.GetProperty("Id").GetString());
                var version = profile.GetProperty("Versions").EnumerateArray()
                    .First(v => v.GetProperty("Id").GetString() == link.GetProperty("Version").GetString());
                var layers = new[] { root.GetProperty("Default"), profile.GetProperty("Overrides"),
                    version.GetProperty("Overrides"), link.TryGetProperty("Args", out var args) ? args : default };
                foreach (string group in new[] { "StrategyParameters", "TradeParams" })
                {
                    var part = new Dictionary<string, JsonElement>();
                    foreach (var layer in layers)
                    {
                        if (layer.ValueKind != JsonValueKind.Object || !layer.TryGetProperty(group, out var fields)) continue;
                        if (!fields.EnumerateObject().Any()) part.Clear();
                        foreach (var field in fields.EnumerateObject())
                        {
                            if (field.Value.ValueKind == JsonValueKind.Null) part.Remove(field.Name);
                            else part[field.Name] = field.Value;
                        }
                    }
                    foreach (var item in part)
                        ranges[(group == "TradeParams" ? "TradeParams." : "") + item.Key] = item.Value;
                }
                if (link.GetProperty("Id").GetString() != meta.GetProperty("StrategyId").GetString()) ranges.Clear();
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException or IOException)
            {
                ranges.Clear();
            }
        }
        return ranges;
    }

    public object Read(string run, long offset, long binary, string? columns = null, bool detail = false, string? previous = null)
    {
        if (offset < 0 || binary < 0) throw new InvalidDataException("Geçersiz konum.");
        bool current = run == "Current";
        string folder = Folder(run);
        string PathOf(string file) => Path.Combine(folder, file);
        var manifest = Json(PathOf("Run.json"));
        string id = manifest.GetProperty("RunId").GetString()!;
        var state = current ? Json(Path.Combine(home, "inputs", DirectoryName, "OptimizationState.json")) : manifest;
        if (state.GetProperty("RunId").GetString() != id)
            throw new IOException("Yeni tarama hazırlanıyor.");
        var meta = Regular(PathOf("Viewer.json")) ? Json(PathOf("Viewer.json")) : state;
        bool Has(string file) => Regular(PathOf(file)) &&
            (!current || state.GetProperty("Files").TryGetProperty(file, out _));
        long Limit(string file, FileStream stream)
        {
            long length = current ? state.GetProperty("Files").GetProperty(file).GetProperty("Length").GetInt64() : stream.Length;
            if (length > stream.Length) throw new IOException("Son kayıt henüz hazır değil.");
            return length;
        }
        using var index = Open(PathOf(Index));
        long end = Limit(Index, index);
        bool csv = Has(Csv);
        bool hasCurves = Has("ReturnCurves.bin");
        using var log = csv ? Open(PathOf(Csv)) : Has(Txt) ? Open(PathOf(Txt)) : null;
        long logEnd = log == null ? 0 : Limit(csv ? Csv : Txt, log);
        var titles = Titles(log, csv);
        using var bin = Has(Binary) ? Open(PathOf(Binary)) : null;
        long binEnd = 0;
        JsonElement header = default;
        if (bin != null)
        {
            binEnd = Limit(Binary, bin);
            Span<byte> magic = stackalloc byte[4];
            bin.ReadExactly(magic);
            if (!magic.SequenceEqual("OPT1"u8)) throw new InvalidDataException("Beklenen biçim OPT1.");
            header = Block(bin, binEnd, true);
            if (header.GetProperty("RunId").GetString() != id) throw new InvalidDataException("STB farklı koşuma ait.");
        }
        if (offset > end || (!string.IsNullOrEmpty(previous) && previous != id))
        {
            offset = binary = 0;
            columns = null;
        }
        if (bin != null && binary > 0) bin.Position = binary;
        index.Position = offset;
        using var lines = new StreamReader(index, Encoding.UTF8, false, 65536, true);
        List<object> rows = [];
        string[] fields = [], parameters = [], selected = [];
        int[] mapping = [], legacyMap = [], hiddenMap = [];
        string[] hidden = [];
        int netIndex = -1, grossIndex = -1, commissionIndex = -1;
        string[] legacyTitles = [];
        bool legacy = false;
        long start = offset;
        long plannedEnd = meta.TryGetProperty("OptimizationTo", out var to) ? to.GetInt64() : -1;
        if (current && state.TryGetProperty("OptimizationTo", out var activeEnd)) plannedEnd = activeEnd.GetInt64();
        while (offset < end && rows.Count < (detail ? 1 : 1500) && lines.ReadLine() is string line)
        {
            long at = offset;
            long next = offset + Encoding.UTF8.GetByteCount(line) + 2;
            if (next > end) break;
            var row = JsonSerializer.Deserialize<Row>(line) ?? throw new InvalidDataException("Eksik aday.");
            if (rows.Count == 0)
            {
                var info = bin != null ? header : meta;
                string[] keys = info.TryGetProperty("Header", out var h) ? h.Deserialize<string[]>()! : [];
                int count = row.Parameters.Length;
                parameters = keys.Length > 0 ? keys.Skip(2).Take(count).ToArray() :
                    titles.Skip(titles.FirstOrDefault() == "CombNo" ? 1 : 2).Take(count).ToArray();
                if (parameters.Length != count) parameters = Enumerable.Range(1, count).Select(i => $"Param{i}").ToArray();
                string[] metrics = keys.Skip(2 + count).Take(row.Metrics.Length).ToArray();
                if (metrics.Length == 0 && titles.FirstOrDefault() == "Number")
                    metrics = titles.Skip(2 + count).Take(row.Metrics.Length).ToArray();
                if (metrics.Length == 0 && Regular(PathOf("Config")) && Regular(PathOf("Config/" + ConfigKey + ".json")))
                {
                    var config = Json(PathOf("Config/" + ConfigKey + ".json"));
                    if (config.TryGetProperty("Default", out var defaults) && defaults.TryGetProperty("ResultFields", out var f))
                        metrics = f.Deserialize<string[]>()!;
                }
                if (metrics.Length != row.Metrics.Length)
                    metrics = Enumerable.Range(1, row.Metrics.Length).Select(i => $"Metric{i}").ToArray();
                string[] basic = ["Number", "Status", .. parameters, .. metrics, "Milliseconds", "Message"];
                netIndex = Array.IndexOf(basic, "NetProfit");
                grossIndex = Array.IndexOf(basic, "GrossProfit");
                commissionIndex = Array.IndexOf(basic, "Commission");
                fields = basic.Concat(["NetProfit", "GrossProfit", "GrossProfitFactor"]).Concat(titles.Where(k => k is not ("CombNo" or "ExecTime(ms)"))).Distinct().ToArray();
                selected = detail ? fields : columns == null
                    ? fields.Take(24).ToArray()
                    : columns.Split(',').Select(s => int.TryParse(s, out int i) ? i : -1).Where(i => i >= 0 && i < fields.Length).Distinct().Take(40).Select(i => fields[i]).ToArray();
                int MapColumn(string key)
                {
                    int index = Array.IndexOf(basic, key);
                    if (key == "NetProfit") index = basic.Length;
                    if (key == "GrossProfit") index = basic.Length + 1;
                    if (key == "GrossProfitFactor" && index < 0) index = basic.Length + 2;
                    return index >= 0 ? index : ~Array.IndexOf(titles, key);
                }
                mapping = selected.Select(MapColumn).ToArray();
                // Tablo sütunu gizlendiğinde grafik için yalnızca eksik hızlı metrikleri ekle.
                string[] quick = ["NetReturnPercent", "GrossReturnPercent", "NetScore", "Commission",
                    "MaxDrawdown", "MaxDrawdownPercent", "GrossMaxDrawdownPercent", "WinRate", "ProfitFactor", "GrossProfitFactor", "Trades"];
                if (meta.TryGetProperty("Reference", out var reference) && reference.ValueKind == JsonValueKind.Object)
                    quick = [.. quick, .. metrics, "Milliseconds", "Message"];
                hidden = quick.Concat(parameters).Intersect(fields).Except(selected).ToArray();
                hiddenMap = hidden.Select(MapColumn).ToArray();
                if (row.ConsoleCells == null)
                {
                    legacyTitles = LegacyKeys(folder, [.. metrics, "Milliseconds"]);
                    legacyMap = legacyTitles.Select(k => fields.Contains(k) ? MapColumn(k) : int.MinValue).ToArray();
                }
            }
            var range = csv ? row.Csv : row.Txt;
            string[] extra = [];
            if (log != null && range != null && (mapping.Any(i => i < 0) || hiddenMap.Any(i => i < 0) || row.ConsoleCells == null ||
                (row.GrossProfitFactor == null && titles.Contains("All.Gross.ProfitFactor"))))
            {
                if (range.Offset < 0 || range.Length is < 1 or > 8388608 || range.Offset > logEnd - range.Length)
                    throw new InvalidDataException("Ayrıntı sınırı geçersiz.");
                log.Position = range.Offset;
                var bytes = new byte[range.Length];
                log.ReadExactly(bytes);
                extra = Cells(Encoding.UTF8.GetString(bytes).TrimEnd('\r', '\n'), csv);
            }
            double? Logged(int index, string key, string alias)
            {
                if (index >= 2 + row.Parameters.Length)
                    return row.Metrics[index - 2 - row.Parameters.Length];
                string? text = extra.ElementAtOrDefault(Array.IndexOf(titles, key)) ??
                    extra.ElementAtOrDefault(Array.IndexOf(titles, alias));
                return double.TryParse(text, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double n) && double.IsFinite(n) ? n : null;
            }
            double? net = row.NetProfit ?? Logged(netIndex, "NetProfit", "Portfolio.Net.NetProfit");
            double? gross = row.GrossProfit ?? Logged(grossIndex, "GrossProfit", "LastBar.GrossReturnAmount") ??
                net + Logged(commissionIndex, "Commission", "Portfolio.Net.TotalCommission");
            double? grossPf = row.GrossProfitFactor ?? Logged(-1, "GrossProfitFactor", "All.Gross.ProfitFactor");
            object?[] basicValues = [row.Number, row.Status, .. row.Parameters, .. row.Metrics.Cast<object?>(),
                row.Milliseconds, row.Message, net, gross, grossPf];
            object? Cell(int i) => i >= 0 ? basicValues[i] : extra.ElementAtOrDefault(~i);
            object?[] values = mapping.Select(Cell).ToArray();
            var supplement = hiddenMap.Length == 0 ? null : hiddenMap.Select(Cell).ToArray();
            long position = bin?.Position ?? 0;
            object? analysis = null;
            if (bin != null)
            {
                var block = Block(bin, binEnd, detail);
                if (detail)
                {
                    if (block.GetProperty("row").GetProperty("Number").GetInt64() != row.Number)
                        throw new InvalidDataException("Aday numarası eşleşmedi.");
                    analysis = block.GetProperty("analysis");
                }
            }
            string? console = row.ConsoleCells;
            string[]? headings = row.ConsoleTitles;
            if (console == null)
            {
                legacy = true;
                if (rows.Count == 0) headings = ["#", "[cur/tot]", .. legacyTitles, .. parameters, "#"];
                string total = meta.TryGetProperty("TotalCombinations", out var count) ? count.ToString() : "—";
                string Value(int i) => Convert.ToString(i >= 0 ? basicValues[i] : extra.ElementAtOrDefault(~i),
                    System.Globalization.CultureInfo.InvariantCulture) is { Length: > 0 } text ? text : "—";
                string number = row.Number.ToString();
                console = string.Join('\t', new string[] { number, $"[{number}/{total}]" }
                    .Concat(legacyMap.Select(Value)).Concat(row.Parameters).Append(number));
            }
            string note = row.Status == "Completed" ? "" : $"{row.Status} {row.Message}";
            rows.Add(new { at, binary = position, values, supplement, analysis, console, headings, note, net, gross });
            offset = next;
        }
        if (current && Json(PathOf("Run.json")).GetProperty("RunId").GetString() != id)
            throw new IOException("Koşum değişti.");
        return new { id, start, offset, end, plannedEnd, legacy, hasCurves, binary = bin?.Position ?? 0, hasBinary = bin != null,
            meta, fields, parameters, selected, hidden, rows,
            ranges = offset == 0 && !meta.TryGetProperty("Ranges", out _) && Regular(PathOf("Config"))
                ? ArchivedRanges(PathOf("Config"), meta) : null };
    }
}
