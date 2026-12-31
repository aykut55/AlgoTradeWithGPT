using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

// Tarih sıralı iki seriyi tek geçişte birleştir. Sparse boşlukları None olarak kalır.
internal static class SignalReader
{
    // Teyit OPT kaynak profili VirtualArgs, çoklu hesap ise Children içine sarılır.
    internal static IEnumerable<string> Inputs(JsonElement args, string symbol, string period)
    {
        if (args.ValueKind == JsonValueKind.Object)
        {
            if (args.TryGetProperty("SignalFile", out var file))
                yield return ReplaySignalStrategy.ResolveFile(file.GetString()!, symbol, period);
            if (args.TryGetProperty("VirtualArgs", out var source))
                foreach (string path in Inputs(source, symbol, period))
                    yield return path;
            if (args.TryGetProperty("Children", out var children) && children.ValueKind == JsonValueKind.Array)
                foreach (var child in children.EnumerateArray())
                    if (child.ValueKind == JsonValueKind.Object && child.TryGetProperty("Arguments", out var nested))
                        foreach (string path in Inputs(nested, symbol, period))
                            yield return path;
        }
    }

    internal static string Digest(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    // STB'de ham strateji koşulu saklanmaz. Gerçekleşen emri karar yerine kullanma.
    internal static TradeSignals[] ReadArchive(string path, IReadOnlyList<StockData> bars,
        string symbol, string period, string column, ReplayMode mode)
    {
        if (column is not ("LastSignal" or "StrategySignal") ||
            (column == "LastSignal" && mode != ReplayMode.FinalSignals))
            throw new InvalidDataException("STB için StrategySignal veya FinalSignals modunda LastSignal seçilmeli.");
        var saved = SingleTraderBinary.LoadBinary(path);
        var data = saved.Data;
        if (!AppSettings.SymbolKey(data.Metadata["GrafikSembol"]).Equals(symbol, StringComparison.OrdinalIgnoreCase) ||
            StockPeriod.Normalize(data.Metadata["GrafikPeriyot"]) != period ||
            bars.Count != data.Bars.Count || saved.Lists.FirstBarIndex != 0 || saved.Lists.BarCount != bars.Count)
            throw new InvalidDataException("STB sembolü, periyodu veya tam bar aralığı uyuşmuyor.");
        var source = column == "LastSignal" ? saved.Lists.EffectiveCommandList : saved.Lists.OrderCommandList;
        var values = new TradeSignals[bars.Count];
        for (int i = 0; i < bars.Count; i++)
        {
            if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
            var bar = bars[i];
            var original = data.Bars[i];
            if (bar.DateTime != original.DateTime || (i > 0 && bar.DateTime <= bars[i - 1].DateTime) ||
                bar.Open != original.Open || bar.High != original.High || bar.Low != original.Low ||
                bar.Close != original.Close || !Enum.IsDefined(source[i]))
                throw new InvalidDataException($"STB zaman, OHLC veya karar uyuşmazlığı. Bar {i}.");
            values[i] = source[i];
        }
        return values;
    }

    internal static TradeSignals[] Read(string path, IReadOnlyList<StockData> bars, string symbol,
        string period, string column, string recordMode)
    {
        using var reader = new StreamReader(path);
        int line = 1;
        InvalidDataException Error(string message) => new($"{path} ({line}): {message}");
        if (recordMode is not ("Full" or "Sparse"))
            throw Error("RecordMode için Full veya Sparse bekleniyor.");
        string[] header = (reader.ReadLine() ?? "").Split(';', StringSplitOptions.TrimEntries);
        if (header.Any(string.IsNullOrEmpty) || header.Distinct(StringComparer.OrdinalIgnoreCase).Count() != header.Length)
            throw Error("Boş veya mükerrer sütun adı.");
        int Index(string name) => Array.FindIndex(header, x => x.Equals(name, StringComparison.OrdinalIgnoreCase));
        int date = Index("Date"), time = Index("Time"), signal = Index(column);
        int sym = Index("Symbol"), frame = Index("Period");
        if (date < 0 || time < 0 || signal < 0 || signal == Index("AppliedCommand"))
            throw Error($"Date, Time ve karar sütunu ({column}) gerekli. AppliedCommand yalnız inceleme içindir.");

        var values = new TradeSignals[bars.Count];
        for (int i = 1; i < bars.Count; i++)
            if (bars[i].DateTime <= bars[i - 1].DateTime)
                throw Error($"OHLC zaman sırası geçersiz. Bar {i}.");

        int cursor = 0;
        while (reader.ReadLine() is string row)
        {
            if (RunStop.AtBoundary(line)) throw new OperationCanceledException();
            line++;
            if (!string.IsNullOrWhiteSpace(row))
            {
                string[] fields = row.Split(';', StringSplitOptions.TrimEntries);
                if (fields.Length != header.Length)
                    throw Error("Sütun sayısı uyuşmuyor.");
                if (sym >= 0 && !AppSettings.SymbolKey(fields[sym]).Equals(symbol, StringComparison.OrdinalIgnoreCase))
                    throw Error($"Sembol uyuşmuyor. Beklenen {symbol}.");
                if (frame >= 0 && StockPeriod.Normalize(fields[frame]) != period)
                    throw Error($"Periyot uyuşmuyor. Beklenen {period}.");
                if (!DateTime.TryParseExact(fields[date] + " " + fields[time],
                    ["yyyy.MM.dd HH:mm:ss", "yyyy.MM.dd HH:mm:ss.FFFFFFF"], CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var stamp))
                    throw Error("Tarih ve saat biçimi yyyy.MM.dd HH:mm:ss olmalı.");
                if (recordMode == "Sparse")
                    while (cursor < bars.Count && bars[cursor].DateTime < stamp)
                        cursor++;
                if (cursor >= bars.Count || bars[cursor].DateTime != stamp)
                    throw Error($"Eşleşmeyen, sırasız veya mükerrer bar {stamp:yyyy.MM.dd HH:mm:ss}.");
                values[cursor++] = fields[signal].ToUpperInvariant() switch
                {
                    "AL" or "BUY" => TradeSignals.Buy,
                    "SAT" or "SELL" => TradeSignals.Sell,
                    "FLAT" => TradeSignals.Flat,
                    "TP" or "TAKEPROFIT" => TradeSignals.TakeProfit,
                    "SL" or "STOPLOSS" => TradeSignals.StopLoss,
                    "SKIP" => TradeSignals.Skip,
                    "NONE" => TradeSignals.None,
                    _ => throw Error($"Geçersiz sinyal '{fields[signal]}'.")
                };
            }
        }
        if (recordMode == "Full" && cursor != bars.Count)
            throw Error($"Full için {bars.Count} satır bekleniyor, okunan {cursor}.");
        return values;
    }
}
