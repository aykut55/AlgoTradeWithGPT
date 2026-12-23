using System.Globalization;
using System.Text;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

internal sealed partial class SingleTraderReport
{
    private void SaveToTxt(string filePath)
    {

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("================================================================================");
        sb.AppendLine($"                    SINGLE TRADER STATISTICS REPORT - ({SistemName}-{GrafikSembol}-{GrafikPeriyot})");
        sb.AppendLine($"                    Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine("================================================================================");
        sb.AppendLine();

        foreach (var kvp in StatisticsMap)
        {
            if (kvp.Key.StartsWith(SEPARATOR))
                sb.AppendLine();
            else
                sb.AppendLine($"{kvp.Key.PadRight(40)} : {kvp.Value}");
        }

        AppendPeriodicReturnsTables(sb);

        sb.AppendLine("================================================================================");
        WriteAllTextShared(filePath, sb.ToString());
    }

    private void AppendPeriodicReturnsTables(StringBuilder sb)
    {
        int n = Math.Max(1, Math.Min(DonemselGetiriTabloUzunlugu,
                                      DonemselGetiriMaxDonem));
        var tables = new (string Title, string Prefix)[]
        {
            ("DONEMSEL GETIRI - NET (TL, komisyon sonrasi)", "GetiriFiyatNet"),
            ("DONEMSEL GETIRI - BRUT (TL)",                  "GetiriFiyat"),
            ("DONEMSEL GETIRI - PUAN",                       "GetiriPuan"),
        };
        var periods = new[] { "Saat", "Gun", "Hafta", "Ay" };
        const int labelWidth = 8;
        const int colWidth = 14;

        string SecilenBar() =>
            StatisticsMap.TryGetValue("SecilenBarTarihSaati", out var v) ? (v ?? "") : "...";

        sb.AppendLine();
        sb.AppendLine($"Referans bar: {SecilenBar()}  (Bu = referans barin donemi, 1-{n} = onceki donemler)");
        foreach (var (title, prefix) in tables)
        {
            sb.AppendLine();
            sb.AppendLine(title);
            var header = new StringBuilder("".PadRight(labelWidth));
            header.Append("Bu".PadLeft(colWidth));
            for (int k = 1; k <= n; k++)
                header.Append(k.ToString().PadLeft(colWidth));
            sb.AppendLine(header.ToString());
            sb.AppendLine(new string('-', labelWidth + (n + 1) * colWidth));
            foreach (var period in periods)
            {
                string key = prefix + period;
                DonemselGetiriler.TryGetValue(key, out var values);
                int bulunan = DonemselGetiriDonemSayisi.TryGetValue(key, out var c) ? c : 0;
                var row = new StringBuilder(period.PadRight(labelWidth));
                for (int k = 0; k <= n; k++)
                {
                    string cell = values != null && k < bulunan
                        ? values[k].ToString("F2", System.Globalization.CultureInfo.InvariantCulture)
                        : "-";
                    row.Append(cell.PadLeft(colWidth));
                }
                sb.AppendLine(row.ToString());
            }
        }
        sb.AppendLine();
    }

    private void SaveToCsv(string filePath)
    {

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Key;Value");

        foreach (var kvp in StatisticsMap)
        {
            if (!kvp.Key.StartsWith(SEPARATOR))
                sb.AppendLine($"{kvp.Key};{kvp.Value}");
        }

        WriteAllTextShared(filePath, sb.ToString());
    }

    private void SaveToTxtMinimal(string filePath)
    {

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"TRADING STATISTICS REPORT (MINIMAL) - {SistemName} ({GrafikSembol}, {GrafikPeriyot})");
        sb.AppendLine($"Generated: {DateTime.Now:yyyy.MM.dd HH:mm:ss}");
        sb.AppendLine("================================================================================");
        sb.AppendLine($"{"Property Name".PadRight(40)} : Value");
        sb.AppendLine("--------------------------------------------------------------------------------");

        foreach (var kvp in StatisticsMapMinimal)
        {
            if (kvp.Key.StartsWith(SEPARATOR))
                sb.AppendLine();
            else
                sb.AppendLine($"{kvp.Key.PadRight(40)} : {kvp.Value}");
        }

        sb.AppendLine("================================================================================");
        WriteAllTextShared(filePath, sb.ToString());
    }

    private void SaveToCsvMinimal(string filePath)
    {

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Key;Value");

        foreach (var kvp in StatisticsMapMinimal)
        {
            if (!kvp.Key.StartsWith(SEPARATOR))
                sb.AppendLine($"{kvp.Key};{kvp.Value}");
        }

        WriteAllTextShared(filePath, sb.ToString());
    }

    private void SaveToTxtFormatted(string filePath)
    {

        WriteAllTextShared(filePath, BuildDetailedReport());
    }

    private void SaveToTxtGrid(string filePath)
    {

        WriteAllTextShared(filePath, BuildGridReport());
    }

    private void SaveToTxtMinimalGrid(string filePath)
    {

        WriteAllTextShared(filePath, BuildMinimalGridReport());
    }

    private void SaveToTxtMinimalFormatted(string filePath)
    {

        var sb = new StringBuilder();
        sb.AppendLine("================================================================================");
        sb.AppendLine("                  SINGLE TRADER RUN RESULTS - MINIMAL REPORT");
        sb.AppendLine($"                    Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine("================================================================================");
        sb.AppendLine();

        foreach (var kvp in StatisticsMapMinimal)
        {
            if (kvp.Key.StartsWith(SEPARATOR))
            {
                sb.AppendLine();
                continue;
            }

            sb.AppendLine($"{kvp.Key.PadRight(40)} : {kvp.Value}");
        }

        sb.AppendLine();
        sb.AppendLine("================================================================================");
        sb.AppendLine("                              END OF REPORT");
        sb.AppendLine("================================================================================");
        WriteAllTextShared(filePath, sb.ToString());
    }
    private static void WriteAllTextShared(string filePath, string content)
    {
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
        using var writer = new StreamWriter(fs, Encoding.UTF8, 65536);
        writer.Write(content);
    }

    private static StreamWriter CreateSharedWriter(string filePath)
    {
        var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
        return new StreamWriter(fs, Encoding.UTF8, 65536);
    }

    private string BuildDetailedReport()
    {
        string GetValue(string key)
        {
            if (StatisticsMap.TryGetValue(key, out var value))
                return value?.ToString() ?? "...";
            return "...";
        }

        const int reportBoxWidth = 78;
        static string CenterText(string text, int width)
        {
            if (text.Length >= width)
                return text[..width];

            var leftPadding = (width - text.Length) / 2;
            return new string(' ', leftPadding) + text.PadRight(width - leftPadding);
        }

        void AddSection(StringBuilder sb, string title, params (string Label, string Key)[] rows)
        {
            var boxWidth = reportBoxWidth;
            const int labelWidth = 30;
            var valueWidth = boxWidth - labelWidth - 6;

            var headerDashCount = Math.Max(0, boxWidth - title.Length - 3);
            sb.AppendLine($"┌─ {title} {new string('─', headerDashCount)}┐");
            foreach (var row in rows)
            {
                var value = GetValue(row.Key);
                if (value.Length > valueWidth)
                    value = value[..valueWidth];

                sb.AppendLine($"│ {row.Label.PadRight(labelWidth)} : {value.PadRight(valueWidth)} │");
            }
            sb.AppendLine($"└{new string('─', boxWidth)}┘");
            sb.AppendLine();
        }

        var sb = new StringBuilder();
        sb.AppendLine($"┌{new string('─', reportBoxWidth)}┐");
        sb.AppendLine($"│{CenterText("SINGLE TRADER RUN RESULTS - DETAILED REPORT", reportBoxWidth)}│");
        sb.AppendLine($"│{CenterText($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}", reportBoxWidth)}│");
        sb.AppendLine($"└{new string('─', reportBoxWidth)}┘");
        sb.AppendLine();

        AddSection(sb, "TRADER & SYSTEM INFORMATION",
            ("Trader ID", "TraderId"),
            ("Trader Name", "TraderName"),
            ("Symbol Name", "SymbolName"),
            ("Symbol Period", "SymbolPeriod"),
            ("System ID", "SystemId"),
            ("System Name", "SystemName"),
            ("Strategy ID", "StrategyId"),
            ("Strategy Name", "StrategyName")
        );

        AddSection(sb, "EXECUTION INFORMATION",
            ("Last Execution ID", "LastExecutionId"),
            ("Last Execution Time", "LastExecutionTime"),
            ("Execution Start", "LastExecutionTimeStart"),
            ("Execution Stop", "LastExecutionTimeStop"),
            ("Execution Time (ms)", "LastExecutionTimeInMSec"),
            ("Last Reset Time", "LastResetTime"),
            ("Statistics Calc Time", "LastStatisticsCalculationTime")
        );

        AddSection(sb, "BAR INFORMATION",
            ("Total Bars", "ToplamBarSayisi"),
            ("Selected Bar Number", "SecilenBarNumarasi"),
            ("Selected Bar DateTime", "SecilenBarTarihSaati"),
            ("Selected Bar Date", "SecilenBarTarihi"),
            ("Selected Bar Time", "SecilenBarSaati"),
            ("First Bar DateTime", "IlkBarTarihSaati"),
            ("First Bar Date", "IlkBarTarihi"),
            ("First Bar Time", "IlkBarSaati"),
            ("Last Bar DateTime", "SonBarTarihSaati"),
            ("Last Bar Date", "SonBarTarihi"),
            ("Last Bar Time", "SonBarSaati"),
            ("First Bar Index", "IlkBarIndex"),
            ("Last Bar Index", "SonBarIndex"),
            ("Last Bar Open", "SonBarAcilisFiyati"),
            ("Last Bar High", "SonBarYuksekFiyati"),
            ("Last Bar Low", "SonBarDusukFiyati"),
            ("Last Bar Close", "SonBarKapanisFiyati")
        );

        AddSection(sb, "TIME STATISTICS",
            ("Total Months", "ToplamGecenSureAy"),
            ("Total Days", "ToplamGecenSureGun"),
            ("Total Hours", "ToplamGecenSureSaat"),
            ("Total Minutes", "ToplamGecenSureDakika"),
            ("Avg Monthly Trades", "OrtAylikIslemSayisi"),
            ("Avg Weekly Trades", "OrtHaftalikIslemSayisi"),
            ("Avg Daily Trades", "OrtGunlukIslemSayisi"),
            ("Avg Hourly Trades", "OrtSaatlikIslemSayisi"),
            ("Trading Days", "ToplamIslemGunuSayisi"),
            ("Days With Entry", "IslemYapilanGunSayisi"),
            ("Days Without Entry", "IslemsizGunSayisi"),
            ("Longest No-Entry Streak (Days)", "EnUzunIslemsizGunSerisi"),
            ("Longest No-Entry Streak Start", "EnUzunIslemsizGunSerisiBaslangic"),
            ("Days With Entry %", "IslemYapilanGunOrani"),
            ("Entries", "GirisSayisi"),
            ("Avg Entries per Trading Day", "OrtIslemGunuBasinaGiris")
        );

        AddSection(sb, "BALANCE & RETURNS",
            ("Initial Balance (Price)", "IlkBakiyeFiyat"),
            ("Initial Balance (Points)", "IlkBakiyePuan"),
            ("Final Balance (Price)", "BakiyeFiyat"),
            ("Final Balance (Points)", "BakiyePuan"),
            ("Gross Return (Price)", "GetiriFiyat"),
            ("Gross Return (Points)", "GetiriPuan"),
            ("Gross Return % (Price)", "GetiriFiyatYuzde"),
            ("Gross Return % (Points)", "GetiriPuanYuzde"),
            ("Commission", "KomisyonFiyat"),
            ("Net Balance (Price)", "BakiyeFiyatNet"),
            ("Net Balance (Points)", "BakiyePuanNet"),
            ("Net Return (Price)", "GetiriFiyatNet"),
            ("Net Return (Points)", "GetiriPuanNet"),
            ("Net Return % (Price)", "GetiriFiyatYuzdeNet"),
            ("Net Return % (Points)", "GetiriPuanYuzdeNet"),
            ("Return Kz", "GetiriKz"),
            ("Return Kz Net", "GetiriKzNet"),
            ("Return Kz System", "GetiriKzSistem"),
            ("Return Kz System %", "GetiriKzSistemYuzde"),
            ("Return Kz Net System", "GetiriKzNetSistem"),
            ("Return Kz Net System %", "GetiriKzNetSistemYuzde")
        );

        AddSection(sb, "BALANCE MIN/MAX",
            ("Min Balance (Price)", "MinBakiyeFiyat"),
            ("Max Balance (Price)", "MaxBakiyeFiyat"),
            ("Min Balance (Points)", "MinBakiyePuan"),
            ("Max Balance (Points)", "MaxBakiyePuan"),
            ("Min Balance %", "MinBakiyeFiyatYuzde"),
            ("Max Balance %", "MaxBakiyeFiyatYuzde"),
            ("Min Balance Index", "MinBakiyeFiyatIndex"),
            ("Max Balance Index", "MaxBakiyeFiyatIndex"),
            ("Min Balance Net", "MinBakiyeFiyatNet"),
            ("Max Balance Net", "MaxBakiyeFiyatNet"),
            ("Min Balance Net Index", "MinBakiyeFiyatNetIndex"),
            ("Max Balance Net Index", "MaxBakiyeFiyatNetIndex"),
            ("Min Balance Net %", "MinBakiyeFiyatNetYuzde"),
            ("Max Balance Net %", "MaxBakiyeFiyatNetYuzde")
        );

        AddSection(sb, "TRADE COUNTS",
            ("Total Trades", "IslemSayisi"),
            ("Buy Trades", "AlisSayisi"),
            ("Sell Trades", "SatisSayisi"),
            ("Flat Count", "FlatSayisi"),
            ("Pass Count", "PassSayisi"),
            ("Take Profit Count", "KarAlSayisi"),
            ("Stop Loss Count", "ZararKesSayisi"),
            ("Winning Trades", "KazandiranIslemSayisi"),
            ("Losing Trades", "KaybettirenIslemSayisi"),
            ("Neutral Trades", "NotrIslemSayisi"),
            ("Winning Buys", "KazandiranAlisSayisi"),
            ("Losing Buys", "KaybettirenAlisSayisi"),
            ("Neutral Buys", "NotrAlisSayisi"),
            ("Winning Sells", "KazandiranSatisSayisi"),
            ("Losing Sells", "KaybettirenSatisSayisi"),
            ("Neutral Sells", "NotrSatisSayisi")
        );

        AddSection(sb, "COMMAND COUNTS",
            ("Buy Commands", "AlKomutSayisi"),
            ("Sell Commands", "SatKomutSayisi"),
            ("Pass Commands", "PasGecKomutSayisi"),
            ("Take Profit Commands", "KarAlKomutSayisi"),
            ("Stop Loss Commands", "ZararKesKomutSayisi"),
            ("Flat Commands", "FlatOlKomutSayisi")
        );

        AddSection(sb, "COMMISSION DETAILS",
            ("Commission Trades", "KomisyonIslemSayisi"),
            ("Commission Asset Count", "KomisyonVarlikAdedSayisi"),
            ("Commission Micro", "KomisyonVarlikAdedSayisiMicro"),
            ("Commission Multiplier", "KomisyonCarpan"),
            ("Total Commission", "KomisyonFiyat"),
            ("Commission %", "KomisyonFiyatYuzde"),
            ("Include Commission", "KomisyonuDahilEt"),
            ("Commission / Gross Profit %", "KomisyonBrutKarPayiYuzde")
        );

        AddSection(sb, "PROFIT & LOSS",
            ("P&L (Price)", "KarZararFiyat"),
            ("P&L % (Price)", "KarZararFiyatYuzde"),
            ("P&L (Points)", "KarZararPuan"),
            ("Total Profit (Price)", "ToplamKarFiyat"),
            ("Total Loss (Price)", "ToplamZararFiyat"),
            ("Net Profit (Price)", "NetKarFiyat"),
            ("Total Profit (Points)", "ToplamKarPuan"),
            ("Total Loss (Points)", "ToplamZararPuan"),
            ("Net Profit (Points)", "NetKarPuan"),
            ("Max Profit (Price)", "MaxKarFiyat"),
            ("Max Loss (Price)", "MaxZararFiyat"),
            ("Max Profit (Points)", "MaxKarPuan"),
            ("Max Loss (Points)", "MaxZararPuan"),
            ("Bars in Profit", "KardaBarSayisi"),
            ("Bars in Loss", "ZarardaBarSayisi"),
            ("Win Rate", "KarliIslemOrani")
        );

        AddSection(sb, "RISK METRICS",
            ("Max Drawdown", "GetiriMaxDD"),
            ("Max Drawdown Date", "GetiriMaxDDTarih"),
            ("Max Drawdown (Net)", "GetiriMaxDDNet"),
            ("Max Drawdown (Net) Date", "GetiriMaxDDNetTarih"),
            ("Max Loss", "GetiriMaxKayip"),
            ("Profit Factor", "ProfitFactor"),
            ("Profit Factor (Net)", "ProfitFactorNet"),
            ("Profit Factor (System)", "ProfitFactorSistem"),
            ("Avg In-Trade Max Loss (Points)", "IslemIciMaxZararPuanOrt"),
            ("P95 In-Trade Max Loss (Points)", "IslemIciMaxZararPuanP95"),
            ("Worst In-Trade Loss (Points)", "IslemIciMaxZararPuanEnKotu"),
            ("Avg In-Trade Max Loss %", "IslemIciMaxZararYuzdeOrt"),
            ("P95 In-Trade Max Loss %", "IslemIciMaxZararYuzdeP95"),
            ("Worst In-Trade Loss %", "IslemIciMaxZararYuzdeEnKotu"),
            ("Trades With In-Trade Loss > 1%", "IslemIciZararYuzde1AsanSayisi"),
            ("Trades With In-Trade Loss > 2%", "IslemIciZararYuzde2AsanSayisi"),
            ("Worst Day (Net)", "EnKotuGunNet"),
            ("Worst Day (Net) Date", "EnKotuGunNetTarih"),
            ("Worst Day (Gross)", "EnKotuGunBrut"),
            ("Worst Day (Gross) Date", "EnKotuGunBrutTarih"),
            ("Avg per Trading Day (Net)", "IslemGunuBasinaNetGetiri"),
            ("Avg per Trading Day (Gross)", "IslemGunuBasinaBrutGetiri"),
            ("Profitable Days % (Net)", "KarliGunOraniNet"),
            ("Profitable Days % (Gross)", "KarliGunOraniBrut"),
            ("Longest DD Net (Days)", "EnUzunDDSuresiGunNet"),
            ("Longest DD Net (Trd Days)", "EnUzunDDSuresiIslemGunuNet"),
            ("Longest DD Net Start", "EnUzunDDBaslangicNet"),
            ("Longest DD Net End", "EnUzunDDBitisNet"),
            ("Longest DD Gross (Days)", "EnUzunDDSuresiGunBrut"),
            ("Longest DD Gross (Trd Days)", "EnUzunDDSuresiIslemGunuBrut"),
            ("Longest DD Gross Start", "EnUzunDDBaslangicBrut"),
            ("Longest DD Gross End", "EnUzunDDBitisBrut")
        );

        AddSection(sb, "SCORE",
            ("Score (Net Return / MaxDD)", "ScoreFiyatNet"),
            ("Score (Gross Return / MaxDD)", "ScoreFiyat"),
            ("Score (Score Return / MaxDD)", "ScorePuan")
        );

        AddSection(sb, "SIGNALS & EXECUTION STATUS",
            ("Signal", "Sinyal"),
            ("Last Direction", "SonYon"),
            ("Previous Direction", "PrevYon"),
            ("Last Price", "SonFiyat"),
            ("Last Buy Price", "SonAFiyat"),
            ("Last Sell Price", "SonSFiyat"),
            ("Last Flat Price", "SonFFiyat"),
            ("Last Pass Price", "SonPFiyat"),
            ("Previous Price", "PrevFiyat"),
            ("Last Bar Number", "SonBarNo"),
            ("Last Buy Bar Number", "SonABarNo"),
            ("Last Sell Bar Number", "SonSBarNo"),
            ("Order Command", "EmirKomut"),
            ("Order Status", "EmirStatus")
        );

        AddSection(sb, "ASSET & POSITION INFO",
            ("Share Count", "HisseSayisi"),
            ("Contract Count", "KontratSayisi"),
            ("Asset Multiplier", "VarlikAdedCarpani"),
            ("Asset Count", "VarlikAdedSayisi"),
            ("Asset Count (Micro)", "VarlikAdedSayisiMicro"),
            ("Slippage Amount", "KaymaMiktari"),
            ("Include Slippage", "KaymayiDahilEt"),
            ("Micro Lot Size Enabled", "MicroLotSizeEnabled"),
            ("Pyramiding Enabled", "PyramidingEnabled"),
            ("Max Position Size Enabled", "MaxPositionSizeEnabled"),
            ("Max Position Size", "MaxPositionSize"),
            ("Max Position Size (Micro)", "MaxPositionSizeMicro")
        );

        AddSection(sb, "PERIODIC RETURNS (PRICE)",
            ("This Month", "GetiriFiyatBuAy"),
            ("Last Month", "GetiriFiyatAy1"),
            ("This Week", "GetiriFiyatBuHafta"),
            ("Last Week", "GetiriFiyatHafta1"),
            ("Today", "GetiriFiyatBuGun"),
            ("Yesterday", "GetiriFiyatGun1"),
            ("This Hour", "GetiriFiyatBuSaat"),
            ("Last Hour", "GetiriFiyatSaat1")
        );

        AddSection(sb, "PERIODIC RETURNS (POINTS)",
            ("This Month (Pts)", "GetiriPuanBuAy"),
            ("Last Month (Pts)", "GetiriPuanAy1"),
            ("This Week (Pts)", "GetiriPuanBuHafta"),
            ("Last Week (Pts)", "GetiriPuanHafta1"),
            ("Today (Pts)", "GetiriPuanBuGun"),
            ("Yesterday (Pts)", "GetiriPuanGun1"),
            ("This Hour (Pts)", "GetiriPuanBuSaat"),
            ("Last Hour (Pts)", "GetiriPuanSaat1")
        );

        sb.AppendLine($"┌{new string('─', reportBoxWidth)}┐");
        sb.AppendLine($"│{CenterText("END OF REPORT", reportBoxWidth)}│");
        sb.AppendLine($"└{new string('─', reportBoxWidth)}┘");
        return sb.ToString();
    }

    private static readonly (string Title, (string Label, string Key)[] Rows)[] GridReportSections =
    {
        ("TRADER & SYSTEM INFORMATION", new (string Label, string Key)[]
        {
            ("Trader ID", "TraderId"),
            ("Trader Name", "TraderName"),
            ("Symbol Name", "SymbolName"),
            ("Symbol Period", "SymbolPeriod"),
            ("System ID", "SystemId"),
            ("System Name", "SystemName"),
            ("Strategy ID", "StrategyId"),
            ("Strategy Name", "StrategyName")
        }),
        ("EXECUTION INFORMATION", new (string Label, string Key)[]
        {
            ("Last Execution ID", "LastExecutionId"),
            ("Last Execution Time", "LastExecutionTime"),
            ("Execution Start", "LastExecutionTimeStart"),
            ("Execution Stop", "LastExecutionTimeStop"),
            ("Execution Time (ms)", "LastExecutionTimeInMSec"),
            ("Last Reset Time", "LastResetTime"),
            ("Statistics Calc Time", "LastStatisticsCalculationTime")
        }),
        ("BAR INFORMATION", new (string Label, string Key)[]
        {
            ("Total Bars", "ToplamBarSayisi"),
            ("Selected Bar Number", "SecilenBarNumarasi"),
            ("Selected Bar DateTime", "SecilenBarTarihSaati"),
            ("Selected Bar Date", "SecilenBarTarihi"),
            ("Selected Bar Time", "SecilenBarSaati"),
            ("First Bar DateTime", "IlkBarTarihSaati"),
            ("First Bar Date", "IlkBarTarihi"),
            ("First Bar Time", "IlkBarSaati"),
            ("Last Bar DateTime", "SonBarTarihSaati"),
            ("Last Bar Date", "SonBarTarihi"),
            ("Last Bar Time", "SonBarSaati"),
            ("First Bar Index", "IlkBarIndex"),
            ("Last Bar Index", "SonBarIndex"),
            ("Last Bar Open", "SonBarAcilisFiyati"),
            ("Last Bar High", "SonBarYuksekFiyati"),
            ("Last Bar Low", "SonBarDusukFiyati"),
            ("Last Bar Close", "SonBarKapanisFiyati")
        }),
        ("TIME STATISTICS", new (string Label, string Key)[]
        {
            ("Total Months", "ToplamGecenSureAy"),
            ("Total Days", "ToplamGecenSureGun"),
            ("Total Hours", "ToplamGecenSureSaat"),
            ("Total Minutes", "ToplamGecenSureDakika"),
            ("Avg Monthly Trades", "OrtAylikIslemSayisi"),
            ("Avg Weekly Trades", "OrtHaftalikIslemSayisi"),
            ("Avg Daily Trades", "OrtGunlukIslemSayisi"),
            ("Avg Hourly Trades", "OrtSaatlikIslemSayisi"),
            ("Trading Days", "ToplamIslemGunuSayisi"),
            ("Days With Entry", "IslemYapilanGunSayisi"),
            ("Days Without Entry", "IslemsizGunSayisi"),
            ("Longest No-Entry Streak (Days)", "EnUzunIslemsizGunSerisi"),
            ("Longest No-Entry Streak Start", "EnUzunIslemsizGunSerisiBaslangic"),
            ("Days With Entry %", "IslemYapilanGunOrani"),
            ("Entries", "GirisSayisi"),
            ("Avg Entries per Trading Day", "OrtIslemGunuBasinaGiris")
        }),
        ("BALANCE & RETURNS", new (string Label, string Key)[]
        {
            ("Initial Balance (Price)", "IlkBakiyeFiyat"),
            ("Initial Balance (Points)", "IlkBakiyePuan"),
            ("Final Balance (Price)", "BakiyeFiyat"),
            ("Final Balance (Points)", "BakiyePuan"),
            ("Gross Return (Price)", "GetiriFiyat"),
            ("Gross Return (Points)", "GetiriPuan"),
            ("Gross Return % (Price)", "GetiriFiyatYuzde"),
            ("Gross Return % (Points)", "GetiriPuanYuzde"),
            ("Commission", "KomisyonFiyat"),
            ("Net Balance (Price)", "BakiyeFiyatNet"),
            ("Net Balance (Points)", "BakiyePuanNet"),
            ("Net Return (Price)", "GetiriFiyatNet"),
            ("Net Return (Points)", "GetiriPuanNet"),
            ("Net Return % (Price)", "GetiriFiyatYuzdeNet"),
            ("Net Return % (Points)", "GetiriPuanYuzdeNet"),
            ("Return Kz", "GetiriKz"),
            ("Return Kz Net", "GetiriKzNet"),
            ("Return Kz System", "GetiriKzSistem"),
            ("Return Kz System %", "GetiriKzSistemYuzde"),
            ("Return Kz Net System", "GetiriKzNetSistem"),
            ("Return Kz Net System %", "GetiriKzNetSistemYuzde")
        }),
        ("BALANCE MIN/MAX", new (string Label, string Key)[]
        {
            ("Min Balance (Price)", "MinBakiyeFiyat"),
            ("Max Balance (Price)", "MaxBakiyeFiyat"),
            ("Min Balance (Points)", "MinBakiyePuan"),
            ("Max Balance (Points)", "MaxBakiyePuan"),
            ("Min Balance %", "MinBakiyeFiyatYuzde"),
            ("Max Balance %", "MaxBakiyeFiyatYuzde"),
            ("Min Balance Index", "MinBakiyeFiyatIndex"),
            ("Max Balance Index", "MaxBakiyeFiyatIndex"),
            ("Min Balance Net", "MinBakiyeFiyatNet"),
            ("Max Balance Net", "MaxBakiyeFiyatNet"),
            ("Min Balance Net Index", "MinBakiyeFiyatNetIndex"),
            ("Max Balance Net Index", "MaxBakiyeFiyatNetIndex"),
            ("Min Balance Net %", "MinBakiyeFiyatNetYuzde"),
            ("Max Balance Net %", "MaxBakiyeFiyatNetYuzde")
        }),
        ("TRADE COUNTS", new (string Label, string Key)[]
        {
            ("Total Trades", "IslemSayisi"),
            ("Buy Trades", "AlisSayisi"),
            ("Sell Trades", "SatisSayisi"),
            ("Flat Count", "FlatSayisi"),
            ("Pass Count", "PassSayisi"),
            ("Take Profit Count", "KarAlSayisi"),
            ("Stop Loss Count", "ZararKesSayisi"),
            ("Winning Trades", "KazandiranIslemSayisi"),
            ("Losing Trades", "KaybettirenIslemSayisi"),
            ("Neutral Trades", "NotrIslemSayisi"),
            ("Winning Buys", "KazandiranAlisSayisi"),
            ("Losing Buys", "KaybettirenAlisSayisi"),
            ("Neutral Buys", "NotrAlisSayisi"),
            ("Winning Sells", "KazandiranSatisSayisi"),
            ("Losing Sells", "KaybettirenSatisSayisi"),
            ("Neutral Sells", "NotrSatisSayisi")
        }),
        ("COMMAND COUNTS", new (string Label, string Key)[]
        {
            ("Buy Commands", "AlKomutSayisi"),
            ("Sell Commands", "SatKomutSayisi"),
            ("Pass Commands", "PasGecKomutSayisi"),
            ("Take Profit Commands", "KarAlKomutSayisi"),
            ("Stop Loss Commands", "ZararKesKomutSayisi"),
            ("Flat Commands", "FlatOlKomutSayisi")
        }),
        ("COMMISSION DETAILS", new (string Label, string Key)[]
        {
            ("Commission Trades", "KomisyonIslemSayisi"),
            ("Commission Asset Count", "KomisyonVarlikAdedSayisi"),
            ("Commission Micro", "KomisyonVarlikAdedSayisiMicro"),
            ("Commission Multiplier", "KomisyonCarpan"),
            ("Total Commission", "KomisyonFiyat"),
            ("Commission %", "KomisyonFiyatYuzde"),
            ("Include Commission", "KomisyonuDahilEt"),
            ("Commission / Gross Profit %", "KomisyonBrutKarPayiYuzde")
        }),
        ("PROFIT & LOSS", new (string Label, string Key)[]
        {
            ("P&L (Price)", "KarZararFiyat"),
            ("P&L % (Price)", "KarZararFiyatYuzde"),
            ("P&L (Points)", "KarZararPuan"),
            ("Total Profit (Price)", "ToplamKarFiyat"),
            ("Total Loss (Price)", "ToplamZararFiyat"),
            ("Net Profit (Price)", "NetKarFiyat"),
            ("Total Profit (Points)", "ToplamKarPuan"),
            ("Total Loss (Points)", "ToplamZararPuan"),
            ("Net Profit (Points)", "NetKarPuan"),
            ("Max Profit (Price)", "MaxKarFiyat"),
            ("Max Loss (Price)", "MaxZararFiyat"),
            ("Max Profit (Points)", "MaxKarPuan"),
            ("Max Loss (Points)", "MaxZararPuan"),
            ("Bars in Profit", "KardaBarSayisi"),
            ("Bars in Loss", "ZarardaBarSayisi"),
            ("Win Rate", "KarliIslemOrani")
        }),
        ("RISK METRICS", new (string Label, string Key)[]
        {
            ("Max Drawdown", "GetiriMaxDD"),
            ("Max Drawdown Date", "GetiriMaxDDTarih"),
            ("Max Drawdown (Net)", "GetiriMaxDDNet"),
            ("Max Drawdown (Net) Date", "GetiriMaxDDNetTarih"),
            ("Max Loss", "GetiriMaxKayip"),
            ("Profit Factor", "ProfitFactor"),
            ("Profit Factor (Net)", "ProfitFactorNet"),
            ("Profit Factor (System)", "ProfitFactorSistem"),
            ("Avg In-Trade Max Loss (Points)", "IslemIciMaxZararPuanOrt"),
            ("P95 In-Trade Max Loss (Points)", "IslemIciMaxZararPuanP95"),
            ("Worst In-Trade Loss (Points)", "IslemIciMaxZararPuanEnKotu"),
            ("Avg In-Trade Max Loss %", "IslemIciMaxZararYuzdeOrt"),
            ("P95 In-Trade Max Loss %", "IslemIciMaxZararYuzdeP95"),
            ("Worst In-Trade Loss %", "IslemIciMaxZararYuzdeEnKotu"),
            ("Trades With In-Trade Loss > 1%", "IslemIciZararYuzde1AsanSayisi"),
            ("Trades With In-Trade Loss > 2%", "IslemIciZararYuzde2AsanSayisi"),
            ("Worst Day (Net)", "EnKotuGunNet"),
            ("Worst Day (Net) Date", "EnKotuGunNetTarih"),
            ("Worst Day (Gross)", "EnKotuGunBrut"),
            ("Worst Day (Gross) Date", "EnKotuGunBrutTarih"),
            ("Avg per Trading Day (Net)", "IslemGunuBasinaNetGetiri"),
            ("Avg per Trading Day (Gross)", "IslemGunuBasinaBrutGetiri"),
            ("Profitable Days % (Net)", "KarliGunOraniNet"),
            ("Profitable Days % (Gross)", "KarliGunOraniBrut"),
            ("Longest DD Net (Days)", "EnUzunDDSuresiGunNet"),
            ("Longest DD Net (Trd Days)", "EnUzunDDSuresiIslemGunuNet"),
            ("Longest DD Net Start", "EnUzunDDBaslangicNet"),
            ("Longest DD Net End", "EnUzunDDBitisNet"),
            ("Longest DD Gross (Days)", "EnUzunDDSuresiGunBrut"),
            ("Longest DD Gross (Trd Days)", "EnUzunDDSuresiIslemGunuBrut"),
            ("Longest DD Gross Start", "EnUzunDDBaslangicBrut"),
            ("Longest DD Gross End", "EnUzunDDBitisBrut")
        }),
        ("SCORE", new (string Label, string Key)[]
        {
            ("Score (Net Return / MaxDD)", "ScoreFiyatNet"),
            ("Score (Gross Return / MaxDD)", "ScoreFiyat"),
            ("Score (Score Return / MaxDD)", "ScorePuan")
        }),
        ("SIGNALS & EXECUTION STATUS", new (string Label, string Key)[]
        {
            ("Signal", "Sinyal"),
            ("Last Direction", "SonYon"),
            ("Previous Direction", "PrevYon"),
            ("Last Price", "SonFiyat"),
            ("Last Buy Price", "SonAFiyat"),
            ("Last Sell Price", "SonSFiyat"),
            ("Last Flat Price", "SonFFiyat"),
            ("Last Pass Price", "SonPFiyat"),
            ("Previous Price", "PrevFiyat"),
            ("Last Bar Number", "SonBarNo"),
            ("Last Buy Bar Number", "SonABarNo"),
            ("Last Sell Bar Number", "SonSBarNo"),
            ("Order Command", "EmirKomut"),
            ("Order Status", "EmirStatus")
        }),
        ("ASSET & POSITION INFO", new (string Label, string Key)[]
        {
            ("Share Count", "HisseSayisi"),
            ("Contract Count", "KontratSayisi"),
            ("Asset Multiplier", "VarlikAdedCarpani"),
            ("Asset Count", "VarlikAdedSayisi"),
            ("Asset Count (Micro)", "VarlikAdedSayisiMicro"),
            ("Slippage Amount", "KaymaMiktari"),
            ("Include Slippage", "KaymayiDahilEt"),
            ("Micro Lot Size Enabled", "MicroLotSizeEnabled"),
            ("Pyramiding Enabled", "PyramidingEnabled"),
            ("Max Position Size Enabled", "MaxPositionSizeEnabled"),
            ("Max Position Size", "MaxPositionSize"),
            ("Max Position Size (Micro)", "MaxPositionSizeMicro")
        }),
        ("PERIODIC RETURNS (PRICE)", new (string Label, string Key)[]
        {
            ("This Month", "GetiriFiyatBuAy"),
            ("Last Month", "GetiriFiyatAy1"),
            ("This Week", "GetiriFiyatBuHafta"),
            ("Last Week", "GetiriFiyatHafta1"),
            ("Today", "GetiriFiyatBuGun"),
            ("Yesterday", "GetiriFiyatGun1"),
            ("This Hour", "GetiriFiyatBuSaat"),
            ("Last Hour", "GetiriFiyatSaat1")
        }),
        ("PERIODIC RETURNS (POINTS)", new (string Label, string Key)[]
        {
            ("This Month (Pts)", "GetiriPuanBuAy"),
            ("Last Month (Pts)", "GetiriPuanAy1"),
            ("This Week (Pts)", "GetiriPuanBuHafta"),
            ("Last Week (Pts)", "GetiriPuanHafta1"),
            ("Today (Pts)", "GetiriPuanBuGun"),
            ("Yesterday (Pts)", "GetiriPuanGun1"),
            ("This Hour (Pts)", "GetiriPuanBuSaat"),
            ("Last Hour (Pts)", "GetiriPuanSaat1")
        })
    };

    private static readonly string[] GridReportDefaultOrder =
    {
        "TRADER & SYSTEM INFORMATION", "EXECUTION INFORMATION",
        "BAR INFORMATION", "TIME STATISTICS",
        "BALANCE & RETURNS", "BALANCE MIN/MAX",
        "TRADE COUNTS", "COMMAND COUNTS",
        "COMMISSION DETAILS", "RISK METRICS",
        "PROFIT & LOSS", "SCORE",
        "SIGNALS & EXECUTION STATUS", "ASSET & POSITION INFO",
        "PERIODIC RETURNS (PRICE)", "PERIODIC RETURNS (POINTS)"
    };

    private const int GridColBoxWidth = 58;
    private const int GridColSlotWidth = GridColBoxWidth + 2;
    private const int GridGap = 2;

    private static int GridTotalWidthForColumns(int columns) =>
        columns * GridColSlotWidth + Math.Max(0, columns - 1) * GridGap;

    private static string GridCenterText(string text, int width)
    {
        if (text.Length >= width)
            return text[..width];

        var leftPadding = (width - text.Length) / 2;
        return new string(' ', leftPadding) + text.PadRight(width - leftPadding);
    }

    private static List<string> BuildGridSectionBox(string title, (string Label, string Key)[] rows, Func<string, string> getValue)
    {
        const int labelWidth = 30;
        var valueWidth = GridColBoxWidth - labelWidth - 5;

        var lines = new List<string>(rows.Length + 2);
        var headerDashCount = Math.Max(0, GridColBoxWidth - title.Length - 3);
        lines.Add($"┌─ {title} {new string('─', headerDashCount)}┐");
        foreach (var row in rows)
        {
            var value = getValue(row.Key);
            if (value.Length > valueWidth)
                value = value[..valueWidth];

            lines.Add($"│ {row.Label.PadRight(labelWidth)} : {value.PadRight(valueWidth)} │");
        }
        lines.Add($"└{new string('─', GridColBoxWidth)}┘");
        return lines;
    }

    private static void AppendGridReportFrame(StringBuilder sb, string title, int totalWidth)
    {
        sb.AppendLine($"┌{new string('─', totalWidth - 2)}┐");
        sb.AppendLine($"│{GridCenterText(title, totalWidth - 2)}│");
        sb.AppendLine($"│{GridCenterText($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}", totalWidth - 2)}│");
        sb.AppendLine($"└{new string('─', totalWidth - 2)}┘");
        sb.AppendLine();
    }
    private string BuildGridReportGeneric(
        string reportTitle,
        (string Title, (string Label, string Key)[] Rows)[] allSections,
        string[] defaultOrder,

        Func<string, string> getValue)
    {
        const int columns = 3;
        var order = defaultOrder;

        var sectionsByTitle = new Dictionary<string, (string Label, string Key)[]>();
        foreach (var s in allSections)
            sectionsByTitle[s.Title] = s.Rows;

        var totalWidth = GridTotalWidthForColumns(columns);
        var sb = new StringBuilder();
        AppendGridReportFrame(sb, reportTitle, totalWidth);

        var columnLines = new List<List<string>>(columns);
        for (int i = 0; i < columns; i++)
            columnLines.Add(new List<string>());

        foreach (var title in order)
        {
            if (!sectionsByTitle.TryGetValue(title, out var rows))
                continue;

            var box = BuildGridSectionBox(title, rows, getValue);

            var target = 0;
            for (int c = 1; c < columns; c++)
                if (columnLines[c].Count < columnLines[target].Count)
                    target = c;

            columnLines[target].AddRange(box);
            columnLines[target].Add(string.Empty);
        }

        var maxHeight = 0;
        foreach (var col in columnLines)
            maxHeight = Math.Max(maxHeight, col.Count);

        for (int row = 0; row < maxHeight; row++)
        {
            var cells = new string[columns];
            for (int c = 0; c < columns; c++)
            {
                var cell = row < columnLines[c].Count ? columnLines[c][row] : string.Empty;
                cells[c] = c < columns - 1 ? cell.PadRight(GridColSlotWidth) : cell;
            }
            sb.AppendLine(string.Join(new string(' ', GridGap), cells).TrimEnd());
        }

        sb.AppendLine($"┌{new string('─', totalWidth - 2)}┐");
        sb.AppendLine($"│{GridCenterText("END OF REPORT", totalWidth - 2)}│");
        sb.AppendLine($"└{new string('─', totalWidth - 2)}┘");
        return sb.ToString();
    }

    private string BuildGridReport()
    {
        string GetValue(string key)
        {
            if (StatisticsMap.TryGetValue(key, out var value))
                return value?.ToString() ?? "...";
            return "...";
        }

        return BuildGridReportGeneric(
            "SINGLE TRADER RUN RESULTS - GRID REPORT",
            GridReportSections, GridReportDefaultOrder, GetValue);
    }

    private static readonly (string Title, (string Label, string Key)[] Rows)[] GridMinimalReportSections =
    {
        ("TRADER & SYSTEM INFORMATION", new (string Label, string Key)[]
        {
            ("TraderId", "TraderId"),
            ("TraderName", "TraderName"),
            ("SymbolName", "SymbolName"),
            ("SymbolPeriod", "SymbolPeriod"),
            ("SystemId", "SystemId"),
            ("SystemName", "SystemName"),
            ("StrategyId", "StrategyId"),
            ("StrategyName", "StrategyName")
        }),
        ("EXECUTION INFORMATION", new (string Label, string Key)[]
        {
            ("LastExecutionId", "LastExecutionId"),
            ("LastExecutionTime", "LastExecutionTime"),
            ("LastExecutionTimeStart", "LastExecutionTimeStart"),
            ("LastExecutionTimeStop", "LastExecutionTimeStop"),
            ("LastExecutionTimeInMSec", "LastExecutionTimeInMSec"),
            ("LastResetTime", "LastResetTime"),
            ("LastStatisticsCalculationTime", "LastStatisticsCalculationTime")
        }),
        ("BAR INFORMATION", new (string Label, string Key)[]
        {
            ("ToplamBarSayisi", "ToplamBarSayisi"),
            ("IlkBarTarihSaati", "IlkBarTarihSaati"),
            ("IlkBarTarihi", "IlkBarTarihi"),
            ("IlkBarSaati", "IlkBarSaati"),
            ("SonBarTarihSaati", "SonBarTarihSaati"),
            ("SonBarTarihi", "SonBarTarihi"),
            ("SonBarSaati", "SonBarSaati"),
            ("IlkBarIndex", "IlkBarIndex"),
            ("SonBarIndex", "SonBarIndex")
        }),
        ("TIME STATISTICS", new (string Label, string Key)[]
        {
            ("ToplamGecenSureAy", "ToplamGecenSureAy"),
            ("ToplamGecenSureHafta", "ToplamGecenSureHafta"),
            ("ToplamGecenSureGun", "ToplamGecenSureGun"),
            ("ToplamGecenSureSaat", "ToplamGecenSureSaat"),
            ("ToplamGecenSureDakika", "ToplamGecenSureDakika"),
            ("OrtAylikIslemSayisi", "OrtAylikIslemSayisi"),
            ("OrtHaftalikIslemSayisi", "OrtHaftalikIslemSayisi"),
            ("OrtGunlukIslemSayisi", "OrtGunlukIslemSayisi"),
            ("OrtSaatlikIslemSayisi", "OrtSaatlikIslemSayisi"),
            ("EnUzunIslemsizGunSerisi", "EnUzunIslemsizGunSerisi"),
            ("IslemYapilanGunOrani", "IslemYapilanGunOrani"),
            ("OrtIslemGunuBasinaGiris", "OrtIslemGunuBasinaGiris")
        }),
        ("BALANCE & RETURNS", new (string Label, string Key)[]
        {
            ("IlkBakiyeFiyat", "IlkBakiyeFiyat"),
            ("BakiyeFiyat", "BakiyeFiyat"),
            ("GetiriFiyat", "GetiriFiyat"),
            ("GetiriFiyatYuzde", "GetiriFiyatYuzde"),
            ("KomisyonFiyat", "KomisyonFiyat"),
            ("BakiyeFiyatNet", "BakiyeFiyatNet"),
            ("GetiriFiyatNet", "GetiriFiyatNet"),
            ("GetiriFiyatYuzdeNet", "GetiriFiyatYuzdeNet")
        }),
        ("BALANCE MIN/MAX", new (string Label, string Key)[]
        {
            ("MinBakiyeFiyat", "MinBakiyeFiyat"),
            ("MaxBakiyeFiyat", "MaxBakiyeFiyat"),
            ("MinBakiyeFiyatYuzde", "MinBakiyeFiyatYuzde"),
            ("MaxBakiyeFiyatYuzde", "MaxBakiyeFiyatYuzde"),
            ("MinBakiyePuanYuzde", "MinBakiyePuanYuzde"),
            ("MaxBakiyePuanYuzde", "MaxBakiyePuanYuzde"),
            ("MinBakiyeFiyatIndex", "MinBakiyeFiyatIndex"),
            ("MaxBakiyeFiyatIndex", "MaxBakiyeFiyatIndex"),
            ("MinBakiyeFiyatNet", "MinBakiyeFiyatNet"),
            ("MaxBakiyeFiyatNet", "MaxBakiyeFiyatNet"),
            ("MinBakiyeFiyatNetIndex", "MinBakiyeFiyatNetIndex"),
            ("MaxBakiyeFiyatNetIndex", "MaxBakiyeFiyatNetIndex"),
            ("MinBakiyeFiyatNetYuzde", "MinBakiyeFiyatNetYuzde"),
            ("MaxBakiyeFiyatNetYuzde", "MaxBakiyeFiyatNetYuzde"),
            ("MaxKarFiyat", "MaxKarFiyat"),
            ("MaxZararFiyat", "MaxZararFiyat"),
            ("MaxKarFiyatNet", "MaxKarFiyatNet"),
            ("MaxZararFiyatNet", "MaxZararFiyatNet")
        }),
        ("TRADE COUNTS", new (string Label, string Key)[]
        {
            ("IslemSayisi", "IslemSayisi"),
            ("AlisSayisi", "AlisSayisi"),
            ("SatisSayisi", "SatisSayisi"),
            ("FlatSayisi", "FlatSayisi"),
            ("PassSayisi", "PassSayisi"),
            ("KarAlSayisi", "KarAlSayisi"),
            ("ZararKesSayisi", "ZararKesSayisi"),
            ("KazandiranIslemSayisi", "KazandiranIslemSayisi"),
            ("KaybettirenIslemSayisi", "KaybettirenIslemSayisi"),
            ("NotrIslemSayisi", "NotrIslemSayisi")
        }),
        ("COMMISSION DETAILS", new (string Label, string Key)[]
        {
            ("KomisyonIslemSayisi", "KomisyonIslemSayisi"),
            ("KomisyonVarlikAdedSayisi", "KomisyonVarlikAdedSayisi"),
            ("KomisyonVarlikAdedSayisiMicro", "KomisyonVarlikAdedSayisiMicro"),
            ("KomisyonCarpan", "KomisyonCarpan"),
            ("KomisyonFiyat2", "KomisyonFiyat2"),
            ("KomisyonFiyatYuzde", "KomisyonFiyatYuzde"),
            ("KomisyonuDahilEt", "KomisyonuDahilEt"),
            ("KomisyonBrutKarPayiYuzde", "KomisyonBrutKarPayiYuzde")
        }),
        ("PERFORMANCE & SCORE", new (string Label, string Key)[]
        {
            ("KarliIslemOrani", "KarliIslemOrani"),
            ("GetiriMaxDD", "GetiriMaxDD"),
            ("GetiriMaxDDTarih", "GetiriMaxDDTarih"),
            ("GetiriMaxKayip", "GetiriMaxKayip"),
            ("ProfitFactor", "ProfitFactor"),
            ("ProfitFactorPuan", "ProfitFactorPuan"),
            ("ProfitFactorNet", "ProfitFactorNet"),
            ("ScoreFiyatNet", "ScoreFiyatNet"),
            ("ScoreFiyat", "ScoreFiyat"),
            ("ScorePuan", "ScorePuan"),
            ("IslemIciMaxZararYuzdeP95", "IslemIciMaxZararYuzdeP95"),
            ("IslemIciMaxZararYuzdeEnKotu", "IslemIciMaxZararYuzdeEnKotu"),
            ("EnKotuGunNet", "EnKotuGunNet"),
            ("IslemGunuBasinaNetGetiri", "IslemGunuBasinaNetGetiri"),
            ("EnUzunDDSuresiGunNet", "EnUzunDDSuresiGunNet")
        }),
        ("ASSET & POSITION INFO", new (string Label, string Key)[]
        {
            ("HisseSayisi", "HisseSayisi"),
            ("KontratSayisi", "KontratSayisi"),
            ("VarlikAdedCarpani", "VarlikAdedCarpani"),
            ("VarlikAdedSayisi", "VarlikAdedSayisi"),
            ("VarlikAdedSayisiMicro", "VarlikAdedSayisiMicro"),
            ("SonVarlikAdedSayisi", "SonVarlikAdedSayisi"),
            ("SonVarlikAdedSayisiMicro", "SonVarlikAdedSayisiMicro"),
            ("KaymaMiktari", "KaymaMiktari"),
            ("KaymayiDahilEt", "KaymayiDahilEt"),
            ("MicroLotSizeEnabled", "MicroLotSizeEnabled"),
            ("PyramidingEnabled", "PyramidingEnabled"),
            ("MaxPositionSizeEnabled", "MaxPositionSizeEnabled"),
            ("MaxPositionSize", "MaxPositionSize"),
            ("MaxPositionSizeMicro", "MaxPositionSizeMicro")
        })
    };

    private static readonly string[] GridMinimalReportDefaultOrder =
    {
        "TRADER & SYSTEM INFORMATION", "EXECUTION INFORMATION",
        "BAR INFORMATION", "TIME STATISTICS",
        "BALANCE & RETURNS", "BALANCE MIN/MAX",
        "TRADE COUNTS", "COMMISSION DETAILS",
        "PERFORMANCE & SCORE", "ASSET & POSITION INFO"
    };

    private string BuildMinimalGridReport()
    {
        string GetValue(string key)
        {
            if (StatisticsMapMinimal.TryGetValue(key, out var value))
                return value?.ToString() ?? "...";
            return "...";
        }

        return BuildGridReportGeneric(
            "SINGLE TRADER RUN RESULTS - MINIMAL GRID REPORT",
            GridMinimalReportSections, GridMinimalReportDefaultOrder, GetValue);
    }

}
