using System.Globalization;
using System.Text;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

// Aynı bar şeması diske ve grafiğin sayfalı görünümüne sunulur.
public sealed class MultipleTraderReport
{
    private readonly IReadOnlyList<StockData> bars;
    private readonly TraderLists[] accounts;
    private readonly string title;
    private readonly string priceFormat;
    private readonly IReadOnlyList<GroupBarDecision> decisions;
    public string[] Columns { get; }
    public string[] Names { get; }
    public string Source { get; }
    public int First => accounts[0].FirstBarIndex;
    public int Last => accounts[0].LastBarIndex;

    public MultipleTraderReport(LoadedStockData data, MultipleTrader group)
    {
        bars = data.Bars;
        string symbol = data.Metadata.GetValueOrDefault("GrafikSembol", "...");
        string period = data.Metadata.GetValueOrDefault("GrafikPeriyot", "...");
        title = $"BAR-BY-BAR TRADING DATA (MULTIPLETRADER) - {group.Name} ({symbol}, {period})";
        priceFormat = SingleTraderReport.PriceFormatFor(group.MainTrader.MarketGroup);
        accounts = [group.Lists, .. group.Children.Select(child => child.Lists)];
        decisions = group.Decisions;
        if (!group.MainTrader.AnalysisCompleted || decisions.Count != group.Lists.BarCount ||
            accounts.Any(a => !a.IsFinalized || a.DataCount != bars.Count || a.FirstBarIndex != First || a.LastBarIndex != Last))
            throw new InvalidOperationException("Ortak rapor için hesapların aynı barlarda tamamlanması gerekir.");

        Source = group.UsesRawVotes ? "RawStrategySignal" : "Position";
        Names = ["MainTrader", .. group.Results.Select(child => child.Name)];
        List<string> columns = ["BarNo", "Date", "Time", "Open", "High", "Low", "Close", "Volume", "Size", "Change", "Change%"];
        foreach (string id in group.Results.Select(child => child.Id).Prepend("MainTrader"))
            columns.AddRange([id + "_Yon", id + "_Seviye", id + "_Sinyal", id + "_Pozisyon"]);
        columns.AddRange(["VoteSource", "BuyVotes", "SellVotes", "FlatVotes", "Consensus", "Target",
            "AppliedCommand", "Exit", "EntryBlock", "ReEntryLock", "ReEntryBlocked"]);
        Columns = columns.ToArray();
    }

    public string[] Row(int index) => Row(index, false);

    private string[] Row(int index, bool text)
    {
        if (index < First || index > Last)
            throw new ArgumentOutOfRangeException(nameof(index));
        var b = bars[index];
        var d = decisions[index - First];
        var culture = CultureInfo.InvariantCulture;
        var row = new string[Columns.Length];
        int col = 0;
        row[col++] = index.ToString(culture);
        row[col++] = b.DateTime.ToString("yyyy.MM.dd", culture);
        row[col++] = b.DateTime.ToString("HH:mm:ss", culture);
        row[col++] = b.Open.ToString(text ? priceFormat : null, culture);
        row[col++] = b.High.ToString(text ? priceFormat : null, culture);
        row[col++] = b.Low.ToString(text ? priceFormat : null, culture);
        row[col++] = b.Close.ToString(text ? priceFormat : null, culture);
        row[col++] = b.Volume.ToString(culture);
        row[col++] = b.Size.ToString(culture);
        row[col++] = b.Diff.ToString(text ? priceFormat : "0.########", culture);
        row[col++] = b.ChangePct.ToString(text ? "F2" : "0.######", culture);
        foreach (var account in accounts)
        {
            string direction = account.DirectionList[index];
            row[col++] = text ? direction switch { "Long" => "A", "Short" => "S", "Flat" => "F", _ => "" } : direction;
            row[col++] = account.ExecutionPriceList[index].ToString(text ? priceFormat : null, culture);
            row[col++] = account.SignalsList[index].ToString(text ? "F1" : null, culture);
            row[col++] = account.PositionsList[index].ToString(culture);
        }
        row[col++] = Source;
        row[col++] = d.Buy.ToString(culture);
        row[col++] = d.Sell.ToString(culture);
        row[col++] = d.Flat.ToString(culture);
        row[col++] = d.Consensus.ToString();
        row[col++] = d.Target.ToString();
        row[col++] = accounts[0].AppliedCommandList[index].ToString();
        row[col++] = d.Exit switch
        {
            TradeSignals.Flat when d.SessionClose => "EndOfSession",
            TradeSignals.Buy or TradeSignals.Sell => "ReverseSignal",
            _ => d.Exit.ToString()
        };
        row[col++] = accounts[0].EntryBlockReasonList[index].ToString();
        row[col++] = d.Blocked.ToString();
        row[col] = d.Target != d.Consensus ? "1" : "0";
        return row;
    }

    private int[] TextWidths()
    {
        int[] widths = Columns.Select(column => column.Length).ToArray();
        int[] minimum = [7, 10, 8, 10, 10, 10, 10, 10, 10, 10, 10];
        for (int col = 0; col < minimum.Length; col++)
            widths[col] = Math.Max(widths[col], minimum[col]);

        // Başlık ve tüm satırlar aynı ayraç konumlarını kullanır. Büyük hacimler ve
        // yüksek hassasiyetli fiyatlar için gereken genişliği kırpmadan ölç.
        for (int i = First; i <= Last && !RunStop.AtBoundary(i); i++)
        {
            var row = Row(i, true);
            for (int col = 0; col < widths.Length; col++)
                widths[col] = Math.Max(widths[col], row[col].Length);
        }
        return widths;
    }

    private static void WriteAligned(TextWriter writer, int[] widths, string[] row)
    {
        for (int col = 0; col < widths.Length; col++)
        {
            if (col > 0)
                writer.Write(" | ");
            for (int space = row[col].Length; space < widths[col]; space++)
                writer.Write(' ');
            writer.Write(row[col]);
        }
        writer.WriteLine();
    }

    public void Save(string directory, ReportSettings settings)
    {
        var target = new DirectoryInfo(directory);
        for (var parent = target; parent != null; parent = parent.Parent)
            if (parent.LinkTarget != null || (parent.Exists && parent.Attributes.HasFlag(FileAttributes.ReparsePoint)))
                throw new IOException($"Unsafe report directory: {parent.FullName}");
        target.Create();
        int[] widths = settings.MultipleTraderListsTxt.Length > 0 ? TextWidths() : [];
        var outputs = new List<(string Path, string Temp, StreamWriter Writer, char Separator)>();
        void Add(string name, char separator)
        {
            if (name.Length > 0)
            {
                string path = Path.Combine(directory, name);
                string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                var writer = new StreamWriter(temp, false, new UTF8Encoding(false), 65536) { NewLine = "\r\n" };
                outputs.Add((path, temp, writer, separator));
                if (separator == '|')
                {
                    int length = widths.Sum() + 3 * (widths.Length - 1);
                    writer.WriteLine(title);
                    writer.WriteLine($"Generated: {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
                    writer.WriteLine($"BarSayisi: {decisions.Count}  |  {bars[First].DateTime:yyyy.MM.dd HH:mm:ss} — {bars[Last].DateTime:yyyy.MM.dd HH:mm:ss}");
                    writer.WriteLine(new string('=', length));
                    WriteAligned(writer, widths, Columns);
                    writer.WriteLine(new string('-', length));
                }
                else
                    writer.WriteLine(string.Join(separator, Columns.Select(s => s.Contains(separator) ? "\"" + s + "\"" : s)));
            }
        }
        try
        {
            Add(settings.MultipleTraderListsCsv, ';');
            Add(settings.MultipleTraderListsTxt, '|');
            for (int i = First; i <= Last && !RunStop.AtBoundary(i); i++)
            {
                foreach (var output in outputs)
                {
                    if (output.Separator == '|')
                        WriteAligned(output.Writer, widths, Row(i, true));
                    else
                        output.Writer.WriteLine(string.Join(output.Separator, Row(i)));
                }
            }
            foreach (var output in outputs)
                output.Writer.Dispose();
            if (!RunStop.Check())
                foreach (var output in outputs)
                    File.Move(output.Temp, output.Path, true);
        }
        finally
        {
            foreach (var output in outputs)
            {
                output.Writer.Dispose();
                File.Delete(output.Temp);
            }
        }
    }
}
