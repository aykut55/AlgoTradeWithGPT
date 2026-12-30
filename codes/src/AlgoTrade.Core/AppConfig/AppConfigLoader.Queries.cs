using AlgoTrade.Core.Trading.Queries;
using System.Text.Json;

namespace AlgoTrade.Core.Configuration;

public static partial class AppConfigLoader
{
    private static readonly QueryManager Queries = new();

    // Normal strateji koşumunda katalog ve CSX dosyası hiç açılmaz.
    public static IQuery LoadQuery(AppSettings settings)
    {
        if (!settings.ConfigLinks.TryGetValue("QueryConfig", out var link))
            throw new InvalidDataException("AppSettings.QueryConfig tanımlanmalı.");
        return CompileQuery(settings, link).Create();
    }

    public static QueryGroup LoadQueryGroup(AppSettings settings)
    {
        if (!settings.ConfigLinks.TryGetValue("MultipleQueryConfig", out var link) ||
            !settings.ConfigLinks.TryGetValue("QueryConfig", out var single))
            throw new InvalidDataException("QueryConfig ve MultipleQueryConfig gerekli.");
        string path = Path.GetFullPath(link.GetProperty("File").GetString()!, Path.GetDirectoryName(settings.ConfigPath)!);
        using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
        var profile = doc.RootElement;
        if (link.TryGetProperty("Args", out var overrides)) profile = Overlay(profile, overrides, true);
        var output = profile.GetProperty("Output").Deserialize<QueryOutput>(QueryManager.Options);
        var rule = profile.GetProperty("Rule").Deserialize<QueryRule>(QueryManager.Options);
        var members = new List<IQuery>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Group" };
        var defaults = JsonSerializer.SerializeToElement(new { File = single.GetProperty("File").GetString(), Version = "v1" });
        foreach (var child in profile.GetProperty("Members").EnumerateArray())
        {
            if (child.TryGetProperty("Enabled", out var enabled) && !enabled.GetBoolean()) continue;
            var query = CompileQuery(settings, Overlay(defaults, child, true)).Create();
            if (!names.Add(query.Alias)) throw new InvalidDataException($"Tekrarlanan sorgu: {query.Alias}");
            members.Add(query);
        }
        if (members.Count == 0) throw new InvalidDataException("En az bir etkin sorgu gerekli.");
        return new(output, rule, members.AsReadOnly());
    }

    internal static (Func<IQuery> Create, string Source) CompileQuery(AppSettings settings, JsonElement link)
    {
        string folder = Path.GetDirectoryName(settings.ConfigPath)!;
        string file = Path.GetFullPath(link.GetProperty("File").GetString()!, folder);
        using var catalog = JsonDocument.Parse(File.ReadAllBytes(file));
        var id = link.GetProperty("Id").GetString()!;
        var version = link.GetProperty("Version").GetString()!;
        var item = catalog.RootElement.GetProperty("Queries").EnumerateArray()
            .SingleOrDefault(x => x.GetProperty("Id").GetString() == id);
        if (item.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Sorgu bulunamadı: {id}");
        var selected = item.GetProperty("Versions").EnumerateArray()
            .SingleOrDefault(x => x.GetProperty("Id").GetString() == version);
        if (selected.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Sorgu sürümü bulunamadı: {id} / {version}");
        var args = Overlay(item.GetProperty("Args"), selected.GetProperty("Overrides"), true);
        if (link.TryGetProperty("Args", out var overrides)) args = Overlay(args, overrides, true);
        string alias = link.TryGetProperty("Alias", out var name) ? name.GetString()! : id;
        string path = Path.GetFullPath(item.GetProperty("File").GetString()!, Path.GetDirectoryName(file)!);
        string root = Path.GetFullPath("../../scripts/queries", folder) + Path.DirectorySeparatorChar;
        if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase) || Path.GetExtension(path) != ".csx")
            throw new InvalidDataException("Sorgu betiği inputs/scripts/queries altında olmalı.");
        return Queries.Compile(path, alias, args);
    }
}
