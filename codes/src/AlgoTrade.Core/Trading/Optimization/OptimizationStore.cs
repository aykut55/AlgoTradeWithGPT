using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Traders;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Optimization;

internal sealed class OptimizationStore : IDisposable
{
    private sealed record Checkpoint(long Length, string Hash);
    private sealed record State(string RunId, string Fingerprint, string StrategyId, string StrategyVersion,
        string OptimizationId, string OptimizationVersion, string Symbol, string Period, long TotalCombinations,
        long FirstCombination, long LastCompletedCombination, DateTime LastUpdate, Dictionary<string, Checkpoint> Files, long ElapsedMilliseconds = 0, long OptimizationTo = -1, int CurveSamples = 0);

    private sealed class Output(FileStream stream) : IDisposable
    {
        private readonly IncrementalHash _hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        public long Position => stream.Position;

        public void Check(Checkpoint saved)
        {
            if (stream.Length < saved.Length)
                throw new InvalidDataException($"Incomplete output: {stream.Name}");
            byte[] buffer = new byte[65536];
            while (stream.Position < saved.Length)
            {
                int count = (int)Math.Min(saved.Length - stream.Position, buffer.Length);
                stream.ReadExactly(buffer.AsSpan(0, count));
                _hash.AppendData(buffer, 0, count);
            }
            if (Convert.ToHexString(_hash.GetCurrentHash()) != saved.Hash)
                throw new InvalidDataException($"Changed output: {stream.Name}");
        }

        public void Recover()
        {
            // Yalnızca son atomik durum kaydından sonraki yarım yazımı ayır.
            if (stream.Position < stream.Length)
            {
                long end = stream.Position;
                using var tail = File.Create(stream.Name + "." + Guid.NewGuid().ToString("N") + ".partial");
                stream.CopyTo(tail);
                tail.Flush(true);
                stream.SetLength(end);
                stream.Position = end;
            }
        }

        public void Write(byte[] data)
        {
            stream.Write(data);
            _hash.AppendData(data);
        }

        public Checkpoint Flush()
        {
            stream.Flush(true);
            return new(stream.Position, Convert.ToHexString(_hash.GetCurrentHash()));
        }

        public void Dispose()
        {
            stream.Dispose();
            _hash.Dispose();
        }
    }

    private readonly Dictionary<string, Output> _outputs = [];
    private readonly string _statePath;
    private readonly FileStream _lock;
    private readonly OptimizationResults _results;
    private State _state;
    public string Folder { get; }
    public string StartDecision { get; }
    public OptimizationProgress Progress { get; } = new();
    public long Next => _state.LastCompletedCombination + 1;
    private const string Index = "Results.jsonl";
    private const string Errors = "OptimizationErrors.log";
    private const string Binary = "Optimization.stb";
    private const string Curves = "ReturnCurves.bin";
    private readonly byte[] curveBuffer;

    public OptimizationStore(string root, AppSettings profile, LoadedStockData data, string script,
        long total, OptimizationResults results, string sourceIdentity = "")
    {
        _results = results;
        var settings = profile.Optimization;
        int samples = settings.SaveReturnCurves ? Math.Min(data.Bars.Count, settings.ReturnCurveSampleCount) : 0;
        curveBuffer = samples == 0 ? [] : new byte[16 + samples * 16];
        string folder = Directory.CreateDirectory(Path.Combine(root, "inputs", settings.DirectoryName)).FullName;
        _statePath = Path.Combine(folder, "OptimizationState.json");
        _lock = File.Open(_statePath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        try
        {
            string symbol = data.Metadata["GrafikSembol"], period = data.Metadata["GrafikPeriyot"];
            var (compactFingerprint, fingerprint) = Identities(profile, data, script, results, sourceIdentity);
            string outputRoot = Path.GetFullPath(Path.Combine(root, "outputs", settings.DirectoryName));
            string current = Path.Combine(outputRoot, "Current");
            string runId = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}";
            var fresh = new State(runId, fingerprint, profile.StrategyId, profile.StrategyVersion, settings.Id, settings.Version,
                symbol, period, total, settings.OptimizationFrom, settings.OptimizationFrom - 1, DateTime.Now, [], CurveSamples: samples);
            var start = ResolveStart(settings, fresh, current, outputRoot, compactFingerprint);
            _state = start.Run with { OptimizationTo = settings.OptimizationTo };
            Folder = start.Folder;
            StartDecision = start.Decision;
            bool resume = start.Resume;
            if (resume && results.Detailed && _state.Fingerprint == compactFingerprint)
            {
                // Devam edilen eski dosyanın sütunlarını değiştirme.
                results.ResumeCompactLog();
                fingerprint = compactFingerprint;
                StartDecision += " (eski kısa dosya biçimi)";
            }
            if (_state.CurveSamples != samples || (resume && _state.Files.ContainsKey(Curves) != settings.SaveReturnCurves))
                throw new InvalidDataException("Return curve settings changed. Restore them or select New.");
            if (!ValidRunId(_state.RunId) ||
                _state.Fingerprint != fingerprint || _state.TotalCombinations != total ||
                _state.StrategyId != profile.StrategyId || _state.StrategyVersion != profile.StrategyVersion ||
                _state.OptimizationId != settings.Id || _state.OptimizationVersion != settings.Version ||
                _state.Symbol != symbol || _state.Period != period || _state.FirstCombination < 1 ||
                Next < _state.FirstCombination || Next > total + 1)
                throw new InvalidDataException("Optimization state does not match the current run. No results appended. Use New to start over.");

            string manifest = Path.Combine(Folder, "Run.json");
            string identity = JsonSerializer.Serialize(new { _state.RunId, fingerprint, _state.FirstCombination });
            if (resume)
            {
                if (File.ReadAllText(manifest) != identity)
                    throw new InvalidDataException("Run identity mismatch.");
            }
            else
            {
                ArchiveCurrent(outputRoot);
                Directory.CreateDirectory(Folder);
                File.WriteAllText(manifest, identity);
                File.WriteAllBytes(Path.Combine(Folder, "Viewer.json"), Line(JsonSerializer.Serialize(new
                {
                    _state.RunId, _state.StrategyId, _state.StrategyVersion, _state.Symbol, _state.Period,
                    _state.TotalCombinations, _state.FirstCombination, settings.OptimizationTo, results.Header, SourceIdentity = sourceIdentity, settings.Reference,
                    settings.ResultFields, settings.FixedStrategyParameters, settings.FixedTradeParams,
                    Ranges = settings.StrategyParameters.Concat(settings.TradeParams.Select(pair =>
                        KeyValuePair.Create("TradeParams." + pair.Key, pair.Value))).ToDictionary(),
                    CurveSamples = samples, Bars = data.Bars.Count, Start = data.Bars[0].DateTime, End = data.Bars[^1].DateTime
                })));
                string config = Directory.CreateDirectory(Path.Combine(Folder, "Config")).FullName;
                foreach (var (name, content) in profile.ConfigFiles)
                    File.WriteAllBytes(Path.Combine(config, Path.GetFileName(name)), content);
                File.WriteAllText(Path.Combine(config, Path.GetFileName(profile.StrategyFile)), script);
            }

            void Open(string name, byte[] header)
            {
                var output = new Output(File.Open(Path.Combine(Folder, name),
                    resume ? FileMode.Open : FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read));
                _outputs.Add(name, output);
                if (resume) output.Check(_state.Files[name]);
                else output.Write(header);
            }
            Open(Index, []);
            Open(Errors, []);
            if (samples > 0)
                Open(Curves, [.. "CRV1"u8, .. BitConverter.GetBytes(samples)]);
            byte[] Header(bool csv) => results.Detailed
                ? [.. Encoding.UTF8.GetPreamble(), .. Line(results.FileHeader(csv))]
                : Line(results.FileHeader(csv));
            if (settings.SaveCsv) Open("Optimization.csv", Header(true));
            if (settings.SaveTxt) Open("Optimization.txt", Header(false));
            if (settings.SaveBinary)
            {
                byte[] header = JsonSerializer.SerializeToUtf8Bytes(new
                {
                    _state.RunId, symbol, period, results.Header,
                    settings.FixedStrategyParameters, settings.FixedTradeParams
                });
                Open(Binary, [.. "OPT1"u8, .. BitConverter.GetBytes(header.Length), .. header]);
            }
            if (resume)
            {
                foreach (var output in _outputs.Values) output.Recover();
                long number = _state.FirstCombination;
                using var reader = new StreamReader(File.Open(Path.Combine(Folder, Index), FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                while (reader.ReadLine() is string line)
                {
                    var row = JsonSerializer.Deserialize<OptimizationRow>(line)!;
                    if (row.Number != number++) throw new InvalidDataException("Unexpected combination number.");
                    results.Remember(row with { ConsoleCells = null, ConsoleTitles = null });
                    Progress.Record(row);
                }
                if (number != Next) throw new InvalidDataException("State and output combination counts differ.");
            }
            else SaveState(_state.LastCompletedCombination);
            Progress.Start(_state.FirstCombination, _state.ElapsedMilliseconds);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private (State Run, string Folder, bool Resume, string Decision) ResolveStart(
        OptimizationSettings settings, State fresh, string current, string outputRoot, string compactFingerprint)
    {
        // Durum ve sonuçlar aynı yazma kilidi altında seçilir. Arşivlerden koşum tahmin edilmez.
        bool auto = settings.StartMode == "Auto";
        var choice = (fresh, current, false, auto ? "Auto → New (durum dosyası yok)" : "New");
        if (settings.StartMode == "Continue" || (auto && File.Exists(_statePath)))
        {
            var saved = JsonSerializer.Deserialize<State>(File.ReadAllBytes(_statePath))
                ?? throw new InvalidDataException("Missing optimization state.");
            if (!ValidRunId(saved.RunId) || saved.TotalCombinations < 1 || saved.FirstCombination < 1 ||
                saved.FirstCombination > saved.TotalCombinations || saved.LastCompletedCombination < saved.FirstCombination - 1 ||
                saved.LastCompletedCombination > saved.TotalCombinations)
                throw new InvalidDataException("Invalid optimization state. No files changed.");

            string legacy = Path.Combine(outputRoot, saved.RunId);
            string folder = Directory.Exists(legacy) ? legacy : current;
            long end = settings.OptimizationTo == -1 ? fresh.TotalCombinations : settings.OptimizationTo;
            if (!auto)
                choice = (saved, folder, true, "Continue");
            else if (saved.LastCompletedCombination == saved.TotalCombinations)
                choice = (fresh, current, false, "Auto → New (önceki tarama tamamlandı)");
            else if (!Directory.Exists(folder) || !Directory.EnumerateFileSystemEntries(folder).Any())
                choice = (fresh, current, false, "Auto → New (sonuç klasörü yok veya boş)");
            else
            {
                string[] outputs = ["Optimization.txt", "Optimization.csv", Binary];
                string[] known = [.. outputs, Index, Errors, Curves];
                if (!outputs.Any(saved.Files.ContainsKey) || !saved.Files.ContainsKey(Index) || !saved.Files.ContainsKey(Errors) || saved.Files.Keys.Except(known).Any())
                    throw new InvalidDataException("Invalid optimization file list.");
                if (!outputs.Any(name => File.Exists(Path.Combine(folder, name))))
                    choice = (fresh, current, false, "Auto → New (sonuç dosyaları silinmiş)");
                else if (saved.Files.Keys.Any(name => !File.Exists(Path.Combine(folder, name))))
                    throw new InvalidDataException("Some optimization files are missing. No results appended. Use New to start over.");
                else if (saved.CurveSamples != fresh.CurveSamples || saved.FirstCombination != settings.OptimizationFrom ||
                         (saved.Fingerprint != fresh.Fingerprint && saved.Fingerprint != compactFingerprint) ||
                         saved.TotalCombinations != fresh.TotalCombinations)
                    choice = (fresh, current, false, "Auto → New (veri, ayarlar veya kaynak değişti)");
                else if (saved.LastCompletedCombination >= end)
                    choice = (fresh, current, false, "Auto → New (seçilen aralık tamamlandı)");
                else
                    choice = (saved, folder, true, $"Auto → Continue (son kayıt {saved.LastCompletedCombination})");
            }
        }
        return choice;
    }

    private static bool ValidRunId(string id) =>
        System.Text.RegularExpressions.Regex.IsMatch(id, @"\A[0-9]{8}_[0-9]{6}_[0-9a-f]{32}\z");

    private static void ArchiveCurrent(string outputRoot)
    {
        var current = new DirectoryInfo(Path.Combine(outputRoot, "Current"));
        if (current.Exists && current.Attributes.HasFlag(FileAttributes.ReparsePoint))
            throw new IOException("Current must be a regular directory.");
        if (current.Exists && current.EnumerateFileSystemInfos().Any())
        {
            string manifest = Path.Combine(current.FullName, "Run.json");
            if (!File.Exists(manifest))
                throw new InvalidDataException("Current contains files but no Run.json. No files moved.");
            using var run = JsonDocument.Parse(File.ReadAllBytes(manifest));
            string id = run.RootElement.GetProperty("RunId").GetString() ?? "";
            if (!ValidRunId(id))
                throw new InvalidDataException("Invalid RunId in Current. No files moved.");
            var archive = Directory.CreateDirectory(Path.Combine(outputRoot, "Archive"));
            if (archive.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("Archive must be a regular directory.");
            string destination = Path.Combine(archive.FullName, id);
            // Aynı kimlik zaten arşivdeyse taşıma başarısız olur. Üzerine yazma.
            Directory.Move(current.FullName, destination);
        }
    }

    internal static (string Compact, string Detailed) Identities(AppSettings profile, LoadedStockData data,
        string script, OptimizationResults results, string sourceIdentity)
    {
        string compactFingerprint = Fingerprint(profile, data, script);
        if (sourceIdentity.Length > 0)
            compactFingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(compactFingerprint + "\n" + sourceIdentity)));
        string fingerprint = results.Detailed
            ? Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(compactFingerprint + "\n" + results.FileHeader(true))))
            : compactFingerprint;
        return (compactFingerprint, fingerprint);
    }

    internal static string Fingerprint(AppSettings profile, LoadedStockData data, string script)
    {
        var o = profile.Optimization;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            FormatVersion = 1, profile.StrategyId, profile.StrategyVersion, profile.StrategyArgs, profile.TradeParams, script,
            o.Id, o.Version, o.StrategyParameters, TradeRanges = o.TradeParams, o.ResultFields, o.SaveCsv, o.SaveTxt, o.SaveBinary,
            data.Metadata, data.Bars.Count
        }));
        if (profile.StrategyId is "ReplaySignalStrategy" or "MultipleTrader")
        {
            string symbol = AppSettings.SymbolKey(data.Metadata.GetValueOrDefault("GrafikSembol", ""));
            string period = StockPeriod.Normalize(data.Metadata.GetValueOrDefault("GrafikPeriyot", ""));
            foreach (string file in Strategies.SignalReader.Inputs(profile.StrategyArgs, symbol, period))
                hash.AppendData(Encoding.ASCII.GetBytes(Strategies.SignalReader.Digest(file)));
        }
        // Boş gruplarda önceki koşumların parmak izini koru.
        if (o.FixedStrategyParameters.Count > 0 || o.FixedTradeParams.Count > 0)
            hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(new { o.FixedStrategyParameters, o.FixedTradeParams }));
        // Sabit boyutlu alanları bloklar halinde işle, barları kopyalama.
        using var block = new MemoryStream(65536);
        using var writer = new BinaryWriter(block);
        foreach (var b in data.Bars)
        {
            writer.Write(b.Id); writer.Write(b.DateTime.ToBinary()); writer.Write(b.Date.ToBinary()); writer.Write(b.Time.Ticks);
            writer.Write(b.Open); writer.Write(b.High); writer.Write(b.Low); writer.Write(b.Close);
            writer.Write(b.Volume); writer.Write(b.Size);
            if (block.Position >= 65000)
            {
                hash.AppendData(block.GetBuffer(), 0, (int)block.Position);
                block.Position = 0;
            }
        }
        hash.AppendData(block.GetBuffer(), 0, (int)block.Position);
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    private static byte[] Line(string value) => Encoding.UTF8.GetBytes(value + "\r\n");

    // Tek tampon ve tek yazma. Atlanan veya hatalı adaylar yer kaplamaz.
    private void WriteCurves(Output output, long number, TraderLists lists)
    {
        int count = _state.CurveSamples;
        var bytes = curveBuffer.AsSpan();
        System.Buffers.Binary.BinaryPrimitives.WriteInt64LittleEndian(bytes, number);
        System.Buffers.Binary.BinaryPrimitives.WriteDoubleLittleEndian(bytes[8..], lists.InitialCapital);
        for (int i = 0; i < count; i++)
        {
            int bar = lists.FirstBarIndex + (int)((long)i * (lists.BarCount - 1) / Math.Max(1, count - 1));
            double gross = lists.GrossReturnAmountList[bar];
            double net = gross - lists.TotalCommissionAmountList[bar];
            System.Buffers.Binary.BinaryPrimitives.WriteDoubleLittleEndian(bytes[(16 + 8 * i)..], net);
            System.Buffers.Binary.BinaryPrimitives.WriteDoubleLittleEndian(bytes[(16 + 8 * (count + i))..], gross);
        }
        output.Write(curveBuffer);
    }

    public void Append(OptimizationRow row, SingleTrader trader, string details,
        IReadOnlyDictionary<string, string> statistics)
    {
        if (row.Number != Next) throw new InvalidDataException("Out of order combination.");
        var columns = _results.LogColumns(row, statistics);
        foreach (bool csv in new[] { true, false })
        {
            if (_outputs.TryGetValue(csv ? "Optimization.csv" : "Optimization.txt", out var output))
            {
                var bytes = Line(_results.Format(columns, csv));
                if (_results.Detailed && row.Status == "Completed")
                {
                    var range = new LogRange(output.Position, bytes.Length);
                    row = csv ? row with { Csv = range } : row with { Txt = range };
                }
                output.Write(bytes);
            }
        }
        if (row.Status == "Completed" && _outputs.TryGetValue(Curves, out var curves))
            WriteCurves(curves, row.Number, trader.Lists);
        var indexed = row.Status == "Completed" ? row with
        {
            NetProfit = trader.Metrics.NetProfit,
            GrossProfitFactor = trader.Statistics.All.Gross.ProfitFactor,
            GrossProfit = trader.Lists.GrossReturnAmountList[trader.Lists.LastBarIndex]
        } : row;
        _outputs[Index].Write(Line(JsonSerializer.Serialize(indexed)));
        // Konsol metni yalnızca JSONL içinde tutulur. Sıralama belleğine ve OPT1 dosyasına taşınmaz.
        row = row with { ConsoleCells = null, ConsoleTitles = null };
        if (row.Status == "Error")
            _outputs[Errors].Write(Line($"[{row.Number}] " + details.ReplaceLineEndings("\r\n")));
        if (_outputs.TryGetValue(Binary, out var binary))
        {
            static object Summary(IReadOnlyList<PeriodResult> periods) => new
            {
                periods.Count, Positive = periods.Count(p => p.Profit > 0),
                Negative = periods.Count(p => p.Profit < 0), Best = periods.Max(p => (double?)p.Profit),
                Worst = periods.Min(p => (double?)p.Profit), Total = periods.Sum(p => p.Profit)
            };
            var p = trader.Performances;
            // Aday başına sabit üst sınır. Son bar her zaman dahil.
            double[] NetCurve()
            {
                var lists = trader.Lists;
                int count = Math.Min(512, lists.BarCount);
                var samples = new double[count];
                for (int i = 0; i < count; i++)
                {
                    int bar = lists.FirstBarIndex + (int)((long)i * (lists.BarCount - 1) / Math.Max(1, count - 1));
                    samples[i] = Math.Round(lists.NetReturnAmountPercentList[bar], 6);
                }
                return samples;
            }
            var analysis = row.Status == "Completed" ? new
            {
                trader.Statistics, trader.Metrics, NetReturnPercentCurve = NetCurve(),
                Performances = new { Daily = Summary(p.Daily), Weekly = Summary(p.Weekly),
                    Monthly = Summary(p.Monthly), Yearly = Summary(p.Yearly) }
            } : null;
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(new { row, analysis });
            binary.Write(BitConverter.GetBytes(bytes.Length));
            binary.Write(bytes);
        }
        SaveState(row.Number);
        _results.Remember(row);
    }

    private void SaveState(long number)
    {
        var files = _outputs.ToDictionary(p => p.Key, p => p.Value.Flush());
        var state = _state with
        {
            LastCompletedCombination = number, LastUpdate = DateTime.Now,
            Files = files, ElapsedMilliseconds = Progress.ElapsedMilliseconds
        };
        using (var file = File.Create(_statePath + ".tmp"))
        {
            file.Write(Line(JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }).ReplaceLineEndings("\r\n")));
            file.Flush(true);
        }
        File.Move(_statePath + ".tmp", _statePath, true);
        _state = state;
    }

    public void Dispose()
    {
        foreach (var output in _outputs.Values) output.Dispose();
        _lock.Dispose();
    }
}
