# Strategy Scanner ve Viewer

[Query Scanner](Query.md) ile piyasa keşfi, filtreler, çalışan takibi ve ScanBatchRunner paylaşılır. Sorguların çıktı ve devam dizini outputs/queryScanner olarak ayrılmıştır.

31.12.2026 · Menü, profil, betik ve Viewer eklendi. Otomatik kontroller ayrı kopyada çalıştırıldı.

## Temel karar

Tarama, mevcut [5] SingleTrader koşumunun farklı girdilerle tekrarlanmasıdır. Bir koşum tek sembol, tek periyot ve tek strateji profili alır. Bileşke istenirse bir sembol ve periyot için [6] MultipleTrader akışı kullanılır. Scanner barları işlemez. Sinyal, emir, pozisyon, komisyon ve performans hesapları mevcut trader sınıflarında kalır.

## Tek döngü

[ScanPlan](../../codes/src/AlgoTrade.Core/Trading/Scanning/ScanPlan.cs) etkin stratejileri ve dosyaları belirler. [StrategyScanner.Run](../../codes/src/AlgoTrade.Core/Trading/Scanning/StrategyScanner.cs) periyot ve sembol sırasıyla bu çiftleri dolaşır. [ScanExecution](../../codes/src/AlgoTrade.Core/Trading/Scanning/ScanExecution.cs) bir seri için veriyi bir kez okur, hesaplara aynı barları verir. Independent modunda strateji listesini dolaşır. Grup modunda tüm çocukları ve Main hesabını tek koşumda işler. Çalışanlar strateji kaynaklarını ve derlenmiş fabrikaları paylaşır. Her hesap kendi strateji örneğini alır.

### İşlem motoruna bağlantı

- Independent için [AlgoTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) üzerinde her etkin stratejiye ayrı `ConfigureSingleTraders(1)` çağrısı yapılır. Grafik veya tam rapor otomatik açılmaz.
- Consensus ve Both için [MultipleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs) kullanılır. Main, Consensus ve ReEntry etkin MultipleTraderConfig profilinden alınır. Çocuk listesi yalnız taramada seçilen stratejilerden kurulur. ChildrenById ayarları uygulanmaz.
- Her iki yolda Configure sonrasında Reset, Init ve Run(token) uygulanır. Terminate, hata ve iptal dahil finally içinde çağrılır. Gerekli veri bağlantıları bırakılmadan önce alınır. Sonuç metrikleri Terminate tamamlandıktan sonra okunur.
- Both modunda çocukların bağımsız satır olarak kullanılabilmesi için Independent ile aynı strateji sürümü, parametreler, işlem zamanı, filtreler ve maliyetler bağlanır. Örneğin bağımsız hesap NextBarOpen kullanıyorsa grubun çocuklarına da aynı değer uygulanır.

## Ayarlar

AppConfig.json içindeki AppSettings.StrategyScannerConfig bağlantısı File, Id ve Args ile [profili](../../codes/inputs/configs/appConfig/StrategyScannerConfig.json) seçer. Args içinde verilen diziler profil dizisinin tamamını değiştirir. Varsayılan örnek aşağıdadır.

```json
{
  "Id": 0,
  "Mode": "Independent",
  "Market": "IMKBH",
  "Symbols": {
    "AutoDiscover": false,
    "List": [
      "THYAO",
      "GARAN"
    ]
  },
  "TimeFrames": {
    "AutoDiscover": false,
    "List": [
      "05",
      "60"
    ]
  },
  "Strategies": [
    {
      "Key": "ema",
      "Id": "SimpleStrategy",
      "Version": "v1",
      "Enabled": true,
      "Args": {}
    },
    {
      "Key": "trend",
      "Id": "SuperTrendStrategy",
      "Version": "v1",
      "Enabled": true,
      "Args": {}
    }
  ],
  "StartMode": "Auto",
  "ParallelEnabled": false,
  "ThreadCount": 2,
  "CurveSamples": 512
}
```

- Her etkin strateji için benzersiz bir Key verilir. Main ayrılmıştır. Aynı strateji farklı Args ile eklenebilir. Enabled kapalıysa satır atlanır. Parametre optimizasyonu yapılmaz.
- Symbols ve TimeFrames eksenlerinde AutoDiscover bağımsızdır. Açıkken liste boş, kapalıyken dolu olmalıdır. Keşifte yalnız bulunan çiftler alınır. İki açık listeyle eksik CSV, Skipped olarak kaydedilir. 5 ve 05 aynı periyottur.
- CsvFilesDir altında Market / periyot / sembol.csv yolu kullanılır. Tarih filtresi etkin ReadData modundan, hesaplar [LoadProfiles](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.Profiles.cs) üzerinden çözülür. Ana ayarlar diskte değiştirilmez. Her hesap tek seriyi görür.
- CurveSamples eğri başına 2–4096 örnekle sınırlıdır. İlk ve son bar dahil edilir.

### Çoklu piyasa ve ortak ayarlar

[StrategyScannerConfig.json](../../codes/inputs/configs/appConfig/StrategyScannerConfig.json) içinde Id 0 eski tek piyasa örneğini korur. AppConfig.json içindeki AppSettings.StrategyScannerConfig.Id değerini 1 seçince şu ayarlar geçerlidir.

```json
{
  "Markets": ["BistHisse", "Viop"],
  "Symbols": ["*"],
  "TimeFrames": ["60"],
  "Overrides": {
    "BistHisse": { "Symbols": ["THYAO", "GARAN"] }
  }
}
```

Id 2, SimpleStrategy ve SuperTrendStrategy ile BIST hisselerinde 01 hariç mevcut tüm periyotları, VİOP sözleşmelerinde ise 01 dahil tüm periyotları bağımsız tarar. Bu ayar yalnız 01 kodunu çıkarır. İleride 02 veya 03 verileri eklenirse bunlar da taramaya girer.

```json
{
  "Markets": ["BistHisse", "Viop"],
  "Symbols": ["*"],
  "TimeFrames": ["*"],
  "Overrides": {
    "BistHisse": { "ExcludeTimeFrames": ["01"] }
  }
}
```

ExcludeSymbols ve ExcludeTimeFrames ortak ayarlarda ve Overrides içinde kullanılabilir. Örneğin aynı BistHisse nesnesine "ExcludeSymbols": ["THYAO", "GARAN"] eklenirse bu iki hisse hiçbir periyotta taranmaz. Hem açık listelerde hem otomatik keşifte dışlananlar plana girmez ve Skipped satırı üretmez. Sembol karşılaştırması büyük/küçük harfe duyarsızdır. 1 ve 01 aynı periyottur. Piyasaya özel liste ortak listenin yerini alır. Boş liste o piyasadaki ilgili dışlamayı kaldırır.

Id 1 örneği 60 dakikada THYAO, GARAN ve tüm VİOP sözleşmelerini tarar. Ortak Symbols ve TimeFrames alanlarına isim listesi veya otomatik keşif için ["*"] yazılır. Önceki AutoDiscover ve List biçimi de desteklenir. Dolu Markets listesi tekil Market alanından önceliklidir.

- Tüm desteklenen piyasalar için Markets değerini ["All"] yap. Her sembolü dahil etmek için Symbols değerini ["*"] yapıp profilin Overrides bölümünü boş bırak. AppConfig.json içindeki Args nesneleri iç içe birleştiğinden Id 1 için Args üzerinden tüm hisseleri seçmek istersen Overrides.BistHisse.Symbols alanına ["*"] yaz.
- Overrides yalnızca seçilen piyasalarda uygulanır. Girilmeyen alanlar ortaktan gelir. Örneğin yalnız VİOP periyodunu değiştirmek için Overrides altında "Viop": { "TimeFrames": ["05", "60"] } kullanılabilir. Alt tür ayarı VİOP ailesinin ayarından önceliklidir.
- [ScanMarkets](../../codes/src/AlgoTrade.Core/Trading/Scanning/ScanMarkets.cs) mevcut CSV dizinlerini aşağıdaki hesap profilleriyle eşler. VİOP alt türü MarketConfig.json ve dayanak sembolle çözülür. Sınıflandırılamayan bir VİOP sembolünde profil hatası bildirilir.

| Markets | CSV klasörü |
|---|---|
| BistHisse | IMKBH |
| BistEndeks | IMKBX |
| Viop veya ViopEndex, ViopHisse, ViopMetal, ViopParite | VIP |
| FxParite | FX |
| FxEndex | DFN |
| FxMetal | KIYM |
| Crypto | CRP |

Hesaplar, sonuç satırları ve HeatMap piyasa ile sembolü birlikte kullanır. Aynı isimli semboller farklı piyasalarda ayrı kalır. Yeni plan kimliği eski taramalardan farklıdır. Eski sonuçlar okunabilir, devam için yeni biçimde başlatılmış bir koşum gerekir.

## Kapsam ve sayım

S etkin strateji, M sembol, T periyot olsun. Tam veri ve Independent için sonuç sayısı S × M × T olur. Consensus her mevcut çift için tek ana hesap sonucu verir. Both çocuk ve ana hesap sonuçlarını ayrı satırlarda gösterir.

| Strateji | Sembol | Periyot | Independent satırları | refProje |
|---|---|---|---:|---|
| 1 | 1 | 1 | 1 | Tekli koşum |
| 1 | M | 1 | M | 08 |
| 1 | 1 | T | T | 09 |
| 1 | M | T | M × T | 11 |
| S | 1 | 1 | S | Bileşke için [6] |
| S | 1 | T | S × T | 10 |
| S | M | 1 | S × M | 12 |
| S | M | T | S × M × T | 13 |

refProje 10, 12 ve 13’teki grup davranışı Consensus veya Both ile karşılanır. Id 0 örneğinde 4 veri serisi vardır. Independent 8, Consensus 4, Both 12 satır üretir.

## Konsol ve paralel çalışma

ConsoleMode için Detailed, hesapların ayrıntılı konsol kayıtlarını korur. Compact, [optimizasyon tablosunu](../../codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationTable.cs) kullanarak sonuçları sırayla gösterir. [ScannerConsole](../../codes/src/AlgoTrade.Core/Trading/Scanning/ScannerConsole.cs) [ortak konsol renklerini](README.md#konsol-renkleri) kullanır. Varsayılan Cell modunda net kâr, getiri ve PF hücreleri eşiklerine göre renklendirilir. Atlanan satırlar sarı, hatalar kırmızıdır. Yönlendirilmiş çıktıda renk kullanılmaz. Dar konsolda sütunlar sonraki satıra taşabilir. Her hesap için ms değeri veri okuma sonrasındaki işlem süresidir. Both modunda çocuklar ve Main aynı grup süresini paylaşır.

Compact sırasında LogManager yalnız ilgili taramanın konsol hedefini susturur. Dosya kayıtları ve normal [5], [6] koşumlarının görünümü korunur. İlk ve son sonuçta, her 25 sonuçta veya en az 10 saniye sonra gelen ilk sonuçta ilerleme, geçen süre, ortalama hıza göre tahmini kalan süre ve bitiş saati ile RAM gösterilir. Farklı bar sayıları tahmini değiştirir.

Id 0 ve 1 Detailed ve seri çalışır. Id 2 Compact, ParallelEnabled açık ve ThreadCount 4 ile gelir. Paralel çalışma açıkken üst sınır ThreadCount, mantıksal işlemci sayısı ve seri sayısının en küçüğüdür. Bu üç konsol ve çalışma ayarı plan kimliğini değiştirmez. Uyumlu koşum yeni ayarlarla sürdürülebilir.

## Kayıt ve devam

[ReplaySignalStrategy](ReplaySignalStrategy.md) seçiliyse sembol ve periyot bazında çözülen sinyal dosyalarının içerik özeti plana katılır. Dosya yokluğu ayrı işaretlenir. Tarama sırasında değişen boyut veya yazma zamanı koşumu durdurur. Scanner toplu sinyal dışa aktarımını kapatır.

Menü girişleri [14] Auto, [14a] New, [14b] Continue ve [8] üzerinden 09_RunStrategyScannerWithProgressAsync.csx. Hepsi aynı StrategyScanner.Run metoduna gider. ParallelEnabled kapalıyken seriler sırayla işlenir. Betik ScriptConfig.Args.StartMode verilmezse tarama profilindeki StartMode değerini kullanır. Paralel seçenek açıldığında eşzamanlılık sembol ve periyot çiftleriyle sınırlanır. İç grup paralelliğiyle çalışan sayısı çarpılmaz.

- [ScannerStore](../../codes/src/AlgoTrade.Core/Trading/Scanning/ScannerStore.cs) outputs/strategyScanner/Current altında Run.json, State.json, Rows.jsonl, Results.csv, Results.txt ve Curves dosyalarını tutar. inputs/strategyScanner/ScannerState.json güncel durumun kopyasıdır. Devam için Current içindeki State.json ve tamamlanmış çıktılar gereklidir.
- Independent her satırı, grup modları bir serinin tüm satırlarını birlikte kaydeder. Çalışanlar bitirdikleri serinin ardından sıradaki seriyi alır. Tamamlanan sonuçlar plan sırası geldikçe yazılır. Bir önceki sonuç gecikirse daha sonra bitenler bellekte bekler. Bekleyen ve çalışan seriler toplamı çalışan sayısının iki katıyla sınırlıdır. İptalde diske yazılmış sıralı bölüm korunur. Continue dosyaların yarım kalan sonunu keser. Ayarları, sıra ve filtreleri, strateji ve bileşke kaynağını, CSV yollarını, boyutlarını ve son yazma zamanlarını kontrol eder. CSV içeriğinin tamamı özetlenmez. Auto uyumsuz veya tamamlanmış koşumda New gibi önceki Current dizinini Archive altına taşır. Hata satırları metrik taşımaz.

## Strategy Scanner Viewer

[14c] veya tarama sırasında V ile [Viewer](../../codes/src/AlgoTrade.ReportViewer/StrategyScannerViewer.cs) içindeki /strategy-scanner açılır. Güncel ve arşivlenmiş sonuçlar seçilebilir. Sonuçlar üç saniyede bir güncellenir. Genel Bakış ve Sonuçlar sayfalarında tabloların üstünde çalışanların sıra numarası, piyasa, sembol, periyot, strateji, aşama ve süre bilgisi yer alır. Bu alan saniyede bir yenilenir. Hesaplama boyunca bar ilerlemesi yüzde beşlik adımlarla bildirilir. [ScanActivityWriter](../../codes/src/AlgoTrade.Core/Trading/Scanning/ScanActivity.cs) güncel çalışanları Current/Activity.json dosyasına yaklaşık 400 ms arayla yazar. Bu geçici dosya devam kaydı olarak kullanılmaz. Arşivde ve durdurulmuş koşumlarda canlı işler gösterilmez. Karşılaştırmada en fazla sekiz başarılı hesap seçilebilir.

Genel Bakış ve Sonuçlar ekranlarında Son eklenenler bölümü filtreye uyan son beş kayıtlı satırı gösterir. En yeni kayıt üsttedir. Bu sıra ana tablonun sıralamasından bağımsızdır ve paralel hesapların tamamlanma saatine göre değil, dosyaya eklenme sırasına göre belirlenir. Geniş ekranda çalışanlar solda, son kayıtlar sağda yer alır. Dar ekranda alt alta dizilir. Arşivde yalnızca son kayıtlar gösterilir.

### Viewer filtreleri

- Piyasa, periyot, strateji, net getiri ve net getiri yüzdesi sekmeler arasında korunur. Koşum değişince sıfırlanır. Net tutar ile yüzde koşulları birlikte sağlanmalıdır. Her biri için >, >=, <, <= veya iki sınırı da içeren aralık seçilebilir. Yalnız kârlılar net tutara > 0 koşulunu uygular. Sayısal filtreler, metrik içermeyen atlanmış ve hatalı satırları eler.
- Sonuçlar ve Konsol sekmelerinde durum ve metin araması da uygulanır. Genel Bakış sıralaması her piyasadaki eşleşen hesaplardan oluşturulur. HeatMap her stratejiyi ayrı gösterir. Getiri Eğrileri, Karşılaştırma ve Metrik Karşılaştırma filtrelerden geçen seçimleri kullanır. Gizli seçimler filtre kaldırılınca geri gelir.
- Filtreler ilerleme kartlarını, canlı çalışanları ve Koşum Bilgisi içindeki profil ayarlarını değiştirmez. Sonuç satırları filtrelenir.

| Sayfa | İçerik |
|---|---|
| Genel Bakış | Tamamlanan / toplam, ilerleme yüzdesi, başarılı, atlanan, hatalı satırlar ve süre. Her seçili piyasa için ayrı tablo ve o piyasanın tüm sonuçlarına geçiş. İlk açılışta net PnL sırasıyla piyasa başına 10 başarılı sonuç gösterilir. Sınır 25, 50 veya 100 yapılabilir. Viop topluca seçilmişse tüm sözleşmeler birlikte, alt türler ayrı seçilmişse kendi tablolarında sıralanır. |
| Sonuçlar | Piyasa, sembol, periyot, strateji, tür, tarih aralığı, bar sayısı, net getiri, düşüş, işlem sayısı, komisyon ve son sinyal |
| Karşılaştırma | Seçilen sonuçların metrikleri ve farklı tarih aralıkları için uyarı |
| Getiri Eğrileri | Net ve brüt getiri, gerçek tarih ve saat ekseninde karşılaştırma |
| HeatMap | Seçilen strateji veya bileşke ve metrik için sembol × periyot. Eksik hücreler boş gösterilir. |
| Metrik Karşılaştırma | Seçilen sonuç ve metriklerin grafiksel karşılaştırması |
| Koşum Bilgisi | Etkin profiller, semboller, periyotlar ve veri aralıkları |
| Konsol | Canlı ilerleme ve hata kayıtları |

Tekrar çalıştırma güncel plan ve veri bilgileri eşleşirse yapılır. Seçilen satırın metrikleri doğrulanır. Tek hesap için inputs/binaries/singleTrader altına STB, Main için inputs/binaries/multipleTrader altına çocuklarla birlikte grup arşivi yazılır. Raporu aç bağlantısı Report Viewer içinde ilgili hesabı gösterir.

## Kabul kontrolleri

[ScannerTests](../../codes/tests/AlgoTrade.Tests/ScannerTests.cs) tekli koşum, betik, tekrar, devam, grup, eksik dosya ve keşif senaryolarını içerir. Sekiz test geçti. Normal grup ve Scanner karşılaştırılırken her çocuğun ExecutionMode değeri eşit olmalıdır. CurrentBarClose ve NextBarOpen ayrı ayrı sınandı. İşlem sayısı, net sonuç, komisyon ve düşüş eşleşti. Seri ve paralel sonuçlar ile kesintiden devam kontrol edildi. Canlı tarayıcıdan rapora geçiş ayrıca denenmelidir.

Aşağıdaki liste geniş kapsamlı kabul ölçütlerini tanımlar.

1. Tek strateji, tek sembol ve tek periyot ile [5] sonuçları aynı olmalı. İşlem girişleri, çıkışlar, komisyon, net getiri ve maksimum düşüş karşılaştırılmalı.
2. Sekiz kombinasyonda beklenen sonuç sayısı doğrulanmalı. Aynı stratejinin iki parametre grubu birbirini etkilememeli.
3. Consensus sonucu aynı profille [6] ile eşleşmeli. Both çocukları Independent ile eşleşmeli. Bir çocuğun filtrelenmesi veya devre dışı bırakılması sınanmalı.
4. İki keşif seçeneğinin dört birleşimi, eksik dosyalar ve farklı tarih aralıkları sınanmalı.
5. Seri, paralel ve kesilip sürdürülen koşumların kayıtları süreler dışında eşleşmeli. Viewer tekrarında kayıtlı metrikler yeniden doğrulanmalı.
