# Oturum notu — 24 Aralık 2026

- Son çalışma SimpleStrategy için Parametreler penceresi. Türler, periyotlar ve ilk sinyal barı düzenlenir. API testi VIP 05 ilk 10.000 gerçek barda 8500 öncesinde pozisyon açılmadığını doğruladı. Geçici Chrome testinde kayıtlı yanıtlarla iptal, varsayılanlar, doğrulama, gönderim, yeniden açma ve zoom kontrol edildi. Önceki çalışmalar 8877d61 ve 985f903 ile commit edilmiş. Parametre menüsü commit edilmedi.
- Önceki çalışma grafikten SimpleStrategy koşumunu yenileme. Gösterge ayarları önizleme yapar. Çalıştır iki ortalamayı ayrı ayrı kullanır. Sonuç yalnız açık grafiktedir. Raporlar ve JSON otomatik değişmez. Menü 5 ve aktif VIP ayarı korundu. AppConfig içinde kullanıcı GLD ve SLV için StockDataFile5/6 ekledi.
- Sabit lot yeterli. Pyramiding ve parçalı kapanış ileride ele alınabilir. Sermaye ve teminat ile risk bazlı miktar henüz kararlaştırılmadı. Sonraki gündem koşum karşılaştırmasını değerlendirmek ve SingleTrader yaşam döngüsünü incelemek.
- GLD ons altın ve SLV ons gümüş FxMetal grubuna alındı. Gerçek KIYM 05 verisinde 0,01 lot ve sıfır komisyonla GLD 513869 bar ve 10300 kapanış, SLV 508300 bar ve 10352 kapanış doğrulandı. GLD çarpanı kullanıcının fiyat hareketi örneğine göre 100 oldu. Short 3024,92 → 3034,92 net -10 USD. FxMetal XAGUSD ve SLV çarpanı kullanıcı örneklerine göre 5000 olarak ayarlandı. 0,01 lot masrafsız Short varsayımıyla 42,499 → 42,513 için -0,70 USD, 42,500 → 42,474 için +1,30 USD hesaplanır.
- Release ve ayrı kopyada VIP 05 10000 bar ile /rerun doğrulandı. Aynı parametreler aynı sütunları üretti. SMA 7 ve WMA 18 ile sinyaller değişti. Geçersiz seçim reddedildi. Chrome kontrolünde kayıtlı sunucu yanıtlarıyla düğme ve zoom kontrol edildi. Tüm 2 milyon barla etkileşimli test yapılmadı.
- Ana proje AlgoTradeWithGPT, Fresh kullanılmayacak. Commit kullanıcıda.

## Arşiv — 23 Aralık 2026

## Güncel durum ve kararlar

- Yalnızca D:\Aykut\Projects\AlgoTradeWithGPT üzerinde çalış. Fresh klasörüne dokunma. Commitleri kullanıcı atıyor.
- Kullanıcı mevcut kapsamda indikatörleri, stratejiyi, parametreleri, logları ve grafiği tamam kabul etti. İstatistikler, performans, metrikler, çıkış kuralları ve işlem filtreleri de uygulandı.
- main dalında son commit 2f26014. Kapanış notundan önce çalışma ağacı temizdi. Oturum notu ve güncel TODO commit edilmedi.
- Menü 5 için Interactive, SingleData, VIP-X030-T 01, FilterMode All, SimpleStrategy EMA 20/50, FirstSignalBarIndex 0, TradeParamsConfig Id 1 (OnlyBuySell), MarketConfig Auto, LightweightCharts açık.
- SimpleStrategy parametre doğrulaması Init öncesinde çalışıyor. GetPlotIndicators serileri son panelde Strateji Göstergeleri · SimpleStrategy başlığı altında ayrı satırlarda gösteriliyor. Grafik düzenlemeleri yalnızca önizlemeyi etkiliyor. Özgün serilere dönüş var.

## Sonraki oturum

1. [TODO](design/TODO.md) içindeki ilk iş grafikten yeniden koşum. Önce Strateji Göstergeleri başlığındaki Çalıştır düğmesi, ardından aynı akışı kullanan dinamik strateji menüsü planlandı. strategyMAParameters() seçimleri okuyor. Grafikteki iki bağımsız türün tek MaType ile eşleştirilmesi henüz çözülmedi. Yeniden çalıştırma uygulanmadı.
2. Kullanıcıya sabit lot yeterli. Pyramiding aktif plandan çıkarıldı. Mevcut Fixed ve PyramidingEnabled=false ayarları korundu. Risk bazlı miktar gündemde yok. Sermaye ve teminatı ortak portföy aşamasında değerlendirme önerildi.
3. MultipleTrader ve optimizasyon döngüleri açık. XAUUSD gerçek veri ve sözleşme koşulları kullanıcıdan gelince test edilecek. Sentetik veri üretme. Diğer piyasa işleri TODO içinde.

## Son kontroller

Release derlemesi 0 hata ve 0 uyarı. Ayrı kopyada VIP-X030-T 05 ilk 10.000 gerçek bar ile EMA, SMA ve WMA 9/21 için 60.000 değer grafik aktarımında eşleşti. Geçersiz periyotlar ve SingleTrader.Reset kontrol edildi. İzole Chrome testinde başlık, ayrı satırlar, görünürlük, tür, periyot, renk, kalınlık ve sıfırlama doğrulandı. Ana uygulama bu son grafik kontrolünde çalıştırılmadı. Grafikten yeniden koşum ve optimizasyon test edilmedi.

---

## Arşiv — aşağıdaki notlar önceki durumu gösterir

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
