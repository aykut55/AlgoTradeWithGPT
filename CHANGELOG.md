# AlgoTradeWithGPT · Değişiklik geçmişi

**21 Aralık 2026 – 1 Ocak 2027** · 71 commit · [`812299d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/812299d2bd7078d0b26de9294b4e2bf6995d5926) → [`744cf2d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/744cf2d3b9fa0eef09f77a87a0360c4b46207151)

Kayıtlar en yeni geliştirmeden ilk sürüme doğru sıralandı. Özetler commit mesajları, dosya farkları ve sürümle birlikte kaydedilen proje notlarından derlendi. Her kayıtta kullanım etkisi, teknik değişiklikler ve ilgili sürümdeki kaynak dosyalar birlikte verildi. Kısa kimlikler GitHub üzerindeki commitlere, dosya adları o committeki sürüme gider. Yerel inceleme için örneğin `git show 96db599` kullanılabilir.

Menü numaraları ve varsayılan ayarlar ilgili sürüme aittir. Güncel kullanım için [tasarım belgelerine](docs/design/README.md), henüz uygulanmamış işler için [yapılacaklar listesine](docs/design/TODO.md) bakılabilir.

## Konuya göre başlangıç noktaları

| Konu | İlgili kayıtlar |
|---|---|
| Belgeleme ve çevrimdışı kurulum | [68](#k68) · [70](#k70) |
| Veri ve yapılandırma | [69](#k69) · [02](#k02) · [03](#k03) · [12](#k12) · [13](#k13) |
| İşlem motoru | [06](#k06) · [07](#k07) · [09](#k09) · [49](#k49) · [50](#k50) |
| Strateji ve göstergeler | [70](#k70) · [71](#k71) · [18](#k18) · [22](#k22) · [29](#k29) · [30](#k30) · [31](#k31) |
| Grafik ve geçmiş kayıtlar | [04](#k04) · [23](#k23) · [24](#k24) · [26](#k26) · [28](#k28) |
| Optimizasyon | [34](#k34) · [36](#k36) · [41](#k41) · [42](#k42) · [48](#k48) |
| CSX ve diller arası iletişim | [37](#k37) · [39](#k39) · [40](#k40) · [62](#k62) |
| ZigZag | [43](#k43) · [44](#k44) · [46](#k46) · [47](#k47) |
| Çoklu ve teyitli hesaplar | [51](#k51) · [53](#k53) · [54](#k54) · [55](#k55) · [57](#k57) · [58](#k58) |
| Tarama, sorgu ve Replay | [59](#k59) · [61](#k61) · [63](#k63) · [64](#k64) · [65](#k65) |
| Regresyon, portföy ve risk | [66](#k66) · [67](#k67) |

<a id="gunler"></a>

## Günlük dizin

| Tarih | Commit | Kapsam |
|---|---:|---|
| [01.01.2027](#d20270101) | 4 | Geçmiş, CSV, harici gösterge paketleri, CSharpBridge ve Replay |
| [31.12.2026](#d20261231) | 4 | Sorgu kataloğu, Replay, regresyon, portföy ve Walk-Forward |
| [30.12.2026](#d20261230) | 7 | Teyitli çoklu hesap, Scanner, sinyal kaydı, köprü ve Query |
| [29.12.2026](#d20261229) | 3 | Teyitli işlem, optimizasyon ve renk paletleri |
| [28.12.2026](#d20261228) | 8 | Dönüş analizi, yaşam döngüsü, MultipleTrader ve MTB |
| [27.12.2026](#d20261227) | 4 | Paralel optimizasyon, HeatMap ve ZigZag |
| [26.12.2026](#d20261226) | 1 | Optimization Viewer ve aday tekrarı |
| [25.12.2026](#d20261225) | 11 | Strateji kataloğu, grafik araçları, optimizasyon ve CSX |
| [24.12.2026](#d20261224) | 11 | WebChart, STB, Report Viewer ve StrategyBase |
| [23.12.2026](#d20261223) | 10 | İstatistik, profil yönetimi, rapor ve sinyaller |
| [22.12.2026](#d20261222) | 6 | Veri modları, grafik, strateji motoru ve pozisyonlar |
| [21.12.2026](#d20261221) | 2 | İlk depo, çözüm, loglama ve veri okuyucu |

### Belgelenmiş test sonuçlarından seçmeler

Bu sayılar ilgili sürümdeki kapsamı gösterir. Aynı test birden fazla sürümde çalıştırıldığı için sayılar toplanmaz.

| Kayıt | Kapsam | Kaydedilen sonuç |
|---|---|---|
| [09](#k09) ve [10](#k10) | Birleşme öncesi iki ayrı dal | 448 ve 95 sentetik kontrol |
| [37](#k37) | CSX ve menü eşitliği | 10 test geçti. 512 barlık kesit kullanıldı. |
| [48](#k48) | Metrik karşılaştırması ve ZigZag | 57 .NET testi geçti. Son arayüz düzenlemesinin sınırı kayıtta belirtildi. |
| [54](#k54) | Teyitli tekli işlem | 110 Release testi geçti. Son eşik değişikliği ayrıca açıklandı. |
| [61](#k61) | Hazır sinyallerin oynatılması | 138 otomatik test geçti. |
| [62](#k62) | CSharpBridge | 141 otomatik test ve üç dilde 2.040.966 barlık karşılaştırma kaydedildi. |
| [64](#k64) | Sorgular ve arşivler | 190 Release testi geçti. |
| [65](#k65) | Çevrimdışı Replay | 195 Release testi geçti. |
| [66](#k66) | Piyasa regresyonları | 288 Release testi geçti. |
| [67](#k67) | Portföy, risk ve Walk-Forward | 303 .NET ve 11 JavaScript testi geçti. |
| [71](#k71) | Betikler, köprü ve Replay | 320 test ve iki ek yerel kontrol geçti. |

### Kayıtlar nasıl okunur?

- Test sonuçları ilgili commit mesajından veya o tarihte eklenen proje notlarından alındı. Test dosyası bağlantısı kapsamı gösterir. Geçmiş sürümler bu belge için yeniden çalıştırılmadı.
- Dosya sayısı ve satır değişimi ilk ebeveyne göre hesaplandı. İlk kayıt boş ağaçla karşılaştırıldı. İkili dosyalarda satır sayılmadı. Paralel dalların ortak çalışmaları nedeniyle bu sayılar toplanarak proje büyüklüğü hesaplanmamalıdır.
- 09 ve 10 numaralı kayıtlar aynı ebeveynden ayrıldı. 11 numaralı kayıt birleşmeyi gösterir. Kayıt numaraları en eski committen başlayarak Git’in topolojik sırasına göre verildi.

<a id="d20270101"></a>

## 01.01.2027 · Veri uyumluluğu, harici göstergeler ve CSX araçları

- [71 · Gösterge envanteri, CSharpBridge ve Replay araçları](#k71)
- [70 · Harici gösterge örnekleri ve çevrimdışı NuGet](#k70)
- [69 · Farklı CSV üreticilerinin tarih ve periyot başlıkları](#k69)
- [68 · Git geçmişinin ilk ayrıntılı dökümü](#k68)

<a id="k71"></a>

### 71 · Gösterge envanteri, CSharpBridge ve Replay araçları

[`744cf2d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/744cf2d3b9fa0eef09f77a87a0360c4b46207151) · 01.01.2027 · 20 dosya · +2.164 / −16 satır

Yerleşik 132 katalog kaydının giriş ve çıktıları çıkarıldı. Dört harici paketin API adları ile incelenen Git sürümleri 1.414 satırda karşılaştırıldı. Yalnız kaynakta bulunan yöntemler ayrıca gösterildi. Ad eşleşmeleri sayısal eşdeğerlik olarak değerlendirilmedi.

[8] → [1] altında 14 ile veri okuma, EMA kesişimi, SMA yön filtresi, hesaplama, çizim, CSV/JSON ve STB adımları yönetildi. 15 ile ortam ve yüklü veri tanılaması eklendi. Her iki betiğe CSharpBridge üzerinden pipeline ve diagnostic kimlikleriyle erişim sağlandı.

16 ile strateji başına STB ve [9m] listesi oluşturuldu. 17 ile listeler kaynaklar korunarak birleştirildi, etiket ve panel seçimi düzenlendi. CustomConsensus örneğine ilk çocuk, tam uzlaşma ve ağırlıklı oy seçenekleri eklendi.

320 test geçti. İki ek denemede 512 barlık grafik Chromium üzerinde incelendi ve 2.050.990 barlık iki strateji için 211,59 MiB arşiv 9,88 saniyede oluşturulup doğrulandı. Bu süre tek yerel ölçüme aittir.

**İlgili dosyalar** · [`IndicatorComparison.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/744cf2d3b9fa0eef09f77a87a0360c4b46207151/docs/design/IndicatorComparison.md) · [`ScriptTools.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/744cf2d3b9fa0eef09f77a87a0360c4b46207151/docs/design/ScriptTools.md) · [`ScriptToolsTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/744cf2d3b9fa0eef09f77a87a0360c4b46207151/codes/tests/AlgoTrade.Tests/ScriptToolsTests.cs)

[Günlük dizine dön](#gunler)

<a id="k70"></a>

### 70 · Harici gösterge örnekleri ve çevrimdışı NuGet

[`bd323dc`](https://github.com/aykut55/AlgoTradeWithGPT/commit/bd323dc21e33380effcada97c454a6b484194cd5) · 01.01.2027 · 78 dosya · +380 / −9 satır

[8] Script Manager ile koşumlar, harici göstergeler ve özel yollar ayrıldı. [20] ve [20a–d] ile QuanTAlib 1.0.0, OoplesFinance 1.1.0, FacioQuo 3.2.0 ve TaLibStandard 3.6.2 için bağımsız CSX örnekleri çalıştırılabilir hale getirildi. Ek derleme referansları örneklerin bulunduğu dizinle sınırlandırıldı.

256 barlık serinin son 64 barında EMA(20) ve SMA(20) denetlendi. Paket ve Git revizyonları ayrı kaydedildi. IndicatorManager korundu.

Çevrimdışı derleme için 54 NuGet arşivi (83,20 MiB), yerel kaynak ayarı ve PowerShell güncelleyicisi eklendi. Boş önbellekle yedi proje uyarısız derlendi. Seçili dokuz test geçti.

**İlgili dosyalar** · [`NuGet.config`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bd323dc21e33380effcada97c454a6b484194cd5/NuGet.config) · [`UpdateOfflineNuGet.ps1`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bd323dc21e33380effcada97c454a6b484194cd5/codes/UpdateOfflineNuGet.ps1) · [`ExternalIndicators.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bd323dc21e33380effcada97c454a6b484194cd5/docs/design/ExternalIndicators.md) · [`OfflineNuGet.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bd323dc21e33380effcada97c454a6b484194cd5/docs/design/OfflineNuGet.md)

[Günlük dizine dön](#gunler)

<a id="k69"></a>

### 69 · Farklı CSV üreticilerinin tarih ve periyot başlıkları

[`2e39d21`](https://github.com/aykut55/AlgoTradeWithGPT/commit/2e39d2139da494fb60b5f400005fe191f028672d) · 01.01.2027 · 3 dosya · +55 / −1 satır

Başlangiç Tarihi ve Başlangıç Tarihi anahtarları Baslangic_Tarihi alanına eşlendi. Haftalık 10080, aylık 43200 ve yıllık 525600 değerleri H, A ve Y olarak okundu. Ham başlıklar ve yanlış sembol veya periyodu reddeden denetim korundu.

Eski ve yeni veri dizinlerinin her birinde 12 periyot doğrulandı. Altı kalıcı örnek ve iki yerel kontrol geçti. refProje karşılaştırmasında portföy betiğinin numarası güncellendi.

**İlgili dosyalar** · [`StockDataReader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2e39d2139da494fb60b5f400005fe191f028672d/codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs) · [`CsvMetadataTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2e39d2139da494fb60b5f400005fe191f028672d/codes/tests/AlgoTrade.Tests/CsvMetadataTests.cs)

[Günlük dizine dön](#gunler)

<a id="k68"></a>

### 68 · Git geçmişinin ilk ayrıntılı dökümü

[`3928746`](https://github.com/aykut55/AlgoTradeWithGPT/commit/39287469f91db088ca89c912f7c84c2889569841) · 01.01.2027 · 2 dosya · +2.825 / −1 satır

21–31 Aralık 2026 arasındaki ilk 67 kayıt commit mesajları ve dosya farklarıyla belgelendi. Konu ve tarih dizinleri, sürüme sabitlenmiş GitHub bağlantıları, kullanım etkileri ve tarihsel test sonuçları eklendi.

TODO içinde geçmişi belgeleme işi kapatıldı. Git geçmişi ve uygulamanın çalışma biçimi değiştirilmedi.

**İlgili dosyalar** · [`CHANGELOG.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/39287469f91db088ca89c912f7c84c2889569841/CHANGELOG.md) · [`TODO.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/39287469f91db088ca89c912f7c84c2889569841/docs/design/TODO.md)

[Günlük dizine dön](#gunler)

<a id="d20261231"></a>

## 31.12.2026 · Sorgu kataloğu, Replay, regresyon, portföy ve Walk-Forward

- [67 · PortfolioTrader, karşılaştırma ve Walk-Forward](#k67)
- [66 · Kalıcı piyasa regresyonları ve Query doğrulaması](#k66)
- [65 · Çevrimdışı Replay listeleri ve teyit adları](#k65)
- [64 · 34 sorgu, arşiv grafikleri ve STB üzerinden Replay](#k64)

<a id="k67"></a>

### 67 · PortfolioTrader, karşılaştırma ve Walk-Forward

[`c1f3969`](https://github.com/aykut55/AlgoTradeWithGPT/commit/c1f39694b9efccd1bf95a2f443b9f7120c524ea2) · 31.12.2026 · 59 dosya · +3.098 / −36 satır

Ortak sermayeli hesaplar, arşivden çalışan analizler ve kayan eğitim pencereleri aynı sürümde eklendi. Bu üç kullanımın çalışma ve kayıt yolları ayrıldı.

`[18]` portföy koşumunu, `[9n]` kayıtlı stratejilerin karşılaştırmasını, `[19]` standart Walk-Forward akışını açar. `[19b]` ve `[19c]` teyitli hesapları kullanır. `[19a]` tamamlanan sonuçları listeler.

**Bu committeki bölümler**

- [PortfolioTrader](#k67-1) · [Portföy raporları](#k67-2) · [Strategy Comparison](#k67-3) · [Parametre kararlılığı](#k67-4)
- [Benchmark](#k67-5) · [Monte Carlo](#k67-6) · [Korelasyon](#k67-7) · [Walk-Forward](#k67-8)
- [Paralellik ve devam](#k67-9) · [Teyitli Walk-Forward](#k67-10) · [Walk-Forward Viewer](#k67-11) · [Trade Explorer](#k67-12)
- [Piyasa rejimleri](#k67-13) · [Maliyet senaryoları](#k67-14) · [Testler](#k67-15) · [Belgeler](#k67-16)

<a id="k67-1"></a>

#### PortfolioTrader altyapısı oluşturuldu

- Birden fazla sembol, periyot ve stratejinin ortak sermaye üzerinden çalıştırılabilmesi sağlandı.
- SingleTrader ve MultipleTrader hesaplarının aynı portföy içerisinde birlikte kullanılabilmesi desteklendi.
- Farklı periyotlara ait barların kronolojik olarak işlenmesini sağlayan ortak zaman yönetimi geliştirildi.
- Bar açılışı, bar kapanışı ve strateji karar aşamaları ayrıştırıldı.
- Farklı periyotlarda henüz gerçekleşmemiş fiyat bilgilerinin diğer hesaplar tarafından kullanılmasının önüne geçildi.
- Ortak özkaynak, kullanılabilir sermaye, pozisyon büyüklüğü ve hesap bazlı sermaye dağılımı yönetimi eklendi.
- Maksimum eşzamanlı pozisyon sayısı ve maksimum düşüş limitleri eklendi.
- Sermaye yetersizliği ve pozisyon limitleri nedeniyle reddedilen işlemlerin takip edilmesi sağlandı.
- Mevcut SingleTrader ve MultipleTrader çalışma akışları korunarak portföy yönetimi için gerekli entegrasyonlar gerçekleştirildi.

<a id="k67-2"></a>

#### PortfolioTrader konfigürasyonu, raporlama ve Viewer desteği eklendi

- `PortfolioTraderConfig.json` oluşturuldu.
- `AppConfig.json` üzerinden portföy profili seçimi ve parametre override desteği eklendi.
- THYAO, GARAN ve VIP-X030-T hesaplarından oluşan örnek portföy konfigürasyonu hazırlandı.
- SimpleStrategy, SuperTrendStrategy ve MultipleTrader hesaplarının birlikte kullanıldığı örnek çalışma senaryosu oluşturuldu.
- Portföy koşumlarının bağımsız olarak arşivlenmesi sağlandı.
- Portföy özeti, özkaynak geçmişi, hesap sonuçları, açık pozisyonlar, kapanan işlemler ve hizalı TXT raporları eklendi.
- Portfolio Viewer geliştirildi.
- Grafikler, hesap bazlı sonuçlar, işlem filtreleri, sayfalama, arşiv seçimi ve dosya indirme desteği eklendi.
- `13_RunPortfolioTrader.csx` betiği oluşturuldu.
- Konsol menüsüne aşağıdaki seçenekler eklendi.

```text
[18]  Read Data + PortfolioTrader
[18a] Portfolio Viewer - Last Run
[18b] Portfolio Viewer - Archive
```

<a id="k67-3"></a>

#### Strategy Comparison Viewer geliştirildi

- Farklı strateji, sembol, periyot ve koşum sonuçlarının aynı ekran üzerinden karşılaştırılabilmesi sağlandı.
- Mevcut STB arşivlerinin yeniden kullanılmasını sağlayan karşılaştırma altyapısı oluşturuldu.
- Aynı anda sekiz hesaba kadar karşılaştırma desteği eklendi.
- Referans hesap seçimi ve referans hesaba göre metrik farklarının gösterilmesi sağlandı.
- Net getiri, özkaynak ve maksimum düşüş grafiklerinin birlikte görüntülenmesi desteklendi.
- Ortak günler ve tüm dönemler üzerinden karşılaştırma seçenekleri eklendi.
- Strateji parametrelerinin ve işlem ayarlarının karşılaştırılması, yalnızca farklı parametrelerin gösterilmesi sağlandı.
- Sembol ve periyot filtreleri, arşiv arama ve CSV aktarımı eklendi.
- Farklı para birimleri ve uyumsuz tarih aralıkları için kontroller ve kullanıcı bilgilendirmeleri eklendi.
- Report Viewer üzerinden seçili hesabın doğrudan karşılaştırma ekranına taşınması sağlandı.
- Konsol menüsüne `[9n]` Strategy Comparison Viewer eklendi.

<a id="k67-4"></a>

#### Parameter Stability Analysis eklendi

- Optimizasyon adaylarının yakın parametre kombinasyonlarındaki performans kararlılığını inceleyen analiz altyapısı geliştirildi.
- Analiz mevcut optimizasyon kayıtları üzerinden gerçekleştirildi.
- Yeniden optimizasyon çalıştırma gereksinimi ortadan kaldırıldı.
- Tek parametre değişirken diğer parametrelerin sabit tutulduğu komşuluk analizi eklendi.
- ±1, ±2 ve ±3 parametre adımı desteklendi.
- Min, Max, Step ve Values tabanlı optimizasyon aralıkları desteklendi.
- Ortalama, medyan, standart sapma, en kötü komşu ve maksimum performans bozulması hesaplamaları eklendi.
- En kötü performansa göre en dayanıklı 10 adayın sıralanması sağlandı.
- Teyit optimizasyonunda devre dışı kalan eşiklerin ve sınırsız bekleme değerlerinin komşuluk analizine yanlışlıkla dahil edilmesi engellendi.
- Eksik, hatalı, atlanan ve yinelenen kombinasyonlar için kontroller eklendi.
- Sonuç ve karşılaştırma tablolarına doğrudan kararlılık analizi bağlantıları eklendi.
- CSV aktarımı ve görsel performans farkları eklendi.
- Aşağıdaki üç optimizasyon ekranına Parametre Kararlılığı sekmesi entegre edildi.

```text
[9h]  Optimization Viewer
[10g] Confirmed Optimization Viewer
[13g] Confirmed MultipleTrader Optimization Viewer
```

<a id="k67-5"></a>

#### Benchmark Comparison geliştirildi

- Strateji performansının BIST 100, BIST 30 ve al-tut getirileriyle karşılaştırılması sağlandı.
- Referans serilerinin birbirinden bağımsız olarak açılıp kapatılabilmesi desteklendi.
- BIST 100 ve BIST 30 günlük kapanışları mevcut CSV veri altyapısı üzerinden okundu.
- Al-tut getirilerinin ilgili STB arşivindeki fiyatlardan hesaplanması sağlandı.
- STB içerisinden yalnızca günlük kapanışların okunabilmesini sağlayan ReadDailyCloses metodu geliştirildi.
- Gösterge ve işlem dizilerinin tamamının yüklenmesine gerek kalmadan fiyat geçmişine erişim sağlandı.
- Tüm etkin serilerin ortak tarih aralığında normalize edilmesi ve ilk ortak kapanıştan itibaren karşılaştırılması sağlandı.
- Strateji ile referans getirileri arasındaki yüzde puan farkları ve maksimum düşüş değerleri hesaplandı.
- Grafik, özet tablo ve günlük getiri CSV çıktıları eklendi.
- Eksik endeks verilerinin diğer karşılaştırmaları engellememesi sağlandı.

<a id="k67-6"></a>

#### Monte Carlo Simulation altyapısı eklendi

- Kapanmış işlemlerin net kâr ve zarar tutarlarının farklı sıralamalar üzerinden yeniden değerlendirilmesi sağlandı.
- İşlem sıralamasının maksimum düşüş üzerindeki etkisini ölçen simülasyon altyapısı geliştirildi.
- Tekrar sayısı, seed ve maksimum düşüş eşiğinin kullanıcı tarafından belirlenebilmesi sağlandı.
- Tekrarlanabilir simülasyon sonuçları desteklendi.
- Gerçek işlem sırasındaki maksimum düşüş, minimum ve maksimum düşüş, P50, P95 ve P99 değerleri hesaplandı.
- Belirlenen düşüş eşiğine ulaşma ve sermayenin sıfıra veya altına düşme oranları eklendi.
- Maksimum düşüş dağılımı histogramı oluşturuldu.
- Hesaplamaların Web Worker üzerinden arka planda gerçekleştirilmesi sağlandı.
- İlerleme takibi, durdurma ve CSV aktarımı eklendi.

<a id="k67-7"></a>

#### Correlation Matrix geliştirildi

- Strateji ve sembol getirileri arasındaki korelasyonların hesaplanması sağlandı.
- Günlük net özkaynak ve sembol kapanış fiyatları üzerinden iki farklı korelasyon hesaplama seçeneği eklendi.
- Ortak işlem günleri üzerinden günlük getiri serileri oluşturuldu.
- Pearson korelasyon katsayıları hesaplandı.
- Pozitif ve negatif korelasyonların renk skalasıyla gösterildiği dinamik korelasyon matrisi eklendi.
- Eksik tarih, yetersiz veri ve sabit getiri serileri için kontroller eklendi.
- Korelasyon sonuçlarının CSV olarak dışa aktarılması sağlandı.

<a id="k67-8"></a>

#### Walk-Forward Optimization ve Out-of-Sample altyapısı geliştirildi

- Mevcut SingleTrader optimizasyon motoru ve OptimizationPlan altyapısı yeniden kullanılarak Walk-Forward optimizasyonu geliştirildi.
- Eğitim ve örneklem dışı sınama dönemlerinin birbirinden bağımsız çalıştırılması sağlandı.
- Kayan eğitim pencereleri ve çakışmayan sınama dönemleri oluşturuldu.
- Her eğitim döneminde seçilen en iyi parametre kombinasyonunun sonraki sınama döneminde bağımsız olarak çalıştırılması sağlandı.
- Eğitim döneminden sınama dönemine pozisyon, sermaye ve geçici gösterge durumlarının taşınması engellendi.
- Gelecekteki fiyat bilgilerinin eğitim sırasında kullanılmasını önleyen veri ayrımı gerçekleştirildi.
- NetReturnPercent, NetProfit, SharpeRatio ve MaxDrawdownPercent seçim metrikleri desteklendi.
- Minimum kapalı işlem sayısı filtresi eklendi.
- Mevcut sabit ve optimize edilen strateji ve işlem parametrelerinin kullanılması sağlandı.
- `AppConfig.json` içerisine WalkForward ayarları eklendi.

```text
TrainingBars  = 20000
TestBars      = 5000
Windows       = 3
Metric        = NetReturnPercent
MinimumTrades = 1
StartMode     = Auto
```

<a id="k67-9"></a>

#### Walk-Forward paralel çalışma ve devam mekanizması eklendi

- ParallelEnabled ve ThreadCount ayarlarının ilgili optimizasyon profilinden alınması sağlandı.
- Her çalışan için bağımsız SingleTrader ve IndicatorManager oluşturuldu.
- Paralel sonuçların aday numarası sırasına göre değerlendirilmesi sağlandı.
- Eşit puanlı adaylarda deterministik seçim mekanizması korundu.
- Auto, New ve Continue çalışma seçenekleri eklendi.
- Tamamlanan eğitim pencereleri, mevcut en iyi aday, uygun aday sayısı ve sonraki kombinasyon bilgileri kaydedildi.
- Kesintiye uğrayan optimizasyonun kaydedilen noktadan devam edebilmesi sağlandı.
- Devam sırasında çalışan sayısının değiştirilebilmesi desteklendi.
- Veri, strateji kaynağı, optimizasyon aralıkları, işlem parametreleri ve pencere ayarlarının uyumluluğu kontrol edildi.
- Uyumsuz girdilerle mevcut koşumun devam ettirilmesi engellendi.
- Geçici dosya üzerinden güvenli devam kaydı güncellemesi eklendi.
- Aynı koşum türünde eşzamanlı dosya yazımını önleyen kilit mekanizması oluşturuldu.

<a id="k67-10"></a>

#### Confirmed SingleTrader ve Confirmed MultipleTrader için Walk-Forward desteği eklendi

- Mevcut ConfirmedOptimization altyapısı Walk-Forward akışına entegre edildi.
- Sanal strateji ve MultipleTrader bileşke parametrelerinin sabit tutulması sağlandı.
- Her eğitim ve sınama dönemi için sanal hesapların ilgili veri diliminde bağımsız olarak hazırlanması sağlandı.
- Sanal sinyallerin paralel çalışanlar arasında paylaşılması ve gerçek teyit hesaplarının bağımsız çalıştırılması desteklendi.
- AL, SAT ve her iki yön için mevcut teyit optimizasyon ayarlarının kullanılması sağlandı.
- Normal, teyitli tekli ve teyitli çoklu koşumlar için bağımsız devam kayıtları oluşturuldu.
- Üç çalışma türünde de paralel optimizasyon ve kesintiden devam desteği sağlandı.

<a id="k67-11"></a>

#### Walk-Forward Viewer ve arşiv yönetimi geliştirildi

- Eğitim ve sınama getirilerinin aynı grafik üzerinde karşılaştırılması sağlandı.
- Pencere bazlı eğitim ve sınama tarihleri, seçilen adaylar, parametreler, işlem sayıları, net sonuçlar ve maksimum düşüş değerleri gösterildi.
- Ortalama eğitim ve sınama getirileri, pozitif sınama sayısı, en kötü sınama ve maksimum sınama düşüşü özetleri eklendi.
- Koşum türü ve çalışan sayısı bilgileri eklendi.
- JSON ve CSV çıktılarının `outputs/walkForward` altında bağımsız olarak arşivlenmesi sağlandı.
- Önceki koşumların Viewer üzerinden yeniden açılması desteklendi.
- Konsol menüsüne aşağıdaki seçenekler eklendi.

```text
[19]  Read Data + Walk-Forward Optimization
[19a] Walk-Forward Viewer - Last Run / Archive
[19b] Walk-Forward - Confirmed SingleTrader
[19c] Walk-Forward - Confirmed MultipleTrader
```

<a id="k67-12"></a>

#### Trade Explorer ve işlem geçmişi geliştirmeleri gerçekleştirildi

- Strategy Comparison Viewer üzerinden seçili STB hesabının doğrudan işlem geçmişinde açılması sağlandı.
- Mevcut işlem geçmişi, detay ekranı ve OHLC inceleme altyapısı yeniden kullanıldı.
- Brüt kâr/zarar, komisyon, işlem miktarı ve giriş fiyatı için minimum ve maksimum değer filtreleri eklendi.
- Mevcut tarih, saat, yön, sonuç, süre, MAE ve MFE filtreleriyle birlikte kullanım desteklendi.
- Filtrelenmiş işlem sonuçlarının ek analizlere aktarılması sağlandı.
- Filtre temizleme sonrasında analiz tablolarının eski sonuçları göstermesine neden olan güncelleme problemi giderildi.

<a id="k67-13"></a>

#### Market Regime Analysis eklendi

- İşlemlerin giriş tarihindeki piyasa koşullarına göre sınıflandırılması sağlandı.
- Yükselen, düşen, yatay, oynak ve yetersiz geçmiş kategorileri oluşturuldu.
- Günlük kapanış sayısı, trend eşiği ve günlük standart sapma eşiğinin kullanıcı tarafından belirlenebilmesi sağlandı.
- Sınıflandırmada yalnızca işlem girişinden önceki kapanışlar kullanılarak gelecekteki fiyat bilgisinin etkisi engellendi.
- Her piyasa rejimi için işlem sayısı, kazanma oranı, komisyon, net sonuç ve maksimum düşüş hesaplandı.
- İşlem filtreleriyle birlikte çalışma ve CSV aktarımı desteklendi.

<a id="k67-14"></a>

#### Scenario Testing altyapısı eklendi

- Mevcut kapalı işlemler üzerinde farklı işlem maliyetlerinin karşılaştırılabilmesi sağlandı.
- Komisyon çarpanı ve birim başına ek kayma parametreleri eklendi.
- Mevcut koşum, yalnız komisyon değişimi, yalnız kayma değişimi ve birleşik maliyet senaryoları oluşturuldu.
- Giriş ve çıkış yönlerindeki kayma maliyetlerinin işlem miktarına göre hesaplanması sağlandı.
- Her senaryo için işlem sayısı, kazanma oranı, toplam komisyon, ek kayma, net kâr/zarar ve maksimum düşüş hesaplandı.
- Filtrelenmiş işlemler üzerinden senaryo analizi ve CSV aktarımı desteklendi.

<a id="k67-15"></a>

#### Regresyon testleri ve doğrulama çalışmaları genişletildi

- PortfolioTrader, Strategy Comparison, Parameter Stability, Benchmark Comparison ve Walk-Forward testleri eklendi.
- Monte Carlo, korelasyon, piyasa rejimi ve işlem maliyeti hesaplamaları için bağımsız JavaScript testleri oluşturuldu.
- Walk-Forward sınama sonuçları bağımsız SingleTrader koşumlarıyla karşılaştırıldı.
- Sınama verilerinin değiştirilmesinin eğitim sonucunu ve seçilen parametreleri etkilemediği doğrulandı.
- Seri ve paralel optimizasyon sonuçlarının eşitliği kontrol edildi.
- Üç çalışma türünde yarıda kesme, farklı çalışan sayısıyla devam etme ve uyumsuz girdilerin reddedilmesi doğrulandı.
- Gerçek VİOP verisiyle üçer eğitim ve sınama penceresi çalıştırıldı.

```text
SingleTrader                3 × 1600 aday
Confirmed SingleTrader      3 × 5625 aday
Confirmed MultipleTrader    3 × 5625 aday
```

- Chromium üzerinden Viewer ekranları, grafikler, filtreler, arşiv geçişleri ve CSV indirme işlemleri kontrol edildi.
- .NET 10 Release ortamında 303 test başarıyla tamamlandı.
- 11 JavaScript hesaplama testi başarıyla tamamlandı.
- Derleme hata ve uyarıları kontrol edildi.
- CRLF satır sonları ve dosya kodlamaları doğrulandı.

<a id="k67-16"></a>

#### Mimari belgeler ve geliştirme listesi güncellendi

- `PortfolioTrader.md` oluşturuldu.
- `StrategyComparison.md` oluşturuldu.
- `WalkForward.md` oluşturuldu.
- `Trader.md`, `MultipleTrader.md` ve `Optimization.md` güncellendi.
- `RunScripts.md` ve mimari `README.md` güncellendi.
- Yeni menü seçenekleri, çalışma parametreleri, hesaplama yöntemleri, arşiv yapıları ve devam mekanizmaları belgelendi.
- `TODO.md` içerisindeki tamamlanan portföy ve analiz geliştirmeleri işaretlendi.

> Portföy belgesindeki örnek koşumda 404.143 bar ve 303.489 zaman adımı işlendi. 8.714 işlem kapandı ve son değerlemeye iki açık pozisyon dahil edildi. Bu değerler ilgili veri ve profile aittir.

> Walk-Forward pencerelerinde hesaplar bağımsız başlatıldı. Ek sembol veya periyot isteyen stratejiler için ayrı zaman eşleme desteği bu sürümde yoktu. Scenario Testing mevcut işlemlerin maliyetlerini değiştirir. Monte Carlo aynı net işlem tutarlarını farklı sıralarda değerlendirir.

**İlgili dosyalar** · [`PortfolioTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/src/AlgoTrade.Core/Trading/Traders/PortfolioTrader.cs) · [`WalkForward.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/src/AlgoTrade.Core/Trading/Optimization/WalkForward.cs) · [`PortfolioArchive.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/src/AlgoTrade.Core/Trading/Reports/PortfolioArchive.cs) · [`StrategyComparisonViewer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/src/AlgoTrade.ReportViewer/StrategyComparisonViewer.cs) · [`PortfolioTraderConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/inputs/configs/appConfig/PortfolioTraderConfig.json) · [`WalkForward.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/docs/design/WalkForward.md) · [`PortfolioTrader.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/docs/design/PortfolioTrader.md)

**Test dosyaları** · [`ParameterStabilityTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/AlgoTrade.Tests/ParameterStabilityTests.cs) · [`PortfolioTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/AlgoTrade.Tests/PortfolioTests.cs) · [`StrategyComparisonTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/AlgoTrade.Tests/StrategyComparisonTests.cs) · [`WalkForwardTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/AlgoTrade.Tests/WalkForwardTests.cs) · [`Benchmark.test.cjs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/Benchmark.test.cjs) · [`ParameterStability.test.cjs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/ParameterStability.test.cjs) · [`RiskTools.test.cjs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c1f39694b9efccd1bf95a2f443b9f7120c524ea2/codes/tests/RiskTools.test.cjs)

[Günlük dizine dön](#gunler)

<a id="k66"></a>

### 66 · Kalıcı piyasa regresyonları ve Query doğrulaması

[`1ea0cc6`](https://github.com/aykut55/AlgoTradeWithGPT/commit/1ea0cc62e37e7835efb254cc6116ca7335de49ae) · 31.12.2026 · 18 dosya · +5.185 / −12 satır

Tekrarlanabilir veri kesitleri ve beklenen sonuçlar test altyapısına alındı. Entry Confirmation ile referans projedeki EquityCurveFilter arasındaki davranış farkları belgelendi.

`RunMarketRegression.bat` ile piyasa regresyonları çalıştırılabilir. Katalog ve gerçek veri karşılaştırmaları ayrı değerlendirildi. Mevcut ConfirmationStrategy korundu.

#### Entry Confirmation ve EquityCurveFilter

- refProje EquityCurveFilter ile mevcut Entry Confirmation mekanizmasının çalışma prensipleri ve mimari farklılıkları karşılaştırıldı.
- ProfitOnly, LossOnly ve Both seçeneklerinin eşik hesaplamaları incelendi.
- AL ve SAT yönlerinde yüzdesel ve tutar bazlı 108 eşik karşılaştırması gerçekleştirildi.
- NextBarOpen ve CurrentBarClose için dört emir zamanlama senaryosu doğrulandı.
- Mevcut ConfirmationStrategy mimarisinin korunmasına ve ayrı bir EquityCurveFilter sınıfı oluşturulmamasına karar verildi.

#### Kalıcı regresyon test altyapısı

- THYAO ve VIP-X030-T gerçek piyasa verileri üzerinden oluşturulan regresyon testlerinin kapsamı ve kullanım yöntemi belgelendi.
- SingleTrader, MultipleTrader, Confirmed SingleTrader ve Confirmed MultipleTrader sonuçlarının karşılaştırma yöntemleri açıklandı.
- Query, Strategy Scanner, Query Scanner ve optimizasyon sonuçlarının doğrulama yöntemleri belgelendi.
- Beklenen sonuçların saklanması, ilk farklı barın tespit edilmesi ve regresyon raporlarının incelenmesi tarif edildi.
- Gelecekte yapılacak geliştirmelerin mevcut işlem sonuçlarına etkisinin nasıl kontrol edileceği açıklandı.

#### Query ve Strategy uzun dönem karşılaştırmaları

- 34 sorgunun v1 ve v2 profilleri iki farklı piyasa serisinde doğrulandı.
- THYAO 5 dakikalık 265.225 bar ve VIP-X030-T 5 dakikalık 567.983 bar üzerinden toplam 56.658.144 profil ve bar karşılaştırması gerçekleştirildi.
- 136 profil sonucunun hazır bar, eşleşme, ilk ve son eşleşme ve filtrelenen sinyal sayıları tablo halinde kaydedildi.
- StrategyAndQuery ve QueryOnly çalışma modlarının sonuçları karşılaştırıldı.
- Ham AL ve SAT sinyalleri, gösterge değerleri ve hazırlık süreleri doğrulandı.
- SimpleHYLY sorgusunun alternatif sinyal modlarında AL ve SAT üretimi kontrol edildi.

#### Query ve Strategy filtre doğrulamaları

- Gün, saat ve seans sonu filtreleri karşılaştırıldı.
- Başlangıç ve bitiş saatlerinin dahil veya hariç tutulduğu durumlar ile gece yarısını geçen seans aralıkları doğrulandı.
- Query ve Strategy arasındaki bar açılış ve kapanış zamanı kaynaklı filtre farklılıkları belgelendi.
- Mevcut sinyal üretim ve işlem gerçekleştirme davranışları korundu.

#### Scanner ve Viewer doğrulamaları

- Query Scanner Viewer ve Strategy Scanner Viewer canlı sunucu bağlantıları doğrulandı.
- Canlı tarama sonuçları, piyasa filtreleri ve CSV dışa aktarımı Chromium üzerinden kontrol edildi.
- Arşivden seçilen tarama sonuçlarının yeniden çalıştırılması doğrulandı.
- Query Report Viewer eşleşme kayıtları ve OHLC grafik bağlantıları kontrol edildi.
- Strategy Scanner üzerinden oluşturulan STB dosyasının Report Viewer içerisinde doğru hesapla açıldığı doğrulandı.

#### Geriye dönük uyumluluk ve bellek kontrolleri

- Query yapılandırmaları ve sorgu betikleri bulunmayan eski çalışma düzeninin SingleTrader uyumluluğu doğrulandı.
- İşlem sayısı, net sonuç, komisyon ve işlenen bar sayılarının korunduğu kontrol edildi.
- 567.983 bar üzerinde tekrarlanan dört QueryOnly koşumunun bellek tüketimi ve durum temizliği incelendi.
- Her koşumda 10.195 eşleşme ve sıfır işlem üretildiği doğrulandı.

#### Dokümantasyon ve proje takibi

- `MarketRegression.md` ve `QueryAcceptance.md` belgeleri hazırlandı.
- `Query.md` ve `QueryRoadmap.md` güncellendi.
- refProje özellik karşılaştırması genişletildi.
- Mimari dokümantasyon bağlantıları ve TODO listesi güncellendi.
- Yerel .NET 10 Release test paketinde 288 test başarıyla tamamlandı.
- Mevcut işlem motoru, stratejiler ve kullanıcı konfigürasyonları korundu.

**İlgili dosyalar** · [`RunMarketRegression.bat`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/codes/tests/RunMarketRegression.bat) · [`MarketRegression.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/docs/design/MarketRegression.md) · [`QueryAcceptance.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/docs/design/QueryAcceptance.md)

**Test dosyaları** · [`ConfirmationParityTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/codes/tests/AlgoTrade.Tests/ConfirmationParityTests.cs) · [`MarketRegressionTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/codes/tests/AlgoTrade.Tests/MarketRegressionTests.cs) · [`QueryAcceptanceTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/codes/tests/AlgoTrade.Tests/QueryAcceptanceTests.cs) · [`ScannerViewerTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/codes/tests/AlgoTrade.Tests/ScannerViewerTests.cs) · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1ea0cc62e37e7835efb254cc6116ca7335de49ae/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k65"></a>

### 65 · Çevrimdışı Replay listeleri ve teyit adları

[`45d1b7e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04) · 31.12.2026 · 39 dosya · +752 / −240 satır

Arşivlenmiş hesaplar bir oynatma listesinde bir araya getirildi. Teyit koşullarının adları sadeleştirilirken eski kayıtların okunması için ad eşlemesi eklendi.

`[9m]` ile diskteki bir liste seçilebildi. Önceden FirstReached olarak kaydedilmiş bir koşul yeni adlandırmada Both olarak yorumlandı.

#### Offline Replay Playlist

- Mevcut STB arşivlerinin stratejiler yeniden çalıştırılmadan ortak grafik üzerinde karşılaştırılabilmesi sağlandı.
- Ana menüye `[9m]` Offline Replay Playlist seçeneği eklendi.
- ReplayPlaylist ve ReplayTrack sınıfları oluşturuldu.
- Kayıtlı oynatma listelerinin diskten otomatik bulunması sağlandı.
- STB dosyalarının alt klasörlerle birlikte taranması ve seçim ekranında sembol, periyot, strateji ve bar sayılarının gösterilmesi sağlandı.
- SingleTrader arşivlerinin ve MultipleTrader ana ve çocuk hesaplarının aynı oynatma listesinde kullanılabilmesi sağlandı.
- Birden fazla STB dosyasının istenilen sırada seçilmesi, isimlendirilmesi, kaydedilmesi ve yeniden açılması sağlandı.
- Oynatma listeleri `outputs/replayPlaylists` dizininde JSON formatında saklanacak şekilde düzenlendi.
- Kaynak STB dosyalarının gereksiz yere çoğaltılması önlendi.
- Kaynak dosya değişikliklerinin SHA256 ile denetlenmesi sağlandı.
- Sembol, periyot, bar sayısı, zaman ve OHLC uyumluluk kontrolleri eklendi.
- Eksik, değiştirilmiş, yinelenen veya uyumsuz arşivlerin kullanılması engellendi.
- Mevcut STB dosya formatı ve tekli arşiv açma davranışı korundu.

#### Replay grafikleri ve hesap karşılaştırması

- Birden fazla hesabın aynı zaman ekseninde karşılaştırılması sağlandı.
- Replay Net Getiri, Net Getiri %, Pozisyon, Sinyal, Gerçekleşen Net K/Z ve Açık Net K/Z panelleri eklendi.
- Görüntülenecek panellerin ve sıralarının oynatma listesi üzerinden belirlenebilmesi sağlandı.
- Grafik renklerinin mevcut PlotColors ayarlarından alınması sağlandı.
- İlk seçilen STB dosyası ana grafik ve rapor hesabı olarak belirlendi.
- Replay hesaplarının OHLC üzerindeki gerçekleşen pozisyonlarının ayrı ayrı görüntülenebilmesi sağlandı.
- Grafik araç çubuğuna Replay hesap seçim menüsü eklendi.
- Seçilen hesaba göre mum renklerinin ve pozisyon giriş seviyelerinin güncellenmesi sağlandı.
- Sinyalleri gizleme seçeneği eklendi.
- Hesap değişimi sırasında mevcut grafik görünüm aralığı korundu.
- Pozisyon paneli kapalıyken de OHLC hesap seçiminin çalışması sağlandı.
- Replay karşılaştırma panellerinin hesap seçiminden bağımsız olarak tüm hesapları göstermesi sağlandı.

#### WebChart panel yönetimi

- Replay modunda başlangıç görünümü OHLC ve Replay karşılaştırma panelleriyle sadeleştirildi.
- Normal analiz panelleri varsayılan olarak gizlendi.
- Panels menüsüne Replay ve Ana hesabın panelleri görünüm seçenekleri eklendi.
- Standart analiz panellerinin tek tek veya toplu olarak yeniden açılabilmesi sağlandı.
- Full görünümünde normal ve Replay panellerinin birlikte görüntülenmesi sağlandı.
- Normal analiz panellerinin hangi hesaba ait olduğu belirtildi.
- Replay grafik düzeninin diğer grafik düzenlerinden bağımsız saklanması sağlandı.
- Panels düğmesinin hemen sağına Ekrana Sığdır onay kutusu eklendi.
- Araç çubuğundaki ve menü içerisindeki Ekrana Sığdır seçeneklerinin eşzamanlı çalışması sağlandı.
- Ortak WebChart altyapısını kullanan grafiklerde aynı kısayol kullanılabilir hale getirildi.

#### Entry Confirmation parametreleri

- Teyit parametreleri daha anlaşılır hale getirilerek refProje isimlendirmeleriyle uyumlu şekilde yeniden adlandırıldı.
- FavorableOnly yerine ProfitOnly kullanıldı.
- AdverseOnly yerine LossOnly kullanıldı.
- FirstReached yerine Both kullanıldı.
- Favorable yerine ProfitConfirmationThreshold kullanıldı.
- Adverse yerine LossConfirmationThreshold kullanıldı.
- ConfirmedTraderConfig ve EntryConfirmationConfig profilleri güncellendi.
- Confirmed SingleTrader ve Confirmed MultipleTrader optimizasyon profilleri güncellendi.
- ConfirmationStrategy parametre tanımları, CSX betikleri, konsol çıktıları ve analiz ekranları yeni isimlerle uyumlu hale getirildi.
- AL ve SAT yönlerinin bağımsız yapılandırılması korundu.
- Kâr ve zarar eşiklerinin mevcut hesaplama mantığı korundu.
- Both seçiminde ilk ulaşılan eşiğin teyit üretmesi sağlandı.
- Zarar eşiklerinin pozitif büyüklük olarak tanımlanması korundu.

#### Geriye dönük uyumluluk

- Eski teyit parametrelerinin okunabilmesi için ConfirmationNames uyumluluk katmanı eklendi.
- Eski JSON profilleri, Args alanları, optimizasyon parametreleri, CustomFields tanımları ve teyit arşivlerinin yeni isimlerle okunabilmesi sağlandı.
- Aynı yapılandırma katmanında eski ve yeni isimlerin çakışması durumunda doğrulama hatası üretilmesi sağlandı.
- Optimizasyon devam kayıtlarının mevcut uyumluluk denetimleri korundu.
- Mevcut strateji betikleri ve işlem motorunun çalışma mantığı korundu.

#### refProje karşılaştırması ve dokümantasyon

- refProje altındaki 48 script ve yardımcı dosya yeniden incelendi.
- Numaralı ve numarasız script karşılaştırma tabloları güncellendi.
- 19 numaralı referans betiğinin 17'sinin ana işlevinin karşılandığı belgelendi.
- Strateji, sorgu, gösterge, tarama, optimizasyon, grafik ve köprü altyapılarının güncel karşılaştırması hazırlandı.
- EquityCurveFilter ile Entry Confirmation arasındaki davranış ve mimari farklar belgelendi.
- Offline Replay Playlist kullanım ve mimari dokümanı oluşturuldu.
- Trader, Position Analysis ve Optimization belgeleri güncellendi.
- TODO listesi ve geliştirme öncelikleri güncellendi.
- Önceki çalışmaya ait geçici `commit.md` dosyası kaldırıldı ve ilgili doküman bağlantıları düzenlendi.

#### Testler ve doğrulama

- Eski ve yeni teyit parametrelerinin davranış eşitliği doğrulandı.
- Eski teyit arşivlerinin yeni parametre isimleriyle açılması test edildi.
- Replay listesi oluşturma, kaydetme ve yeniden açma işlemleri sınandı.
- İki farklı SingleTrader arşivinin grafik verileri bar bazında karşılaştırıldı.
- Kaynak dosya değişikliği, geçersiz dosya yolu, yinelenen kayıt, OHLC uyuşmazlığı ve iptal senaryoları test edildi.
- VIP-X030-T, 5 dakika, 567.983 barlık dört hesaplı MultipleTrader arşivi üzerinden Replay liste açılışı kontrol edildi.
- Replay, normal ve teyitli grafik görünümlerinde tarayıcı testleri gerçekleştirildi.
- .NET 10 Release ortamında 195 test başarıyla tamamlandı.
- JavaScript sözdizimi, Git farkları, CRLF satır sonları ve BOM bilgileri doğrulandı.

**İlgili dosyalar** · [`ReplayPlaylist.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/codes/src/AlgoTrade.Core/Trading/Analysis/ReplayPlaylist.cs) · [`ConfirmationNames.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/codes/src/AlgoTrade.Core/AppConfig/ConfirmationNames.cs) · [`Program.Replay.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/codes/AlgoTrade.Console/Program.Replay.cs) · [`ReplayPlaylist.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/docs/design/ReplayPlaylist.md)

**Test dosyaları** · [`PositionAnalysisTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/codes/tests/AlgoTrade.Tests/PositionAnalysisTests.cs) · [`ReplayPlaylistTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/codes/tests/AlgoTrade.Tests/ReplayPlaylistTests.cs) · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/45d1b7e62cf3b94eaedf2bcc7e4636cf636c3a04/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k64"></a>

### 64 · 34 sorgu, arşiv grafikleri ve STB üzerinden Replay

[`60dd465`](https://github.com/aykut55/AlgoTradeWithGPT/commit/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77) · 31.12.2026 · 83 dosya · +2.555 / −126 satır

Ham koşulların stratejilerle karşılaştırılması genişletildi. Sorgu eşleşmelerinden fiyat grafiğine geçiş, tarama tekrarları ve STB kararlarının okunması aynı değişiklikte tamamlandı.

Query Report içinde bir eşleşme satırından ilgili bara geçilebildi. Grafik verisi bulunmayan eski kayıtlar tablodan okunabildi. STB’de saklanmayan ham kararların kaynaktan geldiği varsayılmadı.

#### Query ve Multiple Query

- 31 yeni sorgu betiği ve parametre profili eklenerek mevcut 34 stratejinin sorgu karşılıkları hazırlandı.
- StrategyEntryQuery altyapısı ile mevcut stratejilerin ham giriş koşullarının bağımsız hesaplarda emir üretilmeden değerlendirilmesi sağlandı.
- SingleTrader ve MultipleTrader için StrategyAndQuery çalışma desteği genişletildi.
- Çoklu işlem hesaplarında ana hesabın veya seçilen çocuk hesapların sorgular tarafından izlenebilmesi sağlandı.
- Mevcut strateji çalışma düzeni, bileşke oyları ve emir zamanlaması korundu.

#### Query grafikleri ve arşiv yönetimi

- `[15b]`–`[15d]` ve `[16b]`–`[16d]` menü seçenekleri eklendi.
- Son sorgu koşumunun ve arşivlenmiş sorgu sonuçlarının görüntülenmesi sağlandı.
- Arşivlerden yeniden TXT ve CSV raporlarının üretilmesi sağlandı.
- OHLC ve gösterge değerlerinin `Chart.bin` içerisinde saklanması sağlandı.
- Query Report Viewer'a OHLC grafiği, sorgu seçimi ve 300 barlık görüntüleme pencereleri eklendi.
- Eşleşme tablosundan ilgili grafik barına doğrudan geçiş sağlandı.
- Grafik verisi içermeyen eski arşivlerin tablo üzerinden görüntülenebilmesi korundu.

#### Query Scanner ve Query Scanner Viewer

- Tarama sonuçlarından seçilen serinin yeniden çalıştırılması ve sorgu raporunun açılması sağlandı.
- Tekrar koşumlarında veri ve profil uyumluluğu denetlendi.
- Tekrar koşumu çıktıları bağımsız dizinde saklandı.
- Son N bar, eşleşme oranı ve tarih filtreleri eklendi.
- Son sinyalden itibaren gerçekleşen fiyat değişiminin gösterilmesi sağlandı.
- Sembol ve periyot bazlı ısı haritası eklendi.
- İki farklı tarama sonucunun karşılaştırılması sağlandı.
- MatchesOnly seçeneği ile seri bazında ayrıntılı JSONL eşleşme kayıtlarının isteğe bağlı üretilmesi sağlandı.
- Tekli ve çoklu sorgu, sembol ve periyot kombinasyonlarının sekizi de otomatik testlerle doğrulandı.

#### Strategy Scanner

- SingleTrader ile bağımsız tarama sonuçları karşılaştırıldı.
- MultipleTrader ile bileşke tarama sonuçları karşılaştırıldı.
- CurrentBarClose ve NextBarOpen çalışma biçimleri ayrı ayrı doğrulandı.
- İşlem sayısı, net sonuç, maksimum düşüş ve komisyon değerlerinin eşleştiği doğrulandı.
- Seri ve paralel çalışma, kesinti, devam, arşiv ve hesap tekrarı kontrolleri genişletildi.

#### ReplaySignalStrategy

- STB arşivlerinden doğrudan sinyal okunması sağlandı.
- StrategySignal ve LastSignal üzerinden yeniden oynatma desteği eklendi.
- Sembol, periyot, bar sayısı, zaman ve OHLC uyumluluk kontrolleri eklendi.
- Gerçekleşen emirlerin strateji kararı olarak kullanılmasına engel olundu.
- Karar barı ile işlemin gerçekleştiği barın ayrımı doğrulandı.
- Mevcut CSV ve bellek tabanlı çalışma desteği korundu.

#### CSharpBridge ve WebChart

- GetClosesAsync ile grafik kapanış değerlerinin CSX üzerinden okunması sağlandı.
- SetOverlayAsync ile grafiğe gösterge serisi ve işaret eklenmesi sağlandı.
- ClearOverlayAsync ile eklenen çizimlerin temizlenmesi sağlandı.
- `MovingAverage.csx` ve `ClearOverlay.csx` örnek betikleri eklendi.
- Mevcut ChartScripts varsayılan ayarları korundu.

#### Grafik ve strateji parametreleri

- Mevcut 34 stratejinin GetParameters mekanizması korundu.
- Grafik üzerinden yeniden çalıştırılan stratejilerin önceki ve güncel sonuçlarının karşılaştırılması sağlandı.
- Değiştirilen parametrelerin ve performans metriklerinin karşılaştırmalı olarak gösterilmesi sağlandı.
- Önceki koşuma ait büyük bar dizilerinin gereksiz yere kopyalanması önlendi.

#### Yaşam döngüsü ve geriye dönük uyumluluk

- SingleTrader Reset ve Init yaşam döngüsü incelendi.
- Yeniden kullanılan hesaplarda önceki sorgu durumunun temizlendiği, atanmış veri ve strateji girdilerinin korunduğu doğrulandı.
- Query Scanner devam testinin etkin kullanıcı profilinden bağımsız çalışması sağlandı.
- Mevcut strateji betikleri ve piyasa seçimleri korundu.

#### Dokümantasyon ve testler

- Query, MultipleTrader, Strategy Scanner, ReplaySignalStrategy, CSharpBridge ve Trader tasarım belgeleri güncellendi.
- Optimizasyon belgesine Auto, New ve Continue karar tablosu eklendi.
- refProje script karşılaştırma tabloları ve menü eşlemeleri güncellendi.
- Query geliştirme yol haritası ve TODO listesi güncellendi.
- Çalışma adımları, doğrulama sonuçları ve kapsam sınırlamaları `commit.md` dosyasına kaydedildi.
- Menü üzerinden 10, 11 ve 12 numaralı CSX betikleri doğrulandı.
- .NET 10 Release ortamında 190 test başarıyla tamamlandı.
- Değiştirilen JavaScript dosyalarının sözdizimi kontrolleri gerçekleştirildi.
- CRLF satır sonları ve mevcut BOM bilgileri doğrulandı.

> Çalışma notlarında başlangıçta 41 testin 40’ının geçtiği, Query Scanner devam testinin etkin profilden etkilendiği ve teste kendi profilinin atandığı kaydedildi. Son paket 190 testten oluştu. Uzun dönem karşılaştırmaları için [`1ea0cc6`](https://github.com/aykut55/AlgoTradeWithGPT/commit/1ea0cc62e37e7835efb254cc6116ca7335de49ae) kaydına bakılabilir.

**İlgili dosyalar** · [`QueryArchive.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/src/AlgoTrade.Core/Trading/Queries/QueryArchive.cs) · [`query-scanner.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/src/AlgoTrade.ReportViewer/Web/query-scanner.js) · [`query-report.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/src/AlgoTrade.ReportViewer/Web/query-report.js) · [`MovingAverage.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/inputs/scripts/bridge/MovingAverage.csx) · [`commit.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/commit.md)

**Test dosyaları** · [`BridgeTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/tests/AlgoTrade.Tests/BridgeTests.cs) · [`QueryTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/tests/AlgoTrade.Tests/QueryTests.cs) · [`ReplaySignalTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/tests/AlgoTrade.Tests/ReplaySignalTests.cs) · [`ScannerTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77/codes/tests/AlgoTrade.Tests/ScannerTests.cs)

[Günlük dizine dön](#gunler)

<a id="d20261230"></a>

## 30.12.2026 · Teyitli çoklu hesap, Scanner, sinyal kaydı, köprü ve Query

- [63 · Query, Multiple Query ve Query Scanner](#k63)
- [62 · CSharpBridge ve çift yönlü betik çalıştırma](#k62)
- [61 · ReplaySignalStrategy ve karar kayıtları](#k61)
- [60 · Konsol renklerinin merkezileştirilmesi](#k60)
- [59 · Strategy Scanner ve piyasa seçimleri](#k59)
- [58 · Teyitli bileşke optimizasyonu ve CSX karşılıkları](#k58)
- [57 · Teyitli MultipleTrader ve arka planda raporlama](#k57)

<a id="k63"></a>

### 63 · Query, Multiple Query ve Query Scanner

[`6d501df`](https://github.com/aykut55/AlgoTradeWithGPT/commit/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e) · 30.12.2026 · 63 dosya · +2.620 / −387 satır

İşlem kararı üretmeden bar koşullarını değerlendiren sorgu akışı kuruldu. Tek seri sonuçlarıyla çoklu piyasa taramalarının kayıt ve görüntüleme yolları ayrıldı.

`[15]` ve `[16]` tekli ve çoklu sorguları, `[17]` taramayı yönetti. 10, 11 ve 12 numaralı betiklerin sırası tarama, tekli sorgu ve çoklu sorgu şeklindedir.

#### Sorgu altyapısı

- SingleTrader ve MultipleTrader üzerinde sorgu çalıştırılabilmesi sağlandı.
- IQuery, QueryManager, QueryRunner, QueryGroup, QueryReport ve sorgu parametre yönetimi eklendi.
- StrategyOnly, QueryOnly ve StrategyAndQuery çalışma modları oluşturuldu.
- Mevcut strateji çalışma davranışı korundu.
- Sorguların pozisyon açmadan ve performans hesaplamadan bağımsız olarak çalıştırılabilmesi sağlandı.
- Strateji ve sorgunun aynı koşum içerisinde birlikte çalıştırılabilmesi desteklendi.
- Reset ve Init yaşam döngülerine sorgu durum yönetimi eklendi.

#### Strateji ve sorgu entegrasyonu

- SimpleStrategy, SuperTrendStrategy ve SimpleMostStrategy sınıflarının giriş koşulları EntryConditions altında ortaklaştırıldı.
- SimpleQuery, SuperTrendQuery ve SimpleMostQuery CSX sorguları oluşturuldu.
- Stratejiler ile karşılık gelen sorguların aynı ham sinyal koşullarını kullanması sağlandı.
- AL ve SAT koşullarının bağımsız yapılandırılması desteklendi.
- Sorgu sürümleri, parametre override mekanizması, yön seçimi, başlangıç barı ve zaman filtreleri eklendi.
- Her sorgu için bağımsız örnek ve çalışma durumu oluşturuldu.

#### Single Query ve Multiple Query

- Tekli ve çoklu sorgu koşumları mevcut Trader altyapısına entegre edildi.
- Aynı sorgunun farklı parametreler ve takma adlarla birden fazla çalıştırılabilmesi sağlandı.
- Independent, Consensus ve Both çalışma seçenekleri eklendi.
- Any, All ve Majority grup değerlendirme kuralları oluşturuldu.
- İlk eşleşme, son eşleşme, son bar, hazır bar sayısı, eşleşme yüzdesi ve son eşleşmeden itibaren geçen bar sayısı raporlandı.

#### Konfigürasyon yönetimi

- `QueryConfig.json` eklendi.
- `MultipleQueryConfig.json` eklendi.
- `QueryScannerConfig.json` eklendi.
- `AppConfig.json` üzerinden sorgu ve tarama profillerinin seçilebilmesi sağlandı.
- Mevcut strateji koşumlarının sorgu konfigürasyonlarından bağımsız çalışması korundu.
- MultipleQueryConfig okunurken oluşan ConfigLog KeyNotFoundException hatası giderildi.

#### Query Scanner

- Strategy Scanner altyapısındaki ortak tarama bileşenleri yeniden kullanılabilir hale getirildi.
- Tekli ve çoklu sorgu, sembol ve periyot kombinasyonlarının aynı tarama altyapısıyla çalıştırılması sağlandı.
- Piyasa bazlı sembol ve periyot override desteği eklendi.
- AllBars, LastBar ve LastNBars sonuç kapsamları oluşturuldu.
- Konfigürasyon üzerinden paralel çalışma ve çalışan sayısı yönetimi eklendi.
- Auto, New ve Continue çalışma seçenekleri desteklendi.
- Tarama ilerlemesi, aktif çalışanlar, araştırılan seriler ve tamamlanan sonuçların kaydedilmesi sağlandı.
- Yarım kalan uyumlu taramalar için devam mekanizması eklendi.
- Strategy Scanner ve Query Scanner çıktı dizinleri ayrıldı.

#### Query Scanner profilleri

- Id 0 ile tek VİOP sembolünde hızlı deneme profili oluşturuldu.
- Id 1 ile seçili BIST hisseleri ve VİOP sembolünde çoklu periyot ve çoklu sorgu profili oluşturuldu.
- Id 2 ile tüm BIST hisseleri ve VİOP sembollerini kapsayan geniş tarama profili oluşturuldu.
- BIST hisselerinde 1 dakikalık periyot hariç tutuldu.
- VİOP için 1 dakika dahil tüm periyotlar etkinleştirildi.
- Varsayılan tarama profili Id 2 ve paralel çalışan sayısı 4 olarak ayarlandı.

#### Raporlama ve dosya çıktıları

- Tekli ve çoklu sorgular için bağımsız Current ve Archive dizinleri oluşturuldu.
- `Run.json` ile koşum kimliği ve başlangıç zamanı kaydedildi.
- `Summary.json` ile sorgu özetlerinin saklanması sağlandı.
- `Matches.jsonl` ile tüm eşleşmelerin ayrıntılı ve tam hassasiyetli olarak kaydedilmesi sağlandı.
- `Matches.csv` ile tablo biçiminde dışa aktarım eklendi.
- `Matches.txt` ile SingleTrader rapor formatına uygun, sabit genişlikli ve hizalı sütunlar oluşturuldu.
- SingleTrader tarafından kullanılan ReportLine sınıfı yeniden kullanıldı.
- Rapor başlığı, sembol, periyot, oluşturulma zamanı, bar sayısı, tarih aralığı ve yatay ayraçlar eklendi.
- Gösterge adları ve değerlerinin sorguya göre dinamik olarak raporlanması sağlandı.
- Ondalık ayırıcı olarak nokta kullanıldı.
- Önceki başarılı koşumun iptal veya hata durumunda korunması sağlandı.

#### Query Report Viewer

- Mevcut ReportViewer uygulamasına bağımsız Query Report Viewer eklendi.
- Tekli ve çoklu sorguların güncel ve arşivlenmiş sonuçlarının görüntülenmesi sağlandı.
- Koşum türü, sorgu, yön ve tarih aralığı filtreleri eklendi.
- Sorgu özetleri ve ayrıntılı eşleşmeler ayrı tablolarda gösterildi.
- AL ve SAT yönleri renklendirildi.
- Dinamik gösterge sütunları ve sayfalama desteği eklendi.
- Kayıtlı sonuçların yeniden hesaplama yapılmadan görüntülenmesi sağlandı.

#### Query Scanner Viewer

- Query Scanner için bağımsız web görüntüleyicisi eklendi.
- Canlı tarama ilerlemesi, aktif çalışanlar ve son eklenen sonuçların görüntülenmesi sağlandı.
- Piyasa bazlı sıralamalar, filtreleme, sıralama, sayfalama ve CSV dışa aktarma desteği eklendi.
- Güncel ve arşivlenmiş taramaların seçilebilmesi sağlandı.
- Tarama sırasında V tuşuyla Viewer açılması desteklendi.

#### Konsol ve menü düzenlemeleri

- Query ve Query Scanner menü grupları eklendi.
- Menü numaraları çalışma sırasına göre düzenlendi.

```text
[15]  Single Query
[15a] Read Data + Single Query
[16]  Multiple Query
[16a] Read Data + Multiple Query
[16g] Query Report Viewer
[17]  Query Scanner - Auto
[17a] Query Scanner - New
[17b] Query Scanner - Continue
[17c] Query Scanner Viewer
```

- Sorgu sonuçlarının konsolda ayrıntılı gösterilmesi sağlandı.
- İlk eşleşme, son eşleşme ve son bar bilgileri ayrıştırıldı.
- Çıktı dosyalarının konumu ve tamamlanma süresi gösterildi.
- Etkileşimli sorgu koşumları sonrasında sonuçların incelenebilmesi için tuş bekleme mekanizması eklendi.
- V ile Viewer açılması, Enter veya Esc ile ana menüye dönülmesi sağlandı.
- Otomatik koşumlarda kullanıcı girişi beklenmesi önlendi.

#### CSX çalışma betikleri

- `10_RunQueryScannerWithProgressAsync.csx` eklendi.
- `11_RunSingleQueryWithProgressAsync.csx` eklendi.
- `12_RunMultipleQueryWithProgressAsync.csx` eklendi.
- Menü ve bağımsız CSX koşumlarının ortak sorgu altyapısını kullanması sağlandı.

#### Testler ve dokümantasyon

- QueryTests test sınıfı ve sorgu regresyon senaryoları eklendi.
- Strateji ile sorgu sinyal eşitliği, bağımsız sorgu örnekleri, parametre doğrulaması, menü ve betik eşitliği ile tarama devam mekanizmasına yönelik testler hazırlandı.
- `Query.md` mimari ve kullanım dokümanı oluşturuldu.
- `QueryRoadmap.md` ve `TODO.md` güncellendi.
- Trader, MultipleTrader, StrategyScanner ve RunScripts tasarım belgeleri güncellendi.
- Referans proje script karşılaştırma tabloları güncellendi.

**İlgili dosyalar** · [`Query.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e/codes/src/AlgoTrade.Core/Trading/Queries/Query.cs) · [`QueryConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e/codes/inputs/configs/appConfig/QueryConfig.json) · [`MultipleQueryConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e/codes/inputs/configs/appConfig/MultipleQueryConfig.json) · [`QueryScannerConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e/codes/inputs/configs/appConfig/QueryScannerConfig.json) · [`Query.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e/docs/design/Query.md)

**Test dosyaları** · [`QueryTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e/codes/tests/AlgoTrade.Tests/QueryTests.cs)

[Günlük dizine dön](#gunler)

<a id="k62"></a>

### 62 · CSharpBridge ve çift yönlü betik çalıştırma

[`2b6409c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/2b6409c166f27e75e28757c96703c3f5a6480100) · 30.12.2026 · 38 dosya · +1.172 / −53 satır

CSharpBridge ile CSX yürütme ve JSON istek–yanıt biçimi ortaklaştırıldı. Dil istemcileriyle harici program çağrıları ve WebChart komutları ayrı girişlerden yönetildi.

01–03 numaralı BAT dosyaları Python, C++ ve Lua üzerinden SingleTrader çağrısını, 04–06 ters yönde dış program çağrısını gösterdi. `Focus.csx` ile etkin sekmenin görünür bar aralığı değiştirilebildi.

#### CSharpBridge altyapısı ve çoklu dil entegrasyonu

- Mevcut CSX çalıştırma altyapısı kullanılarak CSharpBridge geliştirildi.
- AlgoTrade.Bridge isimli bağımsız .NET uygulaması oluşturuldu ve solution içerisine eklendi.
- Mevcut WorkflowScript ve ConsoleWorkflow altyapılarının yeniden kullanılabilmesi sağlandı.
- C# uygulamalarından doğrudan sınıf seviyesinde, diğer programlama dillerinden ise bağımsız süreç üzerinden CSX betiklerinin çalıştırılabilmesi sağlandı.
- Ortak JSON tabanlı BridgeRequest ve BridgeResponse modelleri oluşturuldu.
- İstek kimliği, protokol sürümü, işlem türü, betik kimliği, parametre, sonuç ve hata bilgilerinin taşınabilmesi sağlandı.
- Her çağrının bağımsız bir çalışma dizininde yürütülmesi sağlandı.
- `request.json`, request.lock ve `result.json` mekanizmaları oluşturuldu.
- Aynı çalışma dizininin tekrar kullanılmasını önleyen kontroller eklendi.
- Sonuç dosyalarının atomik olarak yayımlanması sağlandı.

#### Konfigürasyon ve çalışma yönetimi

- `AppConfig.json` içerisine CSharpBridge bölümü eklendi.
- Workflows, Programs ve ChartScripts kayıt mekanizmaları oluşturuldu.
- Çalıştırılabilecek CSX betiklerinin ve harici programların konfigürasyon üzerinden tanımlanabilmesi sağlandı.
- Harici programlar ve grafik işlemleri için TimeoutSeconds, uzun süren CSX iş akışları için WorkflowTimeoutSeconds eklendi.
- Rapor üretiminin uzun sürdüğü SingleTrader koşumları için bağımsız süre sınırı desteği sağlandı.
- İptal ve süre aşımı durumlarının ayrı raporlanması sağlandı.
- Hatalı JSON, geçersiz istek, bilinmeyen betik, kayıtlı olmayan program ve başarısız süreç durumları için kontroller eklendi.
- Harici süreçlerin standart girdi, standart çıktı ve hata akışlarının yönetilmesi sağlandı.
- Süre aşımında harici süreç ağacının sonlandırılması desteklendi.
- Bridge üzerinden yapılan koşumlarda rapor yazma ilerlemesinin konsoldan takip edilebilmesi sağlandı.

#### Python, C++ ve Lua üzerinden C# çalıştırılması

- Python, C++ ve Lua içerisinden C# betiklerinin çalıştırılabilmesi için örnek istemci uygulamaları oluşturuldu.
- Python subprocess, C++ CreateProcessW ve Lua os.execute üzerinden bağımsız Bridge uygulamasının çağrılması sağlandı.
- `BridgeSample.csx` ile temel parametre aktarımı ve sonuç alma örneği hazırlandı.
- Mevcut `01_RunSingleTraderWithProgressAsync.csx` betiğinin Python, C++ ve Lua üzerinden çalıştırılabilmesi sağlandı.
- Mevcut SingleTrader, strateji, veri okuma ve performans hesaplama altyapılarının doğrudan kullanılabilmesi sağlandı.
- Bar sayısı, kapalı işlem sayısı, net kâr/zarar, getiri yüzdesi, maksimum düşüş, komisyon ve son sermaye bilgilerinin JSON üzerinden çağıran uygulamaya döndürülmesi sağlandı.
- SummaryOnly seçeneği ile rapor ve binary dosyaları oluşturulmadan yalnızca hesaplama sonuçlarının alınabilmesi sağlandı.
- Kaynak uygulama ayarlarının korunması amacıyla koşuma özel AppConfig kopyalarının kullanılması sağlandı.

#### C# üzerinden Python, C++ ve Lua çalıştırılması

- C# ve CSX içerisinden kayıtlı harici programların çalıştırılabilmesi sağlandı.
- Python, C++ ve Lua için JSON tabanlı worker örnekleri oluşturuldu.
- `BridgeTradeStats.csx` ile harici programlara işlem sonuçlarının gönderilmesi ve hesaplanan değerlerin geri alınması sağlandı.
- Her üç dilde kârlı, zararlı ve başa baş işlem sayıları ile toplam net PnL hesaplama örnekleri hazırlandı.
- Harici programlardan alınan sonuçların C# tarafında bağımsız olarak hesaplanarak doğrulanması sağlandı.
- Hatalı hesaplama sonuçlarının tespit edilmesi ve başarısız çağrı olarak raporlanması sağlandı.
- Makineye özel program yollarının ana uygulama konfigürasyonunu değiştirmeden örnek çalışma profillerinde tanımlanması sağlandı.

#### JavaScript, WebChart ve Lightweight Charts entegrasyonu

- JavaScript ile C# arasında WebSocket tabanlı çift yönlü iletişim altyapısı oluşturuldu.
- ChartBridge ve ChartScript sınıfları eklendi.
- WebChart içerisinden kayıtlı CSX betiklerinin çalıştırılabilmesi sağlandı.
- window.algoTradeBridge.run arayüzü oluşturuldu.
- JavaScript üzerinden CSX betiklerine parametre gönderilmesi ve hesaplama sonuçlarının geri alınması sağlandı.
- C# içerisinden aktif grafiğin sembol, periyot, toplam bar sayısı ve görünür bar aralığının okunabilmesi sağlandı.
- C# tarafından gönderilen komutlarla grafik görünümünün değiştirilebilmesi sağlandı.
- GetSelectionAsync ve SetVisibleRangeAsync komutları eklendi.
- Grafik komutlarının çağrının yapıldığı tarayıcı sekmesinde uygulanması sağlandı.
- Oturum, kaynak, istek kimliği ve komut sırası kontrolleri eklendi.
- Eşzamanlı çağrı, bağlantı kopması ve grafik verisinin değişmesi durumları için kontroller eklendi.
- WebChart araç çubuğuna konfigürasyona bağlı dinamik CSX seçim menüsü eklendi.
- CSX menüsü FitToScreen (Ultra) düğmesinin önündeki ayracın soluna yerleştirildi.
- Kayıtlı grafik betiği bulunmadığında CSX menüsünün ve WebSocket uç noktasının oluşturulmaması sağlandı.
- `Focus.csx` ile grafiğin son N bara odaklanmasını sağlayan çift yönlü iletişim örneği hazırlandı.

#### Örnek uygulamalar ve çalıştırma kolaylıkları

- `codes/inputs/bridge` dizini oluşturuldu.
- Python, C++ ve Lua için istemci, harici program ve hesaplama örnekleri hazırlandı.
- Tek tıklamayla çalıştırılabilen numaralı BAT dosyaları eklendi.

```text
01_runSingleTrader.bat
02_runSingleTraderCpp.bat
03_runSingleTraderLua.bat
04_runCSharpToPython.bat
05_runCSharpToCpp.bat
06_runCSharpToLua.bat
```

- C++ örneklerinin otomatik derlenmesi sağlandı.
- Lua yorumlayıcısının proje içerisindeki yerel dizinden veya PATH üzerinden bulunabilmesi sağlandı.
- Her örnek için bağımsız çalışma ve sonuç dizinleri oluşturuldu.
- Kullanıcı örneklerinin çıktıları `codes/outputs/bridge` altında dil ve çağrı yönüne göre gruplandırıldı.
- Konsolun işlem tamamlandıktan sonra açık kalması sağlandı.

#### Testler ve doğrulamalar

- `BridgeTests.cs` ile otomatik test senaryoları eklendi.
- Release derlemesi başarıyla tamamlandı.
- 141 otomatik test başarıyla çalıştırıldı.
- Menü `[8]` üzerinden çalıştırılan SingleTrader ile Bridge üzerinden çalıştırılan SingleTrader sonuçları karşılaştırıldı.
- Python, C++ ve Lua üzerinden 2.040.966 barlık gerçek veriyle SingleTrader çalıştırıldı.
- Her üç dilde işlem sayısı, komisyon, net kâr/zarar ve son sermaye değerlerinin birebir eşleştiği doğrulandı.
- C# üzerinden Python, C++ ve Lua çağrıları ayrı ayrı doğrulandı.
- Üç dilde de aynı işlem istatistiklerinin üretildiği doğrulandı.
- Hatalı hesaplama sonucu, geçersiz JSON, bilinmeyen betik, süre aşımı ve iptal senaryoları test edildi.
- WebChart üzerinde gerçek tarayıcı ile çift yönlü iletişim, görünür bar aralığı, çoklu sekme, bağlantı kopması ve geçersiz oturum kontrolleri doğrulandı.

#### Dokümantasyon

- CSharpBridge mimarisi ve kullanım dokümantasyonu güncellendi.
- JSON iletişim protokolü ve konfigürasyon seçenekleri açıklandı.
- Python, C++, Lua, C# ve JavaScript kullanım örnekleri eklendi.
- Çalıştırma adımları, çıktı dizinleri, bağımlılıklar ve doğrulama senaryoları belgelendi.
- Mimari dokümantasyon ve yapılacaklar listesi güncellendi.

> Bu aşamada grafik odağı ve görünür aralık komutları kullanıldı. Hareketli ortalama ve işaret ekleme örnekleri sonraki [`60dd465`](https://github.com/aykut55/AlgoTradeWithGPT/commit/60dd4650f3a7af27460bb3e7c8e7a13d0389fc77) kaydında yer aldı.

**İlgili dosyalar** · [`CSharpBridge.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2b6409c166f27e75e28757c96703c3f5a6480100/codes/src/AlgoTrade.Core/Scripting/CSharpBridge.cs) · [`BridgeHost.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2b6409c166f27e75e28757c96703c3f5a6480100/codes/AlgoTrade.Bridge/BridgeHost.cs) · [`ChartBridge.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2b6409c166f27e75e28757c96703c3f5a6480100/codes/src/AlgoTrade.LightweightCharts/ChartBridge.cs) · [`Focus.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2b6409c166f27e75e28757c96703c3f5a6480100/codes/inputs/scripts/bridge/Focus.csx) · [`CSharpBridge.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2b6409c166f27e75e28757c96703c3f5a6480100/docs/design/CSharpBridge.md)

**Test dosyaları** · [`BridgeTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2b6409c166f27e75e28757c96703c3f5a6480100/codes/tests/AlgoTrade.Tests/BridgeTests.cs)

[Günlük dizine dön](#gunler)

<a id="k61"></a>

### 61 · ReplaySignalStrategy ve karar kayıtları

[`7e829a3`](https://github.com/aykut55/AlgoTradeWithGPT/commit/7e829a3339899708cdda2f85b643e4e9a7028734) · 30.12.2026 · 29 dosya · +1.006 / −33 satır

SignalWriter ile kaydedilen kararların SignalReader üzerinden aynı OHLC serisiyle eşleştirilerek yeniden çalıştırılması sağlandı.

RawSignals ile ilk kararın filtrelerden geçişi, FinalSignals ile son kararın işlenmesi incelenebildi. Sinyal kaynağı değişirse optimizasyonun devam uyumluluğu yeniden değerlendirildi.

- ReplaySignalStrategy, SignalReader ve SignalWriter sınıfları eklendi.
- CSV ve bellek üzerinden hazır sinyallerin çalıştırılması sağlandı.
- RawSignals ve FinalSignals çalışma modları eklendi.
- Sparse ve Full sinyal kayıt formatları desteklendi.
- Sinyallerin OHLC barlarıyla tarih ve saat üzerinden eşleştirilmesi sağlandı.
- Dört farklı sinyal aşamasının CSV dosyasına aktarılması sağlandı.
- SingleTrader, MultipleTrader, Confirmed Trader ve Strategy Scanner entegrasyonları gerçekleştirildi.
- Sinyal dosyası değişiklikleri optimizasyon ve tarama devam kontrollerine dahil edildi.
- ReplaySignalStrategy kullanım ve mimari dokümantasyonu hazırlandı.
- Query yol haritası ve iki yönlü CSharpBridge tasarım notları eklendi.
- Yapılacaklar listesi ve refProje karşılaştırma tablosu güncellendi.

#### Doğrulama

- Menü ve CSX betikleri üzerinden çalışma doğrulandı.
- 2.040.966 bar üzerinde RawSignals ve FinalSignals karşılaştırmaları yapıldı.
- SAT kısıtlaması, TP/SL, gün, saat ve izleyen stop testleri tamamlandı.
- 138 otomatik test başarıyla geçti.

> Bu sürümdeki Query ve CSharpBridge başlıkları planlama kapsamındaydı. Köprünün uygulaması [`2b6409c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/2b6409c166f27e75e28757c96703c3f5a6480100), sorgu motorunun ilk sürümü [`6d501df`](https://github.com/aykut55/AlgoTradeWithGPT/commit/6d501dfd1017c9c7b7e94b849cc5fb8cbcd5bd5e) ile geldi.

**İlgili dosyalar** · [`ReplaySignalStrategy.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7e829a3339899708cdda2f85b643e4e9a7028734/codes/src/AlgoTrade.Core/Trading/Strategies/ReplaySignalStrategy.cs) · [`SignalReader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7e829a3339899708cdda2f85b643e4e9a7028734/codes/src/AlgoTrade.Core/Trading/Strategies/SignalReader.cs) · [`SignalWriter.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7e829a3339899708cdda2f85b643e4e9a7028734/codes/src/AlgoTrade.Core/Trading/Traders/SignalWriter.cs) · [`ReplaySignalStrategy.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7e829a3339899708cdda2f85b643e4e9a7028734/docs/design/ReplaySignalStrategy.md)

**Test dosyaları** · [`ReplaySignalTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7e829a3339899708cdda2f85b643e4e9a7028734/codes/tests/AlgoTrade.Tests/ReplaySignalTests.cs)

[Günlük dizine dön](#gunler)

<a id="k60"></a>

### 60 · Konsol renklerinin merkezileştirilmesi

[`6ce88dd`](https://github.com/aykut55/AlgoTradeWithGPT/commit/6ce88dde3036f98381650c386fae13d7a62e01d3) · 30.12.2026 · 29 dosya · +510 / −162 satır

ConsoleOutput ile tablo hücrelerinin, durum mesajlarının ve dosya yollarının renklendirilmesi aynı ayar altında toplandı.

Cell seçeneğinde ilgili sayısal değer, Row seçeneğinde satırın tamamı vurgulanabildi. None ile renkler kapatılabildi. Dosya çıktılarında düz metin korundu.

- Konsol renklerinin `AppConfig.json` üzerinden yönetilmesi sağlandı.
- Cell, Row ve None renklendirme seçenekleri eklendi.
- Optimizasyon ve Strategy Scanner tablolarına hücre bazlı renklendirme desteği kazandırıldı.
- PnL, getiri, PF ve sinyal değerleri renklendirildi.
- Başlık, ilerleme, başarı, hata, uyarı ve dosya yolu renkleri standartlaştırıldı.
- Dosya loglarının ve yönlendirilmiş çıktıların düz metin olarak korunması sağlandı.

#### Doğrulama

- Konsol renk testleri ve mimari belgeler güncellendi.
- Scanner testlerinin aktif kullanıcı profilinden bağımsız çalışması sağlandı.

**İlgili dosyalar** · [`ConsoleOutput.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6ce88dde3036f98381650c386fae13d7a62e01d3/codes/src/AlgoTrade.Core/Logging/ConsoleOutput.cs) · [`AppConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6ce88dde3036f98381650c386fae13d7a62e01d3/codes/inputs/configs/appConfig/AppConfig.json) · [`ConsoleSink.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6ce88dde3036f98381650c386fae13d7a62e01d3/codes/src/AlgoTrade.Core/Logging/Sinks/ConsoleSink.cs)

**Test dosyaları** · [`ConsoleColorTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6ce88dde3036f98381650c386fae13d7a62e01d3/codes/tests/AlgoTrade.Tests/ConsoleColorTests.cs) · [`ScannerTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6ce88dde3036f98381650c386fae13d7a62e01d3/codes/tests/AlgoTrade.Tests/ScannerTests.cs)

[Günlük dizine dön](#gunler)

<a id="k59"></a>

### 59 · Strategy Scanner ve piyasa seçimleri

[`940e39d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/940e39de95749effa4a75d21e6c191aaef699ecf) · 30.12.2026 · 40 dosya · +2.133 / −49 satır

Piyasa, sembol, periyot ve strateji seçimleri tek tarama planında toplandı. Sonuçlar seri ve hesap kimliğine göre ayrıldı.

`[14]` grubu ve 09 numaralı betik üzerinden tarama çalıştırılabildi. Aynı sembolün farklı strateji veya periyot satırları ayrı sonuç olarak incelenebildi.

- Mevcut SingleTrader ve MultipleTrader altyapısı kullanılarak çoklu piyasa, sembol, periyot ve strateji tarama desteği eklendi.
- Independent, Consensus ve Both çalışma modları oluşturuldu.
- Otomatik sembol ve periyot keşfi, piyasa bazlı override ve hariç tutma mekanizmaları eklendi.
- Konfigürasyondan yönetilebilen paralel çalışma ve dinamik iş dağıtımı sağlandı.
- Compact ve Detailed konsol görünümleri eklendi.
- Auto, New, Continue, arşivleme ve kaldığı yerden devam mekanizmaları oluşturuldu.
- CSV, TXT ve getiri eğrisi çıktıları eklendi.
- Strategy Scanner Viewer geliştirildi.
- Canlı çalışan takibi, son eklenen sonuçlar, piyasa bazlı sıralamalar, filtreler ve karşılaştırma ekranları eklendi.
- Seçilen sonuçların yeniden çalıştırılması ve Report Viewer üzerinden incelenmesi sağlandı.
- Ana menüye `[14]` grubu ve 09 numaralı CSX betiği eklendi.
- Test senaryoları, mimari belgeler, yapılacaklar listesi ve refProje karşılaştırma tabloları güncellendi.

**İlgili dosyalar** · [`StrategyScannerConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/codes/inputs/configs/appConfig/StrategyScannerConfig.json) · [`ScanExecution.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/codes/src/AlgoTrade.Core/Trading/Scanning/ScanExecution.cs) · [`ScannerStore.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/codes/src/AlgoTrade.Core/Trading/Scanning/ScannerStore.cs) · [`scanner.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/codes/src/AlgoTrade.ReportViewer/Web/scanner.js) · [`TODO.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/docs/design/TODO.md)

**Test dosyaları** · [`ScannerTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/codes/tests/AlgoTrade.Tests/ScannerTests.cs) · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/940e39de95749effa4a75d21e6c191aaef699ecf/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k58"></a>

### 58 · Teyitli bileşke optimizasyonu ve CSX karşılıkları

[`dc59837`](https://github.com/aykut55/AlgoTradeWithGPT/commit/dc59837b50b16315ef2ec4c3c0bfe5bec1aae551) · 30.12.2026 · 34 dosya · +504 / −62 satır

Teyitli tekli hesap için kurulan aday değerlendirmesi bileşke hesabına genişletildi. İki taramanın ayarları ve arşivleri ayrıldı.

07 ve 08 numaralı betikler sırasıyla teyitli tekli ve çoklu taramayı çalıştırdı. Menüden başlatılmış bir taramaya betikten devam edilmesi test kapsamına alındı.

- Mevcut optimizasyon altyapısı Confirmed MultipleTrader için genişletildi.
- Sanal bileşke hesabının tek sefer çalıştırılması sağlandı.
- Bağımsız AL ve SAT teyit parametrelerinin optimizasyonu desteklendi.
- `[13d]` Auto, `[13e]` New, `[13f]` Continue ve `[13g]` Viewer menüleri eklendi.
- Ayrı optimizasyon konfigürasyonu, sonuç ve arşiv dizinleri oluşturuldu.
- Confirmed MultipleTrader Optimization Viewer eklendi.
- 07 ve 08 numaralı teyitli optimizasyon CSX betikleri hazırlandı.
- Menü ve CSX arasında optimizasyona devam etme desteği sağlandı.
- Viewer üzerinden yeniden çalıştırılan adayların strateji kimliği düzeltildi.

#### Doğrulama

- Optimizasyon sonuçlarının normal koşumlarla birebir eşleştiği gerçek verilerle doğrulandı.
- Regresyon testleri ve mimari belgeler güncellendi.

> Sonraki [`940e39d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/940e39de95749effa4a75d21e6c191aaef699ecf) kaydındaki doğrulamada 2.040.966 bar üzerinde 1 ve 82 numaralı adayın 12 metriği normal koşumla eşleşti. İlk adayın 7.554 işleminin giriş ve çıkışları da karşılaştırıldı.

**İlgili dosyalar** · [`ConfirmedOptimization.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dc59837b50b16315ef2ec4c3c0bfe5bec1aae551/codes/src/AlgoTrade.Core/Trading/Optimization/ConfirmedOptimization.cs) · [`ConfirmedMultipleOptimizationConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dc59837b50b16315ef2ec4c3c0bfe5bec1aae551/codes/inputs/configs/appConfig/ConfirmedMultipleOptimizationConfig.json) · [`07_RunConfirmedSingleTraderOptWithProgressAsync.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dc59837b50b16315ef2ec4c3c0bfe5bec1aae551/codes/inputs/scripts/runs/07_RunConfirmedSingleTraderOptWithProgressAsync.csx) · [`08_RunConfirmedMultipleTraderOptWithProgressAsync.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dc59837b50b16315ef2ec4c3c0bfe5bec1aae551/codes/inputs/scripts/runs/08_RunConfirmedMultipleTraderOptWithProgressAsync.csx)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dc59837b50b16315ef2ec4c3c0bfe5bec1aae551/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k57"></a>

### 57 · Teyitli MultipleTrader ve arka planda raporlama

[`9a9926c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/9a9926c75d477c75d50de3ed5fffb907d58668c0) · 30.12.2026 · 32 dosya · +639 / −161 satır

Çocuklardan gelen oyların oluşturduğu sanal ana hesap teyit mekanizmasına bağlandı. Tekli ve çoklu koşumların çıktı hazırlama aşamaları grafik açılışından ayrıldı.

`[13]` veya 06 numaralı betikle koşum başlatılabildi. Grafik açıkken dosya yazımının hangi aşamada olduğu konsoldan izlenebildi.

- Bileşke sonrası pozisyon teyidi mevcut ConfirmationStrategy ile gerçekleştirildi.
- Confirmed SingleTrader ve Confirmed MultipleTrader için ortak koşum altyapısı oluşturuldu.
- `06_RunConfirmedMultipleTrader.csx` betiği eklendi.
- `[13]`, `[13a]`, `[13b]` ve `[13c]` menü seçenekleri eklendi.
- Grafik, Report Viewer ve bağımsız arşiv desteği sağlandı.
- Grafiklerin rapor yazımı beklenmeden açılması sağlandı.
- Arka plandaki dosya yazımları için ilerleme yüzdesi, dosya boyutu ve süre bilgileri eklendi.
- Mimari belgeler güncellendi.
- refProje numaralı ve numarasız betiklerinin karşılaştırma tablosu oluşturuldu.

#### Doğrulama

- Koşum ve arşiv testleri eklendi.

**İlgili dosyalar** · [`ConfirmedTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/9a9926c75d477c75d50de3ed5fffb907d58668c0/codes/src/AlgoTrade.Core/Trading/Analysis/ConfirmedTrader.cs) · [`06_RunConfirmedMultipleTrader.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/9a9926c75d477c75d50de3ed5fffb907d58668c0/codes/inputs/scripts/runs/06_RunConfirmedMultipleTrader.csx)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/9a9926c75d477c75d50de3ed5fffb907d58668c0/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="d20261229"></a>

## 29.12.2026 · Teyitli işlem, optimizasyon ve renk paletleri

- [56 · Grafik renk paletleri ve metrik görünümü](#k56)
- [55 · Teyitli tekli hesap optimizasyonu](#k55)
- [54 · Entry Confirmation ve sanal hesap](#k54)

<a id="k56"></a>

### 56 · Grafik renk paletleri ve metrik görünümü

[`4cf27a6`](https://github.com/aykut55/AlgoTradeWithGPT/commit/4cf27a66189ba46776da89816ab0eac6b05ea8b1) · 29.12.2026 · 14 dosya · +341 / −12 satır

Strateji çizgilerinin renkleri `ChartConfig.json` üzerinden yönetildi. Optimizasyon tarafında metin parametreleri ile sayısal performans değerlerinin sunumu ayrıldı.

Etkileşimli renk kataloğunda bir palet incelenip PlotColors alanına uygulanabildi. Çok sayıda çizginin değerleri panel içinde okunabilir hale geldi.

- `ChartConfig.json` içerisine PlotColors ayarı eklendi.
- Strateji göstergeleri ve özel plotlar için 20 renkli palet desteği sağlandı.
- Yedi farklı renk paletini içeren interaktif HTML renk kataloğu hazırlandı.
- Çoklu plot değerlerinin ekran dışına taşması giderildi.
- Metrik Karşılaştırma ekranında metin türündeki parametrelerin gösterimi düzeltildi.
- Confirmed Optimization Viewer varsayılan karşılaştırma metrikleri güncellendi.
- Optimizasyon bellek kullanımı ve yanıt süreleri ölçüldü.
- Referans projedeki 19 numaralı betiğin özellikleri ve mevcut projedeki karşılıkları belgelendi.
- Mimari belgeler ve yapılacaklar listesi güncellendi.

#### Doğrulama

- Grafik renkleri ve metrik karşılaştırma etkileşimleri gerçek verilerle doğrulandı.
- ZigZag erken adayları ve yön puanlarının tutarlılığı farklı sembol ve periyotlarda doğrulandı.

**İlgili dosyalar** · [`ChartConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/4cf27a66189ba46776da89816ab0eac6b05ea8b1/codes/inputs/configs/appConfig/ChartConfig.json) · [`PlotColors.html`](https://github.com/aykut55/AlgoTradeWithGPT/blob/4cf27a66189ba46776da89816ab0eac6b05ea8b1/docs/design/PlotColors.html) · [`metric-comparison.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/4cf27a66189ba46776da89816ab0eac6b05ea8b1/codes/src/AlgoTrade.ReportViewer/Web/metric-comparison.js)

[Günlük dizine dön](#gunler)

<a id="k55"></a>

### 55 · Teyitli tekli hesap optimizasyonu

[`d1159da`](https://github.com/aykut55/AlgoTradeWithGPT/commit/d1159dace274997763356d05aea138ca452364be) · 29.12.2026 · 29 dosya · +766 / −99 satır

Sanal hesabın hareketleri tekrar kullanılacak biçimde hazırlandı. Tarama eksenleri etkin teyit koşullarına göre oluşturularak gereksiz kombinasyonlar azaltıldı.

BuyOnly seçimiyle yalnızca AL koşulları taranabildi. `[10g]` ekranında adayın sonucu sanal hesabın kârı ve getirisiyle karşılaştırılabildi.

- Mevcut SingleTrader OPT altyapısı teyit optimizasyonuna uyarlandı.
- Sanal stratejinin bir kez çalıştırılması ve sonuçlarının tüm kombinasyonlarda kullanılması sağlandı.
- BuyOnly, SellOnly ve Both optimizasyon seçenekleri eklendi.
- Trigger, Adverse, Favorable ve MaxWaitBars parametrelerinin bağımsız taranması sağlandı.
- Gereksiz parametre kombinasyonları elendi.
- `ConfirmedOptimizationConfig.json` oluşturuldu.
- Optimizasyon sonuçları, arşivleri ve devam kayıtları ayrıldı.
- Menüye `[10d]`, `[10e]`, `[10f]` ve `[10g]` seçenekleri eklendi.
- OptimizationViewer sınıfından ConfirmedOptimizationViewer türetildi.
- Sanal referans satırı ve karşılaştırmalı getiri eğrileri eklendi.
- DeltaPnL, DeltaReturn, Entries, CoveragePercent ve MissedEntries metrikleri eklendi.
- ConsoleFields ve CustomFields üzerinden sütun yönetimi sağlandı.
- OPT ekranlarında ondalık ayıracı nokta olarak düzenlendi.

#### Doğrulama

- Entegrasyon testleri eklendi ve mimari belgeler güncellendi.

**İlgili dosyalar** · [`ConfirmedOptimization.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/d1159dace274997763356d05aea138ca452364be/codes/src/AlgoTrade.Core/Trading/Optimization/ConfirmedOptimization.cs) · [`ConfirmationStrategy.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/d1159dace274997763356d05aea138ca452364be/codes/src/AlgoTrade.Core/Trading/Strategies/ConfirmationStrategy.cs) · [`ConfirmedOptimizationConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/d1159dace274997763356d05aea138ca452364be/codes/inputs/configs/appConfig/ConfirmedOptimizationConfig.json)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/d1159dace274997763356d05aea138ca452364be/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k54"></a>

### 54 · Entry Confirmation ve sanal hesap

[`a95e20c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56) · 29.12.2026 · 42 dosya · +2.111 / −55 satır

ConfirmedTrader kaynak stratejiyi sanal hesapta çalıştırdı. ConfirmationStrategy sanal pozisyonu ve fiyat hareketini izleyerek gerçek hesabın kararını üretti.

`[10]` ile teyitli tekli koşum açıldı. AL ve SAT için ayrı kurallar seçilebildi. Delta Return ile iki hesabın getiri farkı incelenebildi.

- ConfirmedTrader ve ConfirmationStrategy sınıfları eklendi.
- Sanal ve gerçek hesapların eş zamanlı çalışması sağlandı.
- AL ve SAT için bağımsız giriş teyidi parametreleri eklendi.
- Yüzde, puan, tutar ve bekleme süresi koşulları desteklendi.
- Teyitli SingleTrader CSX koşum betiği hazırlandı.
- Sanal ve gerçek hesap grafikleri ile Delta Return paneli eklendi.
- OHLC sinyal görünümü ve renk seçenekleri düzenlendi.
- Teyitli koşumların arşivlenmesi ve yeniden görüntülenmesi sağlandı.
- Reports ve Report Viewer entegrasyonları tamamlandı.
- Pozisyon sonrası zarar ve giriş teyidi analizleri eklendi.
- Ana menü düzenlendi ve teyitli koşum arşivleri koruma altına alındı.
- Test senaryoları ve mimari belgeler güncellendi.

> Oturum notunda Release ortamında 110 testin geçtiği yazıldı. Sonraki eşik ayarları JSON düzeyinde kontrol edildi. Son %0.75 değeriyle tam koşum bu kayıtta belgelenmedi.

**İlgili dosyalar** · [`ConfirmedTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/codes/src/AlgoTrade.Core/Trading/Analysis/ConfirmedTrader.cs) · [`ConfirmationStrategy.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/codes/src/AlgoTrade.Core/Trading/Strategies/ConfirmationStrategy.cs) · [`ConfirmedTraderConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/codes/inputs/configs/appConfig/ConfirmedTraderConfig.json) · [`PositionAnalysis.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/codes/src/AlgoTrade.Core/Trading/Analysis/PositionAnalysis.cs) · [`SESSION.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/docs/SESSION.md)

**Test dosyaları** · [`PositionAnalysisTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/codes/tests/AlgoTrade.Tests/PositionAnalysisTests.cs) · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a95e20c9f23d2b949abb4e5fbc05d0a349f55e56/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="d20261228"></a>

## 28.12.2026 · Dönüş analizi, yaşam döngüsü, MultipleTrader ve MTB

- [53 · MultipleTrader grup arşivleri ve rapor üretimi](#k53)
- [52 · Sabit ve kayan performans dönemleri](#k52)
- [51 · MultipleTrader ve ortak koşum dizinleri](#k51)
- [50 · Ham strateji kararının saklanması](#k50)
- [49 · SingleTrader nesnesinin yeniden kullanımı](#k49)
- [48 · Metrik karşılaştırması ve ZigZag teyit sırası](#k48)
- [47 · Grafikten bar ve aralık kopyalama](#k47)
- [46 · Piyasa yapısı ve dönüş istatistikleri](#k46)

<a id="k53"></a>

### 53 · MultipleTrader grup arşivleri ve rapor üretimi

[`b9a91c5`](https://github.com/aykut55/AlgoTradeWithGPT/commit/b9a91c5bb03a915dd6b73b951d1bf3765dc35581) · 28.12.2026 · 16 dosya · +738 / −212 satır

Grup kararları ile çocuk sinyalleri MTB kaydında, ayrıntılı hesap sonuçları STB kayıtlarında saklandı. Rapor üretimi arşiv okuma yoluna bağlandı.

Bir grup yeniden açıldığında ana hesap ve çocuklar arasında geçiş yapılabildi. Tekrar strateji çalıştırmadan grup raporları yeniden üretilebildi.

- Grup kararları ve child sinyalleri için sıkıştırılmış MTB arşiv formatı oluşturuldu.
- MainTrader ve child hesapların STB arşivlerinin otomatik oluşturulması sağlandı.
- Son MultipleTrader koşumunun ve seçilen grup arşivinin yeniden hesaplama yapılmadan açılması sağlandı.
- Arşiv üzerinden Signals, OHLC hesap seçimi, Bar Kararları ve hesap bazlı Report Viewer desteği eklendi.
- MultipleTrader arşivinden ana ve alt hesap raporlarının yeniden üretilmesi sağlandı.
- SingleTrader ve MultipleTrader CSV/TXT yazımı optimize edildi.
- Dosya içerikleri ve sütun hizaları korunarak büyük TXT dosyalarının yazım süresi yaklaşık %31 azaltıldı.
- Rapor yazım sürelerinin loglanması sağlandı.
- Archive / Current klasör geçişlerinde geçici Windows dosya kilitlerine karşı yeniden deneme mekanizması eklendi.
- Ana menüde SingleTrader ve MultipleTrader arşiv işlemleri gruplandırıldı. Shared, Optimization ve ZigZag bölümleri ayrıldı.
- MTB dosyaları Git kapsamı dışında bırakıldı.

#### Doğrulama

- Regresyon testleri ve mimari belgeler güncellendi.

**İlgili dosyalar** · [`MultipleTraderArchive.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b9a91c5bb03a915dd6b73b951d1bf3765dc35581/codes/src/AlgoTrade.Core/Trading/Reports/MultipleTraderArchive.cs) · [`MultipleTraderReport.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b9a91c5bb03a915dd6b73b951d1bf3765dc35581/codes/src/AlgoTrade.Core/Trading/Reports/MultipleTraderReport.cs) · [`ReportLine.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b9a91c5bb03a915dd6b73b951d1bf3765dc35581/codes/src/AlgoTrade.Core/Trading/Reports/ReportLine.cs)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b9a91c5bb03a915dd6b73b951d1bf3765dc35581/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k52"></a>

### 52 · Sabit ve kayan performans dönemleri

[`bebc77c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/bebc77c9012bc28072b236e0b84c5642e78f4402) · 28.12.2026 · 2 dosya · +123 / −7 satır

Dönemlerin oluşturulma biçimi ile yüzdesel getirinin başlangıç sermayesi ayrı seçenekler haline getirildi.

Aynı ayın getirisi koşum başındaki veya ay başındaki sermayeye göre incelenebildi. Filtrelenmiş dönemler kendi sonuç sayılarına göre sayfalandı.

- Saatlik, günlük, haftalık, aylık ve yıllık dönem seçenekleri eklendi.
- Sabit dönem ve kayan pencere hesaplama yöntemleri eklendi.
- Kayan pencerelerin saat, gün, hafta ve ay bazında ilerlemesi sağlandı.
- Getiri yüzdelerinin boş gösterilmesi sorunu giderildi.
- Koşum başı ve dönem başı sermayeye göre getiri hesaplama seçenekleri eklendi.
- Tarih aralığı, kârlı, zararlı ve başabaş dönem filtreleri eklendi.
- Sayfalama mekanizması filtrelenmiş sonuçlara uyarlandı.
- SingleTrader ve MultipleTrader arşivleriyle uyumluluk sağlandı.
- Tasarım belgeleri güncellendi.

**İlgili dosyalar** · [`viewer.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bebc77c9012bc28072b236e0b84c5642e78f4402/codes/src/AlgoTrade.ReportViewer/Web/viewer.js) · [`README.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bebc77c9012bc28072b236e0b84c5642e78f4402/docs/design/README.md)

[Günlük dizine dön](#gunler)

<a id="k51"></a>

### 51 · MultipleTrader ve ortak koşum dizinleri

[`07577ff`](https://github.com/aykut55/AlgoTradeWithGPT/commit/07577ff391543e5fba84a8c38961ef8a9f1efb2c) · 28.12.2026 · 53 dosya · +3.249 / −326 satır

Alt hesapların kendi strateji kararları bir bileşke üzerinden ana hesaba aktarıldı. Hesapların aynı bar üzerindeki karar sırası ve yeniden giriş davranışı tanımlandı.

02 numaralı betikle çoklu koşum çalıştırılabildi. Current ile güncel çıktı, Archive ile tamamlanmış koşumlar izlenebildi. Report Viewer üzerinden hesap seçimi yapılabildi.

- MultipleTrader içinde bir ana hesap ve bağımsız SingleTrader hesaplarının yapılandırılması sağlandı.
- Reset, Init, RunOneStep ve Terminate akışları birleştirildi. Alt hesapların seri ve paralel çalışması desteklendi.
- Ham sinyaller veya gerçekleşen pozisyonlar üzerinden MajorityConsensus ve NetConsensus CSX stratejileriyle bileşke karar üretimi eklendi.
- Ana hesabın emir, komisyon, kâr al, zarar kes ve zaman filtreleri SingleTrader'ın merkezi işlem yönetimine bağlandı.
- Stop, kâr al ve seans kapanışı sonrası yeniden giriş kuralları eklendi.
- Menü ve `02_RunMultipleTraderWithProgressAsync.csx` aynı akışa bağlandı.
- Ana ve alt hesap raporları ayrıldı. Bar kararları, oylar, hedef, uygulanan emir ve giriş engelleri ortak CSV ve hizalı TXT'ye yazıldı.
- MultipleTrader grafik şablonu, hesap bazında OHLC işaretleri, seçilebilir sinyaller ve Bar Kararları tablosu eklendi.
- Report Viewer'da hesap seçimi ve koşuma ait bar kararları desteklendi.

#### Dizin değişiklikleri

- `outputs/logs/singleTrader/<sembol>/<periyot>` yolu `outputs/logs/singleTrader/Current/<sembol>/<periyot>` olarak değiştirildi.
- `outputs/logs/multipleTrader/{koşum}` yerine Current ve Archive/{koşum} dizinleri kullanılmaya başlandı.
- `outputs/zigzag` altında son koşumun çift kopyalanması kaldırıldı.
- Önceki Current, yeni raporlar tamamlandıktan sonra kopyalanmadan Archive altına taşındı. Koşum kimliği `Run.json` ile saklandı.
- Trader raporları açılış temizliğinden çıkarıldı. Eski rapor yolları, STB ve ZZB yedekleri ile OPT'nin devam mekanizması korundu.
- Regresyon testleri ve tasarım belgeleri güncellendi.

> Birleşik hesap örneklerinde 0 numaralı profil iki EMA hesabını ve SuperTrend’i MajorityConsensus ile değerlendirdi. 1 numaralı profil beş EMA hesabı için NetConsensus ile en az iki net oy aradı.

**İlgili dosyalar** · [`MultipleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/codes/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs) · [`MultipleTraderConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/codes/inputs/configs/appConfig/MultipleTraderConfig.json) · [`MajorityConsensus.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/codes/inputs/scripts/consensus/MajorityConsensus.csx) · [`RunOutput.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/codes/src/AlgoTrade.Core/Trading/RunOutput.cs) · [`MultipleTrader.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/docs/design/MultipleTrader.md)

**Test dosyaları** · [`SingleTraderTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/codes/tests/AlgoTrade.Tests/SingleTraderTests.cs) · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/07577ff391543e5fba84a8c38961ef8a9f1efb2c/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k50"></a>

### 50 · Ham strateji kararının saklanması

[`e9189d1`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e9189d1ef9d6f4e9709462dce20837f472644ed3) · 28.12.2026 · 11 dosya · +120 / −19 satır

RawStrategySignal ile otomatik çıkış ve filtreler uygulanmadan önceki strateji kararı ayrı gözlemlenebilir hale geldi.

Örneğin strateji SAT üretirken otomatik çıkış gerçekleşirse stratejinin ilk kararı ile uygulanan işlem ayrı incelenebilir. Her yeni bar eski ham kararı temizler.

- Stratejinin filtre, kâr al ve zarar kes işlemleri öncesindeki ham AL, SAT ve FLAT kararlarına erişim sağlandı.
- Ortak sinyal değerlendirme altyapısı ve özel CSX stratejileri güncellendi.
- Ham sinyalin her bar başlangıcında, Reset ve Init sırasında temizlenmesi sağlandı.
- Mevcut emir, loglama ve raporlama davranışları korundu.

#### Doğrulama

- Sinyal ayrımına ilişkin regresyon testleri eklendi.

**İlgili dosyalar** · [`SingleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9189d1ef9d6f4e9709462dce20837f472644ed3/codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) · [`Strategy001_BarAcilisi.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9189d1ef9d6f4e9709462dce20837f472644ed3/codes/inputs/scripts/strategies/customStrategies/Strategy001_BarAcilisi.csx)

**Test dosyaları** · [`SingleTraderTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9189d1ef9d6f4e9709462dce20837f472644ed3/codes/tests/AlgoTrade.Tests/SingleTraderTests.cs)

[Günlük dizine dön](#gunler)

<a id="k49"></a>

### 49 · SingleTrader nesnesinin yeniden kullanımı

[`b1c2eb2`](https://github.com/aykut55/AlgoTradeWithGPT/commit/b1c2eb2deb3890739db8273955e51004c77d84dd) · 28.12.2026 · 6 dosya · +362 / −4 satır

Önceki koşumun pozisyon, bekleyen emir ve stop durumunun sonraki koşuma sızmasına karşı yaşam döngüsü düzeltildi.

Bir koşum tamamlandıktan sonra geçersiz girdilerle Init çağrılırsa eski analiz sonuçlarının yeni çalışmaya aitmiş gibi kullanılmaması test edildi.

- Geçersiz Init sonrasında önceki koşum sonuçlarının kullanılmasının önüne geçildi.
- Bekleyen emirlerin ve stop kararlarının yeni koşuma taşınması engellendi.
- MultipleTrader öncesi SingleTrader eksik analizi ve tasarım belgeleri güncellendi.

#### Doğrulama

- Reset ve Init sonrasında koşum durumunun temizlenmesi doğrulandı.
- Long, Short, Flat ve ters pozisyon geçişleri test edildi.
- StopLoss, TakeProfit ve TrailingStop senaryoları doğrulandı.
- Komisyon, slippage, açılış fiyat boşlukları ve yetersiz bütçe kontrolleri test edildi.
- 19 yeni test senaryosu eklendi ve toplam 25 test başarıyla tamamlandı.

**İlgili dosyalar** · [`SingleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b1c2eb2deb3890739db8273955e51004c77d84dd/codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) · [`SingleTraderAnaliz.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b1c2eb2deb3890739db8273955e51004c77d84dd/docs/design/SingleTraderAnaliz.md)

**Test dosyaları** · [`SingleTraderTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b1c2eb2deb3890739db8273955e51004c77d84dd/codes/tests/AlgoTrade.Tests/SingleTraderTests.cs)

[Günlük dizine dön](#gunler)

<a id="k48"></a>

### 48 · Metrik karşılaştırması ve ZigZag teyit sırası

[`dbef1db`](https://github.com/aykut55/AlgoTradeWithGPT/commit/dbef1dbf526d144aac689fbff43031b514b97e06) · 28.12.2026 · 12 dosya · +772 / −100 satır

Optimizasyon eğrilerinin örneklenen noktalarıyla özgün barlar arasındaki eşleme düzeltildi. ZigZag tarafında dönüşten önceki karşıt fiyatın sonradan teyit olarak kullanılmasına engel olundu.

Aynı koşumun net ve brüt sonuçları birlikte izlenebildi. Farklı ölçeklerdeki metrikler için bağımsız eksen seçilebildi.

- Getiri eğrilerindeki örnekleme ve bar numarası eşleştirmeleri düzeltildi.
- Metrik Karşılaştırma ekranı eklendi.
- Koşum Bazlı, Metrik Bazlı ve Bağımsız eksen düzenleri oluşturuldu.
- Net ve brüt performans metriklerinin karşılaştırılması sağlandı.
- Senkronize crosshair ve sabit koşum seçimi eklendi.
- Zoom, bölge seçimi, eksen ölçeklendirme ve serbest pan desteği eklendi.
- Canlı veri güncellemelerinde açılır listelerin kapanması giderildi.
- ZigZag aynı bar teyit mekanizması iyileştirildi.
- Tasarım belgeleri ve çalışma planı güncellendi.

#### Doğrulama

- HeatMap ve paralel optimizasyon sonuçları doğrulandı.
- #563341 numaralı dip barı incelendi ve testler eklendi.

> Oturum notuna göre 57 .NET testi geçti. Son arayüz değişikliklerinin ardından grafik ayrıca derlendi. O aşamada tam test paketi tekrar çalıştırılmadı.

**İlgili dosyalar** · [`metric-comparison.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dbef1dbf526d144aac689fbff43031b514b97e06/codes/src/AlgoTrade.ReportViewer/Web/metric-comparison.js) · [`PriceActionIndicators.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dbef1dbf526d144aac689fbff43031b514b97e06/codes/src/AlgoTrade.Core/Trading/Indicators/PriceAction/PriceActionIndicators.cs) · [`SESSION.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dbef1dbf526d144aac689fbff43031b514b97e06/docs/SESSION.md)

**Test dosyaları** · [`ZigZagReportTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/dbef1dbf526d144aac689fbff43031b514b97e06/codes/tests/AlgoTrade.Tests/ZigZagReportTests.cs)

[Günlük dizine dön](#gunler)

<a id="k47"></a>

### 47 · Grafikten bar ve aralık kopyalama

[`638b6ac`](https://github.com/aykut55/AlgoTradeWithGPT/commit/638b6aca856ca203912f996c27d98078878176f7) · 28.12.2026 · 10 dosya · +471 / −142 satır

Panoya aktarılan sütunlar o anda grafikte görünen fiyat ve gösterge serilerinden oluşturuldu. Bar seçimiyle önizleme aynı veri noktasına bağlandı.

Tek bar dikey metin olarak, bir aralık ise Excel’e aktarılabilecek tablo olarak kopyalanabildi. Optimizasyon eğrilerindeki eşleme sorunu takip işi olarak kaydedildi.

- Tek bar ve aralık bazlı panoya kopyalama eklendi.
- Hizalı metin ve Excel uyumlu tablo formatları desteklendi.
- Tek bar bilgilerinin dikey gösterimi ve kopyalanması sağlandı.
- Tıklayınca otomatik kopyalama seçeneği eklendi.
- Sabit örnek indikatör hesaplamaları kaldırıldı.
- Görünür analiz ve gösterge serilerinin dinamik aktarımı sağlandı.
- Bar seçimi, OHLC bilgileri ve kopyalanan veriler eşitlendi.
- Bar numaralarındaki binlik ayırıcılar kaldırıldı.
- Ondalık sayı formatları düzenlendi.
- Temizle işleminin tablo önizlemelerini de sıfırlaması sağlandı.
- Optimizasyon grafiğindeki bar eşleme sorunu TODO listesine eklendi.

**İlgili dosyalar** · [`ChartFrame.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/638b6aca856ca203912f996c27d98078878176f7/codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/638b6aca856ca203912f996c27d98078878176f7/codes/src/AlgoTrade.LightweightCharts/Web/chart.js) · [`Chart.html`](https://github.com/aykut55/AlgoTradeWithGPT/blob/638b6aca856ca203912f996c27d98078878176f7/codes/src/AlgoTrade.LightweightCharts/Web/Chart.html)

[Günlük dizine dön](#gunler)

<a id="k46"></a>

### 46 · Piyasa yapısı ve dönüş istatistikleri

[`99d8cda`](https://github.com/aykut55/AlgoTradeWithGPT/commit/99d8cdae4f0db0a972604efe7c0cf6fb4694499a) · 28.12.2026 · 21 dosya · +1.034 / −87 satır

ZigZagReversals ile dönüşlerin oluştuğu ve teyit edildiği anlar ayrı izlendi. Yapı değişimleri ve profil sonuçları istatistiklere bağlandı.

Bir dönüş incelenirken oluşum barındaki bilgiyle daha sonra teyit edilen hareket karşılaştırılabildi. Destek ve direnç bölgeleri fiyat kümeleriyle birlikte değerlendirilebildi.

- Trend yönü, gücü ve süresi ile HH, HL, LH, LL, BOS ve CHoCH analizleri eklendi.
- Profil bazlı dönüş istatistikleri ve MFE/MAE dağılımları oluşturuldu.
- Erken dönüş tespiti ve profiller arası teyit karşılaştırmaları eklendi.
- Fractal, Swing, ATR ZigZag, Donchian ve uyumsuzluk analizleri eklendi.
- Destek, direnç, fiyat kümelenmesi ve dönüş puanı hesaplandı.
- Genel Değerlendirme paneli oluşturuldu.
- Alt panelde tüm ve görünür profiller arasında seçim sağlandı.
- Varsayılan profil görünürlüğü konfigürasyona taşındı ve Defaults düğmesi eklendi.
- Grafik pencereleri sürüklenebilir hale getirildi.
- Tasarım belgeleri ve TODO listesi güncellendi.

#### Doğrulama

- Gelecek verisinin kullanımına yönelik kontroller ve otomatik testler eklendi.

**İlgili dosyalar** · [`ZigZagReversals.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/99d8cdae4f0db0a972604efe7c0cf6fb4694499a/codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagReversals.cs) · [`ZigZagStatistics.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/99d8cdae4f0db0a972604efe7c0cf6fb4694499a/codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagStatistics.cs) · [`ZigZagTrend.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/99d8cdae4f0db0a972604efe7c0cf6fb4694499a/codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagTrend.cs)

**Test dosyaları** · [`ZigZagQualityTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/99d8cdae4f0db0a972604efe7c0cf6fb4694499a/codes/tests/AlgoTrade.Tests/ZigZagQualityTests.cs) · [`ZigZagReportTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/99d8cdae4f0db0a972604efe7c0cf6fb4694499a/codes/tests/AlgoTrade.Tests/ZigZagReportTests.cs) · [`ZigZagTrendTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/99d8cdae4f0db0a972604efe7c0cf6fb4694499a/codes/tests/AlgoTrade.Tests/ZigZagTrendTests.cs)

[Günlük dizine dön](#gunler)

<a id="d20261227"></a>

## 27.12.2026 · Paralel optimizasyon, HeatMap ve ZigZag

- [45 · ZigZag dip ve tepe işaretleri](#k45)
- [44 · ZigZag dönüş kalitesi](#k44)
- [43 · Çoklu ZigZag analizi ve ZZB arşivi](#k43)
- [42 · Isı haritası ve paralel optimizasyon](#k42)

<a id="k45"></a>

### 45 · ZigZag dip ve tepe işaretleri

[`c6aa86a`](https://github.com/aykut55/AlgoTradeWithGPT/commit/c6aa86ad9348750881241ebe8e1ac456fbbb1899) · 27.12.2026 · 3 dosya · +16 / −14 satır

Alt panelde tepe ve diplerin yönü sıfır çizgisine göre ayrıldı. Değişiklik çizim ve gösterim ayarlarına uygulandı.

Kırmızı tepeler pozitif tarafta, yeşil dipler negatif tarafta izlenebilir. Tek bar ile birleştirilmiş mum görünümü ayrı kontrol edildi.

- Tepe değerleri pozitif, dip değerleri negatif yönde gösterildi.
- Tepe için kırmızı, dip için yeşil renk korundu.
- Panel başlığı, renk ayarları ve açıklamalar güncellendi.

#### Doğrulama

- Tek bar ve birleştirilmiş mum gösterimleri doğrulandı.

**İlgili dosyalar** · [`zigzag.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c6aa86ad9348750881241ebe8e1ac456fbbb1899/codes/src/AlgoTrade.LightweightCharts/Web/zigzag.js) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c6aa86ad9348750881241ebe8e1ac456fbbb1899/codes/src/AlgoTrade.LightweightCharts/Web/chart.js) · [`ZigZag.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c6aa86ad9348750881241ebe8e1ac456fbbb1899/docs/design/ZigZag.md)

[Günlük dizine dön](#gunler)

<a id="k44"></a>

### 44 · ZigZag dönüş kalitesi

[`f5376be`](https://github.com/aykut55/AlgoTradeWithGPT/commit/f5376bead1b4c2c89c7874ba8ecb7e903bee1509) · 27.12.2026 · 14 dosya · +808 / −98 satır

Bir dönüşü destekleyen profil sayısı, ağırlık, fiyat hareketi ve teyit gecikmesi bir arada değerlendirilebildi.

Yakın barlardaki dönüşler tolerans ayarıyla birlikte incelenebilir. Aynı yönde bir profilin birden çok kez sayılmaması için test eklendi.

- Ortak dönüş sayısı ve ağırlıklı profil katılımı hesaplandı.
- Fiyat değişimi, bar mesafesi ve teyit gecikmesi eklendi.
- Yapılandırılabilir ±N bar toleransı desteği sağlandı.
- Dönüş gücü (Pivot Strength), MFE ve MAE hesaplamaları eklendi.
- Grafik üzerinde Kalite Filtreleri paneli oluşturuldu.
- Dönüş detayları ve komşu bar gösterimi zenginleştirildi.
- Filtrelenmiş sonuçların CSV ve TXT formatında dışa aktarılması sağlandı.
- Kalite parametreleri `ZigZagConfig.json` üzerinden yönetilebilir hale getirildi.
- Eski ZZB kayıtlarıyla geriye dönük uyumluluk korundu.

#### Doğrulama

- Otomatik testler eklendi, tasarım belgeleri ve TODO listesi güncellendi.

**İlgili dosyalar** · [`ZigZagQuality.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/f5376bead1b4c2c89c7874ba8ecb7e903bee1509/codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagQuality.cs) · [`zigzag-quality.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/f5376bead1b4c2c89c7874ba8ecb7e903bee1509/codes/src/AlgoTrade.LightweightCharts/Web/zigzag-quality.js) · [`ZigZagConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/f5376bead1b4c2c89c7874ba8ecb7e903bee1509/codes/inputs/configs/appConfig/ZigZagConfig.json)

**Test dosyaları** · [`ZigZagQualityTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/f5376bead1b4c2c89c7874ba8ecb7e903bee1509/codes/tests/AlgoTrade.Tests/ZigZagQualityTests.cs)

[Günlük dizine dön](#gunler)

<a id="k43"></a>

### 43 · Çoklu ZigZag analizi ve ZZB arşivi

[`141e5bc`](https://github.com/aykut55/AlgoTradeWithGPT/commit/141e5bcf8a146fa2a7502344e83db7af2722d0ff) · 27.12.2026 · 33 dosya · +1.937 / −80 satır

ZigZagAnalysis, ZigZagChartData ve dışa aktarım işlemleri ayrıldı. Aynı fiyat serisine farklı dönüş profilleri uygulanabildi.

`04_ZigZagAnalysis.csx` ile analiz başlatılabildi. Sonradan yalnızca seçili profil ve bar aralığı dışa aktarılırken özgün bar numarası korundu.

- 23 profilli ZigZag analiz altyapısı oluşturuldu.
- `ZigZagConfig.json` üzerinden parametrik yönetim sağlandı.
- Bağımsız ZigZag analiz betiği ve menü seçenekleri eklendi.
- Dip, tepe, teyit ve komşuluk analizleri geliştirildi.
- TXT ve CSV formatlarında analiz çıktıları oluşturuldu.
- ZZB binary kayıt ve yedekleme altyapısı eklendi.
- Current, Archive ve Exports klasör yapısı oluşturuldu.
- LightweightCharts üzerinde ZigZag grafik desteği sağlandı.
- Güncel ve arşivlenmiş koşumların görüntülenmesi sağlandı.
- Profil yönetimi, filtreleme, renk ve çizgi ayarları eklendi.
- Dip ve tepe etiketlerine BarNo, fiyat ve yüzdesel değişim eklendi.
- Seçili profil ve bar aralığı bazında export desteği sağlandı.
- Script klasör yapısı ve ana menü düzenlendi.

#### Doğrulama

- Testler ve mimari dokümanlar güncellendi.

**İlgili dosyalar** · [`ZigZagAnalysis.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/141e5bcf8a146fa2a7502344e83db7af2722d0ff/codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagAnalysis.cs) · [`ZigZagChartData.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/141e5bcf8a146fa2a7502344e83db7af2722d0ff/codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagChartData.cs) · [`ZigZagConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/141e5bcf8a146fa2a7502344e83db7af2722d0ff/codes/inputs/configs/appConfig/ZigZagConfig.json) · [`04_ZigZagAnalysis.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/141e5bcf8a146fa2a7502344e83db7af2722d0ff/codes/inputs/scripts/runs/04_ZigZagAnalysis.csx)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/141e5bcf8a146fa2a7502344e83db7af2722d0ff/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k42"></a>

### 42 · Isı haritası ve paralel optimizasyon

[`7d06fd4`](https://github.com/aykut55/AlgoTradeWithGPT/commit/7d06fd4bbc9095979aebf4b359a92463bf50a51b) · 27.12.2026 · 17 dosya · +528 / −75 satır

Parametre düzleminde seçilen performans ölçütünün dağılımı görüntülendi. Her çalışan için ayrı bir SingleTrader örneği kullanıldı.

ParallelEnabled ve ThreadCount ile çalışmanın genişliği seçilebildi. Bir hücredeki yüksek getiri çevresindeki kombinasyonlarla birlikte incelenebildi.

- Dinamik parametre ve performans metriği seçimi desteklendi.
- HeatMap için hızlı metrik düğmeleri, renk ölçeği, yakınlaştırma ve gezinme özellikleri eklendi.
- Canlı ve arşivlenmiş optimizasyon sonuçlarının ısı haritasında görüntülenmesi sağlandı.
- Paralel optimizasyon için ParallelEnabled ve ThreadCount ayarları eklendi.
- Her çalışan için bağımsız SingleTrader ve gösterge önbelleği oluşturuldu.
- Sonuçların aday sırasıyla kaydedilmesi ve kaldığı yerden devam edilmesi sağlandı.
- Performans süresi hesaplaması düzeltildi.
- Mimari belgeler ve TODO listesi güncellendi.

#### Doğrulama

- Paralel çalışma ve sonuç eşdeğerliği için testler eklendi.

**İlgili dosyalar** · [`SingleTraderOptimizer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7d06fd4bbc9095979aebf4b359a92463bf50a51b/codes/src/AlgoTrade.Core/Trading/Optimization/SingleTraderOptimizer.cs) · [`optimization.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7d06fd4bbc9095979aebf4b359a92463bf50a51b/codes/src/AlgoTrade.ReportViewer/Web/optimization.js) · [`OptimizationViewer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7d06fd4bbc9095979aebf4b359a92463bf50a51b/codes/src/AlgoTrade.ReportViewer/OptimizationViewer.cs)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/7d06fd4bbc9095979aebf4b359a92463bf50a51b/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="d20261226"></a>

## 26.12.2026 · Optimization Viewer ve aday tekrarı

<a id="k41"></a>

### 41 · Optimization Viewer ve adayın yeniden çalıştırılması

[`b8cd977`](https://github.com/aykut55/AlgoTradeWithGPT/commit/b8cd9777fba5298956e4633722c1d7a09e0b7ff6) · 26.12.2026 · 33 dosya · +2.501 / −48 satır

Arşivdeki adayın parametreleri ile tekli işlem motoru arasında OptimizationReplay bağlantısı kuruldu. Tarama aşamalarının süreleri ayrı izlenebildi.

`[9h]` üzerinden sonuçlar incelenip seçilen aday aynı parametrelerle yeniden çalıştırılabildi. Doğrulama maliyetinin yönetimi için TraderValidator ayarı eklendi.

- Canlı ve çevrimdışı optimizasyon sonuçlarının görüntülenmesi sağlandı.
- Genel Bakış, Sonuçlar, Karşılaştırma, Getiri Eğrileri, Koşum Bilgisi ve Konsol sayfaları eklendi.
- Net ve brüt getiri eğrilerinin bağımsız binary dosyaya kaydedilmesi sağlandı.
- Getiri ve komisyon filtreleri, hızlı metrik seçimi ve sıralama desteği eklendi.
- Grafiklerde yakınlaştırma, bölge analizi ve eğri karşılaştırma desteği sağlandı.
- Taşınabilir, sekmeli ve canlı güncellenen koşum inceleme paneli eklendi.
- Koşum numarası, fare ve yön tuşlarıyla eğri seçimi sağlandı.
- Seçilen optimizasyon adaylarının SingleTrader ile yeniden çalıştırılması sağlandı.
- Koşum aşamalarının performans ölçümleri detaylandırıldı.
- TraderValidator kontrolü konfigürasyona bağlandı ve varsayılan olarak kapatıldı.
- Varsayılan veri periyodu 5 dakikaya ayarlandı.

#### Doğrulama

- Otomatik testler ve mimari belgeler güncellendi.

**İlgili dosyalar** · [`OptimizationViewer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b8cd9777fba5298956e4633722c1d7a09e0b7ff6/codes/src/AlgoTrade.ReportViewer/OptimizationViewer.cs) · [`OptimizationReplay.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b8cd9777fba5298956e4633722c1d7a09e0b7ff6/codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationReplay.cs) · [`optimization.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b8cd9777fba5298956e4633722c1d7a09e0b7ff6/codes/src/AlgoTrade.ReportViewer/Web/optimization.js)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/b8cd9777fba5298956e4633722c1d7a09e0b7ff6/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="d20261225"></a>

## 25.12.2026 · Strateji kataloğu, grafik araçları, optimizasyon ve CSX

- [40 · Kontrollü durdurma ve kısmi çıktılar](#k40)
- [39 · Numaralı koşum betikleri ve döngü yönetimi](#k39)
- [38 · Grafik araçlarının yerleşimi](#k38)
- [37 · CSX ile iş akışı ve arşiv erişimi](#k37)
- [36 · Sabit optimizasyon parametreleri](#k36)
- [35 · Optimizasyon kılavuzu ve yerel durum dosyaları](#k35)
- [34 · SingleTrader optimizasyonunun ilk sürümü](#k34)
- [33 · Periyot değişiminde geçersiz tarih düzeltmesi](#k33)
- [32 · Aralık analizi ve iki nokta ölçümü](#k32)
- [31 · Dinamik göstergeler ve zaman ayraçları](#k31)
- [30 · Strateji kataloğu ve sürümlü parametreler](#k30)

<a id="k40"></a>

### 40 · Kontrollü durdurma ve kısmi çıktılar

[`0ef6644`](https://github.com/aykut55/AlgoTradeWithGPT/commit/0ef66446495baec9d82dcb7b683a288bde568f53) · 25.12.2026 · 29 dosya · +394 / −102 satır

ConsoleStop klavye isteğini aldı, RunStop aynı durdurma bilgisini veri okuma, hesaplama ve rapor döngülerine taşıdı.

Esc veya Ctrl+C ile kesilen koşumda yarım raporlar .partial olarak ayırt edilebildi. Kesilmiş adayın sonraki devam sırasında tamamlanmış sayılması önlendi.

- Esc ve Ctrl+C ile kontrollü durdurma mekanizması geliştirildi.
- Veri okuma, strateji ve rapor yazma döngülerine durdurma kontrolleri eklendi.
- Bar gruplarının tamamlanmasının ardından Terminate çağrılması sağlandı.
- Yarım kalan CSV/TXT raporlarının .partial olarak korunması sağlandı.
- Tamamlanmamış STB dosyalarının yayımlanması engellendi.
- Grafik ve arka plan rapor işlemlerinin kontrollü kapatılması sağlandı.
- Optimizasyonda yarım kalan adayın Continue ile yeniden çalıştırılması sağlandı.
- CSX betiklerine kontrollü durdurma desteği eklendi.
- Durdurulan betiklerin `LastRun.json` durumunun Cancelled olarak kaydedilmesi sağlandı.

#### Doğrulama

- Birim testleri ve mimari belgeler güncellendi.

**İlgili dosyalar** · [`RunStop.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0ef66446495baec9d82dcb7b683a288bde568f53/codes/src/AlgoTrade.Core/Trading/RunStop.cs) · [`ConsoleStop.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0ef66446495baec9d82dcb7b683a288bde568f53/codes/AlgoTrade.Console/ConsoleStop.cs) · [`SingleTraderOptimizer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0ef66446495baec9d82dcb7b683a288bde568f53/codes/src/AlgoTrade.Core/Trading/Optimization/SingleTraderOptimizer.cs)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0ef66446495baec9d82dcb7b683a288bde568f53/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k39"></a>

### 39 · Numaralı koşum betikleri ve döngü yönetimi

[`cba4362`](https://github.com/aykut55/AlgoTradeWithGPT/commit/cba4362b7f088a17b58992a7df4f4f45cc0602d1) · 25.12.2026 · 22 dosya · +968 / −182 satır

OptimizationLoop ile aday döngüsünün, BarProgress ile koşum ilerlemesinin betiklerden yönetilmesi sağlandı.

01 tekli koşumu, 03 optimizasyonu örnekledi. 02 bu aşamada MultipleTrader için şablondu. Çalışan çoklu hesap örneği [`07577ff`](https://github.com/aykut55/AlgoTradeWithGPT/commit/07577ff391543e5fba84a8c38961ef8a9f1efb2c) ile tamamlandı.

- SingleTrader ve SingleTraderOptimizer yaşam döngülerinin CSX üzerinden yönetilmesi sağlandı.
- Script içerisinden konfigürasyon ve strateji parametrelerinin geçici olarak değiştirilmesi desteklendi.
- Script listeleme, dosya seçimi ve yeniden çalıştırma eklendi.
- MultipleTrader için boş script şablonu oluşturuldu.
- SingleTrader ilerleme göstergesi parametrik hale getirildi.
- Bellekte veri bulunmadığında SingleTrader ve optimizasyon için otomatik veri okuma eklendi.
- Optimizasyon Auto modunda uyumsuz koşumların arşivlenerek yeni tarama başlatılması sağlandı.
- Optimizasyon devam kontrolüne script kaynakları dahil edildi.
- ESC ile geri dönüş ve Q ile çıkış desteği düzenlendi.
- Mimari ve kullanım dokümanları güncellendi.

#### Doğrulama

- Birim ve entegrasyon testleri genişletildi.

**İlgili dosyalar** · [`01_RunSingleTraderWithProgressAsync.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/cba4362b7f088a17b58992a7df4f4f45cc0602d1/codes/inputs/scripts/runs/01_RunSingleTraderWithProgressAsync.csx) · [`03_RunSingleTraderOptWithProgressAsync.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/cba4362b7f088a17b58992a7df4f4f45cc0602d1/codes/inputs/scripts/runs/03_RunSingleTraderOptWithProgressAsync.csx) · [`SingleTraderOptimizer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/cba4362b7f088a17b58992a7df4f4f45cc0602d1/codes/src/AlgoTrade.Core/Trading/Optimization/SingleTraderOptimizer.cs)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/cba4362b7f088a17b58992a7df4f4f45cc0602d1/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k38"></a>

### 38 · Grafik araçlarının yerleşimi

[`5970577`](https://github.com/aykut55/AlgoTradeWithGPT/commit/59705770acc90aef01107640d46660af7c840b30) · 25.12.2026 · 4 dosya · +39 / −11 satır

Araçlar işlevlerine göre gruplandırıldı. Yatay kaydırma çubuğunda görünen yükseklik ile kullanıcı etkileşim alanı ayrı belirlendi.

Bir menü grubu gizlendiğinde ona ait ayraç da gizlendi. Report Viewer sağ araç çubuğundan açılabildi.

- İlişkili menü ve araçlar dikey ayraçlarla gruplandırıldı.
- Report Viewer sağ araç çubuğuna taşındı ve özel SVG ikon eklendi.
- Gizlenen menü gruplarının ayraçları otomatik gizlendi.
- Yatay kaydırma çubuğu ve tutamaçları aynı hizaya getirildi.
- Görünür yükseklik 16 px, fareyle yakalama alanı 24 px olarak ayarlandı.
- Grafik tasarım belgesi güncellendi.

**İlgili dosyalar** · [`Chart.html`](https://github.com/aykut55/AlgoTradeWithGPT/blob/59705770acc90aef01107640d46660af7c840b30/codes/src/AlgoTrade.LightweightCharts/Web/Chart.html) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/59705770acc90aef01107640d46660af7c840b30/codes/src/AlgoTrade.LightweightCharts/Web/chart.js)

[Günlük dizine dön](#gunler)

<a id="k37"></a>

### 37 · CSX ile iş akışı ve arşiv erişimi

[`94942b0`](https://github.com/aykut55/AlgoTradeWithGPT/commit/94942b0005dd668490adcd1281531ab8865006c5) · 25.12.2026 · 32 dosya · +1.086 / −93 satır

Konsoldaki veri okuma, strateji ve optimizasyon işlemlerine bir iş akışı oturumu üzerinden erişim sağlandı. Arşiv betiklerinin kullanım alanı ayrıca tanımlandı.

`SingleTrader.csx` bir koşumu başlatırken `ArchiveSummary.csx` kayıtlı sonuçlarla çalışabildi. Betik çalışmasının sonuç ve hata bilgileri `LastRun.json` üzerinden izlenebildi.

- Menü 8 ve Automatic modunda `AppConfig.json` üzerinden seçilen CSX dosyasının çalıştırılması sağlandı. Varsayılan olarak `SingleTrader.csx` seçildi ve otomatik script çalıştırma kapalı bırakıldı.
- Veri okuma, SingleTrader, optimizasyon, grafik ve arşiv işlemleri menü ve betikler için ortak bir oturum arayüzünde birleştirildi.
- Ana ayarlar değiştirilmeden farklı strateji ve işlem parametrelerinin ayrı oturumlarda denenebilmesi sağlandı.
- Optimizasyonda Auto, New ve Continue seçenekleri betiklere açıldı. Tekil koşum ve optimizasyon sonuçlarının özet olarak alınması sağlandı.
- Yardımcı CSX dosyaları için #load, Ctrl+C ile iptal ve derleme hatalarının raporlanması desteklendi. Agent'lar için koşum durumu, süre, hata ve sonuçlar `outputs/scripts/LastRun.json` dosyasına kaydedildi.
- Chart ve ReportViewer'a seçili STB arşivi üzerinde yapılandırılmış bir CSX dosyası çalıştırma seçeneği eklendi. Varsayılan olarak kapalı bırakıldı.
- Tekil koşum, optimizasyon, mod karşılaştırması, arşiv işlemleri ve arşiv özeti için beş örnek script eklendi.
- Koşum mimarisi, menü eşlemesi, agent ayarları ve kullanım örnekleri `docs/design/RunScripts.md` içinde belgelendi. refProje inceleme notları ve yol haritası güncellendi.

#### Doğrulama

- AlgoTrade.Tests projesine eklenen 10 testin tamamı geçti. Gerçek veriden alınan 512 barla menü ve script sonuçlarının eşitliği, tekrar koşum, atlanan adaylar ve kaldığı yerden devam doğrulandı.
- Chart ve ReportViewer için JavaScript sözdizimi kontrol edildi. Tarayıcıdaki CSX düğmeleri ve 1600 adaylık tam tarama denenmedi.

**İlgili dosyalar** · [`WorkflowScript.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/94942b0005dd668490adcd1281531ab8865006c5/codes/src/AlgoTrade.Core/Scripting/WorkflowScript.cs) · [`ArchiveScript.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/94942b0005dd668490adcd1281531ab8865006c5/codes/src/AlgoTrade.Core/Scripting/ArchiveScript.cs) · [`Program.Scripts.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/94942b0005dd668490adcd1281531ab8865006c5/codes/AlgoTrade.Console/Program.Scripts.cs) · [`RunScripts.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/94942b0005dd668490adcd1281531ab8865006c5/docs/design/RunScripts.md)

**Test dosyaları** · [`WorkflowTests.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/94942b0005dd668490adcd1281531ab8865006c5/codes/tests/AlgoTrade.Tests/WorkflowTests.cs)

[Günlük dizine dön](#gunler)

<a id="k36"></a>

### 36 · Sabit optimizasyon parametreleri

[`e5e4f6c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e5e4f6cda594964b999bf4be4abba251bf00aff5) · 25.12.2026 · 14 dosya · +160 / −16 satır

Tarama eksenleri ile tüm kombinasyonlarda aynı kalacak değerler ayrıldı. Aynı alanın iki kümede birden seçilmesi engellendi.

Bir ortalama süresi FixedStrategyParameters ile sabitlenirken diğer süre taranabildi. Sabit işlem koşullarındaki değişiklikler de devam denetimine girdi.

- FixedStrategyParameters ve FixedTradeParams desteği eklendi.
- Sabit ve taranacak parametrelerin bağımsız yönetilmesi sağlandı.
- `AppConfig.json` üzerinden parametrelerin override edilmesi sağlandı.
- Sabit ve taranan parametreler için çakışma kontrolü eklendi.
- Sabit parametreler konsol ve sonuç dosyası başlıklarına eklendi.
- Parametre değişiklikleri kaldığı yerden devam kontrolüne dahil edildi.
- SingleTrader ve CSX stratejilerine GeneralModeIndex desteği eklendi.
- GeneralModeIndex varsayılan değeri 0 olarak yapılandırıldı.
- Mimari ve kullanım dokümantasyonu güncellendi.

**İlgili dosyalar** · [`OptimizationPlan.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e5e4f6cda594964b999bf4be4abba251bf00aff5/codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationPlan.cs) · [`OptimizationSettings.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e5e4f6cda594964b999bf4be4abba251bf00aff5/codes/src/AlgoTrade.Core/AppConfig/OptimizationSettings.cs) · [`OptimizationStore.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e5e4f6cda594964b999bf4be4abba251bf00aff5/codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationStore.cs)

[Günlük dizine dön](#gunler)

<a id="k35"></a>

### 35 · Optimizasyon kılavuzu ve yerel durum dosyaları

[`c2d7ad1`](https://github.com/aykut55/AlgoTradeWithGPT/commit/c2d7ad139f35e1a259096443583a2ec0bab30b4c) · 25.12.2026 · 6 dosya · +159 / −4 satır

Optimizasyonun başlatılması, sürdürülmesi ve sonuçlarının yorumlanması tasarım belgelerinde toplandı. Bu değişikliğin kapsamı belgeler ve Git kurallarıydı.

`OptimizationState.json` ile aynı yolun .lock ve .tmp dosyaları Git dışında tutuldu. Bir makinenin yarım koşum bilgisi böylece kaynak değişikliklerine karışmaz.

Bu kayıt ile dışlanan yerel dosyalar `/codes/inputs/optimization/OptimizationState.json`, `OptimizationState.json.lock` ve `OptimizationState.json.tmp` oldu.

**İlgili dosyalar** · [`.gitignore`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c2d7ad139f35e1a259096443583a2ec0bab30b4c/.gitignore) · [`Optimization.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c2d7ad139f35e1a259096443583a2ec0bab30b4c/docs/design/Optimization.md) · [`SESSION.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c2d7ad139f35e1a259096443583a2ec0bab30b4c/docs/SESSION.md)

[Günlük dizine dön](#gunler)

<a id="k34"></a>

### 34 · SingleTrader optimizasyonunun ilk sürümü

[`e9f0a48`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e9f0a4818f987861028c2a4bf9b7685dcab04130) · 25.12.2026 · 30 dosya · +2.203 / −221 satır

OptimizationPlan ile parametre kombinasyonları numaralandırıldı. OptimizationStore koşum durumunu ve kalıcı sonuçları, OptimizationResults sonuçların hesaplanıp sıralanmasını üstlendi.

Bir stratejinin dönem parametreleriyle işlem ayarları aynı taramada değiştirilebildi. Kesilen tarama için Continue, yeni bir deneme için New seçilebildi.

- Konfigürasyon tabanlı SingleTraderOptimization altyapısı oluşturuldu.
- Strateji ve TradeParams parametrelerinin taranması sağlandı.
- New, Continue ve Auto çalışma seçenekleri eklendi.
- Durum kaydı, kaldığı yerden devam ve sonuç arşivleme mekanizmaları geliştirildi.
- CSV, TXT ve STB çıktı desteği eklendi.
- Parametrik sonuç sıralama ve konsol ilerleme göstergeleri eklendi.
- Minimal, Standard, Full ve Custom istatistik profilleri tanımlandı.
- İstatistik hesaplamaları tek geçişte gerçekleştirilecek şekilde iyileştirildi.
- Performans ölçüm kayıtları eklendi.
- Yüzdesel veri okuma filtreleri eklendi.
- Varsayılan veri okuma filtresi All olarak ayarlandı.
- Mimari ve kullanım dokümantasyonu güncellendi.

**İlgili dosyalar** · [`OptimizationPlan.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9f0a4818f987861028c2a4bf9b7685dcab04130/codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationPlan.cs) · [`OptimizationStore.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9f0a4818f987861028c2a4bf9b7685dcab04130/codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationStore.cs) · [`OptimizationResults.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9f0a4818f987861028c2a4bf9b7685dcab04130/codes/src/AlgoTrade.Core/Trading/Optimization/OptimizationResults.cs) · [`OptimizationConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e9f0a4818f987861028c2a4bf9b7685dcab04130/codes/inputs/configs/appConfig/OptimizationConfig.json)

[Günlük dizine dön](#gunler)

<a id="k33"></a>

### 33 · Periyot değişiminde geçersiz tarih düzeltmesi

[`aa3f519`](https://github.com/aykut55/AlgoTradeWithGPT/commit/aa3f5194a06f2e935094f5ce4a682d3bea91824c) · 25.12.2026 · 2 dosya · +12 / −4 satır

Önceki periyodun bar indeksleri yeni serinin zaman eksenine taşındığında oluşan Invalid time value hatası giderildi.

Aralık Analizi açıkken periyot değiştirilirse eski seçim temizlenir. Yeni periyotta veri bulunmazsa mevcut grafik korunur.

- Periyot değişiminden önce Aralık Analizi panelinin otomatik kapatılması sağlandı.
- Önceki periyoda ait bar indeksleri ve görünüm bilgileri temizlendi.
- Zaman ekseni ve scrollbar güncellemelerinde geçersiz tarih oluşması engellendi.
- Yeni periyotta veri bulunamadığında mevcut grafiğin korunması sağlandı.
- Tasarım belgesi güncellendi.

> Sonraki [`c2d7ad1`](https://github.com/aykut55/AlgoTradeWithGPT/commit/c2d7ad139f35e1a259096443583a2ec0bab30b4c) kaydının oturum notunda 1 dakikadan 1 saate geçişte hata yeniden üretildi. Düzeltme sonrası normal ve büyütülmüş görünüm, geri dönüş ve boş veri davranışı örnek veriyle doğrulandı.

**İlgili dosyalar** · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/aa3f5194a06f2e935094f5ce4a682d3bea91824c/codes/src/AlgoTrade.LightweightCharts/Web/chart.js) · [`README.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/aa3f5194a06f2e935094f5ce4a682d3bea91824c/docs/design/README.md)

[Günlük dizine dön](#gunler)

<a id="k32"></a>

### 32 · Aralık analizi ve iki nokta ölçümü

[`c8ca65e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/c8ca65e75f2dc2f778f08cdb71a47d21a7c2a3b7) · 25.12.2026 · 5 dosya · +684 / −27 satır

Bir bar aralığının analizi ile kullanıcı tarafından seçilen iki fiyat noktası arasındaki ölçüm ayrı kontrollerle yönetildi.

Başlangıç ve bitiş sınırları sürüklenerek inceleme dönemi değiştirilebildi. İki noktadaki fiyat farkı ve yüzdesi ayrıca görüntülenebildi.

- Aralık Analizi menüsü ve sağ analiz paneli eklendi.
- Başlangıç ve bitiş barlarının grafik üzerinden seçilebilmesi sağlandı.
- Seçilen aralık renkli dikey çizgiler ve yarı saydam arka plan ile vurgulandı.
- Başlangıç ve bitiş tutamaçları OHLC panelinde aynı hizada konumlandırıldı.
- Aralık sınırlarının mouse ile sürüklenerek değiştirilmesi sağlandı.
- Başlangıç ve bitiş barları için ayarlanabilir N bar adımlı ileri/geri düğmeleri eklendi.
- Orta taşıma tutamacı ile seçilen bar sayısı korunarak aralığın tamamının taşınması sağlandı.
- Aralık sınırlarının ve seçili aralığın klavye oklarıyla hareket ettirilmesi sağlandı.
- Aralık değişikliklerinde istatistiklerin anlık güncellenmesi sağlandı.
- Bar sayısı, geçen süre, fiyat farkı ve yüzdesel değişim hesaplamaları eklendi.
- En yüksek ve en düşük fiyatlar, tarihleri, bar indeksleri ve başlangıca göre yüzdesel değişimleri gösterildi.
- Maksimum geri çekilme ve maksimum yükseliş hesaplamaları eklendi.
- Min/Max fiyat etiketlerinin grafik üzerinde gösterilmesi sağlandı.
- Fare ucunda başlangıç fiyatına göre anlık değişim gösterimi eklendi.
- Zoom seviyesine göre otomatik seyrekleşen yatay mum üstü yüzde etiketleri eklendi.
- Başlangıç fiyatı referans çizgisi ve sıfır bazlı yüzdesel değişim alt paneli eklendi.
- Seçili aralık içerisinde iki nokta arasında bağımsız fiyat ve yüzde ölçümü sağlandı.
- İki nokta arasındaki değişimin renkli oklu yay ile gösterilmesi sağlandı.
- Analiz ve ölçüm gösterim seçenekleri bağımsız onay kutularıyla yönetilebilir hale getirildi.
- Grafik etkileşimleri ve tasarım belgeleri güncellendi.

**İlgili dosyalar** · [`Chart.html`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c8ca65e75f2dc2f778f08cdb71a47d21a7c2a3b7/codes/src/AlgoTrade.LightweightCharts/Web/Chart.html) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c8ca65e75f2dc2f778f08cdb71a47d21a7c2a3b7/codes/src/AlgoTrade.LightweightCharts/Web/chart.js)

[Günlük dizine dön](#gunler)

<a id="k31"></a>

### 31 · Dinamik göstergeler ve zaman ayraçları

[`e53fd40`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e53fd406974ec2edcd5c941be2ec507118af5333) · 25.12.2026 · 13 dosya · +1.707 / −144 satır

IndicatorRegistry ile göstergelerin parametreleri ve grafik seçenekleri tarayıcıya sunuldu. Stratejinin ürettiği çizimlerin yanında kullanıcı göstergeleri de yönetilebildi.

Aynı göstergenin farklı süreli iki örneği eklenip ayrı renk ve panellerde izlenebildi. Sık kullanılanlar favorilere alınabildi.

- C# göstergelerinin dinamik olarak kullanılabilmesi için IndicatorRegistry eklendi.
- Göstergeler ve Stratejiler penceresi Bizim ve OnSite kategorileriyle düzenlendi.
- Gösterge arama, favoriler ve kaynak filtreleme özellikleri eklendi.
- Aynı göstergenin farklı parametrelerle birden fazla eklenmesi sağlandı.
- Göstergelerin OHLC ve alt paneller arasında taşınması ve kopyalanması sağlandı.
- Gösterge parametreleri, renkleri ve çizgi kalınlıkları düzenlenebilir hale getirildi.
- Gösterge ve panel görünürlükleri birbirinden bağımsız hale getirildi.
- Gizleme, kaldırma ve menü senkronizasyonu sorunları giderildi.
- Bazı hareketli ortalama ve momentum göstergelerindeki hesaplama hataları düzeltildi.
- FitToScreen (Ultra), Full Data ve önceki görünüme dönüş düğmeleri eklendi.
- Merkez odaklı yakınlaştırma, sağa hizalama ve dikey ortalama özellikleri eklendi.
- Grafik ve alt kaydırıcı arasındaki senkronizasyon iyileştirildi.
- Açılır menülü hızlı tarih aralığı kontrolleri eklendi.
- Saatlik, günlük, haftalık, aylık, yıllık ve özel zaman ayraçları eklendi.
- Ayraçların görünüm ayarları ve periyoda göre hatırlanması sağlandı.
- Mimari belgeler ve geliştirme yol haritası güncellendi.

**İlgili dosyalar** · [`IndicatorRegistry.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e53fd406974ec2edcd5c941be2ec507118af5333/codes/src/AlgoTrade.Core/Trading/Indicators/IndicatorRegistry.cs) · [`Indicators.html`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e53fd406974ec2edcd5c941be2ec507118af5333/docs/design/Indicators.html) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e53fd406974ec2edcd5c941be2ec507118af5333/codes/src/AlgoTrade.LightweightCharts/Web/chart.js)

[Günlük dizine dön](#gunler)

<a id="k30"></a>

### 30 · Strateji kataloğu ve sürümlü parametreler

[`e520c59`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e520c5955eab18c8bfde42efbc97baa45929213c) · 25.12.2026 · 49 dosya · +9.667 / −20 satır

30 temel ve 4 özel strateji ayrı betik dizinlerine yerleştirildi. 34 strateji için birden fazla ayar kümesi tanımlanabildi.

`AppConfig.json` içindeki Id stratejiyi, Version ise o stratejiye ait profili seçti. Sürüm bilgisi önbellek eşleşmesine de dahil edildi.

- 30 Simple ve 4 Custom strateji CSX mimarisine uyarlandı.
- Stratejiler simpleStrategies ve customStrategies klasörlerine ayrıldı.
- StrategyBase ortak sinyal ve çıkış yönetimi geliştirildi.
- `StrategyConfig.json` içerisinde 74 parametre profili tanımlandı.
- `AppConfig.json` üzerinden Id ve Version ile strateji seçimi sağlandı.
- Parametre kalıtımı ve katmanlı Overrides desteği genişletildi.
- Strateji sürüm bilgileri loglara ve koşum önbelleğine eklendi.
- Mimari belgeler ve kullanım rehberi güncellendi.
- Tüm stratejiler yeni tasarıma göre gözden geçirildi ve düzeltildi.

**İlgili dosyalar** · [`StrategyConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e520c5955eab18c8bfde42efbc97baa45929213c/codes/inputs/configs/appConfig/StrategyConfig.json) · [`SimpleATRStrategy.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e520c5955eab18c8bfde42efbc97baa45929213c/codes/inputs/scripts/strategies/simpleStrategies/SimpleATRStrategy.csx) · [`Strategy001_BarAcilisi.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e520c5955eab18c8bfde42efbc97baa45929213c/codes/inputs/scripts/strategies/customStrategies/Strategy001_BarAcilisi.csx)

[Günlük dizine dön](#gunler)

<a id="d20261224"></a>

## 24.12.2026 · WebChart, STB, Report Viewer ve StrategyBase

- [29 · StrategyBase üzerinde ortak parametre ve çıkışlar](#k29)
- [28 · İşlem geçmişi ve fiyat grafiğine geçiş](#k28)
- [27 · Report Viewer genel bakışı](#k27)
- [26 · Bağımsız Web Report Viewer](#k26)
- [25 · Grafikte rapor profili seçimi](#k25)
- [24 · STB v2, önbellek ve arşivden rapor](#k24)
- [23 · İlk STB kayıtları ve isteğe bağlı hesaplama](#k23)
- [22 · Stratejiden bağımsız parametre ve çizim tanımları](#k22)
- [21 · Grafik aralığı, panel yerleşimi ve gezinme](#k21)
- [20 · FX üzerinden işlem gören kripto sembolleri](#k20)
- [19 · Grafikten yeniden koşum ve metal sözleşmeleri](#k19)

<a id="k29"></a>

### 29 · StrategyBase üzerinde ortak parametre ve çıkışlar

[`9b5d623`](https://github.com/aykut55/AlgoTradeWithGPT/commit/9b5d623c2f98276cfc9bcf318ae76f437a30ab91) · 24.12.2026 · 17 dosya · +1.110 / −170 satır

CSX dosyalarında tekrarlanan parametre, sinyal ve çıkış işlemleri ortak tabana taşındı. Stratejinin hazırlık durumunun denetlenmesi sağlandı.

SimpleStrategy ve SuperTrendStrategy aynı ortak kuralları kullanırken kendi gösterge hesaplarını ve karar koşullarını tanımlayabildi.

- StrategyBase yaşam döngüsü ve IsInitialized kontrolü eklendi.
- Ortak bar, periyot, tarih, saat ve pozisyon bilgileri merkezi hale getirildi.
- SimpleStrategy ve SuperTrendStrategy aynı sınıf düzenine getirildi.
- Strateji kimlik, sürüm ve sürüm tarihi bilgileri eklendi.
- SimpleStrategy alış ve satış yöntemleri 0–7 aralığına genişletildi.
- Kâr al ve zarar kes yöntemleri 0–6 aralığına genişletildi.
- Sabit işlem eşikleri yapılandırılabilir parametrelere dönüştürüldü.
- StrategyConfig için Default, Args ve Overrides desteği eklendi.
- İşlem filtrelerinde kalıtım ve özelleştirme desteği sağlandı.
- Parametre doğrulamaları ve gösterge seri kontrolleri geliştirildi.
- Mimari belgeler ve yapılandırma rehberleri güncellendi.

**İlgili dosyalar** · [`StrategyBase.Parameters.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/9b5d623c2f98276cfc9bcf318ae76f437a30ab91/codes/src/AlgoTrade.Core/Trading/Strategies/StrategyBase.Parameters.cs) · [`StrategyBase.Exits.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/9b5d623c2f98276cfc9bcf318ae76f437a30ab91/codes/src/AlgoTrade.Core/Trading/Strategies/StrategyBase.Exits.cs) · [`StrategyConfig.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/9b5d623c2f98276cfc9bcf318ae76f437a30ab91/codes/inputs/configs/appConfig/StrategyConfig.md)

[Günlük dizine dön](#gunler)

<a id="k28"></a>

### 28 · İşlem geçmişi ve fiyat grafiğine geçiş

[`22fd82e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/22fd82e66ec434776e7f0142a5c375dd3dce0615) · 24.12.2026 · 7 dosya · +668 / −92 satır

İşlem listesi ile bar verisi, seçilen işlemin giriş ve çıkış aralığı üzerinden ilişkilendirildi.

Filtrelenmiş satırlar CSV olarak alınabildi. Bir satıra çift tıklanınca ilgili OHLC aralığı, Performans New seçilince TXT kaydı açılabildi.

- GenelBakış2 sekmesi menünün sonuna taşındı.
- Grafik ve risk hesaplamaları arka plana alınarak açılış hızlandırıldı.
- Tablo başlıkları ve sayfalama kontrolleri düzenlendi.
- İşlem geçmişine tarih aralığı ve son N saat, gün, hafta, ay ve yıl filtreleri eklendi.
- İlk, son, en iyi ve en kötü N işlem filtreleri eklendi.
- Gelişmiş işlem filtreleri ve dinamik performans özetleri eklendi.
- Çıkış fiyatı, süre, değişim yüzdesi, MAE, MFE ve çıkış nedeni sütunları eklendi.
- Sütun görünürlüğü, genişlik ayarı ve sıralama özellikleri eklendi.
- Filtrelenmiş işlemlerin CSV olarak dışa aktarılması sağlandı.
- İşlem satırına çift tıklanarak ilgili OHLC grafiğinin açılması sağlandı.
- `SingleTraderPerformans.txt` verilerini gösteren Performans New sekmesi eklendi.
- Mimari belgeler güncellendi.

**İlgili dosyalar** · [`history.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/22fd82e66ec434776e7f0142a5c375dd3dce0615/codes/src/AlgoTrade.ReportViewer/Web/history.js) · [`Viewer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/22fd82e66ec434776e7f0142a5c375dd3dce0615/codes/src/AlgoTrade.ReportViewer/Viewer.cs) · [`ReturnCurves.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/22fd82e66ec434776e7f0142a5c375dd3dce0615/codes/src/AlgoTrade.ReportViewer/ReturnCurves.cs)

[Günlük dizine dön](#gunler)

<a id="k27"></a>

### 27 · Report Viewer genel bakışı

[`35fce4e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/35fce4e3e82748f18c73e7d93ac53978aa9f3cdb) · 24.12.2026 · 12 dosya · +847 / −31 satır

ReturnCurves ile hesaplanan eğriler, son işlemler ve özet değerler aynı ekranda toplandı. Önceki düzen GenelBakış2 olarak erişilebilir kaldı.

Özet ekrandan bir işleme geçilerek ayrıntıları görülebildi. Görünüm ve sayı biçimi tercihleri rapor verisini değiştirmeden uygulanabildi.

- Senkronize Net Return, Gross Return ve Equity grafikleri eklendi.
- Buy & Hold karşılaştırma çizgileri eklendi.
- Zoom, pan, crosshair ve grafik navigasyonu geliştirildi.
- Sermaye, getiri ve komisyon özet kartları düzenlendi.
- Performans, işlem dağılımı, bakiye ve risk panelleri eklendi.
- İşlem içi risk, günlük performans ve drawdown analizleri eklendi.
- Son işlemler paneli ve işlem detaylarına erişim eklendi.
- Görünüm ayarları ve sayı biçimlendirme seçenekleri eklendi.
- Arşivlenmiş STB verilerinin doğrudan görüntülenmesi sağlandı.
- Önceki Genel Bakış ekranı GenelBakış2 olarak korundu.
- Mimari belgeler ve oturum notları güncellendi.

> Oturum kaydında 2.040.966 bar ve 40.357 kapalı işlem içeren arşivle yedi sekme, filtreler ve 390, 1024, 1440 piksel genişlikler denetlendi. Geçici Viewer açıkken ayrı Debug derlemesi de sınandı.

**İlgili dosyalar** · [`ReturnCurves.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/35fce4e3e82748f18c73e7d93ac53978aa9f3cdb/codes/src/AlgoTrade.ReportViewer/ReturnCurves.cs) · [`viewer.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/35fce4e3e82748f18c73e7d93ac53978aa9f3cdb/codes/src/AlgoTrade.ReportViewer/Web/viewer.js) · [`SESSION.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/35fce4e3e82748f18c73e7d93ac53978aa9f3cdb/docs/SESSION.md)

[Günlük dizine dön](#gunler)

<a id="k26"></a>

### 26 · Bağımsız Web Report Viewer

[`a65f562`](https://github.com/aykut55/AlgoTradeWithGPT/commit/a65f562f447c3c3b5ddc16936727480bd7537d07) · 24.12.2026 · 20 dosya · +924 / −30 satır

Arşivleri listeleme ve analiz verisini sunma işi ayrı bir yerel web uygulamasına alındı. Uygulamanın geçici kopyadan başlatılması derleme sırasında DLL kilitlerini önledi.

`[9g]` üzerinden kayıtlı sonuçlar açılabildi. Yazımı devam eden raporların dosya listesine eklenmesi otomatikleştirildi.

- AlgoTrade.ReportViewer bağımsız C# web uygulaması oluşturuldu ve solution'a eklendi.
- STB arşivlerinin strateji yeniden çalıştırılmadan okunması sağlandı.
- Genel Bakış, İşlem Geçmişi, Performans, İstatistikler, Risk ve Getiri, Parametreler ve TXT/CSV ekranları oluşturuldu.
- Sermaye eğrisi ve maksimum düşüş grafikleri eklendi.
- İşlem geçmişine filtreleme, arama, sayfalama ve işlem detayları eklendi.
- Günlük, aylık ve yıllık performans tabloları oluşturuldu.
- All, Long, Short ve Gross, Net istatistiklerinin karşılaştırılması sağlandı.
- Büyük TXT ve CSV dosyalarının sayfalı okunması sağlandı.
- Rapor ekranlarında ilgili log dosyalarının isimleri gösterildi.
- Yazımı devam eden raporlar için otomatik liste yenileme mekanizması eklendi.
- Ana menüye `[9g]` SingleTrader Report Viewer seçeneği eklendi.
- Grafik üzerinden asenkron Report Viewer başlatma desteği eklendi.
- Grafikte seçili sembol ve periyoda ait STB kaydının otomatik açılması sağlandı.
- Report Viewer'ın geçici çalışma kopyasından başlatılmasıyla derleme sırasında oluşan DLL kilitlenme sorunu giderildi.
- Bar listelerinin oluşturulması sırasında yüzde, bar sayısı ve geçen süre bilgileri eklendi.
- Grafik açıkken ESC ile uygulamadan çıkış ve ENTER ile ana menüye dönüş desteği eklendi.
- Arka plan rapor işlemleri tamamlandığında kullanıcıya konsol yönlendirmesi eklendi.
- Mimari belgeler ve konfigürasyon açıklamaları güncellendi.

**İlgili dosyalar** · [`Viewer.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a65f562f447c3c3b5ddc16936727480bd7537d07/codes/src/AlgoTrade.ReportViewer/Viewer.cs) · [`viewer.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a65f562f447c3c3b5ddc16936727480bd7537d07/codes/src/AlgoTrade.ReportViewer/Web/viewer.js) · [`Program.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a65f562f447c3c3b5ddc16936727480bd7537d07/codes/src/AlgoTrade.ReportViewer/Program.cs)

[Günlük dizine dön](#gunler)

<a id="k25"></a>

### 25 · Grafikte rapor profili seçimi

[`6d90369`](https://github.com/aykut55/AlgoTradeWithGPT/commit/6d90369da6df920edcb1e01dae03e1ecbdedd8be) · 24.12.2026 · 18 dosya · +395 / −96 satır

Reports menüsünde istenen çıktı kapsamı grafik üzerinden seçilebilir hale geldi. Seçim sembol ve periyot bağlamında uygulandı.

Custom ile tek tek raporlar seçilebilirken Minimal, Standard ve Full hazır çıktı kümeleri sundu.

- Grafik araç çubuğuna Reports menüsü eklendi.
- Minimal, Standard, Full ve Custom rapor profilleri oluşturuldu.
- Rapor profillerinin `ReportConfig.json` üzerinden yönetilmesi sağlandı.
- Custom modunda üretilecek raporların ayrı ayrı seçilebilmesi sağlandı.
- Uygula ile seçili sembol ve periyodun raporlarının strateji yeniden çalıştırılmadan üretilmesi sağlandı.
- Rapor üretim durumu ve tamamlanan dosya sayısı grafik üzerinde gösterildi.
- Grafik koşumlarında varsayılan rapor profili Standard olarak ayarlandı.
- STB kayıt seçeneği grafik menüsünden kaldırılarak konfigürasyon üzerinden yönetildi.
- SingleTrader binary çıktıları `outputs/binaries/singleTrader` altına taşındı.
- Uygulama başlangıcında eski logların ve SingleTrader binary çıktılarının temizlenmesi sağlandı.
- Aynı oturumdaki menü geçişlerinde uygulama loglarının korunarak devam ettirilmesi sağlandı.
- Yeni menü işlemlerinde SingleTrader log ve binary klasörlerinin temizlenmesi sağlandı.
- `inputs/binaries` arşivleri ve diğer binary klasörleri korundu.
- Konfigürasyon ve mimari belgeleri güncellendi.

#### Doğrulama

- Release derlemesi ve çıktı temizleme testleri başarıyla tamamlandı.

**İlgili dosyalar** · [`ReportConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d90369da6df920edcb1e01dae03e1ecbdedd8be/codes/inputs/configs/appConfig/ReportConfig.json) · [`ChartConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d90369da6df920edcb1e01dae03e1ecbdedd8be/codes/inputs/configs/appConfig/ChartConfig.json) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/6d90369da6df920edcb1e01dae03e1ecbdedd8be/codes/src/AlgoTrade.LightweightCharts/Web/chart.js)

[Günlük dizine dön](#gunler)

<a id="k24"></a>

### 24 · STB v2, önbellek ve arşivden rapor

[`594bd2c`](https://github.com/aykut55/AlgoTradeWithGPT/commit/594bd2c54c1148e4afe30941808e7456e9f4fc39) · 24.12.2026 · 32 dosya · +791 / −171 satır

Koşumun üretildiği strateji kaynağı ve ayarlar STB içine alındı. ReportRun rapor girdilerini, RunCache tekrar kullanılabilir koşumun bulunmasını üstlendi.

`[9f]` ile kaydedilmiş koşumdan rapor oluşturulabildi. Grafik için eski STB kayıtlarının açılması da korundu.

- STB binary formatı sürüm 2'ye yükseltildi.
- Koşumda kullanılan JSON konfigürasyonlarının ve strateji kaynak kodunun arşivlenmesi sağlandı.
- Eski STB dosyalarıyla grafik uyumluluğu korundu.
- ReportRun ve RunCache sınıfları oluşturuldu.
- Binary üzerinden strateji yeniden çalıştırılmadan rapor üretme desteği eklendi.
- Menüye `[9f]` seçilen binary dosyasından rapor oluşturma seçeneği eklendi.
- Grafik ve rapor üretiminde ortak koşum verilerinin kullanılması sağlandı.
- SingleSymbolMultiPeriod ve MultiSymbolMultiPeriod yapılarına UseDefaultPeriod seçeneği eklendi.
- Tüm periyotların sırayla çalıştırılması ve ayrı binary dosyalarına kaydedilmesi sağlandı.
- Raporların arka planda kuyruk üzerinden oluşturulması sağlandı.
- Grafik üzerinden periyot seçiminde bellek, binary ve yeniden hesaplama önceliklendirmesi yapıldı.
- Veri, strateji ve işlem parametrelerine göre arşiv uyumluluk kontrolü eklendi.
- Grafik koşumları için SaveBinary ve WriteReports seçenekleri eklendi.
- Grafik üzerinden değiştirilen strateji parametrelerinin ayrı arşivlenmesi sağlandı.
- Konfigürasyon dosyalarına ait Markdown kullanım rehberleri oluşturuldu.
- Mimari belgeler ve TODO listesi güncellendi.
- Debug ve Release derlemeleri başarıyla tamamlandı.

#### Doğrulama

- Gerçek VİOP ve BIST verileriyle çoklu periyot ve rapor testleri gerçekleştirildi.

**İlgili dosyalar** · [`RunCache.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/594bd2c54c1148e4afe30941808e7456e9f4fc39/codes/src/AlgoTrade.Core/Trading/Traders/RunCache.cs) · [`ReportRun.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/594bd2c54c1148e4afe30941808e7456e9f4fc39/codes/src/AlgoTrade.Core/Trading/Traders/ReportRun.cs) · [`SingleTraderBinary.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/594bd2c54c1148e4afe30941808e7456e9f4fc39/codes/src/AlgoTrade.Core/Trading/Traders/SingleTraderBinary.cs)

[Günlük dizine dön](#gunler)

<a id="k23"></a>

### 23 · İlk STB kayıtları ve isteğe bağlı hesaplama

[`c129afe`](https://github.com/aykut55/AlgoTradeWithGPT/commit/c129afe4161215ada785105d78bcf4e1d94a9e69) · 24.12.2026 · 18 dosya · +809 / −31 satır

SingleTrader sonuçlarının diskte saklanmasıyla hesaplama ve sonradan grafik açma işlemleri ayrıldı.

`[9d]` ile son koşum, `[9e]` ile seçilen STB açılabildi. Farklı bir periyot istenince ilgili seri için hesaplama yapılabildi.

- SaveBinary ve LoadBinary metotları eklendi.
- SingleTrader koşum sonuçlarının STB formatında kaydedilmesi sağlandı.
- Sabit isimli ve tarih-saat bilgili arşivleme desteği eklendi.
- Binary dosyalarının `outputs/binaries` dizinine yazılması ve `inputs/binaries` dizinine kopyalanması sağlandı.
- Binary kayıt ve yükleme ayarları `ReportConfig.json` üzerinden yönetilebilir hale getirildi.
- `[9d]` Son koşumu ve `[9e]` seçilen binary dosyasını stratejiyi yeniden çalıştırmadan görüntüleme seçenekleri eklendi.
- Grafiğe Strategy Mode menüsü eklendi.
- Default Only, On Demand, Manual, Selected Periods ve All Periods çalışma modları geliştirildi.
- Çoklu periyotların sıralı çalıştırılması ve sonuçların önbelleğe alınması sağlandı.
- Periyot bazlı hesaplama durum göstergeleri eklendi.
- On Demand çalıştırma sırasında oluşan parametre tipi hatası giderildi.
- Strateji çalıştırma seçenekleri `ChartConfig.json` üzerinden yönetilebilir hale getirildi.
- OHLC panelinin sağ alt köşesine Last Update tarih ve saat bilgisi eklendi.
- Grafik kontrolleri ve panel yerleşimleri düzenlendi.
- Mimari belgeler güncellendi.

#### Doğrulama

- Gerçek VİOP verileriyle binary yükleme ve 5 dakikalık On Demand testleri başarıyla tamamlandı.

**İlgili dosyalar** · [`SingleTraderBinary.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c129afe4161215ada785105d78bcf4e1d94a9e69/codes/src/AlgoTrade.Core/Trading/Traders/SingleTraderBinary.cs) · [`TraderLists.Binary.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c129afe4161215ada785105d78bcf4e1d94a9e69/codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.Binary.cs) · [`ReportConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/c129afe4161215ada785105d78bcf4e1d94a9e69/codes/inputs/configs/appConfig/ReportConfig.json)

[Günlük dizine dön](#gunler)

<a id="k22"></a>

### 22 · Stratejiden bağımsız parametre ve çizim tanımları

[`1d91465`](https://github.com/aykut55/AlgoTradeWithGPT/commit/1d91465b64168d947c936f16b258b90dafefad47) · 24.12.2026 · 14 dosya · +302 / −93 satır

StrategyParameter ve StrategyPlot ile grafik arayüzünün kullanacağı alanlar stratejinin kendisinden alınmaya başladı.

SimpleStrategy ve SuperTrendStrategy farklı parametreler ve çizgiler döndürürken aynı grafik arayüzünü kullanabildi.

- IStrategy ve StrategyBase sınıflarına GetPlotSeries ve GetParameters metotları eklendi.
- StrategyPlot ve StrategyParameter tanımları oluşturuldu.
- Stratejilerin kendi göstergelerini, özel sinyallerini ve grafik panellerini tanımlayabilmesi sağlandı.
- Aynı panel altında birden fazla gösterge çizimi desteklendi.
- Paneller menüsünün aktif stratejiye göre dinamik oluşturulması sağlandı.
- Strateji parametre menüsü dinamik hale getirildi.
- Parametre isimleri, veri tipleri, başlangıç değerleri, seçenekleri ve sınırlarının stratejiden alınması sağlandı.
- Parametre doğrulama ve geçersiz değer kontrolleri geliştirildi.
- Grafikten yeniden çalıştırma mekanizmasındaki SimpleStrategy bağımlılığı kaldırıldı.
- İlk koşum sonuçları ve konfigürasyon dosyaları korunarak bağımsız yeniden çalıştırma sağlandı.
- SimpleStrategy yeni parametre mimarisine uyarlandı.
- SuperTrendStrategy oluşturuldu ve `StrategyConfig.json` içerisine eklendi.
- SuperTrend ve Direction değerlerinin ayrı grafik panellerinde gösterilmesi sağlandı.
- TraderLists ve ChartFrame dinamik grafik serilerini destekleyecek şekilde genişletildi.
- Reset ve Init sırasında dinamik seri ve parametre bilgilerinin temizlenmesi sağlandı.
- Panel boyutlandırma ve görünüm geri yükleme davranışları iyileştirildi.
- Mimari dokümanlar güncellendi.

#### Doğrulama

- Release derlemesi ve gerçek VİOP verisiyle 10.000 barlık strateji ve grafik testleri başarıyla tamamlandı.

**İlgili dosyalar** · [`IStrategy.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1d91465b64168d947c936f16b258b90dafefad47/codes/src/AlgoTrade.Core/Trading/Strategies/IStrategy.cs) · [`SuperTrendStrategy.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1d91465b64168d947c936f16b258b90dafefad47/codes/inputs/scripts/strategies/SuperTrendStrategy.csx) · [`LightweightChartsPlotter.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1d91465b64168d947c936f16b258b90dafefad47/codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs)

[Günlük dizine dön](#gunler)

<a id="k21"></a>

### 21 · Grafik aralığı, panel yerleşimi ve gezinme

[`2de997e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/2de997efa00f322359f5f0b915123e573861be64) · 24.12.2026 · 13 dosya · +615 / −122 satır

Görünecek bar sayısı, kaydırma adımı ve panel düzeni grafik ayarlarından yönetilebilir hale geldi.

Last N Data ile son bölüm incelenirken Full Data ile tüm seriye dönülebilir. FirstSignalBarIndex stratejinin hangi bardan itibaren karar üreteceğini belirler.

- Grafik üzerinden SimpleStrategy parametrelerinin değiştirilmesi ve yeniden çalıştırılması geliştirildi.
- FirstSignalBarIndex parametresinin grafik üzerinden yönetilmesi sağlandı.
- OHLC panelindeki bağımsız EMA göstergeleri kaldırıldı.
- View / Range menüsü ve farklı ekrana sığdırma seçenekleri eklendi.
- Full Data, First N Data, Last N Data ve Range seçimleri eklendi.
- Pan Step kontrolü ve kullanıcı tanımlı kaydırma adımları eklendi.
- Görünür bar aralığı, toplam bar sayısı ve kaydırma yüzdesi göstergeleri eklendi.
- Panel yükseklikleri ve görünürlük ayarları `ChartConfig.json` üzerinden yönetilebilir hale getirildi.
- PanelLayout için Default ve Overrides yapısı oluşturuldu.
- Dikey kaydırma ve ekrana sığdırma desteği eklendi.
- Paneller menüsü ile hazır ve özel panel kombinasyonlarının seçilmesi sağlandı.
- Panel seçimlerinin grafiğe anında yansıtılması sağlandı.
- Sayısal girişler için doğrulama kontrolleri eklendi.
- Grafik konfigürasyonu, log kayıtları ve mimari belgeler güncellendi.

#### Doğrulama

- Release derlemesi ve grafik testleri başarıyla tamamlandı.

**İlgili dosyalar** · [`ChartConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2de997efa00f322359f5f0b915123e573861be64/codes/inputs/configs/appConfig/ChartConfig.json) · [`Chart.html`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2de997efa00f322359f5f0b915123e573861be64/codes/src/AlgoTrade.LightweightCharts/Web/Chart.html) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2de997efa00f322359f5f0b915123e573861be64/codes/src/AlgoTrade.LightweightCharts/Web/chart.js)

[Günlük dizine dön](#gunler)

<a id="k20"></a>

### 20 · FX üzerinden işlem gören kripto sembolleri

[`985f903`](https://github.com/aykut55/AlgoTradeWithGPT/commit/985f9038422a54f573045c135379d092048261e7) · 24.12.2026 · 1 dosya · +3 / −1 satır

`MarketConfig.json` içindeki FxCrypto grubuna BTCUSD ve ETHUSD sembol eşlemesi eklendi. Bu commitin dosya farkı yalnızca bu yapılandırmadan oluştu.

FX kaynağından gelen iki sembolün sözleşme çarpanı ve lot hesabı artık ilgili piyasa profili üzerinden seçilebildi.

- BTCUSD ve ETHUSD sembolleri FxCrypto grubuna eklendi.
- FX ve Crypto piyasalarının sembol eşleştirmeleri ayrıştırıldı.

#### Doğrulama

- FX tarafında 0,01 lot ve 1 sözleşme çarpanı doğrulandı.
- BTCUSD ve ETHUSD kâr/zarar hesaplamaları gerçek FX işlem örnekleriyle doğrulandı.
- Otomatik piyasa seçim testleri başarıyla tamamlandı.
- Release derlemesi hatasız tamamlandı.

**İlgili dosyalar** · [`MarketConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/985f9038422a54f573045c135379d092048261e7/codes/inputs/configs/appConfig/MarketConfig.json)

[Günlük dizine dön](#gunler)

<a id="k19"></a>

### 19 · Grafikten yeniden koşum ve metal sözleşmeleri

[`8877d61`](https://github.com/aykut55/AlgoTradeWithGPT/commit/8877d610e918c5dae4750502ff783ecbf927679c) · 24.12.2026 · 13 dosya · +267 / −53 satır

Grafikte parametre değişikliği sonrası mevcut barlar kullanılarak strateji tekrar çalıştırılabildi. GLD ve SLV için piyasa eşlemesi ayrıca güncellendi.

Hızlı ve yavaş ortalama süreleri değiştirildiğinde geçerlilik denetiminden sonra sinyaller ve performans aynı grafik üzerinde yenilenebildi.

- Strateji göstergeleri paneline Çalıştır düğmesi eklendi.
- Hızlı ve yavaş hareketli ortalamalar için bağımsız MA türü ve periyot seçimi sağlandı.
- Grafik üzerinden parametre değişikliği ve yeniden backtest çalıştırma desteği eklendi.
- Parametre kombinasyonlarının koşum öncesinde doğrulanması sağlandı.
- Mevcut bar verileri kullanılarak CSV tekrar okunmadan stratejinin çalıştırılması sağlandı.
- Sinyaller, performans değerleri, istatistikler ve grafik panellerinin güncellenmesi sağlandı.
- Grafik yakınlaştırma ve panel düzeninin korunması sağlandı.
- Önizleme ve gerçekleşen koşum sonuçları birbirinden ayrıştırıldı.
- `MarketConfig.json` içerisindeki metal sembol grupları düzenlendi.
- XAUUSD, GLD, XAGUSD ve SLV sembolleri metal piyasalarına eklendi.
- Piyasa çakışmalarını önlemek amacıyla AutoSelect desteği eklendi.
- FxMetal grubunda altın çarpanı 100, gümüş çarpanı 5000 olarak ayarlandı.
- Mimari belgeler, TODO listesi ve oturum notları güncellendi.

#### Doğrulama

- GLD ve SLV için 0,01 lot üzerinden kâr/zarar hesaplamaları doğrulandı.
- Gerçek piyasa verileriyle backtest ve piyasa seçim testleri gerçekleştirildi.
- Release derlemesi hatasız tamamlandı.

> Oturum notlarında grafik üzerindeki denemenin açık grafiğe uygulandığı, raporlar ile JSON dosyalarının otomatik olarak değiştirilmediği belirtildi.

**İlgili dosyalar** · [`MarketConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/8877d610e918c5dae4750502ff783ecbf927679c/codes/inputs/configs/appConfig/MarketConfig.json) · [`LightweightChartsPlotter.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/8877d610e918c5dae4750502ff783ecbf927679c/codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/8877d610e918c5dae4750502ff783ecbf927679c/codes/src/AlgoTrade.LightweightCharts/Web/chart.js) · [`SESSION.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/8877d610e918c5dae4750502ff783ecbf927679c/docs/SESSION.md)

[Günlük dizine dön](#gunler)

<a id="d20261223"></a>

## 23.12.2026 · İstatistik, profil yönetimi, rapor ve sinyaller

- [18 · Sinyal izinleri ve profil kalıtımı](#k18)
- [17 · Çıkış ve filtre yönetiminin ayrılması](#k17)
- [16 · Ortak IndicatorManager ve rapor ayarları](#k16)
- [15 · SingleTrader raporları ve arka planda yazım](#k15)
- [14 · Doğrudan CSV seçimi ve EURUSD gözlemleri](#k14)
- [13 · Pozisyon büyüklüğü ve profil çözümleme](#k13)
- [12 · Piyasa ve işlem profillerinin ayrılması](#k12)
- [11 · İki geliştirme dalının birleştirilmesi](#k11)
- [10 · İstatistikler ve risk metrikleri için paralel dal](#k10)
- [09 · Performans, otomatik çıkışlar ve işlem filtreleri](#k09)

<a id="k18"></a>

### 18 · Sinyal izinleri ve profil kalıtımı

[`2f26014`](https://github.com/aykut55/AlgoTradeWithGPT/commit/2f2601466e3df875b811b22d919d83611ec8a443) · 23.12.2026 · 22 dosya · +1.002 / −204 satır

AL ve SAT izinleri ile strateji parametreleri yapılandırmaya bağlandı. Ortak işlem profillerinden türetilmiş farklı davranışların seçimi kolaylaştırıldı.

BaseId ile temel ayarlar alınarak yalnızca değişen alanlar belirtilebildi. Grafik önizlemesinde gösterge değerleri değiştirilirken kayıtlı koşum sonucu korunabildi.

- SimpleStrategy sinyal üretim akışı yeniden düzenlendi.
- Buy, Sell, TakeProfit, StopLoss, Flat ve Skip sinyalleri ayrıştırıldı.
- Sinyal önceliklendirme ve işlem filtreleme mekanizmaları geliştirildi.
- Sinyal ve filtre izinleri merkezi yapılandırmaya taşındı.
- ModeIndex ve Enabled parametreleri düzenlendi.
- Sembol bazlı Default ve Overrides desteği geliştirildi.
- BaseId üzerinden profil kalıtımı sağlandı.
- Beş farklı işlem parametresi profili tanımlandı.
- Strateji içerisinden hızlı prototipleme desteği eklendi.
- IsValidParameterCombination ile parametre doğrulaması eklendi.
- GetPlotIndicators ile strateji göstergelerinin dışarı aktarılması sağlandı.
- EMA, SMA ve WMA seçimi parametrik hale getirildi.
- Grafik sonuna dinamik strateji göstergeleri paneli eklendi.
- Gösterge türü, periyot, renk ve çizgi kalınlığı ayarları eklendi.
- Stratejinin özgün gösterge değerlerine dönüş desteği sağlandı.
- Strateji göstergeleri TradingView tarzında bağımsız satırlar halinde düzenlendi.
- Her göstergeye özel görünürlük ve ayar kontrolleri eklendi.
- Dinamik strateji adıyla gösterge paneli başlığı oluşturuldu.
- Grafik önizleme hesaplamaları backtest sonuçlarından bağımsız hale getirildi.
- Mimari belgeler ve yapılandırma açıklamaları güncellendi.

#### Doğrulama

- Release derlemesi ve gerçek veriyle grafik kontrolleri tamamlandı.

**İlgili dosyalar** · [`TradeParamsConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f2601466e3df875b811b22d919d83611ec8a443/codes/inputs/configs/appConfig/TradeParamsConfig.json) · [`SimpleStrategy.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f2601466e3df875b811b22d919d83611ec8a443/codes/inputs/scripts/strategies/SimpleStrategy.csx) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f2601466e3df875b811b22d919d83611ec8a443/codes/src/AlgoTrade.LightweightCharts/Web/chart.js)

[Günlük dizine dön](#gunler)

<a id="k17"></a>

### 17 · Çıkış ve filtre yönetiminin ayrılması

[`63a59d2`](https://github.com/aykut55/AlgoTradeWithGPT/commit/63a59d2cb2e2e414bd6798236c1aec1aaa3fdb84) · 23.12.2026 · 8 dosya · +135 / −54 satır

Çıkış kurallarının ve işlem filtrelerinin hangi katmanda uygulanacağı birbirinden bağımsız iki karara ayrıldı.

ExitManagementMode ile çıkışları, FilterManagementMode ile giriş filtrelerini merkezi motor veya strateji yönetimine vermek mümkün oldu.

- ExitManagementMode ve FilterManagementMode ayarları eklendi.
- Central ve Strategy çalışma modları oluşturuldu.
- Her iki yönetim modunun varsayılanı Strategy olarak belirlendi.
- StrategyBase üzerinden Trader, Indicators, Position, CurrentBar, TradeParams, TakeProfitStopLoss ve TradeFilter erişimi sağlandı.
- Al, Sat, FlatOl, PasGec, KarAl ve ZararKes yardımcı metotları eklendi.
- TakeProfitStopLoss.Evaluate metodu stratejilerin kullanımına açıldı.
- SimpleStrategy içerisinde çıkış ve filtre yönetimi örneklendirildi.
- Aynı çıkış kurallarının mükerrer değerlendirilmesi önlendi.
- HighLow tetikleme fiyatı ve çıkış bilgilerinin korunması sağlandı.
- UseSignalExample parametresi kaldırıldı.
- Konfigürasyon kayıtları ve mimari belgeler güncellendi.

#### Doğrulama

- Release derlemesi ve gerçek VİOP verisiyle sekiz çalışma senaryosu başarıyla doğrulandı.

**İlgili dosyalar** · [`IStrategy.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/63a59d2cb2e2e414bd6798236c1aec1aaa3fdb84/codes/src/AlgoTrade.Core/Trading/Strategies/IStrategy.cs) · [`SingleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/63a59d2cb2e2e414bd6798236c1aec1aaa3fdb84/codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) · [`SimpleStrategy.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/63a59d2cb2e2e414bd6798236c1aec1aaa3fdb84/codes/inputs/scripts/strategies/SimpleStrategy.csx)

[Günlük dizine dön](#gunler)

<a id="k16"></a>

### 16 · Ortak IndicatorManager ve rapor ayarları

[`56d0254`](https://github.com/aykut55/AlgoTradeWithGPT/commit/56d02547f75d150653845344538c4e5e22ab1b61) · 23.12.2026 · 29 dosya · +850 / −396 satır

Gösterge hesaplarının aynı veriyi kullanan hesaplar arasında tekrar kullanılabilmesi için yönetim AlgoTrader düzeyinde toplandı.

Aynı serideki birden fazla strateji SetIndicators üzerinden ortak gösterge yöneticisine bağlanabildi. Bu sürümdeki log temizliği [`07577ff`](https://github.com/aykut55/AlgoTradeWithGPT/commit/07577ff391543e5fba84a8c38961ef8a9f1efb2c) ile yeniden düzenlendi.

- IndicatorManager yönetimi AlgoTrader içerisine taşındı.
- Sembol ve periyot bazlı ortak indikatör yönetimi sağlandı.
- OHLC fiyat dizilerinin stratejiler arasında paylaşılması sağlandı.
- EMA hesaplamalarında ortak önbellek kullanımı ve eşzamanlı erişim desteği eklendi.
- İndikatör, strateji ve SingleTrader oluşturma sırası yeniden düzenlendi.
- SetIndicators metodu ve farklı sembol/periyot indikatörlerine erişim desteği eklendi.
- SimpleStrategy merkezi indikatör altyapısına uyarlandı.
- `ReportConfig.json` oluşturularak `AppConfig.json` ile ilişkilendirildi.
- 21 rapor dosyasının isimleri ve etkinlik durumları konfigürasyon üzerinden yönetilebilir hale getirildi.
- CSV ve TXT raporlarının bağımsız etkinleştirilmesi sağlandı.
- Rapor indeksinin yalnızca etkin dosyaları içermesi sağlandı.
- Her koşum öncesinde logs dizininin tamamen temizlenmesi sağlandı.
- Konsol çıktıları sadeleştirildi, bölüm başlıkları ve girintiler düzenlendi.
- Teknik loglar konsol çıktısından ayrıştırıldı.
- Bar bazlı StopLoss ve TakeProfit logları kapatıldı.
- Strateji çalışma ve hesaplama aşamalarına başlangıç ve tamamlanma mesajları eklendi.
- Rapor dosyalarının yazım başlangıç ve tamamlanma mesajları düzenlendi.
- Mimari belgeler ve kod takip işaretleri güncellendi.

#### Doğrulama

- Gerçek verilerle 10 stratejinin ortak indikatör kullanımı doğrulandı.
- Rapor konfigürasyonu ve log temizleme senaryoları test edildi.
- Release derlemesi hatasız ve uyarısız tamamlandı.

**İlgili dosyalar** · [`IndicatorManager.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/56d02547f75d150653845344538c4e5e22ab1b61/codes/src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.cs) · [`ReportConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/56d02547f75d150653845344538c4e5e22ab1b61/codes/inputs/configs/appConfig/ReportConfig.json) · [`SingleTraderReport.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/56d02547f75d150653845344538c4e5e22ab1b61/codes/src/AlgoTrade.Core/Trading/Reports/SingleTraderReport.cs)

[Günlük dizine dön](#gunler)

<a id="k15"></a>

### 15 · SingleTrader raporları ve arka planda yazım

[`0a1ca50`](https://github.com/aykut55/AlgoTradeWithGPT/commit/0a1ca5045df0cc547ed754344533166f701cebfb) · 23.12.2026 · 17 dosya · +3.378 / −36 satır

SingleTraderReport içinde istatistik, tablo ve biçimlendirme sorumlulukları ayrıldı. Grafik açılışı ile rapor yazımının tamamlanması ayrı aşamalar haline geldi.

Grafik görünürken dosyaların yazımı sürebilir. İlgili sembol ve periyot için raporun tamamlanması logdan izlenebilir.

- Referans projedeki SingleTrader raporları ana projeye uyarlandı.
- SingleTraderReport sınıfı ve SaveLogs metodu oluşturuldu.
- Toplam 21 rapor dosyasının oluşturulması sağlandı.
- SingleTraderStatistics içerisine 521 istatistik ve metrik alanı eklendi.
- All, Long ve Short bazında brüt/net performans metrikleri raporlandı.
- SingleTraderLists içerisinde 110 listenin tamamı 139 sütunla dışa aktarıldı.
- Minimal, Formatted ve Grid raporları oluşturuldu.
- CSV ve TXT çıktıları desteklendi.
- SingleTraderTradeHistory ile kapanan pozisyonların detayları raporlandı.
- Pozisyon bazında maksimum/minimum fiyat, bar sayısı, MAE, MFE, komisyon ve brüt/net kâr zarar bilgileri eklendi.
- Puan bazlı brüt/net bakiye ve getiri yüzdesi hesaplamaları tamamlandı.
- TrailingStopList ve TrailingStopLevelList arasındaki tutarlılık sağlandı.
- TXT raporlarında dinamik başlık ve ayraç genişliği desteği eklendi.
- NPZ grafik paketi, görünüm JSON ve rapor indeks dosyaları oluşturuldu.
- Log klasörleri sembol ve periyot bazında ayrıştırıldı.
- SingleTrader çalışma ve sonlandırma sırası yeniden düzenlendi.
- Grafik açıldıktan sonra raporların arka planda yazılması sağlandı.
- Dosya yazım başlangıç, tamamlanma ve hata kayıtları eklendi.
- TraderValidator kontrolleri genişletildi.
- Mimari belgeler ve çalışma akışı güncellendi.

#### Doğrulama

- Release derlemesi hatasız ve uyarısız tamamlandı.

**İlgili dosyalar** · [`SingleTraderReport.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0a1ca5045df0cc547ed754344533166f701cebfb/codes/src/AlgoTrade.Core/Trading/Reports/SingleTraderReport.cs) · [`SingleTraderReport.Tables.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0a1ca5045df0cc547ed754344533166f701cebfb/codes/src/AlgoTrade.Core/Trading/Reports/SingleTraderReport.Tables.cs) · [`SingleTraderReport.Stats.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/0a1ca5045df0cc547ed754344533166f701cebfb/codes/src/AlgoTrade.Core/Trading/Reports/SingleTraderReport.Stats.cs)

[Günlük dizine dön](#gunler)

<a id="k14"></a>

### 14 · Doğrudan CSV seçimi ve EURUSD gözlemleri

[`4caae4f`](https://github.com/aykut55/AlgoTradeWithGPT/commit/4caae4fcef2a19cb9f190c88dbc89088a9301b2c) · 23.12.2026 · 2 dosya · +68 / −2 satır

Etkin ReadMode, SingleSymbolSinglePeriod değerinden SingleData değerine çevrildi. VİOP, hisse, FX ve kripto örneklerinin dosya yolları aynı ayarda tutuldu.

StockDataFile etkin yolu gösterir. Numaralı alternatifler örnek olarak eklendi. EURUSD fiyat hassasiyeti ve ileri geliştirme başlıkları TODO kaydına işlendi.

- ReadMode değeri SingleData olarak değiştirildi.
- VİOP, BIST Hisse, FX ve Crypto için alternatif CSV dosya yolları eklendi.
- SingleTrader, MultipleTrader, optimizasyon ve yapay zekâ geliştirme adımları `TODO.md` dosyasına eklendi.
- Geliştirme öncelikleri ve kalan işler güncellendi.

#### Doğrulama

- EURUSD test sonuçları ve fiyat hassasiyeti problemi belgelendi.

> Bu kayıttaki fiyat hassasiyeti gözlemi açık iş olarak belgelendi. Dosya değişiklikleri AppConfig.json ve TODO.md ile sınırlı kaldı.

**İlgili dosyalar** · [`AppConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/4caae4fcef2a19cb9f190c88dbc89088a9301b2c/codes/inputs/configs/appConfig/AppConfig.json) · [`TODO.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/4caae4fcef2a19cb9f190c88dbc89088a9301b2c/docs/design/TODO.md)

[Günlük dizine dön](#gunler)

<a id="k13"></a>

### 13 · Pozisyon büyüklüğü ve profil çözümleme

[`616f65e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/616f65e915285368a2921f923e2385a5263732c0) · 23.12.2026 · 21 dosya · +1.215 / −244 satır

Miktar hesabında sabit değer, başlangıç sermayesi yüzdesi ve güncel özkaynak yüzdesi ayrıldı. Yeni çalışma varsayılanı NextBarOpen oldu.

Aynı stratejide EquityPercent seçildiğinde sonraki pozisyonun bütçesi güncel özkaynağa göre değişebilir. Bütçe yetersizse giriş kontrolü devreye girer.

- Eksik yapılandırma dosyaları ve profil yükleyicileri eklendi.
- Eski miktar ve komisyon profil tabloları kaldırıldı.
- NextBarOpen varsayılan işlem modu olarak ayarlandı.
- Sinyal ve gerçekleşme barı doğrulamaları genişletildi.
- Fixed, InitialCapitalPercent ve EquityPercent pozisyon büyüklüğü yöntemleri eklendi.
- Yetersiz işlem bütçesi kontrolü eklendi.
- FX ve Crypto için para birimi, lot adımı ve oransal komisyon desteği sağlandı.
- CSV okuma performansı ve bellek kullanımı iyileştirildi.
- TraderValidator ve mimari belgeler güncellendi.

#### Doğrulama

- Gerçek piyasa verileriyle 15 test senaryosu doğrulandı.

**İlgili dosyalar** · [`AppConfigLoader.Profiles.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/616f65e915285368a2921f923e2385a5263732c0/codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.Profiles.cs) · [`MarketConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/616f65e915285368a2921f923e2385a5263732c0/codes/inputs/configs/appConfig/MarketConfig.json) · [`TradeParamsConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/616f65e915285368a2921f923e2385a5263732c0/codes/inputs/configs/appConfig/TradeParamsConfig.json) · [`ConfigLog.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/616f65e915285368a2921f923e2385a5263732c0/codes/AlgoTrade.Console/ConfigLog.cs)

[Günlük dizine dön](#gunler)

<a id="k12"></a>

### 12 · Piyasa ve işlem profillerinin ayrılması

[`09be3f0`](https://github.com/aykut55/AlgoTradeWithGPT/commit/09be3f01787b46b94f517974029489bf4e436add) · 23.12.2026 · 27 dosya · +436 / −286 satır

Ana ayar dosyasından piyasa, strateji, işlem ve grafik profillerine bağlantı kuruldu. Böylece genel ayarların ve sembol bazlı istisnaların farklı düzeylerde yönetilmesi sağlandı.

Birden fazla seri okunduğunda DefaultSymbol ve DefaultPeriod ile ilk çalıştırılacak serinin seçimi belirlenebildi.

- `AppConfig.json` sadeleştirilerek yapılandırmalar ayrıştırıldı.
- MarketConfig, TradeParamsConfig, StrategyConfig ve ChartConfig için ana yapılandırmada profil bağlantıları tanımlandı. Ayrı JSON dosyaları ve profil yükleyicileri [`616f65e`](https://github.com/aykut55/AlgoTradeWithGPT/commit/616f65e915285368a2921f923e2385a5263732c0) kaydında Git’e eklendi.
- File, Id ve Args üzerinden yapılandırma seçimi sağlandı.
- 6 ana piyasa grubu ve 22 piyasa türü tanımlandı.
- Piyasa bazlı Default ve sembol bazlı Overrides mekanizması geliştirildi.
- Sembol üzerinden otomatik piyasa tespiti sağlandı.
- Kontrat, hisse adedi ve kesirli lot desteği genişletildi.
- Piyasa bazlı çarpan ve birim komisyon hesaplamaları düzenlendi.
- Strateji parametrelerinin JSON üzerinden yönetilmesi sağlandı.
- Beş farklı veri okuma modu desteklendi.
- Çoklu veri okumalarında DefaultSymbol ve DefaultPeriod seçimi eklendi.
- Tek periyotlu okumalarda Period alanı standartlaştırıldı.
- SingleTrader ve grafik başlangıç serisi seçimi eşleştirildi.
- Konfigürasyon ve çözümlenen parametrelerin konsol çıktıları düzenlendi.
- Performans amacıyla detaylı pozisyon değişimi logları kapatıldı.
- İşlem geçmişi, TraderLists ve doğrulama kontrolleri güncellendi.
- Mimari belgeler güncellendi.

#### Doğrulama

- Release derlemesi ve gerçek CSV verileriyle beş okuma modu doğrulandı.
- Grafik başlangıç seçimi ve analiz çıktıları test edildi.

**İlgili dosyalar** · [`AppConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/09be3f01787b46b94f517974029489bf4e436add/codes/inputs/configs/appConfig/AppConfig.json) · [`AppConfigLoader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/09be3f01787b46b94f517974029489bf4e436add/codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs) · [`TradeParams.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/09be3f01787b46b94f517974029489bf4e436add/codes/src/AlgoTrade.Core/Trading/Traders/TradeParams.cs)

[Günlük dizine dön](#gunler)

<a id="k11"></a>

### 11 · İki geliştirme dalının birleştirilmesi

[`96db599`](https://github.com/aykut55/AlgoTradeWithGPT/commit/96db599813906a07379a204115b4d4679b7f9f8c) · 23.12.2026 · 0 dosya · +0 / −0 satır

[`e643879`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e643879675d388de42dbf2ffd042eb97fc8e26e1) ve [`bdd68ac`](https://github.com/aykut55/AlgoTradeWithGPT/commit/bdd68ac571c8a351754dba995c287f27859d7e1c) ortak geçmişte birleştirildi. Birleştirme sonucunun Git ağacı ilk ebeveyn [`e643879`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e643879675d388de42dbf2ffd042eb97fc8e26e1) ile birebir aynıydı.

İkinci ebeveyne göre görülen çıkış, filtre ve ayar farkları ilk dalda zaten vardı. Bu nedenle birleştirme için ayrıca yeni bir özellik veya test sonucu sayılmadı.

> Birinci ebeveyn [`e643879`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e643879675d388de42dbf2ffd042eb97fc8e26e1), ikinci ebeveyn [`bdd68ac`](https://github.com/aykut55/AlgoTradeWithGPT/commit/bdd68ac571c8a351754dba995c287f27859d7e1c). İki dalın ortak başlangıcı [`ab5d52d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/ab5d52d237f25f1df1521b9dfb7830f7ad081599). [İkinci ebeveyne göre farkı aç](https://github.com/aykut55/AlgoTradeWithGPT/compare/bdd68ac571c8a351754dba995c287f27859d7e1c..96db599813906a07379a204115b4d4679b7f9f8c).

[Günlük dizine dön](#gunler)

<a id="k10"></a>

### 10 · İstatistikler ve risk metrikleri için paralel dal

[`bdd68ac`](https://github.com/aykut55/AlgoTradeWithGPT/commit/bdd68ac571c8a351754dba995c287f27859d7e1c) · 23.12.2026 · 7 dosya · +396 / −8 satır

Bu commit de [`ab5d52d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/ab5d52d237f25f1df1521b9dfb7830f7ad081599) üzerinden geliştirildi. Statistics, Performances ve Metrics sınıfları ikinci dalın daha dar kapsamlı değişikliğinde yer aldı.

Önce işlem özetleri, sonra dönem performansları ve risk metrikleri hesaplandı. İki dalın değişiklikleri [`96db599`](https://github.com/aykut55/AlgoTradeWithGPT/commit/96db599813906a07379a204115b4d4679b7f9f8c) kaydında birleşti.

- Statistics, Performances ve Metrics sınıfları oluşturuldu.
- Strateji sonrasında CalculateStatistics, CalculatePerformances ve CalculateMetrics metotlarının çalıştırılması sağlandı.
- All, Long ve Short işlemleri için bağımsız brüt ve net istatistikler oluşturuldu.
- Komisyon öncesi ve sonrası kazanç, kayıp, kazanma oranı ve kâr faktörü hesapları ayrıştırıldı.
- İşlem bazlı performans kayıtları ve dönemsel getiri hesaplamaları eklendi.
- Toplam 32 performans ve risk metriği eklendi.
- CAGR, Sharpe, Sortino, Calmar, Recovery Factor, Ulcer Index ve SQN hesaplamaları gerçekleştirildi.
- Maksimum düşüş, toparlanma süresi, işlem süreleri ve piyasada kalma oranı hesaplandı.
- Reset ve Init sırasında analiz sonuçlarının temizlenmesi sağlandı.
- Koşum sonu logları genişletildi.
- Mimari belgeler ve kod takip işaretleri güncellendi.

#### Doğrulama

- Sentetik verilerle 95 kontrol başarıyla tamamlandı.

**İlgili dosyalar** · [`Statistics.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bdd68ac571c8a351754dba995c287f27859d7e1c/codes/src/AlgoTrade.Core/Trading/Traders/Statistics.cs) · [`Performances.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bdd68ac571c8a351754dba995c287f27859d7e1c/codes/src/AlgoTrade.Core/Trading/Traders/Performances.cs) · [`Metrics.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bdd68ac571c8a351754dba995c287f27859d7e1c/codes/src/AlgoTrade.Core/Trading/Traders/Metrics.cs) · [`SingleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/bdd68ac571c8a351754dba995c287f27859d7e1c/codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs)

[Günlük dizine dön](#gunler)

<a id="k09"></a>

### 09 · Performans, otomatik çıkışlar ve işlem filtreleri

[`e643879`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e643879675d388de42dbf2ffd042eb97fc8e26e1) · 23.12.2026 · 21 dosya · +1.207 / −82 satır

Birleşmenin ilk ebeveyninde istatistik hesaplarına ek olarak kâr alma, zarar durdurma ve giriş filtreleri işlem akışına bağlandı.

Bir giriş kararı ile açık pozisyonun otomatik kapanmasına yol açan koşullar ayrı değerlendirilebildi. Bu dalda kaydedilen 448 kontrolün kapsamı diğer daldaki 95 kontrolden farklıdır.

- Statistics, Performances ve Metrics sınıfları oluşturuldu.
- Strateji sonrasında otomatik istatistik ve performans hesaplamaları sağlandı.
- All, Long ve Short işlemleri için brüt ve net hesaplamalar ayrıştırıldı.
- Toplam 32 performans ve risk metriği eklendi.
- İşlem bazlı performans kayıtları ve dönemsel getiriler oluşturuldu.
- TakeProfitStopLoss sınıfı oluşturuldu.
- StopLoss, TakeProfit, TrailingStop ve SteppedExit mekanizmaları geliştirildi.
- Puan, parasal tutar, yüzde ve mutlak fiyat bazlı çıkış kuralları eklendi.
- Brüt ve net kâr/zarar üzerinden otomatik çıkış desteği sağlandı.
- Close ve HighLow tetikleme yöntemleri eklendi.
- StrategyBase sınıfı oluşturularak strateji ile SingleTrader arasında çift yönlü bağlantı kuruldu.
- Stratejilerin kendi trader verilerine erişebilmesi sağlandı.
- TradeFilter sınıfı oluşturuldu.
- Gün, saat, işlem yönü ve seans sonu filtreleri geliştirildi.
- Merkezi ve strateji içerisinden bağımsız işlem filtreleme desteği sağlandı.
- Ham strateji sinyali, nihai komut ve gerçekleşen işlem ayrıştırıldı.
- Engellenen işlemlerin nedenlerinin takip edilmesi sağlandı.
- TradeHistory, TraderLists ve TraderValidator kapsamı genişletildi.
- `AppConfig.json` yapılandırması yeni özelliklerle genişletildi.
- Reset ve Init sırasında koşum durumlarının temizlenmesi sağlandı.
- Log kayıtları, mimari belgeler ve kod takip işaretleri güncellendi.

#### Doğrulama

- Release derlemesi ve 448 sentetik kontrol başarıyla tamamlandı.

**İlgili dosyalar** · [`SingleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e643879675d388de42dbf2ffd042eb97fc8e26e1/codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) · [`TakeProfitStopLoss.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e643879675d388de42dbf2ffd042eb97fc8e26e1/codes/src/AlgoTrade.Core/Trading/Traders/TakeProfitStopLoss.cs) · [`TradeFilter.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e643879675d388de42dbf2ffd042eb97fc8e26e1/codes/src/AlgoTrade.Core/Trading/Traders/TradeFilter.cs) · [`Statistics.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e643879675d388de42dbf2ffd042eb97fc8e26e1/codes/src/AlgoTrade.Core/Trading/Traders/Statistics.cs) · [`Metrics.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e643879675d388de42dbf2ffd042eb97fc8e26e1/codes/src/AlgoTrade.Core/Trading/Traders/Metrics.cs)

[Günlük dizine dön](#gunler)

<a id="d20261222"></a>

## 22.12.2026 · Veri modları, grafik, strateji motoru ve pozisyonlar

- [08 · TraderValidator ve finansal tutarlılık](#k08)
- [07 · Pozisyon ve emir gerçekleşme zamanı](#k07)
- [06 · Trader yaşam döngüsü ve CSX strateji motoru](#k06)
- [05 · Git işlemlerinde sorumlulukların belirlenmesi](#k05)
- [04 · Lightweight Charts ve çoklu periyot](#k04)
- [03 · Beş veri okuma modu](#k03)

<a id="k08"></a>

### 08 · TraderValidator ve finansal tutarlılık

[`ab5d52d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/ab5d52d237f25f1df1521b9dfb7830f7ad081599) · 22.12.2026 · 19 dosya · +960 / −193 satır

İşlem geçmişiyle bar bazlı hesap sonuçlarının koşum sonunda karşılaştırılması sağlandı. Açık pozisyonun etkisi ve kapalı işlemlerin sonucu ayrı izlenebildi.

Bir pozisyon değişiminde bar indeksi, gerçekleşme fiyatı ve komisyonun brüt sonuçtan net sonuca nasıl yansıdığı log ve grafik üzerinden takip edilebildi.

- TraderValidator sınıfı oluşturularak her koşum sonunda otomatik tutarlılık kontrollerinin gerçekleştirilmesi sağlandı.
- Pozisyon değişimleri ve kapanan işlemler için detaylı loglama eklendi.
- Gerçekleşmiş ve gerçekleşmemiş brüt/net kâr zarar hesaplamaları puan, tutar ve yüzde bazında tamamlandı.
- İşlem bazlı ve birikimli komisyonların puan karşılıkları eklendi.
- TradeHistory kayıtlarına brüt/net puan ve yüzdesel getiri bilgileri eklendi.
- Strateji öncesi ve sonrası finansal veri listeleri genişletildi.
- Liste tanımlarına Türkçe açıklamalar eklendi.
- Hesaplama sonuçları bağımsız Python hesaplamalarıyla karşılaştırıldı.
- SimpleStrategy EMA periyotları 20 ve 50 olarak güncellendi.
- Belirlenen bar indeksinden önce sinyal üretilmesinin engellenmesi sağlandı.
- Grafik fiyat bilgisi görünümlerine BarIndex eklendi.
- Gross Equity ve Net Equity çizgileri ilgili Return panellerine entegre edildi.
- Equity göstergelerine bağımsız görünürlük kontrolleri ve ayrı gösterge başlıkları eklendi.
- Grafik renkleri ve görünüm tercihleri düzenlendi.
- Mimari belgeler, geliştirme kuralları, yapılacaklar listesi ve kod takip işaretleri güncellendi.

> Bu kayıt ve onu izleyen e643879 mesajı 14 piyasa ayarının ZIP biçiminde eklendiğini belirtiyor. İki dosya farkında da yeni bir ZIP bulunmadığı için arşiv bu listede teslim edilen dosyalar arasında gösterilmedi.

**İlgili dosyalar** · [`TraderValidator.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/ab5d52d237f25f1df1521b9dfb7830f7ad081599/codes/src/AlgoTrade.Core/Trading/Traders/TraderValidator.cs) · [`TraderLists.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/ab5d52d237f25f1df1521b9dfb7830f7ad081599/codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.cs) · [`TraderLists.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/ab5d52d237f25f1df1521b9dfb7830f7ad081599/docs/design/TraderLists.md)

[Günlük dizine dön](#gunler)

<a id="k07"></a>

### 07 · Pozisyon ve emir gerçekleşme zamanı

[`a8acb51`](https://github.com/aykut55/AlgoTradeWithGPT/commit/a8acb514d09b64283f1b37f500067ddecadac760) · 22.12.2026 · 21 dosya · +1.457 / −68 satır

Stratejinin verdiği karar ile işlemin gerçekleştiği fiyat ve bar ayrı izlenebilir hale geldi. TradeHistory işlem kaydını, TraderLists bar boyunca değişen hesabı taşıdı.

Aynı karar CurrentBarClose ile karar barının kapanışında, NextBarOpen ile bir sonraki barın açılışında incelenebildi.

- Position ve PositionType sınıfları oluşturuldu.
- Long, Short ve Flat pozisyon geçişleri uygulandı.
- CurrentBarClose ve NextBarOpen emir gerçekleştirme modları eklendi.
- İşlem parametreleri, kontrat çarpanları, komisyon ve kayma ayarları yapılandırıldı.
- TradeHistory ile işlem geçmişinin kaydedilmesi sağlandı.
- Pozisyonda kalınan bar sayısı, fiyat ekstremumları, MFE, MAE ve kapanış sebepleri kaydedildi.
- TraderLists sınıfı oluşturularak bar bazlı veri yönetimi sağlandı.
- Strateji öncesi, strateji sonrası ve koşum sonu liste güncellemeleri düzenlendi.
- İlk ve son bar bilgileri trader ve strateji katmanlarına aktarıldı.
- Anlık ve gerçekleşmiş kâr/zarar hesaplamaları eklendi.
- Brüt ve net bakiye, özsermaye, getiri ve yüzdesel karşılıkları hesaplandı.
- Bar bazlı ve birikimli komisyon hesaplamaları eklendi.
- Brüt düşüş ve normalize özsermaye hesaplamaları eklendi.
- Lightweight Charts ile SingleTrader sonuçlarının görselleştirilmesi sağlandı.
- Pozisyon yönüne göre bar renklendirmeleri ve Al/Sat çizgileri eklendi.
- Signals, PnL, Realized PnL, Net Return, Gross Return ve Total Commission panelleri eklendi.
- Grafik panel sıralamaları, renkleri ve menü konumlandırmaları düzenlendi.
- Varsayılan grafik türü OHLC çubukları olarak değiştirildi.
- `AppConfig.json` içerisindeki periyot açıklamaları genişletildi.
- Mimari belgeler ve kod takip işaretleri güncellendi.

**İlgili dosyalar** · [`SingleTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a8acb514d09b64283f1b37f500067ddecadac760/codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) · [`Position.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a8acb514d09b64283f1b37f500067ddecadac760/codes/src/AlgoTrade.Core/Trading/Traders/Position.cs) · [`TradeHistory.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a8acb514d09b64283f1b37f500067ddecadac760/codes/src/AlgoTrade.Core/Trading/Traders/TradeHistory.cs) · [`TraderLists.Record.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/a8acb514d09b64283f1b37f500067ddecadac760/codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.Record.cs)

[Günlük dizine dön](#gunler)

<a id="k06"></a>

### 06 · Trader yaşam döngüsü ve CSX strateji motoru

[`1c07585`](https://github.com/aykut55/AlgoTradeWithGPT/commit/1c075851a9a059a622fce4558c9fa055861b10c5) · 22.12.2026 · 103 dosya · +26.366 / −247 satır

Verinin yüklenmesi, strateji nesnesinin oluşturulması ve her barda çağrılması ayrı sorumluluklara ayrıldı. MultipleTrader için bu aşamada sınıf temeli kuruldu.

SimpleStrategy üzerinden EMA kesişim kararı üretilebildi. Bağımsız hesapların oylarını birleştiren çalışma akışı daha sonra [`07577ff`](https://github.com/aykut55/AlgoTradeWithGPT/commit/07577ff391543e5fba84a8c38961ef8a9f1efb2c) ile eklendi.

- Trader, SingleTrader ve MultipleTrader sınıfları oluşturuldu.
- TraderManager ile birden fazla trader yönetimi sağlandı.
- Trader yaşam döngüsüne Reset, Init, Run ve Terminate metotları eklendi.
- Trader bazlı veri, işlem parametresi ve strateji atamaları düzenlendi.
- StrategyManager ile CSX tabanlı dinamik strateji desteği eklendi.
- İndikatör kütüphanesi referans projeden aktarıldı.
- EMA kesişimlerine dayalı SimpleStrategy oluşturuldu.
- TradeSignals enum yapısı tanımlandı.
- Bar bazlı strateji çalıştırma ve sinyal sayımı sağlandı.
- Yaşam döngüsü ve işlem süresi loglamaları eklendi.
- MenuManager ve ChartManager oluşturularak sorumluluklar ayrıştırıldı.
- Interactive ve Automatic çalışma modları eklendi.
- Yapılandırma dosyası genişletildi.
- Kod akışının takip edilebilmesi için bookmark işaretleri eklendi.
- Mimari belgeler ve referans proje analizleri güncellendi.

**İlgili dosyalar** · [`Trader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1c075851a9a059a622fce4558c9fa055861b10c5/codes/src/AlgoTrade.Core/Trading/Traders/Trader.cs) · [`TraderManager.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1c075851a9a059a622fce4558c9fa055861b10c5/codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs) · [`StrategyManager.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1c075851a9a059a622fce4558c9fa055861b10c5/codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs) · [`SimpleStrategy.csx`](https://github.com/aykut55/AlgoTradeWithGPT/blob/1c075851a9a059a622fce4558c9fa055861b10c5/codes/inputs/scripts/strategies/SimpleStrategy.csx)

[Günlük dizine dön](#gunler)

<a id="k05"></a>

### 05 · Git işlemlerinde sorumlulukların belirlenmesi

[`d590eb8`](https://github.com/aykut55/AlgoTradeWithGPT/commit/d590eb8fdc9f8f03119ed3e9c12a4d86419f5ac2) · 22.12.2026 · 1 dosya · +4 / −0 satır

Mesajı yalnızca “- ...” olan bu kayıtta değişen tek dosya `AGENTS.md` oldu. Git işlemleri bölümü eklendi.

Commit atma yetkisi kullanıcıya bırakıldı. Asistanın istek üzerine dosyaları stage alanına eklemesi ve edilgen dille commit açıklaması hazırlaması kararlaştırıldı.

**İlgili dosyalar** · [`AGENTS.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/d590eb8fdc9f8f03119ed3e9c12a4d86419f5ac2/AGENTS.md)

[Günlük dizine dön](#gunler)

<a id="k04"></a>

### 04 · Lightweight Charts ve çoklu periyot

[`18817bf`](https://github.com/aykut55/AlgoTradeWithGPT/commit/18817bf142f5fc7530aef6e555f2d14a6048679a) · 22.12.2026 · 21 dosya · +4.711 / −23 satır

Grafik ayrı bir .NET projesine taşınarak C# tarafındaki barlarla tarayıcı arasındaki veri aktarımı ChartFrame üzerinden düzenlendi.

Aynı sembolün belleğe yüklenmiş periyotları arasında geçiş yapılabildi. Fiyat, hacim ve osilatörler ayrı panellerde incelenebildi.

- AlgoTrade.LightweightCharts sınıf kütüphanesi oluşturularak çözüme eklendi.
- TradingView Lightweight Charts 5.4.0 grafik motoru entegre edildi.
- Gelişmiş çizim kütüphanesi entegre edilerek 86 farklı çizim aracı kullanıma sunuldu.
- Grafik arayüzü, araç çubukları, gösterge panelleri ve nesne ağacı oluşturuldu.
- EMA, RSI, MACD, Stokastik, Momentum ve hacim göstergeleri eklendi.
- Bellekteki verilerin yerel HTTP sunucusu üzerinden tarayıcıya binary formatta aktarılması sağlandı.
- Periyot değişikliklerinde CSV dosyalarının yeniden okunması önlendi.
- Yüklenmiş periyotların aktif, diğer periyotların pasif gösterilmesi sağlandı.
- Sembol ve periyot bilgilerinin filigran olarak gösterilip gizlenebilmesi sağlandı.

> Tarayıcı denemesinde tek dosyadan 05, sembol aramasından 60 ve çoklu seçimden 12 periyot açıldı. Trend çizgisinin periyotlar arasında korunması ve silinmesi denetlendi.

**İlgili dosyalar** · [`ChartFrame.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/18817bf142f5fc7530aef6e555f2d14a6048679a/codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs) · [`LightweightChartsPlotter.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/18817bf142f5fc7530aef6e555f2d14a6048679a/codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs) · [`chart.js`](https://github.com/aykut55/AlgoTradeWithGPT/blob/18817bf142f5fc7530aef6e555f2d14a6048679a/codes/src/AlgoTrade.LightweightCharts/Web/chart.js) · [`SESSION.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/18817bf142f5fc7530aef6e555f2d14a6048679a/docs/SESSION.md)

[Günlük dizine dön](#gunler)

<a id="k03"></a>

### 03 · Beş veri okuma modu

[`e0eb9e0`](https://github.com/aykut55/AlgoTradeWithGPT/commit/e0eb9e0dbb6d3418b420d7d64f9230d55cd12c6b) · 22.12.2026 · 11 dosya · +348 / −173 satır

Veri kaynağının seçimi ile barların hangi aralıkta okunacağı ReadData ayarlarında toplandı. AppConfigLoader, seçilen moda göre zorunlu alanları denetlemeye başladı.

SingleData ile dosya yolu doğrudan verilebildi. SingleSymbolMultiPeriod ile tek sembolün birden fazla periyodu aynı çalışmada belleğe alınabildi.

- `AppConfig.json` içerisindeki veri okuma ayarları yeniden yapılandırıldı.
- ReadData altında ReadSingleData ve ReadMultipleData bölümleri oluşturuldu.
- Beş farklı veri okuma modu tanımlandı.
- Her okuma modu için bağımsız filtre ayarları oluşturuldu.
- Tekli veri okumada doğrudan dosya yolu ve sembol/periyot üzerinden dosya bulma seçenekleri desteklendi.
- Çoklu sembol ve periyot seçimlerinin konfigürasyon üzerinden yapılması sağlandı.
- AppConfigLoader sınıfına okuma modu ve parametre doğrulamaları eklendi.
- AlgoTrader sınıfındaki veri okuma metotları yeni konfigürasyon yapısına uyarlandı.
- Console uygulamasındaki tekli ve çoklu veri okuma akışları ayrıştırıldı.
- Kod değişikliği ve yeniden derleme gerektirmeden farklı okuma senaryolarının çalıştırılması sağlandı.
- Mimari tasarım dokümanı güncellendi.
- Oturum sürekliliğinin sağlanması amacıyla `SESSION.md` oluşturuldu ve `AGENTS.md` güncellendi.

#### Doğrulama

- Beş okuma modu gerçek CSV dosyalarıyla test edildi.

**İlgili dosyalar** · [`AppConfig.json`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e0eb9e0dbb6d3418b420d7d64f9230d55cd12c6b/codes/inputs/configs/appConfig/AppConfig.json) · [`AppConfigLoader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e0eb9e0dbb6d3418b420d7d64f9230d55cd12c6b/codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs) · [`AppConfig.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e0eb9e0dbb6d3418b420d7d64f9230d55cd12c6b/codes/src/AlgoTrade.Core/AppConfig/AppConfig.cs) · [`Program.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/e0eb9e0dbb6d3418b420d7d64f9230d55cd12c6b/codes/AlgoTrade.Console/Program.cs)

[Günlük dizine dön](#gunler)

<a id="d20261221"></a>

## 21.12.2026 · İlk depo, çözüm, loglama ve veri okuyucu

- [02 · Çözüm, veri okuyucu ve merkezi loglama](#k02)
- [01 · Depo başlangıcı ve derleme çıktıları](#k01)

<a id="k02"></a>

### 02 · Çözüm, veri okuyucu ve merkezi loglama

[`2f664a5`](https://github.com/aykut55/AlgoTradeWithGPT/commit/2f664a5f519b0c9a108d648e4b9216c047527ea6) · 21.12.2026 · 48 dosya · +4.423 / −0 satır

Konsol ve masaüstü uygulamalarının ortak veri, ayar ve loglama işlerini Core katmanından alacağı yapı kuruldu.

Bir CSV okumasında önce dosya üst bilgisi, ardından filtrelenmiş barlar ve süre bilgisi alınabildi. LogManager üzerinden aynı olayın farklı hedeflere iletilmesi mümkün oldu.

- Console, WinForms ve Core projeleri oluşturuldu.
- inputs, outputs, src ve docs dizin yapıları düzenlendi.
- Ortak ve thread-safe loglama altyapısı oluşturuldu.
- Console, Trace, Debug, Error, Log ve Network sink sınıfları eklendi.
- Merkezi JSON konfigürasyon yönetimi oluşturuldu.
- Çalışma anında konfigürasyon parametrelerinin ezilebilmesi sağlandı.
- AlgoTrader ana sınıfı oluşturuldu.
- Dizin ve alt dizin tarama altyapısı eklendi.
- CSV veri okuma, metadata ve filtreleme desteği eklendi.
- Tekli ve çoklu sembol/periyot okuma desteği sağlandı.
- Callback ve süre ölçümü altyapısı oluşturuldu.
- Bar verilerinin kopyalanmadan referans üzerinden saklanması sağlandı.
- Sembol ve periyot bazlı veri erişimi ve bellek temizleme metotları eklendi.
- Örnek veri okuma ve kullanım senaryoları oluşturuldu.
- Hata yönetimi ve kaynak temizleme işlemleri düzenlendi.
- `clean.bat` ile derleme çıktılarının temizlenmesi, loglanması ve sonuçların raporlanması sağlandı.
- .gitignore, .gitattributes ve .editorconfig dosyaları düzenlendi.
- Windows uyumlu CRLF satır sonu standardı belirlendi.
- Mimari tasarım dokümanları ve proje geliştirme kuralları oluşturuldu.

**İlgili dosyalar** · [`AlgoTrader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f664a5f519b0c9a108d648e4b9216c047527ea6/codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) · [`LogManager.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f664a5f519b0c9a108d648e4b9216c047527ea6/codes/src/AlgoTrade.Core/Logging/LogManager.cs) · [`StockDataReader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f664a5f519b0c9a108d648e4b9216c047527ea6/codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs) · [`AppConfigLoader.cs`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f664a5f519b0c9a108d648e4b9216c047527ea6/codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs) · [`clean.bat`](https://github.com/aykut55/AlgoTradeWithGPT/blob/2f664a5f519b0c9a108d648e4b9216c047527ea6/codes/clean.bat)

[Günlük dizine dön](#gunler)

<a id="k01"></a>

### 01 · Depo başlangıcı ve derleme çıktıları

[`812299d`](https://github.com/aykut55/AlgoTradeWithGPT/commit/812299d2bd7078d0b26de9294b4e2bf6995d5926) · 21.12.2026 · 2 dosya · +70 / −0 satır

README ile C# tabanlı işlem, optimizasyon, betik ve grafik hedefleri kayda geçti. İlk ağaçta yalnızca README ve Git dışlama kuralları yer aldı.

Derlenmiş kütüphaneler, yürütülebilir dosyalar, hata ayıklama sembolleri ve CMake çalışma dosyaları için dışlama kalıpları tanımlandı. Uygulama projeleri bir sonraki kayıtta oluşturuldu.

**İlgili dosyalar** · [`README.md`](https://github.com/aykut55/AlgoTradeWithGPT/blob/812299d2bd7078d0b26de9294b4e2bf6995d5926/README.md) · [`.gitignore`](https://github.com/aykut55/AlgoTradeWithGPT/blob/812299d2bd7078d0b26de9294b4e2bf6995d5926/.gitignore)

[Günlük dizine dön](#gunler)
