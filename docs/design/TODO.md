# Yapılacaklar

## Güncel durum — 01.01.2027

### Doğrulama ve önerilen geliştirmeler

- [x] CHANGELOG.md dört yeni kayıtla 744cf2d dahil 71 commit'e güncellendi.
- [ ] Strategy Scanner Viewer canlı taramadan arşiv seçimine ve tekrar koşumuna geçişi doğrula.
- [ ] Harici gösterge paketlerinin lisanslarını, bildirimlerini ve çevrimdışı dağıtım gereksinimlerini incele.
- [ ] Data Quality Analyzer ile boşlukları, yinelenen zamanları, fiyat anomalilerini ve OHLC tutarlılığını denetle.
- [ ] Strategy Validation ile gelecek veri kullanımını, geçmiş sinyallerin değişmesini ve tekrar koşum tutarlılığını sına.
- [ ] Strategy Lab ile strateji seçimi, ayarlar ve çalıştırmayı tek ekranda birleştir.
- [ ] Configuration Editor ile JSON profillerini doğrulayarak düzenleme olanağı sağla.
- [ ] Run History Manager ile koşumları merkezi bir ekrandan inceleme ve yönetme olanağı sağla.

### Tamamlanan işler

- [x] Dört C# paketi ile ortak EMA ve SMA betikleri, çevrimdışı paket deposu, [karşılaştırma](IndicatorComparison.md) ve [parametreler](IndicatorParameters.md).
- [x] [CSX araçları](ScriptTools.md) ile CSharpBridge adımları, tanılama, üç özel bileşke kuralı, toplu STB ve Replay listesi düzenleme.
- [x] [CSX 14 ve 16 doğrulamaları](ScriptTools.md#kabul-kontrolleri) tamamlandı. Canlı grafik 512 barda incelendi. İki STB için 2.050.990 barda süre, bellek ve disk kullanımı ölçüldü.


[Script karşılaştırması](refProje/ScriptKarsilastirma.md) · [Menü ve betik eşlemesi](refProje/NumaraliScriptler.md) · [Koşum betikleri](RunScripts.md)

### Portföy ve analiz öncelikleri

1. [x] [PortfolioTrader](PortfolioTrader.md) ilk sürümü. Ortak TRY bakiyesi, kronolojik açılış ve kapanış, SingleTrader ve MultipleTrader, limitler, arşiv, [18]–[18b], CSX 13, Viewer ve testler.
2. [x] [Strategy Comparison Viewer](StrategyComparison.md) için [9n], STB seçimi, ortak günler, performans grafikleri, referans farkları, parametreler ve CSV eklendi.
3. [x] [Parameter Stability Analysis](Optimization.md#parametre-kararlılığı) ile üç optimizasyon ekranına tek parametreli komşuluk, bozulma ölçümü, sıralama ve CSV eklendi.
4. [x] [Benchmark Comparison](StrategyComparison.md#benchmark-comparison) ile BIST 100, BIST 30 ve al-tut getirileri, strateji farkı, düşüş ve CSV eklendi.
5. [x] [Monte Carlo Simulation](StrategyComparison.md#monte-carlo-simulation) ile kapalı işlem sırasının düşüşe etkisi, yüzdelikler ve eşik oranları eklendi.
6. [x] [Correlation Matrix](StrategyComparison.md#correlation-matrix) ile sembol ve strateji getirilerinin ortak günlerdeki korelasyonları gösterildi.
7. [x] [Walk-Forward Optimization](WalkForward.md) ve örneklem dışı değerlendirme standart ve teyitli tekli ve çoklu hesaplar için [19]–[19c] üzerinden eklendi. Paralel çalışma ve yarım koşuma devam doğrulandı.
8. [x] [Market Regime Analysis](StrategyComparison.md#trade-explorer) ile işlem girişinden önceki trend, yatay ve oynak dönemler ayrıldı.
9. [x] [Trade Explorer](StrategyComparison.md#trade-explorer) için işlem geçmişine doğrudan bağlantı ve ek filtreler eklendi.
10. [x] [Scenario Testing](StrategyComparison.md#trade-explorer) ile filtrelenen işlemlerde komisyon ve ek kayma etkisi karşılaştırıldı.

### Replay, teyit ve regresyon

1. [x] [Çevrimdışı Replay oynatma listeleri](ReplayPlaylist.md) için [9m] eklendi. STB seçimi, karşılaştırma ve listeyi yeniden açma destekleniyor. Python çizicileri ertelenmiş durumda.
2. [x] [EquityCurveFilter ve Entry Confirmation](refProje/Karsilastirma.md#equitycurvefilter-ve-entry-confirmation) için eşik denklemleri karşılaştırıldı. AL ve SAT emir zamanları örnek işlemlerle sınandı. Yeni bir filtre eklenmedi.
3. [x] [Kalıcı regresyon testleri](MarketRegression.md) için THYAO 05 ve VIP-X030-T 01 kesitleri, beklenen sonuçlar ve ilk fark raporu eklendi.

### Önceki çalışma kapsamı

1. Query ve Query Scanner
2. ReplaySignalStrategy için STB üzerinden sinyal okuma
3. CSharpBridge ile grafiğe seri ve işaret ekleme

### Entry Confirmation — tamamlanan işler

- [x] [10] ve [13] ile tekli ve çoklu teyit koşumları, grafik, arşiv ve rapor seçenekleri eklendi. Çoklu teyit, bileşke sonrası MainTrader hesabında gerçekleşen pozisyonu izliyor.
- [x] Grafik açıldıktan sonra arşiv ve rapor yazımı arka plana alındı. Dosya adı, ilerleme, boyut ve süre konsola eklendi.
- [x] [10d]–[10g] ve [13d]–[13g] için ayrı optimizasyon profilleri, sonuç dizinleri, Auto, New, Continue ve Viewer desteği sağlandı.
- [x] [8] menüsünden [07 ve 08](RunScripts.md#teyitli-optimizasyon-betikleri) çalıştırıldı. Menüde başlatılan taramanın betikten sürdürülebildiği doğrulandı.
- [x] Viewer üzerinden aday tekrarlandı. [Normal koşumla karşılaştırmada](Optimization.md#menü-ve-betik-doğrulaması--30122026) 2.040.966 barda 1 ve 82 numaralı adayların 12 metriği eşleşti. Aday 1 için 7.554 işlemin giriş ve çıkışları da eşleşti. İlgili 7 test geçti.

**Kapsam kararları.** Çoklu teyit optimizasyonunda çocuk stratejiler ve bileşke sabit tutuluyor. Genel MultipleTraderOptimizer şimdilik kapsam dışında. MaxWaitMinutes ayarlanabiliyor. Bekleme süresi optimizasyonunda yalnız MaxWaitBars taranıyor.

### Strategy Scanner — motor karşılaştırması yapıldı

- [x] [14]–[14c] ve [8] → 09 ile [Strategy Scanner ve Viewer](StrategyScanner.md) eklendi. refProje 08–13 için tekli ve çoklu strateji, sembol ve periyot kombinasyonları aynı döngüde çalışır.
- [x] Independent, Consensus ve Both, keşif, paralel çalışma, arşiv, devam, karşılaştırma ve seçilen hesabın tekrar çalıştırılması eklendi.
- [x] Piyasa listesi, tüm piyasalar, ortak sembol ve periyot ayarları ile piyasa bazlı Overrides eklendi. Tek piyasa biçimi korundu. ExcludeSymbols ve ExcludeTimeFrames ile ortak veya piyasa bazında eleme yapılabilir.
- [x] Aynı emir zamanı ile tekli ve bileşke sonuçları karşılaştırıldı. Kesinti, devam, arşiv, paralel çalışma ve hesap tekrarı test edildi.
- [x] [Canlı Viewer kontrolünde](QueryAcceptance.md) arşiv satırından tekrar koşum, STB seçimi ve Report Viewer bağlantısı doğrulandı.

### Query ve Query Scanner — katalog ve arşiv

- [x] [Tekli ve çoklu sorgu](Query.md), SimpleQuery, SuperTrendQuery, SimpleMostQuery, menü [15]–[16a], CSX 11 ve 12 eklendi.
- [x] [16g] Query Report Viewer, tekli ve çoklu koşum özeti, arşiv seçimi, yön ve tarih filtreleri eklendi.
- [x] [17]–[17c], CSX 10, tarama profilleri, arşiv ve ilk Query Scanner Viewer eklendi.
- [x] [QueryTests](../../codes/tests/AlgoTrade.Tests/QueryTests.cs), devam ve CSX 10–12 kontrolleri çalıştırıldı. [15b–d] ve [16b–d], OHLC, tekrar, karşılaştırma ve ısı haritası eklendi.
- [x] 31 yeni eşlemeyle 34 sorguya ulaşıldı. v1 ham yönleri örnek veride karşılaştırıldı.
- [x] [Profil ve filtre karşılaştırmasında](QueryAcceptance.md) 34 sorgunun iki sürümü THYAO ve VIP-X030-T üzerinde sınandı. Sinyal zamanındaki açılış ve kapanış ayrımı kaydedildi.
- [x] Query Scanner canlı satırları, arşivden tekrar koşum, CSV, eşleşmeler ve OHLC bağlantısı kontrol edildi.
- [x] Query dosyaları olmadan SingleTrader çalıştırıldı. Tekrarlanan QueryOnly koşumlarında yönetilen bellek ölçüldü.

### ReplaySignalStrategy — gerçek veri ve betik kontrolleri tamamlandı

- [x] [Replay ve sinyal aktarımı](ReplaySignalStrategy.md) için CSV, bellek, ham ve son karar modları, dışa aktarım ve devam kontrolleri kodlandı. Test senaryoları yazıldı.
- [x] Release paketinde 138 test geçti. [5] FinalSignals, [8] → 01 ile altı RawSignals senaryosu ve 02, 05–09 betikleri ayrı kopyalarda kontrol edildi. [Sonuçlar ve kapsam](ReplaySignalStrategy.md).
- [x] Replay karar ve gerçekleşme barları test edildi. Örnek OHLC görünümü tarayıcıda kontrol edildi.
- [x] STB kaynağından StrategySignal ve LastSignal kararları okundu.

### CSharpBridge — [ilk sürüm ve kabul planı](CSharpBridge.md)

- [x] Ortak C# çağrı sınıfı, kayıtlı CSX listesi ve argümansız AlgoTrade.Bridge uygulaması eklendi. Her dosya çağrısı ayrı dizinde yürütülür.
- [x] Python, C++ ve Lua istemci ve işçi örnekleri, iki yönlü WebChart görünüm komutları ve otomatik test senaryoları eklendi. Release derlemesi başarılı.
- [x] Menü [8] ve Bridge 01 sonuçları ayrı kopyada eşleşti. Üç dilde iki yön, hata, süre aşımı ve iptal doğrulandı.
- [x] WebChart üzerinde görünür aralık, çoklu sekme, iptal ve bağlantı kopması doğrulandı.
- [x] Kapanış okuma, seri ve işaret ekleme, temizleme ve iki örnek CSX eklendi.

### Proje geçmişinin belgelenmesi

- [x] [CHANGELOG.md](../../CHANGELOG.md) içinde 21–31 Aralık 2026 tarihli 67 commit belgelendi. Konu ve tarih dizinleri, kullanım örnekleri, sürüme özel dosya bağlantıları ve belgelenmiş test sonuçları eklendi. İlk dökümün son kaydı `c1f3969`.

### Ertelenen entegrasyonlar

DearPyGui, DearPyGuiDataPlotter, DearImGuiBundleDataPlotter ve PythonPlotter entegrasyonları ertelendi. LightweightCharts kullanılmaya devam edilecek. Konu yeniden ele alındığında STB ve ilgili koşum dosyalarından veri aktarımı ile NPZ ve görünüm JSON uyumluluğu doğrulanacak.

Harici gösterge betikleri ve katalog karşılaştırması hazır. IndicatorManager entegrasyonu, kapsamlı performans karşılaştırması ve yapay zekâ ertelendi. [Pine Script göstergeleri](PineScript.md) için ilk yerel sürüm hazır. Diğer açık işler aşağıdaki konu başlıklarında izleniyor.

## Grafik renkleri — 29.12.2026

- [x] [Plot renk kataloğu](PlotColors.html) ve 20 renkli PlotColors ayarı hazırlandı. Strateji göstergeleri ve özel plot panelleri renkleri aynı sırayla kullanıyor.
- [x] THYAO 5 dakikalık gerçek veride 20 EMA ile yedi palet kontrol edildi. [Plot değerleri](Trader.md) artık satıra sığıp alt satıra geçiyor. Birbirine yakın çizgiler aynı pikselde hâlâ örtüşebilir.

## Optimization Viewer [9h] — 28.12.2026

- [x] Getiri eğrilerinde çizim, X ekseni, imleç, sabitleme, yakın adaylar ve bölge özeti aynı sıfır tabanlı kaynak barları kullanıyor. Bar numaraları binlik ayırıcı olmadan gösteriliyor.
- [x] 512 ve 4096 örnek, 567983 barlık SingleTrader arşivinden alınan net ve brüt getirilerle karşılaştırıldı. Örneklenmeyen barlar ayrıca belirtiliyor. Canlı tarayıcı kontrolü yapılmadı.

## [ZigZag yol haritası](ZigZag.md) — 28.12.2026

- [x] [#563341 incelemesi](ZigZag.md#563341-incelemesi) tamamlandı. Önceki uyumsuzluklar, aynı bar içindeki olay sırası ve Aralık kontratına geçiş ayrı değerlendirildi.
- [x] Aynı bar teyitlerinde uçların sırasını kontrol et.
Kontrat geçişleri ve eski uyumsuzlukların oy süresi aktif plandan çıkarıldı. İnceleme notları ZigZag belgesinde saklanıyor.

- [x] Bağımsız CSX, JSON profilleri, gerçek veri koşumu, bar matrisi ve dönüş dosyaları.
- [x] Profil bazlı komşu tabloları, ZigZag çizgileri, teyitler ve ortak dönüş sayıları.
- [x] Koşum grafiği, ZZB yedeği ve eski CSV arşivlerini açma.
- [x] Ortak profil sayısı, ağırlıklı katılım, bar toleransı, fiyat değişimi, bar mesafesi, teyit gecikmesi, güç, MFE ve MAE.
- [x] Grafikte kalite paneli, aralık filtreleri, eşleşme sayıları, dönüş ayrıntıları ve sıfırlama.
- [x] Filtreli CSV/TXT, dışa aktarma ayarları, koşum varsayılanları, eski ZZB uyumluluğu ve testler.
- [x] Alt panelde tüm profiller ve OHLC üzerinde görünür profiller arasında seçim.
- [x] Trend tablosu (41–50). HH, HL, LH, LL, trend yönü ve süresi, BOS, CHoCH, ortak yön ve güç.
- [x] Sürüklenebilir grafik pencereleri ve yapılandırılabilir Defaults düğmesi.
- [x] Dönüş istatistikleri (61–68). Profil bazında hareketler, mesafe ve teyit süreleri, MFE/MAE, güç ve erken tespit.
- [x] Tamamlayıcı yöntemler (51–60). Fractal, Swing, ATR ZigZag, Donchian, uyumsuzluk, hacim, destek/direnç, kümeler ve dönüş puanı.

- [x] Genel Değerlendirme penceresi ve teyit zamanına ilişkin testler.

### Uzun vadeli ML çalışmaları — ertelendi

- [ ] Dönüş çevresinde ±2 bar ve AL/SAT etiketlerini üret, grafikte incele.
- [ ] Gelecek bilgisi içermeyen model girdilerini hazırla, veri kümesini zamana göre ayır ve modeli eğit.
- [ ] Model eğitildikten sonra bar bazındaki tahminleri AL, SAT veya BEKLE sinyallerine dönüştüren `MLStrategy.csx` stratejisini oluştur.
- [ ] `MLStrategy.csx` stratejisini SingleTrader ile geçmiş veride test et. Dönüş teyit edilmeden kesinleşmiş dip veya tepe bilgisini kullanma.

## Optimizasyon öncelikleri — 27.12.2026

1. [x] Optimization Viewer’a [HeatMap](OptimizationViewer.md) eklendi.
2. [x] [Paralel optimizasyon](Optimization.md) için ParallelEnabled ve ThreadCount eklendi.
3. [x] Chrome’da HeatMap kontrol edildi. Ayrı testte ilk 7 kombinasyonun seri ve 3 çalışanlı sonuçları, sırası ve getiri eğrileri eşleşti. 2 çalışanla devam 8. adaydan başladı.
4. [x] [Metrik Karşılaştırma](OptimizationViewer.md#metrik-karşılaştırma) eklendi ve Chrome’da doğrulandı. Koşum Bazlı, Metrik Bazlı ve Bağımsız eksen düzenleri, 2 × 4, 2 × 2 ve tek grafik görünümleri ile koşum takibi çalışıyor.

3D grafik planlanmıyor.

## Yakın dönem — 25.12.2026

1. [x] SingleTrader ve SingleTraderOptimization için [CSX çalıştırma, menü 8 ve otomatik koşum](RunScripts.md) desteği eklendi. Motor ve entegrasyon testleri AlgoTrade.Tests altında.
2. [x] [OptimizationViewer](OptimizationViewer.md) ilk sürümü geliştirildi. Canlı ve arşiv taramaları, karşılaştırma, örneklenmiş getiri eğrileri ve seçili adayın yeniden çalıştırılması eklendi.

### MultipleTrader öncesi SingleTrader kontrolleri

- [x] Geçersiz Init sonrasında eski koşumun sonuç listelerinin kalması giderildi.
- [x] Emir, stop, komisyon ve pozisyon geçişleri için [19 test senaryosu](../../codes/tests/AlgoTrade.Tests/SingleTraderTests.cs) eklendi.

MultipleTrader ilk sürümü çalışıyor. [SingleTrader geçiş incelemesi ve önerilen kabul örnekleri](SingleTraderAnaliz.md) hazırlandı. Genel MultipleTraderOptimizer şimdilik kapsam dışında tutuldu. SingleTrader ve iki teyitli akış için [Walk-Forward](WalkForward.md) eklendi.

## Sonraya bırakılan kontroller — 28.12.2026

- [x] [Canlı yenileme ve Metrik Karşılaştırma](OptimizationViewer.md#metrik-karşılaştırma-kontrolleri) için Chrome’da sayfa yenileme, sabit kılavuz, yakınlaştırma ve kaydırma doğrulandı.
- [x] [OPT bellek ve yanıt ölçümü](OptimizationViewer.md#yerel-ölçüm) 804 ve 5625 kayıtla yapıldı.
- [x] [ZigZag erken adayları ve yön puanı](ZigZag.md#erken-aday-kontrolü) GARAN ve THYAO için 5 ve 60 dakikada toplam 96 kapanışta doğrulandı.

## Önceki kararlar

24.12.2026 güncellemesi. Grafikten SingleTrader koşumu eklendi. Sabit lot yeterli. Pozisyon artırma (pyramiding) ve parçalı kapatma ileride değerlendirilebilir. Sermaye kontrolü ve risk bazlı miktar için karar verilmedi. Teminat kontrolü şimdilik yapılmayacak.

## Grafikten stratejiyi yeniden çalıştırma

- [x] Strateji Göstergeleri başlığına Çalıştır düğmesi ekle. Tür ve periyot değişikliği önizleme olarak kalsın. Koşumu yalnızca düğme başlatsın.
- [x] Hızlı ve yavaş türleri FastMaType ve SlowMaType ile ayrı aktar.
- [x] IsValidParameterCombination ile doğrula. Geçersiz seçimde nedeni göster ve önceki sonuçları koru.
- [x] Bellekteki verilerle SingleTrader'ı yeniden başlat. Sinyalleri, istatistikleri, performansı, metrikleri ve grafik panellerini güncelle. Yakınlaştırmayı, görünür aralığı ve panel düzenini koru. Açıkça kaydetme istenmedikçe JSON dosyalarını değiştirme.
- [x] SimpleStrategy parametre menüsünü aynı çalıştırma akışına bağla. İki ortalama ve ilk sinyal barı destekleniyor.
- [x] Parametre alanları GetParameters üzerinden üretiliyor. 34 stratejide mevcut tanımlar korundu.
- [x] Son iki koşumun ölçümleri ve değişen parametreler grafikte yan yana gösterildi.

## SingleTrader

Ertelendi. Mevcut SteppedExit koruma seviyesini ilerletir. Parçalı kapatma ve pozisyon artırma aktif kapsamda değil.
- [x] SingleTrader Reset ve Init akışı incelendi. Sorgu durumunun temizlenmesi ve girdilerin korunması için test eklendi.

FX ve kripto işleri [Piyasa desteği](#piyasa-desteği), log biçimi [Loglama](#loglama) bölümünde izlenir.

## MultipleTrader — aynı seride birden fazla strateji

- [x] [Tasarım önerisi, ayar örneği ve karar tabloları](MultipleTrader.md) hazırlandı.
- [x] Grup profilini çöz ve N bağımsız SingleTrader oluştur.
- [x] Reset, Init, ortak bar adımı, Terminate ve hata temizliğini uygula.
- [x] Bileşkeyi ana hesabın emir, stop ve zaman filtrelerine bağla.
- [x] Aynı barı eşzamanlı işleyen çocukların sonuçlarını seri koşumla karşılaştır.
- [x] Menü 3, 6 ve 02 koşum scriptini aynı akışa bağla.
- [x] Stop, kâr al ve seans kapanışı için ana hesap yeniden giriş politikasını uygula.
- [x] Grup grafiğinden OHLC için seçilen hesabı Report Viewer ile aç.
- [x] Default profilinde 567.983 barda seri ve paralel çalışma sürelerini karşılaştır.
- [x] Ana hesabın ve çocukların raporlarını ayrı klasörlere yaz.
- [x] Ortak bar kararlarını CSV ve TXT olarak kaydet ve MultipleTrader grafik menüsünde tabloyla göster.
- [x] OHLC üzerinde ana hesabın işlemlerini ve ortak Signals panelinde ayrı ayrı açılıp kapatılabilen ana hesap ve çocuk sinyallerini göster.
- [x] Signals penceresinden OHLC için tek hesap seç ve seçilen hesabın pozisyonlarını göster.
- [x] [9j] ile arşivden grup grafiği açma ve çocuk hesabın ayrıntılarına geçiş.

### İleride değerlendirilecek ortak portföy işleri

Çoklu sembol ve periyot, ortak sermaye ve portföy düzeyinde performans ve risk ölçümü [PortfolioTrader](PortfolioTrader.md) ile uygulandı.

## Optimizasyon

- [x] SingleTraderOptimizer ilk sürümünü geliştir.
- [x] Sabit parametreleri ve taranacak kombinasyonları yönet.
- [x] Sonuçları sırala ve raporla.
- [x] [Optimizasyon belgesine](Optimization.md) örnek koşumlar ve devam karar tablosu eklendi.

### Uzun vadeye ertelenen optimizasyon işleri

- MultipleTraderOptimizer şimdilik kapsam dışında. Gereksinim oluşursa yeniden değerlendir.
- [x] SingleTraderOptimizer için paralel çalışma ayarları eklendi.
- [x] [Walk-Forward ve örneklem dışı testler](WalkForward.md) üç koşum türünde uygulanıp doğrulandı.

## Gösterge yol haritası — harici sağlayıcılar

Aşağıdaki sağlayıcı seçimleri ertelenen IndicatorManager çalışmasına aittir. [Bağımsız denemeler](ExternalIndicators.md) için dört C# paketi kullanılabilir.

- [ ] Yerleşik C# göstergelerinin yanında harici kütüphanelerin göstergelerini aynı katalogdan seçilebilir hale getir. Sağlayıcı, gösterge adı, parametreler ve çıktı serileri ayrı tanımlansın. Aynı isimli göstergelerin kaynakları ayırt edilebilsin.
- [ ] [QuanTAlib](https://mihakralj.github.io/QuanTAlib/#/)
- [ ] [OoplesFinance.StockIndicators](https://github.com/Ooples-Finance-LLC/OoplesFinance.StockIndicators)
- [ ] [Stock Indicators for .NET](https://github.com/facioquo/stock-indicators-dotnet)
- [Stock Indicators for Python](https://python.stockindicators.dev/) yalnızca referanstır. Ayrı Python entegrasyonu planlanmadı.
- [ ] [TaLibStandard](https://github.com/phmatray/TaLibStandard)
- [ ] Her sağlayıcının lisansını ve çalışma ortamını değerlendir. Ortak örnek veride bar hizası, başlangıç değerleri, çıktı doğruluğu ve performansı doğrula.

### OnSite — TradingView GitHub örnekleri

- [ ] [Lightweight Charts resmî gösterge örneklerini](https://tradingview.github.io/lightweight-charts/tutorials/analysis-indicators) incele ve uygun olanları [GitHub kaynaklarından](https://github.com/tradingview/lightweight-charts/tree/master/indicator-examples) OnSite kataloğuna uyarla. Kaynak sürümü ve lisans bildirimlerini koru. İkinci sembol gerektiren örneklerde zaman hizasını kontrol et.

### OnSite — Pine Script entegrasyonu

- [x] [LuxAlgo PineTS](https://www.luxalgo.com/pinets/) ve [Vela](https://vela.dev/pine-script/) incelendi. Lightweight Charts üzerinde PineTS 0.13.2 seçildi.
- [x] [Pine Editörü](PineScript.md) yerel OHLCV ile v5/v6 gösterge çalıştırma, dosya açma, OHLC veya alt panel seçimi ve kaldırma işlemleriyle OnSite → Göstergeler bölümüne bağlandı. İşçi, süre sınırı, çizim kapsamı ve lisans belgelendi.
- [ ] Uygulama dağıtılmadan önce PineTS AGPL-3.0-only koşullarını ve ticari lisans seçeneğini değerlendirin.

## Yapay zekâ entegrasyonu

- [ ] Strateji üretimi
- [ ] Konfigürasyon yönetimi
- [ ] Otomatik backtest ve optimizasyon
- [ ] Sonuçların değerlendirilmesi
- [ ] Yapay zekâ ajanlarıyla çalışma akışı

## Teknik takip

- [x] Önceki değişiklikler `616f65e` commit’iyle kaydedildi.
- Gerçek veri regresyonu [test belgesinde](MarketRegression.md) açıklanıyor.

## Loglama

- [x] SingleTrader ve MultipleTrader liste yazımı hızlandırıldı. [Ölçüm sonuçları](Trader.md#liste-yazım-süreleri) ve içerik karşılaştırması kaydedildi.

30.12.2026 — Genel loglarda mevcut biçim korunacak. İlk tasarımdaki sabit genişlikli, noktalı virgülle ayrılmış sütun düzeninden vazgeçildi. Bu konuda açık iş kalmadı.

## İşlem zamanı

- [x] TradeParamsConfig.json içinde NextBarOpen seçildi. TraderValidator girişten önceki barın sinyalini, giriş ve çıkış fiyatlarını ve otomatik çıkışın zamanını kontrol eder.

## Piyasa desteği

- [x] Miktar, çarpan, birim komisyon, FX ve kripto para birimi ve oransal ücret piyasa profillerine taşındı.
- [x] EURUSD / 05 gerçek CSV’siyle 0,01 lot, sıfır komisyon ve NextBarOpen koşumu doğrulandı. Geçici kopyada 1 ve 100.000 çarpan denendi. İki koşumda da 537.548 bar işlendi ve 3.819 işlem kapandı.
- [x] Gerçek KIYM GLD ve SLV 05 verilerinde FxMetal, 0,01 sabit lot ve sıfır komisyon ile tüm işlemler doğrulandı.
- [x] GLD için kullanıcı örneğine göre çarpan 100 olarak ayarlandı. 0,01 lot ve 10 USD fiyat artışı Long için +10 USD, Short için -10 USD olarak doğrulandı.
- [x] FxMetal XAGUSD ve SLV çarpanını iki kullanıcı örneğine göre 5000 olarak ayarla. 0,01 lot ve 0,026 USD düşüş masrafsız Short işlemde +1,30 USD verir.

### Piyasa öncelikleri — 30.12.2026

Öncelik BIST ve VİOP. Mevcut alan bazlı ondalık gösterim kuralları korunacak. 1–6 şimdilik yapılmayacak. ABD borsaları desteği değerlendirmeye açık.

| No | İş | Durum |
|---|---|---|
| 1a | Fiyat gösterim hassasiyeti (`PricePrecision`) | Şimdilik yapılmayacak |
| 1b | Fiyat adımı (`TickSize`) | Şimdilik yapılmayacak |
| 2 | Spread maliyeti | Şimdilik yapılmayacak |
| 3 | Swap maliyeti | Şimdilik yapılmayacak |
| 4 | Kripto fonlama (funding) maliyeti | Şimdilik yapılmayacak |
| 5 | Para birimleri arasında kur dönüşümü | Şimdilik yapılmayacak |
| 6 | Teminat kontrolü (VİOP dahil) | Şimdilik yapılmayacak |
| 7 | ABD borsaları desteği | Değerlendirmeye açık. Önerilen ilk adım örnek CSV ile tek sembol, USD raporlama, seans ve saat dilimi kontrolü. |

Fiyat hassasiyeti için önceki FX notu, BIST ve VİOP çalışmasından ayrı tutulur.

- [ ] EURUSD CSV dışa aktarımında fiyat hassasiyetini kontrol et. Mevcut 05 dosyasında fiyatlar iki ondalık basamakla sınırlı. Kaynak hassasiyetini koruyan veriyle testi tekrarla ve sözleşme çarpanını doğrula.
