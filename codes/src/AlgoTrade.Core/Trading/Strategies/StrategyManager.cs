using AlgoTrade.Core.Logging;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace AlgoTrade.Core.Trading.Strategies;

public sealed class StrategyManager
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private readonly Lock _lock = new();
    // Tarama süresince farklı stratejilerin derlenmiş fabrikalarını tut, hesapları paylaşma.
    internal IReadOnlyDictionary<string, string>? Sources { get; init; }
    private readonly Dictionary<string, (string Code, Func<IStrategy> Factory)> _compiled = new();
    private string _scriptPath = "";
    private string _source = "";
    private Func<IStrategy> _factory = () => EmptyStrategy.Instance;

    //Aykut Boorkmark 081 - Script kaynağını kontrol et.
    public Func<IStrategy> Load(string scriptPath, System.Text.Json.JsonElement arguments = default)
    {
        lock (_lock)
        {
            if (string.IsNullOrEmpty(scriptPath))
            {
                _logger.WriteLine("[StrategyManager] No script configured. Using EmptyStrategy.");
                _factory = () => EmptyStrategy.Instance;
                _scriptPath = "";
                _source = "";
            }
            else
            {
                _logger.WriteDetail($"[StrategyManager] Script={scriptPath}");
                string source = Sources == null ? File.ReadAllText(scriptPath) : Sources[scriptPath];
                if (_scriptPath != scriptPath || _source != source)
                {
                    //Aykut Boorkmark 082 - İlk yüklemede veya içerik değiştiğinde derle.
                    if (Sources != null && _compiled.TryGetValue(scriptPath, out var cached) && cached.Code == source)
                        _factory = cached.Factory;
                    else
                    {
                        _factory = Compile(scriptPath, source);
                        if (Sources != null) _compiled[scriptPath] = (source, _factory);
                    }
                    _scriptPath = scriptPath;
                    _source = source;
                    _logger.WriteDetail("[StrategyManager] Script compiled.");
                }
                else
                {
                    _logger.WriteDetail("[StrategyManager] Reusing compiled script.");
                }
            }

            // Yalnızca derlenmiş kod önbellektedir. Argümanlar çağrıya aittir.
            var factory = _factory;
            string script = _source;
            return () =>
            {
                var instance = factory();
                if (instance is StrategyBase strategy)
                {
                    strategy.Arguments = arguments;
                    strategy.ScriptSource = script;
                }
                else if (arguments.ValueKind == System.Text.Json.JsonValueKind.Object && arguments.EnumerateObject().Any())
                    throw new InvalidDataException($"Strategy must derive from StrategyBase to use Args: {scriptPath}");
                return instance;
            };
        }
    }

    //Aykut Boorkmark 083 - CSX derleyicisini hazırla.
    private static Func<IStrategy> Compile(string path, string source)
    {
        var options = ScriptOptions.Default
            .WithFilePath(path)
            .AddReferences(typeof(IStrategy).Assembly)
            .AddImports("System", "System.Collections.Generic", "AlgoTrade.Core",
                        "AlgoTrade.Core.Trading.Strategies");

        var script = CSharpScript.Create<IStrategy>(source, options);
        //Aykut Boorkmark 084 - Derlenmiş koddan çağrılabilir fonksiyon oluştur.
        var create = script.CreateDelegate();

        // Derlenmiş kod ortak, scriptin döndürdüğü nesne her trader için ayrı.
        return () => create().GetAwaiter().GetResult()
            ?? throw new InvalidDataException($"Strategy script did not return an IStrategy: {path}");
    }
}
