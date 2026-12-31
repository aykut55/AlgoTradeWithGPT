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

    public async Task<double[]> GetClosesAsync(int first, int count)
    {
        if (first < 0 || count is < 1 or > 1024) throw new ArgumentOutOfRangeException(nameof(count));
        var response = await send("getCloses", new { first, count }, token);
        var values = response.Deserialize<double[]>();
        if (values == null || values.Length != count || !values.All(double.IsFinite))
            throw new InvalidDataException("Kapanış serisi beklenen uzunlukta değil.");
        return values;
    }

    public Task<JsonElement> SetOverlayAsync(string label, int first, double[] values, int marker, string text)
    {
        if (string.IsNullOrWhiteSpace(label) || label.Length > 48 || text == null || text.Length > 48)
            throw new ArgumentException("Grafik etiketi en fazla 48 karakter olmalı.");
        if (first < 0 || values == null || values.Length is < 1 or > 1024 || !values.All(double.IsFinite)
            || marker < first || marker - first >= values.Length)
            throw new ArgumentException("Geçersiz grafik serisi veya işaret konumu.");
        return send("setOverlay", new { label, first, values, marker, text }, token);
    }

    public Task<JsonElement> ClearOverlayAsync() => send("clearOverlay", new { }, token);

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
