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
        IQuery NewQuery()
        {
            var query = create();
            query.Configure(alias, args);
            return query;
        }
        return (NewQuery, source);
    }
}
