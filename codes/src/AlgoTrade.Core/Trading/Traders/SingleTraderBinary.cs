using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

// Arşivden açılan grafik bir strateji veya çalışan işlem motoru gerektirmez.
public sealed record SavedRun(LoadedStockData Data, TraderLists Lists, ChartSettings ChartSettings,
    JsonElement Results)
{
    public string ArchivePath { get; internal init; } = "";
    internal Dictionary<string, IReadOnlyList<double>> ReportIndicators { get; } = new();

    public JsonElement GetRiskSummary()
    {
        var run = ReportRun.FromArchive(this, new ReportSettings(new Dictionary<string, string>()), SingleTraderBinary.Json);
        return new Reports.SingleTraderReport(run, string.Empty).RiskSummary();
    }

    public void WriteReports(string directory, ReportSettings reports)
    {
        if (reports.Enabled && reports.HasReports)
        {
            var run = ReportRun.FromArchive(this, reports, SingleTraderBinary.Json);
            new Reports.SingleTraderReport(run, directory).Save();
        }
    }
}

public sealed class SingleTraderBinary
{
    private const int Version = 2;
    private sealed record Plot(string Panel, string Name, bool IsSignal);
    // JSON sayısında 3 ve 3.0 ayrımı kaybolabilir. Form ve doğrulama için özgün türü sakla.
    private sealed record Parameter(string Key, string Label, JsonElement Value, double? Min, double? Max,
        string[]? Choices, int? AverageIndex, bool? Integer)
    {
        public static Parameter From(StrategyParameter p) =>
            new(p.Key, p.Label, JsonSerializer.SerializeToElement(p.Value), p.Min, p.Max,
                p.Choices, p.AverageIndex, p.Value is int);

        public StrategyParameter Restore()
        {
            // Eski STB dosyalarında Integer yoktur. Kesirli sınırlar ondalık parametreyi belirtir.
            bool integer = Integer ?? (Min.GetValueOrDefault() % 1 == 0 && Max.GetValueOrDefault() % 1 == 0);
            object value = Value.ValueKind switch
            {
                JsonValueKind.String => Value.GetString()!,
                JsonValueKind.True or JsonValueKind.False => Value.GetBoolean(),
                JsonValueKind.Number when integer && Value.TryGetInt32(out int number) => number,
                JsonValueKind.Number => Value.GetDouble(),
                _ => throw new InvalidDataException($"Geçersiz strateji parametresi: {Key}")
            };
            return new StrategyParameter(Key, Label, value, Min, Max, Choices, AverageIndex);
        }
    }

    private sealed record Header(int Version, int Count, double Capital, Dictionary<string, string> Metadata,
        string Strategy, Parameter[] Parameters, string[] Indicators, Plot[] Plots, ChartSettings Chart, string[]? ReportNames = null, string CacheKey = "",
        string[]? ExtraIndicators = null);

    internal static readonly JsonSerializerOptions Json = new()
    {
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly SingleTrader trader;
    private readonly LoadedStockData data;
    private readonly AppSettings settings;
    private readonly DateTime started;
    public DateTime StartTime => started;
    private readonly string script;
    private readonly Dictionary<string, IReadOnlyList<double>> reportIndicators;

    // Terminate veri bağlantısını bırakmadan önce alınır. Yazma analiz tamamlandıktan sonra yapılır.
    private readonly bool cacheable;

    public SingleTraderBinary(SingleTrader trader, AppSettings settings, bool cacheable = true)
    {
        this.cacheable = cacheable && trader.Strategy is not ReplaySignalStrategy;
        this.trader = trader;
        this.settings = settings;
        data = trader.Data;
        started = trader.RunStart;
        // Rapor yazımı sözlüğü temizlese bile sonradan açılan grafik arşivinin serileri korunur.
        reportIndicators = new(trader.ReportIndicators);
        script = trader.Strategy is StrategyBase strategy ? strategy.ScriptSource : "";
    }

    public void SaveBinary(string filePath) => SaveBinary(filePath, "");

    public void SaveBinary(string filePath, string inputCopy) => SaveBinary(filePath, inputCopy, settings.Reports.KeepHistory);

    // Grup dizini zaten koşuma özgüdür, ikinci bir tarihli STB gerekmez.
    public void SaveGroupAccount(string filePath, BarProgress? progress = null) => SaveBinary(filePath, "", false, progress);

    private void SaveBinary(string filePath, string inputCopy, bool keepHistory, BarProgress? progress = null)
    {
        var lists = trader.Lists;
        if (!trader.AnalysisCompleted || !lists.IsFinalized || started != trader.RunStart ||
            data.Bars.Count == 0 || lists.DataCount != data.Bars.Count)
            throw new InvalidOperationException("Arşiv için tamamlanmış koşum gerekli.");

        string target = BinaryPath(filePath);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        string suffix = "." + Guid.NewGuid().ToString("N") + ".tmp";
        string temp = target + suffix;
        string copy = string.IsNullOrWhiteSpace(inputCopy) ? "" : BinaryPath(inputCopy);
        if (copy.Length > 0)
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
        try
        {
            using (var archive = ZipFile.Open(temp, ZipArchiveMode.Create))
            {
                Stream Entry(string key) => archive.CreateEntry(key, CompressionLevel.Fastest).Open();
                var header = new Header(Version, data.Bars.Count, lists.InitialCapital, new(data.Metadata),
                    lists.StrategyName, lists.StrategyParameters.Select(Parameter.From).ToArray(), lists.PlotIndicators.Keys.ToArray(),
                    lists.PlotSeries.Select(p => new Plot(p.Panel, p.Name, p.IsSignal)).ToArray(), settings.ChartSettings,
                    reportIndicators.Keys.ToArray(), cacheable ? RunCache.Key(data, settings, script) : "");
                if (RunStop.Check()) return;
                foreach (var (name, bytes) in settings.ConfigFiles)
                {
                    using var config = Entry("configs/" + name);
                    config.Write(bytes);
                }
                if (script.Length > 0)
                {
                    using var source = new StreamWriter(Entry("strategy/" + Path.GetFileName(settings.StrategyFile)));
                    source.Write(script);
                }
                // Grafik ve raporda aynı gösterge dizisini iki kez saklama.
                var extra = reportIndicators.Where(pair =>
                    !lists.PlotIndicators.TryGetValue(pair.Key, out var values) || !ReferenceEquals(values, pair.Value)).ToArray();
                if (extra.Length > 0)
                {
                    using var output = new BinaryWriter(new BufferedStream(Entry("indicators.bin"), 65536));
                    foreach (var (_, values) in extra)
                    {
                        int processed = 0;
                        foreach (double value in values)
                        {
                            if (RunStop.AtBoundary(processed++)) return;
                            output.Write(value);
                        }
                    }
                }
                header = header with { ExtraIndicators = extra.Select(p => p.Key).ToArray() };
                using (var stream = Entry("manifest.json"))
                    JsonSerializer.Serialize(stream, header, Json);
                if (RunStop.Check()) return;
                using (var stream = Entry("executions.json"))
                    lists.WriteExecutions(stream);
                using (var writer = new BinaryWriter(new BufferedStream(Entry("data.bin"), 65536)))
                {
                    RunCache.WriteBars(writer, data, interruptible: true);
                    if (RunStop.Check()) return;
                    foreach (var values in lists.PlotIndicators.Values.Concat(lists.PlotSeries.Select(p => p.Values)))
                    {
                        int processed = 0;
                        foreach (double value in values)
                        {
                            if (RunStop.AtBoundary(processed++)) return;
                            writer.Write(value);
                        }
                    }
                    lists.WriteBars(writer, progress);
                    if (RunStop.Check()) return;
                }
                // Performances.Rows.Trade kapalı işlemleri ve varsa açık işlemi bir kez saklar.
                using (var stream = Entry("results.json"))
                    JsonSerializer.Serialize(stream, new
                    {
                        trader.Id, trader.RunStart, trader.RunEnd, trader.ResetTime, trader.LastSignal, trader.ProcessedBarCount,
                        settings.StrategyId, settings.StrategyVersion, settings.StrategyVersionName,
                        settings.MarketId, settings.ReadData,
                        StrategyArgs = settings.StrategyArgs.ValueKind == JsonValueKind.Undefined
                            ? JsonSerializer.SerializeToElement(new { }) : settings.StrategyArgs,
                        trader.TradeParams, trader.Position, trader.Statistics, trader.Metrics, trader.Performances,
                        trader.TradeHistory.ClosedNetProfit,
                        SignalCounts = Enum.GetValues<TradeSignals>().ToDictionary(s => s.ToString(), trader.GetSignalCount)
                    }, Json);
            }
            // Sıkıştırmayı bir kez yap. Her iki klasörde de yalnızca tamamlanan dosyayı yayımla.
            if (RunStop.Check()) return;
            if (copy.Length > 0)
                File.Copy(temp, copy + suffix);
            if (keepHistory)
                SaveHistory(temp, target, copy);
            File.Move(temp, target, true);
            if (copy.Length > 0)
                File.Move(copy + suffix, copy, true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
            if (copy.Length > 0 && File.Exists(copy + suffix)) File.Delete(copy + suffix);
        }
    }

    private void SaveHistory(string source, string target, string copy)
    {
        string symbol = AppSettings.SymbolKey(data.Metadata["GrafikSembol"]);
        string period = StockPeriod.Normalize(data.Metadata["GrafikPeriyot"].Trim());
        string stamp = started.ToString("yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture);
        string stem = Path.GetFileNameWithoutExtension(target);
        string suffixName = $"_{symbol}_{period}";
        string prefix = stem.EndsWith(suffixName, StringComparison.OrdinalIgnoreCase)
            ? $"{stem}_{stamp}" : $"{stem}{suffixName}_{stamp}";
        foreach (char invalid in Path.GetInvalidFileNameChars())
            prefix = prefix.Replace(invalid, '_');
        string folder = Path.GetDirectoryName(target)!;
        string input = copy.Length > 0 ? Path.GetDirectoryName(copy)! : "";
        string name = prefix + ".stb";
        int suffix = 0;
        while (File.Exists(Path.Combine(folder, name)) || (input.Length > 0 && File.Exists(Path.Combine(input, name))))
            name = prefix + "_" + (++suffix).ToString(System.Globalization.CultureInfo.InvariantCulture) + ".stb";

        void Publish(string directory)
        {
            string path = Path.Combine(directory, name);
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.Copy(source, temp);
                File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
        Publish(folder);
        if (input.Length > 0) Publish(input);
    }

    private static StockData ReadBar(BinaryReader reader) => new StockData
    {
        Id = reader.ReadInt32(), DateTime = DateTime.FromBinary(reader.ReadInt64()),
        Date = DateTime.FromBinary(reader.ReadInt64()), Time = TimeSpan.FromTicks(reader.ReadInt64()),
        Open = reader.ReadDouble(), High = reader.ReadDouble(), Low = reader.ReadDouble(),
        Close = reader.ReadDouble(), Volume = reader.ReadInt64(), Size = reader.ReadInt64()
    };

    // Yalnız fiyat bölümünü sırayla oku. Gösterge ve işlem dizilerini belleğe alma.
    public static SortedDictionary<DateOnly, double> ReadDailyCloses(string filePath, CancellationToken token)
    {
        using var archive = ZipFile.OpenRead(BinaryPath(filePath));
        var manifest = archive.GetEntry("manifest.json");
        if (manifest == null || manifest.Length is <= 0 or > 4194304)
            throw new InvalidDataException("STB başlığı okunamadı.");
        using var input = manifest.Open();
        using var doc = JsonDocument.Parse(input);
        var header = doc.RootElement;
        int count = header.GetProperty("Count").GetInt32();
        var payload = archive.GetEntry("data.bin");
        if (header.GetProperty("Version").GetInt32() != Version || count <= 0 ||
            payload == null || payload.Length < count * 76L)
            throw new InvalidDataException("STB fiyat bölümü geçersiz.");

        using var reader = new BinaryReader(new BufferedStream(payload.Open(), 65536));
        var closes = new SortedDictionary<DateOnly, double>();
        var last = DateTime.MinValue;
        for (int i = 0; i < count; i++)
        {
            if (i % 4096 == 0) token.ThrowIfCancellationRequested();
            var bar = ReadBar(reader);
            if (bar.DateTime < last || !double.IsFinite(bar.Close))
                throw new InvalidDataException("STB fiyatları veya zaman sırası geçersiz.");
            closes[DateOnly.FromDateTime(bar.DateTime)] = bar.Close;
            last = bar.DateTime;
        }
        return closes;
    }

    public static SavedRun LoadBinary(string filePath)
    {
        using var archive = ZipFile.OpenRead(BinaryPath(filePath));
        ZipArchiveEntry Entry(string name, long limit)
        {
            var entry = archive.GetEntry(name);
            if (entry == null || entry.Length < 1 || entry.Length > limit)
                throw new InvalidDataException($"Eksik veya geçersiz arşiv bölümü: {name}");
            return entry;
        }

        Header header;
        using (var stream = Entry("manifest.json", 4 * 1024 * 1024).Open())
            header = JsonSerializer.Deserialize<Header>(stream, Json) ?? throw new InvalidDataException("Boş kayıt.");
        if (header.Version is < 1 or > Version || header.Count <= 0 || header.Metadata == null ||
            !header.Metadata.ContainsKey("GrafikSembol") || !header.Metadata.ContainsKey("GrafikPeriyot") ||
            header.Indicators == null || header.Plots == null || header.Parameters == null || header.Chart == null)
            throw new InvalidDataException("Geçersiz veya desteklenmeyen STB kaydı.");

        int count = header.Count;
        long fixedBytes = count * (76L + 8L * (header.Indicators.Length + header.Plots.Length));
        var payload = Entry("data.bin", fixedBytes + count * 62L + 12);
        if (payload.Length < fixedBytes + 12 || payload.Length > GC.GetGCMemoryInfo().TotalAvailableMemoryBytes)
            throw new InvalidDataException("STB veri boyutu geçersiz veya kullanılabilir belleği aşıyor.");

        var lists = new TraderLists();
        lists.Init(count, header.Capital);
        lists.StrategyName = header.Strategy;
        lists.StrategyParameters = header.Parameters.Select(p => p.Restore()).ToArray();
        using (var stream = Entry("executions.json", 4096L * (count + 1L)).Open())
            lists.ReadExecutions(stream);
        var bars = new List<StockData>(count);
        using (var reader = new BinaryReader(new BufferedStream(payload.Open(), 65536)))
        {
            for (int i = 0; i < count; i++)
                bars.Add(ReadBar(reader));

            double[] ReadSeries()
            {
                var values = new double[count];
                for (int i = 0; i < count; i++) values[i] = reader.ReadDouble();
                return values;
            }
            lists.PlotIndicators = header.Indicators.ToDictionary(name => name, _ => ReadSeries());
            lists.PlotSeries = header.Plots.Select(p => new StrategyPlot(p.Panel, p.Name, ReadSeries(), p.IsSignal)).ToArray();
            lists.ReadBars(reader);
            if (reader.BaseStream.ReadByte() != -1)
                throw new InvalidDataException("Beklenmeyen ek STB verisi.");
        }
        using var results = Entry("results.json", int.MaxValue).Open();
        var run = new SavedRun(new LoadedStockData(bars, header.Metadata), lists, header.Chart,
            JsonSerializer.Deserialize<JsonElement>(results, Json)) { ArchivePath = filePath };
        var extra = new Dictionary<string, IReadOnlyList<double>>();
        if (header.ExtraIndicators is { Length: > 0 } names)
        {
            long length = checked(8L * count * names.Length);
            var entry = Entry("indicators.bin", length);
            if (length != entry.Length || length > GC.GetGCMemoryInfo().TotalAvailableMemoryBytes)
                throw new InvalidDataException("Rapor göstergelerinin uzunluğu geçersiz.");
            using var input = new BinaryReader(new BufferedStream(entry.Open(), 65536));
            foreach (string name in names)
            {
                var values = new double[count];
                for (int i = 0; i < count; i++)
                    values[i] = input.ReadDouble();
                extra.Add(name, values);
            }
        }
        foreach (string name in header.ReportNames ?? [])
        {
            if (extra.TryGetValue(name, out var values))
                run.ReportIndicators.Add(name, values);
            else if (lists.PlotIndicators.TryGetValue(name, out var plotted))
                run.ReportIndicators.Add(name, plotted);
            else
                throw new InvalidDataException($"Eksik rapor göstergesi: {name}");
        }
        return run;
    }

    private static string BinaryPath(string filePath)
    {
        if (!Path.GetExtension(filePath).Equals(".stb", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Dosya uzantısı .stb olmalı.", nameof(filePath));
        return Path.GetFullPath(filePath);
    }
}