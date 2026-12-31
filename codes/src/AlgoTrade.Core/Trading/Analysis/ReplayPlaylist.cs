using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

public sealed record ReplayTrack(string File, string Label = "", string Sha256 = "");

// Yalnızca arşivlere başvuru tutar. Gösterilen ilk hesap ve ek seriler bellekte hazırlanır.
public sealed record ReplayPlaylist(ReplayTrack[] Tracks)
{
    public int Version { get; init; } = 1;
    public string[] Panels { get; init; } = ["NetReturn", "NetReturnPercent", "Position"];

    // Pozisyon paneli kapalı olsa da her hesabın OHLC yönü seçilebilir.
    public string[] ChartPanels() => Panels.Contains("Position") ? Panels : [.. Panels, "Position"];

    public static ReplayPlaylist Read(string path)
    {
        var playlist = JsonSerializer.Deserialize<ReplayPlaylist>(File.ReadAllBytes(path))
            ?? throw new InvalidDataException("Replay listesi boş.");
        playlist.Validate();
        return playlist;
    }

    private static readonly Dictionary<string, string> Titles = new()
    {
        ["NetReturn"] = "Net Getiri",
        ["NetReturnPercent"] = "Net Getiri %",
        ["Position"] = "Pozisyon",
        ["Signal"] = "Sinyal",
        ["RealizedPnL"] = "Gerçekleşen Net K/Z",
        ["OpenPnL"] = "Açık Net K/Z"
    };

    private void Validate()
    {
        if (Version != 1 || Tracks is not { Length: > 0 } || Panels is not { Length: > 0 } ||
            Panels.Distinct().Count() != Panels.Length ||
            Panels.Any(p => p == null || !Titles.ContainsKey(p)))
            throw new InvalidDataException("Replay sürümü, kaynak listesi veya panel seçimi geçersiz.");
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var track in Tracks)
        {
            if (track == null || string.IsNullOrWhiteSpace(track.File) || !paths.Add(track.File) ||
                track.Label == null || track.Label.Length > 120 || track.Label.Any(char.IsControl) ||
                track.Sha256 == null)
                throw new InvalidDataException("Eksik veya yinelenen Replay kaynağı ya da geçersiz etiket.");
        }
    }

    public void SaveNew(string path)
    {
        Validate();
        string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true })
            .ReplaceLineEndings("\r\n");
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, json + "\r\n");
            File.Move(temporary, path);
        }
        finally { File.Delete(temporary); }
    }

    // Seçim ekranı için yalnızca STB başlığını oku.
    public static string Describe(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        var header = archive.GetEntry("manifest.json");
        if (header == null || header.Length is < 1 or > 4194304)
            throw new InvalidDataException("STB başlığı geçersiz.");
        using var stream = header.Open();
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        var meta = root.GetProperty("Metadata");
        return $"{meta.GetProperty("GrafikSembol")} · {meta.GetProperty("GrafikPeriyot")} · {root.GetProperty("Strategy")} · {root.GetProperty("Count")} bar";
    }

    public static string[] Sources(string root)
    {
        var folder = new DirectoryInfo(root);
        var options = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
        return folder.Exists && folder.LinkTarget == null
            ? folder.EnumerateFiles("*.stb", options).OrderByDescending(f => f.LastWriteTimeUtc)
                .ThenBy(f => f.FullName, StringComparer.OrdinalIgnoreCase)
                .Select(f => Path.GetRelativePath(root, f.FullName).Replace('\\', '/')).ToArray()
            : [];
    }

    public (SavedRun Primary, ReplayPlaylist Resolved) Prepare(string root, Action<string> log, CancellationToken token)
    {
        Validate();
        // Listeler elle düzenlenebilir. Yalnızca taramada bulunan göreli yollar kabul edilir.
        var files = Sources(root).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var tracks = new ReplayTrack[Tracks.Length];
        var plots = new List<StrategyPlot>();
        SavedRun primary = null!;
        for (int index = 0; index < Tracks.Length; index++)
        {
            CheckStop(token);
            var track = Tracks[index];
            if (!files.Contains(track.File))
                throw new InvalidDataException($"STB bulunamadı veya arşiv dizini dışında: {track.File}");
            string path = Path.Combine(root, track.File);
            log($"[Replay {index + 1}/{Tracks.Length}] {track.File}");
            using var input = File.OpenRead(path);
            string hash = Convert.ToHexString(SHA256.HashData(input));
            if (track.Sha256.Length > 0 && !hash.Equals(track.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"STB içeriği değişmiş: {track.File}. Tarihli arşiv seçin.");
            CheckStop(token);
            var run = SingleTraderBinary.LoadBinary(path);
            if (index == 0) primary = run;
            string label = string.IsNullOrWhiteSpace(track.Label) ? run.Lists.StrategyName : track.Label.Trim();
            tracks[index] = new(track.File, label, hash);
            string name = $"{index + 1} · {label}";
            Append(primary, run, name, plots, token);
            log($"  {name} · {run.Data.Bars.Count} bar · Net {run.Lists.NetReturnAmountList[run.Lists.LastBarIndex]:F2}");
        }
        CheckStop(token);
        primary.Lists.PlotSeries = [.. plots, .. primary.Lists.PlotSeries];
        return (primary, this with { Tracks = tracks });
    }

    private static void CheckStop(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException();
    }

    private void Append(SavedRun primary, SavedRun run, string name, List<StrategyPlot> plots, CancellationToken token)
    {
        var bars = run.Data.Bars;
        var source = primary.Data.Bars;
        var lists = run.Lists;
        string Symbol(SavedRun item) => item.Data.Metadata["GrafikSembol"].Trim();
        string Period(SavedRun item) => StockPeriod.Normalize(item.Data.Metadata["GrafikPeriyot"].Trim());
        if (!Symbol(primary).Equals(Symbol(run), StringComparison.OrdinalIgnoreCase) || Period(primary) != Period(run)
            || bars.Count != source.Count || bars.Count == 0 || lists.FirstBarIndex != 0 || lists.BarCount != bars.Count)
            throw new InvalidDataException($"{name} · Sembol, periyot veya tam bar aralığı uyuşmuyor.");

        int count = bars.Count;
        var keys = ChartPanels();
        var series = keys.Select(panel => new StrategyPlot("Replay · " + Titles[panel], name, new double[count])).ToArray();
        for (int i = 0; i < count; i++)
        {
            if (i % RunStop.ChunkSize == 0) CheckStop(token);
            var a = source[i];
            var b = bars[i];
            if (a.DateTime != b.DateTime || a.Open != b.Open || a.High != b.High || a.Low != b.Low || a.Close != b.Close)
                throw new InvalidDataException($"{name} · Zaman veya OHLC uyuşmuyor · #{i} · {b.DateTime:yyyy-MM-dd HH:mm}");
            for (int j = 0; j < keys.Length; j++)
                series[j].Values[i] = keys[j] switch
                {
                    "NetReturn" => lists.NetReturnAmountList[i],
                    "NetReturnPercent" => lists.NetReturnAmountPercentList[i],
                    "Position" => lists.PositionsList[i],
                    "Signal" => lists.SignalsList[i],
                    "RealizedPnL" => lists.NetRealizedProfitAmountList[i],
                    "OpenPnL" => lists.NetUnrealizedProfitAmountList[i],
                    _ => throw new InvalidDataException("Geçersiz Replay paneli.")
                };
        }
        plots.AddRange(series);
    }
}
