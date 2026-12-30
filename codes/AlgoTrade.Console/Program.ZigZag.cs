using AlgoTrade.Core.Trading.Analysis;
using System.Text.Json;

internal sealed partial class Program
{
    private void ShowArchivedZigZag(ChartManager charts, ZigZagChartData data)
    {
        // Görünürlük kullanıcı tercihidir. Arşivin hesap ve kalite ayarlarını koru.
        try
        {
            var defaults = ZigZagAnalysis.Load(rootDirectory).DefaultVisiblePercents;
            data = data with { Settings = data.Settings with { DefaultVisiblePercents = defaults } };
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException
            or UnauthorizedAccessException or ArgumentException)
        {
            ConsoleOutput.WriteLine($"[ZigZag] Arşivdeki profil görünürlüğü kullanılacak. {ex.Message}");
        }
        charts.ShowZigZag(data, true);
    }

    private void SelectZigZagArchive(ChartManager charts, Func<string> read)
    {
        if (!charts.Enabled)
            ConsoleOutput.WriteLine("Charts are disabled.");
        else
        {
            string output = Path.Combine(rootDirectory, "outputs", "zigzag");
            string backup = Path.Combine(rootDirectory, "inputs", "binaries", "zigzag");
            var runs = new Dictionary<string, (string Label, string Binary, string Csv)>(StringComparer.OrdinalIgnoreCase);
            // Önce eski dizini tara. Aynı kimlik Archive içinde varsa yeni konum önceliklidir.
            foreach (string parent in new[] { output, Path.Combine(output, "Archive") })
            {
                if (!Directory.Exists(parent)) continue;
                foreach (string folder in Directory.EnumerateDirectories(parent))
                {
                    string name = Path.GetFileName(folder);
                    if (name.Equals("Archive", StringComparison.OrdinalIgnoreCase)
                        || name.Equals("Exports", StringComparison.OrdinalIgnoreCase)) continue;
                    string summary = Path.Combine(folder, "Summary.json");
                    if (folder.EndsWith(".partial") || !File.Exists(summary)) continue;
                    string binary = Path.Combine(folder, ZigZagChartData.FileName);
                    bool csv = new[] { "ZigZagPivotLists.csv", "ZigZagPivots.csv", "ZigZagConfig.json" }
                        .All(name => File.Exists(Path.Combine(folder, name)));
                    if (!File.Exists(binary) && !csv) continue;
                    try
                    {
                        var info = JsonSerializer.Deserialize<ZigZagSummary>(File.ReadAllBytes(summary));
                        string runId = name.Equals("Current", StringComparison.OrdinalIgnoreCase)
                            ? AlgoTrade.Core.Trading.RunOutput.ReadId(folder) : name;
                        if (info != null && runId.Length > 0)
                            runs[runId] = ($"{info.Symbol} / {info.Period} | {info.Bars:N0} bars | {info.Profiles} ZZ",
                                File.Exists(binary) ? binary : "", csv ? folder : "");
                    }
                    catch (Exception ex) when (ex is JsonException or IOException)
                    {
                        ConsoleOutput.WriteLine($"[ZigZag] {summary} | {ex.Message}");
                    }
                }
            }
            if (Directory.Exists(backup))
            {
                foreach (string path in Directory.EnumerateFiles(backup, "*.zzb"))
                {
                    string id = Path.GetFileNameWithoutExtension(path);
                    if (!runs.TryGetValue(id, out var existing))
                        runs[id] = (Path.GetFileName(path), path, "");
                    else if (existing.Binary.Length == 0)
                        runs[id] = (existing.Label, path, existing.Csv);
                }
            }
            var items = runs.OrderByDescending(p => p.Key, StringComparer.Ordinal).ToArray();
            ConsoleOutput.WriteLine("ZigZag Archive | Latest first");
            for (int i = 0; i < items.Length; i++)
            {
                var (id, item) = items[i];
                string date = DateTime.TryParseExact(id[..Math.Min(19, id.Length)], "yyyyMMdd_HHmmss_fff",
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var stamp)
                    ? stamp.ToString("yyyy.MM.dd HH:mm:ss") : id;
                ConsoleOutput.WriteLine($"[{i + 1,3}] {date} | {item.Label} | {(item.Binary.Length > 0 ? "ZZB" : "CSV")}");
            }
            if (items.Length == 0) ConsoleOutput.WriteLine("No ZigZag archives found.");
            else
            {
                Console.Write("Select run [Enter = latest, 0 = back]: ");
                string choice = read().Trim();
                if (choice == "") choice = "1";
                if (int.TryParse(choice, out int selected) && selected >= 1 && selected <= items.Length)
                {
                    var item = items[selected - 1].Value;
                    ConsoleOutput.WriteLine($"[ZigZag] Loading {items[selected - 1].Key}");
                    var candidates = new[] { item.Binary, Path.Combine(backup, items[selected - 1].Key + ".zzb") };
                    bool opened = false;
                    foreach (string file in candidates.Distinct(StringComparer.OrdinalIgnoreCase).Where(File.Exists))
                    {
                        ZigZagChartData chart;
                        try
                        {
                            chart = ZigZagChartData.Load(file);
                        }
                        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException
                            or UnauthorizedAccessException or ArgumentException)
                        {
                            ConsoleOutput.WriteLine($"[ZigZag] {file} | {ex.Message}");
                            continue;
                        }
                        ShowArchivedZigZag(charts, chart);
                        opened = true;
                        break;
                    }
                    if (!opened && item.Csv.Length > 0)
                    {
                        ConsoleOutput.WriteLine($"[ZigZag] CSV | {item.Csv}");
                        ShowArchivedZigZag(charts, ZigZagChartData.LoadCsv(item.Csv));
                    }
                    else if (!opened) ConsoleOutput.WriteLine("No readable ZigZag archive found.");
                }
                else if (choice != "0") ConsoleOutput.WriteLine("Invalid selection.");
            }
        }
    }
}
