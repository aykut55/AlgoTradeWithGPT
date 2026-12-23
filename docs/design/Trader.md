# İşlem motoru için tasarım kararları

22 Aralık 2026 · [Mevcut mimari](README.md)

## Bugünkü sınır

Mevcut veri okuma, ayar, loglama, zamanlama ve web grafiği korunacak. Trader, Reset(), Init(), Run(int barIndex, bool isFirstBar, bool isLastBar) ve Terminate() metotlarını tanımlar. SingleTrader aktif barı ve indeksini takip eder, işlenen barları sayar ve ilk ve son barı loglar. MultipleTrader şimdilik temel metotları devralır. AlgoTrader her örneğinde bir TraderManager oluşturuyor. İlk hedef, tek sembol ve tek periyotta geçmiş CSV barlarıyla çalışan bir SingleTrader. Aşağıdaki hedefler henüz çalışan özellikler olarak kabul edilmemeli.

## Mevcut API

```csharp
var manager = algoTrader.TraderManager;
long id = Trader.GetNextId();
var single = manager.CreateSingleTrader(id);
var multiple = manager.CreateMultipleTrader();
var traders = manager.GetTraders();
manager.Remove(single);
manager.Clear();
```

Create metotları nesneyi oluşturup kaydeder. Dışarıda oluşturulan bir trader Add ile kaydedilebilir. Aynı nesne ikinci kez eklenirse false döner. Count, Add, Remove, GetTraders, Clear ve Dispose aynı kilidi kullanır. GetTraders o andaki referansları ayrı bir diziye alır. Barlar kopyalanmaz. Bu koruma kayıt koleksiyonu içindir. Trader iç durumunun paralel yürütülmesi henüz uygulanmadı.

Remove ve Clear yalnızca kayıtları kaldırır. AlgoTrader.Dispose yöneticiyi kapatır. Sonrasında Count sıfırdır ve kayıt işlemleri ObjectDisposedException üretir. Henüz otomatik trader başlatma ve çocuk trader yönetimi yok.

## SingleTrader pozisyonu ve yeniden kullanım

Her SingleTrader bir Position nesnesi oluşturur. GetPosition() aynı nesneyi verir. PositionType değerleri Short (-1), Flat (0) ve Long (+1) olarak tanımlıdır. Brüt sonuç hesaplanırken fiyat farkı ve miktar bu yön değeriyle çarpılır.

1. Reset() nesneyi yeniden oluşturmadan pozisyonu Flat yapar. Fiyatlar, miktar, gerçekleşmiş ve açık kâr/zarar sıfırlanır. Giriş, çıkış ve güncel bar indeksleri -1 olur. Aktif bar, sinyaller ve sayaçlar temizlenir. Strategy.Reset() geçici strateji durumunu temizler.
2. Init() aynı başlangıç değerlerini kurar ve Strategy.Init(Data.Bars) ile stratejiyi hazırlar. Bir stratejinin Init metodu önceki koşuma bağlı kalmadan çalışmalıdır.

İki çağrı da ID, Data, TradeParams ve Strategy atamalarını korur. Terminate sonrasında son pozisyon incelenebilir. TraderManager kapanışta veri ve strateji referanslarını bırakır. Sonraki koşumda bu girdiler yeniden atanır.

Position.Open, UpdatePrice ve Close sınıf içindeki pozisyon hesaplarını hazırlar. Position.UpdatePrice yönlü fiyat farkını UnrealizedProfitPoints alanına yazar. Position tutarı miktardan, yüzdesini giriş fiyatından hesaplar. Close gerçekleşen puanları RealizedProfitPoints içinde biriktirir. Close gerçekleşen sonucu koşum toplamına ekler. Position açılırken ContractCount ve ContractMultiplier saklanır. UnrealizedProfitContractPoints yönlü puan farkı ile kontrat sayısının çarpımıdır. Parasal brüt sonuç yönlü puan farkı × kontrat sayısı × sözleşme çarpanıdır. Kayma etkinse gerçekleşme fiyatına yansır. TradeRecord.NetProfit brüt sonuçtan giriş ve çıkış komisyonunu düşer. [TraderLists](TraderLists.md) brüt ve net bakiyeyi ayrı gösterir.

## Koşum doğrulaması

Her SingleTrader son barı tamamlayınca Lists.FinalizeLists() ardından [TraderValidator.Validate(this)](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderValidator.cs) çağırır. Kontrol stratejiden ve menü seçiminden bağımsızdır. Yarım kalan koşumlarda son bar işlenmediği için başarı özeti üretilmez.

- Pozisyon değiştiğinde LogPositionChange gerçekleşen emrin sinyal barını ve işlem barını yazar. Kapanan işlemde giriş ve çıkış, süre, en yüksek ve düşük fiyatlar, MFE, MAE ve işlem komisyonları ayrıca gösterilir. Ters işlemde kapanan ve açılan kayıtların kimlikleri ayrıdır.
- CheckBars puan, parasal tutar ve yüzdeleri karşılaştırır. İşlenen aralıkta TradeHistory ve kapanış fiyatlarından pozisyonu, açık ve gerçekleşmiş sonucu, komisyonu, brüt ve net getiriyi, bakiyeyi ve özsermayeyi yeniden hesaplar. Her barın liste değerleriyle karşılaştırır.
- CheckHistory kapanan işlemlerin brüt kazancını ve komisyonlarını toplar. Açık pozisyonun giriş ücreti toplam komisyona dahildir. İşlem fiyatları kaynak bar, emir zamanı ve kayma ayarlarıyla karşılaştırılır. Ekstremumlar ve MFE/MAE, pozisyonun açık olduğu aralıktan tekrar hesaplanır.
- Başarılı kontroller [OK], kapanan işlem yoksa kapanış kontrolleri [SKIP] ile loglanır. Her başarısız kontrolün ilk barı, beklenen ve bulunan değerleri [FAIL] ile yazılır. Validate hata durumunda false döndürür. Uyuşmazlık grafik gösterimini engellemez. Kontrol aynı geçmişteki gerçekleşmeleri temel alır. Stratejinin tüm sinyalleri doğru ürettiğini kanıtlamaz.

## Koşum sonu analizi

Son bar işlendiğinde FinalizeLists ve TraderValidator çalışır. SingleTrader.Terminate içinde Strategy.Terminate tamamlandığında, TraderManager veri bağlantısını bırakmadan önce aşağıdaki üç metot sırayla ve koşum başına bir kez çalışır. Son bara ulaşılmadıysa analiz üretilmez. Üçü de tamamlanınca AnalysisCompleted true olur. Reset ve Init sonuçları ve bayrağı temizler. Sonuçlar trader nesnesinden okunabilir.

1. CalculateStatistics() kapanan TradeHistory kayıtlarını [Statistics](../../codes/src/AlgoTrade.Core/Trading/Traders/Statistics.cs) altında All, Long ve Short olarak özetler. Her yönün serileri kendi işlemleri üzerinden hesaplanır.
2. CalculatePerformances() [Performances](../../codes/src/AlgoTrade.Core/Trading/Traders/Performances.cs) içinde işlem başına bir satır üretir. Rows sonundaki açık kayıt son kapanış fiyatından değerlenir. Varsayımsal çıkış komisyonu kesilmez. Satırdaki Trade giriş ve çıkış bilgilerini taşır. CumulativePoints birikimli net puan, Equity komisyon sonrası sermayedir. Daily, Weekly, Monthly ve Yearly sonuçları, işlenen aralıktaki net gün sonu özsermayesini önceki dönemin sonuyla karşılaştırır. İlk dönem başlangıç sermayesinden başlar. Haftalar pazartesi başlar.
3. CalculateMetrics() [Metrics](../../codes/src/AlgoTrade.Core/Trading/Traders/Metrics.cs) ile net özsermaye riskini ve getiriyi hesaplar. Metrics.Trades aynı Statistics.All özetini sunar. Tanımsız oranlar null, logda N/A olur.

### İşlem metrikleri

| Alan | Hesap |
|---|---|
| TotalTrades, WinRate | Kapanan işlem sayısı ve bunların içindeki net kazançlı işlem yüzdesi. Başa baş işlemler paydaya girer. |
| GrossProfit, GrossLoss | Kazançlı ve kayıplı işlemlerin ayrı ayrı net sonuç toplamları. Kayıplar negatiftir. Komisyon öncesi toplam ClosedGrossProfit alanındadır. |
| ProfitFactor, AverageWin, AverageLoss, PayoffRatio | Kazanç toplamı / mutlak kayıp toplamı, iki grubun ortalamaları ve ortalama kazanç / mutlak ortalama kayıp. |
| Expectancy | Kapanan işlemlerin toplam net sonucu / işlem sayısı. |
| MaximumWinningStreak, MaximumLosingStreak | En uzun kesintisiz kazanç ve kayıp serileri. Başa baş işlem ikisini de keser. |
| AverageTradeDuration, MaximumTradeDuration | Giriş ve çıkış zamanları arasındaki takvim süresinin ortalaması ve en büyük değeri. |
| MaePercent, MfePercent | Kapanan işlemlerde girişe göre en olumsuz ve en olumlu yönlü brüt hareket. Her işlemin kendi değerleri Rows içindeki Trade üzerinde bulunur. |

### Portföy metrikleri

| Alan | Hesap |
|---|---|
| InitialCapital, FinalCapital, NetProfit, TotalReturnPercent | Başlangıç sermayesi, açık pozisyon dahil son net özsermaye, fark ve farkın başlangıca oranı. |
| TotalCommission, TotalSlippage | Gerçekleşen komisyonlar ve her bacağın referans açılış veya kapanış fiyatına göre yönlü kayma maliyeti. Ters işlem iki bacaktır. Kayma fiyata dahil olduğundan tekrar düşülmez. |
| MaximumDrawdown, MaximumDrawdownPercent | Başlangıç sermayesi dahil, bar sonu net özsermaye zirvesinden en büyük tutar ve yüzde düşüşleri ayrı aranır. TraderLists brüt düşüşleri korur. |
| RecoveryTime, UnderwaterDuration | En derin yüzdesel düşüşün dibinden eski zirveye dönüşe ve zirveden dönüşe kadar geçen süreler. Dönüş yoksa null. PeakTime, TroughTime, RecoveredAt tarihleri saklanır. |
| CagrPercent, CalmarRatio, RecoveryFactor | Geçen takvim süresiyle 365,2425 günlük bileşik yıllık getiri, bu yüzdenin azami düşüş yüzdesine oranı ve net kârın azami parasal düşüşe oranı. |
| SharpeRatio, SortinoRatio | En az iki günlük net getiri ile sıfır hedef ve 252 işlem günü varsayılır. Ortalama getiri, örnek standart sapmaya veya tüm günler üzerinden negatif getirilerin kareli ortalama köküne bölünüp √252 ile çarpılır. |
| MarketExposurePercent | Pozisyonla geçirilen barların yüzdesi. Açılış işlemi o barı, kapanış işlemi sonraki barı etkiler. |
| BuyAndHoldReturnPercent | İlk işlenen açılıştan son kapanışa masrafsız fiyat değişimi. |
| UlcerIndex | Bar bazındaki net düşüş yüzdelerinin kareli ortalama kökü. |
| Sqn | Kapanan işlem sayısının karekökü × ortalama net işlem sonucu / örnek standart sapma. Başlangıç riski tanımlanmadığından para tutarı kullanılır. |

refProje Statistics.CalculatePerformances yön listesinden satır üretir. Bu projede gerçekleşmeler TradeHistory üzerinden alınır. refProje CalculateProfitFactors barlar arasındaki özsermaye farklarını gruplar. Burada ProfitFactor kapanan işlemlerin net sonuçlarına dayanır.

## Açık ve kapanan işlemler

SingleTrader.GetTradeHistory().OpenTrade açık işlemi gösterir. Pozisyon yoksa null olur. Her gerçek girişte koşum içinde 1'den başlayan TradeId verilir. Aynı yönlü tekrarlar yeni kayıt açmaz. Kapanışta aynı nesne geçmişe eklenir. Count yalnızca kapanan işlemleri sayar. Yön değişiminde yeni kayıt aynı barda başlar. Son barda açık kalan işlem Terminate sırasında korunur.

Transition gerçekleşen geçişi Al-Sat, Al-Flat, Sat-Al veya Sat-Flat olarak gösterir. Açıkken boştur. ExitSignal ve ExitReason kapanışın nedenini ayrıca gösterir. Örneğin Long pozisyonun zarar kes ile kapanışı Al-Flat ve StopLoss olarak görünür.

Kapanan TradeRecord için GrossProfitPoints ve NetProfitPoints işlem başına yönlü puanları, GrossProfitPercent ve NetProfitPercent bu puanların giriş fiyatına oranını verir. EntryCommissionPoints ve ExitCommissionPoints ayrı tutulur. Açık işlemin güncel sonucu TraderLists üzerinden alınır.

BarsInPosition son güncellenen indeks ile giriş indeksinin farkıdır. HighestPrice ve LowestPrice ilk görüldükleri bar indeksleriyle saklanır. CurrentBarClose girişinde o barın önceki fiyatları hesaba katılmaz. NextBarOpen çıkışında sonraki fiyatlar eski kayda yazılmaz. MfePercent en iyi, MaePercent en kötü yönlü brüt değişimdir. RealizedProfitPercent kapanıştaki brüt değişimdir. Üç yüzde de giriş fiyatını temel alır.

Terminate geçmişi korur ve ClosedTrades sayısını loglar. Analiz koşum bittikten sonra, bir sonraki Reset veya Init öncesinde yapılır. İkisi de aynı listeyi temizler. Sonuçların sonraki koşumda saklanması istenirse çağıran kod açıkça kopya almalıdır.

```csharp
var trader = manager.GetSingleTrader(0);
var trades = trader.GetTradeHistory();
int closedTrades = trades.Count;
double grossProfit = trades.Sum(trade => trade.GrossProfit);
```

Toplam brüt sonuç Position.RealizedProfit ile karşılaştırılabilir. Açık pozisyonun UnrealizedProfit değeri bu toplamın dışındadır.

## Bar döngüsü

Aktif seri yüklendikten ve trader kayıtları oluşturulduktan sonra [Program.RunTraders](../../codes/AlgoTrade.Console/Program.cs) aşağıdaki sırayla [AlgoTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) metotlarını çağırır. SingleSymbolMultiPeriod modunda aktif seri DefaultPeriod ile seçilir.

```csharp
algoTrader.Configure();
try
{
    algoTrader.Reset();
    algoTrader.Init();
    algoTrader.Run();
}
finally
{
    algoTrader.Terminate();
}
```

RunSingleTrader içinde Configure çağrısına verilen döngü, manager.GetSingleTrader(idx) ile her trader için SetData, SetTradeParams ve SetStrategy çağırır. RunTraders önce Reset ile tüm sayaçları sıfırlar, sonra Init çağırır. Başlatma başarısız olursa TraderManager başlatmayı denediği nesneleri temizler. Run yalnızca başarılı bir Init sonrasında çağrılabilir. Run tamamlandıktan veya iptal edildikten sonra yeni koşumdan önce Terminate çağrılır. Menüden çıkmak yeni bir koşum başlatmaz.

1. TraderManager.Configure kayıtlı trader referanslarını bir kez diziye alır. Program tarafından strateji atanmamış trader nesnelerine SetData ile aynı LoadedStockData nesnesini paylaşır. SetTradeParams ve SetStrategy ile her trader için ayrı parametre ve strateji nesneleri atar. Tüm atamalar tamamlanınca TraderManager.Init() ayrı bir döngüde her trader için Init() çağırır.
2. AlgoTrader her bar öncesi iptali kontrol eder. AlgoTrader.Run() tüm veriyi, AlgoTrader.Run(startBarIndex, endBarIndex) iki sınır dahil seçilen aralığı işler. İlk ve son bar bilgisini AlgoTrader belirler. Tek bar varsa iki değer de true olur. TraderManager.Run(i, isFirstBar, isLastBar) aynı indeksi ve iki değeri gruptaki tüm trader'lara kayıt sırasıyla iletir. Bir bar tamamlanmadan sonraki bara geçilmez.
3. TraderManager.Terminate() başlatılması denenen trader'larda Terminate() çağırır ve Data bağlantılarını bırakır. Hata ve iptal durumunda da kapanış uygulanır. Kayıtlar ve AlgoTrader içindeki seriler korunur.

Aynı yönetici üzerinde ikinci bir eş zamanlı koşum reddedilir. Kayıt değişiklikleri sonraki koşuma yansır. Menüden tekrar trader oluşturulduğunda mevcut kayıtlar da yeni koşuma katılır. Bir trader hata verirse döngü durur. Çocuk trader uzlaşması henüz yok.

## İşlem parametreleri

AppSettings.TradeParams her koşumun başlangıç ayarlarını tutar. Bölüm yoksa TradeParams sınıfındaki varsayılanlar kullanılır. RunSingleTrader içinde her trader için ayrı kopya oluşturulur. Örneğin yalnızca ilk trader için miktar şöyle değiştirilebilir.

```csharp
var tradeParams = algoTrader.Settings.CreateTradeParams(algoTrader.SymbolName);
if (idx == 0)
    tradeParams.ContractCount = 2;

trader.SetTradeParams(tradeParams);
```

Ayarlar yüklenirken ve SetTradeParams çağrılırken doğrulanır. SingleTrader.Reset() parametreleri korur. Sonraki koşumda ayarlardan yeni bir kopya alınır. Configure kaydında miktar ve gerçekleşme zamanı seçimi görünür.

- InitialCapital başlangıç sermayesidir. ContractCount kontrat sayısıdır. Quantity, ContractCount × ContractMultiplier olarak hesaplanır. Üçü de pozitif olmalıdır.
- EnableLong ve EnableShort yön izinleridir. EnableStopLoss ve EnableTakeProfit ilgili çıkışları etkinleştirmek için ayrılmıştır.
- StopLossPercent ve TakeProfitPercent yüzde cinsindendir. CommissionMultiplier komisyon katsayısıdır. Slippage değeri Fixed modunda fiyat birimidir, Percentage modunda yüzde olarak okunur.
- ExecutionMode için NextBarOpen sonraki barın açılışını, CurrentBarClose mevcut barın kapanışını ifade eder. Varsayılan NextBarOpen değeridir.

### Bar bazında sinyal yönü

SingleTrader.SignalsList[i] veri dizisindeki i numaralı barın strateji yönünü gösterir. Tüm TraderLists listelerinin uzunluğu Data.Bars.Count kadardır. İlk yön 0 olur. Buy +1, Sell -1, Flat, TakeProfit ve StopLoss 0 yazar. None ve Skip önceki yönü korur. Örneğin None, Buy, None, Sell, Skip, Flat dizisi 0, 1, 1, -1, -1, 0 üretir.

NextBarOpen modunda sinyal kendi barına yazılır. Gerçekleşme bir sonraki açılışta olabilir. Yön izinleri listeyi değiştirmez. TradeHistory yalnızca kapanan işlemleri saklar. Sinyal yönü [TraderLists](TraderLists.md) bar kaydında bir bayt tutar. SingleTrader.SignalsList aynı görünümü döndürür. Reset ve Init listeyi temizler. Terminate sonrasında aynı salt okunur görünüm incelenebilir.

İlk barda Lists.OnFirstBar(this) çalışır. Her barda Lists.UpdateBeforeStrategy(this) açılış işlemlerinden sonraki durumu saklar. Strateji sinyali değerlendirildiğinde Lists.UpdateAfterStrategy(this) aynı barın kaydını tamamlar. Son barın kaydı tamamlanınca Run içinde Lists.FinalizeLists() çağrısı brüt getiri ve zirveden düşüş sonuçlarını hazırlar.

### Parametreleri koddan hazırlama

TradeParams.Reset() aynı parametre nesnesine sınıf varsayılanlarını yükler. ApplyFrom(source) mevcut nesneye kaynağın tüm ayarlarını kopyalar. Her iki metot ve aşağıdaki setter metotları aynı nesneyi döndürür. Sadece birkaç ayarı değiştirmek için CreateTradeParams ile alınan kopya üzerinde Reset çağırmadan ilgili setter kullanılabilir.

```csharp
var tradeParams = new TradeParams();
if (tradeParamsOverride != null)
{
    tradeParams.ApplyFrom(tradeParamsOverride);
}
else
{
    tradeParams.Reset()
        .SetBalanceParams(initialCapital: 100000)
        .SetContractParamsViopEndex(contractCount: 1, contractMultiplier: 10)
        .SetCommissionParams(commissionMultiplier: 20)
        .SetSlippageParams(slippage: 0.5);
}

trader.SetTradeParams(tradeParams);
```

Bu örnek manuel kurulum içindir. Program varsayılan olarak JSON ayarlarını ve sembol çarpanını kullanır.

### Sözleşme çarpanı

CreateTradeParams sembolün CSV üst bilgisindeki GrafikSembol değerini AppSettings.ContractMultipliers içinde arar. Eşleşme yoksa TradeParams.ContractMultiplier kullanılır. Varsayılan değer 1 olur. VİOP endeks örneğinde VIP'VIP-X030-T için 10 girilmiştir. Bu değer veri döneminin tamamında sabittir. LotCount, ShareCount ve PyramidingEnabled ilerideki işlem kuralları için saklanır. Şu an işlem boyutunu ContractCount belirler.

### Kayma

SlippageEnabled varsayılan olarak false değerindedir. False iken veya SlippageMode None seçildiğinde referans fiyat değişmez. True iken varsayılan HighLow yöntemidir. Alışta High, satışta Low kullanılır. Short kapatmak alış, Long kapatmak satıştır. Ters yönde işlemde iki adım aynı fiyatı kullanır. HighLow sayısal Slippage ayarını kullanmaz.

CurrentBarClose sinyal barını, NextBarOpen bir sonraki barı seçer. HighLow o barın tamamlanmış verisine dayanır. Özellikle NextBarOpen ile bu bir kötümser geçmiş veri senaryosudur. Açılış anında bilinmeyen fiyatlar kullanıldığı için canlı açılış fiyatını temsil etmez.

Fixed referans fiyata sabit fark, Percentage mutlak referans fiyatının belirtilen yüzdesi kadar fark uygular. Alışta eklenir, satışta çıkarılır. Örneğin 0.5 değeri Percentage için %0,5 anlamına gelir. Kâr/zararda gerçekleşme fiyatı esas alınır. İkinci kez kayma kesintisi yapılmaz.

### Sinyalden pozisyona

SingleTrader.Run(i, isFirstBar, isLastBar) önce bekleyen sinyali açılış fiyatından işler. Stratejinin o bardaki sinyalini sayar. CurrentBarClose modunda sinyali kapanışta işler. NextBarOpen modunda bir sonraki açılışa saklar. Son barda yeni açılış olmadığı için sinyal yalnızca sayılır. Her bar sonunda açık pozisyonun brüt sonucu kapanışla güncellenir.

- Buy açık Short pozisyonu kapatır. EnableLong açıksa ve pozisyon yoksa Long açar.
- Sell açık Long pozisyonu kapatır. EnableShort açıksa ve pozisyon yoksa Short açar.
- Aynı yön tekrarlandığında miktar değişmez. Flat açık pozisyonu kapatır. TakeProfit ve StopLoss kendi metotlarından Flat metoduna kapanış nedenini iletir. TradeRecord.ExitSignal bu nedeni saklar. None ve Skip işlem üretmez.
- Reset, Init ve Terminate bekleyen sinyali temizler. Terminate açık pozisyonu zorla kapatmaz.

Pozisyon değişimlerinde sinyal ve işlem barları, gerçekleşme fiyatı, miktar, çarpan, komisyon, brüt ve net sonuçlar loglanır. Yüzdeye bağlı otomatik çıkışlar, başlangıç sermayesi kontrolü henüz uygulanmaz.

## Stratejilerin yaşam döngüsü

1. AppSettings.StrategyFile alanı AppConfig.json konumuna göre çözülür. Mutlak yol da kullanılabilir. Alan yoksa eski veri denemeleri için EmptyStrategy her barda None döndürür. Geçersiz dosya veya derleme hatası koşumu durdurur.
2. AlgoTrader.Configure içinde StrategyManager.Load kaynak dosyayı kontrol eder. Yol ve içerik değişmediğinde aynı derlenmiş kod kullanılır. CSX, Roslyn ile uygulama sürecinde çalışır. Yalnızca güvenilen scriptleri seç.
3. RunSingleTrader içindeki döngü, gelen üretim fonksiyonunu her trader için ayrı çağırır ve dönen IStrategy nesnesini Init öncesi Strategy özelliğine atar. Trader sınıfları StrategyManager referansı taşımaz. Script her çağrıda yeni nesne döndürmeli ve değişebilir static alan kullanmamalıdır. Terminate sonrasında strateji referansı bırakılır.
4. SingleTrader.Reset() sayaçları sıfırlar ve Strategy.Reset() çağırır. SimpleStrategy.Reset() ve Terminate() iki EMA dizisinin referanslarını bırakır. SingleTrader.Init() sırasında Strategy.Init(Data.Bars) kapanışları geçici bir diziye alır ve IndicatorManager.MA.EMA ile EMA(20) ve EMA(50) serilerini birer kez hesaplar. Her strateji kendi iki sonuç dizisini saklar. SingleTrader.Run(i, isFirstBar, isLastBar) aynı indeksle Strategy.Run(i, isFirstBar, isLastBar) çağırır. Yalnızca i-1 ve i indeksleri karşılaştırılır. Önceki ve güncel değerler hazır olduğunda hızlı EMA yavaş EMA değerini yukarı keserse Buy, aşağı keserse Sell, diğer durumlarda None döner. EMA değerleri 51. barda karşılaştırılabilir. SimpleStrategy.Run içindeki firstSignalBarIndex varsayılan olarak 100 seçildi. 0–99 indekslerinde None döner. 100 indeksinden itibaren yalnızca yeni kesişimler değerlendirilir. Reset her iki ortalamayı sıfırlar. SingleTrader LastSignal ve GetSignalCount ile sonucu sunar. TradeSignals değerleri None (0), Buy (1), Sell (2), Flat (3), TakeProfit (4), StopLoss (5) ve Skip (6) olarak tanımlıdır. SimpleStrategy ortak LogManager ile Reset, Init ve Terminate çağrılarını kaydeder. İlk ve son bar bayrakları seçilen koşum aralığına aittir. Kesişim için önceki barın varlığı ayrıca i > 0 ile kontrol edilir. Bar log satırı yorumdadır. Her koşumda sayaçlar sıfırlanır. Bar listesi ortak ve salt okunurdur. Gelecekteki barlara erişmemek stratejinin sorumluluğundadır.
5. Menüde 5 ile oku ve çalıştır. 2 ile mevcut veriyi kullanarak tekrarla. Automatic modu veri ve grafik akışını korur. MultipleTrader strateji örneğini alır, çocuk kararlarını henüz birleştirmez. Gerçek emir iletimi uygulanmadı.

## Koşumu logdan takip etme

`codes/outputs/logs/app.log` içinde [Menu] seçimi, [AlgoTrader] aktif seri, [StrategyManager] script yolu ve derlemenin durumu, [TraderManager] trader sayısı sırasıyla görünür. [AlgoTrader] Run özeti yalnızca bar döngüsünün süresini ve tüm trader'ların tamamladığı bar sayısını gösterir. Trader sayısıyla çarpılmaz. Completed, Cancelled ve Failed sonuçlarını ayır. Sinyal adetlerini ve Terminate kayıtlarını ardından kontrol et. Run hataları trader kimliği, strateji adı ve bar indeksini içerir.

## Beş SingleTrader denemesi

AppSettings.SingleTraderCount şu an 5. Alan verilmezse 1 kullanılır. Menüde 2 veya 5 seçildiğinde eksik SingleTrader nesneleri oluşturulur. Aynı seçim tekrarlanırsa mevcut nesneler yeniden kullanılır. Yöneticiye kayıtlı diğer trader'lar da koşuma katılır.

Program döngüde Trader.GetNextId() ile ortak sayaçtan kimlik alır, CreateSingleTrader(id) çağrısına geçirir ve oluşturulan kimliği loglar. Pozitif bir kimlik elle de verilebilir. Sayaç daha büyük bir kimlik verildiğinde ilerler. Aynı yönetici içinde kayıtlı kimlik tekrar kullanılamaz. SingleTrader.Reset CurrentBarIndex değerini -1 yapar, CurrentBar ve ProcessedBarCount değerlerini sıfırlar. Run(i, isFirstBar, isLastBar) paylaşılan listeden yalnızca i numaralı barı CurrentBar alanına alır, CurrentBarIndex ve ProcessedBarCount değerlerini günceller. İlk ve son barın zamanı ve kapanışı loglanır. Son işlenen bar bir sonraki Reset çağrısına kadar incelenebilir. Terminate işlenen ve beklenen bar sayılarını app.log dosyasına yazar. Sembol ve periyot CSV üst bilgisindeki biçimiyle görünür. Signals satırı sinyal sayılarını gösterir.

### Gösterge entegrasyonunda dikkat

refProje’deki 53 C# dosyası hesaplama mantığı korunarak alındı. SupportResistanceIndicators.cs içindeki kullanılmayan ScottPlot importu kaldırıldı. IndicatorManager kurucusu bar listesini kopyalar. SetData ise aynı listeyi tutar ve Reset veya Dispose çağrısında o liste temizlenebilir. Önbellek normal Dictionary kullanır. Bu haliyle eş zamanlı trader'lara tek bir IndicatorManager veya temizlenebilecek ortak bir liste bağlama. Entegrasyondan önce veri sahipliği ve önbellek erişimini netleştir.

## Sorumluluklar

- Önce tek trader, daha sonra birden fazla bağımsız trader aynı anda yönetilebilecek. Başlatma, durdurma ve kaynak bırakma işlemlerini yönetici koordine edecek.
- Trader ortak temel sınıf olacak. SingleTrader kendi stratejisini ve işlem durumunu yönetecek.
- MultipleTrader da Trader sınıfından türeyecek. Kendi SingleTrader nesnelerini çalıştıracak, kararlarını seçilen kuralla birleştirecek ve kendi pozisyonunu, bakiyesini ve istatistiklerini tutacak. Yönetici açısından tek trader olacak. Çocuklar ikinci kez bağımsız olarak çalıştırılmamalı.
- Çoğunluk bir örnektir. Varsayılan birleştirme kuralı, oy eşitliği ve çelişen komutların önceliği henüz kararlaştırılmadı.

## Otomasyon ve stratejiler

- Çalışma senaryosu, script seçimi ve parametreler JSON ile yönetilecek. AppConfig.json içinde tek kök AppSettings korunacak. Çalışma sırasında açıkça verilen değerlerle başlangıç ayarları geçersiz kılınabilecek.
- Her strateji ayrı bir C# scriptinde (.csx) yazılacak. SingleTrader scripti çalıştırarak Buy (al), Sell (sat), Flat (pozisyon kapat), TakeProfit (kâr al), StopLoss (zarar kes) veya None (pas geç) komutunu alacak. None açık pozisyonu kapatma talebi değildir.
- Scripti her barda derlemekten kaçın. Derlenmiş kod yeniden kullanılabilir, her trader'ın değişken durumu ayrı tutulur. İnsan ve kod geliştiren agent, ana uygulamayı yeniden derlemeden JSON ve CSX ile grafiksiz, etkileşim gerektirmeyen denemeler yapabilmeli.

## Performans, güvenilirlik ve okunabilirlik

- Mümkün olduğunca C# property ve uygun get/set erişimi kullan. Kritik iç döngülerde gerektiğinde private alanlara doğrudan eriş. Ortak LogManager ve TimeManager kullan. Eş zamanlı çalışmalarda ölçüm kimliklerinin çakışmasını önle.
- Aynı barları gereksiz yere kopyalama. Paylaşılan piyasa verisini tüketiciler değiştirmemeli veya temizlememeli. Trader'a özgü pozisyon, bakiye, sinyal, istatistik, script durumu ve değişebilir önbellekleri ayır.
- Eş zamanlı çalışmayı, iptali ve temizlemeyi birlikte tasarla. Geçersiz ayarları, script derleme hatalarını ve çalışma hatalarını ilgili trader bilgisiyle raporla. Bir hatanın diğer trader'ların durumunu bozmasını önle.
- Kısa ve açık metotlar, izlenebilir çağrı sırası ve az sayıda sorumluluk tercih et. refProje'deki uygun hesaplamaları yeniden kullan. Mimariyi aşamalı geliştir ve kullanıcı istemeden kapsamı genişletme.

## Gelecekteki etkileşim

- Önce offline veri kullanılacak. İleride aynı strateji ve işlem mantığı canlı veriyi de işleyebilmeli. Bar bazlı işleme önerildi. Tick, açık bar, kapanış ve yeniden bağlantı davranışı açık konular.
- İşlem motoru grafikten bağımsız çalışmalı. Bugün web grafiği mevcut. İleride masaüstü sağlayıcıları eklenebilmeli. Grafik kapalıyken çizim kaynakları gereksiz yere oluşturulmamalı.
- Uygulama başlangıçtan sonra iki yönlü etkileşime açık olacak. Dışarıdan komut ve sorgu alabilecek, durum, ilerleme, sinyal, hata ve sonuç döndürebilecek. Örneğin grafikte periyot değişimi analizi yeniden tetikleyebilecek. Devam eden çalışmanın sonuçları yeni seçimle karıştırılmamalı.
- Command/Event, IChartProvider, ChartManager, REST ve WebSocket olası çözümlerdir. Taşıma protokolü ve kesin API henüz seçilmedi.
