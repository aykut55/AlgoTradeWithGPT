namespace AlgoTrade.Core.Trading.Scanning;

internal static class ScanBatchRunner
{
    internal static void Run<T>(int seriesCount, int width, int threads, ScanActivityWriter activity,
        Func<int> done, Func<T, int> number, Action<T[]> publish,
        Func<int, Action<int, Action<T[]>, int>> createWorker, CancellationToken token)
    {
        int first = done() / width;
        int skip = done() % width;
        int next = first;
        var pending = new Dictionary<int, T[]>();
        var gate = new object();
        bool failed = false;

        // Sırası gelen kayıt son çalışanı beklemeden diske ve konsola çıkar.
        void Publish(T[] batch)
        {
            lock (gate)
            {
                pending.Add(number(batch[0]), batch);
                while (pending.Remove(done() + 1, out var ready))
                    publish(ready);
                Monitor.PulseAll(gate);
            }
        }

        void Process(int slot)
        {
            var execute = createWorker(slot + 1);
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    if (RunStop.Check()) break;
                    int index;
                    lock (gate)
                    {
                        // Yavaş bir serinin arkasında sınırsız eğri biriktirme.
                        if (failed || next >= seriesCount) break;
                        if (next >= done() / width + 2 * threads)
                        {
                            Monitor.Wait(gate, 200);
                            continue;
                        }
                        index = next++;
                    }
                    execute(index, Publish, index == first ? skip : 0);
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
    }
}
