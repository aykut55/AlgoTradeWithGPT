# C# koşum scriptleri

[14–17 yardımcı betikleri](ScriptTools.md) ile CSharpBridge, tanılama, toplu STB ve Replay düzenleme çalıştırılır.

[8] Script Manager içinde [1] Run Scripts varsayılan runs dizinini, [2] [External Indicators](ExternalIndicators.md) harici gösterge örneklerini açar. [3] Custom File or Directory ile bir CSX dosyası veya klasör seçilir. Göreli yollar runs dizininden başlar. [0] veya Esc önceki menüye döner. Eski Enter, E ve doğrudan yol kısayolları da çalışır.

[13_RunPortfolioTrader.csx](../../codes/inputs/scripts/runs/13_RunPortfolioTrader.csx) menü [18] ile aynı [portföy profilini](PortfolioTrader.md) kullanır. Sonuç olarak tamamlanan arşiv dizininin yolu döner.

[Query betikleri](Query.md) için [8] altında 10 tarama, 11 tekli sorgu, 12 çoklu sorgu çalıştırır. [15]–[17c] aynı hizmetleri kullanır. 11 ve 12 için varsayılan QueryOnly korunur. ScriptConfig.Args.Mode alanında StrategyAndQuery ile işlem hesabı da çalışır. 12 için Accounts ile gözlenecek hesaplar seçilebilir.

25 Aralık 2026 · Uygulama öncesi tasarım ve kabul ölçütleri. Alttaki doğrulama kaydı uygulanmış kısmı belirtir.

## Teyitli koşum

[05_RunConfirmedSingleTrader.csx](../../codes/inputs/scripts/runs/05_RunConfirmedSingleTrader.csx) doğrudan [10] veya [8] listesinden çalışır. CSX, AppConfig.json üzerinden yeni motoru hazırlayıp ConfirmedTrader oluşturur. Koşumun bar döngüsü ve arşiv yazımı ConfirmedTrader.Run içindedir. Script iki hesabın sonuçlarını ve net farkını yazdıktan sonra IWorkflowSession.ConfirmedChart çağırır. İki hesabın özetleri LastRun.json içine yazılır.

[06_RunConfirmedMultipleTrader.csx](../../codes/inputs/scripts/runs/06_RunConfirmedMultipleTrader.csx) için [13] veya [8] kullanılır. 05 ve 06, [Helpers/Confirmed.csx](../../codes/inputs/scripts/runs/Helpers/Confirmed.csx) üzerinden aynı veri okuma, ilerleme, özet ve grafik akışını kullanır. 06, sanal hesap olarak MultipleTraderConfig profilinin ana hesabını seçer. İki koşum da AL ve SAT kurallarını ConfirmedTraderConfig üzerinden okur. [Çoklu hesap ve arşiv ayrıntıları](MultipleTrader.md#teyitli-multipletrader).

[10] ve [13] için Bars.csv bar döngüsünde yazılır. Hesaplar tamamlanınca grafik bellekteki sonuçlarla açılır. Grafik sunucusu hazır olduğunda ConfirmedChart üzerinden verilen işlev arşiv ve rapor yazımını arka planda başlatır. Grafik kapalıysa yazım doğrudan tamamlanır. Hesaplama süresi ve dosya yazma süresi konsolda ayrı gösterilir.

[10] ve [13] konsolda her dosyanın adını, yazım başlangıcını, tamamlanan boyutu ve süreyi gösterir. Virtual.stb ve Actual.stb için yüzde, hesap barlarının yazımını izler. [13] ayrıca MultipleTrader.mtb için karar barlarını, ortak CSV ve TXT için aynı döngüde yazılan satırları gösterir. Yüzde aralığı hesaplama ile aynıdır. %100 barların bittiğini, Tamamlandı dosyanın kapandığını, Dosyalar hazır ise koşumun Current altında yayımlandığını bildirir. Enter ile grafikten dönüldüğünde kalan yazım beklenir. Esc ile iptal edilirse henüz yayımlanmamış koşum silinir, önceki Current korunur.

ScriptConfig.Args.ReadData varsayılan olarak true değerindedir. False seçilirse önce [1] ile yüklenmiş veriler yeni motorla paylaşılır. ScriptConfig.Args.ProgressEveryPercent verilmezse SingleTraderProgressEveryPercent kullanılır. Geçerli aralık 1–100 arasındadır. İlerleme, iki hesabın da işlediği bar sayısına göre hesaplanır.

Sanal strateji AppSettings.StrategyConfig.Id ve Version ile seçilir. Örneğin SuperTrendStrategy, SimpleSuperTrendStrategy ve SimpleMostStrategy profilleri v1 ile kullanılabilir. Profile özel varsayılanlar için Args boş bırakılır. Aynı strateji [5] ile doğrudan, [10] ile ConfirmationStrategy üzerinden teyitli çalışır. Her strateji için ayrı bir teyit betiği gerekmez.

[Ayarlar ve grafik](PositionAnalysis.md#teyitli-singletrader) bağımsız STB analizinden ayrıdır.

## Teyitli optimizasyon betikleri

[8] menüsünde varsayılan dizini Enter ile açıp 7 veya 8 seçilir. Dosyalar doğrudan ScriptConfig.File ile de çalıştırılabilir.

| Dosya | Profil | Menü | V ile açılan ekran |
|---|---|---|---|
| [07_RunConfirmedSingleTraderOptWithProgressAsync.csx](../../codes/inputs/scripts/runs/07_RunConfirmedSingleTraderOptWithProgressAsync.csx) | ConfirmedOptimizationConfig | [10d]–[10f] | [10g] |
| [08_RunConfirmedMultipleTraderOptWithProgressAsync.csx](../../codes/inputs/scripts/runs/08_RunConfirmedMultipleTraderOptWithProgressAsync.csx) | ConfirmedMultipleOptimizationConfig | [13d]–[13f] | [13g] |

İki betik de [Helpers/ConfirmedOptimization.csx](../../codes/inputs/scripts/runs/Helpers/ConfirmedOptimization.csx) üzerinden IWorkflowSession.OptimizeConfirmed çağırır. Adayların bar döngüsünü mevcut optimizasyon motoru yönetir. Menüde başlatılan tarama aynı veri ve ayarlarla betikten sürdürülebilir. ScriptConfig.Args.StartMode verilmezse ilgili profilin StartMode alanı kullanılır. Auto, New veya Continue seçilebilir. ReadData varsayılan olarak true olur. False seçilirse önce [1] ile okunan veri paylaşılır. Otomatik çalıştırmada yalnız ScriptConfig.RunOnAutomatic açılır. Sonuç özeti outputs/scripts/LastRun.json dosyasına, adaylar kendi [optimizasyon dizinlerine](Optimization.md) yazılır.

## Strategy Scanner

[09_RunStrategyScannerWithProgressAsync.csx](../../codes/inputs/scripts/runs/09_RunStrategyScannerWithProgressAsync.csx) ile [14]–[14b] aynı [tarama motorunu ve kayıtları](StrategyScanner.md) kullanır. ScriptConfig.Args.StartMode değeri Auto, New veya Continue olabilir. Verilmediğinde StrategyScannerConfig profili belirler. [14c] veya V ile Strategy Scanner Viewer açılır.

## Bağımsız analiz

[04_ZigZagAnalysis.csx](ZigZag.md) ana menüde [9] ZigZag Analysis ile doğrudan veya [8] → [1] Run Scripts ile listeden çalışır. IWorkflowSession.Home, etkin oturumun girdi ve çıktı kökünü sağlar. Script analiz ayarlarını buradan okur ve etkin veriyi Run.ReadData ile yükler. Run.ZigZagChart grafik açıksa bu koşumu bellekteki veriyle gösterir. [9i] Plot ZigZag Archive scripti çalıştırmadan arşivi açar.

## Amaç ve kapsam

Kullanıcı menüde yapabildiği bir işi aynı ayar ve aynı veriyle CSX içinden yapabilmeli. Agent otomatik koşumda klavye beklemeden sonuç alabilmeli. Grafik ve rapor uygulamaları aynı yürütücüyü farklı bağlamlarla kullanabilmeli. Mevcut strateji CSX dosyaları bar başına sinyal üretir. Koşum CSX dosyası veri, trader, optimizasyon ve çıktı adımlarını sıraya koyar. Strateji koduna menü veya dosya yönetimi taşınmaz.

## Kaynak incelemesi

[refProje notları](refProje/Senaryolar.md) içindeki ScriptExecutor, ScriptGlobals ve 01/03 örnekleri incelendi. Dosyadan çalışma, yardımcı dosya yükleme, ayarların paylaşılması, ilerleme, geri dönüş ve iptal yararlı. Büyük scriptlerde tekrar kurulan başlangıç, sinyal, çıktı ve kapanış adımları zamanla menüyle ayrışabiliyor. Örneğin 03 betiği sinyal izinlerini tekrar kuruyor. Bizde profil çözümü AppConfigLoader içinde kalmalı. refProje Python grafik editörü ayrı bir yürütme ortamıdır.

## Tasarım öncesinde saptanan eksikler

- Program statik motor tutuyor. Bir scriptin geçici değişikliğinin sonraki menü seçimine taşınma riski var. Her oturum kendi motoruna ve grafik yöneticisine sahip olmalı.
- Menüde 8, 9 ve 9b yer tutucu. 3 ve 6 için aşağıdaki MultipleTrader güncellemesine bak. Bunların kapsamı açıkça bildirilir.
- Automatic veri örneklerine veya optimizasyona gidiyor. Script seçimi veri okumadan önce yapılmalı. İki farklı otomatik iş aynı anda seçilirse başlangıçta hata verilmeli.
- Arşiv seçimi klavye bekliyor. Script dosya yolunu doğrudan vermeli. Arşiv kökü ve grafik izinleri korunmalı.
- Konsola basılan sayılar test sözleşmesi olamaz. SingleTrader ve optimizasyon sonuçları değişmez sayısal özetlerle dönmeli. Sonraki Reset geçmiş sonucu değiştirmemeli.
- SingleTrader çalışırken çıktı işleri arka planda sürebilir. Yeni Reset öncesinde bu işler bitmeli. Tek oturumda aynı anda tek işlem çalışır.
- Uygulamanın açılış ve menü temizlikleri ortak çıktı yollarını kullanıyor. Agent bağımsız çalışma kopyası kullanmalı. Script adımları arasında kendiliğinden toplu silme yapılmamalı. Ayrı süreçlerde ortak dizine paralel yazma bu çalışmanın kapsamı dışında.

## Katmanlar ve akış

1. AppSettings.ScriptConfig, inputs/scripts/runs altındaki dosyayı, RunOnAutomatic seçimini ve Args nesnesini belirler. Varsayılan kapalı. Komut satırı parametresi eklenmez.
2. Core içindeki yürütücü Roslyn ile dosyayı derler. Kaynak yolu, satır ve sütun tanıları korunur. Yardımcı CSX dosyaları göreli #load ile yüklenir. Her çağrı yeni globals ve iptal belirteci kullanır. İlk sürümde derleme koşum başına bir kez yapılır. Optimizasyon adayları scripti yeniden derlemez.
3. Core içindeki oturum sözleşmesi UI türlerine bağlı olmaz. Console, mevcut veri ve rapor akışlarını bu sözleşmeye bağlar. Script menüye tuş göndermez. Normal script mevcut oturumun yüklü verisini kullanabilir. Geçici profilde yeni motor ayrı veri yükler ve kapanışta bırakılır.
4. Script aynı dosyada ardışık koşumlar, koşullar, döngüler ve karşılaştırmalar yapar. Args salt okunur JSON girdisidir. Geçici profil değişiklikleri sadece bellekte AppConfigLoader üzerinden çözülür. Optimizasyon sabitleri, tarama aralıkları ve devam kontrolü olağan akışı kullanır.
5. Her script sonunda durum, süre, hata veya dönüş değeri JSON ile bildirilir. Başarısız derleme hiçbir adımı başlatmaz. İşlem ortasında hata olursa tamamlanmış kayıtlar korunur. Sonuçlar günlüklerden ayrılır.

## Menü eşlemesi

| Menü | CSX işi | Koşul |
| --- | --- | --- |
| 1 | ReadData | Önceki veri seçimi sıfırlanır. Okuma başarısızsa koşum durur. |
| 2, 5 | SingleTrader ve gerekirse önce ReadData | Aynı Reset, Init, Run, Terminate, arşiv, grafik ve rapor akışı |
| 3, 6 | MultipleTrader ve gerekirse önce ReadData | [02_RunMultipleTraderWithProgressAsync.csx](MultipleTrader.md) ile aynı grup koşumu. |
| 4, 4a, 4b | Optimize ile Auto, New veya Continue | Bellekte veri yoksa menü önce ReadData çalıştırır. |
| 7, 7a, 7b | ReadData ardından Optimize | New arşivler, Continue doğrular, Auto kayıt durumuna bakar. |
| 8 | Seçilen koşum CSX dosyasını başlat | Ortak yardımcılar #load ile paylaşılır. |
| 9, 9b | Gelecekteki grafik sağlayıcıları | Menüde henüz uygulama yok. |
| 9a | Chart | Yüklü veri ve etkin grafik gerekir. |
| 9d, 9e | Son veya seçilen STB grafiği | İzinli SingleTrader arşivinden açılır. |
| 9f | STB üzerinden rapor yaz | Grafik açmadan da çalışmalı. |
| 9g | ReportViewer | İsteğe bağlı arşiv seçimi |
| 0 | Script sonunda dönüş veya açık çıkış isteği | Uygulama kaynaklarını çağıran kapatır. |

## Güven ve hata sınırları

CSX tam yetkili yerel C# kodudur. Yalnız güvenilen dosyalar çalıştırılır. Kaynak yolunu doğrulamak izolasyon sağlamaz. Tarayıcıdan kaynak metni, çalıştırılabilir dosya yolu veya derleyici referansı kabul edilmez. İptal işbirliklidir. Bar döngüsü, aday döngüsü ve uzun script döngüleri aynı belirteci denetler. Devam eden eşzamanlı CSV okuması, rapor yazımı veya pencere kapanışı beklenebilir. Güvenilmeyen kodu sonlandırmak için süreç izolasyonu ayrı bir tasarım gerektirir.

## Chart ve ReportViewer için hedefler

Grafik isteği seçili sembol, periyot, parametreler ve veri sürümünü taşımalı. Görüntüleyici arşiv kimliği ve seçili koşumu aktarmalı. Yerel kayıtlı senaryo kimliği güvenilen bir dosyaya eşlenmeli. UI olayından doğrudan keyfi C# çalıştırılmamalı. Uzun işler arka planda kuyruğa alınmalı. UI iş parçacığı bloke edilmemeli. Eski sürüme ait sonuç daha yeni grafiğin üzerine yazılmamalı. Rapor görüntüleyici ayrı süreç olduğu için çalışan Console nesnesini paylaşamaz. İlk bağlam sadece okuma ve seçili arşivden rapor üretimi olabilir. UI düğmeleri, yetenek seçimi ve süreçler arası haberleşme ayrıca doğrulanacak.

## Test planı

- Birim testleri motoru ve saf sınıfları doğrudan çağırır. SingleTrader için Reset ve Init sonrası temiz durum, komisyon ve pozisyon geçişleri, optimizasyon için kombinasyon sırası, geçersiz aday, sabit ayar çakışması ve başlangıç kararı sınanır.
- CSX testleri entegrasyon testidir. Küçük sabit veriyle menü ile aynı tekil koşumun sonuçları ve tek adaylı optimizasyon karşılaştırılır. Süre ve çalışma kimliği eşitlik ölçütü değildir.
- Automatic ve etkileşimli 8, bozuk kaynak, bulunamayan dosya, parametre aktarımı, iptal, tekrar çalışma, arşivden rapor, New ve Continue ayrı senaryolardır. Kullanıcının config, durum ve çıktıları testte kullanılmaz.
- Gelecek UI testlerinde grafik ve görüntüleyicinin seçimi, iptal ve eski sonuçların elenmesi ayrıca sınanır.

## Uygulanan ilk sürüm ve kullanım

### Menüden seçim

Visual Studio’da F5 ile uygulamayı aç. **8 → Enter → boş Enter** ile [runs](../../codes/inputs/scripts/runs) altındaki tüm CSX dosyalarını alfabetik sırada listele. Dosya adında numara bulunması gerekmez. Ekrandaki sıra numarasını girip Enter tuşuna bas. Ana listede 01 SingleTrader, 02 MultipleTrader, 03 SingleTraderOpt ve 04 ZigZagAnalysis vardır. Yardımcıları görmek için menü 8’de klasör adı olarak Helpers gir. Dosya eklenip kaldırıldığında liste numaraları değişebilir. 0 veya Esc ile seçimden vazgeçebilirsin.

- İsteme doğrudan dosya veya klasör yolu da girilebilir. Göreli yol runs kökünden çözülür. Elle seçilen dosyanın dizini #load kökü olur. Yalnızca güvendiğin dosyaları seç.
- 01 ve 03 çalışırken konsolda Esc veya Ctrl+C kontrollü durdurma ister. Durum Cancelled olarak yazılır ve tekrar sorusu atlanır. Kendi uzun döngülerinde işlem başında `RunStop.Check()`, bar gruplarında `RunStop.AtBoundary(i)` kullan. Özel asenkron kod için Ctrl+C ile iptal edilen Token da kullanılabilir. Bitince R ve Enter seçili dosyanın yeni içeriğini çalıştırır. Boş Enter ana menüye döner. Esc veya 0 ile bir seviye geri gidilir. Listeden çalıştırdıysan önce listeye, ardından dosya veya klasör istemine, son olarak ana menüye dönersin. Doğrudan dosya seçtiysen liste adımı atlanır. Menü seçimi ScriptConfig.File alanını değiştirmez.
- ScriptConfig.Args menü oturumu açıldığında okunur. Uygulama ayarlarını değiştirdiysen yeniden başlat. Otomatik koşumda dosya ve numara sorulmaz.
- Helpers/ArchiveSummary.csx grafik ve ReportViewer için Archive bağlamı bekler. Helpers/Archive.csx ve Helpers/CompareModes.csx örnekleri aşağıdaki Args alanlarını bekler.

### Düzenlenebilir yaşam döngüsü

[01_RunSingleTraderWithProgressAsync.csx](../../codes/inputs/scripts/runs/01_RunSingleTraderWithProgressAsync.csx) içinde Run.LoadConfig ile profil alanlarını geçici olarak değiştir. Her koşumun kendi AlgoTrader nesnesi ve gösterge önbelleği vardır. ReadData false ise yüklü barlar referansla paylaşılır. Bu durumda veri filtresi tekrar çalışmaz.

1. Strateji fabrikası, gösterge yöneticisi, sinyal ayarları ve her trader için bağımsız TradeParams kopyası hazırlanır.
2. Reset ve Init sonrasında BeforeBar, trader.Run ve AfterBar her barda sırayla çağrılır. Özel kodu bu fonksiyonlara veya doğrudan döngüye yaz. Varsayılan adım menü 2 ve 5 ile aynı SingleTraderProgressEveryPercent ayarından gelir. Args.ProgressEveryPercent ile bu koşumda değiştirilebilir. Geçerli aralık 1–100, varsayılan 5. Veri tarihleri, Reset, Init, bar sayısı ve yüzdesi, Terminate, süre, işlem sonuçları ile çıktı aşamaları görünür. Barların %100 olması raporların yazımının tamamlandığı anlamına gelmez.
3. Terminate, başlatılan trader’lar için hata ve iptalde de çağrılır. Tamamlanan analiz için performans ve metrikler burada hesaplanır. Publish profilin STB, rapor ve grafik ayarlarını uygular. Tüm yazma işleri beklendikten sonra motor bırakılır. Özel döngüden çıkan STB doğrudan açılabilir, standart grafik hesabının önbelleğinde kullanılmaz.

[03_RunSingleTraderOptWithProgressAsync.csx](../../codes/inputs/scripts/runs/03_RunSingleTraderOptWithProgressAsync.csx) içinde tarama aralıkları, sabit değerler, aday döngüsü ve RunCandidate içindeki bar döngüsü düzenlenebilir. EvaluateAll, ParallelEnabled ve ThreadCount ayarlarına göre çalışır. Her çalışan ayrı trader kullanır. RunCandidate eşzamanlı çağrılabilir. Parametreleri bağlar, Reset yapar ve geçersiz adayları RunCandidate çağırmadan Skipped yazar. Script geçerli adayda Init, Run ve Terminate çağırır. Kayıt ve sıralamayı ortak motor yapar. [Devam koşullarına](Optimization.md) dikkat et. Kaynak değiştiğinde eski sonuçlara ekleme yapılmaz.

Dosya adları refProje ile uyumludur. İşlem döngüleri senkron çalışır. RefProje’deki ayrı Config_01 ve Config_03 yerine AppConfig.json profilleri kullanılır. Varsayılan koşum scripti 01’dir. Önceden kısa optimizasyon scriptiyle başlatılan taramalara aynı ayarlarla menü 4b veya 7b üzerinden devam edilir.

### Agent ile otomatik optimizasyon

Ayrı çalışma kopyasında AppSettings.RunMode değerini Automatic, ChartConfig.Enabled değerini 0, OptimizationConfig.Args.RunOnAutomatic değerini false yap. AppSettings içindeki ScriptConfig değerini aşağıdaki nesneyle değiştir. Uygulamayı argümansız başlat. İlk denemede OptimizationConfig.Args.OptimizationTo alanıyla aday sayısını sınırla.

```json
{
  "File": "03_RunSingleTraderOptWithProgressAsync.csx",
  "ArchiveFile": "",
  "RunOnAutomatic": true,
  "Args": { "ReadData": true, "StartMode": "Auto" }
}
```

- Her iki trader örneğinde ReadData verilmezse veri okunur. false yalnızca menüde veri zaten yüklüyse anlamlıdır.
- StartMode verilmezse [optimizasyon ayarı](Optimization.md) geçerlidir. New mevcut taramayı arşivler, Continue uyumlu kayıt gerektirir. Auto devam kararını durum ve çıktı dosyalarına göre verir.
- `outputs/scripts/LastRun.json` her çağrıda yeni Id ile önce Running, sonra Completed, Failed, CompilationFailed veya Cancelled olur. Dosya geçici kopya üzerinden değiştirilir. Süre ElapsedMs, hata Error, JSON olarak yazılabilen dönüş değeri Result alanındadır. Önceki Id veya kapanıştan kalan Running başarı sayılmaz. Otomatik script çıkış kodları başarıda 0, hatada 1, Ctrl+C ile iptalde 130.
- Optimizasyon özeti First, Last, Total, Completed, Skipped, Errors, Folder ve Decision içerir. Sayaçlar bu çağrıya aittir. ContinueOnError açıksa script tamamlanmış olsa bile Result.Errors kontrol edilir.
- Program açılışında normal günlük ve SingleTrader çıktı temizliği geçerlidir. Aynı kökte farklı oturumların dosya yolları ortaktır. Geçici ayarlar çıktı klasörlerini ayırmaz.

### Kendi koşumunu yazma

[Oturum sözleşmesi](../../codes/src/AlgoTrade.Core/Scripting/WorkflowScript.cs) ve [konsol uygulaması](../../codes/AlgoTrade.Console/Program.Scripts.cs) aynı işlemleri menü ve CSX için sunar. Run işlem oturumudur. Args bir JsonElement, Log metin yazan işlev, Token iptal belirtecidir. Örnek bir dosya aşağıdaki gibi iki sonucu birlikte döndürebilir.

```csharp
var data = Run.ReadData();
var normal = Run.SingleTrader();
Token.ThrowIfCancellationRequested();
var opt = Run.Optimize("Auto");
return new { data, normal, opt };
```

Ortak dosyalar `#load "Helper.csx"` ile eklenebilir. Run.Exit() dönüşte menüden çıkış ister. Run.WithSettings her çağrıda disk üzerindeki ayarları temel alır, değişiklikleri bellekte birleştirir ve bağımsız bir motor açar. İç işlev senkron olmalıdır. İşlev bitince motor bırakılır. ReadData, TradeParamsConfig, StrategyConfig, OptimizationConfig, MarketConfig, ChartConfig, ReportConfig ve SingleTraderCount değiştirilebilir.

- Helpers/CompareModes.csx için `"Args": { "Modes": [0, 1] }` ver. Her mod için BuyModeIndex ve SellModeIndex birlikte ayarlanır. Grafik ve rapor kapatılır. Sonuç dizisi verilen sırada ilk trader özetlerini içerir.
- Helpers/Archive.csx için `"Args": { "Action": "WriteReports", "Path": "SingleTrader.stb" }` seçili STB üzerinden raporları üretir. Path ikili girdi dizinine göredir. LoadBinary ile istenen raporların açık olması gerekir. Diğer Action değerleri Chart, LastChart, ArchiveChart ve ReportViewer. Chart bellekte veri gerektirir. ReportViewer için Path isteğe bağlıdır.

### Grafik ve ReportViewer

ScriptConfig.ArchiveFile varsayılan olarak boştur. Helpers/ArchiveSummary.csx seçip uygulamayı yeniden başlattığında CSX düğmesi seçili STB için sunucuda bir metin özeti üretir. Bu dosyada Archive, Args ve Token bulunur. Menüdeki File ayrı kalır. Arşiv yürütücüsü aynı anda bir isteği işler ve derlenmiş kodu saklar. Kaynak değiştiğinde ilgili sunucuyu yeniden başlat. Grafik üzerinde kod düzenleme veya çalışan trader motorunu ReportViewer ile paylaşma uygulanmadı.

### Doğrulama kaydı

[AlgoTrade.Tests](../../codes/tests/AlgoTrade.Tests/WorkflowTests.cs) içinde iki motor testi ve sekiz entegrasyon testi geçti. Gerçek CSV gerektiren testler SingleData.StockDataFile içinden 512 barı geçici klasöre kopyalar. Dosya yoksa ilgili testler sonuçsuz işaretlenir. Menü 5 ve 8, aynı veriyi tekrar kullanma, geçici modlar, tekil sonuç ile 130. adayın eşitliği, 131. adaydan devam, New ile atlanan aday, yardımcı dosya ve hata yolları, iptal, otomatik iş çakışması, STB özeti ve rapor yazımı doğrulandı. İki web arayüzünün JavaScript sözdizimi kontrol edildi. Tarayıcıda düğmeler ve tam ölçekli optimizasyon denenmedi. Yukarıdaki test planının diğer maddeleri açık kalıyor.

## MultipleTrader güncellemesi — 28.12.2026

[02 scripti](../../codes/inputs/scripts/runs/02_RunMultipleTraderWithProgressAsync.csx) varsayılan olarak veriyi okur. ScriptConfig.Args.ReadData false olduğunda mevcut seriyi bekler. Run.RunMultipleTrader() seçilen grubu çalıştırır ve ana hesapla çocukların özetlerini döndürür. Menü ve 02 scripti aynı ReEntry ayarlarını, hesap raporlarını ve grafik açıksa seçilen hesabın Report Viewer bağlantısını kullanır. Ayrıntılar için [MultipleTrader](MultipleTrader.md) belgesine bak.
