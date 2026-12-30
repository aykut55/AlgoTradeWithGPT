using System.Text.Json;
using AlgoTrade.Core.Configuration;

namespace AlgoTrade.Core.Scripting;

public sealed class ChartScript(BridgeRequest request, Func<string, object, CancellationToken, Task<JsonElement>> send,
    CancellationToken token)
{
    public JsonElement Args => request.Args;
    public CancellationToken Token => token;

    public Task<JsonElement> GetSelectionAsync() => send("getSelection", new { }, token);

    public Task<JsonElement> SetVisibleRangeAsync(int first, int last)
    {
        if (first < 0 || last < first) throw new ArgumentOutOfRangeException(nameof(first));
        return send("setVisibleRange", new { first, last }, token);
    }

    public async Task<object?> RunAsync(AppSettings app)
    {
        request.Validate();
        if (request.Operation != "runChart" || !app.CSharpBridge.ChartScripts.TryGetValue(request.ScriptId, out var file))
            throw new InvalidDataException("Grafik betiği kayıtlı değil.");
        string root = Path.GetFullPath("../../scripts/bridge", Path.GetDirectoryName(app.ConfigPath)!);
        var execute = await WorkflowScript.CompileAsync<object?>(root, file, typeof(ChartScript), token);
        return await execute(this, token);
    }
}
