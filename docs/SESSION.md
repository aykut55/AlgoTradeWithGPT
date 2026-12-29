# Oturum notu — 29 Aralık 2026

## Kaldığımız yer

Kullanıcı incelemeyi tamamlayamadı ve commit atmadı. Son commit b9a91c5. Stage boş. Aşağıdaki kod, ayarlar, testler ve belgeler çalışma ağacında, yeni dosyalar untracked. Silme veya geri alma. Commit kullanıcıya ait.

Önce [11] teyitli SingleTrader grafiğini ve %0,75 sonuçlarını kullanıcıyla incele. Renkler henüz kesinleşmedi. [TODO](design/TODO.md) içinde plot renk skalaları ve koyu zeminde görsel test bekliyor. Kullanıcı istemeden uygulamayı başlatma. OPT yalnız [tasarım önerisi](design/PositionAnalysis.md), henüz uygulanmayacak.

Kullanıcı 12 bar sınırının sonucu etkileyebileceğini düşünüyor. Önerilen karşılaştırmada her iki eşik %0,75 ve MaxWaitMinutes 0 kalacak. Önce MaxWaitBars 0 (sınırsız) ile mevcut 12 barı, ardından 24, 48 ve 96 barı karşılaştır. Henüz denenmedi, kayıtlı ayar 12 bar.

## Uygulanan akış ve ayarlar

- [11] ve [8] → 05_RunConfirmedSingleTrader.csx aynı akış. Seçili SingleTrader stratejisi sanal hesapta çalışır. Gerçekleşen sanal girişten sonraki yönlü hareket teyit edilince ikinci SingleTrader kendi merkezi emir, TP/SL ve filtre kurallarını uygular. Canlı emir yok. Mevcut SingleTrader kodu değişmedi.
- AppConfig.json Interactive, ChartConfig.Enabled 1, LightweightCharts, SimpleStrategy v1, TradeParamsConfig Id 1. ConfirmedTraderConfig.json Id 0, Buy ve Sell için FirstReached, ters ve lehte eşikler %0,75, MaxWaitBars 12, MaxWaitMinutes 0. Kullanıcı %1 fazla geldiği için %0,75 istedi. Pozitif dakika öncelikli, ikisi sıfırsa süresiz.
- OHLC sanal AL limon yeşili, sanal SAT turuncu, gerçek AL yeşil ve SAT kırmızı. Sanal Signals beyaz ve Gerçek Signals altın sarısı ayrı panellerde. PnL, Realized PnL, Net Return ve Gross Return tutar ve yüzde panellerinde sanal #F23645, gerçek #00FF00, 1 piksel. Loglar outputs/logs/confirmedTrader/Current ve Archive altında.
- [10] pozisyon sonrası zarar ve [12] sabit çıkışlı giriş teyidi STB analizleri korunacak, kullanıcı daha sonra inceleyecek. a ve b son grafik ve arşiv. Ayrıntılar [PositionAnalysis.md](design/PositionAnalysis.md) içinde. [12] farklı profil kullanır.

## Doğrulama

- Son kod değişikliklerinden sonra Release 110 test geçti. Grafik seri eşlemesi Node ile kontrol edildi. Sonraki %0,50, %1 ve %0,75 profil düzenlemelerinde JSON ve satır sonları doğrulandı. Son %0,75 ile asistan koşumu ve [11] tarayıcı görsel kontrolü yapılmadı.
- İzole 567.983 bar testinde eski %2 ters / %1 lehte ile 610 kapalı işlem ve −255 TL net, %0,20 / %0,20 ile 7.314 kapalı işlem ve −220.142,50 TL net görüldü. İkinci koşumda 72.437,50 TL brüt, 292.580 TL komisyon. Bunlar %0,75 sonuçları değildir. Yerel karşılaştırma codes/outputs/ThresholdVerification altında.
- Önceki not aşağıda tarihsel kayıt olarak saklandı. [9h] bar eşlemesi TODO listesinde tamamlandı.

---

# Oturum notu — 28 Aralık 2026

## Bir sonraki çalışma — Optimization Viewer [9h]

Kullanıcının önceliği 29 Aralık’ta [TODO listesinin](design/TODO.md) ilk maddesinden devam etmek. Getiri eğrilerindeki bar eşlemesini incele. Bu çalışma henüz uygulanmadı. Bağımsız X/Y eksen seçimi ve ML işleri bekliyor.

- OptimizationStore.WriteCurves, FirstBarIndex üzerine i × (BarCount − 1) / (örnek sayısı − 1) ifadesinin tamsayı bölümünü ekliyor. SingleTraderOptimizer döngüsü 0’dan başlıyor. AlgoTrade.ReportViewer/Web/optimization.js bazı yerlerde 1 ekliyor ve yuvarlıyor. Çizim, yatay eksen, segment, sabitleme, yakın adaylar ve imleç bilgisini birlikte doğrula. Bar numaralarında binlik ayırıcı kullanma.
- 512 ve 4096 örnekte ilk, ara ve son örneğin gerçek kaynak barıyla eşleşmesini test et. Örneklenmeyen barları ayırt et. Getiri hesaplamalarını koru. Bu karşılaştırma yapılmadı. Kullanıcı açıkça istemedikçe uygulamayı başlatma.

## Son çalışma ve kararlar

- Kullanıcı 638b6ac ile Bar Kopyala ve seçim düzeltmelerini commit etti. Önceki commit 99d8cda ZigZag analizleri. Oturum notu öncesinde stage ve çalışma ağacı temizdi. Yalnızca bu not commit dışında. Commitleri kullanıcı atar.
- Ortak LightweightCharts grafiğinde Aralık Analizi’nin sağındaki Bar Kopyala, tek bar veya iki uç dahil aralık seçer. Hizalı metin ve sekmeli Excel çıktısı, sayfalı önizleme ve tek bar için 11 satırlık Bar Bilgileri ile Satırları Kopyala eklendi. Temizle seçimi ve önizlemeyi kaldırır, panoyu korur. Tek bar modunda Tıklayınca otomatik kopyala başlangıçta kapalıdır.
- Menü [5] SingleTrader’da seçim katmanı açıkken üstteki BarIndex son görünür barda kalabiliyordu. Seçim çizgisi ve OHLC bilgileri eşitlendi. Aralık Analizi ile panel geçişinde seçim korunur. Bar numarası #567254, ondalık değer 0.55 biçiminde yazılır. Change ve Change% önceki kapanışa göre hesaplanmaya devam eder.
- Örnek EMA, RSI, MACD, stokastik ve momentum hesapları kaldırıldı. ChartFrame artık yedi temel sütun gönderir. Grafik CSV ve pano çıktısı görünür serileri kullanır. Stratejinin ürettiği EMA(20) ve EMA(50) gibi seriler korunur. Ayrıntılar [tasarım notlarında](design/README.md).
- ZigZag şimdilik bekliyor. Geri dönülürse ilk konu #563341 dibindeki Genel Değerlendirme yorumu. Ayrıca ZigZag araç çubuğundan Git ile bar değiştirildiğinde açık Bar Kopyala panelinin eski seçimde kaldığı ayrı bir senaryo gözlendi. Kullanıcı [5] SingleTrader’ı kastettiği için ZigZag Git eşitlemesi yapılmadı.

## Doğrulanan ayarlar

- AppConfig.json Interactive, SingleSymbolMultiPeriod, VIP-X030-T, varsayılan 05, SingleTraderCount 1, SimpleStrategy, ValidateTrader false. ChartConfig.Enabled 1, LightweightCharts.
- OptimizationConfig.json Auto, ParallelEnabled true, ThreadCount 16, ValidateTrader false, SaveReturnCurves true, ReturnCurveSampleCount 512, SaveTxt ve SaveCsv açık. SaveBinary, SaveReports, WriteRunLogs ve ShowChart kapalı.
- ZigZagConfig.json 23 profil, görünür varsayılanlar %1–%5, iki sol ve iki sağ komşu, komşu TXT/CSV kapalı, binary açık.

## Testler

- Çözüm derlemesi ve 57 .NET testi geçti. Son arayüz değişikliklerinden sonra tam test paketi tekrar çalıştırılmadı. Son bağımsız grafik deneme derlemesi 0 hata ve 0 uyarı ile tamamlandı.
- Ayrı deneme sunucusu ve Chrome profilinde kayıtlı verilerle normal, SingleTrader ve ZigZag kontrol edildi. Tek bar, aralık, sayfalama, dikey alanlar, temizleme ve otomatik kopyalama sınandı. #567293 ve #567366 seçimleri ile #567254 biçimi SingleTrader’da doğrulandı. Grafik ve alt panel tıklamaları birer kopya üretti. Sürükleme ve aralık modu otomatik kopya üretmedi. Pano yazımı testte yakalandı, gerçek Windows panosu ve canlı menü [5] koşumu denenmedi.

## Önceki oturum — 26 Aralık 2026

## Son çalışma noktası

Optimization Viewer üzerinde çalışıldı. Ayrıntılar [OptimizationViewer.md](design/OptimizationViewer.md) ve [Optimization.md](design/Optimization.md) içinde. Mevcut görünüm kullanıcı tarafından beğenildi. Kalıcı sağ sütun ekleme. Genel Bakış içinde Aday Dağılımı ve Getiri Eğrileri aynı alanı paylaşır. Son Kayıtlar yerinde kalır.

- Son değişiklik, Panel düğmesiyle sağ tıka gerek kalmadan açılan ve Koşumlar başlığından taşınabilen sabit penceredir. Aynı sayfa içinde konum saklanır. Canlı güncellemede ve sağ tıklamayla başka nokta seçilince konumu korunur. Birlikte, Yakındakiler ve Detay sekmeleri vardır. Birlikte varsayılan. Koşum numarası, Enter, fare ve ↑ ↓ ile seçim yapılır. Canlı yenilemede liste, grafik ve gezinme sırası güncellenir. Seçim ve sekme korunur. Esc pencereyi, ikinci Esc seçimi kapatır. Kullanıcı sonraki açılışta bunu deneyecek.
- Viewer menü 9h ile veya optimizasyon sırasında V ile açılır. Yeni derlemeyi görmek için eski Viewer kapatılıp V ile yeniden açılabilir. Aynı taramayı yeniden başlatmaya gerek yok. Genel Bakış, Sonuçlar, Karşılaştırma, Getiri Eğrileri, Koşum Bilgisi ve Konsol var. Getiri ve komisyon filtreleri birlikte uygulanır. Çizimlerde bar sayısı, kılavuz, sabitleme, bölge yakınlaştırması ve bölge özeti var.
- AppConfig.json etkileşimli, menü süresi 5 saniye, SingleTraderCount 1, ilerleme %5, SingleSymbolMultiPeriod, varsayılan 05, filtre All. SimpleStrategy v1, optimizasyon v1 OnlyBuySell, EMA 5–200 adım 5, 1600 kombinasyon ve 780 geçerli aday. Auto kullanılıyor. CSV ve TXT açık, StatisticsProfile Custom, SaveBinary false, SaveReturnCurves true, 512 örnek. Koşumlar ve loglar kullanıcıya ait, silme. Current canlı değişiyor.
- ValidateTrader hem AppConfig.json hem OptimizationConfig.json içinde bağımsız ve varsayılan false. Doğrulama isteğe bağlı, hesaplar korunuyor. OptimizationPhases.csv ile ölçüldü. İlk 15 eş adayda kayıtlı metrikler aynı, ortalama toplam süre yaklaşık 3971 ms’den 961 ms’ye düştü.
- Kullanıcı 33 dosyalık çalışmayı b8cd977 (Optimization Viewer eklendi ve optimizasyon performansı iyileştirildi.) ile commit etti. Oturum notu güncellenmeden önce çalışma ağacı ve stage temizdi. Yalnızca bu son oturum notu commit dışında bırakıldı.
- Sonraki oturumda ilk kontrol, kullanıcının V veya 9h ile açtığı Viewer’da Panel düğmesi ve sürüklenebilir pencere. Hem Genel Bakış → Getiri Eğrileri hem ayrı Getiri Eğrileri sayfasında kaydırma ve canlı veri sırasında panel konumunun, seçili koşumun ve sekmenin korunduğunu doğrula. Panel dışına tıklama paneli kapatmamalı. Sağ tık mevcut konumu bozmadan yakın aday listesini değiştirmeli.
- 26 Aralık 2026 01:02 civarı okunan tarama 20261226_005710_cf7efdf9ecb4464caeceab01a5b22c5d. O sırada kaydedilmiş son kombinasyon 167/1600 idi. Tarama ilerleyebileceğinden devam noktasını codes/inputs/optimization/OptimizationState.json ve codes/outputs/optimization/Current üzerinden yeniden kontrol et.
- Doğrulama sırasında ProgressCheck derlemesinde 30 .NET testi geçti. Son Viewer arayüzü Debug derlemesi 0 hata ve 0 uyarı ile tamamlandı, DLL Console Debug klasörüne kopyalandı. Node ile sahte DOM ve tuval üzerinde arşivden 264 aday, arama, liste kaydırma, seçim, yön tuşları ve panelin düğmeyle açılması, sürüklenmesi, konumun korunması ve benzetilmiş 265. aday eklenmesi denendi. Yeni sekmeli pencere gerçek tarayıcıda görsel olarak doğrulanmadı. Açık iş kullanıcı geri bildirimiyle canlı görünümü kontrol etmek. Bağımsız X/Y eksen seçimi ve 4096 örnek uygulanmadı. Heatmap, 3D ve paralel çalışma ertelendi.
- Kullanıcı istemedikçe uygulamayı başlatma. Ayrıntılı optimizasyon senaryolarının belgelenmesi halen açık.

## Önceki oturum — 25 Aralık 2026

## Kalıcı kullanıcı tercihi ve açık iş — optimizasyon belgeleri

25 Aralık 2026 — SingleTraderOptimizer ilk sürümü ve Auto modu uygulandı. Aşağıdaki ilk planlama notları bu çalışmanın öncesine aittir.

Kullanıcı çok sayıdaki optimizasyon seçeneğinin ve birbirini nasıl etkilediklerinin ileride ayrıntılı, örnekli ve güncel biçimde belgelenmesini istiyor. [Optimizasyon belgesi](design/Optimization.md) başlangıç noktasıdır. Kapsamlı senaryo rehberi henüz hazırlanmadı.

- Auto, New ve Continue için karar tablosu hazırla. Yarım kalan ve tamamlanan taramaları, uygulamanın çarpıdan kapatılmasını, durum dosyasının silinmesini, sonuçların tamamen veya kısmen eksik olmasını, bozuk kayıtları ve ayar değişikliklerini ayrı ayrı göster.
- Her örnekte başlangıç ayarlarını, mevcut dosyaları, hangi adaydan başlanacağını, mevcut dosyalara ekleme, arşivleme, yeni dosya oluşturma veya durma kararını ve konsol mesajını belirt. Örneğin 1–1000 taramasında 200. aday kaydedilmeden ve kaydedildikten sonra kapanmayı karşılaştır.
- Profil ve sürüm seçimini, Default / Overrides / Args önceliğini, From / To sınırlarını, menü ve agent kullanımını, hata ve atlama davranışını, konsol ve dosya alanlarını, çıktı biçimlerini ve sıralama seçeneklerini örnek JSON ile açıkla. Doğrulanmış davranışları, henüz denenmemiş senaryoları ve gelecek önerilerini ayır.

## Önceki çalışma noktası ve ilk plan

Yeniden başlatma sonrası kullanıcı ilk 10–15 dakikayı planlama ve tasarıma ayırmak istiyor. Önce SingleTrader yaşam döngüsünü, sınıf ve script sorumluluklarını, yapılandırmayı, grafik, loglama ve rapor akışlarını birlikte değerlendir. Optimizasyonda hangi verilerin her aday için, hangilerinin yalnızca seçilen koşum için üretileceğini ve kaynak kullanımını ele al. İlk çıktı gerekçeli bir mimari öneri ve aşamalı uygulama planı olsun. İlk aşamada kod yazma.

Kullanıcı oturumu yeniden başlatıyor. Sıradaki iş **SingleTrader optimizasyon sınıfları ve scriptleri**. Bu oturumda optimizasyon geliştirmesi başlatılmadı. Önceki tarihli notlar geçmiş durumu anlatır. Güncel bilgiler bu bölümdedir.

- Önce Git durumunu ve ayarları kontrol et. [İşlem motoru kararlarını](design/Trader.md) ve [mimari haritayı](design/README.md) oku. Mevcut SingleTrader, StrategyBase.Parameters.cs, GetParameters, IsValidParameterCombination, StrategyConfig.json ve simpleStrategies/SimpleSuperTrendStrategy.csx akışını incele.
- Kullanıcı refProje kodunun da incelenmesini istedi. Önce [kaynak haritası](design/refProje/README.md) ve [Senaryolar, Optimizasyon](design/refProje/Senaryolar.md) bölümüne, ardından D:\Aykut\Projects\AlgoTrade\src\AlgoTrade.Core içindeki SingleTraderOptimizer, ParameterRange ve ilgili strateji ve koşum kodlarına bak. Gerekli scriptleri de incele. Doğrulanan belge farklarını güncelle. Referansı karşılaştırma amacıyla kullan. Tasarımı bu projenin ihtiyaçlarına göre bağımsız kur. Referans kod incelemesi yeni oturumda yapılacak.
- İlk adım önerisi olarak tek strateji ve veri kümesinde küçük bir parametre taraması tasarla. Geçersiz kombinasyonları çalıştırmadan eleme, koşumlar arasında durum izolasyonu, sonuçların izlenebilirliği ve tek kombinasyonun normal SingleTrader ile eşdeğerliği değerlendirilsin. Bunlar henüz tasarım kararı veya uygulanmış özellik değil. Küçük adımlarla ilerle ve erken örnek göster.

## Güncel durum

- AppConfig.json içinde RunMode Interactive, SingleTraderCount 1, ReadMode SingleSymbolMultiPeriod, VIP-X030-T, varsayılan 01, UseDefaultPeriod true. Periyotlar 01, 05, 10, 15, 20, 30, 60, 120, 240, G, H, A. StrategyConfig.json üzerinden SimpleSuperTrendStrategy v1 seçili, Args boş. ChartConfig.Enabled 1, LightweightCharts. Kullanıcı ayarlarını koru.
- Kullanıcı gösterge yönetimi ve gezinme çalışmasını e53fd40, Aralık Analizi ve iki nokta ölçümünü c8ca65e, periyot değişimindeki Invalid time value düzeltmesini aa3f519 ile commit etti. Son düzeltmede yeni veri doğrulandıktan sonra eski aralık ve görünüm indeksleri temizleniyor. Boş veri mevcut grafiği koruyor.
- Örnek verili ayrı Chrome kopyasında grafik kontrolleri denendi. 1 dakika → 1 saat geçişinde hata yeniden üretildi. Düzeltmeden sonra büyütülmüş ve normal görünümde periyot geçişleri, geri dönüş ve boş veri kontrolü geçti. Son ayrı çıktı derlemesi 0 hata ve 0 uyarı ile tamamlandı. Son düzeltme gerçek kullanıcı verisiyle ana uygulamada asistan tarafından denenmedi. Kullanıcı açıkça istemedikçe uygulamayı başlatma.
- Not güncellemesinden önce çalışma ağacı temizdi. Bu oturum notu commit edilmedi. Commit kullanıcıya ait.

---

# Oturum notu — 24 Aralık 2026 akşamı

## 24 Aralık 2026 — son çalışma, SingleTrader ReportViewer

Güncel çalışma noktası aşağıdaki önceki notların önündedir. Bu oturumdaki değişiklikler kullanıcı tarafından commit edilmek üzere hazırlandı. Ana uygulama çalıştırılmadı. AppConfig.json değişmedi. RunMode Interactive, ChartSettings.Enabled 1, VIP-X030-T 01, SimpleStrategy. Son arşiv SingleTrader_VIP-X030-T_01_20261224_192837.stb, 2.040.966 bar.

- Genel Bakış yenilendi. Eski GenelBakış2 referans için korunuyor, kullanıcı istemeden silme. Dört senkron grafik, İngilizce başlıklar, Buy & Hold, pan, zoom, imleç, kartlar ve görünüm menüleri eklendi. Grafik yüksekliği son adımda 12 piksel artırıldı. Piyasa ve para birimi strateji yanında, koşum zamanı bar sayısı yanında.
- İşlem Dağılımı kartların hemen altında, Bakiye solda, Risk sağda. Performans en altta ve Bakiye ile aynı genişlikte. Sağında Son İşlemler son beş kaydın ID, giriş zamanı, yön ve net K/Z bilgilerini gösterir. Long yeşil, Short kırmızı, Flat beyazdır. Satır seçilince işlem ayrıntıları açılır. Ayarlar içindeki Grafik navigasyonu varsayılan olarak son grafiğin alt ortasında otomatik görünür. İlk grafikte sabit ve her grafikte otomatik seçenekleri de var.
- Yenile yanındaki Ayarlar binlik virgülü, fare ucunu ve sayaçları yönetiyor. Tercihler sayfa ömrüyle sınırlı. Ondalık nokta kullanılıyor. Net Kar/Zarar kartı yüzdesi kullanıcının örneği gibi mutlak, tutar işaretli. Bakiye varsayılan olarak özsermaye gösteriyor. İşlem dağılımında Long / Short brüt sonuçlardır.
- ReportViewer Core bağımlılığı ve geçici çalıştırma kopyası, Viewer.cs, yeni ReturnCurves.cs, Web dosyaları, Core SingleTraderBinary ve SingleTraderReport.Stats, docs/design/README.md ve refProje/Python.md değişiklikleri commit edilmedi. Önceden değişmiş SESSION.md korundu. 11111.jpg kullanıcı dosyası.
- ReportViewer Debug ve Core derlendi, hata veya uyarı yok. JS sözdizimi, sayı formatı, ayarların Uygula/Vazgeç davranışı ayrı JS denemesiyle kontrol edildi. Son Viewer geçici kopyadan 56396 portunda açıldı. Son İşlemler sütunları tarayıcıda kontrol edildi. Yön renkleri için Long ve Short arşivle, Flat örnek satırla doğrulandı. Son arşiv HTTP verileriyle dört risk görünümü JS üzerinden doğrulandı. İşlem içi eşik sayıları 197 ve 55, en kötü gün net -10250 ve brüt -9290, en uzun DD 4897 ve 201 gün. Logla eşleşti. Tam tarayıcı etkileşim testi ve yeni strateji koşumu yapılmadı. Çok sayıda geçici Viewer süreci açık olabilir, kullanıcının görüntülediği süreçleri izinsiz kapatma.
- Profit Factor ve net skor ayrımı ertelendi. Viewer kapalı işlem kâr faktörünü, log üst satırları bar bazlı değeri veriyor. Viewer net skorunda brüt MaxDD paydasıyla -154.24, Statistics net MaxDD ile -1.00. Kullanıcı karar verene kadar değiştirme. Grafikler tüm aralığı örnekleyerek gösteriyor, yakınlaştırmada tekrar örnekleme yok.

## Önceki oturum notları

Aykut kaldığımız yeri yeniden anlatmak istemiyor. Ana proje yalnızca D:\Aykut\Projects\AlgoTradeWithGPT. Çalışma alanı Fresh olarak açılsa bile Fresh üzerinde çalışma. Ana dizindeki AGENTS.md, bu not, docs/design/README.md ve docs/design/Trader.md ile güncel Git durumunu ve ayarları karşılaştır. Aşağıdaki arşivdeki eski “sonraki oturum” başlıkları güncel plan değil.

SingleTrader V1 uçtan uca çalışıyor. Son konu bağımsız Web Report Viewer, grafikten asenkron açılış, bar listesi yazım ilerlemesi ve konsol tuşlarıydı. Kullanıcı mevcut esnekliği beğendi. İleride Viewer tasarımını birlikte gözden geçirmek istiyor. Mimarinin kolay izlenmesini, adım adım ilerlemeyi ve mevcut esnekliğin korunmasını önemsiyor.

Kullanıcı sadece “devam” derse ilk iş son entegrasyonun kod incelemesi. Özellikle aşağıdaki doğrulanmamış maddeleri ve büyük dosya yazımını ele al. Yeni ana geliştirme olarak SingleTraderOptimizer önerildi, henüz başlama kararı verilmedi. Yeni bir öncelik bildirirse onu izle.

## Git ve çalışma kuralları

- main dalında son commit a65f562 ile Report Viewer ve grafik entegrasyonu, önceki 6d90369 ile rapor profilleri ve çıktı yönetimi kaydedildi. Kapanış notu öncesi çalışma ağacı temizdi. Yerel origin/main referansıyla fark görünmedi, uzaktan fetch yapılmadı. Bu not tek yeni değişiklik, stage edilmedi.
- Commit ve push kullanıcıya ait. İstendiğinde ilgili dosyaları stage et ve edilgen Türkçe commit açıklaması ver. UTF-8 BOM durumunu ve CRLF satır sonlarını koru.
- Uygulamayı açıkça istenmeden başlatma. Derleme yapılabilir. Testleri gerçek verinin ve ayarların ayrı kopyasıyla yap. Sentetik piyasa verisi üretme. Çözüm codes/AlgoTrade.sln, .NET 10. Visual Studio 2022 NETSDK1233 uyarısı veriyor. VS Enterprise 2026 da kurulu.

## Güncel ayarlar ve çalışma akışı

- codes/inputs/configs/appConfig altında AppConfig.json ve ilgili JSON dosyaları ile yanlarındaki Markdown kılavuzlarını kullan. Interactive, SingleData, All, C:\data\csvFiles\VIP\01\VIP-X030-T.csv. Çoklu periyot bölümlerinde UseDefaultPeriod true. SimpleStrategy.csx, EMA 20/50, FirstSignalBarIndex 0. TradeParams ID 1 OnlyBuySell, NextBarOpen, Market Auto. ReportConfig ID 0.
- LightweightCharts etkin, OpenBrowser 1, FitToScreen (Ultra). StrategyExecution OnDemand, CacheResults, ShowPeriodStatus, SaveBinary ve WriteReports açık. ReportProfileId 1 Standard. Grafik profilleri Minimal 2, Standard 1, Full 0 ve Custom. Reports → Uygula mevcut sembol ve periyot için yeniden strateji koşturmadan rapor üretir. STB kutusu kaldırıldı. STB kaydını JSON yönetir.
- [5] veriyi okur ve SingleTrader çalıştırır. [2] yüklenmiş veriyi kullanır. Normal koşumda etkin raporlar ve STB üretilir. Sabit ve tarihli STB çıktıları outputs/binaries/singleTrader altına yazılır, inputs/binaries altına kopyalanır. [9d] son STB, [9e] seçilen STB grafiği, [9f] STB üzerinden rapor üretimi, [9g] bağımsız Report Viewer.
- Açılışta outputs/logs ve outputs/binaries/singleTrader temizlenir. Aynı oturumda [1], [2], [3], [5], [6], [9c]–[9f] yalnızca outputs/logs/singleTrader ve outputs/binaries/singleTrader içeriğini temizler. Uygulama loglarına eklenir. [9g] ve grafik işlemleri temizlik yapmaz. inputs/binaries arşivi korunur.
- codes/AlgoTrade.Console/Program.cs, ChartManager.cs ve MenuManager.cs menüyü ve başlatmayı yönetir. [9g] geçici kopyadan açılır, böylece çalışan Viewer derleme DLL dosyasını kilitlemez. Konsol önce kapanırsa geçici kopya kalabilir.
- codes/src/AlgoTrade.LightweightCharts içinde LightweightChartsPlotter.cs ve Web/chart.js üzerinden Report Viewer düğmesi /viewer isteği gönderir. Seçili analiz için inputs/binaries içindeki STB, geçici .selection dosyası üzerinden yeni Viewer sürecine bildirilir. Ana grafik açık kalır, TXT ve CSV kuyruğu beklenmez. STB yoksa uyarı verilir. Reports düğmesi ayrı bir işlemdir.
- codes/src/AlgoTrade.ReportViewer bağımsız C# yerel web uygulamasıdır. Viewer.cs STB v2 manifest.json ve results.json bölümlerini okur. Web/viewer.js ve viewer.css içinde yedi ekran, işlem detayları, filtreler, ilgili rapor adları ve büyütülmüş fontlar var. TXT ve CSV sekmesi güncel outputs/logs dosyalarını arşivden bağımsız listeler, üç saniyede bir yeniler. TXT/CSV üretimi şimdilik korunacak.
- SingleTraderReport.Tables.cs içindeki SaveBars yaklaşık 10 saniyede bir bar sayısı, yüzde ve süreyi raporlar. Dört dosya tek döngüde yazılır. Ardından NPZ ve rapor dizini gelebilir. Grafik açıksa tamamlanma mesajından sonra konsolda ESC uygulamadan çıkış, ENTER menüye dönüş hatırlatılır. Bekleyen yazımların bitmesi beklenir.

## Doğrulama ve açık işler

- Release çözüm derlemesi ve JS sözdizimi kontrolleri geçti. Geçici testlerde gerçek VIP-X030-T 01 arşivinde 2.040.966 bar, 40.357 kapalı işlem, Viewer yedi sekme, işlem filtreleri, ilgili rapor adları, 390/1024/1440 ekran genişlikleri doğrulandı. Geçici DLL ve EXE kilitliyken ayrı Debug derlemesi ve geçici kopya temizliği geçti.
- Son testte /viewer istek işleyicisi doğru arşivi seçti, eski koşum kimliği ve yanlış periyot reddedildi. Chrome testinde arşiv seçimi ve dosya listesi yenilenirken ikinci sayfanın korunması geçti. Bu kontroller ayrı test düzeneğindeydi. Gerçek [5] → grafik düğmesi → dış EXE zinciri, son ESC/ENTER davranışı ve yeni 10 saniyelik ilerleme mesajları gerçek konsolda uçtan uca denenmedi. Kullanıcının önceki [5] koşumunda dört bar dosyasının ve NPZ'nin tamamlandığı app.log üzerinden doğrulandı.
- Öncelikli inceleme adayları SingleTrader genel sadeleştirme, çok büyük TXT/CSV bar dosyalarının yazım hızı, Viewer tasarımının birlikte değerlendirilmesi. Yazım ilerleme mesajı eklendi, hız optimizasyonu yapılmadı. Viewer'da yazım durumu dosya boyutundan tahmin ediliyor. Sabit STB adı üzerine yeni koşum yazılırsa arşiv eşleşmesini tekrar kontrol et.
- Sonraki büyük adaylar SingleTraderOptimizer ve MultipleTrader. Henüz uygulanmadı. Pyramiding, parçalı kapatma, sermaye/teminat kontrolü ve risk bazlı miktar ertelendi. Kullanıcı için sabit lot yeterli. Diğer işler docs/design/TODO.md içinde.

## Arşiv — 24 Aralık 2026 önceki notlar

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
