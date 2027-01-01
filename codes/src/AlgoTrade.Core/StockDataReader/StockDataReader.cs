using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using AlgoTrade.Core.DataProvider;

namespace AlgoTrade.Core.StockDataReader
{
    public class StockDataReader : MarketDataProvider, IDisposable
    {
        public enum FilterMode
        {
            All,
            LastN,
            FirstN,
            IndexRange,
            AfterDateTime,
            BeforeDateTime,
            DateTimeRange,
            FirstPercent,
            LastPercent,
            PercentRange
        }

        private readonly ConcurrentDictionary<string, string> _metaData = new();
        private readonly List<string> _metaDataLines = new();
        private readonly Stopwatch _stopwatch = new();
        // private List<StockData> _data = new();  // [MarketDataProvider] _data base class'ta tanimlandi
        private bool _isDisposed;

        public bool IsMetaDataRead { get; private set; }
        // public bool IsDataRead { get; private set; }  // [MarketDataProvider] base class'tan geliyor (_data.Count > 0)

        // [MarketDataProvider] GetDataCount(), GetData(), GetData(int, int), Data property base class'tan geliyor
        // public int GetDataCount() => _data.Count;
        // public List<StockData> GetData() => _data;
        // public List<StockData> GetData(int start, int end)
        // {
        //     if (start < 0) start = 0;
        //     if (end >= _data.Count) end = _data.Count - 1;
        //     if (start > end) return new List<StockData>();
        //     return _data.Skip(start).Take(end - start + 1).ToList();
        // }
        public int GetMetaDataCount() => _metaData.Count;
        public ConcurrentDictionary<string, string> GetMetaData() => _metaData;
        public List<string> GetMetaDataLines() => _metaDataLines;
        public int GetMetaDataLinesCount() => _metaDataLines.Count;

        public event Action<StockDataReader, ConcurrentDictionary<string, string>>? OnReadMetaData;
        public event Action<StockDataReader, List<StockData>, long>? OnReadData;
        public event Action<StockDataReader, int, bool>? OnProgress;

        public void StartTimer() => _stopwatch.Start();
        public void ReStartTimer() => _stopwatch.Restart();
        public void StopTimer() => _stopwatch.Stop();
        public long GetElapsedTimeMsec() => _stopwatch.ElapsedMilliseconds;
        public TimeSpan GetElapsedTime() => _stopwatch.Elapsed;

        public void Clear()
        {
            _stopwatch.Reset();
            IsMetaDataRead = false;
            // IsDataRead = false;  // [MarketDataProvider] _data.Clear() yapilinca otomatik false olur
            _metaData.Clear();
            _metaDataLines.Clear();
            _data.Clear();
        }

        //Aykut Boorkmark 047 - Dosyadaki üst bilgileri ayrıştır.
        public ConcurrentDictionary<string, string> ReadMetaData(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified data file was not found.", filePath);

            _metaData.Clear();
            _metaDataLines.Clear();

            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan);
            using var reader = new StreamReader(fileStream);

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (!line.TrimStart().StartsWith('#'))
                    break;

                _metaDataLines.Add(line);

                var content = line.TrimStart('#').Trim();
                var separatorIndex = content.IndexOf(':');
                if (separatorIndex > 0)
                {
                    var key = content[..separatorIndex].Trim();
                    var value = content[(separatorIndex + 1)..].Trim();
                    _metaData[key] = value;
                }
            }

            // Gercek veri dosyalarinin (2026-08-31'de C:\data\csvFiles altindaki 7519 dosyanin
            // tamami taranarak dogrulandi) header'i bu uygulamanin kendi BuildCsvHeader() formatini
            // (alt cizgili: Kayit_Zamani/Baslangic_Tarihi/Bitis_Tarihi) degil, disaridan gelen
            // export araclarinin bosluklu/Turkce formatini kullaniyor. Okuyucu tarafin (Program.cs,
            // *_RunXxxWithProgressAsync.csx, mainScript*.csx) hep alt cizgili anahtarlari aramasi
            // nedeniyle bu alanlar "N/A" gorunuyordu - burada tek noktadan alias'lanip
            // normalize ediliyor.
            var legacyKeyAliases = new (string Canonical, string Legacy)[]
            {
                ("Kayit_Zamani", "Kayit Zamani"),
                ("Baslangic_Tarihi", "Başlangıç Tarihi"),
                ("Baslangic_Tarihi", "Başlangiç Tarihi"),
                ("Bitis_Tarihi", "Bitiş Tarihi"),
            };
            foreach (var (canonical, legacy) in legacyKeyAliases)
            {
                if (!_metaData.ContainsKey(canonical) && _metaData.TryGetValue(legacy, out var legacyValue))
                    _metaData[canonical] = legacyValue;
            }

            // Yeni CSV dışa aktarımı takvim periyotlarını dakika olarak da yazabiliyor.
            // Ham başlık satırları korunur, tüketiciler aynı periyot kodunu görür.
            if (_metaData.TryGetValue("GrafikPeriyot", out var period))
                _metaData["GrafikPeriyot"] = period switch
                {
                    "10080" => "H",
                    "43200" => "A",
                    "525600" => "Y",
                    _ => period
                };

            IsMetaDataRead = true;
            //Aykut Boorkmark 048 - Üst bilgi hazır olduğunda Program metoduna bildir.
            OnReadMetaData?.Invoke(this, _metaData);
            return _metaData;
        }

        //Aykut Boorkmark 051 - Paralel CSV okumasını başlat.
        public List<StockData> ReadDataFast(string filePath, FilterMode mode = FilterMode.All, int n1 = 0, int n2 = 0, DateTime? dt1 = null, DateTime? dt2 = null, decimal p1 = 0, decimal p2 = 0, Func<bool>? shouldStop = null)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified data file was not found.", filePath);

            var culture = CultureInfo.GetCultureInfo("tr-TR");
            ValidatePercentages(mode, p1, p2, nameof(ReadDataFast));
            int.TryParse(_metaData.GetValueOrDefault("BarCount"), out int declared);
            int capacity = (int)Math.Clamp(declared, 0L, new FileInfo(filePath).Length / 20);
            var sorted = new List<StockData>(capacity);
            bool unordered = false;
            // Yalnızca bir blok bellekte tutulur. İşçiler sonuçları satır sırasıyla ayrı hücrelere yazar.
            int block = Math.Clamp(capacity, 128, 8192);
            var lines = new string[block];
            var bars = new StockData[block];
            var valid = new bool[block];
            using var reader = new StreamReader(filePath);
            int count = 0;
            while (reader.ReadLine() is string line)
            {
                var text = line.AsSpan().TrimStart();
                if (text.IsEmpty || text[0] == '#' || text.StartsWith("Id"))
                    continue;
                lines[count++] = line;
                if (count == block)
                {
                    AppendBlock(count);
                    count = 0;
                    if (shouldStop != null && shouldStop()) break;
                }
            }
            if (shouldStop != null && shouldStop())
            {
                // Yarım seri hazır veri olarak görülemez.
                _data = [];
                return _data;
            }
            if (count > 0)
                AppendBlock(count);

            void AppendBlock(int length)
            {
                Parallel.For(0, length, i =>
                {
                    //Aykut Boorkmark 052 - Her geçerli satırı StockData nesnesine dönüştür.
                    valid[i] = TryReadBar(lines[i], culture, out bars[i]);
                });
                for (int i = 0; i < length; i++)
                {
                    if (!valid[i])
                        continue;
                    if (sorted.Count > 0 && bars[i].Id < sorted[^1].Id)
                        unordered = true;
                    sorted.Add(bars[i]);
                    //Aykut Boorkmark 054 - Her 1000 kayıtta ilerleme bildir.
                    if (sorted.Count % 1000 == 0)
                        OnProgress?.Invoke(this, sorted.Count, false);
                }
            }

            //Aykut Boorkmark 056 - Sıralı dosyalarda ikinci bir sıralamaya gerek yoktur.
            if (unordered)
                sorted.Sort((x, y) => x.Id.CompareTo(y.Id));

            var filtered = ApplyFilter(sorted, mode, n1, n2, dt1, dt2, p1, p2);
            _data = filtered;
            // IsDataRead = true;  // [MarketDataProvider] _data.Count > 0 oldugu icin otomatik true olur
            //Aykut Boorkmark 057 - Son sayıyı bildir, ardından OnReadData çağır.
            OnProgress?.Invoke(this, filtered.Count, true);
            OnReadData?.Invoke(this, filtered, _stopwatch.ElapsedMilliseconds);
            return filtered;
        }

        internal static void ValidatePercentages(FilterMode mode, decimal p1, decimal p2, string section)
        {
            if (mode is FilterMode.FirstPercent or FilterMode.LastPercent && (p1 <= 0 || p1 > 100))
                throw new InvalidDataException($"{section}.{mode} requires 0 < P1 <= 100.");
            if (mode == FilterMode.PercentRange && (p1 < 0 || p1 >= p2 || p2 > 100))
                throw new InvalidDataException($"{section}.{mode} requires 0 <= P1 < P2 <= 100.");
        }

        private static List<StockData> PercentSlice(List<StockData> data, decimal from, decimal to)
        {
            // Ortak sınırı aşağı yuvarla. Bitiş indeksi sonraki dilime aittir.
            int start = (int)(data.Count * from / 100m);
            int end = (int)(data.Count * to / 100m);
            return start == 0 && end == data.Count ? data : data.GetRange(start, end - start);
        }

        private static List<StockData> ApplyFilter(List<StockData> data, FilterMode mode, int n1, int n2,
            DateTime? dt1, DateTime? dt2, decimal p1, decimal p2)
        {
            return mode switch
            {
                FilterMode.All => data,
                FilterMode.FirstPercent => PercentSlice(data, 0, p1),
                FilterMode.LastPercent => PercentSlice(data, 100 - p1, 100),
                FilterMode.PercentRange => PercentSlice(data, p1, p2),
                FilterMode.LastN => data.TakeLast(n1).ToList(),
                FilterMode.FirstN => data.Take(n1).ToList(),
                FilterMode.IndexRange => n1 >= 0 && n2 >= n1 && n1 < data.Count
                    ? data.Skip(n1).Take(Math.Min(n2, data.Count - 1) - n1 + 1).ToList()
                    : new List<StockData>(),
                FilterMode.AfterDateTime => dt1.HasValue ? data.Where(x => x.DateTime >= dt1.Value).ToList() : data,
                FilterMode.BeforeDateTime => dt1.HasValue ? data.Where(x => x.DateTime <= dt1.Value).ToList() : data,
                FilterMode.DateTimeRange => dt1.HasValue && dt2.HasValue
                    ? data.Where(x => x.DateTime >= dt1.Value && x.DateTime <= dt2.Value).ToList()
                    : data,
                _ => data
            };
        }

        public string Head(int n = 5)
        {
            return FormatTable(_data.Take(n).ToList());
        }

        public string Tail(int n = 5)
        {
            return FormatTable(_data.TakeLast(n).ToList());
        }

        public string ToTable()
        {
            return FormatTable(_data);
        }

        public string ToTable(int start, int end)
        {
            if (start < 0) start = 0;
            if (end >= _data.Count) end = _data.Count - 1;
            if (start > end) return "(invalid range)";
            return FormatTable(_data.Skip(start).Take(end - start + 1).ToList());
        }

        public void WriteToCsvFile(string filePath, List<StockData> data)
        {
            if (data.Count == 0) return;

            var sb = new StringBuilder();
            sb.AppendLine(BuildCsvHeader(data));

            foreach (var d in data)
            {
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "{0};{1:yyyy.MM.dd};{1:HH:mm:ss};{2:F2};{3:F2};{4:F2};{5:F2};{6};{7}",
                    d.Id, d.DateTime, d.Open, d.High, d.Low, d.Close, d.Volume, d.Size));
            }

            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            using var writer = new StreamWriter(fs, Encoding.UTF8);
            writer.Write(sb.ToString());
        }

        public void WriteToTxtFile(string filePath, List<StockData> data)
        {
            if (data.Count == 0) return;

            var sb = new StringBuilder();
            sb.AppendLine(BuildTxtHeader(data));
            foreach (var d in data)
            {
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "{0,-11}{1:yyyy.MM.dd HH:mm:ss}{2,12:F2}{3,11:F2}{4,11:F2}{5,11:F2}{6,16}{7,11}",
                    d.Id, d.DateTime, d.Open, d.High, d.Low, d.Close, d.Volume, d.Size));
            }

            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            using var writer = new StreamWriter(fs, Encoding.UTF8);
            writer.Write(sb.ToString());
        }

        private string BuildCsvHeader(List<StockData> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"# Kayit Zamani: {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
            if (_metaData.TryGetValue("GrafikSembol", out var sembol))
                sb.AppendLine($"# GrafikSembol: {sembol}");
            if (_metaData.TryGetValue("GrafikPeriyot", out var periyot))
                sb.AppendLine($"# GrafikPeriyot: {periyot}");
            sb.AppendLine($"# BarCount: {data.Count}");
            sb.AppendLine($"# Başlangiç Tarihi: {data.First().DateTime:yyyy.MM.dd HH:mm:ss}");
            sb.AppendLine($"# Bitiş Tarihi: {data.Last().DateTime:yyyy.MM.dd HH:mm:ss}");
            sb.AppendLine("# Format : Id Date Time Open High Low Close Volume Lot");
            sb.Append("# Data");
            return sb.ToString();
        }

        private string BuildTxtHeader(List<StockData> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{"Kayit Zamani",-17} : {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
            if (_metaData.TryGetValue("GrafikSembol", out var sembol))
                sb.AppendLine($"{"GrafikSembol",-17} : {sembol}");
            if (_metaData.TryGetValue("GrafikPeriyot", out var periyot))
                sb.AppendLine($"{"GrafikPeriyot",-17} : {periyot}");
            sb.AppendLine($"{"BarCount",-17} : {data.Count}");
            sb.AppendLine($"{"Başlangiç Tarihi",-17} : {data.First().DateTime:yyyy.MM.dd HH:mm:ss}");
            sb.AppendLine($"{"Bitiş Tarihi",-17} : {data.Last().DateTime:yyyy.MM.dd HH:mm:ss}");
            sb.AppendLine($"{"Format",-17} : Id Date Time Open High Low Close Volume Lot");
            sb.Append("Data");
            return sb.ToString();
        }

        private static string FormatTable(List<StockData> data)
        {
            if (data.Count == 0)
                return "(empty)";

            var sb = new StringBuilder();
            var header = $"{"Id",-8}{"DateTime",-21}{"Date",-13}{"Time",-10}{"Open",12}{"High",12}{"Low",12}{"Close",12}      {"Volume",-14}{"Size",-10}{"Diff",10}{"Chg%",8}  {"EpochTime",-14}";
            sb.AppendLine(header);
            sb.AppendLine(new string('-', header.Length));

            foreach (var d in data)
            {
                sb.AppendLine(
                    $"{d.Id,-8}{d.DateTime:yyyy.MM.dd HH:mm:ss}  {d.Date:yyyy.MM.dd}   {d.Time:hh\\:mm\\:ss}  {d.Open,12:F2}{d.High,12:F2}{d.Low,12:F2}{d.Close,12:F2}      {d.Volume,-14}{d.Size,-10}{d.Diff,10:F2}{d.ChangePct,8:F2}  {d.EpochTime,-14}");
            }

            sb.AppendLine($"\n[{data.Count} rows]");
            return sb.ToString();
        }

        private static string FormatSigned(double value)
        {
            return value >= 0 ? $" {value:F2}" : $"{value:F2}";
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _metaData.Clear();
            _metaDataLines.Clear();
            _data.Clear();
        }

        //Aykut Boorkmark 053 - CSV alanlarından bir bar oluştur.
        private static bool TryReadBar(ReadOnlySpan<char> line, CultureInfo culture, out StockData bar)
        {
            bar = default;
            Span<Range> fields = stackalloc Range[10];
            int n = line.Split(fields, ';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            bool separate = n >= 9 && line[fields[1]].Length == 10 && line[fields[2]].Contains(':');
            int k = separate ? 3 : 2;
            var inv = CultureInfo.InvariantCulture;
            var format = separate ? "yyyy.MM.dd;HH:mm:ss" : "yyyy.MM.dd HH:mm:ss";
            scoped ReadOnlySpan<char> stamp = n < 8 ? default : line[fields[1].Start..fields[k - 1].End];
            Span<char> joined = stackalloc char[19];
            if (separate && stamp.Length != 19 && line[fields[2]].Length == 8)
            {
                line[fields[1]].CopyTo(joined);
                joined[10] = ';';
                line[fields[2]].CopyTo(joined[11..]);
                stamp = joined;
            }
            bool success = false;
            if (n >= k + 6 && int.TryParse(line[fields[0]], out int id) &&
                DateTime.TryParseExact(stamp, format, inv, DateTimeStyles.None, out var time) &&
                double.TryParse(line[fields[k]], inv, out double open) &&
                double.TryParse(line[fields[k + 1]], inv, out double high) &&
                double.TryParse(line[fields[k + 2]], inv, out double low) &&
                double.TryParse(line[fields[k + 3]], inv, out double close) &&
                long.TryParse(line[fields[k + 4]], NumberStyles.Any, culture, out long volume) &&
                long.TryParse(line[fields[k + 5]], NumberStyles.Any, culture, out long size))
            {
                bar = new StockData
                {
                    Id = id, DateTime = time, Date = time.Date, Time = time.TimeOfDay,
                    Open = open, High = high, Low = low, Close = close, Volume = volume, Size = size
                };
                success = true;
            }
            return success;
        }
    }
}
