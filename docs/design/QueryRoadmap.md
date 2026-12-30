# Query geliştirme yol haritası

30.12.2026 · [İlk uygulama ve deneme adımları](Query.md) eklendi. Aşağıdaki tablo hedef kapsamdır. Kabul ölçütleri doğrulanmadan ilgili satır kapatılmaz.

## “Query’ye başlayalım” dendiğinde

1. [Oturum notu](../SESSION.md), Git durumu, [mimari](README.md), [motor kararları](Trader.md), [MultipleTrader](MultipleTrader.md) ve [Strategy Scanner](StrategyScanner.md) ile bu belgeyi oku. Bu konuşmanın devamında “başlayalım” aynı anlama gelir. Kullanıcının son ayarlarını koru.
2. [refProje haritası](refProje/README.md), [sorgu sınıfları](refProje/Stratejiler.md), [taramalar](refProje/Taramalar.md) ve [betik eşlemesi](refProje/NumaraliScriptler.md) üzerinden değişen noktaları kontrol et. Menü numaralarını, sınıf listesini ve profil sürümlerini tekrar karşılaştır.
3. İlk açık Q adımından **uygulamaya geç**. Her aşamada gerçek dosyaları ve kabul ölçütlerini güncelle. Kod, derleme, otomatik test ve kullanıcı denemesi durumlarını ayrı yaz. Başka bir oturumda bu belgeden devam edilebilsin.
4. Projenin AGENTS.md kuralları geçerli. Kullanıcı açıkça koşum veya test istemedikçe yalnız derle. Test izni varsa ayrı kopyada AppConfig üzerinden Automatic ve grafik kapalı çalıştır. Etkileşimli kontrolleri ayrıca kaydet. CRLF ve BOM doğrula. Commit kullanıcıya ait.

## Kapsam ve dayanak

- **refProje** içinde SingleTrader, SetQuery ile sorgu alır. TraderRunMode seçenekleri TradeOnly, TradeAndQuery ve QueryOnly. 01–02 betiklerinde sorgu desteği, 02 içinde çocuk başına sorgu ataması var. QueryRegistry, BaseQuery, IQuery ve SimpleQuery mevcut. 14–19 taramaları kendi menüsünde 16–21. Bu bilgi teyitli sorgu veya sorgu optimizasyonunun orada bulunduğu anlamına gelmez.
- **Plan öncesi durum** 01–09 koşum betikleri, 34 strateji CSX’i, iki bileşke betiği, teyit ve [14] Strategy Scanner var. Query henüz yok. [11] ve [12] analiz grupları gizli kalacak.
- **Hedef** mevcut SingleTrader ve MultipleTrader bar döngülerinde sorgu çalıştırmak. Kullanıcı yalnız sorgu, yalnız strateji veya ikisini birlikte seçebilsin. Sorgular sonuç ve açıklayıcı sütun üretir. Emir, pozisyon, teyit veya bileşke kararını değiştiremez. Sorguyu işlem filtresi yapma ayrı bir gelecek kararıdır.
- Kullanıcının istediği kapsam tüm strateji karşılıkları, menü, CSX, Scanner ve Viewer. Aşağıdaki sayı dağılımı, sorgu birleştirme kuralları ve OPT ölçütleri önerilen başlangıç tercihleri. Genel MultipleTraderOptimizer, Pine, Python ve AI bu işin dışında.

## Sınıflar ve sorumluluklar

Yollar codes/src/AlgoTrade.Core altındadır. Yeni sorgu sınıflarını Trading/Queries altında topla. İkinci bir QueryTrader ve ikinci bir bar döngüsü oluşturma.

| Mevcut yapı | Planlanan karşılık | Görev |
|---|---|---|
| Trading/Strategies/IStrategy.cs | IQuery, QueryBase | Reset, Init, Run, Terminate ve parametre doğrulama. OnStep tek bar için QueryResult döndürür. |
| StrategyBase.Context | QueryContext | Salt okunur bar, indeks, zaman, ilk/son bar ve hazır gösterge erişimi. Birlikte modunda aynı hesabın o bardaki sinyali ve işlem sonucu ayrıca okunabilir. |
| StrategyBase.Signals ve Exits | QueryResult, QueryColumn, QuerySchema | Hazır olma, eşleşme, isteğe bağlı yön, neden ve tipli alanlar. Pozisyon yönetimi sorguya taşınmaz. |
| StrategyBase.Parameters | QueryBase.Parameters | GetParameters ve IsValidParameterCombination, varsayılanlar, aralıklar ve sürüm kontrolü. |
| StrategyManager | QueryManager | CSX kaynağını ve parametreleri doğrula, derlenmiş fabrikayı önbelleğe al. Her hesap ve çalışan ayrı örnek alsın. |
| StrategyConfig ve AppConfigLoader | QueryConfig, AppConfigLoader.Queries | Id, sürüm, dosya, parametre, etkinlik ve takma adı çöz. Aynı sınıf farklı ayarlarla birden fazla kez seçilebilir. |
| Trader, SingleTrader, AlgoTrader | SetQuery, SetQueries, QueryRunner, QuerySummary | Tek sorgu ve sıralı liste bağlama, yaşam döngüsü ve sonuç toplama. Son sonuç ile son eşleşmeyi ayrı tut. |
| MultipleTrader ve Consensus | QueryGroup, IQueryConsensus | Çocuk sonuçlarını aynı bar içinde birleştir. TradeSignals üretme. |
| ConfirmationStrategy, ConfirmedTrader, ConfirmedMultipleTrader | ConfirmationQuery, ConfirmedQueryRunner | Bekleyen aday ve teyit olaylarını ortak kuralla izle. Gerçekleşmiş işlem ile koşul eşleşmesini ayır. |
| ScanPlan, ScanMarkets, ScanExecution, StrategyScanner | QueryScanPlan, QueryScanExecution, QueryScanner | Keşif, seri okuma, çalışan sınırı, iptal ve sıralı yayını paylaş. Sorgu özeti ayrı olsun. |
| ScannerStore, ScanActivity, ScannerConsole | QueryScannerStore, QueryActivity ve ortak konsol çizimi | Ayrı dizin ve durum, aynı ilerleme ve renk altyapısı. |
| StrategyScannerViewer, Report Viewer, Optimization Viewer | QueryScannerViewer, QueryReportViewer, QueryOptimizationViewer | Ortak tablo, filtre ve arşiv yardımcılarını kullan. Veri modellerini ayrı tut. |

### Bar sırası ve geriye uyumluluk

AppSettings.RunMode mevcut Interactive / Automatic anlamını korur. Yeni **ExecutionMode** hesap düzeyindedir. Önceki profillerde alan yoksa StrategyOnly uygulanır. Yeni Query menüleri kendi koşumlarında QueryOnly seçer. Dosyaya geri yazmaz.

| Mod | Aynı bar içinde sıra | Beklenen çıktı |
|---|---|---|
| StrategyOnly | Mevcut akış aynen çalışır. Query dosyası yüklenmez. | Önceki işlem, performans ve rapor sonuçları |
| QueryOnly | Bar bağlamını kur, sorguları çalıştır, özeti güncelle. Strateji, emir, komisyon ve pozisyon hesaplama aşamalarını atla. | Eşleşmeler ve sütunlar. PnL alanı yok. |
| StrategyAndQuery | Normal strateji ve işlem kuralları tamamlandıktan sonra aynı barın anlık görüntüsünü sorguya ver. | İşlem raporu ve aynı RunId ile ayrı sorgu raporu |

- Reset ve tek başına Init tüm geçici sayaçları, son satırı, bekleyen teyidi ve grup durumunu temizler. SetData, SetTradeParams, SetStrategy, SetQuery ile atanan girdiler ve kimlik korunur. Terminate ve iptalde yazıcılar kapanır. Eksik zorunlu girdi koşumdan önce anlaşılır hata verir.
- MultipleTrader önce çocukları işler. Yalnız sorgu yapan çocuk işlem oylamasına katılmaz. İşlem yapan çocuk yoksa Main hesabında emir çalışmaz. Ana hesap sorgusu bileşke işleminden sonra çalışır. Çocuk ve Main sonuçları hesap kimliğiyle ayrılır.
- Independent her sorguyu ayrı gösterir. Consensus yalnız grup sonucunu, Both bireysel ve grup sonuçlarını verir. Varsayılan Independent. Grup kuralları Any, All ve Majority. Örneğin üç hazır sorguda iki eşleşme Majority için yeterlidir. Tüm üyeler hazır olmadan grup hazır sayılmaz. Karşıt yönler varsa yön Mixed olarak kaydedilir. Net ve Majority işlem bileşkeleriyle karıştırılmaz.
- Hazır olmayan ısınma barı, hazır ama eşleşmeyen bar, yönsüz eşleşme ve hata farklı durumlardır. Gelecek bar okunmaz. Durum koşulu her uygun barda, kesişim yalnız geçişte eşleşir. Son bar eşleşmesi geçmişteki son eşleşmeyle karıştırılmaz.

## Strateji → sorgu kataloğu

Her satırın sınıf adı aynı zamanda .csx dosya adıdır. Kaynak inputs/scripts/strategies, hedef inputs/scripts/queries. simpleStrategies → simpleQueries, customStrategies → customQueries. P1 kodlandı, kalan 31 satır bekliyor.

| Paket | Strateji | Sorgu |
|---|---|---|
| P1 | SimpleMostStrategy | SimpleMostQuery |
| P1 | SimpleStrategy | SimpleQuery |
| P1 | SuperTrendStrategy | SuperTrendQuery |
| P2 | SimpleADXStrategy | SimpleADXQuery |
| P2 | SimpleATRStrategy | SimpleATRQuery |
| P2 | SimpleAlphaTrendStrategy | SimpleAlphaTrendQuery |
| P2 | SimpleBollingerStrategy | SimpleBollingerQuery |
| P2 | SimpleCMFStrategy | SimpleCMFQuery |
| P2 | SimpleDIStrategy | SimpleDIQuery |
| P2 | SimpleHHVLLVStrategy | SimpleHHVLLVQuery |
| P2 | SimpleHYLYStrategy | SimpleHYLYQuery |
| P2 | SimpleIchimokuStrategy | SimpleIchimokuQuery |
| P2 | SimpleKairiStrategy | SimpleKairiQuery |
| P2 | SimpleMACDStrategy | SimpleMACDQuery |
| P2 | SimpleMAStrategy | SimpleMAQuery |
| P2 | SimpleMFIStrategy | SimpleMFIQuery |
| P2 | SimpleMavilimWStrategy | SimpleMavilimWQuery |
| P2 | SimpleMomentumStrategy | SimpleMomentumQuery |
| P2 | SimpleOTTStrategy | SimpleOTTQuery |
| P2 | SimplePMaxStrategy | SimplePMaxQuery |
| P2 | SimpleParabolicSARStrategy | SimpleParabolicSARQuery |
| P2 | SimpleRSIStrategy | SimpleRSIQuery |
| P2 | SimpleStochasticStrategy | SimpleStochasticQuery |
| P2 | SimpleSuperTrendStrategy | SimpleSuperTrendQuery |
| P2 | SimpleTillsonT3Strategy | SimpleTillsonT3Query |
| P2 | SimpleWaveTrendStrategy | SimpleWaveTrendQuery |
| P3 | SimpleComboStrategy | SimpleComboQuery |
| P3 | SimpleComboStrategyRule001 | SimpleComboQueryRule001 |
| P3 | SimpleComboStrategyRule002 | SimpleComboQueryRule002 |
| P3 | SimpleComboStrategyRule003 | SimpleComboQueryRule003 |
| P4 | Strategy001_BarAcilisi | Query001_BarAcilisi |
| P4 | Strategy002_MaDamar | Query002_MaDamar |
| P4 | Strategy003_SaatReferansi | Query003_SaatReferansi |
| P4 | Strategy004_MAStrategy | Query004_MAQuery |

**Taşıma kuralı.** Önce SimpleQuery, SuperTrendQuery ve SimpleMostQuery ile uçtan uca yolu kur. Her stratejinin gerçek OnStep koşulunu, seçim indeksini, parametre sürümlerini, ısınmayı ve filtrelerini kaydet. Ortak hesapları yan etkisiz yardımcıya çıkar. Strateji ve sorgu aynı hesaplamayı kullansın. Her sorgu kendi başına yüklenebilsin. Stratejiye emir verdirmek için sahte hesap çalıştırma.

- Her sorguda en az zaman, kapanış, eşleşme, yön, neden ve kararı açıklayan gösterge değerleri olsun. Örneğin SimpleQuery için iki ortalama, SuperTrendQuery için trend ve çizgi, SimpleMostQuery için ortalama ve MOST değeri. Alanları kaynak davranışıyla doğrula.
- Karşılaştırma noktası ham koşuldur. Pozisyon, maliyet, TP/SL veya gerçekleşmiş emir gerektiren kurallarda bağımlılığı katalogda açıkça işaretle. QueryOnly içinde işlem verisi uydurma. Koşul ve gerçekleşme için ayrı sütun kullan, işlem gerektiren profili yalnız birlikte modunda kabul et.
- CSX sırası Identity → Fields → Lifecycle → Filters → Query Logic → Parameters → Indicators & Plots. Lifecycle içinde OnReset, OnInit, OnStep, OnTerminate. Ortak filtreler QueryBase içinde. Her sınıfa profil ve örnek beklenen eşleşme ekle.
- ConfirmationStrategy için ayrıca yerleşik ConfirmationQuery planlanır. EmptyStrategy iç kullanım ayrıntısıdır. Boş sorgu çalıştırarak sahte satır üretme. MajorityConsensus ve NetConsensus betiklerinin yönlü sorgu karşılıkları QueryMajorityConsensus.csx ve QueryNetConsensus.csx olarak queries/consensus altında hazırlanır. Net için yönsüzler çekimser, net sıfırda yönlü eşleşme yok.

## Menü ve CSX yerleşimi

[MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs) içinde [14c] ile [0] arasına aşağıdaki gruplar sırayla eklenir. Her grup arasında boş satır olur. Menü görünümü ile Program yönlendirmesi aynı aşamada eklenir. Hazır olmayan seçenek gösterilmez. [8] içinden aynı hizmetleri çağıran betikler açılır.

| Yeni grup | Yeni girişler | Strateji karşılığı | inputs/scripts/runs altında yeni betik |
|---|---|---|---|
| Query | [15] Single Query · [15a] Read Data + Single Query | [2] / [5], 01 | 11_RunSingleQueryWithProgressAsync.csx |
| Query | [16] Multiple Query · [16a] Read Data + Multiple Query | [3] / [6], 02 | 12_RunMultipleQueryWithProgressAsync.csx |
| Query Scanner | [17] Auto · [17a] New · [17b] Continue · [17c] Query Scanner Viewer | [14]–[14c], 09 | 10_RunQueryScannerWithProgressAsync.csx |
| Query Archives | [15b] Plot Last · [15c] Plot Archive · [15d] Write Archive Reports | [9d] / [9e] / [9f] | Helpers/QueryArchive.csx |
| Query Archives | [16b] Plot Last · [16c] Plot Archive · [16d] Write Archive Reports | [9k] / [9j] / [9l] | Aynı yardımcı, Multiple kapsamı |
| Query Archives | [16g] Query Report Viewer | [9g] | Tekli, çoklu ve teyitli sorgu arşivlerini tür filtresiyle açar. |
| Query Optimization | [18] Auto · [18a] New · [18b] Continue · [18g] Query Optimization Viewer | [4] / [4a] / [4b] / [9h], 03 | 13_RunSingleQueryOptWithProgressAsync.csx |
| Read Data + Query Optimization | [18c] Auto · [18d] New · [18e] Continue | [7] / [7a] / [7b] | Aynı 13, veriyi yeniden oku |
| Confirmed Single Query | [19] Read Data + Run · [19a] Plot Last · [19b] Plot Archive · [19c] Write Archive Reports | [10]–[10c], 05 | 14_RunConfirmedSingleQuery.csx |
| Aynı grupta boş satır sonrası | [19d] Auto · [19e] New · [19f] Continue · [19g] Optimization Viewer | [10d]–[10g], 07 | 16_RunConfirmedSingleQueryOptWithProgressAsync.csx |
| Confirmed Multiple Query | [20] Read Data + Run · [20a] Plot Last · [20b] Plot Archive · [20c] Write Archive Reports | [13]–[13c], 06 | 15_RunConfirmedMultipleQuery.csx |
| Aynı grupta boş satır sonrası | [20d] Auto · [20e] New · [20f] Continue · [20g] Optimization Viewer | [13d]–[13g], 08 | 17_RunConfirmedMultipleQueryOptWithProgressAsync.csx |

[15], [16] ve [18] eldeki veriyi kullanır. Veri yoksa ilgili Read Data seçeneğini bildirir. [8] betikleri bağımsız başlangıçta profilden veriyi okuyabilir. 01, 02, 05 ve 06 mevcut adlarını korur ve birlikte modunu destekler. Tarama ve optimizasyon sırasında V ilgili Viewer’ı açar. 04 ZigZag bağımsız analizdir. Kopyası oluşturulmaz. RefProje betik numaralarıyla bu projedeki numaraları karıştırma.

## Profil ve dosya planı

Yalnız AppConfig.json → AppSettings üzerinden dosya ve profil seç. Mevcut alan sırasını koru. Yeni dosyalar codes/inputs/configs/appConfig altında. Aşağıdaki örnek bir taslaktır, bugünkü uygulama tarafından okunmaz.

| Dosya | İçerik |
|---|---|
| QueryConfig.json | Sorgu kataloğu, Id, Version, CSX yolu, varsayılan parametreler, sütunlar |
| MultipleQueryConfig.json | Çocuk listesi, takma adlar, grup kuralı, Main seçimi |
| QueryScannerConfig.json | Piyasa, sembol, periyot, sorgu listesi, paralellik, saklama |
| ConfirmedQueryConfig.json | Tekli ve çoklu profil, AL ve SAT için bağımsız eşik, süre ve tekrar kuralı |
| QueryOptimizationConfig.json | Sorgu parametre aralıkları, amaç ve minimum örnek |
| ConfirmedQueryOptimizationConfig.json, ConfirmedMultipleQueryOptimizationConfig.json | Sabit kaynak, taranacak teyit parametreleri ve yönler |

Önerilen QueryScannerConfig profil 2 örneği, mevcut Strategy Scanner seçimlerinin sorgu karşılığıdır. İlk teslimde küçük profil 0 seçili olsun. Büyük tarama kendiliğinden başlamasın.

~~~json
{
  "Id": 2,
  "Markets": ["BistHisse", "Viop"],
  "Symbols": ["*"],
  "TimeFrames": ["*"],
  "Overrides": { "BistHisse": { "ExcludeTimeFrames": ["01"] } },
  "Queries": [
    { "Id": "SimpleQuery", "Version": 1, "Alias": "ema" },
    { "Id": "SuperTrendQuery", "Version": 1, "Alias": "trend" }
  ],
  "Mode": "Independent",
  "ConsoleMode": "Compact",
  "ParallelEnabled": true,
  "ThreadCount": 4,
  "ResultScope": "AllBars",
  "Storage": "SummaryAndLastMatch"
}
~~~

Profil 0 tek sembol × tek periyot × tek sorgu, profil 1 seçili piyasalar ve özel listeler. All, *, ExcludeSymbols, ExcludeTimeFrames ve piyasa bazlı Overrides mevcut çözümleyiciyle aynı çalışır. Profil 2 yalnız 01’i dışlar. Yeni alt periyotlar eklenirse 5 dakika altı ayrıca kontrol edilir. Yinelenen takma ad, geçersiz sürüm, boş plan ve bilinmeyen piyasa koşum öncesinde bildirilir.

### Scanner kapsamı

| refProje CSX | Sorgu | Sembol | Periyot | Buradaki giriş |
|---|---|---|---|---|
| 14 | Tek | Çok | Tek | [17] / 10 |
| 15 | Tek | Tek | Çok | [17] / 10 |
| 16 | Çok | Tek | Çok | [17] / 10 |
| 17 | Tek | Çok | Çok | [17] / 10 |
| 18 | Çok | Çok | Tek | [17] / 10 |
| 19 | Çok | Çok | Çok | [17] / 10 |

Tek × tek × tek ve çok sorgu × tek × tek de desteklenir. Her seri bir kez okunur. Independent için iş sayısı geçerli seri çiftleri × sorgu sayısı, Consensus için seri sayısı, Both için seri sayısı × (sorgu sayısı + 1). Eşleşme sayısı tamamlanan iş sayısını değiştirmez.

- AllBars, LastBar ve LastNBars yalnız raporlama penceresini belirler. Göstergelerin ihtiyaç duyduğu geçmiş işlenir. Özetler hazır bar sayısı, eşleşme sayısı, oran, son eşleşme zamanı, üzerinden geçen bar ve son barda eşleşme içerir. Payda sıfırsa oran boş kalır.
- Büyük taramada varsayılan özet ve son eşleşme. İsteğe bağlı MatchesOnly ayrıntıları akış halinde diske yazar. Normal koşumda eşleşmeler saklanır. Her bar için sözlük biriktirme. Özet arşivinden tüm geçmiş istenirse doğrulanmış veriyle yeniden çalıştır.
- outputs/queryScanner, outputs/queries/{single,multiple,confirmedSingle,confirmedMultiple} ve outputs/queryOptimization/{single,confirmedSingle,confirmedMultiple} altında ayrı Current ve Archive kullan. Durum, profil kopyası, şema, özet CSV/TXT, gerektiğinde Matches.jsonl ve etkinlik bilgisi sakla. Kimlikte RunId, iş sırası, piyasa, sembol, periyot, hesap, sorgu takma adı ve bar indeksi bulunur.
- Auto uyumlu yarım işi sürdürür. New önceki koşumu arşivler. Continue veri, kaynak, sürüm, parametre, grup, pencere veya şema farklıysa nedenini bildirir. İş parçacığı sayısı ve renk değişimi devamı bozmaz. Kesintide son kalıcı sıralı işten devam et. Yarım ayrıntı satırlarını çoğaltma.

### Viewer, grafik ve rapor

- /query-scanner için Genel Bakış, Sonuçlar, Eşleşmeler, Sorgular, Isı Haritası, Karşılaştırma, Arşiv ve Ayarlar sekmelerini planla. Genel Bakış’ta piyasa başına ilk 10, varsayılan sıralama son barda eşleşme, en yakın eşleşme, sonra iş sırası. Sonuçlar tüm işleri sayfalar. Özet modunda ayrıntı sınırını belirt.
- Genel Bakış ve Sonuçlar üzerinde tamamlanan/toplam, yüzde, süre, tahmin, aktif çalışanların bar ilerlemesi ve son 5 kayıt. Aynı sembol farklı sorgularda görünürse takma ad ve periyot ayırt edilsin.
- Piyasa, sembol, periyot, sorgu, yön, tarih, son barda eşleşme, adet, oran ve dinamik sayısal sütunlarda karşılaştırma ve aralık filtreleri. CSV ve ekranda ondalık nokta. ConsoleColors ayarlarını kullan. Sıfır eşleşme hata sayılmaz.
- Satırdan aynı profil ve veriyle tekrar çalıştır, özeti doğrula ve OHLC üzerinde işaretleri göster. Birlikte modunda Strateji / Sorgu / Birlikte seçimi, teyitli grafikte mevcut Entry Confirmation menüsüyle uyumlu çalışsın. Üst Reports ve alt View Report aynı RunId’ye bağlansın. [9g] mevcut işlem raporunu açmaya devam etsin.

### Teyit ve optimizasyon

QueryOnly için yönlü kaynak eşleşmesi adaydır. İlk örnek kuralda referans eşleşme barının kapanışı, değerlendirme sonraki bardan itibaren. Yönsüz eşleşme özetlenir ama teyit başlatmaz. Beklerken aynı yön tekrarında ilk aday korunur, ters yönde eski aday iptal edilip yeni aday açılır. Aynı barda iki eşik, süre sınırı ve yönlü fiyat hesabı için mevcut teyit motorunun davranışını doğrula ve ortak kullan. Çoklu teyitte giriş grup sonucudur. Birlikte modunda mevcut işlem teyidi gerçekleşen sanal girişi izlemeye devam eder.

OPT için önce parametre kombinasyonu → hazır bar → eşleşme → özet zincirini kur. İlk ölçütler eşleşme adedi, oranı ve güncelliği. Teyitte aday, teyit, iptal, süre aşımı ve bekleme dağılımını ekle. Hedef ve minimum örnek profil üzerinden seçilsin. Sık eşleşmeyi kârlılık olarak yorumlama. İleri getiri analizi ayrıca kararlaştırılmadan eklenmez. Teyit OPT’de kaynak sorgular sabit, AL / SAT / ikisi seçilebilir. Seçilmeyen yön mevcut değerlerinde kalır. Adayı Viewer’dan normal koşumda tekrar doğrula.

## Uygulama sırası ve kabul ölçütleri

Her adım önceki çalışan yolları korur. Numaralar menü sırasını değil bağımlılık sırasını izler.

| Durum | Adım | Teslim ve doğrulama |
|---|---|---|
| [ ] | Q01 Envanter | Menü ve profil çakışmalarını kontrol et. SimpleStrategy, SuperTrendStrategy ve SimpleMostStrategy için koşul, hazır bar, filtre ve parametre eşleme testlerini yaz. StrategyOnly için mevcut sonuçları karşılaştırma temeli yap. |
| [ ] | Q02 Çekirdek | IQuery, QueryBase, bağlam, şema, sonuç, yönetici ve profil yükleyici. Yanlış parametre, eksik dosya, tekrar Init ve Reset kontrolü. |
| [ ] | Q03 İlk çalışan örnek | SimpleQuery + SingleTrader + [15]/[15a] + CSX 11. Aynı girdide menü ve betiğin bar indeksleri, yönleri ve değerleri eşleşmeli. QueryOnly sıfır emir üretmeli. Birlikte modunda işlem listesi ve net sonuç değişmemeli. |
| [ ] | Q04 Çoklu çalışma | SuperTrendQuery ve SimpleMostQuery, [16]/[16a], CSX 12, bağımsız ve grup kuralları. Aynı sorgu iki parametreyle izole çalışmalı. Çocuk sonuçları tekli koşumla eşleşmeli. |
| [ ] | Q05 Kayıt ve grafik | Tekli ve çoklu arşiv, rapor, [15b–d], [16b–d], [16g], OHLC. Sıfır eşleşme, son bar, tarih filtresi ve arşivden tekrar kontrolü. |
| [ ] | Q06 Scanner | Ortak tarama parçalarını ayır. [14] davranışını koru. [17–17b] ve CSX 10, üç profil ve sekiz kombinasyon. Sıralı, paralel ve kesintiden devam çıktıları aynı olmalı. |
| [ ] | Q07 Viewer | [17c], V, canlı çalışanlar, filtreler, dışa aktarma ve grafik. Arşiv ve canlı sonuçları ayır. Tekrar koşumu [15a] veya [16a] ile karşılaştır. |
| [ ] | Q08 Katalog | Kalan 31 CSX’i P2 → P3 → P4 sırasıyla tamamla. Her profilde hazır bar, ilk ve son eşleşme, yön, değerler ve filtre farklarını kaydet. Toplam 34/34 eşlemeyi doğrula. |
| [ ] | Q09 Teyit | Önce [19–19c] / 14, sonra [20–20c] / 15. Aday tekrarı, ters yön, iki eşik, sınırsız bekleme, veri sonu ve mevcut [10]/[13] sonuçlarını kontrol et. |
| [ ] | Q10 OPT | [18] grubu / 13, sonra [19d–g] / 16 ve [20d–g] / 17. Her grupta Auto, New, Continue, Viewer, kesinti, yön izolasyonu ve normal koşum eşitliği. |
| [ ] | Q11 Teslim | Eski ayarlarla Query dosyaları olmadan çalışabilmeyi, logları, renkleri, arşiv ayrımını ve bellek kullanımını doğrula. Trader, MultipleTrader, RunScripts, StrategyScanner, TODO ve refProje karşılaştırmalarını gerçek durumla güncelle. |

Katalog sırası P1 ilk üç örnek, P2 diğer basit göstergeler, P3 Combo ve kuralları, P4 özel stratejiler. İlk kullanıcı deneme noktası Q03. En küçük örnekte tek sembol ve periyotta geçmişte eşleşme olup son barda eşleşme olmayan bir veri kullan. Beklenen sonuç son eşleşme zamanının dolu, son bar işaretinin kapalı olmasıdır.

## Devam kaydı

30.12.2026 — Menü [15]–[17c] ve CSX 10–12 için çakışma bulunmadı. İşlem fiyatı için ExecutionMode zaten kullanıldığından hesapta TraderRunMode seçildi. İlk üç sorguda v1 ve v2 karşılıkları eklendi. [Query.md](Query.md) dosyasında eşlemeler ve geçerli ayarlar bulunuyor.

- Q01–Q04 kapsamında çekirdek, tekli, stratejiyle birlikte ve çoklu sorgu modları kodlandı. Karma çocuk hesapları ve henüz doğrulanmamış kabul koşulları açık.
- Q05 için Summary.json, Matches.jsonl, hizalı Matches.txt, Matches.csv ve Current/Archive eklendi. [16g] tekli ve çoklu kayıtları açar. OHLC ve arşiv raporu yazma menüleri bekliyor.
- Q06 için üç tarama profili, paralel ve sıralı çalışma, pencere ve devam desteği eklendi. Özet dışındaki ayrıntı seçeneği bekliyor.
- Q07 için canlı özet, sonuçlar, son eşleşmeler, sorgular, ayarlar, arşiv seçimi ve CSV eklendi. Tekrar koşum, grafik, karşılaştırma ve ısı haritası açık.
- Release derlemesi geçti. Üç strateji, üç sorgu ve üç koşum betiği Roslyn ile derlendi. [QueryTests](../../codes/tests/AlgoTrade.Tests/QueryTests.cs) yazıldı. Uygulama ve test koşumu yapılmadı. İlk kontrol [15a], ardından [16], [17] ve [17c]. Q08–Q11 henüz uygulanmadı.
