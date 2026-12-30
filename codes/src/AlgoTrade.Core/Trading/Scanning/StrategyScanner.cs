namespace AlgoTrade.Core.Trading.Scanning;

public static class StrategyScanner
{
    public static ScanState Run(string home, string start, Action<string> log, CancellationToken token)
    {
        var plan = new ScanPlan(home);
        string mode = string.IsNullOrWhiteSpace(start) ? plan.Settings.StartMode : start;
        if (mode is not ("Auto" or "New" or "Continue")) throw new InvalidDataException("StartMode geçersiz.");
        string input = Directory.CreateDirectory(Path.Combine(home, "inputs/strategyScanner")).FullName;
        using var writer = new FileStream(Path.Combine(input, "Scanner.lock"), FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        int threads = plan.Settings.ParallelEnabled ? Math.Min(plan.Settings.ThreadCount, Environment.ProcessorCount) : 1;
        threads = Math.Min(threads, plan.Series.Length);
        var store = new ScannerStore(home, plan, mode, log, threads);
        using var activity = store.Activity;
        using var quiet = plan.Settings.ConsoleMode == "Compact" ? Logging.LogManager.GetInstance().SuppressConsole() : null;
        try
        {
            ScanBatchRunner.Run<ScanResult>(plan.Series.Length, plan.Width, threads, activity,
                () => store.State.Done, item => item.Row.Number, store.Publish, slot =>
                {
                    var worker = new ScanExecution(plan, token, activity, slot);
                    return (index, publish, skip) => worker.Execute(index, publish, skip);
                }, token);
            store.Update("Completed");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested || RunStop.Check())
        {
            store.Update("Paused");
        }
        catch
        {
            store.Update("Failed");
            throw;
        }
        log($"[Scanner] {store.State.Status} · {store.State.Done} satır · {store.State.Milliseconds} ms");
        return store.State;
    }

    public static string Replay(string home, string id, int number, CancellationToken token)
    {
        var folder = ScannerResults.Folder(home, id);
        var run = ScannerResults.Read<ScanRun>(Path.Combine(folder, "Run.json"));
        var row = ScannerResults.Rows(home, id).Single(x => x.Number == number);
        var plan = new ScanPlan(home);
        if (row.Status != "OK" || run.Id != id || run.Fingerprint != plan.Fingerprint)
            throw new InvalidOperationException("Yalnızca veri ve ayarları eşleşen başarılı satırlar tekrar çalıştırılabilir.");
        bool main = row.Key == "Main";
        string parent = Path.Combine(home, "inputs/binaries", main ? "multipleTrader" : "singleTrader");
        Directory.CreateDirectory(parent);
        for (var dir = new DirectoryInfo(parent); dir != null && dir.FullName != Path.GetFullPath(home); dir = dir.Parent)
            if (dir.LinkTarget != null) throw new InvalidDataException("Bağlantılı arşiv dizini kullanılamaz.");
        string name = $"Scanner_{number}_{Guid.NewGuid():N}";
        string pending = Path.Combine(parent, ".pending-" + name);
        string destination = Path.Combine(parent, name);
        string file = main ? "Main/SingleTrader.stb" : "SingleTrader.stb";
        new ScanExecution(plan, token).Execute((number - 1) / plan.Width, _ => { },
            plan.Settings.Mode == "Independent" ? (number - 1) % plan.Width : 0,
            row, main ? pending : Path.Combine(pending, file));
        Directory.Move(pending, destination);
        return Path.GetRelativePath(Path.Combine(home, "inputs/binaries"), Path.Combine(destination, file)).Replace('\\', '/');
    }
}
