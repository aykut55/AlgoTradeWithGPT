using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using System.Text.Json;

namespace AlgoTrade.Core.Scripting;

public sealed record DataSummary(string Symbol, string Period, int Bars);
public sealed record TraderSummary(long Id, string Symbol, string Period, int Bars, int ClosedTrades,
    double NetProfit, double NetReturnPercent, double MaxDrawdownPercent, double Commission, double FinalCapital);

public sealed record ChildSummary(string Id, string Name, TraderSummary Result);
public sealed record MultipleTraderSummary(int ProfileId, string Name, int Workers, TraderSummary Main,
    IReadOnlyList<ChildSummary> Children, string LastTarget);

// Uygulama kendi oturumunu sağlar. Script motoru Console veya UI sınıflarına bağımlı değildir.
public interface IWorkflowSession
{
    string Home { get; }
    string ReplayRoot { get; }
    AlgoTrader Engine { get; }
    AppConfig LoadConfig(object settings);
    T WithEngine<T>(AlgoTrader engine, Func<IWorkflowSession, T> action);
    DataSummary ReadData();
    void Publish(IReadOnlyList<SingleTrader> traders);
    OptimizationSummary Optimize(string startMode, string sourceIdentity, Action<OptimizationLoop> loop);
    IReadOnlyList<TraderSummary> SingleTrader();
    void ConfirmedChart(AlgoTrade.Core.Trading.Analysis.ConfirmedTrader pair, Action? onStarted = null);
    OptimizationSummary Optimize(string startMode = "");
    OptimizationSummary OptimizeConfirmed(bool multiple, string startMode = "");
    void MultipleTrader();
    MultipleTraderSummary RunMultipleTrader();
    void Chart();
    void Chart(SingleTrader trader);
    void ZigZagChart(AlgoTrade.Core.Trading.Analysis.ZigZagChartData data);
    void LastChart();
    void ArchiveChart(string path);
    void WriteReports(string path);
    void ReportViewer(string path = "");
    T WithSettings<T>(object settings, Func<IWorkflowSession, T> action);
    void Exit();
}

public sealed class WorkflowGlobals(IWorkflowSession session, JsonElement args, Action<string> log, CancellationToken token, string sourceIdentity)
{
    public string SourceIdentity { get; } = sourceIdentity;
    public IWorkflowSession Run { get; } = session;
    public JsonElement Args { get; } = args;
    public CancellationToken Token { get; } = token;
    public void Log(string message) => log(message);
}

public static class WorkflowScript
{
    public static async Task<object?> ExecuteAsync(string directory, ScriptSettings settings,
        IWorkflowSession session, Action<string> log, CancellationToken token = default, CancellationToken? scriptToken = null,
        System.Reflection.Assembly[]? references = null)
    {
        token.ThrowIfCancellationRequested();
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        var execute = await CompileAsync<object?>(directory, settings.File, typeof(WorkflowGlobals), token, hash, references).ConfigureAwait(false);
        // Başlatma ve veri okuma şekli değişebilir. Özel script girdileri ise adayı değiştirebilir.
        var inputs = settings.Args.EnumerateObject().Where(p => p.Name is not ("StartMode" or "ReadData"))
            .OrderBy(p => p.Name, StringComparer.Ordinal).ToDictionary(p => p.Name, p => p.Value);
        hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(inputs));
        var globals = new WorkflowGlobals(session, settings.Args, log, scriptToken ?? token, Convert.ToHexString(hash.GetHashAndReset()));
        var result = await execute(globals, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        return result;
    }

    internal static async Task<ScriptRunner<T>> CompileAsync<T>(string directory, string file, Type globals, CancellationToken token,
        System.Security.Cryptography.IncrementalHash? hash = null, System.Reflection.Assembly[]? references = null)
    {
        var sources = new WorkflowSources(Path.GetFullPath(directory));
        string path = sources.Entry(file);
        var options = ScriptOptions.Default.WithFilePath(path).WithSourceResolver(sources)
            .AddReferences(typeof(IWorkflowSession).Assembly, typeof(JsonElement).Assembly, typeof(Enumerable).Assembly)
            .AddImports("System", "System.Collections.Generic", "System.Linq", "System.Text.Json",
                "System.Threading", "System.Threading.Tasks", "AlgoTrade.Core.Scripting", "AlgoTrade.Core.Trading");
        if (references != null && references.Length > 0)
            options = options.AddReferences(references);
        string code = await File.ReadAllTextAsync(path, token).ConfigureAwait(false);
        var script = CSharpScript.Create<T>(code, options, globals);
        var compiled = script.CreateDelegate(token);
        if (hash != null)
        {
            // Derlenen kaynak ve #load içerikleri değişmişse eski taramaya ekleme yapılmaz.
            foreach (var tree in script.GetCompilation().SyntaxTrees)
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(tree.GetText(token).ToString());
                hash.AppendData(BitConverter.GetBytes(bytes.Length));
                hash.AppendData(bytes);
            }
        }
        return compiled;
    }

    // #load kaynakları için de aynı kök geçerlidir. Güvenilen CSX tam yetkili C# çalıştırır.
    private sealed class WorkflowSources(string root) : SourceReferenceResolver
    {
        public string Entry(string file)
        {
            if (Path.IsPathRooted(file)) throw new InvalidDataException("ScriptConfig.File must be relative.");
            return ResolveReference(file, null) ?? throw new FileNotFoundException($"Invalid or missing run script: {file}");
        }

        public override string? NormalizePath(string path, string? baseFilePath)
        {
            string full = Path.GetFullPath(path, Path.GetDirectoryName(baseFilePath) ?? root);
            string relative = Path.GetRelativePath(root, full);
            bool inside = !Path.IsPathRooted(relative) && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                && full.EndsWith(".csx", StringComparison.OrdinalIgnoreCase);
            return inside ? full : null;
        }

        public override string? ResolveReference(string path, string? baseFilePath)
        {
            string? full = NormalizePath(path, baseFilePath);
            if (full != null && File.Exists(full))
            {
                string current = root;
                foreach (var part in Path.GetRelativePath(root, full).Split(Path.DirectorySeparatorChar))
                {
                    current = Path.Combine(current, part);
                    if (File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
                        throw new InvalidDataException($"Linked script path: {current}");
                }
            }
            else full = null;
            return full;
        }

        public override Stream OpenRead(string resolvedPath) => File.OpenRead(resolvedPath);
        public override bool Equals(object? other) => ReferenceEquals(this, other);
        public override int GetHashCode() => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);
    }
}
