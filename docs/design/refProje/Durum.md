# Pozisyon durumu, filtreler ve istatistik — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs48"></a>
## Flags.cs

[src/AlgoTrade.Core/Trading/Core/Flags.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Flags.cs) · 98 kaynak satırı

<a id="cs48-7"></a>
### Flags

`AlgoTrade.Core.Trading.Core` · `public class Flags` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Flags.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 53 | `public` | `Flags()` |
| 63 | `public Flags` | `Reset()` |
| 90 | `public Flags` | `Init()` |

**Özellikler**

- 11 · `public bool BakiyeGuncelle`
- 12 · `public bool KomisyonGuncelle`
- 13 · `public bool DonguSonuIstatistikGuncelle`
- 19 · `public bool KomisyonuDahilEt`
- 20 · `public bool KaymayiDahilEt`
- 26 · `public bool AnlikKarZararHesaplaEnabled`
- 27 · `public bool KarAlYuzdeHesaplaEnabled`
- 28 · `public bool IzleyenStopYuzdeHesaplaEnabled`
- 29 · `public bool ZararKesYuzdeHesaplaEnabled`
- 30 · `public bool KarAlSeviyeHesaplaEnabled`
- 31 · `public bool ZararKesSeviyeHesaplaEnabled`
- 37 · `public bool AGerceklesti`
- 38 · `public bool SGerceklesti`
- 39 · `public bool FGerceklesti`
- 40 · `public bool PGerceklesti`
- 46 · `public bool IdealGetiriHesapla`
- 47 · `public bool IdealGetiriHesaplandi`

<a id="cs49"></a>
## InitialTradeParams.cs

[src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs) · 651 kaynak satırı

<a id="cs49-5"></a>
### MarketTypes

`AlgoTrade.Core.Trading.Core` · `public enum MarketTypes` · [L5](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs#L5)

`BistEndex` · `BistHisse` · `BistParite` · `BistMetal` · `ViopEndex` · `ViopHisse` · `ViopParite` · `ViopMetal` · `FxEndex` · `FxHisse` · `FxParite` · `FxMetal` · `FxCrypto` · `Crypto`

<a id="cs49-30"></a>
### InitialTradeParams

`AlgoTrade.Core.Trading.Core` · `public class InitialTradeParams` · [L30](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs#L30)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 166 | `public` | `InitialTradeParams()` |
| 178 | `public InitialTradeParams` | `Reset()` |
| 212 | `public InitialTradeParams` | `Init()` |
| 217 | `public InitialTradeParams` | `InitOrReuse()` |
| 230 | `public InitialTradeParams` | `SetMarketType(MarketTypes marketType, double kontratSayisi = 1.0, double lotSayisi = 1.0, double hisseSayisi = 1000.0)` |
| 338 | `public InitialTradeParams` | `CalculateVarlikAdedSayisi()` |
| 369 | `public InitialTradeParams` | `SetKomisyonParams(double komisyonCarpan = 20.0)` |
| 379 | `public InitialTradeParams` | `SetKaymaParams(double kaymaMiktari = 0.0)` |
| 389 | `public InitialTradeParams` | `SetBakiyeParams(double ilkBakiye = 100000.0, double ilkBakiyePuan = 100000.0)` |
| 403 | `public InitialTradeParams` | `SetKontratParamsBistEndex(double hisseSayisi = 1000.0, double varlikAdedCarpani = 1.0)` |
| 418 | `public InitialTradeParams` | `SetKontratParamsBistHisse(double hisseSayisi = 1000.0, double varlikAdedCarpani = 1.0)` |
| 433 | `public InitialTradeParams` | `SetKontratParamsBistParite(double hisseSayisi = 1000.0, double varlikAdedCarpani = 1.0)` |
| 448 | `public InitialTradeParams` | `SetKontratParamsBistMetal(double hisseSayisi = 1000.0, double varlikAdedCarpani = 1.0)` |
| 463 | `public InitialTradeParams` | `SetKontratParamsViopEndex(double kontratSayisi = 1.0, double varlikAdedCarpani = 10.0)` |
| 478 | `public InitialTradeParams` | `SetKontratParamsViopHisse(double kontratSayisi = 1.0, double varlikAdedCarpani = 100.0)` |
| 493 | `public InitialTradeParams` | `SetKontratParamsViopParite(double kontratSayisi = 1.0, double varlikAdedCarpani = 1000.0)` |
| 508 | `public InitialTradeParams` | `SetKontratParamsViopMetal(double kontratSayisi = 1.0, double varlikAdedCarpani = 1.0)` |
| 524 | `public InitialTradeParams` | `SetKontratParamsFxEndex(double lotSayisi = 1.0, double varlikAdedCarpani = 100000.0)` |
| 540 | `public InitialTradeParams` | `SetKontratParamsFxHisse(double lotSayisi = 1.0, double varlikAdedCarpani = 100000.0)` |
| 556 | `public InitialTradeParams` | `SetKontratParamsFxParite(double lotSayisi = 1.0, double varlikAdedCarpani = 100000.0)` |
| 572 | `public InitialTradeParams` | `SetKontratParamsFxMetal(double lotSayisi = 1.0, double varlikAdedCarpani = 100000.0)` |
| 588 | `public InitialTradeParams` | `SetKontratParamsFxCrypto(double lotSayisi = 1.0, double varlikAdedCarpani = 100.0)` |
| 604 | `public InitialTradeParams` | `SetKontratParamsCrypto(double lotSayisi = 1.0, double varlikAdedCarpani = 1.0)` |
| 620 | `public InitialTradeParams` | `ApplyFrom(InitialTradeParams src)` |

**Özellikler**

- 38 · `public double KontratSayisi`
- 44 · `public double LotSayisi`
- 50 · `public double HisseSayisi`
- 55 · `public double VarlikAdedCarpani`
- 60 · `public double VarlikAdedSayisi`
- 65 · `public double KomisyonVarlikAdedSayisi`
- 70 · `public MarketTypes MarketType`
- 75 · `public bool MicroLotSizeEnabled`
- 80 · `public double VarlikAdedSayisiMicro`
- 85 · `public double KomisyonVarlikAdedSayisiMicro`
- 90 · `public double KomisyonCarpan`
- 95 · `public bool KomisyonuDahilEt`
- 100 · `public double KaymaMiktari`
- 105 · `public bool KaymayiDahilEt`
- 110 · `public double IlkBakiyeFiyat`
- 115 · `public double IlkBakiyePuan`
- 120 · `public double SonBakiyeFiyat`
- 125 · `public double NetBakiyeFiyat`
- 130 · `public string GetiriFiyatTipi`
- 141 · `public bool PyramidingEnabled`
- 148 · `public bool MaxPositionSizeEnabled`
- 154 · `public double MaxPositionSize`
- 160 · `public double MaxPositionSizeMicro`

<a id="cs50"></a>
## KarAlZararKes.cs

refProje kademeli hesaplarında son kademe hariçtir. Tutar için KarZararFiyatList aşağı kesişi, yüzdede Long için kapanışın aşağı, Short için yukarı kesişi aranır. Tek tutarda kâr al yukarı, zarar kes aşağı kesiş ister. Tek fiyat yüzdesinde eşitlik tetiklemez. Anlık pozisyon tutarı ve yüzdesi eşitlikte de tetikler. refProje SimpleMAStrategy içindeki 0–5 yöntemleri AlgoTradeWithGPT SimpleStrategy içinde 1–6 olarak sıralanır.

[src/AlgoTrade.Core/Trading/Core/KarAlZararKes.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/KarAlZararKes.cs) · 560 kaynak satırı

<a id="cs50-12"></a>
### KarAlZararKes

`AlgoTrade.Core.Trading.Core` · `public class KarAlZararKes` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/KarAlZararKes.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 22 | `public` | `KarAlZararKes()` |
| 31 | `public KarAlZararKes` | `SetTrader(SingleTrader trader)` |
| 37 | `public KarAlZararKes` | `Init()` |
| 42 | `public KarAlZararKes` | `Reset()` |
| 47 | `public KarAlZararKes` | `InitOrReuse()` |
| 59 | `public int` | `SonFiyataGoreKarAlYuzdeHesapla(int barIndex, double karAlYuzdesi = 2.0)` |
| 84 | `public int` | `SonFiyataGoreKarAlYuzdeHesaplaSeviyeli(int barIndex, int seviyeBas = 2, int seviyeSon = 10, double carpan = 0.01)` |
| 125 | `public int` | `SonFiyataGoreZararKesYuzdeHesapla(int barIndex, double zararKesYuzdesi = -1.0)` |
| 151 | `public int` | `SonFiyataGoreZararKesYuzdeHesaplaSeviyeli(int barIndex, int seviyeBas = -2, int seviyeSon = -10, double carpan = 0.01)` |
| 194 | `public int` | `SonFiyataGoreKarAlSeviyeHesapla(int barIndex, double karAlSeviyesi = 2000.0)` |
| 210 | `public int` | `SonFiyataGoreKarAlSeviyeHesaplaSeviyeli(int barIndex, int seviyeBas = 5, int seviyeSon = 50, int carpan = 1000)` |
| 239 | `public int` | `SonFiyataGoreZararKesSeviyeHesapla(int barIndex, double zararKesSeviyesi = -1000.0)` |
| 255 | `public int` | `SonFiyataGoreZararKesSeviyeHesaplaSeviyeli(int barIndex, int seviyeBas = -1, int seviyeSon = -10, int carpan = 1000)` |
| 286 | `public int` | `IzleyenStopGuncelle(int barIndex, double izleyenStopYuzdesi)` |
| 347 | `public int` | `KarZararYuzdesindenKarAlHesapla(int barIndex, double karAlYuzdesi = 3.0)` |
| 382 | `public int` | `KarZararYuzdesindenZararKesHesapla(int barIndex, double zararKesYuzdesi = -2.0)` |
| 420 | `public int` | `KarZararFiyatSeviyesindenKarAlHesapla(int barIndex, double karAlFiyatSeviyesi = 1000.0)` |
| 456 | `public int` | `KarZararFiyatSeviyesindenZararKesHesapla(int barIndex, double zararKesFiyatSeviyesi = -500.0)` |
| 495 | `private double[]` | `GetClosePrices()` |
| 509 | `private bool` | `AsagiKestiClose(int i, double threshold)` |
| 522 | `private bool` | `YukarıKestiClose(int i, double threshold)` |
| 535 | `private bool` | `AsagiKestiKarZararFiyat(int i, double threshold)` |
| 548 | `private bool` | `YukarıKestiKarZararFiyat(int i, double threshold)` |

**Özellikler**

- 16 · `private SingleTrader Trader`

<a id="cs51"></a>
## KarZarar.cs

[src/AlgoTrade.Core/Trading/Core/KarZarar.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/KarZarar.cs) · 420 kaynak satırı

<a id="cs51-12"></a>
### KarZarar

`AlgoTrade.Core.Trading.Core` · `public class KarZarar` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/KarZarar.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 42 | `public` | `KarZarar()` |
| 51 | `public` | `KarZarar(SingleTrader trader)` |
| 60 | `public` | `KarZarar(List<StockData> data, Flags flags, Signals signals, Status status, Lists lists, InitialTradeParams initialTradeParams)` |
| 74 | `public KarZarar` | `Reset()` |
| 94 | `public KarZarar` | `Init(SingleTrader trader)` |
| 110 | `public KarZarar` | `InitOrReuse(SingleTrader trader)` |
| 119 | `public KarZarar` | `Init(List<StockData> data, Flags flags, Signals signals, Status status, Lists lists, InitialTradeParams initialTradeParams)` |
| 137 | `public double` | `AnlikKarZararHesapla(int barIndex, string type = "C")` |
| 159 | `private double` | `anlikKarZararHesapla(int barIndex, string type = "C")` |
| 253 | `private double` | `anlikKarZararHesaplaMicro(int barIndex, string type = "C")` |
| 351 | `public void` | `SetByPercentage(double takeProfitPct, double stopLossPct)` |
| 361 | `public void` | `SetByPrice(double takeProfitPrice, double stopLossPrice)` |
| 371 | `public void` | `CalculatePrices(double entryPrice, bool isLongPosition)` |
| 394 | `public bool` | `CheckKarAl(double currentPrice, bool isLongPosition)` |
| 407 | `public bool` | `CheckZararKes(double currentPrice, bool isLongPosition)` |

**Özellikler**

- 16 · `public List<StockData>? Data`
- 17 · `public Flags? Flags`
- 18 · `public Signals? Signals`
- 19 · `public Status? Status`
- 20 · `public Lists? Lists`
- 21 · `public InitialTradeParams? PozisyonBuyuklugu`
- 22 · `public SingleTrader? Trader`
- 28 · `public double TakeProfitPrice`
- 29 · `public double StopLossPrice`
- 30 · `public double TakeProfitPct`
- 31 · `public double StopLossPct`
- 32 · `public bool IsEnabled`

<a id="cs52"></a>
## Lists.cs

[src/AlgoTrade.Core/Trading/Core/Lists.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Lists.cs) · 463 kaynak satırı

<a id="cs52-9"></a>
### Lists

`AlgoTrade.Core.Trading.Core` · `public class Lists` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Lists.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 136 | `public` | `Lists()` |
| 211 | `public Lists` | `Reset()` |
| 219 | `private void` | `ClearAllLists()` |
| 285 | `public Lists` | `Init(int barCount)` |
| 293 | `public Lists` | `InitOrReuse(int barCount)` |
| 312 | `private void` | `ZeroFillValues()` |
| 383 | `public void` | `CreateLists(int barCount)` |

**Özellikler**

- 13 · `public int BarCount`
- 14 · `public List<int> BarIndexList`
- 20 · `public List<string> YonList`
- 21 · `public List<double> SeviyeList`
- 22 · `public List<double> SinyalList`
- 28 · `public List<int> IsTradeEnabledList`
- 29 · `public List<int> IsPozKapatEnabledList`
- 35 · `public List<double> KarZararPuanList`
- 36 · `public List<double> KarZararFiyatList`
- 37 · `public List<double> KarZararPuanYuzdeList`
- 38 · `public List<double> KarZararFiyatYuzdeList`
- 44 · `public List<double> KarAlList`
- 45 · `public List<double> ZararKesList`
- 46 · `public List<double> IzleyenStopList`
- 52 · `public List<int> IslemSayisiList`
- 53 · `public List<int> AlisSayisiList`
- 54 · `public List<int> SatisSayisiList`
- 55 · `public List<int> FlatSayisiList`
- 56 · `public List<int> PassSayisiList`
- 62 · `public List<double> KontratSayisiList`
- 63 · `public List<double> VarlikAdedSayisiList`
- 64 · `public List<double> VarlikAdedSayisiMicroList`
- 65 · `public List<double> SonVarlikAdedSayisiList`
- 66 · `public List<double> SonVarlikAdedSayisiMicroList`
- 72 · `public List<double> KomisyonVarlikAdedSayisiList`
- 73 · `public List<double> KomisyonVarlikAdedSayisiMicroList`
- 74 · `public List<int> KomisyonIslemSayisiList`
- 75 · `public List<double> KomisyonFiyatList`
- 81 · `public List<int> KardaBarSayisiList`
- 82 · `public List<int> ZarardaBarSayisiList`
- 88 · `public List<double> BakiyePuanList`
- 89 · `public List<double> BakiyeFiyatList`
- 95 · `public List<double> GetiriPuanList`
- 96 · `public List<double> GetiriFiyatList`
- 97 · `public List<double> GetiriPuanYuzdeList`
- 98 · `public List<double> GetiriFiyatYuzdeList`
- 104 · `public List<double> BakiyePuanNetList`
- 105 · `public List<double> BakiyeFiyatNetList`
- 111 · `public List<double> GetiriPuanNetList`
- 112 · `public List<double> GetiriFiyatNetList`
- 113 · `public List<double> GetiriPuanYuzdeNetList`
- 114 · `public List<double> GetiriFiyatYuzdeNetList`
- 129 · `public List<double> EmirKomutList`
- 130 · `public List<double> EmirStatusList`

<a id="cs53"></a>
## Signals.cs

[src/AlgoTrade.Core/Trading/Core/Signals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Signals.cs) · 280 kaynak satırı

<a id="cs53-7"></a>
### Signals

`AlgoTrade.Core.Trading.Core` · `public class Signals` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Signals.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 175 | `public` | `Signals()` |
| 222 | `public Signals` | `Reset()` |
| 272 | `public Signals` | `Init()` |

**Özellikler**

- 10 · `public bool None`
- 11 · `public bool Al`
- 12 · `public bool Sat`
- 13 · `public bool FlatOl`
- 14 · `public bool KarAl`
- 15 · `public bool ZararKes`
- 16 · `public bool PasGec`
- 22 · `public string Sinyal`
- 28 · `public string SonYon`
- 29 · `public string PrevYon`
- 35 · `public double SonFiyat`
- 36 · `public double SonAFiyat`
- 37 · `public double SonSFiyat`
- 38 · `public double SonFFiyat`
- 39 · `public double SonPFiyat`
- 45 · `public double PrevFiyat`
- 46 · `public double PrevAFiyat`
- 47 · `public double PrevSFiyat`
- 48 · `public double PrevFFiyat`
- 49 · `public double PrevPFiyat`
- 59 · `public double IzleyenStopEnYuksekFiyat`
- 65 · `public double IzleyenStopEnDusukFiyat`
- 71 · `public int SonBarNo`
- 72 · `public int SonABarNo`
- 73 · `public int SonSBarNo`
- 74 · `public int SonFBarNo`
- 75 · `public int SonPBarNo`
- 81 · `public int PrevBarNo`
- 82 · `public int PrevABarNo`
- 83 · `public int PrevSBarNo`
- 84 · `public int PrevFBarNo`
- 85 · `public int PrevPBarNo`
- 95 · `public double SonVarlikAdedSayisi`
- 101 · `public double SonVarlikAdedSayisiMicro`
- 107 · `public double PrevVarlikAdedSayisi`
- 113 · `public double PrevVarlikAdedSayisiMicro`
- 119 · `public int EmirKomut`
- 120 · `public int EmirStatus`
- 126 · `public bool AlEnabled`
- 127 · `public bool SatEnabled`
- 128 · `public bool FlatOlEnabled`
- 129 · `public bool PasGecEnabled`
- 130 · `public bool KarAlEnabled`
- 131 · `public bool ZararKesEnabled`
- 133 · `public bool Alindi`
- 134 · `public bool Satildi`
- 135 · `public bool FlatOlundu`
- 136 · `public bool PasGecildi`
- 137 · `public bool KarAlindi`
- 138 · `public bool ZararKesildi`
- 140 · `public bool PozAcilabilir`
- 141 · `public bool PozAcildi`
- 143 · `public bool PozKapatilabilir`
- 144 · `public bool PozKapatildi`
- 146 · `public bool PozAcilabilirAlis`
- 147 · `public bool PozAcilabilirSatis`
- 149 · `public bool PozAcildiAlis`
- 150 · `public bool PozAcildiSatis`
- 152 · `public bool GunSonuPozKapatEnabled`
- 154 · `public bool GunSonuPozKapatildi`
- 156 · `public bool TimeFilteringEnabled`
- 158 · `public bool TradeStartBarIndexEnabled`
- 159 · `public int TradeStartBarIndex`
- 161 · `public bool EquityCurveFilteringEnabled`
- 163 · `public bool IsTradeEnabled`
- 165 · `public bool IsPozKapatEnabled`
- 167 · `public bool IsTimingFiltersTradeEnabled`
- 169 · `public bool IsEquityCurveTradeEnabled`

<a id="cs54"></a>
## Statistics.cs

[src/AlgoTrade.Core/Trading/Core/Statistics.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs) · 3204 kaynak satırı

<a id="cs54-14"></a>
### Statistics

`AlgoTrade.Core.Trading.Statistics` · `public class Statistics` · [L14](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L14)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 502 | `public` | `Statistics()` |
| 517 | `private static void` | `WriteAllTextShared(string filePath, string content)` |
| 527 | `private static StreamWriter` | `CreateSharedWriter(string filePath)` |
| 536 | `private static void` | `AppendAllTextShared(string filePath, string content)` |
| 543 | `public Statistics` | `Initialize(SingleTrader trader)` |
| 549 | `public Statistics` | `Init(SingleTrader trader)` |
| 555 | `public void` | `CalculatePerformances(double bakiyePuan = 100000, double lotSayisi = 1.0, double varlikAdedCarpani = 1.0)` |
| 682 | `public Statistics` | `Reset()` |
| 691 | `internal void` | `AssignToMapForExport()` |
| 692 | `internal void` | `AssignToMapMinimalForExport()` |
| 706 | `private void` | `HesaplaIslemGunuKapsami()` |
| 782 | `private void` | `HesaplaIslemIciZarar()` |
| 870 | `private void` | `HesaplaDonemselGetiriler()` |
| 962 | `private void` | `HesaplaGunlukSonuclarVeDDSuresi()` |
| 977 | `private (double EnKotuGun, string EnKotuGunTarih, double GunBasina, double KarliGunOrani, int DDGun, int DDIslemGunu, string DDBaslangic, string DDBitis)` | `GunlukSonuclarVeDD(IList<double>? getiriList, IList<double>? bakiyeList)` |
| 1060 | `public int` | `Hesapla(int secilenBarNumarasi)` |
| 1274 | `private void` | `ReadValues()` |
| 1280 | `private void` | `GetiriIstatistikleriHesapla()` |
| 1286 | `private (double maxDDYuzde, double maxDD, string maxDDTarih)` | `CalculateMaxDD(IList<double> bakiyeList, double ilkBakiye)` |
| 1327 | `private static double` | `CalculateProfitFactor(double toplamKar, double toplamZarar)` |
| 1332 | `private (double profitFactorFiyat, double profitFactorPuan, double profitFactorNet)` | `CalculateProfitFactors()` |
| 1371 | `private void` | `AssignToMap()` |
| 1742 | `public void` | `SaveToTxt(string filePath)` |
| 1747 | `public void` | `SaveToCsv(string filePath)` |
| 1753 | `public void` | `SaveListsToTxt(string filePath)` |
| 1758 | `public void` | `SaveListsToTxtFromConfig(string filePath, string configPath = "inputs/StatisticsExporterConfig.json", string version = "v1")` |
| 1763 | `public void` | `SaveListsToCsvFromConfig(string filePath, string configPath = "inputs/StatisticsExporterConfig.json", string version = "v1")` |
| 1769 | `public void` | `SaveListsToCsv(string filePath)` |
| 1774 | `public void` | `SaveToTxtFormatted(string filePath)` |
| 1779 | `public void` | `SaveToTxtGrid(string filePath, TraderReportContext reportContext = TraderReportContext.SingleTrader)` |
| 1784 | `public void` | `SaveToTxtMinimalGrid(string filePath, TraderReportContext reportContext = TraderReportContext.SingleTrader)` |
| 1789 | `private void` | `AssignToMapMinimal()` |
| 1999 | `public void` | `SaveToTxtMinimal(string filePath)` |
| 2004 | `public void` | `SaveToCsvMinimal(string filePath)` |
| 2010 | `public void` | `SaveListsToTxtMinimal(string filePath)` |
| 2016 | `public void` | `SaveListsToCsvMinimal(string filePath)` |
| 2021 | `public void` | `SaveToTxtMinimalFormatted(string filePath)` |
| 2469 | `public Dictionary<string, string>` | `GetOptimizationSummary()` |
| 2525 | `public static StringBuilder` | `GetOptimizationProgressHeader(IEnumerable<string> parameterNames)` |
| 2555 | `public StringBuilder` | `GetOptimizationProgressLine(int current, int total, Dictionary<string, object> parameters)` |
| 2585 | `internal OptimizationSummary` | `GetOptimizationSummaryLegacy()` |
| 3086 | `public OptimizationSummaryMinimal` | `GetOptimizationSummaryMinimal()` |
| 3184 | `public void` | `AppendToOptimizationCsv(string filePath, bool writeHeader = false, bool useMinimal = false)` |
| 3193 | `public void` | `AppendToOptimizationTxt(string filePath, bool writeHeader = false, bool useMinimal = false)` |

**Özellikler**

- 18 · `private SingleTrader Trader`
- 23 · `public int Id`
- 24 · `public string Name`
- 28 · `public string GrafikSembol`
- 29 · `public string GrafikPeriyot`
- 30 · `public string SistemId`
- 31 · `public string SistemName`
- 32 · `public string StrategyId`
- 33 · `public string StrategyName`
- 38 · `public string LastExecutionId`
- 39 · `public string LastExecutionTime`
- 40 · `public string LastExecutionTimeStart`
- 41 · `public string LastExecutionTimeStop`
- 42 · `public string LastExecutionTimeInMSec`
- 43 · `public string LastResetTime`
- 44 · `public string LastStatisticsCalculationTime`
- 50 · `public int ToplamBarSayisi`
- 51 · `public int IlkBarIndex`
- 52 · `public int SonBarIndex`
- 53 · `public int SecilenBarNumarasi`
- 55 · `public string IlkBarTarihSaati`
- 56 · `public string IlkBarTarihi`
- 57 · `public string IlkBarSaati`
- 59 · `public string SonBarTarihSaati`
- 60 · `public string SonBarTarihi`
- 61 · `public string SonBarSaati`
- 63 · `public string SecilenBarTarihSaati`
- 64 · `public string SecilenBarTarihi`
- 65 · `public string SecilenBarSaati`
- 67 · `public double SecilenBarAcilisFiyati`
- 68 · `public double SecilenBarYuksekFiyati`
- 69 · `public double SecilenBarDusukFiyati`
- 70 · `public double SecilenBarKapanisFiyati`
- 71 · `public double SonBarAcilisFiyati`
- 72 · `public double SonBarYuksekFiyati`
- 73 · `public double SonBarDusukFiyati`
- 74 · `public double SonBarKapanisFiyati`
- 80 · `public double ToplamGecenSureAy`
- 81 · `public double ToplamGecenSureHafta`
- 82 · `public int ToplamGecenSureGun`
- 83 · `public int ToplamGecenSureSaat`
- 84 · `public int ToplamGecenSureDakika`
- 85 · `public double OrtAylikIslemSayisi`
- 86 · `public double OrtHaftalikIslemSayisi`
- 87 · `public double OrtGunlukIslemSayisi`
- 88 · `public double OrtSaatlikIslemSayisi`
- 94 · `public int ToplamIslemGunuSayisi`
- 95 · `public int IslemYapilanGunSayisi`
- 96 · `public int IslemsizGunSayisi`
- 97 · `public int EnUzunIslemsizGunSerisi`
- 98 · `public string EnUzunIslemsizGunSerisiBaslangic`
- 99 · `public double IslemYapilanGunOrani`
- 100 · `public int GirisSayisi`
- 101 · `public double OrtIslemGunuBasinaGiris`
- 106 · `public double IslemIciMaxZararPuanOrt`
- 107 · `public double IslemIciMaxZararPuanP95`
- 108 · `public double IslemIciMaxZararPuanEnKotu`
- 109 · `public double IslemIciMaxZararYuzdeOrt`
- 110 · `public double IslemIciMaxZararYuzdeP95`
- 111 · `public double IslemIciMaxZararYuzdeEnKotu`
- 113 · `public int IslemIciZararYuzde1AsanSayisi`
- 115 · `public int IslemIciZararYuzde2AsanSayisi`
- 118 · `public double KomisyonBrutKarPayiYuzde`
- 123 · `public double EnKotuGunNet`
- 124 · `public string EnKotuGunNetTarih`
- 125 · `public double EnKotuGunBrut`
- 126 · `public string EnKotuGunBrutTarih`
- 128 · `public double IslemGunuBasinaNetGetiri`
- 129 · `public double IslemGunuBasinaBrutGetiri`
- 131 · `public double KarliGunOraniNet`
- 132 · `public double KarliGunOraniBrut`
- 134 · `public int EnUzunDDSuresiGunNet`
- 135 · `public int EnUzunDDSuresiIslemGunuNet`
- 136 · `public string EnUzunDDBaslangicNet`
- 138 · `public string EnUzunDDBitisNet`
- 139 · `public int EnUzunDDSuresiGunBrut`
- 140 · `public int EnUzunDDSuresiIslemGunuBrut`
- 141 · `public string EnUzunDDBaslangicBrut`
- 142 · `public string EnUzunDDBitisBrut`
- 151 · `public int DonemselGetiriTabloUzunlugu`
- 153 · `public Dictionary<string, double[]> DonemselGetiriler`
- 155 · `public Dictionary<string, int> DonemselGetiriDonemSayisi`
- 161 · `public int IslemSayisi`
- 162 · `public int AlisSayisi`
- 163 · `public int SatisSayisi`
- 164 · `public int FlatSayisi`
- 165 · `public int PassSayisi`
- 166 · `public int KarAlSayisi`
- 167 · `public int ZararKesSayisi`
- 168 · `public int KazandiranIslemSayisi`
- 169 · `public int KaybettirenIslemSayisi`
- 170 · `public int NotrIslemSayisi`
- 171 · `public int KazandiranAlisSayisi`
- 172 · `public int KaybettirenAlisSayisi`
- 173 · `public int NotrAlisSayisi`
- 174 · `public int KazandiranSatisSayisi`
- 175 · `public int KaybettirenSatisSayisi`
- 176 · `public int NotrSatisSayisi`
- 182 · `public int AlKomutSayisi`
- 183 · `public int SatKomutSayisi`
- 184 · `public int PasGecKomutSayisi`
- 185 · `public int KarAlKomutSayisi`
- 186 · `public int ZararKesKomutSayisi`
- 187 · `public int FlatOlKomutSayisi`
- 193 · `public int KardaBarSayisi`
- 194 · `public int ZarardaBarSayisi`
- 200 · `public double KarZararFiyat`
- 201 · `public double KarZararPuan`
- 202 · `public double KarZararFiyatYuzde`
- 203 · `public double ToplamKarFiyat`
- 204 · `public double ToplamZararFiyat`
- 205 · `public double NetKarFiyat`
- 206 · `public double ToplamKarPuan`
- 207 · `public double ToplamZararPuan`
- 208 · `public double NetKarPuan`
- 209 · `public double MaxKarFiyat`
- 210 · `public double MaxZararFiyat`
- 211 · `public double MaxKarFiyatNet`
- 212 · `public double MaxZararFiyatNet`
- 213 · `public double MaxKarPuan`
- 214 · `public double MaxZararPuan`
- 215 · `public int MaxZararFiyatIndex`
- 216 · `public int MaxKarFiyatIndex`
- 217 · `public int MaxZararPuanIndex`
- 218 · `public int MaxKarPuanIndex`
- 224 · `public int KomisyonIslemSayisi`
- 225 · `public double KomisyonVarlikAdedSayisi`
- 226 · `public double KomisyonVarlikAdedSayisiMicro`
- 227 · `public double KomisyonCarpan`
- 228 · `public double KomisyonFiyat`
- 229 · `public double KomisyonFiyatYuzde`
- 230 · `public bool KomisyonuDahilEt`
- 236 · `public double IlkBakiyeFiyat`
- 237 · `public double IlkBakiyePuan`
- 238 · `public double BakiyeFiyat`
- 239 · `public double BakiyePuan`
- 240 · `public double GetiriFiyat`
- 241 · `public double GetiriPuan`
- 242 · `public double GetiriFiyatYuzde`
- 243 · `public double GetiriPuanYuzde`
- 244 · `public double BakiyeFiyatNet`
- 245 · `public double BakiyePuanNet`
- 246 · `public double GetiriFiyatNet`
- 247 · `public double GetiriPuanNet`
- 248 · `public double GetiriFiyatYuzdeNet`
- 249 · `public double GetiriPuanYuzdeNet`
- 256 · `public int GetiriFiyatTipi`
- 262 · `public double MinBakiyeFiyat`
- 263 · `public double MaxBakiyeFiyat`
- 264 · `public double MinBakiyePuan`
- 265 · `public double MaxBakiyePuan`
- 266 · `public double MinBakiyeFiyatYuzde`
- 267 · `public double MaxBakiyeFiyatYuzde`
- 268 · `public double MinBakiyePuanYuzde`
- 269 · `public double MaxBakiyePuanYuzde`
- 270 · `public int MinBakiyeFiyatIndex`
- 271 · `public int MaxBakiyeFiyatIndex`
- 272 · `public int MinBakiyePuanIndex`
- 273 · `public int MaxBakiyePuanIndex`
- 275 · `public double MinBakiyeFiyatNet`
- 276 · `public double MaxBakiyeFiyatNet`
- 277 · `public int MinBakiyeFiyatNetIndex`
- 278 · `public int MaxBakiyeFiyatNetIndex`
- 279 · `public double MinBakiyeFiyatNetYuzde`
- 280 · `public double MaxBakiyeFiyatNetYuzde`
- 286 · `public double GetiriMaxDD`
- 287 · `public string GetiriMaxDDTarih`
- 288 · `public double GetiriMaxKayip`
- 289 · `public double GetiriMaxDDPuan`
- 290 · `public string GetiriMaxDDPuanTarih`
- 291 · `public double GetiriMaxKayipPuan`
- 292 · `public double GetiriMaxDDNet`
- 293 · `public string GetiriMaxDDNetTarih`
- 294 · `public double GetiriMaxKayipNet`
- 300 · `public double ProfitFactor`
- 301 · `public double ProfitFactorPuan`
- 302 · `public double ProfitFactorNet`
- 303 · `public double ProfitFactorSistem`
- 304 · `public double KarliIslemOrani`
- 305 · `public double ScoreFiyatNet`
- 306 · `public double ScoreFiyat`
- 307 · `public double ScorePuan`
- 342 · `public List<PerformansRow> PerformansRows`
- 348 · `public double HisseSayisi`
- 349 · `public double KontratSayisi`
- 350 · `public double VarlikAdedCarpani`
- 351 · `public double VarlikAdedSayisi`
- 352 · `public double VarlikAdedSayisiMicro`
- 353 · `public double KaymaMiktari`
- 354 · `public bool KaymayiDahilEt`
- 357 · `public bool PyramidingEnabled`
- 358 · `public bool MaxPositionSizeEnabled`
- 359 · `public double MaxPositionSize`
- 360 · `public double MaxPositionSizeMicro`
- 361 · `public bool MicroLotSizeEnabled`
- 366 · `public string Sinyal`
- 367 · `public string SonYon`
- 368 · `public string PrevYon`
- 369 · `public double SonFiyat`
- 370 · `public double SonAFiyat`
- 371 · `public double SonSFiyat`
- 372 · `public double SonFFiyat`
- 373 · `public double SonPFiyat`
- 374 · `public double PrevFiyat`
- 375 · `public double PrevAFiyat`
- 376 · `public double PrevSFiyat`
- 377 · `public double PrevFFiyat`
- 378 · `public double PrevPFiyat`
- 379 · `public int SonBarNo`
- 380 · `public int SonABarNo`
- 381 · `public int SonSBarNo`
- 382 · `public int SonFBarNo`
- 383 · `public int SonPBarNo`
- 384 · `public int PrevBarNo`
- 385 · `public int PrevABarNo`
- 386 · `public int PrevSBarNo`
- 387 · `public int PrevFBarNo`
- 388 · `public int PrevPBarNo`
- 389 · `public int EmirKomut`
- 390 · `public int EmirStatus`
- 393 · `public double SonVarlikAdedSayisi`
- 394 · `public double SonVarlikAdedSayisiMicro`
- 395 · `public double PrevVarlikAdedSayisiMicro`
- 400 · `public double GetiriFiyatBuAy`
- 401 · `public double GetiriFiyatAy1`
- 402 · `public double GetiriFiyatAy2`
- 403 · `public double GetiriFiyatAy3`
- 404 · `public double GetiriFiyatAy4`
- 405 · `public double GetiriFiyatAy5`
- 406 · `public double GetiriFiyatNetBuAy`
- 407 · `public double GetiriFiyatNetAy1`
- 408 · `public double GetiriFiyatNetAy2`
- 409 · `public double GetiriFiyatNetAy3`
- 410 · `public double GetiriFiyatNetAy4`
- 411 · `public double GetiriFiyatNetAy5`
- 412 · `public double GetiriPuanBuAy`
- 413 · `public double GetiriPuanAy1`
- 414 · `public double GetiriPuanAy2`
- 415 · `public double GetiriPuanAy3`
- 416 · `public double GetiriPuanAy4`
- 417 · `public double GetiriPuanAy5`
- 423 · `public double GetiriFiyatBuHafta`
- 424 · `public double GetiriFiyatHafta1`
- 425 · `public double GetiriFiyatHafta2`
- 426 · `public double GetiriFiyatHafta3`
- 427 · `public double GetiriFiyatHafta4`
- 428 · `public double GetiriFiyatHafta5`
- 429 · `public double GetiriFiyatNetBuHafta`
- 430 · `public double GetiriFiyatNetHafta1`
- 431 · `public double GetiriFiyatNetHafta2`
- 432 · `public double GetiriFiyatNetHafta3`
- 433 · `public double GetiriFiyatNetHafta4`
- 434 · `public double GetiriFiyatNetHafta5`
- 435 · `public double GetiriPuanBuHafta`
- 436 · `public double GetiriPuanHafta1`
- 437 · `public double GetiriPuanHafta2`
- 438 · `public double GetiriPuanHafta3`
- 439 · `public double GetiriPuanHafta4`
- 440 · `public double GetiriPuanHafta5`
- 446 · `public double GetiriFiyatBuGun`
- 447 · `public double GetiriFiyatGun1`
- 448 · `public double GetiriFiyatGun2`
- 449 · `public double GetiriFiyatGun3`
- 450 · `public double GetiriFiyatGun4`
- 451 · `public double GetiriFiyatGun5`
- 452 · `public double GetiriFiyatNetBuGun`
- 453 · `public double GetiriFiyatNetGun1`
- 454 · `public double GetiriFiyatNetGun2`
- 455 · `public double GetiriFiyatNetGun3`
- 456 · `public double GetiriFiyatNetGun4`
- 457 · `public double GetiriFiyatNetGun5`
- 458 · `public double GetiriPuanBuGun`
- 459 · `public double GetiriPuanGun1`
- 460 · `public double GetiriPuanGun2`
- 461 · `public double GetiriPuanGun3`
- 462 · `public double GetiriPuanGun4`
- 463 · `public double GetiriPuanGun5`
- 469 · `public double GetiriFiyatBuSaat`
- 470 · `public double GetiriFiyatSaat1`
- 471 · `public double GetiriFiyatSaat2`
- 472 · `public double GetiriFiyatSaat3`
- 473 · `public double GetiriFiyatSaat4`
- 474 · `public double GetiriFiyatSaat5`
- 475 · `public double GetiriFiyatNetBuSaat`
- 476 · `public double GetiriFiyatNetSaat1`
- 477 · `public double GetiriFiyatNetSaat2`
- 478 · `public double GetiriFiyatNetSaat3`
- 479 · `public double GetiriFiyatNetSaat4`
- 480 · `public double GetiriFiyatNetSaat5`
- 481 · `public double GetiriPuanBuSaat`
- 482 · `public double GetiriPuanSaat1`
- 483 · `public double GetiriPuanSaat2`
- 484 · `public double GetiriPuanSaat3`
- 485 · `public double GetiriPuanSaat4`
- 486 · `public double GetiriPuanSaat5`
- 494 · `public Dictionary<string, string> StatisticsMap`
- 495 · `public Dictionary<string, string> StatisticsMapMinimal`
- 496 · `public Dictionary<string, string> OptimizationResultsMap`
- 690 · `internal SingleTrader TraderForExport`

**Alanlar**

- 146 · `public const int DonemselGetiriMaxDonem`
- 492 · `private const string SEPARATOR`

<a id="cs54-313"></a>
### Statistics.PerformansRow

`AlgoTrade.Core.Trading.Statistics` · `public sealed class PerformansRow` · [L313](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L313)

**Özellikler**

- 315 · `public int No`
- 316 · `public string Yon`
- 317 · `public double KontratSayisi`
- 318 · `public int AcilisBarNo`
- 319 · `public DateTime AcilisTarihSaat`
- 320 · `public double AcilisFiyati`
- 321 · `public int KapanisBarNo`
- 322 · `public DateTime KapanisTarihSaat`
- 323 · `public double KapanisFiyati`
- 325 · `public double HamDegisimYuzde`
- 327 · `public double YonBazliDegisimYuzde`
- 333 · `public double KarZararPuan`
- 334 · `public double BakiyePuan`
- 335 · `public double GetiriPuan`
- 336 · `public double GetiriPuanYuzde`
- 339 · `public bool IsAcik`

<a id="cs54-2032"></a>
### Statistics.OptimizationSummary

`AlgoTrade.Core.Trading.Statistics` · `public struct OptimizationSummary` · [L2032](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L2032)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2332 | `public static string` | `GetCsvHeader()` |
| 2369 | `public string` | `ToCsvRow()` |
| 2406 | `public string` | `ToTxtRow()` |
| 2432 | `public static string` | `GetTxtHeader()` |
| 2458 | `public static string` | `GetTxtSeparator()` |

**Alanlar**

- 2035 · `public int TraderId`
- 2036 · `public string TraderName`
- 2039 · `public string SymbolName`
- 2040 · `public string SymbolPeriod`
- 2041 · `public string SystemId`
- 2042 · `public string SystemName`
- 2043 · `public string StrategyId`
- 2044 · `public string StrategyName`
- 2046 · `public string LastExecutionId`
- 2047 · `public string LastExecutionTime`
- 2048 · `public string LastExecutionTimeStart`
- 2049 · `public string LastExecutionTimeStop`
- 2050 · `public string LastExecutionTimeInMSec`
- 2051 · `public string LastResetTime`
- 2052 · `public string LastStatisticsCalculationTime`
- 2055 · `public int ToplamBarSayisi`
- 2056 · `public int SecilenBarNumarasi`
- 2057 · `public string SecilenBarTarihSaati`
- 2058 · `public string SecilenBarTarihi`
- 2059 · `public string SecilenBarSaati`
- 2061 · `public string IlkBarTarihSaati`
- 2062 · `public string IlkBarTarihi`
- 2063 · `public string IlkBarSaati`
- 2065 · `public string SonBarTarihSaati`
- 2066 · `public string SonBarTarihi`
- 2067 · `public string SonBarSaati`
- 2069 · `public int IlkBarIndex`
- 2070 · `public int SonBarIndex`
- 2071 · `public double SonBarAcilisFiyati`
- 2072 · `public double SonBarYuksekFiyati`
- 2073 · `public double SonBarDusukFiyati`
- 2074 · `public double SonBarKapanisFiyati`
- 2075 · `public double SecilenBarAcilisFiyati`
- 2076 · `public double SecilenBarYuksekFiyati`
- 2077 · `public double SecilenBarDusukFiyati`
- 2078 · `public double SecilenBarKapanisFiyati`
- 2081 · `public double ToplamGecenSureAy`
- 2082 · `public double ToplamGecenSureHafta`
- 2083 · `public int ToplamGecenSureGun`
- 2084 · `public int ToplamGecenSureSaat`
- 2085 · `public int ToplamGecenSureDakika`
- 2086 · `public double OrtAylikIslemSayisi`
- 2087 · `public double OrtHaftalikIslemSayisi`
- 2088 · `public double OrtGunlukIslemSayisi`
- 2089 · `public double OrtSaatlikIslemSayisi`
- 2092 · `public double IlkBakiyeFiyat`
- 2093 · `public double IlkBakiyePuan`
- 2094 · `public double BakiyeFiyat`
- 2095 · `public double BakiyePuan`
- 2096 · `public double GetiriFiyat`
- 2097 · `public double GetiriPuan`
- 2098 · `public double GetiriFiyatYuzde`
- 2099 · `public double GetiriPuanYuzde`
- 2100 · `public double BakiyeFiyatNet`
- 2101 · `public double BakiyePuanNet`
- 2102 · `public double GetiriFiyatNet`
- 2103 · `public double GetiriPuanNet`
- 2104 · `public double GetiriFiyatYuzdeNet`
- 2105 · `public double GetiriPuanYuzdeNet`
- 2106 · `public int GetiriFiyatTipi`
- 2115 · `public double MinBakiyeFiyat`
- 2116 · `public double MaxBakiyeFiyat`
- 2117 · `public double MinBakiyePuan`
- 2118 · `public double MaxBakiyePuan`
- 2119 · `public double MinBakiyeFiyatYuzde`
- 2120 · `public double MaxBakiyeFiyatYuzde`
- 2121 · `public double MinBakiyePuanYuzde`
- 2122 · `public double MaxBakiyePuanYuzde`
- 2123 · `public int MinBakiyeFiyatIndex`
- 2124 · `public int MaxBakiyeFiyatIndex`
- 2125 · `public int MinBakiyePuanIndex`
- 2126 · `public int MaxBakiyePuanIndex`
- 2127 · `public double MinBakiyeFiyatNet`
- 2128 · `public double MaxBakiyeFiyatNet`
- 2129 · `public int MinBakiyeFiyatNetIndex`
- 2130 · `public int MaxBakiyeFiyatNetIndex`
- 2131 · `public double MinBakiyeFiyatNetYuzde`
- 2132 · `public double MaxBakiyeFiyatNetYuzde`
- 2135 · `public int IslemSayisi`
- 2136 · `public int AlisSayisi`
- 2137 · `public int SatisSayisi`
- 2138 · `public int FlatSayisi`
- 2139 · `public int PassSayisi`
- 2140 · `public int KarAlSayisi`
- 2141 · `public int ZararKesSayisi`
- 2142 · `public int KazandiranIslemSayisi`
- 2143 · `public int KaybettirenIslemSayisi`
- 2144 · `public int NotrIslemSayisi`
- 2145 · `public int KazandiranAlisSayisi`
- 2146 · `public int KaybettirenAlisSayisi`
- 2147 · `public int NotrAlisSayisi`
- 2148 · `public int KazandiranSatisSayisi`
- 2149 · `public int KaybettirenSatisSayisi`
- 2150 · `public int NotrSatisSayisi`
- 2153 · `public int AlKomutSayisi`
- 2154 · `public int SatKomutSayisi`
- 2155 · `public int PasGecKomutSayisi`
- 2156 · `public int KarAlKomutSayisi`
- 2157 · `public int ZararKesKomutSayisi`
- 2158 · `public int FlatOlKomutSayisi`
- 2161 · `public int KomisyonIslemSayisi`
- 2162 · `public double KomisyonVarlikAdedSayisi`
- 2163 · `public double KomisyonVarlikAdedSayisiMicro`
- 2164 · `public double KomisyonCarpan`
- 2165 · `public double KomisyonFiyat`
- 2166 · `public double KomisyonFiyatYuzde`
- 2167 · `public bool KomisyonuDahilEt`
- 2170 · `public double KarZararFiyat`
- 2171 · `public double KarZararFiyatYuzde`
- 2172 · `public double KarZararPuan`
- 2173 · `public double ToplamKarFiyat`
- 2174 · `public double ToplamZararFiyat`
- 2175 · `public double NetKarFiyat`
- 2176 · `public double ToplamKarPuan`
- 2177 · `public double ToplamZararPuan`
- 2178 · `public double NetKarPuan`
- 2179 · `public double MaxKarFiyat`
- 2180 · `public double MaxZararFiyat`
- 2181 · `public double MaxKarFiyatNet`
- 2182 · `public double MaxZararFiyatNet`
- 2183 · `public double MaxKarPuan`
- 2184 · `public double MaxZararPuan`
- 2185 · `public int MaxZararFiyatIndex`
- 2186 · `public int MaxKarFiyatIndex`
- 2187 · `public int MaxZararPuanIndex`
- 2188 · `public int MaxKarPuanIndex`
- 2189 · `public int KardaBarSayisi`
- 2190 · `public int ZarardaBarSayisi`
- 2191 · `public double KarliIslemOrani`
- 2194 · `public double GetiriMaxDD`
- 2195 · `public string GetiriMaxDDTarih`
- 2196 · `public double GetiriMaxKayip`
- 2197 · `public double GetiriMaxDDPuan`
- 2198 · `public string GetiriMaxDDPuanTarih`
- 2199 · `public double GetiriMaxKayipPuan`
- 2200 · `public double GetiriMaxDDNet`
- 2201 · `public string GetiriMaxDDNetTarih`
- 2202 · `public double GetiriMaxKayipNet`
- 2203 · `public double ProfitFactor`
- 2204 · `public double ProfitFactorPuan`
- 2205 · `public double ProfitFactorNet`
- 2206 · `public double ProfitFactorSistem`
- 2209 · `public string Sinyal`
- 2210 · `public string SonYon`
- 2211 · `public string PrevYon`
- 2212 · `public double SonFiyat`
- 2213 · `public double SonAFiyat`
- 2214 · `public double SonSFiyat`
- 2215 · `public double SonFFiyat`
- 2216 · `public double SonPFiyat`
- 2217 · `public double PrevFiyat`
- 2218 · `public int SonBarNo`
- 2219 · `public int SonABarNo`
- 2220 · `public int SonSBarNo`
- 2221 · `public int SonFBarNo`
- 2222 · `public int SonPBarNo`
- 2223 · `public int PrevBarNo`
- 2224 · `public int PrevABarNo`
- 2225 · `public int PrevSBarNo`
- 2226 · `public int PrevFBarNo`
- 2227 · `public int PrevPBarNo`
- 2228 · `public double PrevAFiyat`
- 2229 · `public double PrevSFiyat`
- 2230 · `public double PrevFFiyat`
- 2231 · `public double PrevPFiyat`
- 2232 · `public string EmirKomut`
- 2233 · `public string EmirStatus`
- 2236 · `public double HisseSayisi`
- 2237 · `public double KontratSayisi`
- 2238 · `public double VarlikAdedCarpani`
- 2239 · `public double VarlikAdedSayisi`
- 2240 · `public double VarlikAdedSayisiMicro`
- 2241 · `public double SonVarlikAdedSayisi`
- 2242 · `public double SonVarlikAdedSayisiMicro`
- 2243 · `public double PrevVarlikAdedSayisiMicro`
- 2244 · `public double KaymaMiktari`
- 2245 · `public bool KaymayiDahilEt`
- 2247 · `public bool MicroLotSizeEnabled`
- 2248 · `public bool PyramidingEnabled`
- 2249 · `public bool MaxPositionSizeEnabled`
- 2250 · `public double MaxPositionSize`
- 2251 · `public double MaxPositionSizeMicro`
- 2254 · `public double GetiriPuanBuAy`
- 2255 · `public double GetiriPuanAy1`
- 2256 · `public double GetiriPuanAy2`
- 2257 · `public double GetiriPuanAy3`
- 2258 · `public double GetiriPuanAy4`
- 2259 · `public double GetiriPuanAy5`
- 2260 · `public double GetiriPuanBuHafta`
- 2261 · `public double GetiriPuanHafta1`
- 2262 · `public double GetiriPuanHafta2`
- 2263 · `public double GetiriPuanHafta3`
- 2264 · `public double GetiriPuanHafta4`
- 2265 · `public double GetiriPuanHafta5`
- 2266 · `public double GetiriPuanBuGun`
- 2267 · `public double GetiriPuanGun1`
- 2268 · `public double GetiriPuanGun2`
- 2269 · `public double GetiriPuanGun3`
- 2270 · `public double GetiriPuanGun4`
- 2271 · `public double GetiriPuanGun5`
- 2272 · `public double GetiriPuanBuSaat`
- 2273 · `public double GetiriPuanSaat1`
- 2274 · `public double GetiriPuanSaat2`
- 2275 · `public double GetiriPuanSaat3`
- 2276 · `public double GetiriPuanSaat4`
- 2277 · `public double GetiriPuanSaat5`
- 2279 · `public double GetiriFiyatBuAy`
- 2280 · `public double GetiriFiyatAy1`
- 2281 · `public double GetiriFiyatAy2`
- 2282 · `public double GetiriFiyatAy3`
- 2283 · `public double GetiriFiyatAy4`
- 2284 · `public double GetiriFiyatAy5`
- 2285 · `public double GetiriFiyatBuHafta`
- 2286 · `public double GetiriFiyatHafta1`
- 2287 · `public double GetiriFiyatHafta2`
- 2288 · `public double GetiriFiyatHafta3`
- 2289 · `public double GetiriFiyatHafta4`
- 2290 · `public double GetiriFiyatHafta5`
- 2291 · `public double GetiriFiyatBuGun`
- 2292 · `public double GetiriFiyatGun1`
- 2293 · `public double GetiriFiyatGun2`
- 2294 · `public double GetiriFiyatGun3`
- 2295 · `public double GetiriFiyatGun4`
- 2296 · `public double GetiriFiyatGun5`
- 2297 · `public double GetiriFiyatBuSaat`
- 2298 · `public double GetiriFiyatSaat1`
- 2299 · `public double GetiriFiyatSaat2`
- 2300 · `public double GetiriFiyatSaat3`
- 2301 · `public double GetiriFiyatSaat4`
- 2302 · `public double GetiriFiyatSaat5`
- 2304 · `public double GetiriFiyatNetBuAy`
- 2305 · `public double GetiriFiyatNetAy1`
- 2306 · `public double GetiriFiyatNetAy2`
- 2307 · `public double GetiriFiyatNetAy3`
- 2308 · `public double GetiriFiyatNetAy4`
- 2309 · `public double GetiriFiyatNetAy5`
- 2310 · `public double GetiriFiyatNetBuHafta`
- 2311 · `public double GetiriFiyatNetHafta1`
- 2312 · `public double GetiriFiyatNetHafta2`
- 2313 · `public double GetiriFiyatNetHafta3`
- 2314 · `public double GetiriFiyatNetHafta4`
- 2315 · `public double GetiriFiyatNetHafta5`
- 2316 · `public double GetiriFiyatNetBuGun`
- 2317 · `public double GetiriFiyatNetGun1`
- 2318 · `public double GetiriFiyatNetGun2`
- 2319 · `public double GetiriFiyatNetGun3`
- 2320 · `public double GetiriFiyatNetGun4`
- 2321 · `public double GetiriFiyatNetGun5`
- 2322 · `public double GetiriFiyatNetBuSaat`
- 2323 · `public double GetiriFiyatNetSaat1`
- 2324 · `public double GetiriFiyatNetSaat2`
- 2325 · `public double GetiriFiyatNetSaat3`
- 2326 · `public double GetiriFiyatNetSaat4`
- 2327 · `public double GetiriFiyatNetSaat5`

<a id="cs54-2893"></a>
### Statistics.OptimizationSummaryMinimal

`AlgoTrade.Core.Trading.Statistics` · `public struct OptimizationSummaryMinimal` · [L2893](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L2893)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2978 | `public static string` | `GetCsvHeader()` |
| 2998 | `public string` | `ToCsvRow()` |
| 3018 | `public string` | `ToTxtRow()` |
| 3047 | `public static string` | `GetTxtHeader()` |
| 3076 | `public static string` | `GetTxtSeparator()` |

**Alanlar**

- 2896 · `public int TraderId`
- 2897 · `public string TraderName`
- 2898 · `public string Symbol`
- 2899 · `public string Period`
- 2900 · `public string StrategyId`
- 2901 · `public string StrategyName`
- 2904 · `public string ExecutionId`
- 2905 · `public string ExecutionTime`
- 2906 · `public string ExecutionTimeMs`
- 2909 · `public int ToplamBarSayisi`
- 2910 · `public string IlkBarTarihi`
- 2911 · `public string SonBarTarihi`
- 2914 · `public int IslemSayisi`
- 2915 · `public int AlisSayisi`
- 2916 · `public int SatisSayisi`
- 2917 · `public int FlatSayisi`
- 2918 · `public int PassSayisi`
- 2919 · `public int KazandiranIslemSayisi`
- 2920 · `public int KaybettirenIslemSayisi`
- 2921 · `public int NotrIslemSayisi`
- 2924 · `public double IlkBakiyeFiyat`
- 2925 · `public double BakiyeFiyat`
- 2926 · `public double GetiriFiyat`
- 2927 · `public double GetiriFiyatYuzde`
- 2930 · `public double KomisyonFiyat`
- 2931 · `public double KomisyonFiyatYuzde`
- 2934 · `public double BakiyeFiyatNet`
- 2935 · `public double GetiriFiyatNet`
- 2936 · `public double GetiriFiyatYuzdeNet`
- 2939 · `public double MinBakiyeFiyat`
- 2940 · `public double MaxBakiyeFiyat`
- 2941 · `public double MinBakiyeFiyatYuzde`
- 2942 · `public double MaxBakiyeFiyatYuzde`
- 2943 · `public double MinBakiyePuanYuzde`
- 2944 · `public double MaxBakiyePuanYuzde`
- 2945 · `public double MinBakiyeFiyatNet`
- 2946 · `public double MaxBakiyeFiyatNet`
- 2947 · `public double MinBakiyeFiyatNetYuzde`
- 2948 · `public double MaxBakiyeFiyatNetYuzde`
- 2951 · `public double ProfitFactor`
- 2952 · `public double ProfitFactorPuan`
- 2953 · `public double ProfitFactorNet`
- 2954 · `public double KarliIslemOrani`
- 2955 · `public double GetiriMaxDD`
- 2956 · `public double GetiriMaxDDNet`
- 2957 · `public double GetiriMaxKayip`
- 2958 · `public double GetiriMaxKayipNet`
- 2959 · `public string GetiriMaxDDTarih`
- 2960 · `public string GetiriMaxDDNetTarih`
- 2961 · `public double ScoreFiyatNet`
- 2962 · `public double ScoreFiyat`
- 2963 · `public double ScorePuan`
- 2966 · `public double VarlikAdedSayisi`
- 2967 · `public double VarlikAdedSayisiMicro`
- 2968 · `public double SonVarlikAdedSayisi`
- 2969 · `public double SonVarlikAdedSayisiMicro`
- 2970 · `public double KomisyonCarpan`
- 2971 · `public bool MicroLotSizeEnabled`
- 2972 · `public bool PyramidingEnabled`
- 2973 · `public bool MaxPositionSizeEnabled`

<a id="cs55"></a>
## Status.cs

[src/AlgoTrade.Core/Trading/Core/Status.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Status.cs) · 252 kaynak satırı

<a id="cs55-7"></a>
### Status

`AlgoTrade.Core.Trading.Core` · `public class Status` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Status.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 147 | `public` | `Status()` |
| 157 | `public Status` | `Reset()` |
| 244 | `public Status` | `Init()` |

**Özellikler**

- 11 · `public int IslemSayisi`
- 12 · `public int KazandiranIslemSayisi`
- 13 · `public int KaybettirenIslemSayisi`
- 14 · `public int NotrIslemSayisi`
- 16 · `public int KazandiranAlisSayisi`
- 17 · `public int KaybettirenAlisSayisi`
- 18 · `public int NotrAlisSayisi`
- 20 · `public int KazandiranSatisSayisi`
- 21 · `public int KaybettirenSatisSayisi`
- 22 · `public int NotrSatisSayisi`
- 24 · `public int AlisSayisi`
- 25 · `public int SatisSayisi`
- 26 · `public int FlatSayisi`
- 27 · `public int PassSayisi`
- 29 · `public int KarAlSayisi`
- 30 · `public int ZararKesSayisi`
- 36 · `public int AlKomutSayisi`
- 37 · `public int SatKomutSayisi`
- 38 · `public int PasGecKomutSayisi`
- 39 · `public int KarAlKomutSayisi`
- 40 · `public int ZararKesKomutSayisi`
- 41 · `public int FlatOlKomutSayisi`
- 47 · `public int KardaBarSayisi`
- 48 · `public int ZarardaBarSayisi`
- 54 · `public double KarZararPuan`
- 55 · `public double KarZararFiyat`
- 56 · `public double KarZararPuanYuzde`
- 57 · `public double KarZararFiyatYuzde`
- 63 · `public int KomisyonIslemSayisi`
- 64 · `public double KomisyonVarlikAdedSayisi`
- 65 · `public double KomisyonVarlikAdedSayisiMicro`
- 66 · `public double KomisyonCarpan`
- 67 · `public double KomisyonFiyat`
- 73 · `public double KaymaMiktari`
- 79 · `public double VarlikAdedSayisi`
- 80 · `public double VarlikAdedSayisiMicro`
- 81 · `public double VarlikAdedCarpani`
- 82 · `public double KontratSayisi`
- 83 · `public double HisseSayisi`
- 89 · `public double IlkBakiyeFiyat`
- 90 · `public double IlkBakiyePuan`
- 91 · `public double BakiyeFiyat`
- 92 · `public double BakiyePuan`
- 98 · `public double GetiriFiyat`
- 99 · `public double GetiriPuan`
- 100 · `public double GetiriFiyatYuzde`
- 101 · `public double GetiriPuanYuzde`
- 107 · `public double BakiyeFiyatNet`
- 108 · `public double BakiyePuanNet`
- 109 · `public double GetiriFiyatNet`
- 110 · `public double GetiriPuanNet`
- 111 · `public double GetiriFiyatYuzdeNet`
- 112 · `public double GetiriPuanYuzdeNet`
- 127 · `public string GetiriFiyatTipi`
- 129 · `public bool MicroLotSizeEnabled`
- 135 · `public double NetKarPuan`
- 136 · `public double ToplamKarPuan`
- 137 · `public double ToplamZararPuan`
- 139 · `public double NetKarFiyat`
- 140 · `public double ToplamKarFiyat`
- 141 · `public double ToplamZararFiyat`

<a id="cs56"></a>
## TimeUtils.cs

[src/AlgoTrade.Core/Trading/Core/TimeUtils.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/TimeUtils.cs) · 220 kaynak satırı

<a id="cs56-10"></a>
### TimeUtils

`AlgoTrade.Core.Trading.Core` · `public class TimeUtils` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/TimeUtils.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 49 | `public` | `TimeUtils()` |
| 59 | `public void` | `SetTrader(SingleTrader trader)` |
| 67 | `public TimeUtils` | `Reset()` |
| 93 | `public TimeUtils` | `Init()` |
| 95 | `public TimeUtils` | `InitOrReuse()` |
| 104 | `public void` | `UpdateTime(DateTime barTime)` |
| 117 | `private void` | `UpdateSessionStatus()` |
| 135 | `public bool` | `IsWithinTradingHours()` |
| 146 | `public bool` | `ShouldCloseDayEndPosition()` |
| 158 | `public int` | `check_bar_time_with(int barIndex, string timeStr)` |
| 179 | `public int` | `check_bar_date_with(int barIndex, string dateStr)` |
| 200 | `public int` | `check_bar_date_time_with(int barIndex, string dateTimeStr)` |

**Özellikler**

- 12 · `private SingleTrader Trader`
- 16 · `public bool TimeFilteringEnabled`
- 17 · `public bool GunSonuPozKapatEnabled`
- 18 · `public bool GunBasiPozAcEnabled`
- 24 · `public TimeOnly BaslangicSaati`
- 25 · `public TimeOnly BitisSaati`
- 26 · `public TimeOnly GunSonuKapatmaSaati`
- 32 · `public DateTime CurrentBarTime`
- 33 · `public TimeOnly CurrentTime`
- 34 · `public DateOnly CurrentDate`
- 40 · `public bool IsInTradingSession`
- 41 · `public bool IsFirstBarOfDay`
- 42 · `public bool IsLastBarOfDay`
- 43 · `public bool IsAfterCloseTime`

<a id="cs57"></a>
## TradeSignals.cs

[src/AlgoTrade.Core/Trading/Core/TradeSignals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/TradeSignals.cs) · 17 kaynak satırı

<a id="cs57-6"></a>
### TradeSignals

`AlgoTrade.Core.Trading.Core` · `public enum TradeSignals` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/TradeSignals.cs#L6)

`None` · `Buy` · `Sell` · `TakeProfit` · `StopLoss` · `Flat` · `Skip`

<a id="cs58"></a>
## VirtualPositionConfirmer.cs

[src/AlgoTrade.Core/Trading/Core/VirtualPositionConfirmer.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/VirtualPositionConfirmer.cs) · 176 kaynak satırı

<a id="cs58-8"></a>
### SignalConflictMode

`AlgoTrade.Core.Trading.Core` · `public enum SignalConflictMode` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/VirtualPositionConfirmer.cs#L8)

`CancelAndRestart` · `LockAndIgnore`

<a id="cs58-35"></a>
### VirtualPositionConfirmer

`AlgoTrade.Core.Trading.Core` · `public class VirtualPositionConfirmer` · [L35](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/VirtualPositionConfirmer.cs#L35)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 75 | `public void` | `Reset()` |
| 88 | `public TradeSignals` | `Resolve(string currentYon, TradeSignals rawSignal, double currentPrice)` |
| 153 | `private bool` | `IsThresholdReached(string yon, double entryPrice, double currentPrice)` |

**Özellikler**

- 40 · `public bool ThresholdIsPercentage`
- 43 · `public double ProfitThreshold`
- 46 · `public double LossThreshold`
- 49 · `public ConfirmationTrigger Trigger`
- 52 · `public SignalConflictMode ConflictMode`
- 58 · `public bool FlattenImmediatelyOnFlatSignal`
- 69 · `public string? VirtualYon`
- 70 · `public double VirtualEntryPrice`
- 71 · `public bool IsConfirmed`

**Alanlar**

- 64 · `private string? _virtualYon`
- 65 · `private double _virtualEntryPrice`
- 66 · `private bool _confirmed`

<a id="cs59"></a>
## zTradeStatistics.cs

[src/AlgoTrade.Core/Trading/Core/zTradeStatistics.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/zTradeStatistics.cs) · 163 kaynak satırı

<a id="cs59-10"></a>
### TradeStatistics

`AlgoTrade.Core.Trading.Statistics` · `public class TradeStatistics` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/zTradeStatistics.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 27 | `public` | `TradeStatistics()` |
| 83 | `public void` | `AddTrade(double pnl)` |
| 103 | `public void` | `UpdateDrawdown(double currentDrawdown, double currentDrawdownPct)` |
| 114 | `public void` | `Reset()` |
| 129 | `public string` | `GetSummary()` |
| 152 | `private double` | `CalculateStdDev(List<double> values)` |

**Özellikler**

- 14 · `public int TotalTrades`
- 15 · `public int WinningTrades`
- 16 · `public int LosingTrades`
- 17 · `public double TotalProfit`
- 18 · `public double TotalLoss`
- 19 · `public double MaxDrawdown`
- 20 · `public double MaxDrawdownPct`
- 21 · `public List<double> Returns`
- 40 · `public double NetProfit`
- 45 · `public double WinRate`
- 50 · `public double AverageWin`
- 55 · `public double AverageLoss`
- 60 · `public double ProfitFactor`
- 65 · `public double SharpeRatio`

<a id="cs60"></a>
## EquityCurveFilterConfigLoader.cs

[src/AlgoTrade.Core/Trading/EquityCurve/EquityCurveFilterConfigLoader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/EquityCurve/EquityCurveFilterConfigLoader.cs) · 181 kaynak satırı

<a id="cs60-11"></a>
### EquityCurveFilterConfiguration

`AlgoTrade.Core.Trading.EquityCurve` · `public class EquityCurveFilterConfiguration` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/EquityCurve/EquityCurveFilterConfigLoader.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 21 | `public` | `EquityCurveFilterConfiguration()` |
| 23 | `public` | `EquityCurveFilterConfiguration(string version, string displayName = "")` |
| 32 | `public string` | `GetDisplayString()` |

**Özellikler**

- 13 · `public string Version`
- 14 · `public string DisplayName`
- 15 · `public bool Enabled`
- 16 · `public bool ThresholdTypeIsPercent`
- 17 · `public double ProfitThreshold`
- 18 · `public double LossThreshold`
- 19 · `public ConfirmationTrigger Trigger`

<a id="cs60-44"></a>
### EquityCurveFilterConfigLoader

`AlgoTrade.Core.Trading.EquityCurve` · `public class EquityCurveFilterConfigLoader` · [L44](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/EquityCurve/EquityCurveFilterConfigLoader.cs#L44)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 49 | `public` | `EquityCurveFilterConfigLoader(string configFilePath)` |
| 57 | `public void` | `LoadFromFile()` |
| 92 | `private EquityCurveFilterConfiguration` | `ParseConfigurationLine(string line)` |
| 148 | `public List<EquityCurveFilterConfiguration>` | `GetAllConfigurations()` |
| 156 | `public List<string>` | `GetVersions()` |
| 166 | `public EquityCurveFilterConfiguration?` | `GetConfiguration(string version)` |
| 175 | `public EquityCurveFilterConfiguration?` | `GetFirstConfiguration()` |

**Alanlar**

- 46 · `private readonly string _configFilePath`
- 47 · `private List<EquityCurveFilterConfiguration> _configurations`

<a id="cs176"></a>
## StatisticsExporter.cs

[src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs) · 2432 kaynak satırı

<a id="cs176-13"></a>
### StatisticsExporter

`AlgoTrade.Core.Trading.Utils` · `public class StatisticsExporter` · [L13](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L13)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public` | `StatisticsExporter(StatisticsModel statistics)` |
| 23 | `public void` | `SaveToTxt(string filePath)` |
| 53 | `private void` | `AppendPeriodicReturnsTables(StringBuilder sb)` |
| 101 | `public void` | `SaveToCsv(string filePath)` |
| 116 | `public void` | `SaveListsToTxt(string filePath)` |
| 241 | `public void` | `SaveListsToTxtFromConfig(string filePath, string configPath = "inputs/StatisticsExporterConfig.json", string version = "v1")` |
| 288 | `public void` | `SaveListsToCsvFromConfig(string filePath, string configPath = "inputs/StatisticsExporterConfig.json", string version = "v1")` |
| 318 | `public void` | `SavePerformansToTxtFromConfig(string filePath, string configPath = "inputs/StatisticsExporterConfig.json", string version = "v1")` |
| 376 | `public void` | `SavePerformansToCsvFromConfig(string filePath, string configPath = "inputs/StatisticsExporterConfig.json", string version = "v1")` |
| 408 | `public void` | `SaveListsToCsv(string filePath)` |
| 487 | `public void` | `SaveToTxtMinimal(string filePath)` |
| 509 | `public void` | `SaveToCsvMinimal(string filePath)` |
| 524 | `public void` | `SaveListsToTxtMinimal(string filePath)` |
| 593 | `public void` | `SaveListsToCsvMinimal(string filePath)` |
| 638 | `public void` | `SaveToTxtFormatted(string filePath)` |
| 644 | `public void` | `SaveToTxtGrid(string filePath, TraderReportContext reportContext = TraderReportContext.SingleTrader)` |
| 650 | `public void` | `SaveToTxtMinimalGrid(string filePath, TraderReportContext reportContext = TraderReportContext.SingleTrader)` |
| 656 | `public void` | `SaveToTxtMinimalFormatted(string filePath)` |
| 684 | `public void` | `AppendToOptimizationCsv(string filePath, bool writeHeader = false, bool useMinimal = false)` |
| 704 | `public void` | `AppendToOptimizationTxt(string filePath, bool writeHeader = false, bool useMinimal = false)` |
| 737 | `public StringBuilder` | `GetStatisticsHeaderRow(string separator = "\|")` |
| 753 | `public StringBuilder` | `GetStatisticsDataRow(string separator = "\|")` |
| 777 | `public static List<(string Field, string Header, int Width)>` | `LoadOptimizationColumns( string configPath, string profile = "Full")` |
| 788 | `private static void` | `WriteAllTextShared(string filePath, string content)` |
| 795 | `private static StreamWriter` | `CreateSharedWriter(string filePath)` |
| 801 | `private static void` | `AppendAllTextShared(string filePath, string content)` |
| 808 | `private string` | `BuildDetailedReport()` |
| 1397 | `private static int` | `GridTotalWidthForColumns(int columns)` |
| 1400 | `private static string` | `GridCenterText(string text, int width)` |
| 1409 | `private static List<string>` | `BuildGridSectionBox(string title, (string Label, string Key)[] rows, Func<string, string> getValue)` |
| 1429 | `private static void` | `AppendGridReportFrame(StringBuilder sb, string title, int totalWidth)` |
| 1445 | `public static string` | `BuildMultipleTraderGridReport( string reportTitle, IReadOnlyList<(string Name, Dictionary<string, string> Map)> rows, bool minimal, TraderReportContext reportContext = TraderReportContext.MultipleTrader)` |
| 1526 | `private string` | `BuildGridReportGeneric( string reportTitle, (string Title, (string Label, string Key)[] Rows)[] allSections, string[] defaultOrder, GridReportSectionConfig? userConfig, Func<string, string> getValue)` |
| 1589 | `private string` | `BuildGridReport(TraderReportContext reportContext)` |
| 1762 | `private string` | `BuildMinimalGridReport(TraderReportContext reportContext)` |
| 1777 | `private static GridReportModeConfig?` | `SelectGridReportModeConfig(GridReportConfig? config, TraderReportContext reportContext)` |
| 1793 | `private static GridReportConfig?` | `LoadGridReportConfig()` |
| 1811 | `private static string?` | `ResolveGridReportConfigPath()` |
| 1836 | `private static string?` | `ResolveStatisticsConfigPath()` |
| 1861 | `private static string?` | `ResolveConfigPath(string configPath)` |
| 1902 | `private static bool` | `IsLeftAlignedField(string field)` |
| 1907 | `private static bool` | `IsLeftAlignedPerformansField(string field)` |
| 1916 | `private string` | `GetColumnValueByField(int i, string field)` |
| 1993 | `private string` | `GetPerformansColumnValueByField(StatisticsModel.PerformansRow row, int rowIndex, string field)` |

**Alanlar**

- 15 · `private const string Separator`
- 16 · `private readonly StatisticsModel _statistics`
- 1117 · `private static readonly (string Title, (string Label, string Key)[] Rows)[] GridReportSections`
- 1378 · `private static readonly string[] GridReportDefaultOrder`
- 1392 · `private const int GridColBoxWidth`
- 1393 · `private const int GridColSlotWidth`
- 1394 · `private const int GridGap`
- 1395 · `private const int GridDefaultColumns`
- 1608 · `private static readonly (string Title, (string Label, string Key)[] Rows)[] GridMinimalReportSections`
- 1753 · `private static readonly string[] GridMinimalReportDefaultOrder`

<a id="cs176-2029"></a>
### StatisticsExporter.GridReportConfig

`AlgoTrade.Core.Trading.Utils` · `private sealed class GridReportConfig` · [L2029](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2029)

**Özellikler**

- 2031 · `public GridReportModeConfig? SingleTrader`
- 2032 · `public GridReportModeConfig? MultipleTrader`
- 2033 · `public GridReportModeConfig? ConfirmingSingleTrader`
- 2034 · `public GridReportModeConfig? ConfirmingMultipleTrader`

<a id="cs176-2037"></a>
### StatisticsExporter.GridReportModeConfig

`AlgoTrade.Core.Trading.Utils` · `private sealed class GridReportModeConfig` · [L2037](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2037)

**Özellikler**

- 2039 · `public GridReportSectionConfig? Full`
- 2040 · `public GridReportSectionConfig? Minimal`

<a id="cs176-2043"></a>
### StatisticsExporter.GridReportSectionConfig

`AlgoTrade.Core.Trading.Utils` · `private sealed class GridReportSectionConfig` · [L2043](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2043)

**Özellikler**

- 2045 · `public int columns`
- 2051 · `public List<string>? sections`

<a id="cs176-2054"></a>
### StatisticsExporter.StatisticsExporterConfig

`AlgoTrade.Core.Trading.Utils` · `private sealed class StatisticsExporterConfig` · [L2054](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2054)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2066 | `public List<ColumnConfig>?` | `TryGetColumns(string version = "v1")` |
| 2099 | `public List<ColumnConfig>` | `GetEnabledColumns(string version = "v1")` |
| 2106 | `public List<ColumnConfig>?` | `TryGetColumnsFromPerformans(string version = "v1")` |
| 2130 | `public List<ColumnConfig>` | `GetEnabledColumnsFromPerformans(string version = "v1")` |
| 2137 | `public List<ColumnConfig>` | `GetEnabledStatisticsColumns(string version = "v1")` |
| 2160 | `public List<ColumnConfig>` | `GetEnabledOptimizationColumns(string profile = "Full")` |
| 2194 | `private static void` | `NormalizeColumns(List<ColumnConfig> cols)` |
| 2262 | `private static void` | `NormalizePerformansColumns(List<ColumnConfig> cols)` |

**Özellikler**

- 2057 · `public ListOutputs? listOutputs`
- 2060 · `public SingleTraderNode? SingleTrader`
- 2061 · `public SingleTraderNode? SngleTrader`
- 2062 · `public SingleTraderNode? ngleTrader`
- 2064 · `public SingleTraderOptimizationNode? SingleTraderOptimization`

<a id="cs176-2301"></a>
### StatisticsExporter.SingleTraderNode

`AlgoTrade.Core.Trading.Utils` · `private sealed class SingleTraderNode` · [L2301](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2301)

**Özellikler**

- 2303 · `public SingleTraderListsNode? SingleTraderLists`
- 2304 · `public SingleTraderListsNode? SngleTraderLsts`
- 2305 · `public SingleTraderPerformansNode? SingleTraderPerformans`
- 2306 · `public SingleTraderPerformansNode? SngleTraderPerformans`
- 2307 · `public SingleTraderPerformansNode? ngleTraderPerformans`
- 2308 · `public SingleTraderStatisticsNode? SingleTraderStatistics`

<a id="cs176-2311"></a>
### StatisticsExporter.VersionedColumnsNode

`AlgoTrade.Core.Trading.Utils` · `private sealed class VersionedColumnsNode` · [L2311](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2311)

**Özellikler**

- 2313 · `public string? Name`
- 2314 · `public string? Description`
- 2315 · `public List<ColumnConfig>? columns`

<a id="cs176-2318"></a>
### StatisticsExporter.SingleTraderStatisticsNode

`AlgoTrade.Core.Trading.Utils` · `private sealed class SingleTraderStatisticsNode` · [L2318](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2318)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2327 | `public List<ColumnConfig>?` | `GetColumnsByVersion(string version)` |

**Özellikler**

- 2321 · `public List<ColumnConfig> columns`
- 2324 · `public Dictionary<string, JsonElement>? Versions`

<a id="cs176-2335"></a>
### StatisticsExporter.SingleTraderListsNode

`AlgoTrade.Core.Trading.Utils` · `private sealed class SingleTraderListsNode` · [L2335](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2335)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2352 | `public List<ColumnConfig>?` | `GetColumnsByVersion(string version)` |

**Özellikler**

- 2337 · `public int version`
- 2338 · `public string? description`
- 2340 · `public ListOutputs? listOutputs`
- 2343 · `public TraderListProfile? Full`
- 2344 · `public TraderListProfile? Minimal`
- 2346 · `public ListOutputs? lstOutputs`
- 2349 · `public Dictionary<string, JsonElement>? Versions`

<a id="cs176-2360"></a>
### StatisticsExporter.TraderListProfile

`AlgoTrade.Core.Trading.Utils` · `private sealed class TraderListProfile` · [L2360](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2360)

**Özellikler**

- 2362 · `public int? version`
- 2363 · `public int? verson`
- 2364 · `public string? description`
- 2365 · `public string? descrpton`
- 2366 · `public ListOutputs? listOutputs`
- 2367 · `public ListOutputs? lstOutputs`

<a id="cs176-2370"></a>
### StatisticsExporter.SingleTraderPerformansNode

`AlgoTrade.Core.Trading.Utils` · `private sealed class SingleTraderPerformansNode` · [L2370](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2370)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2383 | `public List<ColumnConfig>?` | `GetColumnsByVersion(string version)` |

**Özellikler**

- 2372 · `public int? version`
- 2373 · `public int? verson`
- 2374 · `public string? description`
- 2375 · `public string? descrpton`
- 2376 · `public TraderListProfile? Full`
- 2377 · `public TraderListProfile? Minimal`
- 2380 · `public Dictionary<string, JsonElement>? Versions`

<a id="cs176-2391"></a>
### StatisticsExporter.SingleTraderOptimizationNode

`AlgoTrade.Core.Trading.Utils` · `private sealed class SingleTraderOptimizationNode` · [L2391](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2391)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 2402 | `public List<ColumnConfig>?` | `GetColumnsByVersion(string version)` |

**Özellikler**

- 2393 · `public int version`
- 2394 · `public string? description`
- 2395 · `public TraderListProfile? Full`
- 2396 · `public TraderListProfile? Minimal`
- 2399 · `public Dictionary<string, JsonElement>? Versions`

<a id="cs176-2410"></a>
### StatisticsExporter.ListOutputs

`AlgoTrade.Core.Trading.Utils` · `private sealed class ListOutputs` · [L2410](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2410)

**Özellikler**

- 2412 · `public FullOutput? full`

<a id="cs176-2415"></a>
### StatisticsExporter.FullOutput

`AlgoTrade.Core.Trading.Utils` · `private sealed class FullOutput` · [L2415](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2415)

**Özellikler**

- 2417 · `public List<ColumnConfig> columns`
- 2418 · `public List<ColumnConfig>? optimizationSummary`
- 2419 · `public List<ColumnConfig>? optimizationResult`

<a id="cs176-2422"></a>
### StatisticsExporter.ColumnConfig

`AlgoTrade.Core.Trading.Utils` · `private sealed class ColumnConfig` · [L2422](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs#L2422)

**Özellikler**

- 2424 · `public string? field`
- 2425 · `public string? feld`
- 2426 · `public string? header`
- 2427 · `public int width`
- 2428 · `public int? wdth`
- 2429 · `public bool enabled`

<a id="cs177"></a>
## Utils.cs

[src/AlgoTrade.Core/Trading/Utils/Utils.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/Utils.cs) · 297 kaynak satırı

<a id="cs177-9"></a>
### Utils

`AlgoTrade.Core.Trading.Utils` · `public static class Utils` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/Utils.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 21 | `public static bool` | `YukarıKesti(int i, double[] data1, double[] data2)` |
| 43 | `public static bool` | `AsagiKesti(int i, double[] data1, double[] data2)` |
| 65 | `public static bool` | `YukarıKesti(int i, double[] data1, double value)` |
| 87 | `public static bool` | `AsagiKesti(int i, double[] data1, double value)` |
| 112 | `public static bool` | `Buyuk(int i, double[] data1, double[] data2)` |
| 132 | `public static bool` | `BuyukEsit(int i, double[] data1, double[] data2)` |
| 152 | `public static bool` | `Kucuk(int i, double[] data1, double[] data2)` |
| 172 | `public static bool` | `KucukEsit(int i, double[] data1, double[] data2)` |
| 192 | `public static bool` | `Esit(int i, double[] data1, double[] data2)` |
| 212 | `public static bool` | `Buyuk(int i, double[] data, double value)` |
| 223 | `public static bool` | `BuyukEsit(int i, double[] data, double value)` |
| 234 | `public static bool` | `Kucuk(int i, double[] data, double value)` |
| 245 | `public static bool` | `KucukEsit(int i, double[] data, double value)` |
| 256 | `public static bool` | `Esit(int i, double[] data, double value)` |
| 271 | `public static bool` | `IsValidIndex(int i, double[] data)` |
| 279 | `public static bool` | `IsValidIndex(int i, double[] data1, double[] data2)` |
| 288 | `public static bool` | `IsValidCrossoverIndex(int i, double[] data1, double[] data2)` |
