using AlgoTrade.Core.Trading.Strategies;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace AlgoTrade.Core.Trading.Queries;

public sealed class QueryManager
{
    internal static readonly JsonSerializerOptions Options = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    private readonly Dictionary<string, (string Source, Func<IQuery> Create)> cache = new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, StrategyManager> strategies = new(StringComparer.OrdinalIgnoreCase);

    public IQuery Load(string file, string alias, JsonElement args) => Compile(file, alias, args).Create();

    internal (Func<IQuery> Create, string Source) Compile(string file, string alias, JsonElement args)
    {
        string path = Path.GetFullPath(file);
        string source = File.ReadAllText(path);
        Func<IQuery> create;
        lock (cache)
        {
            if (!cache.TryGetValue(path, out var existing) || existing.Source != source)
            {
                var options = ScriptOptions.Default.WithFilePath(path)
                    .AddReferences(typeof(IQuery).Assembly, typeof(JsonElement).Assembly)
                    .AddImports("System", "AlgoTrade.Core", "AlgoTrade.Core.Trading.Queries",
                        "AlgoTrade.Core.Trading.Indicators.Base");
                var factory = CSharpScript.Create<IQuery>(source, options).CreateDelegate();
                existing = (source, () => factory().GetAwaiter().GetResult()
                    ?? throw new InvalidDataException($"Sorgu nesnesi döndürülmedi: {path}"));
                cache[path] = existing;
            }
            create = existing.Create;
        }
        Func<IStrategy>? strategy = null;
        var first = create();
        if (first is StrategyEntryQuery entry)
        {
            string name = entry.StrategyName;
            if (name.Length == 0 || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_'))
                throw new InvalidDataException("Geçersiz sorgu stratejisi.");
            string category = Path.GetFileName(Path.GetDirectoryName(path)) == "customQueries"
                ? "customStrategies" : "simpleStrategies";
            string script = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, "../../strategies", category, name + ".csx"));
            lock (cache)
            {
                if (!strategies.TryGetValue(script, out var manager))
                    strategies[script] = manager = new StrategyManager();
                strategy = manager.Load(script, args);
                source += "\r\n" + ((StrategyBase)strategy()).ScriptSource;
            }
        }
        IQuery NewQuery()
        {
            var query = Interlocked.Exchange(ref first, null) ?? create();
            if (query is StrategyEntryQuery adapter && strategy != null) adapter.Bind(strategy());
            query.Configure(alias, args);
            return query;
        }
        return (NewQuery, source);
    }
}
