# Oturum notu — 22 Aralık 2026

## Mola öncesi durum

22 Aralık 2026, 14.45. Son commit `d590eb8`. Bu not güncellenmeden önce çalışma ağacı temizdi. Bekleyen kod talebi yok. Commitleri her zaman kullanıcı atar.

- Güncel ayarlarda `VIP-X030-T` için 12 periyot yükleniyor. `DefaultPeriod` değeri `05`, grafik açık, filigran kapalı.
- Son Release derlemesi başarılıydı. Tarayıcıda 12 periyot etkin ve başlangıçta `05` seçiliydi. `60` ile yükleme başarılı oldu, listede bulunmayan `99` reddedildi. Mola öncesinde testler tekrarlanmadı.
- Grafikte periyot değişikliğinin analizi yeniden tetiklemesi ileride ele alınacak. Navigasyon değişiklikleri beklemede.

## Kaldığımız yer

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
