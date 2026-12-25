# CSV'den işlem sonucuna

[Ana harita](README.md) · [Altyapı](Altyapi.md) · [Motor](Motor.md) · [Durum nesneleri](Durum.md) · [Diğer senaryolar](Senaryolar.md)

## 1. Veriyi bir kez oku

[Program.readStockData](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L740) dosya yolunu kontrol eder. Okuyucuyu oluşturur, `OnReadMetaData`, `OnReadData` ve `OnProgress` olaylarını **StockDataReader üzerinde** bağlar. Önce eski içeriği temizler ve üst bilgiyi okur. Hazır olma kontrolünden sonra modu ve tarihleri çözüp `ReadDataFast` çağırır. Konsolun `GetData` ile aldığı barlar sonraki menü işlemlerinde kullanılabilir.

[ReadDataFast, satır 119](../../../../AlgoTrade/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L119) şu sırayı izler.

1. Dosya yoksa `FileNotFoundException` oluşur. Satırlar `File.ReadLines` ve PLINQ ile işlenir. Boş satırlar, # ile başlayan üst bilgi ve Id başlıkları atlanır.
2. Noktalı virgülle ayrılan alanlar kırpılır. Boş alanlar kaldırıldığı için ortadaki eksik değer sonraki alanların indeksini kaydırabilir. Sekizden az alanlı satırlar ve yakalanan `FormatException` olayları kayıt üretmez. Ayrıştırmada `tr-TR` kullanılır.
3. Geçerli barlar `ConcurrentBag<StockData>` içine eklenir. Sayaç `Interlocked.Increment` ile ilerler. Her 1.000 kayıtta `OnProgress(reader, count, false)` çağrılır. Paralel çağrılar aynı iş parçacığında veya kesin sırada gelmeyebilir.
4. Kayıtlar listeye alınır, **Id** alanına göre sıralanır. Tarih filtresi sırasında da bu sıra korunur. [ApplyFilter](../../../../AlgoTrade/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L165) bundan sonra uygulanır.
5. Sonuç `_data` alanına atanır. Önce `OnProgress(reader, filtered.Count, true)`, sonra `OnReadData(reader, filtered, elapsedMs)` çağrılır. Aynı liste geri döndürülür.

Örneğin 100.000 geçerli satırda `LastN = 1000` seçilirse son ara bildirim 100.000 olabilir. Bitiş bildirimi 1.000 gösterir. Ara sayaç okunan satırları, son sayaç filtrenin döndürdüğü barları sayar.

| Mod | Kesin davranış |
|---|---|
| All | Sıralanmış listenin kendisi |
| FirstN / LastN | İlk / son N1 kayıt, yeni liste |
| IndexRange | N1 sıfır tabanlıdır. N2 dahildir ve son indekse kırpılır. Geçersiz başlangıç veya ters aralık boş liste verir. |
| AfterDateTime | Tarih ≥ Dt1 |
| BeforeDateTime | Tarih ≤ **Dt1**. Ref okuyucunun 172. satırında Dt2 kullanılmıyor. |
| DateTimeRange | Dt1 ≤ tarih ≤ Dt2 |

Gereken tarih eksikse ilgili tarih kolu tüm listeyi verir. `LastN` dosyanın yalnızca son kısmını diskten okuma optimizasyonu sağlamaz. Geçici koleksiyonlar ve sıralanmış liste filtrelemeden önce oluşur.

## 2. Hangi nesne ne tutar?

| İşlem | Bellek ilişkisi | Sonuç |
|---|---|---|
| `MarketDataProvider.GetData` (147) | `_data` referansını döndürür | Başka değişkene atamak barları çoğaltmaz. |
| `AlgoTrader.SetData` (605) ve `SingleTrader.SetData` (59) | Verilen listeyi saklar | Bir tüketicinin liste üzerinde yaptığı değişiklik diğerinden görünebilir. |
| [IndicatorManager kurucusu](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.cs#L101) | `new List<StockData>(data)` | `StockData` değer tipidir. Yeni listenin dizisinde barların değerleri de kopyalanır. |
| `IndicatorManager.SetData` (142) | Boş veriyi reddeder, `_data = data` yapar | Aynı sınıfın kurucusundan farklı sahiplik. `Reset` ve `Dispose` içindeki temizleme, bu yoldan verilen ortak listeyi de etkileyebilir. |
| `IndicatorManager._cache` | Anahtara bağlı sayısal diziler | Barların yanında gösterge sonuçları da yer tutar. |
| `Lists`, sorgu satırları, grafik | Bar bazlı diziler, satır sözlükleri ve sayısal grafik kopyaları | CSV'nin tek kez okunması, çalışma boyunca tek bir veri dizisi olduğu anlamına gelmez. |

**Aynı veriyle iki işlem örneği** — Menüde önce 1, sonra 2, sonra 4 seçildiğinde okuyucudaki veri tekli çalışmaya ve optimizasyona verilebilir. 5 ve 7 seçenekleri yeniden okumayı içerir. Kaynağın ömrünü değerlendirirken okuyucuya, işlem nesnesine, gösterge yöneticisine, event abonelerine ve bekleyen çıktı işlerine ayrı ayrı bak. `Clear()` listenin elemanlarını kaldırır. Listenin ayırdığı kapasite aynı kalabilir. Bellek sızıntısı hakkında kesin karar için ardışık çalışmalarda canlı nesneler ölçülmelidir.

## 3. Konsol çalışmayı motora devreder

[Program.cs, 891–919](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L891) okuyucuyu kontrol eder, `AlgoTrader` oluşturur, logger ve timer kaydeder. `SetData(stockDataReader.GetData())` ile eldeki veriyi bağlar. `ApplySingleTrader` yapılandırmayı uygular. Kullanıcının `selectedRunMode` seçimi bundan sonra `SingleTraderRunMode` alanına yazılır. `Initialize` ve `RunSingleTraderWithProgressAsync` sırasıyla çağrılır.

[AlgoTrader.cs, 1254 ve devamı](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L1254) içinde takip sırası aşağıdadır.

| Satır | İş |
|---|---|
| 1254–1288 | Veri önkoşulu kontrol edilir. Önceki çalışmanın nesneleri bırakılır ve yeni gösterge yöneticisi kurulur. |
| 1304–1341 | Moda göre registry üzerinden strateji ve sorgu oluşturulur. SingleTrader hazırlanır. |
| 1347–1409 | Callback'ler bağlanır. Reset uygulanır. Parametreler, sinyaller, strateji ve sorgu atanır. Init çağrılır. |
| 1422–1444 | Task.Run içindeki döngü iptal ve durdurma isteklerini kontrol eder. Her uygun indekste Run(i) çağrılır ve ilerleme bildirilir. |
| 1462–1471 | Tarama özeti ve sonlandırma adımları bulunur. Sonuç dosyası işleri ayrıca WriteTraderDataToFilesAsync üzerinden takip edilebilir. |

refProje’de AlgoTrader.cs 1428–1438 satırlarında iptal belirteci ve IsStopRequested bar döngüsünde denetlenir. AlgoTrade.Console/Program.cs içinde executeScriptWithCancellation Esc tuşunu 100 ms aralıklarla kontrol eder ve scriptCts.Cancel çağırır. AlgoTradeWithGPT’de [kontrollü durdurma](../Trader.md#koşumu-kontrollü-durdurma) menü ve hazır CSX döngüleriyle rapor işçilerine aynı isteği iletir.

## 4. SingleTrader içinde tek bir bar

[Run, satır 476](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L476) başlatma durumunu ve bar sınırını kontrol eder. `OnRun(this, 0)` çağrısından sonra moda göre ilerler.

| Mod | İşlem | Sorgu |
|---|---|---|
| TradeOnly | Ön hazırlık → strateji → filtreler → emir → bakiye | Yok |
| TradeAndQuery | Aynı işlem sırası | Emir sonrasında ExecuteQuery |
| QueryOnly | Emir yolu atlanır | ExecuteQuery |

İlk barda işlem modlarında ön hazırlık yapılır. `i < 1` kontrolü işlem veya sorgu çalışmadan döner. Bu erken dönüşte alttaki `OnRun(this, 1)` ve ilerleme bildirimi de atlanır.

1. `ExecutePreOrderMethods` (1840) iterasyon durumunu ve komutları hazırlar, açık pozisyonun durumunu günceller.
2. `ExecuteStrategy` (729) stratejinin `OnStep(i)` sonucunu alır. `MapStrategyCommands` (770) bu öneriyi motorun komut alanlarına çevirir.
3. `ApplyTimingFilters` (2275) ve `ApplyEquityCurveFilter` (2300) koşulları hesaplar. `ResolveFilterDecisions` (2427) kapatma, gün sonu, işlem zamanı, başlangıç barı ve getiri eğrisi kurallarını değerlendirir. Zaman engeli veya erken bar işlemi bastırabilir. Getiri eğrisi engeli Al ve Sat komutlarını kaldırır.
4. `ExecutePostOrderMethods` (1887) içinde `OnBeforeOrder` → `ExecuteOrders` → `OnAfterOrder` sırası izlenir. `SinyalList` yönü A için 1, S için −1, F için 0 olarak taşır. Sayaçlar ve bakiye güncellenir.
5. Sorgu etkinse `ExecuteQuery` (739) sonuç değerlerini kolon adlarıyla eşleştirir. BarIndex ve DateTime bağlamını ekler. Normal çıkışta `OnRun(this, 1)` ve yüzde dilimine göre ilerleme olayı gelir.

**Buy geldiği halde işlem yoksa** aynı barın `OnStep` sonucunu, `MapStrategyCommands` sonrasını, `ResolveFilterDecisions` sonrasını ve `ExecuteOrders` çıkışını karşılaştır. Bu dört nokta önerinin, filtrenin veya pozisyon kurallarının hangisinde değiştiğini gösterir.

Referanstaki [AlgoTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs) önce IndicatorManager, ardından strateji, QueryIsEnabled açıksa sorgu ve son olarak SingleTrader oluşturur. Gösterge yöneticisi oluşturuculara iletilir. AlgoTradeWithGPT ise yöneticiye veri serisi bazında sahip olur ve SingleTrader bağlantılarını setter'larla kurar. Sorgu adımı eklenmemiştir.

## 5. Durum ve kapanış

Referansta [SingleTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) kayıt çağrılarını yönetir. [StatisticsExporter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Utils/StatisticsExporter.cs) TXT ve CSV raporlarını, [TradeDataBundleConverter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs) NPZ ve görünüm JSON dosyasını üretir. İncelenen `outputs/logs` dizininde 10 metin/tablo raporu ve iki grafik dosyası vardı. Minimal Statistics ve Lists için dört düz TXT/CSV çağrısı kaynakta yorum satırındaydı.

AlgoTradeWithGPT bu dört raporu da üretir. Metrikler, kapalı işlem geçmişi ve ek bar sütunları [ana projenin genişletmeleridir](../Trader.md#singletrader-raporları). Referansın kayıt ayarları ana projede okunmaz.

Referansta DearImGuiBundleDataPlotter gerçek paketi aldıktan sonra raporlar arka planda yazılır. [BundleReportPackager](../../../../AlgoTrade/src/AlgoTrade.Core/Python/BundleReportPackager.cs) dosyaları kopyalayabilir veya yerinde indeksleyebilir. Ana proje LightweightCharts sunucusu hazır olduğunda yazımı başlatır ve raporları yerinde indeksler.

`CreateModules` (610) başlangıç parametrelerini, `Signals`, `Status`, `Flags`, `Lists`, `TimeUtils`, `KarZarar`, `KarAlZararKes` ve `Statistics` nesnelerini kurar. ResetModules (653), InitModules (676) ve DeleteModules (699) ayrı aşamalardır. Kaynakta yorum içinde kalan eski modüller yürütülmez.

[Finalize](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L556) burada motorun açıkça çağırdığı sonuç üretme metodudur. OnFinal başlangıcı ve sonu arasında işlem modlarında istatistikler, optimizasyon dışındaki ilgili kollarda performanslar, sorgu tarafında sorgu özeti hesaplanır. [Statistics.Hesapla](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L1060) sonrasında düşüş (1286), kâr faktörü (1332), tam ve daraltılmış sonuç eşlemeleri (1371 ve 1789) izlenebilir. `Dispose` (2745) modüllerin bırakılması içindir.

`LogManager.GetInstance` ortak örneğe, `GetNewInstance` ayrı yöneticiye erişim verir. `TimeManager` adlandırılmış ölçümler için StartTimer, StopTimer, RestartTimer ve GetElapsedTime sağlar. Okuyucunun geçen süresi, işlem döngüsü ve arka plan dosya yazımı farklı zaman aralıklarıdır.
