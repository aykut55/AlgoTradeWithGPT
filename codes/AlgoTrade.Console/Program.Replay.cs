using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.LightweightCharts;

internal sealed partial class Program
{
    private void ShowReplayPlaylist(ChartManager charts, Func<string> read)
    {
        var reports = algoTrader.Settings.Reports;
        if (!reports.LoadBinary)
            ConsoleOutput.WriteLine("ReportConfig.json içinde LoadBinary.Enabled kapalı.");
        else
        {
            string root = BinaryDirectory(reports, true);
            string directory = Path.Combine(rootDirectory, "outputs", "replayPlaylists");
            var lists = Directory.Exists(directory)
                ? new DirectoryInfo(directory).EnumerateFiles("*.json")
                    .Where(f => f.LinkTarget == null).OrderByDescending(f => f.LastWriteTimeUtc).ToArray()
                : [];
            ConsoleOutput.WriteLine("Offline Replay Playlist");
            for (int i = 0; i < lists.Length; i++)
                ConsoleOutput.WriteLine($"[{i + 1}] {Path.GetFileNameWithoutExtension(lists[i].Name)}");
            Console.Write("[N] Yeni liste | Numara: aç | [0] İptal > ");
            string choice = read().Trim();
            if (choice.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                string[] files = ReplayPlaylist.Sources(root);
                if (files.Length == 0)
                    ConsoleOutput.WriteLine($"STB bulunamadı · {root}");
                else
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        string info;
                        try { info = ReplayPlaylist.Describe(Path.Combine(root, files[i])); }
                        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException
                            or System.Text.Json.JsonException or KeyNotFoundException or InvalidOperationException)
                        {
                            info = "Başlık okunamadı";
                        }
                        ConsoleOutput.WriteLine($"[{i + 1}] {info} · {files[i]}");
                    }
                    ConsoleOutput.WriteLine("Aynı sembol ve periyodun tarihli arşivlerini seçin. İlk hesap ana grafiktir.");
                    Console.Write("STB numaraları (ör. 2,1,3) > ");
                    string order = read().Trim();
                    if (order is not ("" or "0"))
                    {
                        var tracks = order.Split(',', StringSplitOptions.TrimEntries).Select(item =>
                            int.TryParse(item, out int index) && index > 0 && index <= files.Length
                                ? new ReplayTrack(files[index - 1]) : throw new InvalidDataException($"Geçersiz STB numarası: {item}")).ToArray();
                        Console.Write("Liste adı (0 iptal) > ");
                        string name = read().Trim();
                        if (name is not ("" or "0"))
                        {
                            if (name.Length > 100 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.EndsWith('.'))
                                throw new InvalidDataException("Geçersiz liste adı.");
                            Directory.CreateDirectory(directory);
                            string target = Path.Combine(directory, name + ".json");
                            if (File.Exists(target)) throw new IOException("Bu liste zaten var. Farklı bir ad seçin.");
                            OpenPlaylist(new ReplayPlaylist(tracks), root, charts, target);
                        }
                    }
                }
            }
            else if (int.TryParse(choice, out int selected) && selected > 0 && selected <= lists.Length)
                OpenPlaylist(ReplayPlaylist.Read(lists[selected - 1].FullName), root, charts, "");
            else if (choice is not ("" or "0"))
                ConsoleOutput.WriteLine("Geçersiz liste numarası.");
        }
    }

    private void OpenPlaylist(ReplayPlaylist playlist, string root, ChartManager charts, string saveAs)
    {
        var (run, resolved) = playlist.Prepare(root, text => ConsoleOutput.WriteLine(text), token);
        if (saveAs.Length > 0)
        {
            resolved.SaveNew(saveAs);
            ConsoleOutput.WriteLine($"Replay listesi kaydedildi · {saveAs}");
        }
        ConsoleOutput.WriteLine($"Ana grafik ve rapor · {resolved.Tracks[0].File}");
        if (charts.Enabled)
        {
            var options = algoTrader.Settings.ChartSettings.Charts.LightweightCharts;
            var plotter = new LightweightChartsPlotter(options)
            {
                Replay = resolved,
                ExitApplication = charts.RequestExit,
                OpenViewer = OpenReportViewer,
                ArchiveScript = charts.ArchiveScript
            };
            plotter.Add(run.Data);
            plotter.SetAnalysis(run.Data, run.Lists, archivePath: run.ArchivePath);
            plotter.ShowAsync(options.OpenBrowser == 1).GetAwaiter().GetResult();
        }
        else ConsoleOutput.WriteLine("Grafik kapalı. Replay listesi doğrulandı.");
    }
}
