using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Scanning;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ScanStrategy(string Key, string Id, string Version, bool Enabled = true)
{
    public JsonElement Args { get; init; } = JsonSerializer.SerializeToElement(new { });
}

[JsonConverter(typeof(ScanSelectionConverter))]
public sealed record ScanSelection(bool AutoDiscover, string[] List);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ScanOverride(ScanSelection? Symbols = null, ScanSelection? TimeFrames = null,
    string[]? ExcludeSymbols = null, string[]? ExcludeTimeFrames = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ScannerSettings(int Id, string Mode, ScanSelection Symbols,
    ScanSelection TimeFrames, ScanStrategy[] Strategies, string StartMode = "Auto",
    bool ParallelEnabled = false, int ThreadCount = 2, int CurveSamples = 512)
{
    public string ConsoleMode { get; init; } = "Detailed";
    public string Market { get; init; } = "";
    public string[] Markets { get; init; } = [];
    public string[] ExcludeSymbols { get; init; } = [];
    public string[] ExcludeTimeFrames { get; init; } = [];
    public Dictionary<string, ScanOverride> Overrides { get; init; } = new();
}

internal sealed record ScanSeries(string Market, string Folder, string Symbol, string Period, string File, long Size, long Modified)
{
    public void Verify()
    {
        var info = new FileInfo(File);
        if ((info.Exists ? info.Length : -1) != Size || (info.Exists && info.LastWriteTimeUtc.Ticks != Modified))
            throw new InvalidDataException($"Tarama verisi değişti: {Symbol} / {Period}");
    }
}

internal sealed class ScanPlan
{
    internal readonly ScannerSettings Settings;
    internal readonly ScanSeries[] Series;
    private readonly Dictionary<string, AppSettings[]> profiles = new();
    internal readonly string Fingerprint;
    private readonly Dictionary<string, (long Length, long Modified, string Digest)> signals = new();
    private readonly Dictionary<ScanSeries, string[]> inputs = new();

    internal void VerifySignals(ScanSeries series)
    {
        if (inputs.TryGetValue(series, out var paths))
            foreach (string file in paths)
            {
                var info = new FileInfo(file);
                var expected = signals[file];
                if ((info.Exists ? info.Length : -1) != expected.Length ||
                    (info.Exists && info.LastWriteTimeUtc.Ticks != expected.Modified))
                    throw new InvalidDataException($"Sinyal dosyası değişti: {file}");
            }
    }
    internal readonly StrategyManager Scripts;
    internal readonly AppSettings App;
    private readonly Dictionary<(string Market, string Symbol), MultipleTraderProfile> groups = new();
    private readonly Func<IConsensusStrategy> consensus = null!;
    internal int Width => Settings.Mode == "Consensus" ? 1 : Settings.Strategies.Length + (Settings.Mode == "Both" ? 1 : 0);

    internal ScanPlan(string home)
    {
        string path = Path.Combine(home, "inputs/configs/appConfig/AppConfig.json");
        App = AppConfigLoader.Load(path).AppSettings;
        var settings = AppConfigLoader.ReadScanner(path);
        if (settings.ConsoleMode is not ("Detailed" or "Compact"))
            throw new InvalidDataException("ConsoleMode için Compact veya Detailed seçin.");
        if (settings.Mode is not ("Independent" or "Consensus" or "Both") ||
            settings.ThreadCount < 1 || settings.CurveSamples is < 2 or > 4096 ||
            settings.Strategies == null || settings.Strategies.Any(x => x == null))
            throw new InvalidDataException("StrategyScannerConfig Mode, Strategies, ThreadCount veya CurveSamples geçersiz.");
        Settings = settings with { Strategies = settings.Strategies.Where(x => x.Enabled).ToArray() };
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Main" };
        foreach (var spec in Settings.Strategies)
        {
            CheckPart(spec.Key);
            if (!keys.Add(spec.Key) || spec.Args.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"Tekrarlı veya geçersiz strateji anahtarı: {spec.Key}");
        }
        if (Settings.Strategies.Length == 0) throw new InvalidDataException("En az bir etkin strateji seçin.");
        Series = ScanMarkets.Discover(App, Settings);
        if (Series.Length == 0) throw new InvalidDataException("Taranacak sembol ve periyot bulunamadı.");
        var accounts = Series.Where(x => x.Size >= 0).Select(x => (x.Market, x.Symbol)).Distinct().ToArray();
        foreach (var market in accounts.GroupBy(x => x.Market))
        {
            string[] symbols = market.Select(x => x.Symbol).ToArray();
            profiles.Add(market.Key, Settings.Strategies.Select(x =>
                AppConfigLoader.ScanProfiles(App, x, symbols, market.Key)).ToArray());
        }
        var sources = profiles.Values.SelectMany(p => p).Select(x => x.StrategyFile).Distinct().ToDictionary(file => file, File.ReadAllText);
        Scripts = new StrategyManager { Sources = sources };
        string consensusCode = "";
        if (Settings.Mode != "Independent" && accounts.Length > 0)
        {
            foreach (var (market, symbol) in accounts)
            {
                var children = profiles[market].Select((p, i) =>
                {
                    var child = p.ForSymbol(symbol);
                    var spec = Settings.Strategies[i];
                    return new ChildProfile(spec.Key, spec.Key, new AccountProfile(child.TradeParams, child.Reports),
                        child.StrategyId, child.StrategyVersion, child.StrategyVersionName, child.StrategyFile, child.StrategyArgs);
                }).ToArray();
                var group = AppConfigLoader.ReadMultipleTrader(profiles[market][0], symbol, scanChildren: children);
                groups.Add((market, symbol), group with { Workers = Settings.ParallelEnabled ? 1 : group.Workers });
            }
            string file = groups[accounts[0]].ConsensusFile;
            consensusCode = File.ReadAllText(file);
            consensus = ConsensusLoader.Compile(file);
        }

        // Çalışan sayısı ve başlangıç modu sonuçları değiştirmez.
        var identity = new
        {
            Version = 2, Settings.Mode, Settings.Strategies, Settings.CurveSamples, Series,
            Filter = Filter(""), App.ValidateTrader, consensusCode,
            Sources = sources,
            Accounts = accounts.Select(a => profiles[a.Market].Select(p => p.ForSymbol(a.Symbol)).Select(x =>
                new { x.MarketId, x.StrategyArgs, x.TradeParams })),
            Groups = groups.Values.Select(g => new { g.Id, g.Name, g.ConsensusArgs, g.ReEntry, g.Main.Parameters })
        };
        byte[] plan = JsonSerializer.SerializeToUtf8Bytes(identity);
        if (Settings.Strategies.Any(x => x.Id == "ReplaySignalStrategy"))
        {
            foreach (var series in Series.Where(x => x.Size >= 0))
            {
                string[] paths = profiles[series.Market].Select(x => x.ForSymbol(series.Symbol))
                    .Where(p => p.StrategyId == "ReplaySignalStrategy")
                    .SelectMany(p => SignalReader.Inputs(p.StrategyArgs, series.Symbol, series.Period)).Distinct().ToArray();
                inputs.Add(series, paths);
                foreach (string file in paths)
                    if (!signals.ContainsKey(file))
                    {
                        var info = new FileInfo(file);
                        signals.Add(file, info.Exists
                            ? (info.Length, info.LastWriteTimeUtc.Ticks, SignalReader.Digest(file))
                            : (-1, 0, "missing"));
                    }
            }
        }
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(plan);
        foreach (var pair in signals)
            hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(new { pair.Key, pair.Value.Digest }));
        Fingerprint = Convert.ToHexString(hash.GetHashAndReset());
    }

    internal MultipleTraderProfile Group(ScanSeries series) => groups[(series.Market, series.Symbol)];
    internal Func<IConsensusStrategy> Consensus => consensus;

    internal ReadDataSettings Filter(string file) => Filter(App, file);
    internal static ReadDataSettings Filter(AppSettings app, string file) => app.ReadData.ReadMode switch
    {
        ReadMode.SingleData => app.ReadData.ReadSingleData.SingleData with { StockDataFile = file },
        ReadMode.SingleSymbolSinglePeriod => app.ReadData.ReadSingleData.SingleSymbolSinglePeriod.ForFile(file),
        _ => app.ReadData.ReadMultipleData.ForFile(file)
    };

    internal AppConfig Account(int index, ScanSeries series)
    {
        var p = series.Size < 0 ? App : profiles[series.Market][index].ForSymbol(series.Symbol);
        var read = App.ReadData with
        {
            ReadMode = ReadMode.SingleData,
            ReadSingleData = App.ReadData.ReadSingleData with { SingleData = Filter(series.File) }
        };
        return new AppConfig(p with
        {
            ReadData = read, SingleTraderCount = 1, ConfigFiles = App.ConfigFiles,
            Profiles = new Dictionary<string, AppSettings>()
        });
    }

    internal static void CheckPart(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value is "." or ".." || value.EndsWith('.') || value.Trim() != value ||
            value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || value.Contains('/') || value.Contains('\\'))
            throw new InvalidDataException($"Geçersiz tarama anahtarı: {value}");
    }
}
