using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.CodeAnalysis.Scripting;
using System.Text.Json;

namespace AlgoTrade.Core.Scripting;

public sealed record ArchiveGlobals(SavedRun Archive, JsonElement Args, CancellationToken Token);

// Uygulama yalnızca kendi ayarından seçilen betiği kullanır. STB içinden kod yüklenmez.
public sealed class ArchiveScript(string home, ScriptSettings settings)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private ScriptRunner<string> _execute = null!;
    public bool Enabled => !string.IsNullOrWhiteSpace(settings.ArchiveFile);

    public static ArchiveScript ForViewer(string home)
    {
        string path = Path.Combine(home, "inputs", "configs", "appConfig", "AppConfig.json");
        var selection = new ScriptSettings();
        if (File.Exists(path))
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(path), new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
            });
            if (doc.RootElement.TryGetProperty("AppSettings", out var app) && app.TryGetProperty("ScriptConfig", out var config))
                selection = config.Deserialize<ScriptSettings>() ?? selection;
        }
        return new ArchiveScript(home, selection);
    }

    public async Task<string> ExecuteAsync(string archivePath, CancellationToken token)
    {
        if (!Enabled) throw new InvalidOperationException("Archive script is disabled.");
        if (!await _gate.WaitAsync(0, token).ConfigureAwait(false))
            throw new InvalidOperationException("Archive script is already running.");
        try
        {
            _execute ??= await WorkflowScript.CompileAsync<string>(Path.Combine(home, "inputs", "scripts", "runs"),
                settings.ArchiveFile, typeof(ArchiveGlobals), token).ConfigureAwait(false);
            var archive = await Task.Run(() => SingleTraderBinary.LoadBinary(archivePath), token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            string text = await _execute(new ArchiveGlobals(archive, settings.Args, token), token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return text ?? "";
        }
        finally
        {
            _gate.Release();
        }
    }
}
