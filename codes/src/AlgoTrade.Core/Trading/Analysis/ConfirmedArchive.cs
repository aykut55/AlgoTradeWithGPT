using System.Runtime.InteropServices;
using System.Text.Json;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

// İki hesap ve bekleme serisi aynı RunOutput klasöründe birlikte yayımlanır.
public sealed record ConfirmedArchive(SavedRun Virtual, SavedRun Actual, sbyte[] Waiting, ConfirmedSettings Settings)
{
    // Current arşive taşındığında da Viewer aynı koşum ve hesabı bulabilsin.
    public static string ViewerName(string file)
    {
        string id = RunOutput.ReadId(Path.GetDirectoryName(file)!);
        if (id.Length == 0) throw new InvalidDataException("Teyitli koşum kimliği eksik.");
        return $"confirmedTrader/{id}/{Path.GetFileName(file)}";
    }

    public static bool IsComplete(string folder) =>
        File.Exists(Path.Combine(folder, "Virtual.stb")) && File.Exists(Path.Combine(folder, "Actual.stb")) &&
        File.Exists(Path.Combine(folder, "Waiting.bin")) && File.Exists(Path.Combine(folder, "Config.json")) &&
        File.Exists(Path.Combine(folder, "Run.json"));

    internal static void Save(string folder, ConfirmedTrader pair, AppSettings profile, CancellationToken token)
    {
        void Account(string name, SingleTrader trader)
        {
            token.ThrowIfCancellationRequested();
            var binary = new SingleTraderBinary(trader, profile, cacheable: false);
            binary.SaveGroupAccount(Path.Combine(folder, name + ".stb"));
            if (RunStop.Check()) throw new OperationCanceledException();
        }

        Account("Virtual", pair.Virtual);
        Account("Actual", pair.Actual);
        using var stream = File.Create(Path.Combine(folder, "Waiting.bin"));
        stream.Write(MemoryMarshal.AsBytes(pair.Waiting.AsSpan()));
    }

    public static ConfirmedArchive Load(string folder)
    {
        var settings = JsonSerializer.Deserialize<ConfirmedSettings>(File.ReadAllBytes(Path.Combine(folder, "Config.json")))
            ?? throw new InvalidDataException("Teyit ayarları eksik.");
        settings.Buy.Validate();
        settings.Sell.Validate();
        var actual = SingleTraderBinary.LoadBinary(Path.Combine(folder, "Actual.stb"));
        var original = SingleTraderBinary.LoadBinary(Path.Combine(folder, "Virtual.stb"));
        var bars = actual.Data.Bars;
        using var stream = File.OpenRead(Path.Combine(folder, "Waiting.bin"));
        if (stream.Length != bars.Count || original.Data.Bars.Count != bars.Count ||
            original.Data.Metadata["GrafikSembol"] != actual.Data.Metadata["GrafikSembol"] ||
            original.Data.Metadata["GrafikPeriyot"] != actual.Data.Metadata["GrafikPeriyot"])
            throw new InvalidDataException("Teyit arşivinde sembol, periyot veya bar sayısı uyuşmuyor.");

        var waiting = new sbyte[bars.Count];
        stream.ReadExactly(MemoryMarshal.AsBytes(waiting.AsSpan()));
        for (int i = 0; i < bars.Count; i++)
        {
            if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
            if (waiting[i] is < -1 or > 1 || original.Data.Bars[i].DateTime != bars[i].DateTime)
                throw new InvalidDataException($"Teyit arşivinde uyumsuz bar veya yön: {i}");
        }
        return new ConfirmedArchive(original, actual, waiting, settings);
    }
}
