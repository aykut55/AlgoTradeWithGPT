using System.Globalization;
using System.Text;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

// Aynı bar şeması diske ve grafiğin sayfalı görünümüne sunulur.
public sealed partial class MultipleTraderReport
{
    private readonly IReadOnlyList<StockData> bars;
    private readonly TraderLists main;
    private sealed record Account(IReadOnlyList<string> DirectionList, IReadOnlyList<double> ExecutionPriceList,
        IReadOnlyList<sbyte> SignalsList, IReadOnlyList<sbyte> PositionsList)
    {
        internal static Account From(TraderLists lists) =>
            new(lists.DirectionList, lists.ExecutionPriceList, lists.SignalsList, lists.PositionsList);
    }
    private readonly Account[] accounts;
    private readonly string[] childIds;
    private readonly string title;
    private readonly string priceFormat;
    private readonly IReadOnlyList<GroupBarDecision> decisions;
    public string[] Columns { get; }
    public string[] Names { get; }
    public string Source { get; }
    public int First => main.FirstBarIndex;
    public int Last => main.LastBarIndex;

    public MultipleTraderReport(LoadedStockData data, MultipleTrader group)
    {
        bars = data.Bars;
        string symbol = data.Metadata.GetValueOrDefault("GrafikSembol", "...");
        string period = data.Metadata.GetValueOrDefault("GrafikPeriyot", "...");
        title = $"BAR-BY-BAR TRADING DATA (MULTIPLETRADER) - {group.Name} ({symbol}, {period})";
        priceFormat = SingleTraderReport.PriceFormatFor(group.MainTrader.MarketGroup);
        main = group.Lists;
        TraderLists[] lists = [main, .. group.Children.Select(child => child.Lists)];
        accounts = lists.Select(Account.From).ToArray();
        childIds = group.Results.Select(c => c.Id).ToArray();
        decisions = group.Decisions;
        if (!group.MainTrader.AnalysisCompleted || decisions.Count != group.Lists.BarCount ||
            lists.Any(a => !a.IsFinalized || a.DataCount != bars.Count || a.FirstBarIndex != First || a.LastBarIndex != Last))
            throw new InvalidOperationException("Ortak rapor için hesapların aynı barlarda tamamlanması gerekir.");

        Source = group.UsesRawVotes ? "RawStrategySignal" : "Position";
        Names = ["MainTrader", .. group.Results.Select(child => child.Name)];
        Columns = CreateColumns();
    }

    private string[] CreateColumns()
    {
        List<string> columns = ["BarNo", "Date", "Time", "Open", "High", "Low", "Close", "Volume", "Size", "Change", "Change%"];
        foreach (string id in childIds.Prepend("MainTrader"))
            columns.AddRange([id + "_Yon", id + "_Seviye", id + "_Sinyal", id + "_Pozisyon"]);
        columns.AddRange(["VoteSource", "BuyVotes", "SellVotes", "FlatVotes", "Consensus", "Target",
            "AppliedCommand", "Exit", "EntryBlock", "ReEntryLock", "ReEntryBlocked"]);
        return columns.ToArray();
    }

    public string[] Row(int index)
    {
        var row = new string[Columns.Length];
        FillRow(index, row);
        return row;
    }

    private void FillRow(int index, string[] row)
    {
        if (index < First || index > Last)
            throw new ArgumentOutOfRangeException(nameof(index));
        var b = bars[index];
        var d = decisions[index - First];
        var culture = CultureInfo.InvariantCulture;
        int col = 0;
        row[col++] = index.ToString(culture);
        row[col++] = b.DateTime.ToString("yyyy.MM.dd", culture);
        row[col++] = b.DateTime.ToString("HH:mm:ss", culture);
        row[col++] = b.Open.ToString(culture);
        row[col++] = b.High.ToString(culture);
        row[col++] = b.Low.ToString(culture);
        row[col++] = b.Close.ToString(culture);
        row[col++] = b.Volume.ToString(culture);
        row[col++] = b.Size.ToString(culture);
        row[col++] = b.Diff.ToString("0.########", culture);
        row[col++] = b.ChangePct.ToString("0.######", culture);
        foreach (var account in accounts)
        {
            row[col++] = account.DirectionList[index];
            row[col++] = account.ExecutionPriceList[index].ToString(culture);
            row[col++] = account.SignalsList[index].ToString(culture);
            row[col++] = account.PositionsList[index].ToString(culture);
        }
        row[col++] = Source;
        row[col++] = d.Buy.ToString(culture);
        row[col++] = d.Sell.ToString(culture);
        row[col++] = d.Flat.ToString(culture);
        row[col++] = d.Consensus.ToString();
        row[col++] = d.Target.ToString();
        row[col++] = main.AppliedCommandList[index].ToString();
        row[col++] = ExitName(d);
        row[col++] = main.EntryBlockReasonList[index].ToString();
        row[col++] = d.Blocked.ToString();
        row[col] = d.Target != d.Consensus ? "1" : "0";
    }

    // CSV yazıldıktan sonra yalnızca TXT biçimi farklı olan hücreleri değiştir.
    private void FormatText(int index, string[] row, string zero)
    {
        var b = bars[index];
        var culture = CultureInfo.InvariantCulture;
        row[3] = b.Open.ToString(priceFormat, culture);
        row[4] = b.High.ToString(priceFormat, culture);
        row[5] = b.Low.ToString(priceFormat, culture);
        row[6] = b.Close.ToString(priceFormat, culture);
        row[9] = b.Diff.ToString(priceFormat, culture);
        row[10] = b.ChangePct.ToString("F2", culture);
        for (int col = 11; col < 11 + 4 * accounts.Length; col += 4)
        {
            row[col] = row[col] switch { "Long" => "A", "Short" => "S", "Flat" => "F", _ => "" };
            row[col + 1] = row[col + 1] == "0" ? zero : accounts[(col - 11) / 4].ExecutionPriceList[index].ToString(priceFormat, culture);
            row[col + 2] = row[col + 2] switch { "1" => "1.0", "-1" => "-1.0", _ => "0.0" };
        }
    }

    private static string ExitName(GroupBarDecision d) => d.Exit switch
    {
        TradeSignals.Flat when d.SessionClose => "EndOfSession",
        TradeSignals.Buy or TradeSignals.Sell => "ReverseSignal",
        _ => d.Exit.ToString()
    };

    private int[] TextWidths()
    {
        int[] widths = Columns.Select(column => column.Length).ToArray();
        int[] minimum = [7, 10, 8, 10, 10, 10, 10, 10, 10, 10, 10];
        for (int col = 0; col < minimum.Length; col++)
            widths[col] = Math.Max(widths[col], minimum[col]);

        // Tarih, saat ve yön gibi genişliği bilinen alanları tekrar biçimlendirme.
        // Hacim, fiyat ve gerçekleşen emirlerde yalnızca gerçekten gereken alanı ölç.
        var culture = CultureInfo.InvariantCulture;
        void Measure(int col, string value) => widths[col] = Math.Max(widths[col], value.Length);
        void Price(int col, double value)
        {
            // 10 karakterlik alan, işaret ve iki ondalıkla altı basamaklı tam sayıyı alır.
            if (priceFormat != "0.00######" || value < -999999 || value > 999999 || value != Math.Truncate(value))
                Measure(col, value.ToString(priceFormat, culture));
        }
        Measure(0, Last.ToString(culture));
        int vote = 11 + 4 * accounts.Length;
        Measure(vote, Source);
        for (int i = First; i <= Last && !RunStop.AtBoundary(i); i++)
        {
            var b = bars[i];
            Price(3, b.Open);
            Price(4, b.High);
            Price(5, b.Low);
            Price(6, b.Close);
            Measure(7, b.Volume.ToString(culture));
            Measure(8, b.Size.ToString(culture));
            Price(9, b.Diff);
            Measure(10, b.ChangePct.ToString("F2", culture));
            for (int j = 0; j < accounts.Length; j++)
                Price(12 + j * 4, accounts[j].ExecutionPriceList[i]);
            var d = decisions[i - First];
            Measure(vote + 4, d.Consensus.ToString());
            Measure(vote + 5, d.Target.ToString());
            Measure(vote + 7, ExitName(d));
            Measure(vote + 8, main.EntryBlockReasonList[i].ToString());
        }
        return widths;
    }

    public void Save(string directory, ReportSettings settings, BarProgress? progress = null)
    {
        var target = new DirectoryInfo(directory);
        for (var parent = target; parent != null; parent = parent.Parent)
            if (parent.LinkTarget != null || (parent.Exists && parent.Attributes.HasFlag(FileAttributes.ReparsePoint)))
                throw new IOException($"Unsafe report directory: {parent.FullName}");
        target.Create();
        var line = new ReportLine();
        var cells = new string[Columns.Length];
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
                    line.Write(writer, Columns, widths);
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
            string zero = 0d.ToString(priceFormat, CultureInfo.InvariantCulture);
            for (int i = First; i <= Last && !RunStop.AtBoundary(i); i++)
            {
                FillRow(i, cells);
                foreach (var output in outputs)
                {
                    if (output.Separator == '|')
                    {
                        FormatText(i, cells, zero);
                        line.Write(output.Writer, cells, widths);
                    }
                    else
                        line.Write(output.Writer, cells);
                }
                if (progress != null) progress.Report(i - First + 1, Last - First + 1);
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
