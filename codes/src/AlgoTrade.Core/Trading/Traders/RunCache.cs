using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading.Traders;

// Dosya tarihine güvenme. Aynı sayıda bar içeren düzeltilmiş bir seri de farklıdır.
public static class RunCache
{
    internal static void WriteBars(BinaryWriter writer, LoadedStockData data, bool interruptible = false)
    {
        int processed = 0;
        foreach (var bar in data.Bars)
        {
            if (interruptible && RunStop.AtBoundary(processed++)) break;
            writer.Write(bar.Id);
            writer.Write(bar.DateTime.ToBinary());
            writer.Write(bar.Date.ToBinary());
            writer.Write(bar.Time.Ticks);
            writer.Write(bar.Open);
            writer.Write(bar.High);
            writer.Write(bar.Low);
            writer.Write(bar.Close);
            writer.Write(bar.Volume);
            writer.Write(bar.Size);
        }
    }

    internal static string Key(LoadedStockData data, AppSettings profile, string script)
    {
        using var hash = SHA256.Create();
        using var sink = new CryptoStream(Stream.Null, hash, CryptoStreamMode.Write);
        using (var writer = new BinaryWriter(new BufferedStream(sink, 65536)))
        {
            writer.Write(typeof(SingleTrader).Module.ModuleVersionId.ToByteArray());
            writer.Write(data.Metadata["GrafikSembol"]);
            writer.Write(StockPeriod.Normalize(data.Metadata["GrafikPeriyot"]));
            writer.Write(profile.MarketId);
            writer.Write(profile.StrategyId);
            writer.Write(profile.StrategyVersion);
            writer.Write(profile.StrategyVersionName);
            writer.Write(script);
            writer.Write(profile.StrategyArgs.ValueKind == JsonValueKind.Undefined ? "" : profile.StrategyArgs.GetRawText());
            writer.Write(JsonSerializer.Serialize(profile.TradeParams, SingleTraderBinary.Json));
            WriteBars(writer, data);
        }
        return Convert.ToHexString(hash.Hash!);
    }

    public static SavedRun? Find(string folder, LoadedStockData data, AppSettings profile)
    {
        SavedRun? match = null;
        // Harici CSV aynı yolda değişebilir. Replay yeniden çalıştırıldığında güncel girdiyi oku.
        if (profile.StrategyId != nameof(Strategies.ReplaySignalStrategy) &&
            profile.Reports.LoadBinary && Directory.Exists(folder) && File.Exists(profile.StrategyFile))
        {
            string key = Key(data, profile, File.ReadAllText(profile.StrategyFile));
            var options = new EnumerationOptions { AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (var file in new DirectoryInfo(folder).EnumerateFiles("*.stb", options).OrderByDescending(x => x.LastWriteTimeUtc))
            {
                try
                {
                    using var archive = ZipFile.OpenRead(file.FullName);
                    var entry = archive.GetEntry("manifest.json");
                    if (entry is { Length: > 0 and <= 4194304 })
                    {
                        using var input = entry.Open();
                        using var header = JsonDocument.Parse(input);
                        if (header.RootElement.TryGetProperty("CacheKey", out var value) && value.GetString() == key)
                        {
                            match = SingleTraderBinary.LoadBinary(file.FullName);
                            break;
                        }
                    }
                }
                catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException or UnauthorizedAccessException
                    or ArgumentException or InvalidOperationException or OverflowException)
                {
                    AlgoTrade.Core.Logging.ConsoleOutput.Error($"STB atlandı ({file.Name}): {ex.Message}");
                }
            }
        }
        return match;
    }
}
