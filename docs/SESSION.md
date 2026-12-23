# Oturum notu — 23 Aralık 2026

## Sonraki oturum

1. Statistics ile devam edilecek. Önce [refProje haritasını](design/refProje/README.md) ve ilgili bölümleri incele.
2. Performances ele alınacak.
3. Ardından StopLoss ve TakeProfit üzerinde çalışılacak.

## Sonraki oturumda görüşülecek işlem filtresi

Kullanıcı Al ve Sat sinyallerinin işleme dönüşmesine izin veren veya bunu engelleyen bir filtre istiyor. Statistics, Performances ve ardından StopLoss ile TakeProfit sırası korunacak. Filtre de aynı oturumda ele alınacak.

- Yeni pozisyon yalnızca izin verilen günlerde ve belirlenen saat aralığında açılabilsin. Günler, saatler ve sınırların dahil olup olmadığı henüz seçilmedi.
- Analiz amacıyla seans sonunda açık pozisyonu kapatma ayrı bir seçenek olsun.
- Tasarım önerisi olarak stratejinin ham sinyalini, izin kararını ve engelleme gerekçesini ayrı izle. Ters sinyalde mevcut pozisyonu kapatma ve tersine yeni pozisyon açma izinlerini ayrı değerlendir. Koruyucu çıkışların giriş filtresinden etkilenmemesini görüş.
- NextBarOpen için gerçekleşme saatini ve CSV bar zamanının anlamını kontrol et. Seans sonunu veri kesitinin son barından ayır. Gün sonu kapanışında aynı barda tekrar girişin engellenmesi ve TradeHistory için EndOfSession gerekçesi önerildi.

Bu başlıklarda henüz uygulama kodu değiştirilmedi.

## Güncel durum

Son commit `ab5d52d`. SingleTrader, TradeHistory, TraderLists ve TraderValidator uygulandı. [İşlem motoru](design/Trader.md) ve [liste hesapları](design/TraderLists.md) güncellendi. Net ve brüt Equity aynı Return panellerinde ayrı gösterge satırlarıyla sunuluyor. Tutarlar varsayılan olarak açık, yüzdeler gizli. Son grafik düzeni görsel olarak doğrulanmadı.

- VIP-X030-T, SingleSymbolSinglePeriod, 05, bir trader, CurrentBarClose, kayma kapalı, grafik açık. SimpleStrategy EMA 20/50 ve firstSignalBarIndex 565800 kullanıyor.
- Release derlemesi başarılı. Kullanıcının 567.983 barlık koşumunda 35 kapanan işlem ve bir açık Long kaydedildi. TraderValidator hata bildirmedi. Bağımsız CSV hesabında 36 pozisyon değişiminde fark bulunmadı. Net getiri 2.300 TL, net özsermaye 102.300 TL. Diğer kontrat sayıları, kayma ve NextBarOpen ayrıca doğrulanacak.
- Bu oturum notu ve `codes/inputs/configs/appConfig/refProje-AppConfigs.zip` commit dışında. ZIP içinde kaynakla birebir karşılaştırılan 14 piyasa profili saklanıyor. Kullanıcı isteyene kadar açma. Commitleri kullanıcı atar.

## Önceki grafik çalışmaları — 22 Aralık 2026

CSV okuma sonrasında grafik gösterimi eklendi. `AppSettings.ChartSettings.Enabled` değeri `0` ise yalnızca veri okunur, `1` ise grafik de açılır. Güncel seçim için JSON dosyasına bak. `Provider` seçimi `LightweightCharts`. `Charts` altında diğer iki motorun ayar bölümleri ayrıldı. OHLC yanına Filigran düğmesi eklendi. Filigran varsayılan olarak gizlidir. Açıldığında fiyat panelinin ortasında sembol ve periyot gösterilir. Yeni oturumda önce [çalışma kurallarını](../AGENTS.md), [mimariyi](design/README.md) ve güncel Git durumunu kontrol et.

Grafikte 12 standart periyot görünür. Seçili sembol için yalnızca bellekte bulunan periyotlar etkinleşir. İleride arayüz İngilizce olacak. Filigran için İngilizce terim `Watermark`.

Varsayılan seçim `SingleSymbolMultiPeriod`, filtre `All`. `Symbol` tek elemanlı dizi. `DefaultPeriod` başlangıçta hem aktif seriyi hem grafik periyodunu belirler. İleride grafikte periyot değiştirilince ilgili seri etkinleştirilecek ve analiz yeniden çalıştırılacak. Önceki denemelerde farklı seçimler kullanıldı. Güncel değer için [AppConfig.json](../codes/inputs/configs/appConfig/AppConfig.json) içindeki `AppSettings.ReadData.ReadMode` alanına bak.

## Konsol menüsü

[Menü ve grafik yönetimi](design/README.md) ayrıldı. Program.cs içindeki RunMenu seçimleri işlemlere bağlar. MenuManager yalnızca seçimi alır. Program.Data.cs okuma çağrılarını ve olayları içerir. Grafikler ChartManager üzerinden açılır. İlk menü 5 saniye sonunda 5 seçeneğini çalıştırıyor. RunSingleTrader içinde GetSingleTrader(idx) ile atamalar yapılır. Program.RunTraders() içinde Reset(), Init(), Run() ve finally içinde Terminate() ayrı çağrılır. TraderManager her barı tüm kayıtlı nesnelere iletir. StrategyManager seçili CSX kodunu derler. İlk Init çağrısından önce tüm trader nesnelerine ortak veri, ayrı TradeParams ve ayrı strateji atanır. SingleTrader sinyalleri sayar. Beş trader ve iki koşumda bağımsız durum doğrulandı. Release derlemesi ve ayrı kopyada tekli, çoklu okuma, sayaç, Esc, menüden grafik açma ve grafiksiz koşum denendi.

## Okuma akışı

[Program.cs](../codes/AlgoTrade.Console/Program.cs) içinde `LoadConfig()` ile alınan `AppConfig`, `new AlgoTrader(appConfig)` çağrısına verilir. Her modun kendi filtreleri vardır.

| ReadMode | Ayar grubu | Dosya seçimi | Son testte okunan CSV |
| --- | --- | --- | --- |
| SingleData | ReadSingleData | StockDataFile tam yolu, tarama yok | 1 |
| SingleSymbolSinglePeriod | ReadSingleData | VIP-X030-T ve 05, CsvFilesDir altında arama | 1 |
| SingleSymbolMultiPeriod | ReadMultipleData | VIP-X030-T, 12 periyot | 12 |
| MultiSymbolSinglePeriod | ReadMultipleData | 3 sembol, 05 | 3 |
| MultiSymbolMultiPeriod | ReadMultipleData | 3 sembol, 12 periyot | 36 |

- İlk iki mod `ReadSingleData()` kullanır. [GetSingleDataSettings()](../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs) tam yol ayarlarını döndürür veya `ScanFiles()` ile dosyayı bulup `ForFile()` çağırır. İki durumda da `ReadSingleData(ReadDataSettings settings)` hazır dosya yolu ve filtreler alır.
- Diğer üç mod `ReadMultipleData()` kullanır. `GetData()` aktif veriye, `GetData(sembol, periyot)` saklanan seriye erişir. Gereksiz liste kopyaları oluşturma. Tek seferlik akışta finally ile temizlenir. Menüde veriler yeni okumaya veya kapanışa kadar saklanır.

## Doğrulama ve açık işler

- Son derlemede hata veya uyarı yoktu. Geçici kopyada beş mod da çıkış kodu 0 ile tamamlandı. Ayrı filtre denemesinde VIP-X030-T için FirstN ile 17, THYAO için LastN ile 23 bar okundu. Bunlar test değerleridir.
- [Grafik projesi](../codes/src/AlgoTrade.LightweightCharts) 26'nın grafik ve çizim kütüphanelerini 15'in arayüzüyle birleştirir. Console grafik açıkken Enter bekler. AppSettings.RunMode şu anda Interactive. Automatic modunda da grafik ayarı geçerlidir. Etkileşimsiz testler için ayrı kopyada RunMode değerini Automatic, ChartSettings.Enabled değerini 0 yap. Çalışma ve grafik ayarları yalnızca JSON üzerinden seçilir. LightweightCharts.OpenBrowser değeri 1 iken tarayıcı açılır.
- Tarayıcı testinde tek dosya 05, sembolle arama 60 ve çoklu modda 12 periyot doğrulandı. 86 araç menüde bulundu. Trend çizgisinin çizilmesi, periyotlar arasında korunması ve silinmesi denendi.
- Yeni oturumda `git status --short` ve `git diff` ile güncel durumu incele. AppConfig.json üzerindeki kullanıcı değişikliklerini koru. Commit kullanıcıya ait.
- Trader, SingleTrader, MultipleTrader sınıf iskeletleri ve AlgoTrader.TraderManager eklendi. C# indikatörleri kopyalandı. [İşlem motoru kararlarını](design/Trader.md) oku. Hizalı log sütunları [yapılacaklar listesinde](design/TODO.md). Kullanıcı istemeden bu işlere başlama.
