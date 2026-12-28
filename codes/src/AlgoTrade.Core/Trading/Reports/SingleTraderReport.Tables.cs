using System.Globalization;
using System.Text;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

internal sealed partial class SingleTraderReport
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private string PriceFormat => PriceFormatFor(Trader.MarketGroup);
    internal static string PriceFormatFor(string marketGroup) => marketGroup.ToUpperInvariant() switch
    {
        "FX" => "0.00000###", "CRYPTO" => "0.00000000########", _ => "0.00######"
    };

    // Aynı hücreleri iki dosyada kullan. Bellekte yalnızca mevcut satır tutulur.
    private sealed class Table : IDisposable
    {
        private readonly TextWriter csv = TextWriter.Null;
        private readonly TextWriter txt = TextWriter.Null;
        internal bool Active => csv != TextWriter.Null || txt != TextWriter.Null;
        private readonly (string Header, int Width)[] columns;
        private readonly bool endBar;

        internal Table(SingleTraderReport report, string name, string title, params (string Header, int Width)[] columns)
        {
            this.columns = columns;
            endBar = name == "Performans";
            try
            {
                if (report.Enabled(name + ".csv"))
                    csv = CreateSharedWriter(report.FileName(name + ".csv"));
                if (report.Enabled(name + ".txt"))
                    txt = CreateSharedWriter(report.FileName(name + ".txt"));
                var bars = report.Data.Bars;
                txt.WriteLine($"{title} - {report.SistemName} ({report.GrafikSembol}, {report.GrafikPeriyot})");
                txt.WriteLine($"Generated: {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
                if (name != "ListsMinimal")
                    txt.WriteLine($"BarSayisi: {bars.Count}  |  {bars[0].DateTime:yyyy.MM.dd HH:mm:ss} — {bars[^1].DateTime:yyyy.MM.dd HH:mm:ss}");
                int width = columns.Sum(c => Math.Max(c.Header.Length, Math.Abs(c.Width)))
                    + (columns.Length - 1) * 3 + (endBar ? 2 : 0);
                txt.WriteLine(new string('=', width));
                Write(columns.Select(c => c.Header).ToArray());
                txt.WriteLine(new string('-', width));
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal void Write(params string[] row)
        {
            if (csv != TextWriter.Null)
            {
                for (int i = 0; i < columns.Length; i++)
                {
                    if (i > 0) csv.Write(';');
                    csv.Write(row[i]);
                }
                csv.WriteLine();
            }

            if (txt != TextWriter.Null)
            {
                for (int i = 0; i < columns.Length; i++)
                {
                    if (i > 0) txt.Write(" | ");
                    string value = row[i];
                    int width = columns[i].Width;
                    int spaces = Math.Max(0, Math.Abs(width) - value.Length);
                    if (width > 0) Pad(spaces);
                    txt.Write(value);
                    if (width < 0) Pad(spaces);
                }
                txt.WriteLine(endBar ? " |" : "");
            }
        }

        private void Pad(int count) => txt.Write("                                                                ".AsSpan(0, count));

        public void Dispose()
        {
            try { csv.Dispose(); }
            finally { txt.Dispose(); }
        }
    }

    private static string F(double value, string format = "F2") => value.ToString(format, Invariant);
    private static string D(DateTime time) => time.ToString("yyyy.MM.dd", Invariant);
    private static string T(DateTime time) => time.ToString("HH:mm:ss", Invariant);
    private static string Stamp(DateTime time) => time.ToString("yyyy.MM.dd HH:mm:ss", Invariant);

    // Rapordaki ilk 53 sütun referans sırasındadır. Ek alanlar son bar özetinde de kullanılır.
    private (string Name, Func<int, string> Read)[] RunColumns()
    {
        static string Number(double value) => F(value, "0.##########");
        var l = Lists;
        return
        [
            ("BeforeStrategyPositions", i => l.BeforeStrategyPositionsList[i].ToString()),
            ("BeforeStrategyGrossUnrealizedProfitPoints", i => Number(l.BeforeStrategyGrossUnrealizedProfitPointsList[i])),
            ("BeforeStrategyGrossUnrealizedProfitContractPoints", i => Number(l.BeforeStrategyGrossUnrealizedProfitContractPointsList[i])),
            ("BeforeStrategyGrossUnrealizedProfitAmount", i => Number(l.BeforeStrategyGrossUnrealizedProfitAmountList[i])),
            ("BeforeStrategyGrossUnrealizedProfitPercent", i => Number(l.BeforeStrategyGrossUnrealizedProfitPercentList[i])),
            ("BeforeStrategyNetUnrealizedProfitPoints", i => Number(l.BeforeStrategyNetUnrealizedProfitPointsList[i])),
            ("BeforeStrategyNetUnrealizedProfitAmount", i => Number(l.BeforeStrategyNetUnrealizedProfitAmountList[i])),
            ("BeforeStrategyNetUnrealizedProfitPercent", i => Number(l.BeforeStrategyNetUnrealizedProfitPercentList[i])),
            ("BeforeStrategyGrossRealizedProfitPoints", i => Number(l.BeforeStrategyGrossRealizedProfitPointsList[i])),
            ("BeforeStrategyGrossRealizedProfitAmount", i => Number(l.BeforeStrategyGrossRealizedProfitAmountList[i])),
            ("BeforeStrategyGrossRealizedProfitPercent", i => Number(l.BeforeStrategyGrossRealizedProfitPercentList[i])),
            ("BeforeStrategyNetRealizedProfitPoints", i => Number(l.BeforeStrategyNetRealizedProfitPointsList[i])),
            ("BeforeStrategyNetRealizedProfitAmount", i => Number(l.BeforeStrategyNetRealizedProfitAmountList[i])),
            ("BeforeStrategyNetRealizedProfitPercent", i => Number(l.BeforeStrategyNetRealizedProfitPercentList[i])),
            ("BeforeStrategyTotalCommissionPoints", i => Number(l.BeforeStrategyTotalCommissionPointsList[i])),
            ("BeforeStrategyTotalCommissionPercent", i => Number(l.BeforeStrategyTotalCommissionPercentList[i])),
            ("BeforeStrategyGrossReturnPoints", i => Number(l.BeforeStrategyGrossReturnPointsList[i])),
            ("BeforeStrategyGrossReturnAmount", i => Number(l.BeforeStrategyGrossReturnAmountList[i])),
            ("BeforeStrategyGrossReturnAmountPercent", i => Number(l.BeforeStrategyGrossReturnAmountPercentList[i])),
            ("BeforeStrategyNetReturnPoints", i => Number(l.BeforeStrategyNetReturnPointsList[i])),
            ("BeforeStrategyNetReturnAmount", i => Number(l.BeforeStrategyNetReturnAmountList[i])),
            ("BeforeStrategyNetReturnAmountPercent", i => Number(l.BeforeStrategyNetReturnAmountPercentList[i])),
            ("BeforeStrategyTotalCommissionAmount", i => Number(l.BeforeStrategyTotalCommissionAmountList[i])),
            ("BeforeStrategyGrossBalanceAmount", i => Number(l.BeforeStrategyGrossBalanceAmountList[i])),
            ("BeforeStrategyNetBalanceAmount", i => Number(l.BeforeStrategyNetBalanceAmountList[i])),
            ("BeforeStrategyGrossEquityAmount", i => Number(l.BeforeStrategyGrossEquityAmountList[i])),
            ("BeforeStrategyNetEquityAmount", i => Number(l.BeforeStrategyNetEquityAmountList[i])),
            ("BeforeStrategyGrossBalancePercent", i => Number(l.BeforeStrategyGrossBalancePercentList[i])),
            ("BeforeStrategyNetBalancePercent", i => Number(l.BeforeStrategyNetBalancePercentList[i])),
            ("BeforeStrategyGrossEquityPercent", i => Number(l.BeforeStrategyGrossEquityPercentList[i])),
            ("BeforeStrategyNetEquityPercent", i => Number(l.BeforeStrategyNetEquityPercentList[i])),
            ("Positions", i => l.PositionsList[i].ToString()),
            ("Signals", i => l.SignalsList[i].ToString()),
            ("EffectiveCommand", i => l.EffectiveCommandList[i].ToString()),
            ("AppliedCommand", i => l.AppliedCommandList[i].ToString()),
            ("EntryBlockReason", i => l.EntryBlockReasonList[i].ToString()),
            ("SessionEnded", i => l.SessionEndedList[i].ToString()),
            ("StopLossLevel", i => l.StopLossLevelList[i] is double v ? Number(v) : ""),
            ("TakeProfitLevel", i => l.TakeProfitLevelList[i] is double v ? Number(v) : ""),
            ("TrailingStopLevel", i => l.TrailingStopLevelList[i] is double v ? Number(v) : ""),
            ("SteppedExitLevel", i => l.SteppedExitLevelList[i] is double v ? Number(v) : ""),
            ("GrossUnrealizedProfitContractPoints", i => Number(l.GrossUnrealizedProfitContractPointsList[i])),
            ("GrossUnrealizedProfitPoints", i => Number(l.GrossUnrealizedProfitPointsList[i])),
            ("GrossUnrealizedProfitAmount", i => Number(l.GrossUnrealizedProfitAmountList[i])),
            ("GrossUnrealizedProfitPercent", i => Number(l.GrossUnrealizedProfitPercentList[i])),
            ("NetUnrealizedProfitPoints", i => Number(l.NetUnrealizedProfitPointsList[i])),
            ("NetUnrealizedProfitAmount", i => Number(l.NetUnrealizedProfitAmountList[i])),
            ("NetUnrealizedProfitPercent", i => Number(l.NetUnrealizedProfitPercentList[i])),
            ("UnitCount", i => Number(l.UnitCountList[i])),
            ("ShareCount", i => Number(l.ShareCountList[i])),
            ("LotCount", i => Number(l.LotCountList[i])),
            ("CommissionPoints", i => Number(l.CommissionPointsList[i])),
            ("TotalCommissionPoints", i => Number(l.TotalCommissionPointsList[i])),
            ("CommissionAmount", i => Number(l.CommissionAmountList[i])),
            ("TotalCommissionAmount", i => Number(l.TotalCommissionAmountList[i])),
            ("CommissionPercent", i => Number(l.CommissionPercentList[i])),
            ("TotalCommissionPercent", i => Number(l.TotalCommissionPercentList[i])),
            ("GrossRealizedProfitPoints", i => Number(l.GrossRealizedProfitPointsList[i])),
            ("GrossRealizedProfitContractPoints", i => Number(l.GrossRealizedProfitContractPointsList[i])),
            ("GrossRealizedProfitAmount", i => Number(l.GrossRealizedProfitAmountList[i])),
            ("GrossRealizedProfitPercent", i => Number(l.GrossRealizedProfitPercentList[i])),
            ("NetRealizedProfitPoints", i => Number(l.NetRealizedProfitPointsList[i])),
            ("NetRealizedProfitAmount", i => Number(l.NetRealizedProfitAmountList[i])),
            ("NetRealizedProfitPercent", i => Number(l.NetRealizedProfitPercentList[i])),
            ("GrossBalancePercent", i => Number(l.GrossBalancePercentList[i])),
            ("NetBalancePercent", i => Number(l.NetBalancePercentList[i])),
            ("GrossEquityAmount", i => Number(l.GrossEquityAmountList[i])),
            ("NetEquityAmount", i => Number(l.NetEquityAmountList[i])),
            ("GrossEquityPercent", i => Number(l.GrossEquityPercentList[i])),
            ("NetEquityPercent", i => Number(l.NetEquityPercentList[i])),
            ("GrossBalanceAmount", i => Number(l.GrossBalanceAmountList[i])),
            ("GrossReturnPoints", i => Number(l.GrossReturnPointsList[i])),
            ("GrossReturnAmount", i => Number(l.GrossReturnAmountList[i])),
            ("GrossReturnAmountPercent", i => Number(l.GrossReturnAmountPercentList[i])),
            ("NetBalanceAmount", i => Number(l.NetBalanceAmountList[i])),
            ("NetReturnPoints", i => Number(l.NetReturnPointsList[i])),
            ("NetReturnAmount", i => Number(l.NetReturnAmountList[i])),
            ("NetReturnAmountPercent", i => Number(l.NetReturnAmountPercentList[i])),
            ("GrossDrawdownAmount", i => Number(l.GrossDrawdownAmountList[i])),
            ("GrossDrawdownPercent", i => Number(l.GrossDrawdownPercentList[i])),
            ("NormalizedGrossEquity", i => Number(l.NormalizedGrossEquityList[i])),
            ("TrailingStop", i => Number(l.TrailingStopList[i])),
            ("GrossBalancePoints", i => Number(l.GrossBalancePointsList[i])),
            ("NetBalancePoints", i => Number(l.NetBalancePointsList[i])),
            ("GrossReturnPointsPercent", i => Number(l.GrossReturnPointsPercentList[i])),
            ("NetReturnPointsPercent", i => Number(l.NetReturnPointsPercentList[i]))
        ];
    }

    private void SaveBars()
    {
        var extra = RunColumns();
        (string Header, int Width)[] columns =
        [
            ("BarNo", 7),
            ("Date", 10),
            ("Time", 8),
            ("Open", 10),
            ("High", 10),
            ("Low", 10),
            ("Close", 10),
            ("Volume", 10),
            ("Size", 10),
            ("Change", 10),
            ("Change%", 10),
            ("Yon", 3),
            ("Seviye", 10),
            ("Sinyal", 6),
            ("KarZararPuan", 12),
            ("KarZararPuanYuzde", 17),
            ("BakiyePuan", 12),
            ("GetiriPuan", 12),
            ("GetiriPuanYuzde", 15),
            ("BakiyePuanNet", 13),
            ("GetiriPuanNet", 13),
            ("GetiriPuanYuzdeNet", 18),
            ("KarZararFiyat", 13),
            ("KarZararFiyatYuzde", 18),
            ("BakiyeFiyat", 12),
            ("GetiriFiyat", 12),
            ("GetiriFiyatYuzde", 16),
            ("BakiyeFiyatNet", 14),
            ("GetiriFiyatNet", 14),
            ("GetiriFiyatYuzdeNet", 19),
            ("IslemSayisi", 11),
            ("AlisSayisi", 10),
            ("SatisSayisi", 11),
            ("FlatSayisi", 10),
            ("PassSayisi", 10),
            ("KontratSayisi", 13),
            ("VarlikAdedSayisi", 16),
            ("VarlikAdedSayisiMicro", 21),
            ("SonVarlikAdedSayisi", 19),
            ("SonVarlikAdedSayisiMicro", 24),
            ("KomisyonVarlikAdedSayisi", 24),
            ("KomisyonVarlikAdedSayisiMicro", 29),
            ("KomisyonIslemSayisi", 19),
            ("KomisyonFiyat", 13),
            ("IsTradeEnabled", 14),
            ("IsPozKapatEnabled", 17),
            ("KarAl", 10),
            ("ZararKes", 10),
            ("IzleyenStop", 11),
            ("KardaBarSayisi", 14),
            ("ZarardaBarSayisi", 16),
            ("EmirKomut", 9),
            ("EmirStatus", 10),
            .. extra.Select(c => (c.Name, c.Name.Length))
        ];
        using var full = new Table(this, "Lists", "BAR-BY-BAR TRADING DATA (ALL)", columns);
        using var minimal = new Table(this, "ListsMinimal", "BAR-BY-BAR TRADING DATA",
            ("BarNo", 7), ("Date", 10), ("Time", 8), ("Open", 10), ("High", 10), ("Low", 10),
            ("Close", 10), ("Volume", 10), ("Yon", 3), ("Seviye", 10), ("Sinyal", 6),
            ("KarZarar", 10), ("Bakiye", 12), ("Getiri", 12), ("Komisyon", 10), ("BakiyeNet", 12),
            ("GetiriNet", 12), ("IslemSayisi", 11), ("EmirKomut", 9), ("EmirStatus", 10),
            ("IsTradeEnabled", 14), ("IsPozKapatEnabled", 17));

        string price = PriceFormat;
        var l = Lists;
        var row = new string[columns.Length];
        int extraStart = columns.Length - extra.Length;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        long nextUpdate = 10000;
        int total = Last + 1;
        for (int i = 0; i <= Last && !RunStop.AtBoundary(i); i++)
        {
            var b = Data.Bars[i];
            row[0] = l.BarIndexList[i].ToString(Invariant);
            row[1] = D(b.DateTime);
            row[2] = T(b.DateTime);
            row[3] = F(b.Open, price);
            row[4] = F(b.High, price);
            row[5] = F(b.Low, price);
            row[6] = F(b.Close, price);
            row[7] = b.Volume.ToString(Invariant);
            row[11] = Direction(i);
            row[12] = F(Price(i), price);
            row[13] = F(l.SignalsList[i], "F1");
            row[22] = F(l.GrossUnrealizedProfitAmountList[i]);
            row[24] = F(l.GrossEquityAmountList[i]);
            row[25] = F(l.GrossReturnAmountList[i]);
            row[27] = F(l.NetEquityAmountList[i]);
            row[28] = F(l.NetReturnAmountList[i]);
            row[30] = l.TradeCountList[i].ToString();
            row[43] = F(l.TotalCommissionAmountList[i]);
            row[44] = l.IsTradeEnabledList[i] ? "1" : "0";
            row[45] = l.IsCloseEnabledList[i] ? "1" : "0";
            row[51] = ((int)l.OrderCommandList[i]).ToString();
            row[52] = ((int)l.OrderStatusList[i]).ToString();
            if (full.Active)
            {
                double points = l.GrossReturnPointsList[i], net = l.NetReturnPointsList[i];
                row[8] = b.Size.ToString(Invariant);
                row[9] = F(b.Diff, price);
                row[10] = F(b.ChangePct);
                row[14] = F(l.GrossUnrealizedProfitPointsList[i], price);
                row[15] = F(l.GrossUnrealizedProfitPercentList[i]);
                row[16] = F(l.GrossBalancePointsList[i]);
                row[17] = F(points, price);
                row[18] = F(l.GrossReturnPointsPercentList[i]);
                row[19] = F(l.NetBalancePointsList[i]);
                row[20] = F(net, price);
                row[21] = F(l.NetReturnPointsPercentList[i]);
                row[23] = F(l.GrossUnrealizedProfitPercentList[i]);
                row[26] = F(l.GrossReturnAmountPercentList[i]);
                row[29] = F(l.NetReturnAmountPercentList[i]);
                row[31] = l.BuyCountList[i].ToString();
                row[32] = l.SellCountList[i].ToString();
                row[33] = l.FlatCountList[i].ToString();
                row[34] = l.SkipCountList[i].ToString();
                row[35] = F(l.ContractCountList[i], "0.00########");
                row[36] = F(l.QuantityList[i], "0.00########");
                row[37] = F(l.MicroQuantityList[i], "F4");
                row[38] = F(l.LastQuantityList[i], "0.00########");
                row[39] = F(l.LastMicroQuantityList[i], "F4");
                row[40] = F(l.CommissionQuantityList[i], "0.00########");
                row[41] = F(l.CommissionMicroQuantityList[i], "F4");
                row[42] = l.CommissionTradeCountList[i].ToString();
                row[46] = F(l.TakeProfitList[i] ? 1 : 0);
                row[47] = F(l.StopLossList[i] ? 1 : 0);
                row[48] = F(l.TrailingStopList[i], price);
                row[49] = l.ProfitableBarCountList[i].ToString();
                row[50] = l.LosingBarCountList[i].ToString();
                for (int j = 0; j < extra.Length; j++)
                    row[extraStart + j] = extra[j].Read(i);
                full.Write(row);
            }
            if (minimal.Active)
                minimal.Write(row[0], row[1], row[2], row[3], row[4], row[5], row[6], row[7], row[11], row[12],
                    row[13], row[22], row[24], row[25], row[43], row[27], row[28], row[30], row[51], row[52], row[44], row[45]);

            int count = i + 1;
            if (count % 256 == 0 && count < total && timer.ElapsedMilliseconds >= nextUpdate)
            {
                logger.WriteLine($@"        {GrafikSembol} / {GrafikPeriyot} · Bar listeleri yazılıyor · %{100.0 * count / total:F1} · {count:N0} / {total:N0} bar · {timer.Elapsed:hh\:mm\:ss}");
                nextUpdate = timer.ElapsedMilliseconds + 10000;
            }
        }
    }

    private void SaveTrades()
    {
        using var perf = new Table(this, "Performans", "SINGLE TRADER PERFORMANS (version=v1)",
            ("No", 6),
            ("Yon", -3),
            ("KontratSayisi", 13),
            ("Açılış Barı", 11),
            ("Açılış Tarihi", -13),
            ("Açılış Saati", -12),
            ("Açılış Fiyatı", 13),
            ("Kapanış Barı", 12),
            ("Kapanış Tarihi", -14),
            ("Kapanış Saati", -13),
            ("Kapanış Fiyatı", 14),
            ("Ham Değişim %", 14),
            ("Yön Bazlı Değişim %", 19),
            ("Kar/Zarar", 10),
            ("Bakiye Puan", 12),
            ("Getiri Puan", 12),
            ("Getiri %", 10),
            ("Açık", 6));
        using var history = new Table(this, "TradeHistory", "CLOSED POSITIONS",
            ("TradeId", 8), ("Direction", 9), ("Transition", 11), ("EntrySignal", 12), ("ExitSignal", 12),
            ("ExitReason", 16), ("Unit", 9), ("UnitCount", 12), ("ContractMultiplier", 18), ("Quantity", 14),
            ("EntryBarIndex", 13), ("EntryTime", 19), ("EntryPrice", 16), ("ExitBarIndex", 12), ("ExitTime", 19),
            ("ExitPrice", 16), ("BarsInPosition", 14), ("Duration", 16),
            ("HighestPrice", 16), ("HighestPriceBarIndex", 20), ("HighestTime", 19),
            ("LowestPrice", 16), ("LowestPriceBarIndex", 19), ("LowestTime", 19),
            ("MfePercent", 14), ("MaePercent", 14), ("GrossProfitPoints", 17), ("NetProfitPoints", 16),
            ("GrossProfitPercent", 18), ("NetProfitPercent", 16), ("GrossProfit", 16), ("EntryCommission", 15),
            ("ExitCommission", 14), ("Commission", 14), ("NetProfit", 16));
        double total = 0;
        string price = PriceFormat;
        if (perf.Active)
        {
            int processed = 0;
            foreach (var r in Trader.Rows)
            {
                if (RunStop.AtBoundary(processed++)) break;
                var t = r.Trade;
                total += r.GrossProfit;
                perf.Write(t.TradeId.ToString(), t.Direction == PositionType.Long ? "A" : "S", F(t.Quantity),
                    t.EntryBarIndex.ToString(), D(t.EntryTime), T(t.EntryTime), F(t.EntryPrice, price),
                    r.ValuationBar.ToString(), D(r.ValuationTime), T(r.ValuationTime), F(r.Price, price),
                    F(r.RawChangePercent), F(r.DirectionalChangePercent), F(r.GrossProfit),
                    F(IlkBakiyeFiyat + total), F(total), F(Percent(total)), t.IsOpen ? "1" : "0");
            }
        }

        if (history.Active)
        {
            int processed = 0;
            foreach (var t in Trader.TradeHistory)
            {
                if (RunStop.AtBoundary(processed++)) break;
                if (!t.IsOpen)
                {
                    static string N(double value) => F(value, "0.##########");
                    history.Write(t.TradeId.ToString(), t.Direction.ToString(), t.Transition, t.EntrySignal.ToString(),
                        t.ExitSignal.ToString(), t.ExitReason, t.Unit.ToString(), N(t.UnitCount), N(t.ContractMultiplier),
                        N(t.Quantity), t.EntryBarIndex.ToString(), Stamp(t.EntryTime), F(t.EntryPrice, price),
                        t.ExitBarIndex.ToString(), Stamp(t.ExitTime), F(t.ExitPrice, price), t.BarsInPosition.ToString(),
                        (t.ExitTime - t.EntryTime).ToString("c"), F(t.HighestPrice, price), t.HighestPriceBarIndex.ToString(),
                        Stamp(Data.Bars[t.HighestPriceBarIndex].DateTime), F(t.LowestPrice, price),
                        t.LowestPriceBarIndex.ToString(), Stamp(Data.Bars[t.LowestPriceBarIndex].DateTime),
                        N(t.MfePercent), N(t.MaePercent), N(t.GrossProfitPoints), N(t.NetProfitPoints),
                        N(t.GrossProfitPercent), N(t.NetProfitPercent), N(t.GrossProfit), N(t.EntryCommission),
                        N(t.ExitCommission), N(t.Commission), N(t.NetProfit));
                }
            }
        }
    }

    private void SaveMetrics()
    {
        using var table = new Table(this, "Metrics", "PORTFOLIO AND TRADE METRICS",
            ("Scope", -10), ("Basis", -10), ("Metric", -28), ("Value", 25));

        foreach (var (key, value) in StatisticsMap)
        {
            string[] parts = key.Split('.');
            if (parts.Length == 3)
                table.Write(parts[0], parts[1], parts[2], value);
        }
    }

    private void AddMetrics()
    {
        StatisticsMap[SEPARATOR + "Metrics"] = "";
        void Add(string scope, string basis, string metric, object? value)
        {
            string formatted = value switch
            {
                null => "N/A",
                DateTime time => Stamp(time),
                TimeSpan duration => duration.ToString("c", Invariant),
                double number => F(number, "0.##########"),
                _ => Convert.ToString(value, Invariant) ?? "N/A"
            };
            StatisticsMap.Add($"{scope}.{basis}.{metric}", formatted);
        }

        var m = Trader.Metrics;
        Add("Portfolio", "Net", nameof(m.InitialCapital), m.InitialCapital);
        Add("Portfolio", "Net", nameof(m.FinalCapital), m.FinalCapital);
        Add("Portfolio", "Net", nameof(m.NetProfit), m.NetProfit);
        Add("Portfolio", "Net", nameof(m.TotalReturnPercent), m.TotalReturnPercent);
        Add("Portfolio", "Net", nameof(m.TotalCommission), m.TotalCommission);
        Add("Portfolio", "Net", nameof(m.TotalSlippage), m.TotalSlippage);
        Add("Portfolio", "Net", nameof(m.BuyAndHoldReturnPercent), m.BuyAndHoldReturnPercent);
        Add("Portfolio", "Net", nameof(m.MarketExposurePercent), m.MarketExposurePercent);
        Add("Portfolio", "Net", nameof(m.MaximumDrawdown), m.MaximumDrawdown);
        Add("Portfolio", "Net", nameof(m.MaximumDrawdownPercent), m.MaximumDrawdownPercent);
        Add("Portfolio", "Net", nameof(m.PeakTime), m.PeakTime);
        Add("Portfolio", "Net", nameof(m.TroughTime), m.TroughTime);
        Add("Portfolio", "Net", nameof(m.RecoveredAt), m.RecoveredAt);
        Add("Portfolio", "Net", nameof(m.RecoveryTime), m.RecoveryTime);
        Add("Portfolio", "Net", nameof(m.UnderwaterDuration), m.UnderwaterDuration);
        Add("Portfolio", "Net", nameof(m.UlcerIndex), m.UlcerIndex);
        Add("Portfolio", "Net", nameof(m.CagrPercent), m.CagrPercent);
        Add("Portfolio", "Net", nameof(m.SharpeRatio), m.SharpeRatio);
        Add("Portfolio", "Net", nameof(m.SortinoRatio), m.SortinoRatio);
        Add("Portfolio", "Net", nameof(m.CalmarRatio), m.CalmarRatio);
        Add("Portfolio", "Net", nameof(m.RecoveryFactor), m.RecoveryFactor);
        Add("Portfolio", "Net", nameof(m.Sqn), m.Sqn);

        void Summary(string scope, TradeSummary trades)
        {
            Add(scope, "Trade", nameof(trades.AverageTradeDuration), trades.AverageTradeDuration);
            Add(scope, "Trade", nameof(trades.MaximumTradeDuration), trades.MaximumTradeDuration);
            Add(scope, "Trade", nameof(trades.MaePercent), trades.MaePercent);
            Add(scope, "Trade", nameof(trades.MfePercent), trades.MfePercent);
            Add(scope, "Gross", "GrossProfit", trades.GrossProfit);
            Add(scope, "Gross", "GrossLoss", trades.GrossLoss);
            Results("Gross", trades.Gross);
            Results("Net", trades.Net);

            void Results(string basis, ProfitSummary results)
            {
                Add(scope, basis, nameof(results.TotalTrades), results.TotalTrades);
                Add(scope, basis, nameof(results.Winners), results.Winners);
                Add(scope, basis, nameof(results.Losers), results.Losers);
                Add(scope, basis, nameof(results.Breakeven), results.Breakeven);
                Add(scope, basis, nameof(results.Total), results.Total);
                Add(scope, basis, nameof(results.WinningProfit), results.WinningProfit);
                Add(scope, basis, nameof(results.LosingLoss), results.LosingLoss);
                Add(scope, basis, nameof(results.BestTrade), results.BestTrade);
                Add(scope, basis, nameof(results.WorstTrade), results.WorstTrade);
                Add(scope, basis, nameof(results.MaximumWinningStreak), results.MaximumWinningStreak);
                Add(scope, basis, nameof(results.MaximumLosingStreak), results.MaximumLosingStreak);
                Add(scope, basis, nameof(results.WinRate), results.WinRate);
                Add(scope, basis, nameof(results.AverageWin), results.AverageWin);
                Add(scope, basis, nameof(results.AverageLoss), results.AverageLoss);
                Add(scope, basis, nameof(results.ProfitFactor), results.ProfitFactor);
                Add(scope, basis, nameof(results.PayoffRatio), results.PayoffRatio);
                Add(scope, basis, nameof(results.Expectancy), results.Expectancy);
                Add(scope, basis, nameof(results.Sqn), results.Sqn);
            }
        }

        Summary("All", Trader.Statistics.All);
        Summary("Long", Trader.Statistics.Long);
        Summary("Short", Trader.Statistics.Short);
    }
}
