using System.Globalization;
using System.Text.Json;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Indicators;

namespace AlgoTrade.Core.Trading.Analysis;

// Her çiftin ilk sayısı ±(BarNo+1), ikincisi teyit barıdır. Aynı barın iki yönü de korunur.
public sealed record ZigZagChartData(LoadedStockData Data, ZigZagSettings Settings, int[][] Events)
{
    public const string FileName = "ZigZag.zzb";
    private sealed record Header(Dictionary<string, string> Metadata, ZigZagSettings Settings, int Count);

    // Önizleme yalnızca seçili eşiği hesaplar. Kayıtlı olaylar ve ayarlar değişmez.
    public int[] Preview(double deviation)
    {
        if (!double.IsFinite(deviation) || deviation <= 0)
            throw new ArgumentOutOfRangeException(nameof(deviation));
        using var indicators = new IndicatorManager(Data.Bars.ToList());
        var points = new List<int>();
        indicators.PriceAction.ZigZag(deviation, (bar, direction, _, confirmation) =>
        {
            if (confirmation >= 0 || Settings.IncludeUnconfirmedLastPivot)
            {
                points.Add(direction > 0 ? bar + 1 : -bar - 1);
                points.Add(confirmation);
            }
        });
        return points.ToArray();
    }

    // Kayıtlı profilleri paylaş. Değişen eşikler tam bar dizisinde yeniden hesaplanır.
    public ZigZagChartData WithProfiles(double[] profiles, CancellationToken token)
    {
        var source = Settings.DeviationPercents;
        if (profiles == null || profiles.Length == 0 || profiles.Length > source.Length
            || profiles.Any(d => !double.IsFinite(d) || d <= 0) || profiles.Distinct().Count() != profiles.Length)
            throw new ArgumentException("Profil seçimi geçersiz.");
        var events = new int[profiles.Length][];
        for (int k = 0; k < profiles.Length; k++)
        {
            token.ThrowIfCancellationRequested();
            int index = Array.IndexOf(source, profiles[k]);
            events[k] = index >= 0 ? Events[index] : Preview(profiles[k]);
        }
        return new ZigZagChartData(Data, Settings with { DeviationPercents = profiles }, events);
    }

    internal void Save(string file)
    {
        using var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536);
        using var writer = new BinaryWriter(stream);
        writer.Write("ZZB1"u8);
        var json = JsonSerializer.SerializeToUtf8Bytes(new Header(new(Data.Metadata), Settings, Data.Bars.Count));
        writer.Write(json.Length);
        writer.Write(json);
        foreach (var bar in Data.Bars)
        {
            writer.Write(bar.Id);
            writer.Write(bar.DateTime.ToBinary());
            writer.Write(bar.Open);
            writer.Write(bar.High);
            writer.Write(bar.Low);
            writer.Write(bar.Close);
            writer.Write(bar.Volume);
            writer.Write(bar.Size);
        }
        foreach (var profile in Events)
        {
            writer.Write(profile.Length);
            foreach (int value in profile) writer.Write(value);
        }
    }

    public static ZigZagChartData Load(string file)
    {
        using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
        using var reader = new BinaryReader(stream);
        if (!reader.ReadBytes(4).AsSpan().SequenceEqual("ZZB1"u8))
            throw new InvalidDataException("Geçersiz ZigZag dosyası.");
        int size = reader.ReadInt32();
        if (size is < 1 or > 8388608) throw new InvalidDataException("Geçersiz ZigZag başlığı.");
        var header = JsonSerializer.Deserialize<Header>(reader.ReadBytes(size)) ?? throw new InvalidDataException(file);
        if (header.Settings?.DeviationPercents == null || header.Metadata == null ||
            !header.Metadata.ContainsKey("GrafikSembol") || !header.Metadata.ContainsKey("GrafikPeriyot"))
            throw new InvalidDataException("Geçersiz ZigZag üst bilgisi.");
        if (header.Count < 1 || header.Count > (stream.Length - stream.Position) / 60)
            throw new InvalidDataException("ZigZag bar sayısı geçersiz.");
        var data = new List<StockData>(header.Count);
        for (int i = 0; i < header.Count; i++)
        {
            int id = reader.ReadInt32();
            var time = DateTime.FromBinary(reader.ReadInt64());
            data.Add(new StockData
            {
                Id = id, DateTime = time, Date = time.Date, Time = time.TimeOfDay,
                Open = reader.ReadDouble(), High = reader.ReadDouble(), Low = reader.ReadDouble(),
                Close = reader.ReadDouble(), Volume = reader.ReadInt64(), Size = reader.ReadInt64()
            });
        }
        var events = new int[header.Settings.DeviationPercents.Length][];
        for (int k = 0; k < events.Length; k++)
        {
            int length = reader.ReadInt32();
            if (length < 0 || length % 2 != 0 || length > 4L * header.Count || length > (stream.Length - stream.Position) / 4)
                throw new InvalidDataException("Geçersiz ZigZag dönüş sayısı.");
            events[k] = new int[length];
            for (int j = 0; j < length; j++) events[k][j] = reader.ReadInt32();
        }
        if (stream.Position != stream.Length) throw new InvalidDataException("ZigZag dosyası beklenenden uzun.");
        return Checked(new LoadedStockData(data, header.Metadata), header.Settings, events);
    }

    // İlk sürümlerde yalnızca matris ve dönüş CSV'leri saklanıyordu.
    public static ZigZagChartData LoadCsv(string folder)
    {
        var culture = CultureInfo.InvariantCulture;
        var summary = JsonSerializer.Deserialize<ZigZagSummary>(File.ReadAllBytes(Path.Combine(folder, "Summary.json")))
            ?? throw new InvalidDataException(folder);
        var settings = JsonSerializer.Deserialize<ZigZagSettings>(File.ReadAllBytes(Path.Combine(folder, "ZigZagConfig.json")))
            ?? throw new InvalidDataException(folder);
        var data = new List<StockData>();
        using var matrix = File.OpenText(Path.Combine(folder, "ZigZagPivotLists.csv"));
        if (matrix.ReadLine()?.StartsWith("BarNo;Date;Time;Open;High;Low;Close;Volume;Size;") != true)
            throw new InvalidDataException("ZigZagPivotLists.csv başlığı geçersiz.");
        while (matrix.ReadLine() is string line)
        {
            var f = line.Split(';', 10);
            if (f.Length < 10 || int.Parse(f[0], culture) != data.Count)
                throw new InvalidDataException("ZigZag bar sırası bozuk.");
            var dt = DateTime.ParseExact(f[1] + " " + f[2], "yyyy.MM.dd HH:mm:ss", culture);
            data.Add(new StockData
            {
                Id = data.Count, DateTime = dt, Date = dt.Date, Time = dt.TimeOfDay,
                Open = double.Parse(f[3], culture), High = double.Parse(f[4], culture),
                Low = double.Parse(f[5], culture), Close = double.Parse(f[6], culture),
                Volume = long.Parse(f[7], culture), Size = long.Parse(f[8], culture)
            });
        }
        if (settings.DeviationPercents == null || data.Count != summary.Bars || summary.Profiles != settings.DeviationPercents.Length)
            throw new InvalidDataException("ZigZag özeti ile matris uyuşmuyor.");
        var groups = settings.DeviationPercents.ToDictionary(v => v, _ => new List<int>());
        using var pivots = File.OpenText(Path.Combine(folder, "ZigZagPivots.csv"));
        if (pivots.ReadLine() != "DeviationPercent;BarNo;Date;Time;Type;Price;ConfirmationBarNo;Confirmed")
            throw new InvalidDataException("ZigZagPivots.csv başlığı geçersiz.");
        long peaks = 0, troughs = 0;
        while (pivots.ReadLine() is string line)
        {
            var f = line.Split(';');
            if (f.Length != 8 || !groups.TryGetValue(double.Parse(f[0], culture), out var group)
                || f[4] is not ("Dip" or "Tepe") || f[7] is not ("0" or "1"))
                throw new InvalidDataException("Geçersiz ZigZag dönüşü.");
            int i = int.Parse(f[1], culture);
            bool high = f[4] == "Tepe";
            if ((uint)i >= data.Count || double.Parse(f[5], culture) != (high ? data[i].High : data[i].Low))
                throw new InvalidDataException("ZigZag dönüş fiyatı barla uyuşmuyor.");
            if (high) peaks++;
            else troughs++;
            group.Add(high ? i + 1 : -i - 1);
            group.Add(f[7] == "1" ? int.Parse(f[6], culture) : -1);
        }
        if (peaks != summary.Peaks || troughs != summary.Troughs)
            throw new InvalidDataException("Dönüş dosyası eksik.");
        var metadata = new Dictionary<string, string> { ["GrafikSembol"] = summary.Symbol, ["GrafikPeriyot"] = summary.Period };
        return Checked(new LoadedStockData(data, metadata), settings, settings.DeviationPercents.Select(v => groups[v].ToArray()).ToArray());
    }

    private static ZigZagChartData Checked(LoadedStockData data, ZigZagSettings settings, int[][] events)
    {
        if (data.Bars.Count == 0 || events.Length == 0 || settings.LeftBarCount < 0 || settings.RightBarCount < 0
            || settings.DeviationPercents.Any(x => !double.IsFinite(x) || x <= 0))
            throw new InvalidDataException("Geçersiz ZigZag profili.");
        foreach (var profile in events)
        {
            long previous = -1;
            for (int i = 0; i < profile.Length; i += 2)
            {
                long bar = Math.Abs((long)profile[i]) - 1;
                int confirm = profile[i + 1];
                if (bar < 0 || bar < previous || bar >= data.Bars.Count ||
                    (confirm == -1 ? i != profile.Length - 2 : confirm < bar || confirm >= data.Bars.Count))
                    throw new InvalidDataException("Dönüş veya teyit barı geçersiz.");
                previous = bar;
            }
        }
        if (settings.Quality == null) throw new InvalidDataException("Geçersiz kalite ayarları.");
        settings.Quality.Validate(events.Length);
        return new(data, settings, events);
    }
}
