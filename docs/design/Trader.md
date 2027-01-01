# İşlem motoru için tasarım kararları

[Pine Editörü](PineScript.md) yalnızca grafik oturumunda seçilen OHLCV kesitinden gösterge hesaplar. Pine çıktısı işlem motoruna, strateji kararlarına, STB arşivine veya IndicatorManager kataloğuna eklenmez.

[Sorgu modları](Query.md) aynı SingleTrader bar döngüsünde çalışır. StrategyOnly varsayılandır. QueryOnly emir işleme ve performans adımlarını atlar. StrategyAndQuery sorguyu işlem adımından sonra çalıştırır.

[ReplaySignalStrategy](ReplaySignalStrategy.md) dosya veya bellekten karar alır. RawSignals ortak filtreleri kullanır. FinalSignals yalnız ilgili hesapta otomatik çıkış ve zaman filtrelerini atlar. SingleTrader emir zamanlamasını ve muhasebeyi korur. İsteğe bağlı SignalExport dört karar aşamasını kaydeder.

22 Aralık 2026 · [Mevcut mimari](README.md)

## Portföyde emir sırası

[PortfolioTrader](PortfolioTrader.md) yalnız bu koşumda SingleTrader açılışını ve karar adımını ayrı zamanlarda çağırır. Bekleyen emir açılışta işlenir. Kapanışta aynı emrin tekrar uygulanması engellenir. Ters işlemde önce eski pozisyon kapanır, ardından ortak sermaye kontrolü yapılır. Bağımsız koşumlarda miktar ve emir yönetimi mevcut akıştan devam eder.

## Grafikten yeniden koşum

Strateji parametreleri GetParameters tanımındaki ad, tür, seçenek ve sınırlarla üretilir. Başarılı yeniden koşumda önceki hesap özetinin son değerleri ve kullanılan parametreler grafik oturumunda tutulur. Parametre penceresi yeniden açıldığında net ve brüt getiri, net getiri yüzdesi, komisyon, gerçekleşen brüt sonuç ve değişen parametreler karşılaştırılır. Önceki bar dizileri saklanmaz. Başarısız istekte önceki görünüm korunur.

## Bugünkü sınır

Mevcut veri okuma, ayar, loglama, zamanlama ve web grafiği korunacak. Trader, Reset(), Init(), Run(int barIndex, bool isFirstBar, bool isLastBar) ve Terminate() metotlarını tanımlar. SingleTrader aktif barı ve indeksini takip eder, işlenen barları sayar ve ilk ve son barı loglar. [MultipleTrader](MultipleTrader.md) çocuklarını aynı barda çalıştırır, CSX bileşkesini merkezi yönetimli ana hesaba iletir. AlgoTrader her örneğinde bir TraderManager oluşturuyor. İlk hedef, tek sembol ve tek periyotta geçmiş CSV barlarıyla çalışan bir SingleTrader. Aşağıdaki hedefler henüz çalışan özellikler olarak kabul edilmemeli.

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

Create metotları nesneyi oluşturup kaydeder. Dışarıda oluşturulan bir trader Add ile kaydedilebilir. Aynı nesne ikinci kez eklenirse false döner. Count, Add, Remove, GetTraders, Clear ve Dispose aynı kilidi kullanır. GetTraders o andaki referansları ayrı bir diziye alır. Barlar kopyalanmaz. Bu koruma kayıt koleksiyonu içindir. Tek bir trader içinde barlar sıralı işlenir. [Paralel optimizasyon](Optimization.md) farklı adayları bağımsız SingleTrader nesnelerinde çalıştırır.

Remove ve Clear yalnızca kayıtları kaldırır. AlgoTrader.Dispose yöneticiyi kapatır. Sonrasında Count sıfırdır ve kayıt işlemleri ObjectDisposedException üretir. ConfigureMultipleTrader etkin grubu ayrı kurar. Çocuklar yöneticiye ayrıca kaydedilmez.

## SingleTrader pozisyonu ve yeniden kullanım

Her SingleTrader bir Position nesnesi oluşturur. GetPosition() aynı nesneyi verir. PositionType değerleri Short (-1), Flat (0) ve Long (+1) olarak tanımlıdır. Brüt sonuç hesaplanırken fiyat farkı ve miktar bu yön değeriyle çarpılır.

1. Reset() nesneyi yeniden oluşturmadan pozisyonu Flat yapar. Fiyatlar, miktar, gerçekleşmiş ve açık kâr/zarar sıfırlanır. Giriş, çıkış ve güncel bar indeksleri -1 olur. Aktif bar, sinyaller ve sayaçlar temizlenir. Strategy.Reset() geçici strateji durumunu temizler.
2. Init() aynı başlangıç değerlerini kurar ve Strategy.Init(Data.Bars) ile stratejiyi hazırlar. Önceki koşumun bar listeleri ve IsFinalized durumu parametre doğrulamasından önce temizlenir. Böylece doğrulama başarısız olduğunda Terminate eski sonuçları analiz etmez. Bir stratejinin Init metodu önceki koşuma bağlı kalmadan çalışmalıdır.

İki çağrı da ID, Data, TradeParams ve Strategy atamalarını korur. Terminate sonrasında son pozisyon incelenebilir. TraderManager kapanışta veri ve strateji referanslarını bırakır. Sonraki koşumda bu girdiler yeniden atanır.

Position.Open, UpdatePrice ve Close sınıf içindeki pozisyon hesaplarını hazırlar. Position.UpdatePrice yönlü fiyat farkını UnrealizedProfitPoints alanına yazar. Position tutarı miktardan, yüzdesini giriş fiyatından hesaplar. Close gerçekleşen puanları RealizedProfitPoints içinde biriktirir. Close gerçekleşen sonucu koşum toplamına ekler. Position açılırken Unit, UnitCount ve ContractMultiplier saklanır. UnrealizedProfitContractPoints yönlü puan farkı ile birim sayısının çarpımıdır. Parasal brüt sonuç yönlü puan farkı × birim sayısı × çarpandır. Kayma etkinse gerçekleşme fiyatına yansır. TradeRecord.NetProfit brüt sonuçtan giriş ve çıkış komisyonunu düşer. [TraderLists](TraderLists.md) brüt ve net bakiyeyi ayrı gösterir.

## Koşum doğrulaması

SingleTrader son barı tamamlayınca Lists.FinalizeLists() çağırır. Ardından yalnızca ValidateTrader açıkken [TraderValidator.Validate(this)](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderValidator.cs) çalışır. Normal koşum, SingleTrader scripti ve Viewer üzerinden yeniden çalıştırma AppConfig.json içindeki AppSettings.ValidateTrader ayarını kullanır. Optimizasyonun OptimizationConfig.json içindeki ValidateTrader ayarı bağımsızdır. Her iki ayar da varsayılan olarak kapalıdır. Yarım kalan koşumlarda son bar işlenmediği için başarı özeti üretilmez.

- SingleTrader.LogPositionChanges varsayılan olarak kapalıdır. Açılırsa LogPositionChange pozisyon değiştiğinde sinyal barını ve işlem barını yazar. Kapanan işlemde giriş ve çıkış, süre, en yüksek ve düşük fiyatlar, MFE, MAE ve işlem komisyonları ayrıca gösterilir. Ters işlemde kapanan ve açılan kayıtların kimlikleri ayrıdır.
- CheckBars puan, parasal tutar ve yüzdeleri karşılaştırır. İşlenen aralıkta TradeHistory ve kapanış fiyatlarından pozisyonu, açık ve gerçekleşmiş sonucu, komisyonu, brüt ve net getiriyi, bakiyeyi ve özsermayeyi yeniden hesaplar. Her barın liste değerleriyle karşılaştırır.
- CheckHistory kapanan işlemlerin brüt kazancını ve komisyonlarını toplar. Açık pozisyonun giriş ücreti toplam komisyona dahildir. İşlem fiyatları kaynak bar, emir zamanı ve kayma ayarlarıyla karşılaştırılır. Ekstremumlar ve MFE/MAE, pozisyonun açık olduğu aralıktan tekrar hesaplanır.
- Başarılı kontroller [OK], kapanan işlem yoksa kapanış kontrolleri [SKIP] ile loglanır. Her başarısız kontrolün ilk barı, beklenen ve bulunan değerleri [FAIL] ile yazılır. Validate hata durumunda false döndürür. Uyuşmazlık grafik gösterimini engellemez. Kontrol aynı geçmişteki gerçekleşmeleri temel alır. Stratejinin tüm sinyalleri doğru ürettiğini kanıtlamaz.

## Koşum sonu analizi

Son bar işlendiğinde FinalizeLists ve açıksa TraderValidator çalışır. SingleTrader.Terminate içinde Strategy.Terminate tamamlandığında, TraderManager veri bağlantısını bırakmadan önce aşağıdaki üç metot sırayla ve koşum başına bir kez çalışır. Son bara ulaşılmadıysa analiz üretilmez. Üçü de tamamlanınca AnalysisCompleted true olur. Reset ve Init sonuçları ve bayrağı temizler. Sonuçlar trader nesnesinden okunabilir.

1. CalculateStatistics() kapanan TradeHistory kayıtlarını [Statistics](../../codes/src/AlgoTrade.Core/Trading/Traders/Statistics.cs) altında All, Long ve Short olarak özetler. Her yönün serileri kendi işlemleri üzerinden hesaplanır. All, Long ve Short içinde Gross komisyon öncesi, Net giriş ve çıkış komisyonları sonrası sonuçları bağımsız sınıflandırır. Kayma her iki gerçekleşme fiyatına dahildir. Örneğin 30 TL kazanç ve 40 TL komisyon, Gross içinde kazanç ve Net içinde 10 TL kayıptır.
2. CalculatePerformances() [Performances](../../codes/src/AlgoTrade.Core/Trading/Traders/Performances.cs) içinde işlem başına bir satır üretir. Rows sonundaki açık kayıt son kapanış fiyatından değerlenir. Varsayımsal çıkış komisyonu kesilmez. Satırdaki Trade giriş ve çıkış bilgilerini taşır. CumulativePoints birikimli net puan, Equity komisyon sonrası sermayedir. Daily, Weekly, Monthly ve Yearly sonuçları, işlenen aralıktaki net gün sonu özsermayesini önceki dönemin sonuyla karşılaştırır. İlk dönem başlangıç sermayesinden başlar. Haftalar pazartesi başlar.
3. CalculateMetrics() [Metrics](../../codes/src/AlgoTrade.Core/Trading/Traders/Metrics.cs) ile net özsermaye riskini ve getiriyi hesaplar. Metrics.Trades aynı Statistics.All özetini sunar. Tanımsız oranlar null, logda N/A olur.

### İşlem metrikleri

Statistics.All.Gross ve Statistics.All.Net aynı ProfitSummary alanlarını sunar. Long ve Short için aynı yapı geçerlidir. Winners, Losers, Breakeven, BestTrade, WorstTrade, ortalamalar, oranlar, beklenen sonuç, seriler ve Sqn ayrı hesaplanır. İşlem süresi, MAE ve MFE ortaktır. Mevcut WinRate, ProfitFactor ve diğer öneksiz işlem istatistikleri net sonucu verir. GrossWinRate, NetWinRate, GrossProfitFactor ve NetProfitFactor doğrudan TradeSummary üzerinden de okunabilir.

| Alan | Hesap |
|---|---|
| TotalTrades, WinRate | Kapanan işlem sayısı ve bunların içindeki seçilen hesaba göre kazançlı işlem yüzdesi. Başa baş işlemler paydaya girer. |
| GrossProfit, GrossLoss | Komisyon öncesi pozitif ve negatif sonuçların ayrı toplamları. NetWinningProfit ve NetLosingLoss komisyon sonrası karşılıklarıdır. Kayıplar negatiftir. ClosedGrossProfit ve ClosedNetProfit ilgili kazançlarla kayıpların toplamıdır. |
| ProfitFactor, AverageWin, AverageLoss, PayoffRatio | Kazanç toplamı / mutlak kayıp toplamı, iki grubun ortalamaları ve ortalama kazanç / mutlak ortalama kayıp. |
| Expectancy | Kapanan işlemlerin seçilen hesaptaki toplam sonucu / işlem sayısı. |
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
| Sqn | Kapanan işlem sayısının karekökü × ortalama işlem sonucu / örnek standart sapma. Metrics.Sqn genel net değeri verir. Başlangıç riski tanımlanmadığından para tutarı kullanılır. |

refProje Statistics.CalculatePerformances yön listesinden satır üretir. Bu projede gerçekleşmeler TradeHistory üzerinden alınır. refProje CalculateProfitFactors barlar arasındaki özsermaye farklarını gruplar. Burada Gross.ProfitFactor ve Net.ProfitFactor kapanan işlemlerin ilgili sonuçlarına dayanır.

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

Aktif seri yüklendikten ve trader kayıtları oluşturulduktan sonra [Program.RunTraders](../../codes/AlgoTrade.Console/Program.cs) aşağıdaki sırayla [AlgoTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) metotlarını çağırır. SingleSymbolMultiPeriod modunda aktif seri DefaultPeriod ile seçilir. MultiSymbolSinglePeriod için DefaultSymbol ve Period, MultiSymbolMultiPeriod için DefaultSymbol ve DefaultPeriod kullanılır. Menü [5] tüm serileri yükler ve SingleTrader seçilen seriyi işler.

Canlı çoklu periyot grafiğinde strateji atanan sembol için ek periyot koşumları tarayıcıdan sırayla istenir. Sunucu varsayılan parametreler için önce RunCache üzerinden uyumlu bir arşiv arar. Anahtar, çekirdek derlemesinin kimliğini, sembolü, periyodu, barların tamamını, strateji metnini, parametreleri ve işlem ayarlarını kapsar. Uyumlu arşiv yoksa sunucu seçilen periyodun bellekteki barlarını, sembol profilini ve bağımsız bir SingleTrader kullanır. Ana koşumun gösterge ve sinyal düzeni korunur. Sonuçlar tarayıcıda sembol ve periyot anahtarıyla tutulur. Önbellekten veya arşivden gösterilen raporlar otomatik olarak yeniden yazılmaz. Reports menüsünde Uygula, /reports üzerinden ekrandaki sembol ve periyoda ait raporları koşum kimliğiyle doğrular ve stratejiyi tekrar çalıştırmadan üretir. Yazım tamamlandığında dosya sayısı gösterilir. Canlı grafikte Reports menüsü yeni koşumun rapor seçimini /rerun isteğiyle iletir. WriteReports ve ReportProfileId başlangıç değerlerini belirler. Sunucu STB kaydı için StrategyExecution.SaveBinary ve ana profilin kayıt iznini kontrol eder. ReportConfig.ChartProfiles içindeki hazır listeler ve Custom seçimleri etkin raporlarla sınırlıdır. Sunucu dosya adlarını yalnızca ana profilden alır. [2], [5] ve [9f] tam ana profili kullanır. Chart ve ChartCustom dosyaları konsolun sabit kaydından ayrıdır. Özel parametreler results.json içine yazılır. Raporlar sırayla yazılır ve grafik kapatılırken son yazım beklenir. Grafik kapatılınca önbellek bırakılır. Salt okunur STB grafiğinde ve yalnızca fiyat verisi açıldığında bu menü yoktur.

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

RunSingleTrader, AlgoTrader.ConfigureSingleTraders ile önce gösterge yöneticisini alır, sonra stratejileri oluşturur ve eksik trader nesnelerini kaydeder. Her trader için SetData, SetTradeParams, SetIndicators ve SetStrategy çağrılır. RunTraders önce Reset ile tüm sayaçları sıfırlar, sonra Init çağırır. Başlatma başarısız olursa TraderManager başlatmayı denediği nesneleri temizler. Run yalnızca başarılı bir Init sonrasında çağrılabilir. Run tamamlandıktan veya iptal edildikten sonra yeni koşumdan önce Terminate çağrılır. Menüden çıkmak yeni bir koşum başlatmaz.

1. TraderManager.Configure kayıtlı trader referanslarını bir kez diziye alır. Varsayılan atamalarda SetData ve SetIndicators ile aynı serinin verisi ve gösterge yöneticisi paylaşılır. SetTradeParams ve SetStrategy ile her trader için ayrı parametre ve strateji nesneleri atar. Tüm atamalar tamamlanınca TraderManager.Init() ayrı bir döngüde her trader için Init() çağırır.
2. AlgoTrader her bar öncesi iptali kontrol eder. AlgoTrader.Run() tüm veriyi, AlgoTrader.Run(startBarIndex, endBarIndex) iki sınır dahil seçilen aralığı işler. İlk ve son bar bilgisini AlgoTrader belirler. Tek bar varsa iki değer de true olur. TraderManager.Run(i, isFirstBar, isLastBar) aynı indeksi ve iki değeri gruptaki tüm trader'lara kayıt sırasıyla iletir. Bir bar tamamlanmadan sonraki bara geçilmez.
3. TraderManager.Terminate() başlatılması denenen trader'larda Terminate() çağırır ve Data bağlantılarını bırakır. Hata ve iptal durumunda da kapanış uygulanır. Kayıtlar ve AlgoTrader içindeki seriler korunur.

Aynı yönetici üzerinde ikinci bir eş zamanlı koşum reddedilir. Kayıt değişiklikleri sonraki koşuma yansır. Menüden tekrar trader oluşturulduğunda mevcut kayıtlar da yeni koşuma katılır. Bir trader hata verirse döngü durur. Çocuk trader uzlaşması henüz yok.

## İşlem parametreleri

AppSettings.TradeParams her koşumun başlangıç ayarlarını tutar. AppConfig.json içindeki TradeParamsConfig.Id ile TradeParamsConfig.json dosyasındaki profil seçilir. Params alanına bağlantıdaki Args uygulanır. Dört profil bağlantısı zorunludur. RunSingleTrader içinde her trader için ayrı kopya oluşturulur. Örneğin yalnızca ilk trader için miktar şöyle değiştirilebilir.

```csharp
var tradeParams = algoTrader.Settings.CreateTradeParams(algoTrader.SymbolName);
if (idx == 0)
    tradeParams.ContractCount = 2;

trader.SetTradeParams(tradeParams);
```

Ayarlar yüklenirken ve SetTradeParams çağrılırken doğrulanır. SingleTrader.Reset() parametreleri korur. Sonraki koşumda ayarlardan yeni bir kopya alınır. Configure kaydında miktar ve gerçekleşme zamanı seçimi görünür.

- İşlem miktarı ve komisyon MarketConfig.json içindeki Default ve Overrides üzerinden seçilir. BistHisse varsayılanı 1.000 adet ve adet başına 0,01 TL’dir.
- InitialCapital başlangıç sermayesidir. SingleTrader.MarketGroup ve MarketType seçilen piyasa grubunu ve türünü gösterir. Unit işlem birimi, UnitCount emir miktarıdır. Quantity = UnitCount × ContractMultiplier. Sermaye, miktar ve çarpan pozitif olmalıdır.
- VİOP ve Opsiyon türleri için ContractCount, BIST hisse, endeks, varant, metal ve parite için ShareCount tam sayıdır. FX ve kriptoda LotCount kesirli olabilir. Kontrol etkin birim için yapılır. Lot miktarı pozitif bir LotStep katı olmalıdır.
- SingleTrader üzerindeki ContractCount, ShareCount ve LotCount alanlarından yalnızca etkin olanı emir miktarını gösterir. Diğer ikisi sıfırdır. TradeParams üç girdiyi de korur. Position açılışta birim ve miktarı kaydeder. TradeRecord kapanıştan sonra bu bilgiyi saklar.
- EnableLong ve EnableShort yön izinleridir. StopLoss.Enabled ve TakeProfit.Enabled otomatik çıkışları bağımsız yönetir.
- Bir bacağın ücreti birim sayısı ile birim ücretin çarpımına işlem tutarı üzerinden alınan komisyonun eklenmesiyle hesaplanır. Giriş ve çıkış ayrı fiyatlarla hesaplanır. Net hedeflerde çıkış komisyonu hedef fiyata bağlıdır.
- ExecutionMode için NextBarOpen sonraki barın açılışını, CurrentBarClose mevcut barın kapanışını ifade eder. Varsayılan NextBarOpen değeridir.

### Pozisyon büyüklüğü

TradeParamsConfig.json içindeki Params.PositionSizing.Mode varsayılan olarak Fixed değerini kullanır. Bu mod piyasa miktarını korur. InitialCapitalPercent başlangıç sermayesinin, EquityPercent ise önceki işlemlerin net sonucu dahil güncel sermayenin Percent kadarını girişe ayırır. Percent sıfırdan büyük ve en fazla 100 olmalıdır.

Ters sinyalde önce eski pozisyon kapatılır. Yeni miktar gerçekleşme fiyatı, çarpan ve giriş komisyonuyla hesaplanır. Hisse ve kontratlar tam sayıya, lotlar LotStep katına aşağı yuvarlanır. Bütçe tek adımı karşılamazsa giriş InsufficientBudget gerekçesiyle engellenir. Yüzdeler nominal pozisyon tutarına uygulanır. Vadeli işlem teminatı veya kaldıraç modellenmez. Fixed ve InitialCapitalPercent bakiye azaldığında kendiliğinden küçülmez.

### Otomatik kâr al ve zarar kes

[TakeProfitStopLoss](../../codes/src/AlgoTrade.Core/Trading/Traders/TakeProfitStopLoss.cs) her SingleTrader için ayrıdır. Seviyeler gerçekleşen girişte hesaplanır. Kapanış, Reset ve Init sırasında temizlenir. Ters işlemde yeni giriş için yeniden hesaplanır. Strateji her barda bir kez çalışır. StrategySignal ham karardır. Çıkış kararını ExitManagementMode belirler. LastSignal uygulanacak komuttur.

TradeParamsConfig.json içinde StopLoss ve TakeProfit ayrı ExitRule nesneleridir. Enabled, Mode, Basis ve pozitif Value kullanılır.

| Mode | Value anlamı |
|---|---|
| Percent | Gerçekleşen giriş fiyatına göre yüzde. 2 değeri %2 demektir. |
| Points | Kontrat sayısından bağımsız fiyat farkı. |
| Amount | Pozisyonun tamamı için tutar. Puan karşılığı tutar / Quantity. |
| Price | Mutlak piyasa fiyatı. Yalnız Gross geçerli. Girişin yanlış tarafındaki veya girişe eşit seviye o pozisyonda devre dışı kalır. |

Gross komisyon öncesidir. Net için giriş ve beklenen çıkış komisyonu toplamı Quantity değerine bölünür. Bu maliyet yönlü hedef puanına eklenir. Long girişte 100, miktar 20, toplam komisyon 80 ise 120 net kazanç için hedef 110, 100 net kayıp için stop 99 olur. Giriş kayması giriş fiyatında bulunur. Çıkış kayması gerçekleşmede uygulanır. Fiyat boşluğu, kayma ve sonraki açılış nedeniyle sonuç eşikten farklı olabilir.

- ExitTrigger=Close kapanışı kontrol eder. CurrentBarClose aynı kapanışı, NextBarOpen sonraki açılışı kullanır. Son barda sonraki açılış yoksa emir gerçekleşmez.
- ExitTrigger=HighLow açılışta aşılmış seviyeyi açılış fiyatından, diğer temasları ilgili seviyeden işler. Central modunda açılış sonrasında iki seviyeye de temas edilirse koruyucu çıkış önceliklidir. SimpleStrategy iki adayı bağımsız hesapladığı için aynı barda ikisi de geçerliyse stratejinin sırasına göre TakeProfit önce gelir. Bu emirler NextBarOpen modunda da bar içinde gerçekleşir. Kapanışta açılan işlem ilk kez sonraki barda kontrol edilir.
- Bar içi çıkışta MAE/MFE için o barın açılışı, tetikleme referansı ve gerçekleşme fiyatı kullanılır. Gün içi fiyat sırası bilinemediğinden bu yaklaşım uç hareketleri eksik ölçebilir. SlippageMode.HighLow ayrıca tüm barın uç fiyatını kullanan mevcut simülasyondur.
- TradeRecord.AutomaticExit tetikleme barı, seviye, referans ve kuralı saklar. ExitPrice gerçekleşme fiyatıdır. Açık kâr/zarar listelerinde yalnız kesilmiş giriş komisyonu bulunur.
#### İzleyen stop ve seviyeli çıkış

refProje KarAlZararKes kapanışa göre izleyen stopu ve basamak kesişimlerini hesaplar. Burada SingleTrader aynı pozisyonda dört kuralı bağımsız değerlendirir. Hareketli kurallar başlangıçta kapalıdır. İkisi de Points, Amount ve Percent ile Gross veya Net destekler. Net hesapta iki komisyonun puan karşılığı düşülür.

- TrailingStop.Activation izlemeyi başlatan kârdır. Sıfır, girişte izlemeyi başlatır. Distance en iyi değerden izin verilen geri çekilmedir. Örneğin Amount ve Net seçilip Activation=2000, Distance=500 girildiğinde 2.320 net kâr görüldükten sonra korunan tutar 1.820 olur. Yalnız bu kural ile sabit zarar kes isteniyorsa TakeProfit ve SteppedExit kapalı tutulur.
- Percent modunda aktivasyon girişe göre hesaplanır. İzleme mesafesi Long için görülen en yüksek, Short için en düşük fiyatın yüzdesidir. Net seçiminde mesafe için bu fiyat komisyon puanı kadar düzeltilir. Brüt %2 izleyen stop Long pozisyonda 11.000 zirvesinde 10.780 seviyesini korur.
- SteppedExit.Start ilk kâr basamağı, Step artış ve End üst sınırdır. Örneğin 2, 1, 10 ayarlarıyla %5,6 kazanç görüldüğünde %5 korunur. Arada atlanan basamaklar tek hesapta geçilir. End aşılırsa sınırı aşmayan son basamak korunur. Basamağa ulaşmak pozisyonu kapatmaz. Sonraki barda korunan seviyeye temas veya ters yönde aşım çıkış üretir.
- Close modunda kapanış, HighLow modunda Long için High ve Short için Low izlenir. Önce barın başındaki seviyeler değerlendirilir. Çıkış yoksa iyileşen seviyeler sonraki barda geçerli olur. Bu sayede aynı barın fiyat sırası hakkında varsayım yapılmaz. Aynı bar içindeki yükseliş ve geri çekilme yeni seviyeden çıkış üretmez.
- StopLoss, TrailingStop ve SteppedExit arasında Long için en yüksek, Short için en düşük fiyat seçilir. Eşitlikte bu sıradaki ilk kural kazanır. TakeProfit sabit hedef olarak bağımsızdır. Açılış boşluğu, kayma veya NextBarOpen gerçekleşen sonucu değiştirebilir.
- TradeRecord.ExitReason ve AutomaticExit.Kind kapanış nedenini ayırır. TrailingStop mevcut StopLoss, SteppedExit mevcut TakeProfit komutunu kullanır. AutomaticExit.Value izleyen stopta mesafe, seviyeli çıkışta korunan basamaktır. Pozisyon kapanınca, tersine dönünce, Reset veya Init çağrılınca önceki koruma temizlenir. Grafik çizgileri henüz yoktur.

### Bar bazında sinyal yönü

SingleTrader.SignalsList[i] veri dizisindeki i numaralı barın koruyucu çıkışlar dahil nihai sinyal yönünü gösterir. Tüm TraderLists listelerinin uzunluğu Data.Bars.Count kadardır. İlk yön 0 olur. Buy +1, Sell -1, Flat, TakeProfit ve StopLoss 0 yazar. None ve Skip önceki yönü korur. Örneğin None, Buy, None, Sell, Skip, Flat dizisi 0, 1, 1, -1, -1, 0 üretir.

NextBarOpen modunda sinyal kendi barına yazılır. Gerçekleşme bir sonraki açılışta olabilir. Ham sinyal OrderCommandList içinde, gerçekleşme barındaki son karar AppliedCommandList içinde izlenir. TradeHistory yalnızca kapanan işlemleri saklar. Sinyal yönü [TraderLists](TraderLists.md) bar kaydında bir bayt tutar. SingleTrader.SignalsList aynı görünümü döndürür. Reset ve Init listeyi temizler. Terminate sonrasında aynı salt okunur görünüm incelenebilir.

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

Fx ve Crypto için LotCount ve LotStep varsayılanı 0,01, ContractMultiplier 1, CommissionPerLot ve CommissionRate 0 olarak tanımlıdır. CommissionRate ondalık orandır. Örneğin 0,001 işlem tutarının binde biridir. USDTRY için TRY, diğer mevcut FX tanımları için USD, kripto için USDT kullanılır. Sermaye ve ücretler seçili para birimindedir. Otomatik kur dönüşümü, fonlama ve gecelik taşıma gideri hesaplanmaz. Çarpan ve ücretler örnek başlangıç ayarlarıdır.

Bist, Viop, Fx, Crypto, Opsiyon ve Varant ana düğümlerinde önce Default, ardından eşleşen Overrides grubu, son olarak MarketConfig.Args içindeki doğrudan değerler uygulanır. ViopHisse içinde VIP-ASELS, VIP-GARAN ve VIP-AKBNK için 5 kontrat ve kontrat başına 30 TL, VIP-THYAO ve VIP-PGSUS için 10 kontrat ve kontrat başına 40 TL uygulanır. İki grup da 100 çarpanını Default üzerinden alır. ViopHisse ve ViopEndex tam sembol adıyla eşleşir. CSV üst bilgisindeki VIP' bölümünden sonraki VIP- öneki ve seri ekleri korunur. ViopMetal ve ViopParite dayanak ile eşleşir. Bu gruplarda F_ ile başlayan sözleşmelerde sondaki dört vade rakamı atılır. Her sembolün işlem ayarları bağımsız kopyalanır.

XAUUSD ve GLD altın, XAGUSD ve SLV gümüş için aynı piyasa içindeki ortak ayarları kullanır. Yalın kodlar otomatik olarak FxMetal, VİOP önekli kodlar ViopMetal ile eşleşir. BistMetal, OpsiyonMetal ve VarantMetal içindeki `AutoSelect: false` grupları açık MarketId seçimiyle uygulanır. Kodlar CSV dosya adını değiştirmez. FxMetal grubunda altın çarpanı 100, gümüş çarpanı 5000 olarak ayarlandı. Bu değerler diğer piyasalara aktarılmaz.

CreateTradeParams etkin sembolün çözümlenmiş profilini kopyalar. Örneğin VIP'VIP-X030-T için fiyat çarpanı 10 olarak kalır.

### Kayma

SlippageEnabled varsayılan olarak false değerindedir. False iken veya SlippageMode None seçildiğinde referans fiyat değişmez. True iken varsayılan HighLow yöntemidir. Alışta High, satışta Low kullanılır. Short kapatmak alış, Long kapatmak satıştır. Ters yönde işlemde iki adım aynı fiyatı kullanır. HighLow sayısal Slippage ayarını kullanmaz.

CurrentBarClose sinyal barını, NextBarOpen bir sonraki barı seçer. HighLow o barın tamamlanmış verisine dayanır. Özellikle NextBarOpen ile bu bir kötümser geçmiş veri senaryosudur. Açılış anında bilinmeyen fiyatlar kullanıldığı için canlı açılış fiyatını temsil etmez.

Fixed referans fiyata sabit fark, Percentage mutlak referans fiyatının belirtilen yüzdesi kadar fark uygular. Alışta eklenir, satışta çıkarılır. Örneğin 0.5 değeri Percentage için %0,5 anlamına gelir. Kâr/zararda gerçekleşme fiyatı esas alınır. İkinci kez kayma kesintisi yapılmaz.

### Sinyalden pozisyona

SingleTrader.Run(i, isFirstBar, isLastBar) önce bekleyen sinyali açılış fiyatından işler. Stratejinin o bardaki sinyalini sayar. CurrentBarClose modunda sinyali kapanışta işler. NextBarOpen modunda bir sonraki açılışa saklar. Son barda yeni açılış olmadığı için sinyal yalnızca sayılır. Her bar sonunda açık pozisyonun brüt sonucu kapanışla güncellenir.

- Buy açık Short pozisyonu kapatır. Long girişi bütün filtrelerden geçtiyse ve pozisyon yoksa Long açar.
- Sell açık Long pozisyonu kapatır. Short girişi bütün filtrelerden geçtiyse ve pozisyon yoksa Short açar.
- Aynı yön tekrarlandığında miktar değişmez. Flat açık pozisyonu kapatır. TakeProfit ve StopLoss kendi metotlarından Flat metoduna kapanış nedenini iletir. TradeRecord.ExitSignal bu nedeni saklar. None ve Skip işlem üretmez.
- Reset, Init ve Terminate bekleyen sinyali temizler. Terminate açık pozisyonu zorla kapatmaz.

Pozisyon değişimlerinin ayrıntılı logları kapalıyken de işlem geçmişi ve koşum sonu özeti korunur. Başlangıç sermayesi yeterlilik kontrolü henüz uygulanmaz.

## Strateji ve SingleTrader bağlantısı

SetStrategy(strategy) çağrısı StrategyBase türevini aynı anda sahibine bağlar. Program içinde ikinci bir setter çağrısı gerekmez. SimpleStrategy.csx bu sınıftan türetilir. Eski IStrategy uygulamaları çalışmaya devam eder. CSX stratejilerinin Identity bölümünde Name, Version ve VersionDate özellikleri yer alır. Version strateji sürümünü, VersionDate ise sabit sürüm tarihini yyyy.MM.dd HH:mm:ss biçiminde içerir. Koşum saatiyle değişmez ve rapor dosya biçiminin sürümünden bağımsızdır. StrategyBase kullanan betikler OnReset(), OnInit(bars), OnStep(barIndex, isFirstBar, isLastBar) ve OnTerminate() metotlarını protected override olarak tanımlar. Önceden Reset, Init, Run ve Terminate metotlarını doğrudan override eden harici betiklerin bu adlara geçirilmesi gerekir. IStrategy arayüzünün çağrı biçimi korunur.

StrategyBase.IsInitialized oluşturma, Reset, Init başlangıcı, Terminate ve bağlantının kesilmesi sırasında false olur. Yalnızca OnInit başarıyla dönerse true olur. OnInit bu bayrağı kontrol etmez. Hazır olmayan stratejide Run, OnStep çağırmadan None döndürür. SimpleStrategy, Args.PriceSource ile seçilen kaynağı (varsayılan Close) Indicators.Trend.ResolvePriceSource ile alır. İki ortalama ve kaynak uzunluğu bar sayısına eşit olmalıdır. SuperTrendStrategy trend ve yön dizilerini aynı şekilde denetler. Uzunluk hatası ilklemeyi durdurur. MA hesabında NotImplementedException uyarı olarak kaydedilip çağırana iletilir.

- Trader özelliği gerçek SingleTrader referansını verir. Özelliğin dışarıdan ataması yoktur. Nesnenin kendisi değiştirilebilir. Script pozisyonu ve listeleri okur, emir kararını Run dönüş değeriyle iletir. Atama öncesinde veya bağlantı kaldırıldıktan sonra Trader erişimi hata verir.
- Reset ve Init sahipliği korur. Aynı stratejinin aynı nesneye tekrar atanması etkisizdir. Başka bir trader'a bağlı örnek reddedilir. Strateji değiştirilirse eski örnek serbest kalır. TraderManager, Terminate tamamlandıktan sonra ReleaseRunData ile bağlantıyı kaldırır. EmptyStrategy ortak ve durumsuz kalır.
- Run içinde Trader.Position, Trader.CurrentBar, Trader.TradeHistory ve Trader.TakeProfitStopLoss kullanılabilir. Güncel bar için Trader.Lists.BeforeStrategyNetUnrealizedProfitAmountList[barIndex] gerçekleşmiş giriş komisyonunu içerir. Bu tutarda henüz kesilmeyen çıkış komisyonu yoktur. Merkezi Net eşiklerinde iki yönün komisyonu dikkate alınır.

### Strateji parametreleri ve grafik serileri

- Optimizasyon kendi SingleTrader nesnesini OptEnabled açık oluşturur. Bu özellik Reset ve Init sırasında değişmez. Normal SingleTrader için kapalıdır. Optimizasyonun rapor seçimi [OptimizationStatistics](Optimization.md) tarafından yönetilir.
- `IsValidParameterCombination()` strateji oluşturulduktan sonra, gösterge hesabından önce çağrılabilir. SingleTrader.Init geçersiz kombinasyonu reddeder. [SingleTraderOptimizer](Optimization.md) aynı metotla bu kombinasyonları bar döngüsüne girmeden Skipped olarak kaydeder.
- SimpleStrategy için `MaType` EMA, SMA veya WMA seçer. Mevcut `FastEmaPeriod` ve `SlowEmaPeriod` alanları her üç türün periyotlarıdır. Hızlı periyot pozitif ve yavaş periyottan küçük olmalı, `FirstSignalBarIndex` negatif olmamalıdır.
- [Plot renk kataloğu](PlotColors.html) aynı örnek veride renk sırasını ve çizgi kontrastını gösterir. ChartConfig.json içindeki PlotColors dizisi GetPlotIndicators ve GetPlotSeries için kullanılır. AppConfig.json içindeki AppSettings.ChartConfig.Args.PlotColors ile geçersiz kılınabilir. Renkler #RRGGBB biçimindedir. Her panel ilk renkten başlar ve dizi bittiğinde başa döner. Alan yoksa veya dizi boşsa eski beş renk kullanılır. Sinyal, PnL ve getiri renkleri ayrıdır.
- 29.12.2026 kontrolünde gerçek THYAO 5 dakikalık son 450 bar üzerinde EMA 4 ile EMA 80 arasında dörder artan 20 çizgi çizildi. 1550 × 960 Chrome görünümünde altı hazır palet ve bir rengi değiştirilmiş Custom paletinde 140 renk kodu yapılandırmayla eşleşti. Özel plotların değerleri gerektiğinde alt satıra geçer. Tüm değerler iki satıra sığdı. Aynı piksele düşen seriler örtüşebilir. Çizgi etiketleri renk ve sayısal değeri birlikte verir.
- Strateji ek paneller için `GetPlotSeries()` ile `StrategyPlot(Panel, Name, Values, IsSignal)` kayıtları döndürebilir. Aynı panel adını taşıyan seriler tek eksende görünür. Panel ve seri adı çifti benzersiz olmalıdır. Init bittiğinde her dizi bar sayısı kadar yer içermelidir. Run dizileri yerinde doldurabilir. Eksik değerler için double.NaN kullanılır. IsSignal basamaklı çizgiyi seçer, işlem komutu üretmez. Bu ek seriler grafik içindir.
- `GetFastMA()` ve `GetSlowMA()` hesaplanan dizileri verir. SingleTrader, strateji Init sonrasında `GetPlotIndicators()` ile adları ve dizileri bir kez alır. TraderLists aynı dizileri Terminate sonrasında da tutar, Reset ve Init eski bağlantıları temizler.
- LightweightCharts son panelde seçili sembol ve periyodun strateji serilerini gösterir. Örneğin EMA 9/21 için seri adları `EMA(9)` ve `EMA(21)` olur. İlk 21 analizli veri sütunundan sonra katalog sırasıyla ham gösterge değerleri gelir. Bağımsız EMA 20/50 katmanı OHLC panelinden kaldırıldı. Strateji ortalamaları son panelden yönetilir.
- Son panelde her ortalamanın türü, periyodu, rengi ve kalınlığı ayrı düzenlenir. `strategyMAParameters()` seçili seri için kaynak adı, tür ve periyot döndürür. Önizleme kapanış fiyatlarından hesaplanır. Strateji değerlerine dön seçeneği özgün dizileri ve görünümü geri getirir. Yerleşim kaydı aynı kaynak adlarıyla eşleştiğinde tercihler yüklenir. SimpleStrategy için Çalıştır düğmesi önizlemedeki hızlı ve yavaş ortalamaları ayrı ayrı uygular. FastMaType ve SlowMaType belirtilmezse ortak MaType kullanılır.
- GetParameters alan adı, etiket, ilk koşumdaki değer ve isteğe bağlı sınırları verir. int, double, bool ve seçenek listeli string desteklenir. SimpleStrategy ortalama önizlemesini AverageIndex ile ilişkilendirir. SuperTrendStrategy için Period ve Multiplier düzenlenir. Çizgiler sabit kimlik ve sırayla dönmelidir. Ek panellerin tanımı değişirse grafik yeniden açılır.
- Yerel /rerun isteği yalnızca bildirilen alanları içeren JSON nesnesi kabul eder. Tür, sınır ve IsValidParameterCombination doğrulanır. Mevcut veriyle ayrı bir AlgoTrader içinde tek SingleTrader çalışır. İlk koşuma dön seçeneği başlangıç değerlerini yükler. Grafik, analiz sütunlarını, işlem sayısını ve net kârı alır.
- Sonuç yalnız açık grafikte kullanılır. Başarısız istek önceki sonuçları korur. Sembol veya periyot yeniden yüklendiğinde ilk analiz gelir. JSON ve ilk koşumun rapor dosyaları değişmez.

### Teyitli hesap stratejisi

[10] akışında sanal hesap seçili stratejiyi, teyitli hesap [ConfirmationStrategy](../../codes/src/AlgoTrade.Core/Trading/Strategies/ConfirmationStrategy.cs) sınıfını çalıştırır. Her barı önce sanal hesap işler. Teyitli hesabın stratejisi aynı bardaki sanal pozisyondan bir hedef üretir. StrategyBase.ReturnsPositionTarget yalnızca bu stratejide açıktır. SingleTrader bu hedefi, MultipleTrader tarafından dışarıdan verilen hedeflerde olduğu gibi ResolveTarget ile işler. FLAT hedefi açık işlemi kapatabilir. Koruyucu çıkıştan sonra aynı barda yeniden giriş engeli korunur. Dışarıdan hedef verilirse strateji tekrar çağrılmaz.

[13] akışında sanal hesap [ConfirmedMultipleTrader](../../codes/src/AlgoTrade.Core/Trading/Analysis/ConfirmedMultipleTrader.cs) içindeki MultipleTrader.MainTrader olur. ConfirmedTrader her barda önce kaynak trader’ı, ardından gerçek hesabı ilerletir. Çocukların oyları, bileşke ve yeniden giriş kuralları MultipleTrader içinde kalır. Teyit, ana hesapta gerçekleşen pozisyonu takip eder. Kaynak grubun Reset, Init ve Terminate çağrılarını aynı koşum yönetir.

### Merkezi ve stratejiye özel kararlar

Altı sinyal ve beş filtrenin yöntem seçimleri TradeParamsConfig.json içindeki Params.Default.Signals ve Params.Overrides[].Signals ile yönetilir. StrategyBase bu değerleri Trader.Signals üzerinden okur. Altı sinyal ve üç zaman filtresi için Enabled ve ModeIndex birlikte bulunur. Yön izinlerini Params.Default.EnableLong ve EnableShort belirler. Örneğin BuyModeIndex 0 ve BuyEnabled false ise SimpleStrategy alış yöntemini çalıştırmaz. BuyModeIndex −1 olduğunda alım koşulu hiç hesaplanmaz. Varsayılan olarak tüm izinler açıktır ve indeksler 0 değerindedir. 0 mevcut yöntemi çalıştırır, −1 ilgili strateji koşulunu kapatır. Strategy modunda kâr al seçimi SteppedExit, zarar kes seçimi TrailingStop için de geçerlidir. Central modundaki çıkışlar bu indekslerden bağımsızdır.

TradeParamsConfig.json içinde TradeParams.SingleTrader dizisinden AppConfig.json ile Id seçilir. Params.Default bütün işlem ayarlarını içerir. Params.Overrides içindeki her grup Symbols listesi ve yalnızca değişecek alanları taşır. Örneğin StopLoss.Value değiştiğinde Mode, Basis ve Enabled korunur. Days gibi diziler tümüyle değiştirilir. Sembol öneki kaldırılır, büyük/küçük harf ayrımı yapılmaz. Aynı sembol iki kez yazılamaz. Eşleşmeyen sembol ortak ayarları kullanır.

Türetilmiş profiller BaseId ile bir üst profile bağlanır. Profil okuyucu seçilen zincirde bilinmeyen üst kimlikleri ve döngüleri reddeder. Kök profilin Params.Default değerleri üzerine üstten alta her profilin Overrides nesnesi alan bazında uygulanır. Kökün Params.Overrides sembol listesi miras alınır. Türetilmiş profilde SymbolOverrides verilirse listeyi değiştirir, boş dizi ise temizler. Eşleşen sembol grubunun ardından AppConfig.json içindeki TradeParamsConfig.Args uygulanır. OnlyBuySell (1), Default (0) profilinin sembol istisnalarını temizler. BuySellWithTP (2) ve BuySellWithFilters (4) profil 1 üzerinden türetilir. BuySellWithTP_SL (3), profil 2’den kâr al ayarlarını devralıp zarar kesi açar. Piyasa, birim miktarı, çarpan, para birimi ve komisyon MarketConfig.json üzerinden belirlenir. Her sembol ve trader kendi parametre kopyasını alır.

Her SingleTrader kendi Signals izinlerini tutar. Dış kod örneğin trader.Signals.SellEnabled = false ile stratejinin Sat sinyalini kapatabilir. Altı sinyal izni ve üç filtre izni başlangıçta açıktır ve Reset ile Init sırasında korunur. Trader.Signals üzerindeki DayFilterEnabled, TimeFilterEnabled ve SessionEndFilterEnabled o bar için hesaplanan filtre sonuçlarını sinyal izinleriyle aynı bölümde eler. Kalan filtreler FlatEnabled iznini gözeterek uygulanır. Gün ve saat izinleri AllowEntry için de geçerlidir. Merkezi filtreler, zorunlu seans kapanışı ve motorun yön izinleri bağımsızdır. SimpleStrategy kapalı adayları Skip, Flat, TakeProfit, StopLoss, Buy, Sell sıralamasından çıkarır. Strateji önce adayları hesaplar, ardından işlem filtrelerini ve son olarak sinyal izinlerini uygular. FlatEnabled kapalıysa filtre kaynaklı Flat da elenir. İzinler merkezi çıkış ve zorunlu seans kapanışı kurallarını değiştirmez.

TradeParamsConfig.json içinde ExitManagementMode ve FilterManagementMode bağımsızdır. İkisinin de varsayılanı Strategy değeridir. Central seçildiğinde ilgili kararı SingleTrader verir. Ham StrategySignal korunur. Central çıkışta stratejinin Flat, TakeProfit ve StopLoss sinyalleri, Central filtrede Skip sinyali uygulanmaz. EnableLong ve EnableShort her iki modda da geçerlidir.

**Stratejinin bar bilgileri**

StrategyBase.Init grafik periyodunu ve isteğe bağlı strateji argümanlarını hazırlar. Reset, Init ve bağlantının kesilmesi eski bar bilgilerini temizler. SingleTrader bekleyen emri işledikten sonra StrategyBase.Run, OnStep öncesinde ResolveRunContext çağırır. Betik tekrar çağırmaz. currentTime ve currentDate barın açılış zamanından gelir. sonYon o andaki pozisyonu A, S veya F olarak gösterir. isFirstOfDay, isFirstOfWeek ve isFirstOfMonth veri dizisinin ilk barında da doğrudur. Hafta pazartesi başlar. isLastOfDay yalnızca sonraki barın tarihine bakar ve veri sonunda da doğrudur. Bu bilgi geçmiş veriye özgüdür, seans kapatma sinyali olarak kullanılmaz.

StrategyConfig.json içindeki Args üzerinden IsTimeEnabled, StartTime, StopTime, IsDayEnabled, StartDay, StopDay, IsTriggerTimeEnabled ve TriggerTime okunabilir. Saat ve tarih aralıklarının iki ucu dahildir. Üç kontrol varsayılan olarak kapalıdır. SimpleStrategy etkin saat veya tarih aralığının dışında alış ve satışı engeller. Signals.FlatEnabled açıksa Flat adayı üretir. Skip önceliği korunur. isTriggerTime yalnızca bilgi verir. Emir anındaki TradeFilter kontrolleri bağımsızdır.

**Dönüştürülen CSX stratejileri**

[Strateji kataloğu](../../codes/inputs/configs/appConfig/StrategyConfig.json) simpleStrategies içindeki 30 betiği ve customStrategies içindeki dört betiği içerir. [Kullanım rehberi](../../codes/inputs/configs/appConfig/StrategyConfig.md) seçim ve mod farklarını açıklar. SimpleStrategy ile SimpleMAStrategy ve SuperTrendStrategy ile SimpleSuperTrendStrategy ayrı profillerdir.

StrategyBase.Signals.cs kesişim yardımcılarını, dizi boyutu denetimini ve ResolveSignals metodunu sağlar. Yeni betikler gösterge dizilerini OnInit içinde oluşturur. OnStep hazırlık süresini kontrol eder. EvaluateSignals giriş adaylarını hesaplar. ResolveSignals izinleri ve zaman filtrelerini uygular. Skip ve Flat önceliklidir. Strategy yönetiminde çıkış varsa girişten önce işlenir. Central yönetiminde çıkış kararını SingleTrader verir. MaDamar ve SaatReferansi için pozitif TakeProfitTL, giriş komisyonu ve kapanış fiyatından tahmin edilen çıkış komisyonuyla birlikte değerlendirilir. Gerçekleşme fiyatını motor belirler.

**Ortak parametreler ve işlem filtreleri**

AppConfigLoader, StrategyConfig dosyasındaki Default.Args üzerine seçilen stratejinin Args, Overrides, seçilen Versions kaydının Overrides ve ana AppConfig içindeki StrategyConfig.Args alanlarını sırasıyla uygular. StrategyConfig.Version parametre sürümünü seçer. Betiğin kod sürümü bağımsızdır. Sürüm kimliği ve adı koşum önbelleğine ve ikili çıktı ayarlarına yazılır. BuyModeIndex ve SellModeIndex sembolün sinyal ayarlarına uygulanır. Strategy çıkış yönetiminde TakeProfitModeIndex ve StopLossModeIndex okunur. Açıkça verilen TakeProfitEnabled ve StopLossEnabled hem sinyali hem ilgili kuralı ayarlar. TradeFilter her sembolün TradeParams kopyası üzerinde alan bazında birleştirilir. Böylece boş TradeFilter, sembol ayarlarını korur. StrategyBase içindeki IsTradingDay ve IsTradingTime hem stratejinin bar kontrolünde hem AllowEntry içinde kullanılır. ShouldCloseSession aynı profilden seans sonunu denetler. Stratejiler bu metotları Filters bölümünde override edebilir.

StrategyBase, TP ve SL değerlerini strateji örneğinde saklar. IsValidParameterCombination işaret, kademe sırası ve çarpanları denetler. Grafik için GetParameters, etkin çıkış yöntemlerinin kullandığı alanları döndürür. SimpleStrategy alış ve satışta etkin yöntemlerin ek alanlarını da sunar. Ayrıntılar [strateji ayarlarında](../../codes/inputs/configs/appConfig/StrategyConfig.md) yer alır.

**SimpleStrategy giriş yöntemleri**

BuyModeIndex ve SellModeIndex bağımsızdır. İlgili yönün izni açık olmalı ve FirstSignalBarIndex değerine ulaşılmalıdır. −1 yöntemi kapatır. 0 hızlı ve yavaş ortalamaların kesişimi, 1 seçilen fiyat ile hızlı ortalamanın kesişimi, 2 yavaş ortalamanın eğim dönüşü, 3 ortalamaların birbirine göre konumu, 4 BandThreshold oranının aşılması, 5 RetestLookback aralığındaki kesişimden sonra yavaş ortalamanın yeniden sınanması, 6 ConfirmBars önceki kesişimin doğrulanması, 7 hızlı ortalamanın konumu ve SlopeLookback aralığındaki eğimidir.

**SimpleStrategy ve SuperTrendStrategy çıkış yöntemleri**

Strategy yönetiminde TakeProfitModeIndex ve StopLossModeIndex bağımsızdır. −1 kapalıdır. 0 yapılandırılmış Evaluate yolunu korur. 1–6 bar kapanışında brüt değerlerle çalışır. İlgili Signals izni ve TakeProfit veya StopLoss kuralının Enabled değeri açık olmalıdır. Yeni yöntemlerde kararı ExitDecision taşır, gerçekleşme zamanını ExecutionMode belirler. SuperTrendStrategy ortak EvaluateConfiguredExit metodunu çağırır. Central çıkış yönetimi değişmez. Tablodaki sayılar varsayılan değerlerdir.

| İndeks | Yöntem | Kâr al | Zarar kes |
|---|---|---|---|
| 1 | Kademeli tutar, aşağı kesiş | 5000…49000 | −1000…−9000 |
| 2 | Kademeli yüzde, aşağı kesiş | %2…%9 | −%2…−%9 |
| 3 | Tek tutar, kesiş | 2000 üstüne | −1000 altına |
| 4 | Girişe göre yönlü fiyat değişimi | > %2 | < −%1 |
| 5 | Pozisyonun anlık tutarı | ≥ TakeProfitPnlAmount (1000) | ≤ StopLossPnlAmount (−500) |
| 6 | Pozisyonun anlık yüzdesi | ≥ TakeProfitPnlPercent (3) | ≤ StopLossPnlPercent (−2) |

5 ve 6 için parantezler Args anahtarlarının varsayılan değerlerini gösterir. Kesişlerde giriş barının önceki kârı sıfır kabul edilir. Sonraki barlarda önceki kapanış aynı pozisyonun girişine göre değerlendirilir. SimpleStrategy ilk iki ortalama hazır olana kadar None döndürür.

StrategyBase üzerinden Trader, Indicators, Position, CurrentBar, TradeParams, TakeProfitStopLoss ve TradeFilter erişilebilir. SimpleStrategy açık pozisyonda Strategy modunda takeProfitModeIndex ve stopLossModeIndex değerlerini bağımsız kontrol eder. İndeks 0 için Evaluate yalnızca ilgili çıkışı hesaplar. İki karar ayrı saklanır. Kararın Signal değerini döndürürse motor aynı barın fiyatını, seviyesini ve çıkış türünü kullanır. Strateji bu çağrıyı yapmazsa motor onun yerine değerlendirme yapmaz. Pozisyonun seviyelerini SingleTrader hazırlar. Güncel barın işlem uçları ve takip seviyeleri strateji döndükten sonra güncellenir.

| Kural | Merkezi | Strateji içinde |
|---|---|---|
| Çıkış | SingleTrader Evaluate çağırır. | Run ortak hesaplayıcıyı veya kendi kurallarını kullanır. |
| Filtre | SingleTrader gün, saat ve seans sonunu kontrol eder. | SimpleStrategy.Run sinyal izinlerinden önce gün, saat, seans sonu ve iki yön iznini uygular. ShouldCloseSession seans sonunu, AllowEntry gerçekleşme zamanını kontrol eder. |

### İşlem filtreleri

[TradeFilter](../../codes/src/AlgoTrade.Core/Trading/Traders/TradeFilter.cs) ayarları TradeParamsConfig.json içindeki TradeFilter altında tutulur. Her trader kendi gün dizisini alır. FilterDays, FilterTime ve CloseAtSessionEnd başlangıçta kapalıdır. JSON içindeki hafta içi ve 09:30–18:00 değerleri örnektir. Borsa takvimi veya tatil kontrolü yoktur.

- FilterDays açıkken Days içindeki İngilizce gün adlarına izin verilir. FilterTime açıkken Start ve End sınırlarını IncludeStart ve IncludeEnd belirler. Gece yarısını aşan bir aralığın sabah bölümü başladığı güne aittir. Örneğin pazartesi 21:00–02:00 izni salı 01:30 için de geçerlidir.
- CSV saati bar açılışı kabul edilir. GrafikPeriyot dakika sayısıysa kapanışa bu süre eklenir. Örneğin beş dakikalık 17:55 barı 18:00'de kapanır. Dakika bilgisi bulunmazsa iki kontrol de bar etiketini kullanır. Kayıtlardaki bar zamanları değişmez. CurrentBarClose kapanış saatini, NextBarOpen sinyalden sonraki gerçek barın açılış saatini denetler.
- Signals.GeneralModeIndex tüm CSX stratejilerinde generalModeIndex olarak okunur. Varsayılanı 0 olan bu genel seçiciye işlem motorunda bir davranış bağlanmaz. [Optimizasyon parametreleri ve modlar](Optimization.md) bölümünde sabit ve taranan değerlerin kullanımı açıklanır.
- TradeParamsConfig.json içindeki Signals bölümünde DayFilter, TimeFilter ve SessionEndFilter için Enabled ve ModeIndex ayrı seçilir. LongFilterModeIndex ve ShortFilterModeIndex yalnızca stratejideki yön kontrolünü seçer. ModeIndex 0 ise filtre sonucu hesaplanır. Enabled kapalıysa sonuç uygulanmaz. −1 ilgili strateji kontrolünü kapatır. Gün ve saat seçimi gerçek giriş zamanında da geçerlidir. Motorun yön izinleri ve zorunlu seans kapanışı korunur.
- Strategy filtre modunda SimpleStrategy bar kapanışında gün veya saat penceresi dışındaysa ya da seans bitmişse Buy ve Sell elenir, Flat etkinleşir. Sinyal seçiminde Skip önce gelir. Zorunlu seans kapanışını motor uygular. Long veya Short izni kapalıysa o yöndeki aday elenir. Ters yönde açık pozisyon varsa Flat etkinleşir. Filtre kaynaklı Flat, merkezi çıkış modunda da geçerlidir. Merkezi otomatik çıkış tetiklenmişse önceliğini korur.
- Central filtre modunda gün ve saat kısıtları tek başına pozisyon kapatmaz. Gerçekleşme anında engellenen yeni giriş Skip, engellenen ters giriş Flat olur. NextBarOpen için strateji sinyalinin üretildiği barın kapanışı ile emrin gerçekleşeceği barın açılışı ayrı denetlenir. Aynı barda bir açılış emri işlendiyse onun kayıt bilgileri korunur.
- CloseAtSessionEnd ayrı çalışır. SessionEnd saatine ulaşan veya onu geçen ilk mevcut barın kapanışında pozisyon kapatılır. Seans sonuna denk gelen barda yeni giriş ve yeniden giriş engellenir. Günün kalanında giriş kapalıdır. Gece seansında sonraki Start yeni seansı açar. 00:00 gün sonudur. Verinin kesilmesi kapanış gerekçesi sayılmaz. Otomatik TP/SL önceliklidir. Zorunlu Flat gerekçesi EndOfSession olur. NextBarOpen modunda da zorunlu kapanış ertelenmez.
- Strategy filtre modunda aşağıdaki metotlar isteğe bağlıdır. ShouldCloseSession bekleyen emirden önce çalışır. AllowEntry yalnızca merkezi izinlerden geçen yeni giriş adaylarında çağrılır. Açılışta karar verirken henüz oluşmamış High, Low ve Close verilerini kullanma. Strateji seans koşulunu birden fazla barda sürdürmek istiyorsa o barların her birinde true döndürür.

```csharp
// CSX başında using AlgoTrade.Core.Trading.Traders;
public override bool AllowEntry(PositionType direction, DateTime executionTime)
{
    return direction == PositionType.Long && executionTime.Hour >= 10;
}

public override bool ShouldCloseSession(DateTime barOpen, DateTime barClose)
{
    return barClose.Hour >= 18;
}
```

## Stratejilerin yaşam döngüsü

1. Strateji profili etkin sembole göre seçilir. CSX yolu StrategyConfig.json konumuna göre çözülür. StrategyManager her örneğe o koşumun birleştirilmiş Args değerlerini aktarır. Eski tek dosyalı yapıda AppSettings.StrategyFile yolu AppConfig.json konumuna göre çözülür. Mutlak yol da kullanılabilir. Alan yoksa eski veri denemeleri için EmptyStrategy her barda None döndürür. Geçersiz dosya veya derleme hatası koşumu durdurur.
2. AlgoTrader.Configure içinde StrategyManager.Load kaynak dosyayı kontrol eder. Yol ve içerik değişmediğinde aynı derlenmiş kod kullanılır. CSX, Roslyn ile uygulama sürecinde çalışır. Yalnızca güvenilen scriptleri seç.
3. RunSingleTrader içindeki döngü, gelen üretim fonksiyonunu her trader için ayrı çağırır ve dönen IStrategy nesnesini Init öncesi Strategy özelliğine atar. Trader sınıfları StrategyManager referansı taşımaz. Script her çağrıda yeni nesne döndürmeli ve değişebilir static alan kullanmamalıdır. Terminate sonrasında strateji referansı bırakılır.
4. SingleTrader.Reset() sayaçları sıfırlar ve Strategy.Reset() çağırır. SimpleStrategy.Reset() ve Terminate() iki EMA dizisinin referanslarını bırakır. SingleTrader.Init() sırasında Strategy.Init(Data.Bars) seçilen fiyat kaynağının hızlı ve yavaş ortalamalarını ortak yöneticiden alır. Stratejiler aynı seri ve periyot için aynı sonuç dizisini okur. SingleTrader.Run(i, isFirstBar, isLastBar) aynı indeksle Strategy.Run(i, isFirstBar, isLastBar) çağırır. Yalnızca i-1 ve i indeksleri karşılaştırılır. Önceki ve güncel değerler hazır olduğunda hızlı EMA yavaş EMA değerini yukarı keserse Buy, aşağı keserse Sell, diğer durumlarda None döner. Mevcut 20 ve 50 periyotlarında EMA değerleri 51. barda karşılaştırılabilir. StrategyConfig.json içindeki FirstSignalBarIndex ve betiğin varsayılanı 0 değerindedir. EMA değerleri hazır olduğunda ilk kesişimden itibaren sinyal üretilebilir. Daha büyük bir indeks seçilirse o indeksten önce kesişim sinyali verilmez. Reset her iki ortalamayı sıfırlar. SingleTrader LastSignal ve GetSignalCount ile sonucu sunar. TradeSignals değerleri None (0), Buy (1), Sell (2), Flat (3), TakeProfit (4), StopLoss (5) ve Skip (6) olarak tanımlıdır. SimpleStrategy ortak LogManager ile Reset, Init ve Terminate çağrılarını kaydeder. İlk ve son bar bayrakları seçilen koşum aralığına aittir. Kesişim için önceki barın varlığı ayrıca i > 0 ile kontrol edilir. StrategyBase içindeki Al(), Sat(), FlatOl(), PasGec(), KarAl() ve ZararKes() birer TradeSignals değeri döndürür. Run içinde örneğin `signal = Al();` ile sonuç atanır. SimpleStrategy önce yapılandırılan çıkışı, ardından Strategy çıkış modunda fiyat iki EMA arasındaysa FlatOl koşulunu değerlendirir. Isınma süresi dolduktan sonra Strategy filtre modunda ilk sinyal indeksine ulaşılmadıysa veya ortalamalar sonlu değilse PasGec döner. Ardından kesişimler değerlendirilir. Her koşumda sayaçlar sıfırlanır. Bar listesi ortak ve salt okunurdur. Gelecekteki barlara erişmemek stratejinin sorumluluğundadır.
5. Menüde 5 ile oku ve çalıştır. 2 ile mevcut veriyi kullanarak tekrarla. Automatic modu veri ve grafik akışını korur. MultipleTrader ayrı bir CSX dosyası ile çocuk kararlarını birleştirir. Gerçek emir iletimi uygulanmadı.

## Koşumu logdan takip etme

`codes/outputs/logs/app.log` içinde [Menu] seçimi, [AlgoTrader] aktif seri, [StrategyManager] script yolu ve derlemenin durumu, [TraderManager] trader sayısı sırasıyla görünür. [AlgoTrader] Run özeti yalnızca bar döngüsünün süresini ve tüm trader'ların tamamladığı bar sayısını gösterir. Trader sayısıyla çarpılmaz. Completed, Cancelled ve Failed sonuçlarını ayır. Sinyal adetlerini ve Terminate kayıtlarını ardından kontrol et. Run hataları trader kimliği, strateji adı ve bar indeksini içerir.

SingleTrader konsolunda her bölüm `WriteSection` ile bir boş satırdan sonra başlar. Running SingleTrader altında Reset, Init, Run, strateji başlangıcı ve bitişi, FinalizeLists ve doğrulama sonucu girintili görünür. Strateji başlangıcı ilk barın çağrısından önce, bitişi son barın çağrısı başarıyla döndüğünde yazılır. Sonlandırmada istatistik, performans ve metrik hesaplarının başlangıcı ve tamamlanması ayrı gösterilir. `WriteDetail` teknik akışı konsola göndermeden etkin günlük hedeflerine iletir. Her yazma işlemi bir boş satırla ayrılır. Dosya adı başlangıçta `Saving statistics to SingleTraderStatistics.csv...`, başarıyla kapatılınca `SingleTraderStatistics.csv saved.` biçiminde gösterilir. Birlikte yazılan dosyaların başlangıç ve bitiş mesajları gruplanır. Hata ve iptal kayıtları konsolda kalır.

### SingleTrader raporları

Konsol [2] ve [5] akışında SaveBinary ve LoadBinary açıkken grafik ve rapor aynı Lazy<SavedRun> üzerinden girdi kopyasını bir kez okur. Arşiv yolu kapalıysa PrepareLogExport bellekten ReportRun oluşturur. SingleTraderReport her iki durumda da ReportRun kullanır. Arşivden okunduğunda kapanan işlemlerin özetleri performans satırlarından tekrar oluşturulur.

SingleSymbolMultiPeriod ve MultiSymbolMultiPeriod altında UseDefaultPeriod varsayılan olarak true değerini alır. Çoklu sembolde yalnızca DefaultSymbol için hesaplama yapılır. False seçildiğinde [2] ve [5] ek periyotları ayrı bir AlgoTrader üzerinde sırayla işler. Bu seçim grafik modundan bağımsızdır. Kayıt ve okuma açıkken rapor kuyruğuna arşiv okuma işleri eklenir. Diğer durumlarda raporlar listeler sıfırlanmadan önce yazılır ve açık grafik sonuçları bellekten alır. Grafik, hazırlanan periyodun yazımı tamamlanınca kaydı okuyabilir. Menüye dönmeden önce iki görev de beklenir.

`SingleTrader.Terminate()` son pozisyon özetini yazar, stratejiyi sonlandırır ve istatistik, performans ve metrikleri hesaplar. `TraderManager` veri ve strateji bağlantılarını bırakır. Konsoldaki RunSingleTrader süresi ana STB kaydını içerir. Grafik ve arka plan raporları bu sürenin dışındadır.

LightweightCharts sunucusu dinlemeye başlayıp varsa tarayıcı açılışı tetiklendikten sonra `WriteTraderDataToFilesAsync` raporları arka planda yazar. Grafik kapalıysa veya başlatılamazsa yazım yine yapılır. Eşlenik CSV ve TXT dosyaları tek geçişte üretilir. Başarı kayıtları dosyalar kapatılınca yazılır. Menüye dönmeden önce yazma görevi beklenir. Böylece aynı listeler okunurken Reset veya Init uygulanamaz. Kütüphane kullanıcıları veri bağlantısı mevcutken tamamlanmış koşum için `SaveLogs` çağırabilir.

Çıktı yolu `codes/outputs/logs/singleTrader/Current/<sembol>/<periyot>/` şeklindedir. Örneğin `VIP-X030-T/01`. Aynı koşumda aynı hedefi kullanan ikinci ve sonraki trader'lar `Trader-<Id>` altına yazılır.
[RunOutput](../../codes/src/AlgoTrade.Core/Trading/RunOutput.cs) menü ve CSX koşumlarında bütün periyotların raporlarını aynı geçici klasörde toplar. Yazım tamamlanınca eski Current klasörü dosyalar kopyalanmadan Archive/yyyyMMdd_HHmmss altına taşınır. Tarih ve saat eski koşumun Run.json dosyasındaki yerel başlangıç zamanıdır. Aynı isim varsa _1, _2 şeklinde sıra eklenir. Yeni klasör Current olur. İlk koşumda Archive boştur. Rapor üretilmediğinde, iptalde veya yazım hatasında önceki Current korunur. Açılış ve menü temizliği bu raporları silmez. Arşivler otomatik silinmediğinden her raporlu koşum disk kullanımını artırır.

[SingleTraderReport](../../codes/src/AlgoTrade.Core/Trading/Reports/SingleTraderReport.cs) tarafından üretilen dosyaların varsayılan öneki `SingleTrader` olur.

- `Statistics` TXT ve CSV ana özettir. Referans anahtarlarına portföy, All/Long/Short brüt ve net metrikler ile son bar değerleri eklenir. `IslemSayisi` işlem sayacıdır. Kapanan pozisyon sayısı için `ClosedTrades`, komisyon sonrası sonuç için `All.Net.Total` kullanılır. `NetKarFiyat` referans terminolojisinde brüt kazanç ve kayıpların toplamıdır. Portföy sonucu açık pozisyonu da içerir.
- `StatisticsMinimal` ve `Metrics` TXT ve CSV, aynı özetteki alanları seçer. Tam ve minimal `Formatted` ve `Grid` TXT görünümleri aynı kaynağı kullanır. Hesaplanamayan metrikler N/A olarak görünür. Referansa özgü sistem kimlikleri boşsa üç nokta kullanılır.
- `Lists` TXT ve CSV her barı yazar. İlk 53 sütun referans sırasındadır. Strateji öncesi ve sonrası brüt/net gerçekleşmiş ve açık sonuçlar, komisyon, bakiye, özsermaye, getiri, sinyal ve emir ayrıntıları ek sütunlardadır. `ListsMinimal` aynı satırdan 22 sütun seçer. Büyük koşumlarda tam liste birkaç GB tutabilir.
  110 public listenin 24'ü referans başlıklarıyla yazılır. Örneğin `BarIndexList` → `BarNo`, `DirectionList` → `Yon`, `ExecutionPriceList` → `Seviye`. Diğer 86 sütunun başlığı sondaki `List` kaldırılarak oluşturulur. `NormalizedGrossEquity` başlangıç sermayesi 100 kabul edilen seridir. `TrailingStopList` ve `TrailingStopLevelList` aynı seviyeyi taşır. Pasifken ilki 0, ikincisi null verir. Puan bakiyesi ve yüzdesi hem referans hem ek sütunlarda doğrudan motor listelerinden okunur. Yalnızca üç mikro miktar listesi sıfır için ayrılmıştır.
- `Performans` açık pozisyonu son bardaki değeriyle içerir. `TradeHistory` yalnızca kapanan pozisyonların giriş, çıkış, süre, ekstrem fiyat ve barları, MAE/MFE, komisyon ve kâr/zararını gösterir. İkisi de TXT ve CSV üretilir.
- SingleTraderBinary, Terminate öncesinde veri bağlantısını alır. Analiz tamamlanınca grafik açılmadan SaveBinary çalışır. Aynı arşiv outputs/binaries/singleTrader ve inputs/binaries altına yazılır. İlk klasör açılışta ve [9g] dışındaki etkin ana menü işlemlerinden önce temizlenir. Girdi arşivi korunur. Menü yalnızca girdi klasörünü okur. Normal koşumda etkin arşivden okunan grafik, canlı trader bağlantısıyla parametreleri tekrar çalıştırabilir. Geçici dosya kapandıktan sonra KeepHistory açıksa tarihli kopya oluşturulur ve ardından sabit adlı hedef değiştirilir. Grafikten /rerun bu kuyruğa girmez.
- Strateji parametrelerinin sayısal türü STB içinde korunur. Eski kayıtlarda tür JSON değerinden ve sınırlardan çıkarılır. STB sürüm 2 sıkıştırılmış bir ZIP dosyasıdır. Sürüm 1 grafik desteği korunur. configs/ okunan dosyaları, strategy/ derlenen CSX metnini saklar. Grafikle paylaşılmayan rapor dizileri indicators.bin içinde yer alır. ResetTime ve LastSignal sonuçlara eklenir. [9f] etkin rapor ayarlarını kullanır. manifest.json sembol, periyot, parametreler, seri adları ve grafik ayarlarını içerir. data.bin fiyat barlarını, göstergeleri, özel serileri ve TraderLists temel kayıtlarını içerir. executions.json gerçekleşme durumlarını saklar. LoadBinary bu kayıtlardan aynı listeleri oluşturur. Zirve ve düşüş serileri tekrar hesaplanır.
- results.json işlem ayarlarını, açık pozisyonu, istatistikleri, metrikleri, dönemsel performansları ve sinyal sayılarını içerir. Performances.Rows içindeki Trade, kapalı ve varsa açık işlemlerin ayrıntılarını taşır. Sonuçlara SavedRun.Results üzerinden erişilir. Menüden açılan STB grafiği ilk koşumun grafik ayarlarıyla salt okunur açılır. Etkinlik ve tarayıcı başlatma güncel grafik ayarlarından gelir.
- `Bundle.npz` ve `Bundle.view.json` grafik verisi ve panel tanımıdır. SingleTrader, `GetPlotIndicators()` serilerini `RegisterReportIndicator` ile rapora bağlar. Grafik penceresinin açık olması gerekmez. `SingleTraderBundle.reports.json` yalnızca bu koşumda yazılan TXT/CSV dosyalarını seçilen adlarıyla indeksler. NPZ kapalıysa indeksteki Bundle alanı boş olur. Varsayılan profilde toplam 21 dosya yazılır.

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içinde ReportConfig.File ve Id ile [ReportConfig.json](../../codes/inputs/configs/appConfig/ReportConfig.json) içindeki Reports profili seçilir. Profilin Enabled değeri false ise hiçbir dosya yazılmaz. SingleTrader altında her dosya için Enabled ve FileName vardır. Etkin olmayan veya profilde yer almayan raporlar yazılmaz. Tüm dosyalar kapalıysa arka plan yazma görevi başlatılmaz. Raporlar kapalı olsa bile koşum başındaki temizlik yapılır.

CSV ve TXT ayrı seçilir. Örneğin yalnızca tam bar listesinin TXT sürümünü kapatmak için SingleTrader.ListsTxt.Enabled değeri false yapılır. FileName alt dizin içeremez, biçim uzantısı korunur ve etkin adlar birbirinden farklı olmalıdır. Başlangıçta Active Files satırı etkin dosya sayısını gösterir. MultipleTrader.ListsCsv ve MultipleTrader.ListsTxt [ortak bar raporlarını](MultipleTrader.md#ortak-bar-raporu-ve-grafik-menüsü) yönetir. [Grup hesapları](MultipleTrader.md#uygulanan-hesap-raporları) kendi ReportConfig seçimlerindeki SingleTrader biçimlerini kullanır.

## Beş SingleTrader denemesi

AppSettings.SingleTraderCount şu an 5. Alan verilmezse 1 kullanılır. Menüde 2 veya 5 seçildiğinde eksik SingleTrader nesneleri oluşturulur. Aynı seçim tekrarlanırsa mevcut nesneler yeniden kullanılır. Yöneticiye kayıtlı diğer trader'lar da koşuma katılır.

AlgoTrader.ConfigureCore döngüde Trader.GetNextId() ile ortak sayaçtan kimlik alır, CreateSingleTrader(id) çağrısına geçirir ve oluşturulan kimliği loglar. Pozitif bir kimlik elle de verilebilir. Sayaç daha büyük bir kimlik verildiğinde ilerler. Aynı yönetici içinde kayıtlı kimlik tekrar kullanılamaz. SingleTrader.Reset CurrentBarIndex değerini -1 yapar, CurrentBar ve ProcessedBarCount değerlerini sıfırlar. Run(i, isFirstBar, isLastBar) paylaşılan listeden yalnızca i numaralı barı CurrentBar alanına alır, CurrentBarIndex ve ProcessedBarCount değerlerini günceller. İlk ve son barın zamanı ve kapanışı loglanır. Son işlenen bar bir sonraki Reset çağrısına kadar incelenebilir. Terminate işlenen ve beklenen bar sayılarını app.log dosyasına yazar. Sembol ve periyot CSV üst bilgisindeki biçimiyle görünür. Signals satırı sinyal sayılarını gösterir.

### Gösterge entegrasyonunda dikkat

### Merkezi gösterge yönetimi

`AlgoTrader.ConfigureSingleTraders(count)` önce aktif serinin `IndicatorManager` nesnesini alır. Ardından aynı derlenmiş koddan bağımsız strateji örneklerini oluşturur. Eksik SingleTrader nesnelerini oluşturup veri, işlem parametreleri, gösterge yöneticisi ve stratejiyi setter'larla bağlar. Yeniden koşumda kayıtlı trader kimlikleri korunur.

- Anahtar, `GetData` tarafından çözülen LoadedStockData örneğidir. Kısa ve tam sembol adlarıyla 5 ve 05 aynı seriye gider. Başka sembol veya periyot ilk istendiğinde ayrı yönetici oluşturulur.
- `StrategyBase` üzerinden aktif seride `Indicators.MA.EMA(Closes, 20)` kullanılır. Başka seri için `var other = GetIndicators("THYAO", "05");` ardından `other.MA.EMA(other.Closes, 20)` çağrılır. Bu erişim bar tarihlerini eşleştirmez. Farklı periyotta yalnızca karar anında kapanmış barlar kullanılmalıdır.
- MarketDataProvider, merkezi yöneticide salt okunur bar koleksiyonunu kullanır. Opens, Highs, Lows ve Closes ilk erişimde ayrı ayrı hazırlanır. Ortak fiyat ve EMA dizilerini değiştirme. Yazmak gerekiyorsa kopya al. Önbellek anahtarı kaynak dizinin kimliğini, yöntemi ve periyodu içerir. Yönetici kilidi eşzamanlı hesaplamaları korur. Tüm gösterge yöntemlerinin sonuçları otomatik önbelleğe alınmaz.
- Reset ve Init sırasında veri ve gösterge bağlantıları korunur. Terminate aşamasında trader bağlantıları bırakılır. Yöneticileri AlgoTrader kapatır. Sadece aktif seçimi bırakmak kayıtlı seriyi silmez. Aynı seri yenilenince, silinince veya AlgoTrader kapatılınca ilgili önbellek bırakılır. Strateji paylaşılan yöneticiye SetData, Reset veya Dispose çağırmaz.

## Sorumluluklar

- Önce tek trader, daha sonra birden fazla bağımsız trader aynı anda yönetilebilecek. Başlatma, durdurma ve kaynak bırakma işlemlerini yönetici koordine edecek.
- Trader ortak temel sınıf olacak. SingleTrader kendi stratejisini ve işlem durumunu yönetecek.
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


### Koşum sonrası inceleme

[Report Viewer](README.md#bağımsız-report-viewer) STB v2 içindeki hazır istatistik, metrik, dönem ve işlem kayıtlarını kullanır. Motor yaşam döngüsünü başlatmaz. Mevcut TXT ve CSV üretimi korunur.

Grafikteki Report Viewer düğmesi /viewer üzerinden görünür analize bağlı STB kaydını ister. Sunucu tarayıcıdan dosya yolu almaz. Düğme raporları yeniden üretmez. Bar listelerinin ortak yazım döngüsü yaklaşık on saniyede bir bar sayısı, yüzde ve geçen süreyi bildirir. Dosyalar kapatıldıktan sonra %100 mesajı verilir.

## Grafik için bağımsız göstergeler

IndicatorRegistry, IndicatorManager içindeki MA, Trend, Momentum, Volatility, VolumeInd, PriceAction, SupportResistance ve Utils gruplarından gösterge tanımlarını çıkarır. Toplu hesaplama ve fiyat kaynağı çözümü katalog girdisi değildir. Seçilen parametre ve çıktı adları kayıtla doğrulanır. Her istek mevcut barlara salt okunur bağlanan ayrı bir IndicatorManager kullanır. Strateji parametreleri ve sonuçları korunur. Katalog kimliği hesaplama yöntemini belirtir. Her Ekle işlemi grafik oturumunda benzersiz bir örnek kimliği üretir. Aynı parametreler ve çıktılar için bar dizileri paylaşılır. Örneklerin hedef paneli, rengi, görünürlüğü ve parametreleri bağımsızdır. Kopyala aynı örneğe yeni bir görünüm ekler. Uygula yalnızca seçilen örneği ve onun görünümlerini günceller. Sinyal dizileri 0 ve 1, yön dizileri kendi sayısal değerleriyle çizilir.

## Koşumu kontrollü durdurma

Konsolda seçim yapıldıktan sonra her işlem için ayrı bir `RunStop` oluşturulur. Aynı isteği CSX ve arka plan işleri de görür. Ctrl+C isteği doğrudan iletir. Etkileşimli konsolda Esc kontrolü işlem geçişlerinde ve döngülerde yapılır. Klavye en sık 40 ms aralıkla okunur. Grafik açıkken tuşları yalnızca grafik döngüsü okur. Konsolda Enter grafiği kapatıp yazımı sürdürür. Esc ve Ctrl+C grafiği de kapatıp durdurma ister. Ana menünün geri sayımı değişmez.

- CSV okumasında geçerli blok biter ve eksik seri bırakılır. Bar döngüsünde 256 barlık grup biter. Başlatılan trader için `Terminate()` çalışır. Yarım strateji için grafik ve rapor oluşturulmaz.
- Rapor işçisi yeni periyoda veya sıradaki işe geçmez. CSV/TXT, NPZ ve STB içindeki uzun bar döngüleri 256 kayıtlık gruplarda kontrol edilir. Dosya grubu kapanınca tamamlanan raporlar asıl adlarına taşınır. Yarım grup benzersiz `.partial` uzantısıyla kalır. Mevcut log temizliği bir sonraki koşumda bu dosyaları da silebilir. Yarım STB geçici dosyası temizlenir.
- Devam eden tek bir strateji çağrısı, JSON serileştirmesi, arşiv okuması veya dosya kopyalaması bitmeden kesilmeyebilir. Menüye dönmeden önce açık işler kapatılır.

### Liste yazım süreleri

[ReportLine](../../codes/src/AlgoTrade.Core/Trading/Reports/ReportLine.cs) CSV ve TXT satırlarını tekrar kullanılan bir karakter dizisinde hazırlar. Uzun değerler kırpılmaz. SingleTrader ek sütunlarında değer değişene kadar biçimlendirilmiş sayı korunur. MultipleTrader ortak raporunda CSV hücreleri TXT için de kullanılır. Genişlik taramasında değişken uzunluklu alanlar ölçülür.

VIP-X030-T 01 verisiyle ayrı Release test kopyasında ölçülen yazım süreleri aşağıdadır. Süreler yalnızca rapor yazımını kapsar. Strateji çalıştırma ve grup STB/MTB üretimi ölçüme dahil değildir.

| Kapsam | Önce | Sonra | Azalma |
|---|---:|---:|---:|
| 2.040.966 bar, yalnız SingleTraderLists.txt | 30.747 ms | 21.259 ms | %30,9 |
| 30.000 bar, ana hesabın SingleTrader raporları | 539 ms | 393 ms | %27,1 |
| 30.000 bar, MultipleTraderLists CSV ve TXT | 124 ms | 93 ms | %25,0 |

Tam veri için sürüm başına bir ölçüm yapıldı. TXT boyutu iki sürümde de 6.629.067.472 bayttı. 30.000 bar için bir ısınma sonrası üç ölçümün ortancası alındı. İki sürümde ana, minimal ve ortak liste dosyalarının CSV içerikleri ve TXT dosyalarının ilk iki satırından sonraki içerikleri SHA-256 ile eşleşti. Sonuçlar disk ve işlemci yüküne bağlıdır.

## WebChart panel kısayolu ve Replay görünümü

Panels düğmesinin sağındaki Ekrana Sığdır kutusu menüdeki aynı kutunun tıklama işlemini çağırır. İki kutu aynı durumu gösterir. Başlangıç değeri PanelLayout.VerticalScrollEnabled üzerinden belirlenir.

[Replay oynatma listeleri](ReplayPlaylist.md) için pozisyon verisi seçilen hesaptan, standart paneller ve rapor ilk hesaptan gelir. Replay panelleri hesapları birlikte gösterir. Normal grafik düzenleri ile Replay düzeni ayrı saklanır.

## Walk-Forward Optimization

[Walk-Forward](WalkForward.md) için [19] etkin SingleTrader optimizasyon planını zaman sıralı eğitim ve sınama dilimlerine uygular. [19b] teyitli tekli, [19c] teyitli çoklu hesapları tarar. Üç akış da paralel çalışmayı ve kesintiden devamı destekler. [19a] tamamlanan kayıtları açar. Strateji karşılaştırması, işlem sırası, korelasyon ve maliyet analizleri [Strategy Comparison Viewer](StrategyComparison.md) belgesindedir.
