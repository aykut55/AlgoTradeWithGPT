#load "Helpers/ExampleTrader.csx"
using System.IO;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Traders;

string[] ids = Args.TryGetProperty("Strategies", out var selected)
    ? selected.EnumerateArray().Select(x => x.GetString()).ToArray()
    : new[] { "SimpleStrategy", "SuperTrendStrategy" };
if (ids.Length == 0 || ids.Any(string.IsNullOrWhiteSpace) || ids.Distinct(StringComparer.OrdinalIgnoreCase).Count() != ids.Length)
    throw new ArgumentException("Strategies boş veya yinelenen değer içeremez.");
return Run.WithSettings(new { }, Generate);

object Generate(IWorkflowSession source)
{
    source.ReadData();
    CheckExampleStop();
    string id = "Samples_" + Guid.NewGuid().ToString("N");
    string lists = Path.Combine(source.Home, "outputs", "replayPlaylists");
    string path = Path.Combine(lists, id + ".json");
    var tracks = new List<ReplayTrack>();
    foreach (string strategyId in ids)
    {
        CheckExampleStop();
        Log($"[Replay {tracks.Count + 1}/{ids.Length}] {strategyId}");
        var config = source.LoadConfig(new { StrategyConfig = new { Id = strategyId, Version = "v1", Args = new { } } });
        using var worker = new AlgoTrader(config);
        source.Engine.ShareDataWith(worker);
        var profile = worker.Settings.ForSymbol(worker.SymbolName);
        if (profile.StrategyId != strategyId)
            throw new InvalidOperationException("Profil stratejisi seçimle uyuşmuyor.");
        var strategy = worker.StrategyManager.Load(profile.StrategyFile, profile.StrategyArgs)();
        var trader = CalculateExample(worker, strategy);
        string file = $"ReplaySamples/{id}/{tracks.Count + 1:D2}.stb";
        new SingleTraderBinary(trader, profile, false).SaveGroupAccount(Path.Combine(source.ReplayRoot, file));
        CheckExampleStop();
        tracks.Add(new ReplayTrack(file, strategyId));
    }
    var list = new ReplayPlaylist(tracks.ToArray()).Prepare(source.ReplayRoot, Log, Token).Resolved;
    Directory.CreateDirectory(lists);
    CheckExampleStop();
    list.SaveNew(path);
    Log("[9m] " + path);
    return new { File = path, Count = tracks.Count };
}
