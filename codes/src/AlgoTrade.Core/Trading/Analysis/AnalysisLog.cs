using System.Globalization;
using System.Text;
using AlgoTrade.Core.Trading.Reports;

namespace AlgoTrade.Core.Trading.Analysis;

internal sealed class AnalysisLog : IDisposable
{
    private readonly List<(StreamWriter Writer, int[]? Widths)> files = [];
    private readonly ReportLine line = new();

    public AnalysisLog(string directory, AnalysisSettings settings, string name, string header)
    {
        string[] fields = header.Split(' ');
        try
        {
            foreach (string format in settings.Logs.GetValueOrDefault(name, []).Distinct())
            {
                var writer = new StreamWriter(Path.Combine(directory, name + "." + format.ToLowerInvariant()),
                    false, new UTF8Encoding(true), 65536) { NewLine = "\r\n" };
                int[]? widths = format == "Csv" ? null : fields.Select(f => Math.Max(f.Length, 19)).ToArray();
                files.Add((writer, widths));
                line.Write(writer, fields, widths);
            }
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public void Write(params object?[] values)
    {
        if (files.Count > 0)
        {
            string[] row = Array.ConvertAll(values, x => x switch
            {
                DateTime time => time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                double number => number.ToString("0.##########", CultureInfo.InvariantCulture),
                _ => Convert.ToString(x, CultureInfo.InvariantCulture) ?? ""
            });
            foreach (var file in files)
                line.Write(file.Writer, row, file.Widths);
        }
    }

    public void Dispose()
    {
        foreach (var file in files) file.Writer.Dispose();
    }
}
