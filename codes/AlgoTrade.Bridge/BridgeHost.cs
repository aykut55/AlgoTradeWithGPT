using System.Text.Json;
using System.Text.Json.Nodes;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Logging.Sinks;
using AlgoTrade.Core.Scripting;
using AlgoTrade.Core.Trading;

namespace AlgoTrade.Bridge;

// Her çağrı yeni bir çalışma dizininde, argümansız başlar. Kaynak profil ve loglar korunur.
public static class BridgeHost
{
    private static async Task<int> Main()
    {
        // Ana uygulamanın log temizliğini çalıştırmadan rapor ilerlemesini göster.
        using var logger = LogManager.GetInstance();
        logger.RegisterSink(new ConsoleSink());
        string job = Environment.CurrentDirectory;
        string id = "";
        int code = 1;
        using var cancel = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancel.Cancel(); };
        try
        {
            using var claim = new FileStream("request.lock", FileMode.CreateNew, FileAccess.Write, FileShare.None);
            if (File.Exists("result.json")) throw new IOException("Yeni bir çağrı dizini gerekli.");
            BridgeResponse response;
            try
            {
                var input = new FileInfo("request.json");
                if (input.Length > 1048576) throw new InvalidDataException("request.json 1 MiB sınırını aşıyor.");
                var request = JsonSerializer.Deserialize<BridgeRequest>(File.ReadAllText(input.FullName), CSharpBridge.Json)
                    ?? throw new InvalidDataException("Boş istek.");
                id = request.RequestId;
                response = await ExecuteAsync(request, Path.Combine(job, "run"), Console.Error.WriteLine, cancel.Token);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                response = new(1, id, false, null, ex.Message);
            }
            string json;
            try { json = JsonSerializer.Serialize(response, CSharpBridge.Json); }
            catch (Exception ex) when (ex is NotSupportedException or JsonException or ArgumentException)
            {
                response = new(1, id, false, null, "Betik sonucu JSON biçimine dönüştürülemedi.");
                json = JsonSerializer.Serialize(response, CSharpBridge.Json);
            }
            await File.WriteAllTextAsync("result.tmp", json + "\r\n");
            File.Move("result.tmp", "result.json");
            code = response.Success ? 0 : 1;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.Message); }
        return code;
    }

    // Uygulama içi kullanımda request.json ve alt süreç gerekmez.
    public static async Task<BridgeResponse> ExecuteAsync(BridgeRequest request, string home,
        Action<string> log, CancellationToken token = default)
    {
        request.Validate();
        token.ThrowIfCancellationRequested();
        string root = Path.GetFullPath(home);
        var app = AppConfigLoader.Load(Prepare(root, request));
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(app.AppSettings.CSharpBridge.Timeout(request.Operation));
        using var engine = new AlgoTrader(app);
        var session = new global::Program(engine, root, timeout.Token).CreateWorkflow();
        // Oturumun süre sınırını çağıranın iptalinden ayrı tut.
        return await CSharpBridge.ExecuteAsync(session, request, log, token);
    }

    private static string Prepare(string home, BridgeRequest request)
    {
        if (Directory.Exists(home)) throw new IOException("Çağrı dizininde run zaten var.");
        string src = Path.Combine(AppContext.BaseDirectory, "inputs");
        string dst = Path.Combine(home, "inputs");
        foreach (string part in new[] { "configs", "scripts" })
        {
            foreach (string file in Directory.EnumerateFiles(Path.Combine(src, part), "*",
                new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
            {
                if (Path.GetExtension(file) is ".json" or ".csx")
                {
                    string target = Path.Combine(dst, Path.GetRelativePath(src, file));
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.Copy(file, target);
                }
            }
        }
        string path = Path.Combine(dst, "configs", "appConfig", "AppConfig.json");
        var config = JsonNode.Parse(File.ReadAllText(path))!;
        var settings = config["AppSettings"]!;
        settings["RunMode"] = "Automatic";
        settings["ChartConfig"]!["Enabled"] = 0;
        settings["ScriptConfig"]!["RunOnAutomatic"] = false;
        // Özet çağrısı yalnızca bu koşumun AppConfig kopyasında raporları kapatır.
        if (request.Operation == "runWorkflow" && request.Args.TryGetProperty("SummaryOnly", out var summary)
            && summary.GetBoolean())
        {
            var report = settings["ReportConfig"]!.AsObject();
            report["Args"] ??= new JsonObject();
            report["Args"]!["Enabled"] = false;
            report["Args"]!["SaveBinary"] = false;
        }
        File.WriteAllText(path, config.ToJsonString(new JsonSerializerOptions { WriteIndented = true })
            .ReplaceLineEndings("\r\n") + "\r\n");
        return path;
    }
}
