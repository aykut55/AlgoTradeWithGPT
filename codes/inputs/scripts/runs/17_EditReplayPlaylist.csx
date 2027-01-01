using System.IO;
using AlgoTrade.Core.Trading.Analysis;

// Girdi verilmezse listeleri ve her listedeki sıra numaralarını göster.
string folder = Path.Combine(Run.Home, "outputs", "replayPlaylists");
var files = Directory.Exists(folder) ? new DirectoryInfo(folder).GetFiles("*.json")
    .Where(x => x.LinkTarget == null).OrderBy(x => x.Name).ToArray() : Array.Empty<FileInfo>();
if (!Args.TryGetProperty("Lists", out var sources))
{
    Log($"[9m] {files.Length} liste | {folder}");
    foreach (var f in files)
    {
        Token.ThrowIfCancellationRequested();
        Log(f.Name);
        int index = 0;
        foreach (var t in ReplayPlaylist.Read(f.FullName).Tracks)
            Log($"  [{++index}] {t.Label} | {t.File}");
    }
    return files.Select(f => f.Name).ToArray();
}
var tracks = new List<ReplayTrack>();
var panels = new List<string>();
foreach (var source in sources.EnumerateArray())
{
    Token.ThrowIfCancellationRequested();
    var f = files.SingleOrDefault(x => x.Name.Equals(source.GetString(), StringComparison.OrdinalIgnoreCase));
    if (f == null) throw new ArgumentException("Lists yalnızca mevcut liste dosya adlarını kabul eder.");
    var list = ReplayPlaylist.Read(f.FullName);
    tracks.AddRange(list.Tracks);
    panels.AddRange(list.Panels);
}
if (Args.TryGetProperty("Order", out var order))
{
    tracks = order.EnumerateArray().Select(x =>
    {
        int i = x.GetInt32();
        if (i < 1 || i > tracks.Count) throw new ArgumentOutOfRangeException("Order");
        return tracks[i - 1];
    }).ToList();
}
if (Args.TryGetProperty("Labels", out var labels))
{
    if (labels.GetArrayLength() != tracks.Count) throw new ArgumentException("Etiket sayısı geçersiz.");
    for (int i = 0; i < tracks.Count; i++) tracks[i] = tracks[i] with { Label = labels[i].GetString() };
}
string name = Args.TryGetProperty("Name", out var title) ? title.GetString() : "Edited_" + Guid.NewGuid().ToString("N");
if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.EndsWith('.'))
    throw new ArgumentException("Geçersiz liste adı.");
var next = new ReplayPlaylist(tracks.ToArray())
{
    Panels = Args.TryGetProperty("Panels", out var parts)
        ? parts.EnumerateArray().Select(p => p.GetString()).ToArray() : panels.Distinct().ToArray()
};
var resolved = next.Prepare(Run.ReplayRoot, Log, Token).Resolved;
string destination = Path.Combine(folder, name + ".json");
Token.ThrowIfCancellationRequested();
resolved.SaveNew(destination);
Log("[9m] " + destination);
return new { File = destination, Count = tracks.Count };
