using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading;

internal sealed partial class Program
{
    private void OpenConfirmedRun(string selection, ChartManager charts, Func<string> input)
    {
        string key = selection[..^1];
        string outputName = key == "13" ? ConfirmedMultipleTrader.DirectoryName : "confirmedTrader";
        string root = Path.Combine(rootDirectory, "outputs", "logs", outputName);
        string current = Path.Combine(root, "Current");
        string folder = "";
        if (selection.EndsWith('a'))
        {
            if (ConfirmedArchive.IsComplete(current))
                folder = current;
            else
                ConsoleOutput.WriteLine($"Son koşumda teyit arşivi yok. SaveBinary açıkken [{key}] çalıştırın.");
        }
        else
        {
            string archive = Path.Combine(root, "Archive");
            var folders = new List<string>();
            if (ConfirmedArchive.IsComplete(current)) folders.Add(current);
            if (Directory.Exists(archive))
                folders.AddRange(Directory.EnumerateDirectories(archive).Where(ConfirmedArchive.IsComplete).OrderDescending());
            if (folders.Count == 0)
                ConsoleOutput.WriteLine($"Teyit arşivi bulunamadı. SaveBinary açıkken [{key}] çalıştırın.");
            else
            {
                for (int i = 0; i < folders.Count; i++)
                    ConsoleOutput.WriteLine($"[{i + 1}] {(folders[i] == current ? "Son koşum · " : "")}{RunOutput.ReadId(folders[i])}");
                Console.Write("Teyitli koşum numarası (Enter/Esc iptal) > ");
                string choice = input();
                if (int.TryParse(choice, out int number) && number > 0 && number <= folders.Count)
                    folder = folders[number - 1];
                else if (!string.IsNullOrWhiteSpace(choice))
                    ConsoleOutput.WriteLine("Geçersiz koşum numarası.");
            }
        }

        if (folder.Length > 0)
        {
            string id = RunOutput.ReadId(folder);
            if (id.Length == 0) throw new InvalidDataException("Teyitli koşum kimliği eksik.");
            var run = ConfirmedArchive.Load(folder);
            var data = run.Actual.Data;
            string symbol = data.Metadata["GrafikSembol"];
            ConsoleOutput.WriteLine($"[Teyit] {symbol} · {data.Metadata["GrafikPeriyot"]} · {data.Bars.Count} bar · {id}");
            if (selection.EndsWith('c'))
            {
                var reports = algoTrader.Settings.ForSymbol(symbol).Reports;
                if (reports.Enabled && reports.HasReports)
                {
                    string path = Path.Combine(rootDirectory, "outputs", "logs", "replay", outputName, id);
                    ChartManager.WriteConfirmedReports(path, reports, run.Virtual.WriteReports, run.Actual.WriteReports, run.GroupReport);
                }
                else ConsoleOutput.WriteLine("ReportConfig.json içinde raporlar kapalı.");
            }
            else if (charts.Enabled)
                charts.ShowConfirmed(run, folder);
            else
                ConsoleOutput.WriteLine("Grafik gösterimi kapalı.");
        }
    }

    private void AnalyzePositions(string selection, Func<string> input)
    {
        bool confirmation = selection.StartsWith("12", StringComparison.Ordinal);
        string root = Path.Combine(rootDirectory, "outputs", confirmation ? "entryConfirmation" : "positionAnalysis");
        string folder = Path.Combine(root, "Current");
        if (selection.Length == 2)
        {
            string config = Path.Combine(rootDirectory, "inputs", "configs", "appConfig", "AppConfig.json");
            var options = AppConfigLoader.LoadAnalysis(config, confirmation);
            var reports = algoTrader.Settings.Reports;
            string file = options.ArchiveFile.Length == 0 ? reports.BinaryFileName : options.ArchiveFile;
            string source = Path.Combine(BinaryDirectory(reports, true), file);
            if (!File.Exists(source))
                throw new FileNotFoundException($"Önce SingleTrader arşivi oluşturun. {source}");
            ConsoleOutput.WriteLine($"Analiz başlıyor · {source}");
            folder = PositionAnalysis.Run(source, root, options, confirmation, token);
        }
        else if (selection.EndsWith('b'))
        {
            string archive = Path.Combine(root, "Archive");
            string[] folders = Directory.Exists(archive)
                ? Directory.GetDirectories(archive).OrderDescending().ToArray() : [];
            folder = "";
            if (folders.Length > 0)
            {
                for (int i = 0; i < folders.Length; i++)
                    ConsoleOutput.WriteLine($"[{i + 1}] {Path.GetFileName(folders[i])}");
                Console.Write("Koşum numarası (Enter iptal) > ");
                if (int.TryParse(input(), out int number) && number > 0 && number <= folders.Length)
                    folder = folders[number - 1];
            }
            else ConsoleOutput.WriteLine("Arşiv boş.");
        }

        if (folder.Length > 0)
        {
            string path = Path.Combine(folder, "Chart.html");
            if (File.Exists(path))
            {
                ConsoleOutput.WriteLine($"Analiz · {path}");
                var chart = algoTrader.Settings.ChartSettings;
                if (chart.Enabled == 1 && chart.Charts.LightweightCharts.OpenBrowser == 1)
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            else ConsoleOutput.WriteLine("Önce analiz çalıştırın.");
        }
    }
}
