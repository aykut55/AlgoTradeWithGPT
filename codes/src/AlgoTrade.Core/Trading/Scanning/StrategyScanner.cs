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
            int first = store.State.Done / plan.Width;
            int skip = store.State.Done % plan.Width;
            int next = first;
            var pending = new Dictionary<int, ScanResult[]>();
            var gate = new object();
            bool failed = false;

            // Sırası gelen kayıt son çalışanı beklemeden diske ve konsola çıkar.
            void Publish(ScanResult[] batch)
            {
                lock (gate)
                {
                    pending.Add(batch[0].Row.Number, batch);
                    while (pending.Remove(store.State.Done + 1, out var ready))
                        store.Publish(ready);
                    Monitor.PulseAll(gate);
                }
            }

            void Process(int slot)
            {
                var worker = new ScanExecution(plan, token, activity, slot + 1);
                try
                {
                    while (true)
                    {
                        worker.Check();
                        int index;
                        lock (gate)
                        {
                            // Yavaş bir serinin arkasında sınırsız eğri biriktirme.
                            if (failed || next >= plan.Series.Length) break;
                            if (next >= store.State.Done / plan.Width + 2 * threads)
                            {
                                Monitor.Wait(gate, 200);
                                continue;
                            }
                            index = next++;
                        }
                        worker.Execute(index, Publish, index == first ? skip : 0);
                    }
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested || RunStop.Check()) { }
                catch
                {
                    lock (gate)
                    {
                        failed = true;
                        Monitor.PulseAll(gate);
                    }
                    throw;
                }
                finally { activity.Clear(slot + 1); }
            }

            if (threads == 1) Process(0);
            else Parallel.For(0, threads, new ParallelOptions { MaxDegreeOfParallelism = threads }, Process);
            token.ThrowIfCancellationRequested();
            if (RunStop.Check()) throw new OperationCanceledException();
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
