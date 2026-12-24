using System.Globalization;
using System.Text;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

internal sealed partial class SingleTraderReport
{

    private string SistemId => "...";
    private string SistemName => "...";
    private long Id => Trader.Id;
    private string Name => "singleTrader";

    private string GrafikSembol => Data.Metadata.GetValueOrDefault("GrafikSembol") ?? "...";
    private string GrafikPeriyot => Data.Metadata.GetValueOrDefault("GrafikPeriyot") ?? "...";

    private string StrategyId => "...";

    private string LastExecutionId => "...";
    private string LastExecutionTime => LastExecutionTimeStart;
    private string LastExecutionTimeStart => Trader.RunStart.ToString("yyyy.MM.dd HH:mm:ss");
    private string LastExecutionTimeStop => Trader.RunEnd.ToString("yyyy.MM.dd HH:mm:ss");
    private string LastExecutionTimeInMSec => (Trader.RunEnd - Trader.RunStart).TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture);
    private string LastResetTime => Trader.ResetTime.ToString("yyyy.MM.dd HH:mm:ss");
    private string LastStatisticsCalculationTime => LastExecutionTimeStop;

    private int ToplamBarSayisi { get; set; }
    private int IlkBarIndex { get; set; }
    private int SonBarIndex { get; set; }
    private int SecilenBarNumarasi { get; set; }

    private string IlkBarTarihSaati { get; set; } = "";
    private string IlkBarTarihi { get; set; } = "";
    private string IlkBarSaati { get; set; } = "";

    private string SonBarTarihSaati { get; set; } = "";
    private string SonBarTarihi { get; set; } = "";
    private string SonBarSaati { get; set; } = "";

    private string SecilenBarTarihSaati { get; set; } = "";
    private string SecilenBarTarihi { get; set; } = "";
    private string SecilenBarSaati { get; set; } = "";

    private double SecilenBarAcilisFiyati { get; set; }
    private double SecilenBarYuksekFiyati { get; set; }
    private double SecilenBarDusukFiyati { get; set; }
    private double SecilenBarKapanisFiyati { get; set; }
    private double SonBarAcilisFiyati { get; set; }
    private double SonBarYuksekFiyati { get; set; }
    private double SonBarDusukFiyati { get; set; }
    private double SonBarKapanisFiyati { get; set; }

    private double ToplamGecenSureAy { get; set; }
    private double ToplamGecenSureHafta { get; set; }
    private int ToplamGecenSureGun { get; set; }
    private int ToplamGecenSureSaat { get; set; }
    private int ToplamGecenSureDakika { get; set; }
    private double OrtAylikIslemSayisi { get; set; }
    private double OrtHaftalikIslemSayisi { get; set; }
    private double OrtGunlukIslemSayisi { get; set; }
    private double OrtSaatlikIslemSayisi { get; set; }

    private int ToplamIslemGunuSayisi { get; set; }
    private int IslemYapilanGunSayisi { get; set; }
    private int IslemsizGunSayisi { get; set; }
    private int EnUzunIslemsizGunSerisi { get; set; }
    private string EnUzunIslemsizGunSerisiBaslangic { get; set; } = "";
    private double IslemYapilanGunOrani { get; set; }
    private int GirisSayisi { get; set; }
    private double OrtIslemGunuBasinaGiris { get; set; }

    private double IslemIciMaxZararPuanOrt { get; set; }
    private double IslemIciMaxZararPuanP95 { get; set; }
    private double IslemIciMaxZararPuanEnKotu { get; set; }
    private double IslemIciMaxZararYuzdeOrt { get; set; }
    private double IslemIciMaxZararYuzdeP95 { get; set; }
    private double IslemIciMaxZararYuzdeEnKotu { get; set; }

    private int IslemIciZararYuzde1AsanSayisi { get; set; }

    private int IslemIciZararYuzde2AsanSayisi { get; set; }

    private double KomisyonBrutKarPayiYuzde { get; set; }

    private double EnKotuGunNet { get; set; }
    private string EnKotuGunNetTarih { get; set; } = "";
    private double EnKotuGunBrut { get; set; }
    private string EnKotuGunBrutTarih { get; set; } = "";

    private double IslemGunuBasinaNetGetiri { get; set; }
    private double IslemGunuBasinaBrutGetiri { get; set; }

    private double KarliGunOraniNet { get; set; }
    private double KarliGunOraniBrut { get; set; }

    private int EnUzunDDSuresiGunNet { get; set; }
    private int EnUzunDDSuresiIslemGunuNet { get; set; }
    private string EnUzunDDBaslangicNet { get; set; } = "";

    private string EnUzunDDBitisNet { get; set; } = "";
    private int EnUzunDDSuresiGunBrut { get; set; }
    private int EnUzunDDSuresiIslemGunuBrut { get; set; }
    private string EnUzunDDBaslangicBrut { get; set; } = "";
    private string EnUzunDDBitisBrut { get; set; } = "";

    private const int DonemselGetiriMaxDonem = 50;

    private int DonemselGetiriTabloUzunlugu { get; set; } = 10;

    private Dictionary<string, double[]> DonemselGetiriler { get; } = new Dictionary<string, double[]>();

    private Dictionary<string, int> DonemselGetiriDonemSayisi { get; } = new Dictionary<string, int>();

    private int IslemSayisi => Lists.TradeCountList[Last];
    private int AlisSayisi => Lists.BuyCountList[Last];
    private int SatisSayisi => Lists.SellCountList[Last];
    private int FlatSayisi => Lists.FlatCountList[Last];
    private int PassSayisi => Lists.SkipCountList[Last];
    private int KarAlSayisi => Trader.TradeHistory.Count(t => t.ExitSignal == TradeSignals.TakeProfit);
    private int ZararKesSayisi => Trader.TradeHistory.Count(t => t.ExitSignal == TradeSignals.StopLoss);
    private int KazandiranIslemSayisi => Trader.Statistics.All.Gross.Winners;
    private int KaybettirenIslemSayisi => Trader.Statistics.All.Gross.Losers;
    private int NotrIslemSayisi => Trader.Statistics.All.Gross.Breakeven;
    private int KazandiranAlisSayisi => Trader.Statistics.Long.Gross.Winners;
    private int KaybettirenAlisSayisi => Trader.Statistics.Long.Gross.Losers;
    private int NotrAlisSayisi => Trader.Statistics.Long.Gross.Breakeven;
    private int KazandiranSatisSayisi => Trader.Statistics.Short.Gross.Winners;
    private int KaybettirenSatisSayisi => Trader.Statistics.Short.Gross.Losers;
    private int NotrSatisSayisi => Trader.Statistics.Short.Gross.Breakeven;

    private int AlKomutSayisi => Trader.GetSignalCount(TradeSignals.Buy);
    private int SatKomutSayisi => Trader.GetSignalCount(TradeSignals.Sell);
    private int PasGecKomutSayisi => Trader.GetSignalCount(TradeSignals.Skip);
    private int KarAlKomutSayisi => Trader.GetSignalCount(TradeSignals.TakeProfit);
    private int ZararKesKomutSayisi => Trader.GetSignalCount(TradeSignals.StopLoss);
    private int FlatOlKomutSayisi => Trader.GetSignalCount(TradeSignals.Flat);

    private int KardaBarSayisi => Lists.ProfitableBarCountList[Last];
    private int ZarardaBarSayisi => Lists.LosingBarCountList[Last];

    private double KarZararFiyat => Lists.GrossUnrealizedProfitAmountList[Last];
    private double KarZararPuan => Lists.GrossUnrealizedProfitPointsList[Last];
    private double KarZararFiyatYuzde => Lists.GrossUnrealizedProfitPercentList[Last];
    private double ToplamKarFiyat => Trader.Statistics.All.GrossProfit;
    private double ToplamZararFiyat => Trader.Statistics.All.GrossLoss;
    private double NetKarFiyat => Trader.Statistics.All.ClosedGrossProfit;
    private double ToplamKarPuan => Trader.TradeHistory.Sum(t => Math.Max(0, t.GrossProfitPoints));
    private double ToplamZararPuan => Trader.TradeHistory.Sum(t => Math.Min(0, t.GrossProfitPoints));
    private double NetKarPuan => ToplamKarPuan + ToplamZararPuan;
    private double MaxKarFiyat { get; set; }
    private double MaxZararFiyat { get; set; }
    private double MaxKarFiyatNet { get; set; }
    private double MaxZararFiyatNet { get; set; }
    private double MaxKarPuan { get; set; }
    private double MaxZararPuan { get; set; }
    private int MaxZararFiyatIndex { get; set; }
    private int MaxKarFiyatIndex { get; set; }
    private int MaxZararPuanIndex { get; set; }
    private int MaxKarPuanIndex { get; set; }

    private int KomisyonIslemSayisi => Lists.CommissionTradeCountList[Last];
    private double KomisyonVarlikAdedSayisi => Lists.CommissionQuantityList[Last];
    private double KomisyonVarlikAdedSayisiMicro => Lists.CommissionMicroQuantityList[Last];
    private double KomisyonCarpan => Trader.TradeParams.CommissionMultiplier;
    private double KomisyonFiyat { get; set; }
    private double KomisyonFiyatYuzde { get; set; }
    private bool KomisyonuDahilEt => KomisyonCarpan != 0 || Trader.TradeParams.CommissionRate != 0 || Trader.TradeParams.CommissionPerOrder > 0;

    private double IlkBakiyeFiyat => Lists.InitialCapital;
    private double IlkBakiyePuan => Lists.InitialCapital;
    private double BakiyeFiyat => Lists.GrossEquityAmountList[Last];
    private double BakiyePuan => Lists.GrossBalancePointsList[Last];
    private double GetiriFiyat => Lists.GrossReturnAmountList[Last];
    private double GetiriPuan => Lists.GrossReturnPointsList[Last];
    private double GetiriFiyatYuzde => Lists.GrossReturnAmountPercentList[Last];
    private double GetiriPuanYuzde => Lists.GrossReturnPointsPercentList[Last];
    private double BakiyeFiyatNet => Lists.NetEquityAmountList[Last];
    private double BakiyePuanNet => Lists.NetBalancePointsList[Last];
    private double GetiriFiyatNet => Lists.NetReturnAmountList[Last];
    private double GetiriPuanNet => Lists.NetReturnPointsList[Last];
    private double GetiriFiyatYuzdeNet => Lists.NetReturnAmountPercentList[Last];
    private double GetiriPuanYuzdeNet => Lists.NetReturnPointsPercentList[Last];

    private double MinBakiyeFiyat { get; set; }
    private double MaxBakiyeFiyat { get; set; }
    private double MinBakiyePuan { get; set; }
    private double MaxBakiyePuan { get; set; }
    private double MinBakiyeFiyatYuzde { get; set; }
    private double MaxBakiyeFiyatYuzde { get; set; }
    private double MinBakiyePuanYuzde { get; set; }
    private double MaxBakiyePuanYuzde { get; set; }
    private int MinBakiyeFiyatIndex { get; set; }
    private int MaxBakiyeFiyatIndex { get; set; }
    private int MinBakiyePuanIndex { get; set; }
    private int MaxBakiyePuanIndex { get; set; }

    private double MinBakiyeFiyatNet { get; set; }
    private double MaxBakiyeFiyatNet { get; set; }
    private int MinBakiyeFiyatNetIndex { get; set; }
    private int MaxBakiyeFiyatNetIndex { get; set; }
    private double MinBakiyeFiyatNetYuzde { get; set; }
    private double MaxBakiyeFiyatNetYuzde { get; set; }

    private double GetiriMaxDD { get; set; }
    private string GetiriMaxDDTarih { get; set; } = "";
    private double GetiriMaxKayip { get; set; }
    private double GetiriMaxDDPuan { get; set; }
    private string GetiriMaxDDPuanTarih { get; set; } = "";
    private double GetiriMaxKayipPuan { get; set; }
    private double GetiriMaxDDNet { get; set; }
    private string GetiriMaxDDNetTarih { get; set; } = "";
    private double GetiriMaxKayipNet { get; set; }

    private double ProfitFactor { get; set; }
    private double ProfitFactorPuan { get; set; }
    private double ProfitFactorNet { get; set; }
    private double KarliIslemOrani { get; set; }
    private double ScoreFiyatNet { get; set; }
    private double ScoreFiyat { get; set; }
    private double ScorePuan { get; set; }

    private double HisseSayisi => Trader.ShareCount;
    private double KontratSayisi => Trader.ContractCount;
    private double VarlikAdedCarpani => Trader.ContractMultiplier;
    private double VarlikAdedSayisi => Lists.QuantityList[Last];
    private double VarlikAdedSayisiMicro => Lists.MicroQuantityList[Last];
    private double KaymaMiktari => Trader.TradeParams.Slippage;
    private bool KaymayiDahilEt => Trader.TradeParams.SlippageEnabled;

    private bool PyramidingEnabled => Trader.TradeParams.PyramidingEnabled;
    private bool MaxPositionSizeEnabled => false;
    private double MaxPositionSize => 0;
    private double MaxPositionSizeMicro => 0;
    private bool MicroLotSizeEnabled => false;

    private string Sinyal => Trader.LastSignal.ToString();
    private string SonYon => Direction(latest);
    private string PrevYon => Direction(previous);
    private double SonFiyat => Price(latest);
    private double SonAFiyat => Price(buy);
    private double SonSFiyat => Price(sell);
    private double SonFFiyat => Price(flat);
    private double SonPFiyat => Data.Bars[Last].Close;
    private double PrevFiyat => Price(previous);

    private int SonBarNo => latest;
    private int SonABarNo => buy;
    private int SonSBarNo => sell;

    private int EmirKomut => (int)Lists.OrderCommandList[Last];
    private int EmirStatus => (int)Lists.OrderStatusList[Last];

    private double SonVarlikAdedSayisi => Lists.LastQuantityList[Last];
    private double SonVarlikAdedSayisiMicro => Lists.LastMicroQuantityList[Last];

    private double GetiriFiyatBuAy { get; set; }
    private double GetiriFiyatAy1 { get; set; }
    private double GetiriFiyatAy2 { get; set; }
    private double GetiriFiyatAy3 { get; set; }
    private double GetiriFiyatAy4 { get; set; }
    private double GetiriFiyatAy5 { get; set; }
    private double GetiriFiyatNetBuAy { get; set; }
    private double GetiriFiyatNetAy1 { get; set; }
    private double GetiriFiyatNetAy2 { get; set; }
    private double GetiriFiyatNetAy3 { get; set; }
    private double GetiriFiyatNetAy4 { get; set; }
    private double GetiriFiyatNetAy5 { get; set; }
    private double GetiriPuanBuAy { get; set; }
    private double GetiriPuanAy1 { get; set; }
    private double GetiriPuanAy2 { get; set; }
    private double GetiriPuanAy3 { get; set; }
    private double GetiriPuanAy4 { get; set; }
    private double GetiriPuanAy5 { get; set; }

    private double GetiriFiyatBuHafta { get; set; }
    private double GetiriFiyatHafta1 { get; set; }
    private double GetiriFiyatHafta2 { get; set; }
    private double GetiriFiyatHafta3 { get; set; }
    private double GetiriFiyatHafta4 { get; set; }
    private double GetiriFiyatHafta5 { get; set; }
    private double GetiriFiyatNetBuHafta { get; set; }
    private double GetiriFiyatNetHafta1 { get; set; }
    private double GetiriFiyatNetHafta2 { get; set; }
    private double GetiriFiyatNetHafta3 { get; set; }
    private double GetiriFiyatNetHafta4 { get; set; }
    private double GetiriFiyatNetHafta5 { get; set; }
    private double GetiriPuanBuHafta { get; set; }
    private double GetiriPuanHafta1 { get; set; }
    private double GetiriPuanHafta2 { get; set; }
    private double GetiriPuanHafta3 { get; set; }
    private double GetiriPuanHafta4 { get; set; }
    private double GetiriPuanHafta5 { get; set; }

    private double GetiriFiyatBuGun { get; set; }
    private double GetiriFiyatGun1 { get; set; }
    private double GetiriFiyatGun2 { get; set; }
    private double GetiriFiyatGun3 { get; set; }
    private double GetiriFiyatGun4 { get; set; }
    private double GetiriFiyatGun5 { get; set; }
    private double GetiriFiyatNetBuGun { get; set; }
    private double GetiriFiyatNetGun1 { get; set; }
    private double GetiriFiyatNetGun2 { get; set; }
    private double GetiriFiyatNetGun3 { get; set; }
    private double GetiriFiyatNetGun4 { get; set; }
    private double GetiriFiyatNetGun5 { get; set; }
    private double GetiriPuanBuGun { get; set; }
    private double GetiriPuanGun1 { get; set; }
    private double GetiriPuanGun2 { get; set; }
    private double GetiriPuanGun3 { get; set; }
    private double GetiriPuanGun4 { get; set; }
    private double GetiriPuanGun5 { get; set; }

    private double GetiriFiyatBuSaat { get; set; }
    private double GetiriFiyatSaat1 { get; set; }
    private double GetiriFiyatSaat2 { get; set; }
    private double GetiriFiyatSaat3 { get; set; }
    private double GetiriFiyatSaat4 { get; set; }
    private double GetiriFiyatSaat5 { get; set; }
    private double GetiriFiyatNetBuSaat { get; set; }
    private double GetiriFiyatNetSaat1 { get; set; }
    private double GetiriFiyatNetSaat2 { get; set; }
    private double GetiriFiyatNetSaat3 { get; set; }
    private double GetiriFiyatNetSaat4 { get; set; }
    private double GetiriFiyatNetSaat5 { get; set; }
    private double GetiriPuanBuSaat { get; set; }
    private double GetiriPuanSaat1 { get; set; }
    private double GetiriPuanSaat2 { get; set; }
    private double GetiriPuanSaat3 { get; set; }
    private double GetiriPuanSaat4 { get; set; }
    private double GetiriPuanSaat5 { get; set; }

    private const string SEPARATOR = "#SEPARATOR#";

    private Dictionary<string, string> StatisticsMap { get; set; } = new();
    private Dictionary<string, string> StatisticsMapMinimal { get; set; } = new();

    private void HesaplaIslemGunuKapsami()
    {
        ToplamIslemGunuSayisi            = 0;
        IslemYapilanGunSayisi            = 0;
        IslemsizGunSayisi                = 0;
        EnUzunIslemsizGunSerisi          = 0;
        EnUzunIslemsizGunSerisiBaslangic = "";
        IslemYapilanGunOrani             = 0.0;
        GirisSayisi                      = 0;
        OrtIslemGunuBasinaGiris          = 0.0;

        var data = Data.Bars;
        var yonList = Lists.DirectionList;
        if (data == null || data.Count == 0 || yonList == null)
            return;

        DateTime currentDay = data[0].DateTime.Date;
        bool dayHasEntry = false;
        int run = 0;
        DateTime runStart = default;

        void CloseDay(DateTime day)
        {
            ToplamIslemGunuSayisi++;
            if (dayHasEntry)
            {
                IslemYapilanGunSayisi++;
                run = 0;
                return;
            }
            IslemsizGunSayisi++;
            if (run == 0)
                runStart = day;
            run++;
            if (run > EnUzunIslemsizGunSerisi)
            {
                EnUzunIslemsizGunSerisi = run;
                EnUzunIslemsizGunSerisiBaslangic = runStart.ToString("yyyy.MM.dd");
            }
        }

        int count = Math.Min(data.Count, yonList.Count);
        for (int i = 0; i < data.Count; i++)
        {
            DateTime day = data[i].DateTime.Date;
            if (day != currentDay)
            {
                CloseDay(currentDay);
                currentDay = day;
                dayHasEntry = false;
            }
            if (i < count)
            {
                string yon = yonList[i];
                if (yon == "Long" || yon == "Short")
                {
                    GirisSayisi++;
                    dayHasEntry = true;
                }
            }
        }
        CloseDay(currentDay);

        if (ToplamIslemGunuSayisi > 0)
        {
            IslemYapilanGunOrani    = 100.0 * IslemYapilanGunSayisi / ToplamIslemGunuSayisi;
            OrtIslemGunuBasinaGiris = 1.0 * GirisSayisi / ToplamIslemGunuSayisi;
        }
    }

    private void HesaplaIslemIciZarar()
    {
        IslemIciMaxZararPuanOrt      = 0.0;
        IslemIciMaxZararPuanP95      = 0.0;
        IslemIciMaxZararPuanEnKotu   = 0.0;
        IslemIciMaxZararYuzdeOrt     = 0.0;
        IslemIciMaxZararYuzdeP95     = 0.0;
        IslemIciMaxZararYuzdeEnKotu  = 0.0;
        IslemIciZararYuzde1AsanSayisi = 0;
        IslemIciZararYuzde2AsanSayisi = 0;

        var lists = Lists;
        var data = Data.Bars;
        if (lists?.DirectionList == null || lists.GrossUnrealizedProfitPointsList == null || lists.ExecutionPriceList == null || data == null)
            return;

        int n = Math.Min(data.Count, Math.Min(lists.DirectionList.Count,
                Math.Min(lists.GrossUnrealizedProfitPointsList.Count, lists.ExecutionPriceList.Count)));
        var maePuan = new List<double>();
        var maeYuzde = new List<double>();

        bool inTrade = false;
        double entryPrice = 0.0;
        double worst = 0.0;

        void CloseTrade()
        {
            if (!inTrade) return;
            maePuan.Add(worst);
            maeYuzde.Add(entryPrice != 0.0 ? 100.0 * worst / entryPrice : 0.0);
            inTrade = false;
        }

        for (int i = 0; i < n; i++)
        {
            string yon = lists.DirectionList[i];
            if (yon == "Long" || yon == "Short")
            {
                CloseTrade();
                inTrade = true;
                entryPrice = lists.ExecutionPriceList[i];
                worst = 0.0;
                continue;
            }
            if (yon == "Flat")
            {
                CloseTrade();
                continue;
            }
            if (inTrade)
            {
                double pnl = lists.GrossUnrealizedProfitPointsList[i];
                if (!double.IsNaN(pnl) && pnl < worst)
                    worst = pnl;
            }
        }
        CloseTrade();

        if (maePuan.Count == 0)
            return;

        static double Percentile(List<double> values, double p)
        {

            var sorted = values.OrderBy(v => v).ToList();
            int idx = (int)Math.Floor((1.0 - p) * (sorted.Count - 1));
            return sorted[Math.Max(0, Math.Min(sorted.Count - 1, idx))];
        }

        IslemIciMaxZararPuanOrt     = maePuan.Average();
        IslemIciMaxZararPuanP95     = Percentile(maePuan, 0.95);
        IslemIciMaxZararPuanEnKotu  = maePuan.Min();
        IslemIciMaxZararYuzdeOrt    = maeYuzde.Average();
        IslemIciMaxZararYuzdeP95    = Percentile(maeYuzde, 0.95);
        IslemIciMaxZararYuzdeEnKotu = maeYuzde.Min();
        IslemIciZararYuzde1AsanSayisi = maeYuzde.Count(v => v < -1.0);
        IslemIciZararYuzde2AsanSayisi = maeYuzde.Count(v => v < -2.0);
    }

    private void HesaplaDonemselGetiriler()
    {
        DonemselGetiriler.Clear();
        DonemselGetiriDonemSayisi.Clear();

        var data = Data.Bars;
        var lists = Lists;
        if (data == null || data.Count == 0 || lists == null)
            return;

        int refIndex = Math.Max(0, Math.Min(SecilenBarNumarasi, data.Count - 1));

        static long MonthKey(DateTime t) => t.Year * 12L + t.Month;
        static long WeekKey(DateTime t) => t.Date.AddDays(-(((int)t.DayOfWeek + 6) % 7)).Ticks;
        static long DayKey(DateTime t) => t.Date.Ticks;
        static long HourKey(DateTime t) => t.Date.Ticks + t.Hour * TimeSpan.TicksPerHour;

        double[] Donemler(string anahtar, IReadOnlyList<double>? getiriList, Func<DateTime, long> key)
        {
            var result = new double[DonemselGetiriMaxDonem + 1];
            int bulunan = 0;
            if (getiriList != null && getiriList.Count > 0)
            {
                int i = Math.Min(refIndex, getiriList.Count - 1);
                for (int k = 0; k < result.Length && i >= 0; k++)
                {
                    long donem = key(data[i].DateTime);
                    int sonBar = i;
                    while (i >= 0 && key(data[i].DateTime) == donem)
                        i--;
                    double oncekiDeger = i >= 0 ? getiriList[i] : 0.0;
                    result[k] = getiriList[sonBar] - oncekiDeger;
                    bulunan = k + 1;
                }
            }
            DonemselGetiriler[anahtar] = result;
            DonemselGetiriDonemSayisi[anahtar] = bulunan;
            return result;
        }

        var puanAy    = Donemler("GetiriPuanAy",        lists.GrossReturnPointsList,      MonthKey);
        var puanHafta = Donemler("GetiriPuanHafta",     lists.GrossReturnPointsList,      WeekKey);
        var puanGun   = Donemler("GetiriPuanGun",       lists.GrossReturnPointsList,      DayKey);
        var puanSaat  = Donemler("GetiriPuanSaat",      lists.GrossReturnPointsList,      HourKey);
        var fiyatAy    = Donemler("GetiriFiyatAy",      lists.GrossReturnAmountList,     MonthKey);
        var fiyatHafta = Donemler("GetiriFiyatHafta",   lists.GrossReturnAmountList,     WeekKey);
        var fiyatGun   = Donemler("GetiriFiyatGun",     lists.GrossReturnAmountList,     DayKey);
        var fiyatSaat  = Donemler("GetiriFiyatSaat",    lists.GrossReturnAmountList,     HourKey);
        var netAy    = Donemler("GetiriFiyatNetAy",     lists.NetReturnAmountList,  MonthKey);
        var netHafta = Donemler("GetiriFiyatNetHafta",  lists.NetReturnAmountList,  WeekKey);
        var netGun   = Donemler("GetiriFiyatNetGun",    lists.NetReturnAmountList,  DayKey);
        var netSaat  = Donemler("GetiriFiyatNetSaat",   lists.NetReturnAmountList,  HourKey);

        GetiriPuanBuAy = puanAy[0]; GetiriPuanAy1 = puanAy[1]; GetiriPuanAy2 = puanAy[2];
        GetiriPuanAy3 = puanAy[3]; GetiriPuanAy4 = puanAy[4]; GetiriPuanAy5 = puanAy[5];
        GetiriPuanBuHafta = puanHafta[0]; GetiriPuanHafta1 = puanHafta[1]; GetiriPuanHafta2 = puanHafta[2];
        GetiriPuanHafta3 = puanHafta[3]; GetiriPuanHafta4 = puanHafta[4]; GetiriPuanHafta5 = puanHafta[5];
        GetiriPuanBuGun = puanGun[0]; GetiriPuanGun1 = puanGun[1]; GetiriPuanGun2 = puanGun[2];
        GetiriPuanGun3 = puanGun[3]; GetiriPuanGun4 = puanGun[4]; GetiriPuanGun5 = puanGun[5];
        GetiriPuanBuSaat = puanSaat[0]; GetiriPuanSaat1 = puanSaat[1]; GetiriPuanSaat2 = puanSaat[2];
        GetiriPuanSaat3 = puanSaat[3]; GetiriPuanSaat4 = puanSaat[4]; GetiriPuanSaat5 = puanSaat[5];

        GetiriFiyatBuAy = fiyatAy[0]; GetiriFiyatAy1 = fiyatAy[1]; GetiriFiyatAy2 = fiyatAy[2];
        GetiriFiyatAy3 = fiyatAy[3]; GetiriFiyatAy4 = fiyatAy[4]; GetiriFiyatAy5 = fiyatAy[5];
        GetiriFiyatBuHafta = fiyatHafta[0]; GetiriFiyatHafta1 = fiyatHafta[1]; GetiriFiyatHafta2 = fiyatHafta[2];
        GetiriFiyatHafta3 = fiyatHafta[3]; GetiriFiyatHafta4 = fiyatHafta[4]; GetiriFiyatHafta5 = fiyatHafta[5];
        GetiriFiyatBuGun = fiyatGun[0]; GetiriFiyatGun1 = fiyatGun[1]; GetiriFiyatGun2 = fiyatGun[2];
        GetiriFiyatGun3 = fiyatGun[3]; GetiriFiyatGun4 = fiyatGun[4]; GetiriFiyatGun5 = fiyatGun[5];
        GetiriFiyatBuSaat = fiyatSaat[0]; GetiriFiyatSaat1 = fiyatSaat[1]; GetiriFiyatSaat2 = fiyatSaat[2];
        GetiriFiyatSaat3 = fiyatSaat[3]; GetiriFiyatSaat4 = fiyatSaat[4]; GetiriFiyatSaat5 = fiyatSaat[5];

        GetiriFiyatNetBuAy = netAy[0]; GetiriFiyatNetAy1 = netAy[1]; GetiriFiyatNetAy2 = netAy[2];
        GetiriFiyatNetAy3 = netAy[3]; GetiriFiyatNetAy4 = netAy[4]; GetiriFiyatNetAy5 = netAy[5];
        GetiriFiyatNetBuHafta = netHafta[0]; GetiriFiyatNetHafta1 = netHafta[1]; GetiriFiyatNetHafta2 = netHafta[2];
        GetiriFiyatNetHafta3 = netHafta[3]; GetiriFiyatNetHafta4 = netHafta[4]; GetiriFiyatNetHafta5 = netHafta[5];
        GetiriFiyatNetBuGun = netGun[0]; GetiriFiyatNetGun1 = netGun[1]; GetiriFiyatNetGun2 = netGun[2];
        GetiriFiyatNetGun3 = netGun[3]; GetiriFiyatNetGun4 = netGun[4]; GetiriFiyatNetGun5 = netGun[5];
        GetiriFiyatNetBuSaat = netSaat[0]; GetiriFiyatNetSaat1 = netSaat[1]; GetiriFiyatNetSaat2 = netSaat[2];
        GetiriFiyatNetSaat3 = netSaat[3]; GetiriFiyatNetSaat4 = netSaat[4]; GetiriFiyatNetSaat5 = netSaat[5];
    }

    internal System.Text.Json.JsonElement RiskSummary()
    {
        HesaplaIslemIciZarar();
        HesaplaGunlukSonuclarVeDDSuresi();
        return System.Text.Json.JsonSerializer.SerializeToElement(new
        {
            intraday = new
            {
                points = new[] { IslemIciMaxZararPuanOrt, IslemIciMaxZararPuanP95, IslemIciMaxZararPuanEnKotu },
                percent = new[] { IslemIciMaxZararYuzdeOrt, IslemIciMaxZararYuzdeP95, IslemIciMaxZararYuzdeEnKotu },
                overOne = IslemIciZararYuzde1AsanSayisi, overTwo = IslemIciZararYuzde2AsanSayisi
            },
            net = new
            {
                worst = EnKotuGunNet, date = EnKotuGunNetTarih, average = IslemGunuBasinaNetGetiri,
                profitable = KarliGunOraniNet, days = EnUzunDDSuresiGunNet, trading = EnUzunDDSuresiIslemGunuNet,
                start = EnUzunDDBaslangicNet, end = EnUzunDDBitisNet
            },
            gross = new
            {
                worst = EnKotuGunBrut, date = EnKotuGunBrutTarih, average = IslemGunuBasinaBrutGetiri,
                profitable = KarliGunOraniBrut, days = EnUzunDDSuresiGunBrut, trading = EnUzunDDSuresiIslemGunuBrut,
                start = EnUzunDDBaslangicBrut, end = EnUzunDDBitisBrut
            }
        });
    }

    private void HesaplaGunlukSonuclarVeDDSuresi()
    {
        var r = GunlukSonuclarVeDD(Lists.NetReturnAmountList, Lists.NetEquityAmountList);
        EnKotuGunNet = r.EnKotuGun; EnKotuGunNetTarih = r.EnKotuGunTarih;
        IslemGunuBasinaNetGetiri = r.GunBasina; KarliGunOraniNet = r.KarliGunOrani;
        EnUzunDDSuresiGunNet = r.DDGun; EnUzunDDSuresiIslemGunuNet = r.DDIslemGunu;
        EnUzunDDBaslangicNet = r.DDBaslangic; EnUzunDDBitisNet = r.DDBitis;

        r = GunlukSonuclarVeDD(Lists.GrossReturnAmountList, Lists.GrossEquityAmountList);
        EnKotuGunBrut = r.EnKotuGun; EnKotuGunBrutTarih = r.EnKotuGunTarih;
        IslemGunuBasinaBrutGetiri = r.GunBasina; KarliGunOraniBrut = r.KarliGunOrani;
        EnUzunDDSuresiGunBrut = r.DDGun; EnUzunDDSuresiIslemGunuBrut = r.DDIslemGunu;
        EnUzunDDBaslangicBrut = r.DDBaslangic; EnUzunDDBitisBrut = r.DDBitis;
    }

    private (double EnKotuGun, string EnKotuGunTarih, double GunBasina, double KarliGunOrani,
             int DDGun, int DDIslemGunu, string DDBaslangic, string DDBitis)
        GunlukSonuclarVeDD(IReadOnlyList<double>? getiriList, IReadOnlyList<double>? bakiyeList)
    {
        double enKotuGun = 0.0; string enKotuGunTarih = "";
        double gunBasina = 0.0, karliGunOrani = 0.0;
        int ddGun = 0, ddIslemGunu = 0; string ddBaslangic = "", ddBitis = "";

        var data = Data.Bars;
        if (data == null || data.Count == 0 || getiriList == null || bakiyeList == null)
            return (enKotuGun, enKotuGunTarih, gunBasina, karliGunOrani, ddGun, ddIslemGunu, ddBaslangic, ddBitis);
        int n = Math.Min(data.Count, Math.Min(getiriList.Count, bakiyeList.Count));
        if (n == 0)
            return (enKotuGun, enKotuGunTarih, gunBasina, karliGunOrani, ddGun, ddIslemGunu, ddBaslangic, ddBitis);

        int gunSayisi = 0, karliGun = 0;
        bool enKotuVar = false;
        double oncekiGunSonu = 0.0;
        for (int i = 0; i < n; i++)
        {
            bool gunSonu = i == n - 1 || data[i + 1].DateTime.Date != data[i].DateTime.Date;
            if (!gunSonu)
                continue;
            double gunGetiri = getiriList[i] - oncekiGunSonu;
            oncekiGunSonu = getiriList[i];
            gunSayisi++;
            if (gunGetiri > 0) karliGun++;
            if (!enKotuVar || gunGetiri < enKotuGun)
            {
                enKotuVar = true;
                enKotuGun = gunGetiri;
                enKotuGunTarih = data[i].DateTime.ToString("yyyy.MM.dd");
            }
        }
        if (gunSayisi > 0)
        {
            gunBasina = getiriList[n - 1] / gunSayisi;
            karliGunOrani = 100.0 * karliGun / gunSayisi;
        }

        double tepe = bakiyeList[0];
        int ddBasIndex = -1;
        void SureyiDegerlendir(int bitisIndex, bool devamEdiyor)
        {
            if (ddBasIndex < 0) return;
            DateTime bas = data[ddBasIndex].DateTime;
            DateTime bit = data[bitisIndex].DateTime;
            int takvimGunu = (int)(bit.Date - bas.Date).TotalDays;
            if (ddBaslangic != "" && takvimGunu <= ddGun)
                return;
            int islemGunu = 0;
            for (int k = ddBasIndex + 1; k <= bitisIndex; k++)
                if (data[k].DateTime.Date != data[k - 1].DateTime.Date) islemGunu++;
            ddGun = takvimGunu;
            ddIslemGunu = islemGunu;
            ddBaslangic = bas.ToString("yyyy.MM.dd");
            ddBitis = devamEdiyor ? "devam ediyor" : bit.ToString("yyyy.MM.dd");
        }
        for (int i = 1; i < n; i++)
        {
            double b = bakiyeList[i];
            if (b >= tepe)
            {
                if (ddBasIndex >= 0)
                {
                    SureyiDegerlendir(i, devamEdiyor: false);
                    ddBasIndex = -1;
                }
                tepe = b;
            }
            else if (ddBasIndex < 0)
            {
                ddBasIndex = i - 1;
            }
        }
        if (ddBasIndex >= 0)
            SureyiDegerlendir(n - 1, devamEdiyor: true);

        return (enKotuGun, enKotuGunTarih, gunBasina, karliGunOrani, ddGun, ddIslemGunu, ddBaslangic, ddBitis);
    }

    private void Hesapla(int secilenBarNumarasi)
    {
        int firstBarIndex = 0;
        int lastBarIndex  = Data.Bars.Count - 1;
        ToplamBarSayisi   = Data.Bars.Count;

        this.SecilenBarNumarasi = secilenBarNumarasi;
        if (this.SecilenBarNumarasi < firstBarIndex) {
            this.SecilenBarNumarasi = firstBarIndex;
        }
        else if (this.SecilenBarNumarasi > lastBarIndex) {
            this.SecilenBarNumarasi = lastBarIndex;
        }

        IlkBarTarihSaati        = Data.Bars[firstBarIndex].DateTime.ToString("yyyy.MM.dd HH:mm:ss");
        IlkBarTarihi            = Data.Bars[firstBarIndex].DateTime.ToString("yyyy.MM.dd");
        IlkBarSaati             = Data.Bars[firstBarIndex].DateTime.ToString("HH:mm:ss");

        SonBarTarihSaati        = Data.Bars[lastBarIndex].DateTime.ToString("yyyy.MM.dd HH:mm:ss");
        SonBarTarihi            = Data.Bars[lastBarIndex].DateTime.ToString("yyyy.MM.dd");
        SonBarSaati             = Data.Bars[lastBarIndex].DateTime.ToString("HH:mm:ss");

        SecilenBarTarihSaati    = Data.Bars[this.SecilenBarNumarasi].DateTime.ToString("yyyy.MM.dd HH:mm:ss");
        SecilenBarTarihi        = Data.Bars[this.SecilenBarNumarasi].DateTime.ToString("yyyy.MM.dd");
        SecilenBarSaati         = Data.Bars[this.SecilenBarNumarasi].DateTime.ToString("HH:mm:ss");

        SecilenBarAcilisFiyati  = Data.Bars[this.SecilenBarNumarasi].Open;
        SecilenBarYuksekFiyati  = Data.Bars[this.SecilenBarNumarasi].High;
        SecilenBarDusukFiyati   = Data.Bars[this.SecilenBarNumarasi].Low;
        SecilenBarKapanisFiyati = Data.Bars[this.SecilenBarNumarasi].Close;

        SonBarAcilisFiyati      = Data.Bars[lastBarIndex].Open;
        SonBarYuksekFiyati      = Data.Bars[lastBarIndex].High;
        SonBarDusukFiyati       = Data.Bars[lastBarIndex].Low;
        SonBarKapanisFiyati     = Data.Bars[lastBarIndex].Close;
        SonBarIndex             = lastBarIndex;

        DateTime firstDate      = Data.Bars[0].DateTime.Date;
        TimeSpan elapsed        = Data.Bars[lastBarIndex].DateTime - firstDate;
        double sureDakika       = elapsed.TotalMinutes;
        double sureSaat         = elapsed.TotalHours;
        int sureGun             = elapsed.Days;
        double sureAy           = sureGun / 30.4;
        double sureHafta        = sureGun / 7.0;

        ToplamGecenSureAy       = sureAy;
        ToplamGecenSureHafta    = sureHafta;
        ToplamGecenSureGun      = sureGun;
        ToplamGecenSureSaat     = (int)sureSaat;
        ToplamGecenSureDakika   = (int)sureDakika;
        OrtAylikIslemSayisi     = ToplamGecenSureAy > 0 ? 1.0 * IslemSayisi / ToplamGecenSureAy : 0;
        OrtHaftalikIslemSayisi  = ToplamGecenSureHafta > 0 ? 1.0 * IslemSayisi / ToplamGecenSureHafta : 0;
        OrtGunlukIslemSayisi    = ToplamGecenSureGun > 0 ? 1.0 * IslemSayisi / ToplamGecenSureGun : 0;
        OrtSaatlikIslemSayisi   = ToplamGecenSureSaat > 0 ? 1.0 * IslemSayisi / ToplamGecenSureSaat : 0;

        HesaplaIslemGunuKapsami();
        HesaplaIslemIciZarar();
        HesaplaDonemselGetiriler();
        HesaplaGunlukSonuclarVeDDSuresi();

        var maxDDPuan           = CalculateMaxDD(Lists.GrossBalancePointsList, IlkBakiyePuan);
        var maxDDFiyat          = CalculateMaxDD(Lists.GrossEquityAmountList, IlkBakiyeFiyat);
        var maxDDNet            = CalculateMaxDD(Lists.NetEquityAmountList, IlkBakiyeFiyat);

        GetiriMaxDDPuan         = maxDDPuan.maxDDYuzde;
        GetiriMaxDDPuanTarih    = maxDDPuan.maxDDTarih;
        GetiriMaxKayipPuan      = maxDDPuan.maxDD;

        GetiriMaxDD             = maxDDFiyat.maxDDYuzde;
        GetiriMaxDDTarih        = maxDDFiyat.maxDDTarih;
        GetiriMaxKayip          = maxDDFiyat.maxDD;

        GetiriMaxDDNet          = maxDDNet.maxDDYuzde;
        GetiriMaxDDNetTarih     = maxDDNet.maxDDTarih;
        GetiriMaxKayipNet       = maxDDNet.maxDD;

        MaxKarPuan              = 0.0;
        MaxZararPuan            = 0.0;
        MinBakiyePuan           = IlkBakiyePuan;
        MaxBakiyePuan           = IlkBakiyePuan;

        MaxKarFiyat             = 0.0;
        MaxZararFiyat           = 0.0;
        MinBakiyeFiyat          = IlkBakiyeFiyat;
        MaxBakiyeFiyat          = IlkBakiyeFiyat;

        MaxKarFiyatNet          = 0.0;
        MaxZararFiyatNet        = 0.0;
        MinBakiyeFiyatNet       = IlkBakiyeFiyat;
        MaxBakiyeFiyatNet       = IlkBakiyeFiyat;

        KomisyonFiyat = lastBarIndex >= 0 ? Lists.TotalCommissionAmountList[lastBarIndex] : 0.0;
        KomisyonBrutKarPayiYuzde = GetiriFiyat > 0 ? 100.0 * KomisyonFiyat / GetiriFiyat : -1.0;

        for (int i = 0; i < Data.Bars.Count; i++)
        {
            if (Lists.GrossUnrealizedProfitPointsList[i] > MaxKarPuan)
            {
                MaxKarPuan = Lists.GrossUnrealizedProfitPointsList[i];
                MaxKarPuanIndex = i;
            }
            if (Lists.GrossUnrealizedProfitPointsList[i] < MaxZararPuan)
            {
                MaxZararPuan = Lists.GrossUnrealizedProfitPointsList[i];
                MaxZararPuanIndex = i;
            }

            if (Lists.GrossBalancePointsList[i] < MinBakiyePuan)
            {
                MinBakiyePuan = Lists.GrossBalancePointsList[i];
                MinBakiyePuanIndex = i;
            }
            if (Lists.GrossBalancePointsList[i] > MaxBakiyePuan)
            {
                MaxBakiyePuan = Lists.GrossBalancePointsList[i];
                MaxBakiyePuanIndex = i;
            }

            if (Lists.GrossUnrealizedProfitAmountList[i] > MaxKarFiyat)
            {
                MaxKarFiyat = Lists.GrossUnrealizedProfitAmountList[i];
                MaxKarFiyatIndex = i;
            }
            if (Lists.GrossUnrealizedProfitAmountList[i] < MaxZararFiyat)
            {
                MaxZararFiyat = Lists.GrossUnrealizedProfitAmountList[i];
                MaxZararFiyatIndex = i;
            }

            if (Lists.GrossEquityAmountList[i] < MinBakiyeFiyat)
            {
                MinBakiyeFiyat = Lists.GrossEquityAmountList[i];
                MinBakiyeFiyatIndex = i;
            }
            if (Lists.GrossEquityAmountList[i] > MaxBakiyeFiyat)
            {
                MaxBakiyeFiyat = Lists.GrossEquityAmountList[i];
                MaxBakiyeFiyatIndex = i;
            }

            double karZararFiyatNet = Lists.NetUnrealizedProfitAmountList[i];

            if (karZararFiyatNet > MaxKarFiyatNet)
            {
                MaxKarFiyatNet = karZararFiyatNet;
            }
            if (karZararFiyatNet < MaxZararFiyatNet)
            {
                MaxZararFiyatNet = karZararFiyatNet;
            }

            if (Lists.NetEquityAmountList[i] < MinBakiyeFiyatNet)
            {
                MinBakiyeFiyatNet = Lists.NetEquityAmountList[i];
                MinBakiyeFiyatNetIndex = i;
            }
            if (Lists.NetEquityAmountList[i] > MaxBakiyeFiyatNet)
            {
                MaxBakiyeFiyatNet = Lists.NetEquityAmountList[i];
                MaxBakiyeFiyatNetIndex = i;
            }
        }

        var profitFactors      = CalculateProfitFactors();
        ProfitFactorPuan       = profitFactors.profitFactorPuan;
        ProfitFactor           = profitFactors.profitFactorFiyat;
        ProfitFactorNet        = profitFactors.profitFactorNet;

        KarliIslemOrani = Trader.Statistics.All.GrossWinRate ?? 0;

        MinBakiyePuanYuzde     = IlkBakiyePuan != 0 ? (MinBakiyePuan - IlkBakiyePuan) * 100.0 / IlkBakiyePuan : 0;
        MaxBakiyePuanYuzde     = IlkBakiyePuan != 0 ? (MaxBakiyePuan - IlkBakiyePuan) * 100.0 / IlkBakiyePuan : 0;
        MinBakiyeFiyatYuzde    = IlkBakiyeFiyat != 0 ? (MinBakiyeFiyat - IlkBakiyeFiyat) * 100.0 / IlkBakiyeFiyat : 0;
        MaxBakiyeFiyatYuzde    = IlkBakiyeFiyat != 0 ? (MaxBakiyeFiyat - IlkBakiyeFiyat) * 100.0 / IlkBakiyeFiyat : 0;
        MinBakiyeFiyatNetYuzde = IlkBakiyeFiyat != 0 ? (MinBakiyeFiyatNet - IlkBakiyeFiyat) * 100.0 / IlkBakiyeFiyat : 0;
        MaxBakiyeFiyatNetYuzde = IlkBakiyeFiyat != 0 ? (MaxBakiyeFiyatNet - IlkBakiyeFiyat) * 100.0 / IlkBakiyeFiyat : 0;

        KomisyonFiyatYuzde     = GetiriFiyatYuzde - GetiriFiyatYuzdeNet;

        ScoreFiyatNet = GetiriMaxDDNet != 0 ? GetiriFiyatYuzdeNet / GetiriMaxDDNet : 0;
        ScoreFiyat    = GetiriMaxDD     != 0 ? GetiriFiyatYuzde    / GetiriMaxDD     : 0;
        ScorePuan     = GetiriMaxDDPuan != 0 ? GetiriPuanYuzde     / GetiriMaxDDPuan : 0;

        AssignToMap();

        StatisticsMap["MarketGroup"] = Trader.MarketGroup;
        StatisticsMap["MarketType"] = Trader.MarketType;
        StatisticsMap["Currency"] = Trader.TradeParams.Currency;
        StatisticsMap["ExecutionMode"] = Trader.TradeParams.ExecutionMode.ToString();
        StatisticsMap["Unit"] = Trader.Unit.ToString();
        StatisticsMap["OpenPositions"] = Trader.IsOpen ? "1" : "0";
        StatisticsMap["ClosedTrades"] = Trader.TradeHistory.Count.ToString(CultureInfo.InvariantCulture);
        StatisticsMap["GrossMaxDrawdownAmount"] = F(Lists.MaxDrawdownAmount, "0.##########");
        StatisticsMap["GrossMaxDrawdownPercent"] = F(Lists.MaxDrawdownPercent, "0.##########");
        AddMetrics();
        StatisticsMap[SEPARATOR + "LastBar"] = "";
        foreach (var column in RunColumns())
            StatisticsMap["LastBar." + column.Name] = column.Read(Last);
        AssignToMapMinimal();

        }

    private (double maxDDYuzde, double maxDD, string maxDDTarih) CalculateMaxDD(IReadOnlyList<double> bakiyeList, double ilkBakiye)
    {
        if (Data.Bars == null || bakiyeList == null)
        {
            return (0.0, 0.0, "");
        }

        int count = Math.Min(Data.Bars.Count, bakiyeList.Count);
        if (count <= 0)
        {
            return (0.0, 0.0, "");
        }

        double maxBakiye = ilkBakiye;
        double maxDD = 0.0;
        double maxDDYuzde = 0.0;
        string maxDDTarih = "";

        for (int i = 0; i < count; i++)
        {
            double mevcutBakiye = bakiyeList[i];

            if (mevcutBakiye > maxBakiye)
            {
                maxBakiye = mevcutBakiye;
            }

            double drawdown = maxBakiye - mevcutBakiye;
            double drawdownYuzde = maxBakiye > 0 ? (drawdown / maxBakiye) * 100.0 : 0.0;

            if (drawdownYuzde > maxDDYuzde)
            {
                maxDDYuzde = drawdownYuzde;
                maxDD = drawdown;
                maxDDTarih = Data.Bars[i].DateTime.ToString("yyyy.MM.dd HH:mm:ss");
            }
        }

        return (maxDDYuzde, maxDD, maxDDTarih);
    }

    private static double CalculateProfitFactor(double toplamKar, double toplamZarar)
    {
        return Math.Abs(toplamZarar) > 0 ? toplamKar / Math.Abs(toplamZarar) : 0.0;
    }

    private (double profitFactorFiyat, double profitFactorPuan, double profitFactorNet) CalculateProfitFactors()
    {
        double toplamKarFiyat      = 0.0;
        double toplamZararFiyat    = 0.0;
        double toplamKarPuan       = 0.0;
        double toplamZararPuan     = 0.0;
        double toplamKarFiyatNet   = 0.0;
        double toplamZararFiyatNet = 0.0;

        int count = Math.Min(
            Math.Min(Lists.GrossEquityAmountList.Count, Lists.GrossBalancePointsList.Count),
            Lists.NetEquityAmountList.Count
        );

        for (int i = 1; i < count; i++)
        {

            double deltaFiyat = Lists.GrossEquityAmountList[i] - Lists.GrossEquityAmountList[i - 1];
            if (deltaFiyat >= 0) toplamKarFiyat   += deltaFiyat;
            else                 toplamZararFiyat += deltaFiyat;

            double deltaPuan = Lists.GrossBalancePointsList[i] - Lists.GrossBalancePointsList[i - 1];
            if (deltaPuan >= 0) toplamKarPuan   += deltaPuan;
            else                toplamZararPuan += deltaPuan;

            double deltaFiyatNet = Lists.NetEquityAmountList[i] - Lists.NetEquityAmountList[i - 1];
            if (deltaFiyatNet >= 0) toplamKarFiyatNet   += deltaFiyatNet;
            else                    toplamZararFiyatNet += deltaFiyatNet;
        }

        double profitFactorFiyat = CalculateProfitFactor(toplamKarFiyat,    toplamZararFiyat);
        double profitFactorPuan  = CalculateProfitFactor(toplamKarPuan,     toplamZararPuan);
        double profitFactorNet   = CalculateProfitFactor(toplamKarFiyatNet, toplamZararFiyatNet);

        return (profitFactorFiyat, profitFactorPuan, profitFactorNet);
    }

    private void AssignToMap()
    {
        int keyId = 0;

        StatisticsMap.Clear();

        void Add(string key, object value, string format = "")
        {
            if (value == null || (value is string s && string.IsNullOrEmpty(s)))
            {
                StatisticsMap[key] = "...";
                return;
            }
            StatisticsMap[key] = string.IsNullOrEmpty(format) ? string.Format(CultureInfo.InvariantCulture, "{0}", value) : string.Format(CultureInfo.InvariantCulture, "{0:" + format + "}", value);
        }

        Add("TraderId", Id);
        Add("TraderName", Name);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("SymbolName", GrafikSembol);
        Add("SymbolPeriod", GrafikPeriyot);
        Add("SystemId", SistemId);
        Add("SystemName", SistemName);
        Add("StrategyId", StrategyId);
        Add("StrategyName", StrategyName);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("LastExecutionId", LastExecutionId);
        Add("LastExecutionTime", LastExecutionTime);
        Add("LastExecutionTimeStart", LastExecutionTimeStart);
        Add("LastExecutionTimeStop", LastExecutionTimeStop);
        Add("LastExecutionTimeInMSec", LastExecutionTimeInMSec);
        Add("LastResetTime", LastResetTime);
        Add("LastStatisticsCalculationTime", LastStatisticsCalculationTime);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("ToplamBarSayisi", ToplamBarSayisi);
        Add("SecilenBarNumarasi", SecilenBarNumarasi);
        Add("SecilenBarTarihSaati", SecilenBarTarihSaati);
        Add("SecilenBarTarihi", SecilenBarTarihi);
        Add("SecilenBarSaati", SecilenBarSaati);
        Add("SecilenBarAcilisFiyati", SecilenBarAcilisFiyati, "0.0000######");
        Add("SecilenBarYuksekFiyati", SecilenBarYuksekFiyati, "0.0000######");
        Add("SecilenBarDusukFiyati", SecilenBarDusukFiyati, "0.0000######");
        Add("SecilenBarKapanisFiyati", SecilenBarKapanisFiyati, "0.0000######");

        Add("IlkBarTarihSaati", IlkBarTarihSaati);
        Add("IlkBarTarihi", IlkBarTarihi);
        Add("IlkBarSaati", IlkBarSaati);

        Add("SonBarTarihSaati", SonBarTarihSaati);
        Add("SonBarTarihi", SonBarTarihi);
        Add("SonBarSaati", SonBarSaati);

        Add("IlkBarIndex", IlkBarIndex);
        Add("SonBarIndex", SonBarIndex);
        Add("SonBarAcilisFiyati", SonBarAcilisFiyati, "0.0000######");
        Add("SonBarYuksekFiyati", SonBarYuksekFiyati, "0.0000######");
        Add("SonBarDusukFiyati", SonBarDusukFiyati, "0.0000######");
        Add("SonBarKapanisFiyati", SonBarKapanisFiyati, "0.0000######");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("ToplamGecenSureAy", ToplamGecenSureAy, "F1");
        Add("ToplamGecenSureHafta", ToplamGecenSureHafta, "F1");
        Add("ToplamGecenSureGun", ToplamGecenSureGun);
        Add("ToplamGecenSureSaat", ToplamGecenSureSaat);
        Add("ToplamGecenSureDakika", ToplamGecenSureDakika);
        Add("OrtAylikIslemSayisi", OrtAylikIslemSayisi, "F2");
        Add("OrtHaftalikIslemSayisi", OrtHaftalikIslemSayisi, "F2");
        Add("OrtGunlukIslemSayisi", OrtGunlukIslemSayisi, "F2");
        Add("OrtSaatlikIslemSayisi", OrtSaatlikIslemSayisi, "F2");
        Add("ToplamIslemGunuSayisi", ToplamIslemGunuSayisi);
        Add("IslemYapilanGunSayisi", IslemYapilanGunSayisi);
        Add("IslemsizGunSayisi", IslemsizGunSayisi);
        Add("EnUzunIslemsizGunSerisi", EnUzunIslemsizGunSerisi);
        Add("EnUzunIslemsizGunSerisiBaslangic", EnUzunIslemsizGunSerisiBaslangic);
        Add("IslemYapilanGunOrani", IslemYapilanGunOrani, "F2");
        Add("GirisSayisi", GirisSayisi);
        Add("OrtIslemGunuBasinaGiris", OrtIslemGunuBasinaGiris, "F2");
        Add("IslemIciMaxZararPuanOrt", IslemIciMaxZararPuanOrt, "F2");
        Add("IslemIciMaxZararPuanP95", IslemIciMaxZararPuanP95, "F2");
        Add("IslemIciMaxZararPuanEnKotu", IslemIciMaxZararPuanEnKotu, "F2");
        Add("IslemIciMaxZararYuzdeOrt", IslemIciMaxZararYuzdeOrt, "F3");
        Add("IslemIciMaxZararYuzdeP95", IslemIciMaxZararYuzdeP95, "F3");
        Add("IslemIciMaxZararYuzdeEnKotu", IslemIciMaxZararYuzdeEnKotu, "F3");
        Add("IslemIciZararYuzde1AsanSayisi", IslemIciZararYuzde1AsanSayisi);
        Add("IslemIciZararYuzde2AsanSayisi", IslemIciZararYuzde2AsanSayisi);
        Add("KomisyonBrutKarPayiYuzde", KomisyonBrutKarPayiYuzde, "F2");
        Add("EnKotuGunNet", EnKotuGunNet, "F2");
        Add("EnKotuGunNetTarih", EnKotuGunNetTarih);
        Add("EnKotuGunBrut", EnKotuGunBrut, "F2");
        Add("EnKotuGunBrutTarih", EnKotuGunBrutTarih);
        Add("IslemGunuBasinaNetGetiri", IslemGunuBasinaNetGetiri, "F2");
        Add("IslemGunuBasinaBrutGetiri", IslemGunuBasinaBrutGetiri, "F2");
        Add("KarliGunOraniNet", KarliGunOraniNet, "F2");
        Add("KarliGunOraniBrut", KarliGunOraniBrut, "F2");
        Add("EnUzunDDSuresiGunNet", EnUzunDDSuresiGunNet);
        Add("EnUzunDDSuresiIslemGunuNet", EnUzunDDSuresiIslemGunuNet);
        Add("EnUzunDDBaslangicNet", EnUzunDDBaslangicNet);
        Add("EnUzunDDBitisNet", EnUzunDDBitisNet);
        Add("EnUzunDDSuresiGunBrut", EnUzunDDSuresiGunBrut);
        Add("EnUzunDDSuresiIslemGunuBrut", EnUzunDDSuresiIslemGunuBrut);
        Add("EnUzunDDBaslangicBrut", EnUzunDDBaslangicBrut);
        Add("EnUzunDDBitisBrut", EnUzunDDBitisBrut);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("IlkBakiyeFiyat", IlkBakiyeFiyat, "F2");
        Add("IlkBakiyePuan", IlkBakiyePuan, "F2");
        Add("BakiyeFiyat", BakiyeFiyat, "F2");
        Add("BakiyePuan", BakiyePuan, "F2");
        Add("GetiriFiyat", GetiriFiyat, "F2");
        Add("GetiriPuan", GetiriPuan, "F2");
        Add("GetiriFiyatYuzde", GetiriFiyatYuzde, "F2");
        Add("GetiriPuanYuzde", GetiriPuanYuzde, "F2");
        Add("BakiyeFiyatNet", BakiyeFiyatNet, "F2");
        Add("BakiyePuanNet", BakiyePuanNet, "F2");
        Add("GetiriFiyatNet", GetiriFiyatNet, "F2");
        Add("GetiriPuanNet", GetiriPuanNet, "F2");
        Add("GetiriFiyatYuzdeNet", GetiriFiyatYuzdeNet, "F2");
        Add("GetiriPuanYuzdeNet", GetiriPuanYuzdeNet, "F2");
        Add("GetiriFiyatTipi", "N/A");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("MinBakiyeFiyat", MinBakiyeFiyat, "F2");
        Add("MaxBakiyeFiyat", MaxBakiyeFiyat, "F2");
        Add("MinBakiyePuan", MinBakiyePuan, "F2");
        Add("MaxBakiyePuan", MaxBakiyePuan, "F2");
        Add("MinBakiyeFiyatYuzde", MinBakiyeFiyatYuzde, "F2");
        Add("MaxBakiyeFiyatYuzde", MaxBakiyeFiyatYuzde, "F2");
        Add("MinBakiyePuanYuzde", MinBakiyePuanYuzde, "F2");
        Add("MaxBakiyePuanYuzde", MaxBakiyePuanYuzde, "F2");
        Add("MinBakiyeFiyatIndex", MinBakiyeFiyatIndex);
        Add("MaxBakiyeFiyatIndex", MaxBakiyeFiyatIndex);
        Add("MinBakiyePuanIndex", MinBakiyePuanIndex);
        Add("MaxBakiyePuanIndex", MaxBakiyePuanIndex);
        Add("MinBakiyeFiyatNet", MinBakiyeFiyatNet, "F2");
        Add("MaxBakiyeFiyatNet", MaxBakiyeFiyatNet, "F2");
        Add("MinBakiyeFiyatNetIndex", MinBakiyeFiyatNetIndex);
        Add("MaxBakiyeFiyatNetIndex", MaxBakiyeFiyatNetIndex);
        Add("MinBakiyeFiyatNetYuzde", MinBakiyeFiyatNetYuzde, "F2");
        Add("MaxBakiyeFiyatNetYuzde", MaxBakiyeFiyatNetYuzde, "F2");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("IslemSayisi", IslemSayisi);
        Add("AlisSayisi", AlisSayisi);
        Add("SatisSayisi", SatisSayisi);
        Add("FlatSayisi", FlatSayisi);
        Add("PassSayisi", PassSayisi);
        Add("KarAlSayisi", KarAlSayisi);
        Add("ZararKesSayisi", ZararKesSayisi);
        Add("KazandiranIslemSayisi", KazandiranIslemSayisi);
        Add("KaybettirenIslemSayisi", KaybettirenIslemSayisi);
        Add("NotrIslemSayisi", NotrIslemSayisi);
        Add("KazandiranAlisSayisi", KazandiranAlisSayisi);
        Add("KaybettirenAlisSayisi", KaybettirenAlisSayisi);
        Add("NotrAlisSayisi", NotrAlisSayisi);
        Add("KazandiranSatisSayisi", KazandiranSatisSayisi);
        Add("KaybettirenSatisSayisi", KaybettirenSatisSayisi);
        Add("NotrSatisSayisi", NotrSatisSayisi);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("AlKomutSayisi", AlKomutSayisi);
        Add("SatKomutSayisi", SatKomutSayisi);
        Add("PasGecKomutSayisi", PasGecKomutSayisi);
        Add("KarAlKomutSayisi", KarAlKomutSayisi);
        Add("ZararKesKomutSayisi", ZararKesKomutSayisi);
        Add("FlatOlKomutSayisi", FlatOlKomutSayisi);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("KomisyonIslemSayisi", KomisyonIslemSayisi);
        Add("KomisyonVarlikAdedSayisi", KomisyonVarlikAdedSayisi, "F2");
        Add("KomisyonVarlikAdedSayisiMicro", KomisyonVarlikAdedSayisiMicro, "F4");
        Add("KomisyonCarpan", KomisyonCarpan, "F4");
        Add("KomisyonFiyat", KomisyonFiyat, "F2");
        Add("KomisyonFiyatYuzde", KomisyonFiyatYuzde, "F4");
        Add("KomisyonuDahilEt", KomisyonuDahilEt);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("KarZararFiyat", KarZararFiyat, "F2");
        Add("KarZararFiyatYuzde", KarZararFiyatYuzde, "F2");
        Add("KarZararPuan", KarZararPuan, "0.0000######");
        Add("ToplamKarFiyat", ToplamKarFiyat, "F2");
        Add("ToplamZararFiyat", ToplamZararFiyat, "F2");
        Add("NetKarFiyat", NetKarFiyat, "F2");
        Add("ToplamKarPuan", ToplamKarPuan, "0.0000######");
        Add("ToplamZararPuan", ToplamZararPuan, "0.0000######");
        Add("NetKarPuan", NetKarPuan, "0.0000######");
        Add("MaxKarFiyat", MaxKarFiyat, "F2");
        Add("MaxZararFiyat", MaxZararFiyat, "F2");
        Add("MaxKarFiyatNet", MaxKarFiyatNet, "F2");
        Add("MaxZararFiyatNet", MaxZararFiyatNet, "F2");
        Add("MaxKarPuan", MaxKarPuan, "0.0000######");
        Add("MaxZararPuan", MaxZararPuan, "0.0000######");
        Add("MaxKarFiyatIndex", MaxKarFiyatIndex);
        Add("MaxZararFiyatIndex", MaxZararFiyatIndex);
        Add("MaxKarPuanIndex", MaxKarPuanIndex);
        Add("MaxZararPuanIndex", MaxZararPuanIndex);
        Add("KardaBarSayisi", KardaBarSayisi);
        Add("ZarardaBarSayisi", ZarardaBarSayisi);
        Add("KarliIslemOrani", KarliIslemOrani, "F2");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("GetiriMaxDDPuan", GetiriMaxDDPuan, "F2");
        Add("GetiriMaxDDPuanTarih", GetiriMaxDDPuanTarih);
        Add("GetiriMaxKayipPuan", GetiriMaxKayipPuan, "F2");
        Add("GetiriMaxDD", GetiriMaxDD, "F2");
        Add("GetiriMaxDDTarih", GetiriMaxDDTarih);
        Add("GetiriMaxKayip", GetiriMaxKayip, "F2");
        Add("GetiriMaxDDNet", GetiriMaxDDNet, "F2");
        Add("GetiriMaxDDNetTarih", GetiriMaxDDNetTarih);
        Add("GetiriMaxKayipNet", GetiriMaxKayipNet, "F2");
        Add("ProfitFactorPuan", ProfitFactorPuan, "F2");
        Add("ProfitFactor", ProfitFactor, "F2");
        Add("ProfitFactorNet", ProfitFactorNet, "F2");
        Add("ProfitFactorSistem", "N/A");
        Add("ScoreFiyatNet", ScoreFiyatNet, "F2");
        Add("ScoreFiyat", ScoreFiyat, "F2");
        Add("ScorePuan", ScorePuan, "F2");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("Sinyal", Sinyal);
        Add("SonYon", SonYon);
        Add("PrevYon", PrevYon);
        Add("SonFiyat", SonFiyat, "0.0000######");
        Add("SonAFiyat", SonAFiyat, "0.0000######");
        Add("SonSFiyat", SonSFiyat, "0.0000######");
        Add("SonFFiyat", SonFFiyat, "0.0000######");
        Add("SonPFiyat", SonPFiyat, "0.0000######");
        Add("PrevFiyat", PrevFiyat, "0.0000######");
        Add("SonBarNo", SonBarNo);
        Add("SonABarNo", SonABarNo);
        Add("SonSBarNo", SonSBarNo);
        Add("EmirKomut", EmirKomut);
        Add("EmirStatus", EmirStatus);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("HisseSayisi", HisseSayisi, "F2");
        Add("KontratSayisi", KontratSayisi, "F2");
        Add("VarlikAdedCarpani", VarlikAdedCarpani, "F2");
        Add("VarlikAdedSayisi", VarlikAdedSayisi, "F2");
        Add("VarlikAdedSayisiMicro", VarlikAdedSayisiMicro, "F4");
        Add("SonVarlikAdedSayisi", SonVarlikAdedSayisi, "F2");
        Add("SonVarlikAdedSayisiMicro", SonVarlikAdedSayisiMicro, "F4");
        Add("KaymaMiktari", KaymaMiktari, "F4");
        Add("KaymayiDahilEt", KaymayiDahilEt);

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("MicroLotSizeEnabled", MicroLotSizeEnabled);
        Add("PyramidingEnabled", PyramidingEnabled);
        Add("MaxPositionSizeEnabled", MaxPositionSizeEnabled);
        Add("MaxPositionSize", MaxPositionSize, "F4");
        Add("MaxPositionSizeMicro", MaxPositionSizeMicro, "F4");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("GetiriPuanBuAy", GetiriPuanBuAy, "F2");
        Add("GetiriPuanAy1", GetiriPuanAy1, "F2");
        Add("GetiriPuanAy2", GetiriPuanAy2, "F2");
        Add("GetiriPuanAy3", GetiriPuanAy3, "F2");
        Add("GetiriPuanAy4", GetiriPuanAy4, "F2");
        Add("GetiriPuanAy5", GetiriPuanAy5, "F2");
        Add("GetiriPuanBuHafta", GetiriPuanBuHafta, "F2");
        Add("GetiriPuanHafta1", GetiriPuanHafta1, "F2");
        Add("GetiriPuanHafta2", GetiriPuanHafta2, "F2");
        Add("GetiriPuanHafta3", GetiriPuanHafta3, "F2");
        Add("GetiriPuanHafta4", GetiriPuanHafta4, "F2");
        Add("GetiriPuanHafta5", GetiriPuanHafta5, "F2");
        Add("GetiriPuanBuGun", GetiriPuanBuGun, "F2");
        Add("GetiriPuanGun1", GetiriPuanGun1, "F2");
        Add("GetiriPuanGun2", GetiriPuanGun2, "F2");
        Add("GetiriPuanGun3", GetiriPuanGun3, "F2");
        Add("GetiriPuanGun4", GetiriPuanGun4, "F2");
        Add("GetiriPuanGun5", GetiriPuanGun5, "F2");
        Add("GetiriPuanBuSaat", GetiriPuanBuSaat, "F2");
        Add("GetiriPuanSaat1", GetiriPuanSaat1, "F2");
        Add("GetiriPuanSaat2", GetiriPuanSaat2, "F2");
        Add("GetiriPuanSaat3", GetiriPuanSaat3, "F2");
        Add("GetiriPuanSaat4", GetiriPuanSaat4, "F2");
        Add("GetiriPuanSaat5", GetiriPuanSaat5, "F2");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("GetiriFiyatBuAy", GetiriFiyatBuAy, "F2");
        Add("GetiriFiyatAy1", GetiriFiyatAy1, "F2");
        Add("GetiriFiyatAy2", GetiriFiyatAy2, "F2");
        Add("GetiriFiyatAy3", GetiriFiyatAy3, "F2");
        Add("GetiriFiyatAy4", GetiriFiyatAy4, "F2");
        Add("GetiriFiyatAy5", GetiriFiyatAy5, "F2");
        Add("GetiriFiyatBuHafta", GetiriFiyatBuHafta, "F2");
        Add("GetiriFiyatHafta1", GetiriFiyatHafta1, "F2");
        Add("GetiriFiyatHafta2", GetiriFiyatHafta2, "F2");
        Add("GetiriFiyatHafta3", GetiriFiyatHafta3, "F2");
        Add("GetiriFiyatHafta4", GetiriFiyatHafta4, "F2");
        Add("GetiriFiyatHafta5", GetiriFiyatHafta5, "F2");
        Add("GetiriFiyatBuGun", GetiriFiyatBuGun, "F2");
        Add("GetiriFiyatGun1", GetiriFiyatGun1, "F2");
        Add("GetiriFiyatGun2", GetiriFiyatGun2, "F2");
        Add("GetiriFiyatGun3", GetiriFiyatGun3, "F2");
        Add("GetiriFiyatGun4", GetiriFiyatGun4, "F2");
        Add("GetiriFiyatGun5", GetiriFiyatGun5, "F2");
        Add("GetiriFiyatBuSaat", GetiriFiyatBuSaat, "F2");
        Add("GetiriFiyatSaat1", GetiriFiyatSaat1, "F2");
        Add("GetiriFiyatSaat2", GetiriFiyatSaat2, "F2");
        Add("GetiriFiyatSaat3", GetiriFiyatSaat3, "F2");
        Add("GetiriFiyatSaat4", GetiriFiyatSaat4, "F2");
        Add("GetiriFiyatSaat5", GetiriFiyatSaat5, "F2");

        StatisticsMap[SEPARATOR + keyId++.ToString()] = "";

        Add("GetiriFiyatNetBuAy", GetiriFiyatNetBuAy, "F2");
        Add("GetiriFiyatNetAy1", GetiriFiyatNetAy1, "F2");
        Add("GetiriFiyatNetAy2", GetiriFiyatNetAy2, "F2");
        Add("GetiriFiyatNetAy3", GetiriFiyatNetAy3, "F2");
        Add("GetiriFiyatNetAy4", GetiriFiyatNetAy4, "F2");
        Add("GetiriFiyatNetAy5", GetiriFiyatNetAy5, "F2");
        Add("GetiriFiyatNetBuHafta", GetiriFiyatNetBuHafta, "F2");
        Add("GetiriFiyatNetHafta1", GetiriFiyatNetHafta1, "F2");
        Add("GetiriFiyatNetHafta2", GetiriFiyatNetHafta2, "F2");
        Add("GetiriFiyatNetHafta3", GetiriFiyatNetHafta3, "F2");
        Add("GetiriFiyatNetHafta4", GetiriFiyatNetHafta4, "F2");
        Add("GetiriFiyatNetHafta5", GetiriFiyatNetHafta5, "F2");
        Add("GetiriFiyatNetBuGun", GetiriFiyatNetBuGun, "F2");
        Add("GetiriFiyatNetGun1", GetiriFiyatNetGun1, "F2");
        Add("GetiriFiyatNetGun2", GetiriFiyatNetGun2, "F2");
        Add("GetiriFiyatNetGun3", GetiriFiyatNetGun3, "F2");
        Add("GetiriFiyatNetGun4", GetiriFiyatNetGun4, "F2");
        Add("GetiriFiyatNetGun5", GetiriFiyatNetGun5, "F2");
        Add("GetiriFiyatNetBuSaat", GetiriFiyatNetBuSaat, "F2");
        Add("GetiriFiyatNetSaat1", GetiriFiyatNetSaat1, "F2");
        Add("GetiriFiyatNetSaat2", GetiriFiyatNetSaat2, "F2");
        Add("GetiriFiyatNetSaat3", GetiriFiyatNetSaat3, "F2");
        Add("GetiriFiyatNetSaat4", GetiriFiyatNetSaat4, "F2");
        Add("GetiriFiyatNetSaat5", GetiriFiyatNetSaat5, "F2");
    }
    private void AssignToMapMinimal()
    {
        string[] groups =
        [
            "TraderId;TraderName",
            "SymbolName;SymbolPeriod;SystemId;SystemName;StrategyId;StrategyName",
            "LastExecutionId;LastExecutionTime;LastExecutionTimeStart;LastExecutionTimeStop;LastExecutionTimeInMSec;LastResetTime;LastStatisticsCalculationTime",
            "ToplamBarSayisi;IlkBarTarihSaati;IlkBarTarihi;IlkBarSaati;SonBarTarihSaati;SonBarTarihi;SonBarSaati;IlkBarIndex;SonBarIndex",
            "ToplamGecenSureAy;ToplamGecenSureHafta;ToplamGecenSureGun;ToplamGecenSureSaat;ToplamGecenSureDakika;OrtAylikIslemSayisi;OrtHaftalikIslemSayisi;OrtGunlukIslemSayisi;OrtSaatlikIslemSayisi;IslemYapilanGunOrani;EnUzunIslemsizGunSerisi;OrtIslemGunuBasinaGiris;IslemIciMaxZararYuzdeP95;IslemIciMaxZararYuzdeEnKotu;KomisyonBrutKarPayiYuzde;EnKotuGunNet;IslemGunuBasinaNetGetiri;EnUzunDDSuresiGunNet",
            "IlkBakiyeFiyat;BakiyeFiyat;GetiriFiyat;GetiriFiyatYuzde;KomisyonFiyat;BakiyeFiyatNet;GetiriFiyatNet;GetiriFiyatYuzdeNet",
            "MinBakiyeFiyat;MaxBakiyeFiyat;MinBakiyeFiyatYuzde;MaxBakiyeFiyatYuzde;MinBakiyePuanYuzde;MaxBakiyePuanYuzde;MinBakiyeFiyatIndex;MaxBakiyeFiyatIndex;MinBakiyeFiyatNet;MaxBakiyeFiyatNet;MinBakiyeFiyatNetIndex;MaxBakiyeFiyatNetIndex;MinBakiyeFiyatNetYuzde;MaxBakiyeFiyatNetYuzde;MaxKarFiyat;MaxZararFiyat;MaxKarFiyatNet;MaxZararFiyatNet",
            "IslemSayisi;AlisSayisi;SatisSayisi;FlatSayisi;PassSayisi;KarAlSayisi;ZararKesSayisi;KazandiranIslemSayisi;KaybettirenIslemSayisi;NotrIslemSayisi",
            "KomisyonIslemSayisi;KomisyonVarlikAdedSayisi;KomisyonVarlikAdedSayisiMicro;KomisyonCarpan;KomisyonFiyat2;KomisyonFiyatYuzde;KomisyonuDahilEt",
            "KarliIslemOrani;GetiriMaxDD;GetiriMaxDDTarih;GetiriMaxKayip;ProfitFactor;ProfitFactorPuan;ProfitFactorNet;ScoreFiyatNet;ScoreFiyat;ScorePuan",
            "HisseSayisi;KontratSayisi;VarlikAdedCarpani;VarlikAdedSayisi;VarlikAdedSayisiMicro;SonVarlikAdedSayisi;SonVarlikAdedSayisiMicro;KaymaMiktari;KaymayiDahilEt",
            "MicroLotSizeEnabled;PyramidingEnabled;MaxPositionSizeEnabled;MaxPositionSize;MaxPositionSizeMicro"
        ];
        int section = 0;
        foreach (string group in groups)
        {
            foreach (string key in group.Split(';', StringSplitOptions.RemoveEmptyEntries))
                StatisticsMapMinimal[key] = StatisticsMap[key == "KomisyonFiyat2" ? "KomisyonFiyat" : key];
            StatisticsMapMinimal[SEPARATOR + section++] = "";
        }
    }
}
