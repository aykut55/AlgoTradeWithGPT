# refProje ve AlgoTradeWithGPT

[Ana harita](README.md) · [AlgoTradeWithGPT'nin güncel tasarımı](../README.md)

22 Aralık 2026 tarihli karşılaştırma. Buradaki refProje davranışları mevcut uygulamaya özellik eklemez. Bir özelliğin bizde olup olmadığını kontrol ederken sağ sütundan başla.

| Konu | refProje | AlgoTradeWithGPT |
|---|---|---|
| Çözüm | .NET 8, üç uygulama ve iki kütüphane | .NET 10, Console, WinForms, Core ve LightweightCharts |
| Başlangıç | Console üst düzey kod, menü ve otomatik koşum | [Program.Main](../../../codes/AlgoTrade.Console/Program.cs) ayarları yükler, okuma modunu seçer ve grafik yaşam döngüsünü yönetir. |
| Ayarlar | 20 kök bölüm. ReadData ile AppSettings kardeş. TXT profilleri de kullanılır. | Tek AppSettings kökü. DataDirectories, ReadData ve ChartSettings burada bulunur. |
| Dosya seçimi | AppSettings.StockDataFile ve tarama senaryolarının kendi seçenekleri | SingleData mutlak yol kullanır. SingleSymbolSinglePeriod sembol ve periyottan dosya bulur. Aynı tekli okuma akışında birleşirler. |
| Çoklu veri | Tarayıcılar işlem veya sorgu koşumunu da yönetebilir. | SingleSymbolMultiPeriod, MultiSymbolSinglePeriod ve MultiSymbolMultiPeriod yüklenebilir. DefaultPeriod tek sembollü çoklu periyotta aktif seriyi belirler. |
| Veri sahipliği | AlgoTrader.SetData listeyi paylaşır. IndicatorManager kurucusu kopyalar. | [AlgoTrader](../../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) ve LoadedStockData bar listesini paylaşır, metadata kopyalanır. |
| Aktif veri | Okuyucunun mevcut listesi farklı çalışmalara bağlanabilir. | GetData() aktif seriyi, GetData(sembol, periyot) belirli seriyi seçer. ClearAllData sonrası dışarıda tutulan referanslar ayrıca değerlendirilir. |
| İşlem | Strateji, sorgu, emir, teyit, optimizasyon ve istatistik motorları var. | 28.12.2026 güncellemesi. SingleTrader, optimizasyon ve grafik üzerinden yeniden koşum destekleniyor. [MultipleTrader](../MultipleTrader.md) aynı serideki stratejileri Majority veya Net CSX ile birleştiriyor. [Geçiş incelemesi](../SingleTraderAnaliz.md). |
| Log | Console, Debug ve File hedefleri, paylaşılan veya ayrı yönetici | ConsoleSink, TraceSink, DebugSink, ErrorSink, LogSink. Kayıt tercihlerini Program.cs belirler. |
| Tarayıcı | Tek çalışmanın sütun kopyası, /frame ve /updates | [ChartFrame](../../../codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs) bellekteki seriyi sunar. /bars ile istenen sembol ve periyot okunur. Periyot değişimi yeniden analiz başlatmaz. |
| Python | Gömülü CPython, iki bağımsız grafik uygulaması, pythonnet ve ReplayRunner | ChartSettings içinde diğer sağlayıcıların ayar yerleri var. Uygulanan sağlayıcı LightweightCharts. Tarayıcı grafiği için Python gerekmez. |

## Aynı soruda iki farklı anlam

- **Bir sembolün bütün periyotlarını okumak** bizde SingleSymbolMultiPeriod seçimiyle ilgilidir. refProje'deki MultipleTrader adı aynı veride birden fazla karar üreticisini anlatır. Farklı periyotlarda koşum için TimeframeScanner ailesini incele.
- **Tekrar okuma** ile **tekrar analiz** ayrı işlerdir. CSV ve filtre aynı kaldığında mevcut barlar kullanılabilir. Strateji durumunun, emir geçmişinin ve gösterge önbelleğinin tekrar kullanım kararı ayrıca verilmelidir.
- **Grafiği güncelleme** refProje'de hedefe göre yeni frame, yeni paket veya komut anlamına gelebilir. Bizde periyot seçimi yüklü seriler arasında geçiş yapar.
- **Ayarı ezme** refProje'de ApplySingleTrader sonrasında RunMode atamasıyla görülebilir. Bizde bir koşuma özel okuma ayarının değiştirilmesi ile diskteki JSON'un değiştirilmesi ayrı işlemlerdir.

## Kaynak karşılaştırması yaparken

Önce ilgili [refProje sınıfını](Siniflar.md) ve onu gerçekten çağıran metodu bul. Sonra mevcut projedeki aynı işi yapan kodun veri tipini, sahipliğini, olaylarını ve temizleme sırasını karşılaştır. Özellikle `IndicatorManager` kurucusu ile `SetData` arasındaki farkı, tarih filtresinin hangi sınırı kullandığını ve grafik aktarım protokolünü kontrol et. Bu belge bir taşıma talimatı içermez.
