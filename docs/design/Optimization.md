# SingleTrader optimizasyonu

[ReplaySignalStrategy](ReplaySignalStrategy.md) kaynaklı profillerde sinyal CSV içeriği devam kontrolüne dahil edilir. Teyitli optimizasyonda sanal strateji ve çoklu hesap çocuklarının girdileri de kontrol edilir. Ayrı bir Replay OPT profili eklenmedi.

## Teyitli optimizasyon

Side alanında Both hem AL hem SAT yönünü tarar. Buy.Trigger veya Sell.Trigger için Both ise ilgili yönde kâr ve zarar eşiklerinden ilk ulaşılanı kabul eder. İki seçim birbirinden bağımsızdır.

Eski parametre adları profil, Args ve CustomFields okunurken yeni adlara dönüştürülür. Kayıtlı optimizasyon dosyaları dönüştürülmez. Parametre adları devam kimliğine katıldığı için eski sürümde yarım bırakılan bir tarama yeni adlarla uyumsuz olabilir. Eski sonuçları korumak için uyumluluk kontrolü atlanmaz.

[10d] Auto, [10e] New, [10f] Continue seçer. [V] veya [10g] teyit sonuçlarını açar. Otomatik çalışmada ConfirmedOptimizationConfig profilinde RunOnAutomatic açılıp ScriptConfig ve normal OPT için kapatılır. Menüden seçilen başlangıç modu yalnız ilgili koşumu etkiler.

AppConfig.json içindeki AppSettings.ConfirmedOptimizationConfig, ConfirmedOptimizationConfig.json dosyasını seçer. Args.Side için BuyOnly yalnız AL, SellOnly yalnız SAT, Both her iki yönü birbirinden bağımsız tarar. Taranmayan yön ConfirmedTraderConfig ayarlarını kullanır. TradeParams yön izinleri ve sanal strateji parametreleri sabittir.

- StrategyParameters altında Buy ve Sell önekleri kullanılır. Örneğin Buy.LossConfirmationThreshold için {"Min":0.5,"Max":1,"Step":0.25} veya {"Values":[0.5,0.75,1]} geçerlidir. Args.StrategyParameters ile aralık değiştirilebilir. Tek anahtara null verildiğinde o parametre taramadan çıkar.
- Trigger metin değerlerini Values üzerinden alır. Both iki eşiği, LossOnly yalnız aleyhte, ProfitOnly yalnız lehte eşiği kullanır. Etkisiz eksen tabloda ilk değeriyle yer alır ve taramayı çoğaltmaz. Eşik taraması tek kurallı hareketler içindir. Birim ve Match korunur.
- MaxWaitBars sıfır veya pozitif tam sayıdır. MaxWaitMinutes pozitifse öncelik dakikadadır. Bar taraması için dakika değerini sıfır tutun.
- Hazır profil yön başına (3 × 3 + 3 + 3) × 5 = 75, Both için 5.625 aday üretir. İlk denemeyi sınırlamak için Args.OptimizationTo kullanılabilir. Paralel işçi sayısı başlangıçta 2 olarak ayarlıdır.
- Aynı SingleTraderOptimizer, OptimizationPlan, sonuç yazıcıları ve devam mekanizması kullanılır. Tetikleyici çiftlerine göre etkin eksenler belirlenir. Aday numarasının anlamı tekrar çalıştırmada ve devamda aynıdır. Eşleşme denetimine sanal strateji kodu, argümanları, işlem ayarları, teyit kuralları ve yön seçimi dahildir.
- Sonuçlar outputs/confirmedOptimization/Current ve Archive altında, devam kaydı inputs/confirmedOptimization/OptimizationState.json içindedir. Adaylar için [10] arşivi üretilmez.

## Confirmed MultipleTrader Optimization

30.12.2026 · [13d] Auto, [13e] New, [13f] Continue seçer. [13g] veya V ile [çoklu teyit sonuçları](OptimizationViewer.md#confirmedmultipleoptimizationviewer) açılır. Bu seçenekler [10d]–[10g] ile aynı tarama motorunu kullanır.

- [13] ile aynı MultipleTraderConfig profili seçilir. Çocuk stratejiler, bileşke, yeniden giriş ve ana hesap her taramanın hazırlığında bir kez çalışır. Sanal referans, ana hesapta gerçekleşen pozisyondur. NextBarOpen bekleyen çıkışları da kaydedilir.
- Her aday, ana hesabın işlem kurallarının kopyasını ve kendi ConfirmationStrategy nesnesini kullanır. İşçiler aynı sanal pozisyon dizisini okur. Çocuk parametreleri ve bileşke sabittir.
- AppSettings.ConfirmedMultipleOptimizationConfig, [ayrı optimizasyon profilini](../../codes/inputs/configs/appConfig/ConfirmedMultipleOptimizationConfig.json) seçer. Başlangıç aralıkları tekli teyit profiliyle aynıdır. Args.Side, BuyOnly, SellOnly veya Both olabilir. Taranmayan yönün ayarları ConfirmedTraderConfig içinden gelir. Varsayılan Both, 5.625 aday üretir. Deneme için bu bağlantının Args.OptimizationTo alanıyla üst sınır verilebilir.
- Çıktılar outputs/confirmedMultipleOptimization/Current ve Archive altına yazılır. Devam dosyası inputs/confirmedMultipleOptimization/OptimizationState.json olur. Continue ve aday tekrarı sırasında sanal dizi yeniden hazırlanır. Bileşke kodu, etkin çocukların kodları, parametreleri, yeniden giriş kuralları ve işlem ayarları kayıtla karşılaştırılır.
- Otomatik çalışmada yalnız bir görevin RunOnAutomatic alanı etkin olabilir. Çoklu teyit optimizasyonu varsayılan olarak kapalıdır.

### Menü ve betik doğrulaması · 30.12.2026

[07 ve 08](RunScripts.md#teyitli-optimizasyon-betikleri) için menüde New ile açılan taramaların [8] üzerinden Continue ile sürdürüldüğü ayrı test dizinlerinde doğrulandı. 07 yeni veri okudu, 08 [1] ile yüklenen veriyi paylaştı. İki testte de ilk sonuç değişmeden ikinci aday eklendi.

VIP-X030-T için 2.040.966 adet bir dakikalık barla kayıtlı Both taramasının 1 ve 82 numaralı adayları ayrı kopyada [13] ile aynı 06 betiği üzerinden çalıştırıldı. Adayların AL ve SAT kuralları kayıtlı satırdan alındı. Süre hariç 12 sonuç metriği de eşleşti.

| Aday | Net kâr | Kapalı işlem | Komisyon |
|---|---:|---:|---:|
| 1 | -136162.50 | 7554 | 302160.00 |
| 82 | -22452.50 | 1027 | 41080.00 |

1 numaralı adayın Viewer tekrarındaki tüm bar verileri ve işlem kayıtları da gerçek hesapla eşleşti. STB üst bilgisinde sanal grubun adı kullanıldığı görüldü. Yeni çoklu teyit tekrarlarında gerçek hesabın StrategyId alanı ConfirmationStrategy olarak kaydedilir. 08 betiğinin 81 ve 82 numaralı sonuçları da süre hariç kayıtlı CSV ile aynıydı.

## Başlatma

### Başlangıç ve devam kararı

| Durum | Auto | Continue |
|---|---|---|
| Devam kaydı yok | Yeni tarama | Devam edilemez |
| Uyumlu, yarım ve çıktıları sağlam | Son kayıt sonrasından sürdürülür | Aynı noktadan sürdürülür |
| Veri, kaynak veya başlangıç değişti | Yeni tarama | Uyumsuz kayıt reddedilir |
| Sonuç klasörü boş veya ana çıktılar tamamen silinmiş | Yeni tarama | Eksik dosyalarla devam edilmez |
| Yarım taramada bazı kayıt dosyaları eksik ya da durum JSON'u bozuk | Hata verilir | Hata verilir |
| Tüm kombinasyonlar ya da seçilen aralık bitti | Yeni tarama | Aralık genişletilmediyse yeni aday kalmaz |

Örneğin 1–100 aralığında 42 kaydedildiyse [4b] aynı girdilerle 43'ten sürer. 100'e gelindiğinde toplam aday sayısı daha yüksekse OptimizationTo değerini 150 yapıp [7b] ile aynı veriyi yeniden okuyarak 101–150 çalıştırılabilir. Baştan başlamak için [7a] seçilir. Menü ve 03 betiği farklı kaynak kimlikleri kullanır.

| Başlangıç | Veri yoksa oku | Her zaman yeniden oku |
|---|---|---|
| Auto | [4] | [7] |
| New | [4a] | [7a] |
| Continue | [4b] | [7b] |

Menü seçimi yalnızca o koşum için StartMode alanını belirler. JSON dosyası ve sonraki koşumların ayarları değişmez. New, OptimizationFrom değerinden başlar. Continue için uyumlu kayıt gerekir. Çoklu periyotta yalnızca etkin seri taranır. Filtreyi değiştirdiğinde uygulamayı yeniden başlatıp [7a] ile yeni veri üzerinden başlayabilirsin.

- Etkileşimsiz kullanımda ayrı bir derleme kopyasında AppSettings.RunMode alanını Automatic, ChartConfig.Enabled alanını 0, OptimizationConfig.Args.RunOnAutomatic alanını true yap. Uygulama argümansız başlar. Alternatif olarak [CSX koşumu](RunScripts.md) için OptimizationConfig.Args.RunOnAutomatic kapalı, ScriptConfig.RunOnAutomatic açık ve ScriptConfig.File değeri 03_RunSingleTraderOptWithProgressAsync.csx olmalıdır. İkisi de kapalıysa otomatik veri okuma akışı korunur.
- [03 detaylı script](../../codes/inputs/scripts/runs/03_RunSingleTraderOptWithProgressAsync.csx) adayları OptimizationLoop.EvaluateAll ile çalıştırır ve bar döngüsünü yönetir. Özel scriptte tek tek çağrılan OptimizationLoop.Evaluate sıralı kalır. Adayın hazırlanması, doğrulama, ölçüm, kayıt ve sıralama menüyle ortaktır. Detaylı scriptin CSX kaynakları (yardımcı dosyalar dahil) ve StartMode ile ReadData dışındaki Args değerleri devam denetimine katılır. Detaylı taramayı aynı kaynaklarla sürdür. Aralığı uzatmak için OptimizationTo alanını AppConfig.json üzerinden değiştir. Menü veya kaldırılan kısa scriptle açılmış taramayı aynı ayarlarla 4b veya 7b üzerinden sürdür. 03 farklı bir kaynak kimliği kullanır.
- Konsolda Esc veya Ctrl+C ile aday döngüsü durdurulur. Başlanan bar grubu bitirilir ve Terminate çağrılır. Analizi eksik aday için sonuç ya da hata satırı yazılmaz. Kaydedilen adayların son sıralaması güncellenir. Kaydedilmemiş aday Continue ile baştan çalışır. Açık oturumda askıya alma yoktur.

## Paralel optimizasyon

OptimizationConfig.json içindeki Default bölümünde ParallelEnabled true ve ThreadCount 16 olarak ayarlı. Paralel çalışmayı kapatmak için ParallelEnabled değerini false yap. Alanlar belirtilmezse motor false ve 2 kullanır. ThreadCount pozitif tam sayı olmalıdır. Bu değer aynı anda hesaplanabilecek aday sayısının üst sınırıdır. .NET iş parçacığı havuzunu kullanır. Kapalıyken veya ThreadCount 1 iken adaylar sırayla çalışır. Başlangıç satırında ayarlar ve etkin çalışan sayısı görünür.

Menü ve 03 detaylı script aynı zamanlamayı kullanır. Her çalışan kendi trader nesnesini ve gösterge önbelleğini kullanır. Barlar ortak okunur. Özel CSX kodunda paylaşılan değişkenleri, barları veya ortak dosyaları eşzamanlı değiştirme. Bellek ihtiyacı özellikle uzun serilerde çalışan sayısıyla artar.

Motor her gruptaki hesaplamalar tamamlandığında konsol, rapor, grafik, sonuç dosyaları ve devam kaydını aday numarasına göre tek tek işler. Canlı sonuçlar grup halinde gelebilir. Durdurma sırasında ilk eksik adaydan sonrasını kaydetmez. ContinueOnError kapalıysa ilk hata kaydedildikten sonra durur. Sonraki adaylar hesaplanmış olsalar da yazılmaz. Kalan süre bir tahmindir.

ParallelEnabled ve ThreadCount tek başına devam uyumluluğunu değiştirmez. 03 scriptinin kaynak kodu bu sürümde değiştiğinden önceki 03 taramaları eski kaynakla devam ettirilebilir. Menü veya eski kısa script ile başlatılan taramalar bu kaynak değişikliğinden etkilenmez.

## Profil ve sıra

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içinde StrategyConfig ve OptimizationConfig aynı strateji kimliğini kullanır. Versiyonlar bağımsızdır. [OptimizationConfig.json](../../codes/inputs/configs/appConfig/OptimizationConfig.json) önce Default, ardından seçilen profilin Overrides, seçilen versiyonun Overrides ve son olarak AppConfig içindeki Args alanlarını uygular. Diziler değiştirilir. Dört parametre grubu anahtar bazında birleşir. Bir aralık bütünüyle değiştirilir. Boş nesne grubu temizler. Bir anahtarın değerini null yapmak yalnızca o anahtarı devralınan gruptan kaldırır.

SimpleStrategy v1 için OnlyBuySell işlem profili kullanılır. İlk optimizasyon profilinde FastEmaPeriod ve SlowEmaPeriod 5–200 aralığında beşer adımla taranır. 1600 adayın 820 tanesi hızlı periyot yavaş periyottan küçük olmadığı için elenir. Tam taramada 780 aday çalışır. 130. aday normal 20/50 ayarıdır. Optimizasyon v2 ayrıca Signals.BuyModeIndex ve Signals.SellModeIndex değerlerini tarar.

StrategyParameters anahtarları bağlı stratejinin GetParameters bildiriminden gelir. TradeParams alanları Signals.BuyModeIndex gibi yazılabilir sayısal, mantıksal, saat veya enum özellik yollarıdır. Min, Max ve pozitif Step ya da boş olmayan Values listesi kullanılır. Önce strateji, sonra işlem parametreleri JSON sırasıyla ele alınır. Son eksen en hızlı değişir. Numaralar 1 tabanlıdır. OptimizationFrom ve OptimizationTo iki uç dahil çalışır. To için -1 son adayı ifade eder.

### Sabit ve taranan parametreler

| Grup | Kullanım |
| --- | --- |
| FixedStrategyParameters | Stratejinin sabit argümanları |
| FixedTradeParams | Tüm adaylarda geçerli işlem ayarları |
| StrategyParameters | Taranan strateji parametreleri |
| TradeParams | Taranan işlem ayarları |

Dört grup da OptimizationConfig.json Overrides veya AppConfig.json içindeki AppSettings → OptimizationConfig → Args üzerinden yönetilir. Sabit gruplar boşsa normal SingleTrader profilinin değerleri kullanılır. Sabit değerler optimizasyona özel kopyaya bir kez uygulanır, aday sayısını artırmaz. İşlem modları, stratejinin etkin parametre listesi alınmadan önce ayarlanır. Aynı alan sabit ve taranan gruplarda birlikte yer alamaz.

Örneğin mevcut iki EMA aralığını koruyarak tüm adaylarda seans sonunda kapatmak ve Al modunu değiştirmek için Args içine aşağıdaki iki grubu ekle. SessionEnd için kullanılan saat örnektir.

```json
{
  "FixedStrategyParameters": { "MaType": "EMA" },
  "FixedTradeParams": {
    "Signals.BuyModeIndex": 1,
    "Signals.SellModeIndex": 0,
    "Signals.GeneralModeIndex": 0,
    "TradeFilter.CloseAtSessionEnd": true,
    "TradeFilter.SessionEnd": "18:00:00"
  }
}
```

Bir üst katmanda sabit tanımlanmış bir ayarı aralığa dönüştürmek için Args içinde sabit anahtarı null ile kaldır ve taramaya ekle.

```json
{
  "FixedTradeParams": { "TradeFilter.CloseAtSessionEnd": null },
  "TradeParams": { "TradeFilter.CloseAtSessionEnd": { "Values": [false, true] } }
}
```

Sabit ayarlar değişirse devam koruması eski sonuçlara eklemeyi reddeder. Yeni ayarlarla 7a seçilir. Dolu sabit gruplar konsol, TXT, CSV ve STB başlıklarında bulunur. CSV okurken sütun adlarına kadar baştaki # açıklama satırlarını atla.

### SimpleStrategy mod indeksleri

İşlem ayarlarının yolu Signals ile başlar. OnlyBuySell profilinde BuyModeIndex ve SellModeIndex sıfırdır. Aşağıdaki özel modların diğerleri −1 değerini alır. GeneralModeIndex varsayılan olarak sıfırdır. İlgili Enabled izinleri ve yönetim modu ayrıca geçerlidir.

| İndeks | SimpleStrategy içindeki karşılığı |
| --- | --- |
| BuyModeIndex, SellModeIndex | 0 iki ortalamanın kesişimi, 1 fiyatın hızlı ortalamayı kesmesi, 2 yavaş ortalama eğiminin yön değiştirmesi, 3 hızlı ortalamanın göreli konumu, 4 bant eşiği, 5 yeniden sınama, 6 onaylı kesişim, 7 konum ve eğim |
| TakeProfitModeIndex, StopLossModeIndex | 0 TradeParams kuralı, 1 kademeli tutar, 2 kademeli yüzde, 3 tek tutar kesişimi, 4 giriş fiyatına göre yüzde, 5 anlık kâr/zarar tutarı, 6 anlık kâr/zarar yüzdesi |
| FlatModeIndex | 0 fiyat iki ortalama arasına döndüğünde pozisyonu kapatır |
| SkipModeIndex | 0 yeterli veri yoksa barı atlar |
| DayFilterModeIndex, TimeFilterModeIndex | 0 işlem günü ve saat aralığı kontrolü |
| SessionEndFilterModeIndex | 0 seans sonu filtresi. Zorunlu kapanışı TradeFilter.CloseAtSessionEnd yönetir |
| LongFilterModeIndex, ShortFilterModeIndex | 0 stratejinin yön izinlerini denetler |
| GeneralModeIndex | CSX içinde generalModeIndex ile okunan, anlamını stratejinin belirlediği tamsayı. Mevcut strateji kullanmıyor |

## Yaşam döngüsü ve bellek

AlgoTrader.RunOptimization etkin veriyi, profili ve derlenmiş CSX fabrikasını hazırlar. [SingleTraderOptimizer](../../codes/src/AlgoTrade.Core/Trading/Optimization/SingleTraderOptimizer.cs) normal TraderManager listesinden bağımsız olarak her çalışan için ayrı SingleTrader kullanır. OptimizationPlan doğrudan aday numarasından değerleri üretir. Her aday ayrı strateji ve kopyalanmış işlem parametreleri alır. Reset ve geçerlilik denetimi sonrasında Init, bar döngüsü ve Terminate çalışır. Statistics, Performances ve Metrics normal motorla hesaplanır. Ortak barlar kopyalanmaz. Optimizasyonun ayrı gösterge yöneticisi sekiz önbellek girdisine ulaştığında sonraki aday öncesinde önbelleği temizler.

WriteRunLogs, SaveReports ve ShowChart kapalı başlar. SaveReports açılırsa mevcut rapor profilindeki dosyalar başarılı adayların Reports alt klasörlerine yazılır. ShowChart için ChartConfig.Enabled da açık olmalıdır. Her başarılı adayın grafiği kapanınca sıradakine geçilir. ShowProgressEveryN varsayılan olarak 1 olduğu için her adayın sonucu konsola yazılır. ShowProgress açıkken ilk ve son kayıt da gösterilir. Hatalar her durumda bildirilir.

### Konsol tablosu

ConsoleFields, sonuç dosyalarından bağımsız olarak konsoldaki metrikleri ve sıralarını belirler. Başta aday numarası ve [cur/tot], sonda parametreler ve aynı aday numarası yer alır. Koşum başlamadan önce sembol, periyot, bar sayısı, tarih aralığı, sütun açıklamaları ve taranacak değerler gösterilir. Geçersiz veya hatalı satırlarda neden sağda gösterilir. Bu satırlarda önceki adayın metrikleri kullanılmaz.

ResultFields alanlarına ek olarak konsolda NetScore, GrossReturnPercent, PointsReturnPercent, Trades, GrossMaxDrawdownPercent, CommissionCount ve Milliseconds seçilebilir. ConsoleFields yoksa veya boşsa ResultFields ve süre kullanılır. Net Score, bu projedeki Statistics raporuyla aynı şekilde net getiri yüzdesini net maksimum düşüş yüzdesine böler. Payda sıfırsa sonuç sıfırdır. refProjede payda brüt düşüştür. Trades pozisyon değişimlerini, ClosedTrades yalnızca kapanmış işlemleri sayar. Win% ve PFNet kapanmış işlemlerin net sonuçlarını kullanır. ConsoleFields değişikliği Continue kullanımını engellemez.

Konsol pencere genişliği değişirse tablo başlığı yeniden yazılır. Sığmayan tabloda önce başlıklar ve boşluklar kısaltılır. Sayısal hassasiyet ve sütun sırası korunur. Daha dar pencerelerde başlık ve sonuçlar sütun sınırlarından bölünür. Elenme nedeni sığmazsa Skipped etiketi boş metrik alanında gösterilir. Tam neden sonuç dosyasında saklanır. Dosyaya yönlendirilmiş konsol çıktısında geniş biçim kullanılır.

### İlerleme ve süreler

Mevcut tablonun sağındaki ikinci # sütunundan sonra altı isteğe bağlı sütun yer alır. Bunlar yalnızca ekranda gösterilir. Ayarlar OptimizationConfig.json içindeki Default bölümünde başlar ve profil üzerinden değiştirilebilir.

| Ayar | Sütun | Hesaplama |
|---|---|---|
| ShowProgressBar | Progress % | Kaydı tamamlanan adayların seçili aralığa oranı. Skipped ve Error dahildir. |
| ShowElapsedTime | Elapsed | Önceki oturumların kaydedilmiş süresi ve bu oturumda geçen süre. Uygulamanın kapalı kaldığı zaman eklenmez. |
| ShowRemainingTime | Remaining | Geçerli olması beklenen kalan aday sayısı ile ortalama koşum süresi çarpılır. Kayıt ve sıralama gibi ek sürelerin aday başına ortalaması da hesaba katılır. |
| ShowEstimatedEndTime | ETA | Tahmini bitişin yerel gün, ay ve saati |
| ShowAverageExecutionTime | Avg(ms) | Yalnızca Completed adaylarının ortalama ExecTime değeri |
| ShowMemoryUsage | RAM(MB) | Uygulama sürecinin o andaki fiziksel bellek kullanımı, 1.048.576 bayt biriminde |

Süreler saat, dakika ve saniye biçimindedir. İlk başarılı sonuçtan önce tahmin için yeterli veri yoksa çizgi gösterilir. Kalan süre tahmini için en fazla 2048 adayın parametreleri önceden doğrulanır. Daha büyük aralıklarda eşit aralıklı örnekler alınır. Bu kontrol barları çalıştırmaz ve sonuç oluşturmaz. Gerçek koşumda her aday yeniden doğrulanır. Süre bilgisi olmayan eski durum dosyalarında önceki süre için Results.jsonl içindeki koşum süreleri toplanır. Continue önceki başarılı adayları ortalamaya dahil eder.

## Yeni koşum ve kaldığı yerden devam

Automatic modunda AppConfig.json içindeki OptimizationConfig.Args.StartMode kullanılır. Varsayılan Auto değeridir. Interactive modunda uygulamayı açmak tek başına taramayı başlatmaz.

- Auto, yarım kalmış uyumlu taramada son kayıt numarasının bir sonrasından devam eder. Mevcut dosyalara yalnızca bu doğrulamadan sonra ekleme yapılır. Konsolda seçilen yol ve nedeni görünür.
- Durum dosyası silinmişse, sonuç klasörü yoksa ya da boşsa veya tüm ana sonuç dosyaları silinmişse Auto yeni koşum açar. Archive içinden eski durum aranmaz. İlk aday OptimizationFrom değeridir (varsayılan 1).
- Tamamlanmış tarama ya da sonuna ulaşılmış seçili aralık yeniden başlatılır. OptimizationTo artırılırsa tamamlanmamış tarama yeni sınıra kadar sürer. Yarım kalan taramada başlangıç, veri, parametreler, kombinasyon sayısı veya strateji kaynağı değişmişse Auto önceki sonuçları arşivleyip OptimizationFrom değerinden yeni tarama başlatır. Sonuç dosyalarının yalnızca bir kısmı kayıpsa Auto durur. Bilerek sıfırdan başlatmak için New seçilebilir.
- Açıkça Continue seçildiğinde durum veya sonuçlar eksikse yeni dosya açılmaz. Hata bildirilir.

New her seferinde yeni bir RunId üretir. Editörde outputs/optimization/Current/Optimization.txt veya Optimization.csv açılır. Current yoksa ya da boşsa arşiv oluşturulmaz. Doluysa önceki koşum Run.json kimliğiyle Archive/<RunId> altına taşınır ve Current yeniden oluşturulur. Taşıma başarısız olursa eski dosyalara ekleme yapılmaz. Continue arşivleme yapmadan Current üzerinde çalışır. Önceki sürümden kalan tarihli klasörler yerinde korunur ve durum dosyasının işaret ettiği eski koşuma özgün yolundan devam edilebilir. Config altına yapılandırma ve strateji kaynağı kopyalanır. Önceki klasörler korunur. inputs/optimization/OptimizationState.json yalnızca son başlatılan koşumu işaret eder. Aynı kökte eşzamanlı yazmayı kilit dosyası engeller.

Continue durum dosyasındaki son kaydedilmiş numaradan bir sonraki adaya gider. From bu modda kullanılmaz. To artırılabilir. Farklı bir numaradan bağımsız tarama için New ve From kullanılır. Durum, klasör kimliği, seri içeriği, strateji kaynağı, çözülmüş işlem ve strateji ayarları, aralıklar, sonuç alanları ve çıktı biçimleri denetlenir. Ana dosyaların kayıtlı bölümünün uzunluğu ve SHA-256 özeti uyuşmalıdır. Kesintiyle son durum kaydından sonra kalmış fazla baytlar .partial dosyasında korunur. Her kayıt diske aktarıldıktan sonra durum dosyası aynı dizinde geçici dosya üzerinden değiştirilir.

## İstatistik profilleri

OptimizationConfig.json içindeki StatisticsProfile seçimi, aynı klasördeki OptimizationStatisticsConfig.json dosyasının Profiles bölümüne başvurur. Her profil sıralı bir alan listesi içerir. Bir listeyi yeni adla kopyalayıp düzenleyebilirsin. Profil seçiminde Default, optimizasyon, sürüm ve AppConfig.json Args önceliği korunur. IncludeStatistics açıkken profil ana ve sıralanmış CSV/TXT dosyalarına uygulanır. Profil tanımları koşumun Config klasörüne kopyalanır.

| Profil | Alan | İçerik |
| --- | ---: | --- |
| Minimal | 11 | Konsoldaki temel işlem ve getiri metrikleri |
| Standard | 107 | refProje sırasındaki istatistikler |
| Full | 521 | Standard ile birlikte 414 ek SingleTrader alanı |
| Custom | 14 | Etkin seçim. Minimal listesine NetProfit, MaxDrawdown ve ClosedTrades eklenmiştir. |

Custom bağımsız bir listedir. Minimal değişirse Custom kendiliğinden değişmez. CombNo, taranan parametreler, ExecTime(ms), Status ve Message otomatik eklenir. İki EMA parametresiyle Custom çıktısı 20 sütun içerir. ClosedNet.ProfitFactor kapanmış işlemlerin net değerini, ProfitFactor ise raporun brüt değerini verir. Alan değişikliği dosya başlığını değiştirirse yeni koşum için 7a kullanılır. Önceki 533 sütunlu bir taramayı sürdürmek için Full seçilir. Uyumsuz başlıklara satır eklenmez.

OptimizationStatistics profili bir kez çözer. Minimal ve Custom hazır değerleri konsolla aynı okuyuculardan alır ve geniş raporu oluşturmaz. Standard için gerekli hesaplama grupları etkinleşir. Ek rapor alanları ayrıntılı hesaplamaları gerektirebilir. Normal SingleTrader raporları ve optimizasyon ortak bakiye hesabını kullanır. Bakiye uçları, maksimum düşüş ve kâr faktörü için aynı seriler bir geçişte okunur.

## Sonuçlar

- Completed, Skipped ve Error satırları aday sırasında tutulur. Skipped doğrulama nedenini, Error hata mesajını içerir. Hata ayrıntısı OptimizationErrors.log dosyasına gider. ContinueOnError kapalıysa hata kaydından sonra koşum durur. Continue kaydedilmiş hata satırını da geçer. Kayıt hataları koşumu durdurur.
- Results.jsonl devam ve sıralama için dahili kayıt dizinidir. SaveTxt ve SaveCsv ana dosyaları ve Sorted altındaki karşılıklarını yönetir. CSV ayıracı noktalı virgüldür. Ondalık ayıracı noktadır.
- OptimizationConfig.json içinde IncludeStatistics varsayılan olarak true. Ana ve sıralanmış CSV/TXT dosyalarında SingleTrader istatistikleri açılır. SaveReports kapalıyken aday başına ayrı rapor yazılmaz. Konsol, ikili dosyanın metrik seçimi ve sıralama kuralları bağımsızdır.
- Full profilindeki iki parametreli SimpleStrategy örneğinde ilk 111 sütun CombNo, iki EMA parametresi, refProje sırasındaki 107 alan ve ExecTime(ms) şeklindedir. Ardından SingleTrader raporundaki 414 ek alan, ResultFields içinden altı ek değer, Status ve Message gelir. Toplam 533 sütun vardır. Parametre sayısı veya ResultFields değişince toplam değişir. Skipped ve Error satırlarında istatistik hücreleri boş kalır.
- OptimizationStatisticsColumns ilk aday atlandığında da aynı başlığı üretir. SingleTrader raporuna alan eklendiğinde bu liste de güncellenmelidir. GetiriMaxDDPuanYuzde, GetiriMaxDDYuzde(Brut) ve GetiriMaxDDYuzde(Net) sırasıyla GetiriMaxDDPuan, GetiriMaxDD ve GetiriMaxDDNet değerlerini taşır. ProfitFactor rapordaki brüt değerdir. ResultFields içindeki ProfitFactor Full profilinde ClosedNet.ProfitFactor adıyla yazılır. ClosedTrades bir kez yazılır.
- Geniş TXT tarihli OPTIMIZATION RESULTS başlığıyla açılır. Sıralanmış TXT ayrıca sıralama alanını, bar sayısını, tarih aralığını ve süreyi içerir. Sütunlar sağa hizalanır ve aralarına boşluklu dikey çizgi konur. Başlığın üstünde 1360 eşittir, altında 1360 tire vardır. Sabit alan yoksa ana CSV ilk satırda sütun adlarını taşır. Sıralanmış CSV ilk satırında # BarSayisi açıklaması bulunur. Geniş dosyalar UTF-8 BOM ve CRLF kullanır.
- IncludeStatistics false ile yeni koşum kısa biçimde başlar. Auto ve Continue eski kısa koşuma devam ederken ayar true olsa bile kısa biçimi korur. Yeni sütunlar için 7a seçilir. Geniş dosyaya kısa biçimde devam edilmez. Devamda başlık tekrarlanmaz.
- ResultFields için NetProfit, NetReturnPercent, MaxDrawdown, MaxDrawdownPercent, ProfitFactor, WinRate, ClosedTrades, Commission, SharpeRatio, SortinoRatio, RecoveryFactor, FinalCapital ve Sqn kullanılabilir. Net kâr ve düşüş portföyden, ProfitFactor ve WinRate kapanan işlemlerin net özetinden gelir.
- SaveReturnCurves açıkken ReturnCurves.bin dosyasına yalnızca Completed adaylar yazılır. CRV1 imzası ve 32 bit örnek sayısından sonra her kayıtta 64 bit aday numarası, başlangıç sermayesi, net ve brüt getiri tutarları bulunur. Ondalıklı sayılar 64 bit double biçimindedir. ReturnCurveSampleCount varsayılan 512, aralığı 2–4096. Gerçek sayı bar sayısını geçmez. 512 nokta aday başına 8.208 bayt tutar. Dosya diğer sonuçlarla birlikte durum kaydına ve devam kontrolüne dahildir. Etkin örnek sayısı değişirse Auto yeni tarama başlatır. Continue eşleşme ister. Hız öncelikliyse SaveReturnCurves, SaveBinary, SaveReports ve ShowChart kapatılabilir. Grafik çizimini Viewer yapar.
- SaveBinary seçeneği Optimization.stb üretir. OPT1 imzasından sonra önce başlık, sonra her aday için bir kayıt gelir. Her bölüm dört baytlık little-endian uzunluk ve UTF-8 JSON verisinden oluşur. Başarılı adayın tüm Statistics ve Metrics alanları ile günlük, haftalık, aylık ve yıllık performans özetleri bulunur. Yeni OPT1 kayıtlarına en fazla 512 noktadan oluşan NetReturnPercentCurve dizisi eklenir. Tam bar ve işlem listeleri eklenmez. [OptimizationViewer](OptimizationViewer.md) bu seriyi isteğe bağlı okur. Bu dosya normal SingleTrader STB görüntüleyicisinde açılmaz.
- Sorting kuralları ResultFields alanlarından birini, Ascending veya Descending yönünü, Enabled ve TopN değerlerini alır. -1 tüm başarılı sonuçları yazar. Tanımsız metrikler en sona gider. Eşitlikte aday numarası kullanılır. SortEveryN veya SortIntervalSeconds eşiğinden ilkine ulaşılan aday sonunda ve koşum kapanırken dosyalar yenilenir. 0 ilgili eşiği kapatır. Geniş biçimde sıralama için başarılı adayların kısa kayıtları ve satırların bayt konumları tutulur. Tam satırlar ana CSV ve TXT dosyalarından doğrudan kopyalanır. Tüm sonuçları sık sıralamak uzun taramalarda dosya yazımını artırır.

### Performans ölçümü

OptimizationConfig.json içindeki ValidateTrader varsayılan olarak kapalıdır. Açıldığında her tamamlanan aday için TraderValidator.Validate çalışır. Kapalıyken Validation süresi sıfırdır. Strateji parametreleri her iki durumda da kontrol edilir. Bu seçim devam uyumluluğunu değiştirmez.

OptimizationConfig.json içindeki SavePerformanceLog açıkken Current/OptimizationPerformance.csv dosyasına her aday için bir satır eklenir. Süreler milisaniye cinsindendir. Konsoldaki ExecTime değişmez.

- TraderTime, Init ile Terminate arasındaki koşumu ve Terminate içindeki analizi kapsar.
- StatsTime, ResultFields değerlerini ve etkinse seçilen profilin istatistiklerini hazırlama süresidir.
- WriteTime, sonuç satırlarını biçimlendirme, dosyalara yazma, diske aktarma ve durum dosyasını güncelleme süresidir.
- SortTime, sıralama ve sıralanmış dosyaların yenilenme süresidir. Sıralama yapılmadığında sıfırdır. Son adayın süresine kapanış sıralaması da girer. Erken kapanışta ayrı FinalSort satırı son kaydedilen aday numarasını taşır.
- OtherTime, ExecTime içindeki diğer işlemleri kapsar. Parametre hazırlığı, doğrulama ve etkinse aday raporları buraya girer. TotalTime, yuvarlanmamış ExecTime, WriteTime ve SortTime toplamıdır. Konsol, grafik, tanı kaydının kendisi ve başlangıç hazırlıkları dahil değildir.

SavePerformanceLog açıkken Current/OptimizationPhases.csv tamamlanan kombinasyonlar için TraderTime dağılımını kaydeder. Init, FinalizeLists, Validation, Statistics, Performances ve Metrics ayrı ölçülür. RunAndOther kalan süredir ve bar döngüsüyle birlikte stratejinin sonlandırılmasını ve diğer çağrı giderlerini içerir. Statistics, Terminate içinde yapılan temel hesaplamadır. StatsTime buna ek olarak sonuç alanlarının hazırlanmasını ölçer. İki dosya CombNo üzerinden eşleştirilir.

Tanı dosyaları devam kararında kullanılmaz. Auto ve Continue mevcut dosyaya ekler. Ölçüm sonradan açılırsa önceki adaylar için süre üretilmez. Ani kapanışta sonuç kaydedilmiş olsa bile son ölçüm eksik kalabilir. New ile önceki tanı dosyası diğer sonuçlarla birlikte arşivlenir.

## Sonraki çalışmalar

Paralel çalışanlar ve optimizasyon arşivi için görüntüleyici bu sürümde uygulanmadı. Paralel çalışma öncesinde çalışan başına bellek ve gösterge önbelleği ölçülmeli.

## Parametre kararlılığı

[9h], [10g] ve [13g] ekranlarında **Sonuçlar** veya **Karşılaştırma** içindeki **±** düğmesi seçilen adayı açar. **Parametre Kararlılığı** sekmesinde aday numarası da girilebilir. Metrik, iyileşme yönü ve 1–3 adımlık mesafe değiştirilebilir. **En iyi aday** filtreye uyan sonuçlar içinde seçilen yöndeki en iyi merkezi bulur. **CSV indir** merkezi, parametreleri, komşuları, durumları ve farkları kaydeder.

Viewer kaydedilmiş sonuçlarla çalışır. Yeni optimizasyon başlatmaz. Her komşuda tek bir sayısal parametre değişir. Adımlar `Values` listesinin sayısal sırasından veya `Min`, `Max` ve `Step` değerlerinden hesaplanır. Diğer parametreler sabittir. Kategoriler, teyitte seçili modun kullanmadığı eşik ve sınırsız beklemeyi belirten `MaxWaitBars = 0` sayısal adım sayılmaz. Filtre merkez adaylara uygulanır. Komşular için filtre dışında kalan sonuçlara da bakılır.

Ortalama, medyan ve anakütle standart sapması yalnız geçerli komşulardan hesaplanır. Bozulma, merkeze göre kötü yöndeki en büyük farktır. Örneğin yüksek getirinin tercih edildiği bir koşumda merkez %10 ve komşular %9, %8, %11, %4 ise ortalama %8, medyan %8.5 ve en büyük bozulma 6 yüzde puanıdır.

**Sırala** merkez dahil en kötü değeri en iyi olan 10 adayı gösterir. Eşitlikte önce düşük bozulma, ardından küçük aday numarası tercih edilir. En az iki komşu ve tüm beklenen adımların geçerli olması gerekir. Aralığın kenarında daha az komşu bulunabilir. Eksik, yinelenen, atlanan veya hatalı sonuçlar geçerli sayılmaz. Aralık doğrulanamadığında yalnız gözlenen değerler kullanılır ve sıralama kapatılır. Devam eden koşumlarda yeni sonuçlar geldikçe sıralama yenilenmelidir.

Bu analiz aynı veri dönemindeki yerel duyarlılığı ölçer. Örneklem dışı performans ayrıca sınanmalıdır.

`codes` dizininden `node tests/ParameterStability.test.cjs` ile hesaplama testleri çalıştırılabilir. `StabilityUsesSavedGridOnAllOptimizationPages` testi üç Viewer için kayıt ve HTTP okuma akışını denetler.

## Walk-Forward Optimization

[Walk-Forward](WalkForward.md) için [19] etkin SingleTrader optimizasyon planını zaman sıralı eğitim ve sınama dilimlerine uygular. [19b] teyitli tekli, [19c] teyitli çoklu hesapları tarar. Üç akış da paralel çalışmayı ve kesintiden devamı destekler. [19a] tamamlanan kayıtları açar. Strateji karşılaştırması, işlem sırası, korelasyon ve maliyet analizleri [Strategy Comparison Viewer](StrategyComparison.md) belgesindedir.
