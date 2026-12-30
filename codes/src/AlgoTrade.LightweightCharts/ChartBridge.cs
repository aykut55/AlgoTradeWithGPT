using System.Net.WebSockets;
using System.Text.Json;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Scripting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AlgoTrade.LightweightCharts;

// Bağlantı tek bir sekmeye ve tek bir isteğe aittir. Grafik komutları sıralı yürütülür.
internal static class ChartBridge
{
    internal static string Map(WebApplication server, AppSettings app)
    {
        string session = "chart-" + Guid.NewGuid().ToString("N");
        var gate = new SemaphoreSlim(1, 1);
        server.UseWebSockets();
        server.MapGet("/bridge/chart", async (HttpContext context) =>
        {
            if (!context.WebSockets.IsWebSocketRequest ||
                context.Request.Headers.Origin.ToString() != $"http://127.0.0.1:{context.Connection.LocalPort}" ||
                !context.WebSockets.WebSocketRequestedProtocols.Contains(session))
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            else if (!gate.Wait(0))
                context.Response.StatusCode = StatusCodes.Status409Conflict;
            else
            {
                try
                {
                    using var socket = await context.WebSockets.AcceptWebSocketAsync(session);
                    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted,
                        server.Lifetime.ApplicationStopping);
                    deadline.CancelAfter(app.CSharpBridge.Timeout());
                    await ExchangeAsync(socket, app, deadline.Token);
                }
                catch (Exception ex) when (ex is OperationCanceledException or WebSocketException)
                {
                    context.Abort();
                }
                finally { gate.Release(); }
            }
        });
        return session;
    }

    private static async Task ExchangeAsync(WebSocket socket, AppSettings app, CancellationToken token)
    {
        string requestId = "";
        int sequence = 0;
        async Task<JsonElement> Command(string name, object args, CancellationToken ct)
        {
            int number = ++sequence;
            await SendAsync(socket, new { requestId, number, command = name, args }, ct);
            var reply = await ReadAsync(socket, ct);
            if (reply.GetProperty("requestId").GetString() != requestId ||
                reply.GetProperty("number").GetInt32() != number || !reply.GetProperty("success").GetBoolean())
                throw new InvalidDataException("Grafik komutu tamamlanamadı.");
            return reply.GetProperty("result");
        }

        BridgeResponse response;
        try
        {
            var input = await ReadAsync(socket, token);
            var request = input.Deserialize<BridgeRequest>(CSharpBridge.Json) ?? throw new InvalidDataException();
            requestId = request.RequestId;
            object? result = await new ChartScript(request, Command, token).RunAsync(app);
            response = new(1, requestId, true, result, null);
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or WebSocketException))
        {
            AlgoTrade.Core.Logging.ConsoleOutput.Error($"[ChartBridge] {ex.Message}");
            response = new(1, requestId, false, null, "Grafik isteği tamamlanamadı. Konsol kaydını kontrol edin.");
        }
        await SendAsync(socket, response, token);
        await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", token);
    }

    private static Task SendAsync(WebSocket socket, object message, CancellationToken token) =>
        socket.SendAsync(new ArraySegment<byte>(JsonSerializer.SerializeToUtf8Bytes(message, CSharpBridge.Json)),
            WebSocketMessageType.Text, true, token);

    private static async Task<JsonElement> ReadAsync(WebSocket socket, CancellationToken token)
    {
        byte[] buffer = new byte[65536];
        int used = 0;
        ValueWebSocketReceiveResult part;
        do
        {
            if (used == buffer.Length) throw new InvalidDataException("Grafik isteği 64 KiB sınırını aştı.");
            part = await socket.ReceiveAsync(buffer.AsMemory(used), token);
            if (part.MessageType != WebSocketMessageType.Text) throw new InvalidDataException("JSON metni gerekli.");
            used += part.Count;
        } while (!part.EndOfMessage);
        return JsonSerializer.Deserialize<JsonElement>(buffer.AsSpan(0, used));
    }
}
