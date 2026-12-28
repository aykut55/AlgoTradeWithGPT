using System.Globalization;
using System.Text.Json;

namespace AlgoTrade.Core.Trading;

// Tüm dosyalar hazır olduğunda klasörler aynı disk üzerinde yeniden adlandırılır.
public sealed class RunOutput : IDisposable
{
    private readonly string root;
    private readonly DateTime started = DateTime.Now;
    public string Pending { get; }
    public string Current => Folder("Current");
    public string RunId { get; }

    public RunOutput(string root, string runId = "")
    {
        this.root = root;
        RunId = runId.Length == 0 ? started.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) : runId;
        Pending = Path.Combine(root, $".pending-{Guid.NewGuid():N}.partial");
    }

    public static string ReadId(string folder)
    {
        var manifest = new FileInfo(Path.Combine(folder, "Run.json"));
        string id = "";
        if (manifest.Exists && manifest.LinkTarget == null)
        {
            using var run = JsonDocument.Parse(File.ReadAllBytes(manifest.FullName));
            if (run.RootElement.TryGetProperty("RunId", out var value))
                id = value.GetString() ?? "";
            else
                id = run.RootElement.GetProperty("Started").GetDateTime().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            if (id.Length == 0 || !id.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_'))
                throw new InvalidDataException("Invalid RunId in Run.json.");
        }
        return id;
    }

    private string Folder(string name)
    {
        var folder = new DirectoryInfo(Path.Combine(root, name));
        if (folder.LinkTarget != null || (folder.Exists && folder.Attributes.HasFlag(FileAttributes.ReparsePoint)))
            throw new IOException($"Unsafe output directory: {folder.FullName}");
        return folder.FullName;
    }

    public void Publish()
    {
        if (Directory.Exists(Pending) && Directory.EnumerateFiles(Pending, "*", SearchOption.AllDirectories).Any())
        {
            string current = Current;
            string archive = Folder("Archive");
            Directory.CreateDirectory(archive);
            File.WriteAllText(Path.Combine(Pending, "Run.json"), JsonSerializer.Serialize(new { RunId, Started = started }) + "\r\n");

            string previous = "";
            if (Directory.Exists(current))
            {
                string id = ReadId(current);
                if (id.Length == 0)
                    id = Directory.GetCreationTime(current).ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + "_legacy";
                string stem = Path.Combine(archive, id);
                previous = stem;
                for (int i = 1; Path.Exists(previous); i++)
                    previous = stem + "_" + i.ToString(CultureInfo.InvariantCulture);
                Directory.Move(current, previous);
            }
            try
            {
                Directory.Move(Pending, current);
            }
            catch
            {
                if (previous.Length > 0)
                    Directory.Move(previous, current);
                throw;
            }
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(Pending))
            Directory.Delete(Pending, recursive: true);
    }
}
