using AlgoTrade.Core.Trading.Traders;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AlgoTrade.Core.Trading.Reports;

public static class PortfolioArchive
{
    public static string Root(string home) => Path.Combine(home, "outputs", "portfolioTrader", "Archive");

    public static string Run(string home, Action<string> log, CancellationToken token)
    {
        string root = Directory.CreateDirectory(Root(home)).FullName;
        string id = DateTime.Now.ToString("yyyyMMdd_HHmmss_fffffff", CultureInfo.InvariantCulture);
        string pending = Directory.CreateDirectory(Path.Combine(root, ".pending-" + Guid.NewGuid().ToString("N"))).FullName;
        string folder = Path.Combine(root, id);
        try
        {
            using var trader = new PortfolioTrader(home);
            var curve = new List<PortfolioPoint>();
            int stride = 1;
            long index = 0;
            using (var equity = Writer("Equity.csv"))
            using (var trades = Writer("Trades.csv"))
            {
                equity.WriteLine("Time;Equity;Realized;Unrealized;Used;Available;DrawdownPercent;OpenPositions");
                trades.WriteLine("Account;Entry;Exit;Direction;Units;Multiplier;EntryPrice;ExitPrice;Gross;Commission;Net");
                trader.Point += p =>
                {
                    equity.WriteLine(FormattableString.Invariant($"{p.Time:O};{p.Equity:R};{p.Realized:R};{p.Unrealized:R};{p.Used:R};{p.Available:R};{p.DrawdownPercent:R};{p.OpenPositions}"));
                    if (index++ % stride == 0) curve.Add(p);
                    if (curve.Count >= 4096)
                    {
                        curve = curve.Where((_, i) => i % 2 == 0).ToList();
                        stride *= 2;
                    }
                };
                trader.Closed += (key, open, close, x) =>
                    trades.WriteLine(FormattableString.Invariant($"{key};{open:O};{close:O};{x.Direction};{x.UnitCount};{x.ContractMultiplier};{x.EntryPrice:R};{x.ExitPrice:R};{x.GrossProfit:R};{x.Commission:R};{x.NetProfit:R}"));
                var result = trader.Run(log, token);
                if (curve[^1].Time != result.Final.Time) curve.Add(result.Final);
                log(FormattableString.Invariant($"[Portföy] {result.Closed} işlem · Getiri %{result.ReturnPercent:F2} · Maks. düşüş %{result.MaxDrawdownPercent:F2} · Özkaynak {result.Final.Equity:F2}"));
                using var summary = File.Create(Path.Combine(pending, "Summary.json"));
                JsonSerializer.Serialize(summary, new { id, result, curve }, JsonSerializerOptions.Web);
                using var report = Writer("Report.txt");
                report.WriteLine($"PORTFÖY   {result.Settings.Name}   {id}");
                report.WriteLine(FormattableString.Invariant($"Sermaye {result.Settings.InitialCapital:F2}   Özkaynak {result.Final.Equity:F2}   Getiri %{result.ReturnPercent:F2}   Maks. düşüş %{result.MaxDrawdownPercent:F2}   Kazanma %{result.WinPercent:F2}"));
                report.WriteLine("Hesap            | Sembol                 | Periyot | İşlem | Engel |     Komisyon |           Net | Pozisyon");
                report.WriteLine(new string('-', 110));
                foreach (var a in result.Accounts)
                    report.WriteLine(FormattableString.Invariant($"{a.Key,-16} | {a.Symbol,-22} | {a.Period,7} | {a.Closed,5} | {a.Blocked,5} | {a.Commission,12:F2} | {a.Net,13:F2} | {a.Position}"));
            }
            token.ThrowIfCancellationRequested();
            Directory.Move(pending, folder);
            log($"[Portföy] {folder}");
        }
        finally
        {
            if (Directory.Exists(pending)) Directory.Delete(pending, true);
        }
        return folder;

        StreamWriter Writer(string name) => new(Path.Combine(pending, name), false, new UTF8Encoding(false)) { NewLine = "\r\n" };
    }
}
