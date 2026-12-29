using System.IO.Compression;
using System.Text.Json;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

public sealed record SavedChild(string Id, string Name, sbyte[] Signals, sbyte[] Positions);
public sealed record SavedGroup(SavedRun Main, MultipleTraderReport Report, SavedChild[] Children,
    IReadOnlyDictionary<int, string> Archives);

public sealed partial class MultipleTraderReport
{
    public const string ArchiveName = "MultipleTrader.mtb";
    private sealed record Header(int Version, string Title, string Format, string Source, string[] Ids,
        string[] Names, string[] Files, int First, int Last, long StartTime, long EndTime);

    private MultipleTraderReport(SavedRun saved, Header header, Account[] series, GroupBarDecision[] history)
    {
        bars = saved.Data.Bars;
        main = saved.Lists;
        accounts = series;
        decisions = history;
        title = header.Title;
        priceFormat = header.Format;
        Source = header.Source;
        Names = header.Names;
        childIds = header.Ids;
        Columns = CreateColumns();
    }

    // Çocukların tam STB dosyalarını belleğe almadan grup grafiğini açabilmek için
    // yalnızca ortak tablodaki dört alan ve kararlar bir kez sıkıştırılır.
    public void SaveArchive(string folder, string[] files, BarProgress? progress = null)
    {
        if (files.Length != accounts.Length || files[0].Length == 0)
            throw new InvalidDataException("Ana hesap STB kaydı gerekli.");
        var header = new Header(1, title, priceFormat, Source, childIds, Names, files, First, Last,
            bars[First].DateTime.Ticks, bars[Last].DateTime.Ticks);
        string path = Path.Combine(folder, ArchiveName);
        string temp = path + ".partial";
        try
        {
            using (var archive = ZipFile.Open(temp, ZipArchiveMode.Create))
            {
                using (var meta = archive.CreateEntry("group.json").Open())
                    JsonSerializer.Serialize(meta, header);
                using var writer = new BinaryWriter(new BufferedStream(
                    archive.CreateEntry("bars.bin", CompressionLevel.Fastest).Open(), 65536));
                for (int i = First; i <= Last && !RunStop.AtBoundary(i); i++)
                {
                    var d = decisions[i - First];
                    writer.Write((byte)d.Consensus);
                    writer.Write((byte)d.Target);
                    writer.Write((byte)d.Blocked);
                    writer.Write(d.Buy);
                    writer.Write(d.Sell);
                    writer.Write(d.Flat);
                    writer.Write((byte)d.Exit);
                    writer.Write(d.SessionClose);
                    for (int j = 1; j < accounts.Length; j++)
                    {
                        var a = accounts[j];
                        writer.Write(a.SignalsList[i]);
                        writer.Write(a.PositionsList[i]);
                        bool changed = a.DirectionList[i].Length != 0;
                        writer.Write(changed);
                        if (changed) writer.Write(a.ExecutionPriceList[i]);
                    }
                    if (progress != null) progress.Report(i - First + 1, Last - First + 1);
                }
            }
            if (!RunStop.Check()) File.Move(temp, path);
        }
        finally
        {
            File.Delete(temp);
        }
    }

    // Menüde yalnızca küçük başlık okunur.
    public static string DescribeArchive(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        var header = ReadHeader(archive, path);
        return $"{header.Title} | {header.Last - header.First + 1:N0} bar | {header.Ids.Length} child";
    }

    private static Header ReadHeader(ZipArchive archive, string path)
    {
        var meta = archive.GetEntry("group.json") ?? throw new InvalidDataException(path);
        if (meta.Length > 1024 * 1024) throw new InvalidDataException(path);
        using var stream = meta.Open();
        var h = JsonSerializer.Deserialize<Header>(stream) ?? throw new InvalidDataException(path);
        if (h.Version != 1 || h.Ids == null || h.Names == null || h.Files == null || h.Ids.Length == 0 ||
            h.Names.Length != h.Ids.Length + 1 || h.Files.Length != h.Names.Length ||
            h.Files.Any(f => f == null) || h.Files[0].Length == 0 || h.First < 0 || h.Last < h.First)
            throw new InvalidDataException("Geçersiz grup başlığı.");
        return h;
    }

    public static SavedGroup LoadArchive(string folder) => LoadArchive(folder, false);

    internal static SavedGroup LoadArchive(string folder, bool confirmed)
    {
        string path = Path.Combine(folder, ArchiveName);
        using var archive = ZipFile.OpenRead(path);
        var h = ReadHeader(archive, path);
        var paths = new Dictionary<int, string>();
        static void CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name is "." or ".." || name != Path.GetFileName(name)
                || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new InvalidDataException("Geçersiz hesap yolu.");
        }
        for (int i = 0; i < h.Files.Length; i++)
        {
            if (i > 0) CheckName(h.Ids[i - 1]);
            if (h.Files[i].Length == 0) continue;
            CheckName(h.Files[i]);
            if (confirmed && (i != 0 || h.Files[i] != "Virtual.stb"))
                throw new InvalidDataException("Geçersiz teyitli grup hesabı.");
            string account = i == 0 ? (confirmed ? "" : "Main") : Path.Combine("Children", h.Ids[i - 1]);
            var file = new FileInfo(Path.Combine(folder, account, h.Files[i]));
            if (file.LinkTarget != null || file.Directory!.LinkTarget != null || file.Directory.Parent!.LinkTarget != null
                || !file.Extension.Equals(".stb", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Geçersiz STB yolu.");
            if (file.Exists) paths.Add(i, file.FullName);
        }
        if (!paths.ContainsKey(0)) throw new FileNotFoundException("Main STB bulunamadı.", folder);
        var saved = SingleTraderBinary.LoadBinary(paths[0]);
        var bars = saved.Data.Bars;
        if (saved.Lists.FirstBarIndex != h.First || saved.Lists.LastBarIndex != h.Last ||
            bars[h.First].DateTime.Ticks != h.StartTime || bars[h.Last].DateTime.Ticks != h.EndTime)
            throw new InvalidDataException("Grup ve ana hesap barları uyuşmuyor.");
        var entry = archive.GetEntry("bars.bin") ?? throw new InvalidDataException(path);
        int count = saved.Lists.BarCount;
        if (entry.Length < count * (17L + 3L * h.Ids.Length) || entry.Length > count * (17L + 11L * h.Ids.Length) ||
            (long)bars.Count * h.Ids.Length * 18 > GC.GetGCMemoryInfo().TotalAvailableMemoryBytes)
            throw new InvalidDataException("Geçersiz grup veri boyutu.");
        var history = new GroupBarDecision[count];
        var children = new SavedChild[h.Ids.Length];
        var series = new Account[h.Files.Length];
        series[0] = Account.From(saved.Lists);
        var prices = new double[children.Length][];
        var directions = new string[children.Length][];
        for (int j = 0; j < children.Length; j++)
        {
            var child = new SavedChild(h.Ids[j], h.Names[j + 1], new sbyte[bars.Count], new sbyte[bars.Count]);
            children[j] = child;
            prices[j] = new double[bars.Count];
            directions[j] = new string[bars.Count];
            series[j + 1] = new Account(directions[j], prices[j], child.Signals, child.Positions);
        }
        using var reader = new BinaryReader(new BufferedStream(entry.Open(), 65536));
        for (int i = h.First; i <= h.Last; i++)
        {
            history[i - h.First] = new GroupBarDecision((TradeSignals)reader.ReadByte(), (TradeSignals)reader.ReadByte(),
                (TradeSignals)reader.ReadByte(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(),
                (TradeSignals)reader.ReadByte(), reader.ReadBoolean());
            for (int j = 0; j < children.Length; j++)
            {
                var child = children[j];
                child.Signals[i] = reader.ReadSByte();
                child.Positions[i] = reader.ReadSByte();
                bool changed = reader.ReadBoolean();
                directions[j][i] = changed ? child.Positions[i] switch { 1 => "Long", -1 => "Short", _ => "Flat" } : "";
                if (changed) prices[j][i] = reader.ReadDouble();
            }
        }
        if (reader.BaseStream.ReadByte() != -1) throw new InvalidDataException("Beklenmeyen ek grup verisi.");
        return new SavedGroup(saved, new MultipleTraderReport(saved, h, series, history), children, paths);
    }
}
