using System.Runtime.InteropServices;
using System.Text.Json;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Reports;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

// İki hesap ve bekleme serisi aynı RunOutput klasöründe birlikte yayımlanır.
public sealed record ConfirmedArchive(SavedRun Virtual, SavedRun Actual, sbyte[] Waiting, ConfirmedSettings Settings)
{
    public MultipleTraderReport? GroupReport { get; init; }

    public static string OutputName(string folder)
    {
        var root = Directory.GetParent(folder);
        if (root != null && root.Name == "Archive") root = root.Parent;
        return root != null && root.Name == ConfirmedMultipleTrader.DirectoryName
            ? ConfirmedMultipleTrader.DirectoryName : "confirmedTrader";
    }

    // Current arşive taşındığında da Viewer aynı koşum ve hesabı bulabilsin.
    public static string ViewerName(string file)
    {
        string id = RunOutput.ReadId(Path.GetDirectoryName(file)!);
        if (id.Length == 0) throw new InvalidDataException("Teyitli koşum kimliği eksik.");
        return $"{OutputName(Path.GetDirectoryName(file)!)}/{id}/{Path.GetFileName(file)}";
    }

    public static bool IsComplete(string folder) =>
        File.Exists(Path.Combine(folder, "Virtual.stb")) && File.Exists(Path.Combine(folder, "Actual.stb")) &&
        File.Exists(Path.Combine(folder, "Waiting.bin")) && File.Exists(Path.Combine(folder, "Config.json")) &&
        File.Exists(Path.Combine(folder, "Run.json")) &&
        (OutputName(folder) != ConfirmedMultipleTrader.DirectoryName || File.Exists(Path.Combine(folder, MultipleTraderReport.ArchiveName)));

    internal static void Save(string folder, ConfirmedTrader pair, AppSettings profile, ConfirmedFileProgress output)
    {
        void Account(string name, SingleTraderBinary binary)
        {
            string file = name + ".stb";
            output.Write([file], progress => binary.SaveGroupAccount(Path.Combine(folder, file), progress));
        }

        if (pair is ConfirmedMultipleTrader multiple && pair.GroupReport != null)
        {
            Account("Virtual", multiple.Group.CreateViewerSnapshot(0, profile));
            string[] files = Enumerable.Repeat("", multiple.Group.Children.Count + 1).ToArray();
            files[0] = "Virtual.stb";
            output.Write([MultipleTraderReport.ArchiveName], progress => pair.GroupReport.SaveArchive(folder, files, progress));
            profile = profile with
            {
                StrategyId = nameof(ConfirmationStrategy), StrategyVersion = "", StrategyVersionName = "",
                StrategyArgs = JsonSerializer.SerializeToElement(pair.Settings)
            };
        }
        else
            Account("Virtual", new SingleTraderBinary(pair.Virtual, profile, cacheable: false));
        Account("Actual", new SingleTraderBinary(pair.Actual, profile, cacheable: false));
        output.Write(["Waiting.bin"], _ =>
        {
            using var stream = File.Create(Path.Combine(folder, "Waiting.bin"));
            stream.Write(MemoryMarshal.AsBytes(pair.Waiting.AsSpan()));
        });
    }

    public static ConfirmedArchive Load(string folder)
    {
        var saved = JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(Path.Combine(folder, "Config.json")));
        var settings = ConfirmationNames.Normalize(saved).Deserialize<ConfirmedSettings>()
            ?? throw new InvalidDataException("Teyit ayarları eksik.");
        settings.Buy.Validate();
        settings.Sell.Validate();
        var actual = SingleTraderBinary.LoadBinary(Path.Combine(folder, "Actual.stb"));
        bool multiple = OutputName(folder) == ConfirmedMultipleTrader.DirectoryName ||
            File.Exists(Path.Combine(folder, MultipleTraderReport.ArchiveName));
        var group = multiple ? MultipleTraderReport.LoadArchive(folder, true) : null;
        var original = group != null ? group.Main : SingleTraderBinary.LoadBinary(Path.Combine(folder, "Virtual.stb"));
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
        return new ConfirmedArchive(original, actual, waiting, settings) { GroupReport = group?.Report };
    }
}
