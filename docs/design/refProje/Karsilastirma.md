# refProje ve AlgoTradeWithGPT

[Ana harita](README.md) · [AlgoTradeWithGPT'nin güncel tasarımı](../README.md)

31 Aralık 2026 · refProje `d5ef151` ve yerel kaynakları · AlgoTradeWithGPT `60dd465`

[19 numaralı betiğin](NumaraliScriptler.md) 17’sinin ana işlevi mevcut. 04 için kısmi paket desteği var. 05 için DearPyGui görüntüleyicisi eksik. [28 numarasız dosyanın](ScriptKarsilastirma.md) 10’unda ana işlev, 14’ünde kısmi destek var. Üçünün hazır karşılığı yok, biri yorumlardan oluşuyor. Bu sayılar işlev kapsamını gösterir. İki uygulama bu inceleme sırasında çalıştırılmadı.

## İşlev ve uygulama farkları

| Konu | refProje | AlgoTradeWithGPT |
|---|---|---|
| Çözüm | .NET 8, üç uygulama ve iki kütüphane | .NET 10, Console, WinForms, Bridge, Core, LightweightCharts, ReportViewer ve test projesi |
| Başlangıç | Console üst düzey kod, menü ve otomatik koşum | [Program.Main](../../../codes/AlgoTrade.Console/Program.cs) ayarları yükler, okuma modunu seçer ve grafik yaşam döngüsünü yönetir. |
| Ayarlar | 20 kök bölüm. ReadData ile AppSettings kardeş. TXT profilleri de kullanılır. | Tek AppSettings kökü. DataDirectories ve ReadData ile diğer JSON profillerine bağlantılar bu bölümden yönetilir. |
| Dosya seçimi | AppSettings.StockDataFile ve tarama senaryolarının kendi seçenekleri | SingleData mutlak yol kullanır. SingleSymbolSinglePeriod sembol ve periyottan dosya bulur. Aynı tekli okuma akışında birleşirler. |
| Çoklu veri | Tarayıcılar işlem veya sorgu koşumunu da yönetebilir. | SingleSymbolMultiPeriod, MultiSymbolSinglePeriod ve MultiSymbolMultiPeriod yüklenebilir. DefaultPeriod tek sembollü çoklu periyotta aktif seriyi belirler. |
| Veri sahipliği | AlgoTrader.SetData listeyi paylaşır. IndicatorManager kurucusu kopyalar. | [AlgoTrader](../../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) ve LoadedStockData bar listesini paylaşır, metadata kopyalanır. |
| Aktif veri | Okuyucunun mevcut listesi farklı çalışmalara bağlanabilir. | GetData() aktif seriyi, GetData(sembol, periyot) belirli seriyi seçer. ClearAllData sonrası dışarıda tutulan referanslar ayrıca değerlendirilir. |
| İşlem | Strateji, sorgu, emir, teyit, optimizasyon ve istatistik motorları var. | SingleTrader, optimizasyon ve grafik üzerinden yeniden koşum destekleniyor. [MultipleTrader](../MultipleTrader.md) aynı serideki stratejileri Majority veya Net CSX ile birleştiriyor. [Geçiş incelemesi](../SingleTraderAnaliz.md). |
| Log | Console, Debug ve File hedefleri, paylaşılan veya ayrı yönetici | ConsoleSink, TraceSink, DebugSink, ErrorSink, LogSink. Kayıt tercihlerini Program.cs belirler. |
| Tarayıcı | Tek çalışmanın sütun kopyası, /frame ve /updates | [ChartFrame](../../../codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs) bellekteki seriyi sunar. /bars ile istenen sembol ve periyot okunur. Periyot değişimi yeniden analiz başlatmaz. |
| Python | Gömülü CPython, iki bağımsız grafik uygulaması, pythonnet ve ReplayRunner | ChartSettings içinde diğer sağlayıcıların ayar yerleri var. Uygulanan sağlayıcı LightweightCharts. Tarayıcı grafiği için Python gerekmez. |

## Motor, grafik ve araştırma araçları

| Konu | refProje | AlgoTradeWithGPT |
|---|---|---|
| Stratejiler | [Strategies](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies) alt dizinlerinde Replay dahil 33 C# stratejisi | [35 CSX](../../../codes/inputs/scripts/strategies) içinde 33 adın tamamı, ayrıca SimpleStrategy ve SuperTrendStrategy var. Replay dışındaki 34 strateji için sorgu bulunuyor. |
| Göstergeler | [Indicators](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators) altında yardımcı dosyalar dahil 53 C# dosyası | Aynı 53 dosya adı ve [IndicatorRegistry](../../../codes/src/AlgoTrade.Core/Trading/Indicators/IndicatorRegistry.cs) var. Dosya sayısından formül eşitliği çıkarılamaz. |
| Sorgu | [SimpleQuery](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/SimpleQuery.cs#L63) varsayılan SMA 8/200 ile Choice 0 için son bardaki ilişkiyi +1 veya −1 olarak döndürür. | [SimpleQuery](../../../codes/inputs/scripts/queries/simpleQueries/SimpleQuery.csx) varsayılan [EMA 20/50](../../../codes/inputs/configs/appConfig/QueryConfig.json) ve mod 0 ile kesişme arar. Yön sürebilir, o barda yeni eşleşme olmayabilir. |
| Karma çalışma | 01 ve 02 içinde TradeAndQuery seçilebilir. | [11 ve 12](../Query.md) içinde StrategyAndQuery seçilir. 12 ile çocuk veya ana hesap izlenir. Gözlemciler bileşke oylamasına katılmaz. |
| Strateji ve sorgu taraması | [Altışar ayrı tarama yolu](Senaryolar.md#on-iki-tarama-yolu) ve ayrı ayarlar | [14] / CSX 09 ve [17] / CSX 10 ile tek veya çoklu seçim, paralellik, devam ve Viewer. 08–13 için bileşke karşılaştırmasında Consensus veya Both seçilir. 14–19 için sorgu başına satır Independent ile alınır. |
| Giriş teyidi | [ConfirmingSingleTrader](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs#L181) sinyal hesabının yönü ve kapanışı kullanır. | [10] ve [13] sanal hesabın gerçekleşen girişini izler. [Çoklu teyitte](../MultipleTrader.md) bileşke sonrası ana hesap izlenir. Karar ve gerçekleşme farklı barlara düşebilir. |
| Açık pozisyonun K/Z eşiği | [ApplyEquityCurveFilter](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L2320) mevcut pozisyonun KarZararFiyat veya KarZararFiyatYuzde değerini izler. [ResolveFilterDecisions](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L2520) izin yoksa AL/SAT sinyalini siler. | [ConfirmationStrategy](../../../codes/src/AlgoTrade.Core/Trading/Strategies/ConfirmationStrategy.cs#L128) sanal hesabın pozisyonunu izleyip eşik sağlandığında ayrı hesaba giriş komutu verir. Eşik mantığı örtüşür. Hesaplar ve emir akışı farklıdır. |
| İşlem geçmişi ve metrikler | Yerel [TradeHistory](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.TradeHistory.cs) ve [Metrics](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.Metrics.cs) dosyaları çalışma dizininde mevcut. İkisi de referans commitine dahil değil. | [SingleTrader](../../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) işlem geçmişini ve metrikleri tutar. [Raporlar](../../../codes/src/AlgoTrade.Core/Trading/Reports/SingleTraderReport.cs) TXT/CSV sunar. Formül ve çıktı sütunlarının tamamı karşılaştırılmadı. |
| Optimizasyon | 03 tekli strateji tarar. 19 betikte ayrı teyit optimizasyonu yok. | [03, 07 ve 08](../Optimization.md) strateji, tekli teyit ve çoklu teyit tarar. 07 ve 08 sabit sanal stratejiyle teyit parametrelerini değiştirir. |
| Tekrar oynatma | ReplaySignalStrategy ile çevrimdışı Python grafik oynatma listesi ayrı akışlardır. | [ReplaySignalStrategy](../ReplaySignalStrategy.md) CSV, bellek ve STB kararlarını okur. [9m] ile [STB listeleri](../ReplayPlaylist.md) aynı grafikte karşılaştırılır. Python paketleriyle dosya uyumluluğu yok. |
| Köprü ve grafik | [csharpBridge](../../../../AlgoTrade/inputs/scripts/csharpBridge) yedi aşamayı yönetir. Python çizicileri ve paket akışı mevcut. | [CSharpBridge](../CSharpBridge.md) Python, C++ ve Lua ile çift yönlü örnekler sunar. WebChart üzerinden CSX ile kapanış okunur, seri ve işaret eklenir. [9b] ve [9c] henüz çalışmıyor. |

### EquityCurveFilter ve Entry Confirmation

refProje’de adında EquityCurve geçen bu metot birikimli hesap eğrisini kullanmaz. LONG ve SHORT için [yönlü fiyat farkı](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L1713) veya yüzdesi değerlendirilir. Tutar hesabında miktar da kullanılır. İki projede tetikleyici seçenekleri ProfitOnly, LossOnly ve Both olarak adlandırılır. Örneğin %0,75 zarar için referanstaki negatif zarar sınırı bizde LossConfirmationThreshold altında pozitif 0.75 olarak girilir.

Referansta giriş izni mevcut hesapta kontrol edilir. Bizde eşik sağlandığında sanal pozisyon izlenmeye devam eder ve gerçek hesap kendi gerçekleşme fiyatını alır. Eşiklerin benzemesi iki motorun aynı barda aynı işlemi yapacağı anlamına gelmez. [Eşik testlerinde](../../../codes/tests/AlgoTrade.Tests/ConfirmationParityTests.cs) refProje kaynak kodundaki karar denklemleri bağımsız hesaplandı. Üç tetikleyici, iki yön, iki birim ve dokuz fiyat ile 108 sonuç eşleşti. Örnek giriş 200, miktar 2, kâr eşiği %0,75 veya 3 birim, zarar eşiği %0,50 veya 2 birimdir. Bu karşılaştırma refProje uygulamasını çalıştırmaz.

| Ayrım | refProje | AlgoTradeWithGPT |
|---|---|---|
| Pozisyon kapalı | ApplyEquityCurveFilter teyit durumunu temizleyip döner. ResolveFilterDecisions izin yoksa AL/SAT komutunu temizler. | Sanal hesap stratejiye göre pozisyon açar. Teyit hesabı kaynak pozisyonunu bekler. |
| Eşik geçildi | İşlem izni işaretlenir. Eşik kontrolü tek başına yeni giriş emri üretmez. | Aynı sanal işlem için en fazla bir yeni giriş komutu üretilir. |
| Eşik sonrası | Karar, hesabın diğer zaman ve işlem filtreleriyle birleştirilir. | Gerçek hesap kendi emir zamanını ve işlem kurallarını uygular. |

Ek dört senaryoda 100 girişli sanal AL için 99,25 ve SAT için 100,75 kapanışlarında LossOnly sınırı sınandı. Sanal pozisyon 1 numaralı barda açılır. NextBarOpen ile ilk karar 1, gerçekleşme 2 numaralı bardadır. CurrentBarClose giriş barını atlar, karar ve gerçekleşme 2 numaralı bardadır. Sanal pozisyon 4 numaralı barda kapandığında gerçek hesabın çıkışı sırasıyla 5 ve 4 numaralı bardadır. Aynı eşik tekrar sağlandığında ikinci giriş üretilmedi.

**Karar.** Mevcut giriş teyidi açık pozisyonun kâr veya zararına göre giriş ihtiyacını karşılıyor. İkinci bir filtre eklenmedi. Birikimli hesap eğrisine dayalı işlem izni ayrı bir ihtiyaçtır. İki projenin tam işlem geçmişlerinin aynı olduğu doğrulanmadı.

## Karşılaştırma nasıl doğrulanmalı?

- **Aynı projede regresyon** için [sabit BIST ve VİOP kesitleri](../MarketRegression.md) ve beklenen sonuçlar eklendi. CopyRealData artık sabit VİOP örneğinin ilk 512 barını kullanır.
- **İki proje arasında** önce sembol, periyot, bar zamanı, ısınma, komisyon, sözleşme çarpanı, başlangıç sermayesi ve emir zamanı eşitlenmeli. İlk farkı bulmak için ham yön, karar, gerçekleşme ve kapanmış işlemler sırasıyla karşılaştırılmalı. SimpleQuery için son durum ile kesişme farklı ölçümlerdir.
- **Öncelik** olarak özsermaye filtresinin kapalı olduğu temel koşum seçilebilir. Filtrenin etkisi ayrı senaryoda ölçülebilir. Bunlar test önerileridir.

## Aynı soruda iki farklı anlam

- **Bir sembolün bütün periyotlarını okumak** bizde SingleSymbolMultiPeriod seçimiyle ilgilidir. refProje'deki MultipleTrader adı aynı veride birden fazla karar üreticisini anlatır. Farklı periyotlarda koşum için TimeframeScanner ailesini incele.
- **Tekrar okuma** ile **tekrar analiz** ayrı işlerdir. CSV ve filtre aynı kaldığında mevcut barlar kullanılabilir. Strateji durumunun, emir geçmişinin ve gösterge önbelleğinin tekrar kullanım kararı ayrıca verilmelidir.
- **Grafiği güncelleme** refProje'de hedefe göre yeni frame, yeni paket veya komut anlamına gelebilir. Bizde periyot seçimi yüklü seriler arasında geçiş yapar.
- **Ayarı ezme** refProje'de ApplySingleTrader sonrasında RunMode atamasıyla görülebilir. Bizde bir koşuma özel okuma ayarının değiştirilmesi ile diskteki JSON'un değiştirilmesi ayrı işlemlerdir.

## Kaynak karşılaştırması yaparken

Önce ilgili [refProje sınıfını](Siniflar.md) ve onu gerçekten çağıran metodu bul. Sonra mevcut projedeki aynı işi yapan kodun veri tipini, sahipliğini, olaylarını ve temizleme sırasını karşılaştır. Özellikle `IndicatorManager` kurucusu ile `SetData` arasındaki farkı, tarih filtresinin hangi sınırı kullandığını ve grafik aktarım protokolünü kontrol et. Bu belge bir taşıma talimatı içermez.
