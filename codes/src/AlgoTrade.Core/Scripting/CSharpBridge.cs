using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgoTrade.Core.Configuration;

namespace AlgoTrade.Core.Scripting;

public sealed record BridgeProgram(string Executable, string[] Arguments);

public sealed record BridgeSettings
{
    public int TimeoutSeconds { get; init; } = 120;
    public int? WorkflowTimeoutSeconds { get; init; }
    public Dictionary<string, string> Workflows { get; init; } = new();
    public Dictionary<string, BridgeProgram> Programs { get; init; } = new();
    public Dictionary<string, string> ChartScripts { get; init; } = new();

    public TimeSpan Timeout(string operation = "")
    {
        if (Workflows == null || Programs == null || ChartScripts == null)
            throw new InvalidDataException("CSharpBridge kayıt listeleri boş nesne olabilir, null olamaz.");
        if (TimeoutSeconds is < 1 or > 86400)
            throw new InvalidDataException("CSharpBridge.TimeoutSeconds 1–86400 aralığında olmalı.");
        if (WorkflowTimeoutSeconds is < 1 or > 86400)
            throw new InvalidDataException("CSharpBridge.WorkflowTimeoutSeconds 1–86400 aralığında olmalı.");
        int seconds = operation == "runWorkflow" ? (WorkflowTimeoutSeconds ?? TimeoutSeconds) : TimeoutSeconds;
        return TimeSpan.FromSeconds(seconds);
    }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record BridgeRequest(int Version, string RequestId, string Operation, string ScriptId, JsonElement Args)
{
    public void Validate()
    {
        if (Version != 1 || string.IsNullOrWhiteSpace(RequestId) || RequestId.Length > 128 ||
            string.IsNullOrWhiteSpace(ScriptId) || Args.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("version=1, requestId, scriptId ve args nesnesi gerekli.");
    }
}

public sealed record BridgeResponse(int Version, string RequestId, bool Success, object? Result, string? Error);

public static class CSharpBridge
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        NumberHandling = JsonNumberHandling.Strict
    };

    public static async Task<BridgeResponse> ExecuteAsync(IWorkflowSession session, BridgeRequest request,
        Action<string> log, CancellationToken token = default)
    {
        BridgeResponse response;
        try
        {
            request.Validate();
            BridgeSettings settings = session.Engine.Settings.CSharpBridge;
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
            timeout.CancelAfter(settings.Timeout(request.Operation));
            object? result;
            if (request.Operation == "runWorkflow" && settings.Workflows.TryGetValue(request.ScriptId, out var file))
            {
                var script = new ScriptSettings { File = file, Args = request.Args };
                string root = Path.Combine(session.Home, "inputs", "scripts", "runs");
                result = await WorkflowScript.ExecuteAsync(root, script, session, log, timeout.Token);
            }
            else if (request.Operation == "runExternal")
                result = await RunExternalAsync(settings, request.ScriptId, request.Args, log, timeout.Token);
            else
                throw new InvalidDataException("Kayıtlı iş akışı veya geçerli işlem bulunamadı.");
            timeout.Token.ThrowIfCancellationRequested();
            response = new(1, request.RequestId, true, result, null);
        }
        catch (Exception ex)
        {
            log(ex.ToString());
            string error = ex is OperationCanceledException
                ? token.IsCancellationRequested ? "İptal edildi." : "Süre aşıldı."
                : ex.Message;
            response = new(1, request.RequestId, false, null, error);
        }
        return response;
    }

    // Program ve sabit argümanlar yalnızca uygulamanın güvenilen profilinden gelir.
    public static async Task<JsonElement> RunExternalAsync(BridgeSettings settings, string id, JsonElement args,
        Action<string> log, CancellationToken token = default)
    {
        TimeSpan timeout = settings.Timeout();
        if (!settings.Programs.TryGetValue(id, out var program) || program == null || program.Arguments == null ||
            !Path.IsPathFullyQualified(program.Executable) || !File.Exists(program.Executable))
            throw new InvalidDataException($"Program kayıtlı değil veya tam yolu geçersiz: {id}");
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(timeout);
        var ct = deadline.Token;
        ct.ThrowIfCancellationRequested();
        var info = new ProcessStartInfo(program.Executable)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (string arg in program.Arguments) info.ArgumentList.Add(arg);
        using var process = Process.Start(info) ?? throw new InvalidOperationException("Program başlatılamadı.");
        try
        {
            var stdout = ReadAsync(process.StandardOutput, ct);
            var stderr = ReadAsync(process.StandardError, ct);
            await process.StandardInput.WriteLineAsync(args.GetRawText().AsMemory(), ct);
            process.StandardInput.Close();
            await process.WaitForExitAsync(ct);
            string diagnostic = await stderr;
            if (diagnostic.Length > 0) log(diagnostic);
            string output = await stdout;
            if (process.ExitCode != 0)
                throw new InvalidOperationException($"{id} çıkış kodu {process.ExitCode}.");
            return JsonSerializer.Deserialize<JsonElement>(output);
        }
        finally
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
        }
    }

    // Sınırdan sonra da boruyu boşalt. Alt süreç dolu çıktı tamponunda beklemesin.
    private static async Task<string> ReadAsync(StreamReader input, CancellationToken token)
    {
        const int limit = 1_048_576;
        var text = new StringBuilder();
        var buffer = new char[4096];
        int length;
        while ((length = await input.ReadAsync(buffer.AsMemory(), token)) > 0)
            if (text.Length <= limit) text.Append(buffer, 0, length);
        if (text.Length > limit)
            throw new InvalidDataException("Köprü çıktısı 1.048.576 karakter sınırını aşıyor.");
        return text.ToString();
    }
}
