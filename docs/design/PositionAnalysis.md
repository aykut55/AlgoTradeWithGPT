# Pozisyon sonrası kâr/zarar ve giriş teyidi

**Uygulanan sürüm · 28 Aralık 2026** · [Ana mimari](README.md) · [refProje’de teyit](refProje/Senaryolar.md#teyit)

## Teyitli SingleTrader

### Koşum arşivi ve raporlar

- [10a] son koşumu açar. [10b] son koşum veya arşiv listesinden seçilen grafiği açar. İki seçenekte de strateji yeniden çalıştırılmaz. Grafik gösterimi ChartConfig ayarına bağlıdır.
- [10c] aynı listeden seçilen koşumun iki hesabı için etkin rapor profilini uygular. Dosyalar `outputs/logs/replay/confirmedTrader/<RunId>/Current/Virtual` ve `Actual` altına yazılır. Önceki raporlar aynı koşumun Archive dizinine taşınır.
- ReportConfig içinde Enabled ve SaveBinary.Enabled açıkken [10] ile eşdeğer CSX koşumu, `outputs/logs/confirmedTrader/Current` altında Virtual.stb, Actual.stb ve Waiting.bin üretir. Bekleme yönü her bar için bir işaretli bayttır. Config.json teyit kurallarını, Run.json koşum kimliğini saklar. Dosyalar Bars.csv ile birlikte yayımlanır. Önceki koşum Archive altına taşınır. Yalnızca CSV ve JSON içeren eski kayıtlar seçim listesine girmez.
- [ConfirmedArchive](../../codes/src/AlgoTrade.Core/Trading/Analysis/ConfirmedArchive.cs) iki STB kaydını ve bekleme yönlerini okur. Sembol, periyot, bar sayısı, bar zamanları ve yön değerleri kontrol edilir. Canlı ve arşiv grafiklerinde aynı ConfirmedSeries yapısı kullanılır.

### Grafik üzerinden rapor alma

[10], [10a] ve [10b] grafiklerinde Reports menüsünden bir profil veya Custom seçilip Uygula düğmesine basıldığında aynı dosya seçimi iki hesap için uygulanır. OHLC görünümü rapor kapsamını değiştirmez. Grafik, hesapları yeniden çalıştırmadan sonuçları `outputs/logs/chart/confirmedTrader/<sembol>/<periyot>/Chart/Current` altındaki Virtual ve Actual klasörlerine yazar. Bir önceki çıktı Archive altına taşınır.

### Report Viewer

[10], [10a] ve [10b] grafiklerinde iki STB kaydı hazırsa sağ araç çubuğunda Pine Editor altında Report Viewer simgesi görünür. Simgeden Sanal hesap veya Gerçek hesap seçilir. Bu seçim OHLC görünümünden bağımsızdır. [9g] aynı Report Viewer uygulamasını açar. Katalog Current ve Archive altındaki tamamlanmış teyitli koşumları doğrudan okur. Açılır listede Teyitli SingleTrader başlığı altında hesap adı, tarih ve koşum kimliği gösterilir. Hesaplar `confirmedTrader/<RunId>/Virtual.stb` ve `confirmedTrader/<RunId>/Actual.stb` adlarıyla listelenir. Ek STB kopyası oluşturulmaz. Üstteki Reports menüsü iki hesaba dosya yazmayı sürdürür.

### Çalışma akışı

[10] Read Data + Confirmed SingleTrader ve [8] → [05_RunConfirmedSingleTrader.csx](../../codes/inputs/scripts/runs/05_RunConfirmedSingleTrader.csx) aynı akışı başlatır. STB gerekmez. CSX, hesapları kurup ConfirmedTrader.Run ile çalıştırır ve tamamlanan çifti ConfirmedChart ile gösterir. AppConfig.json içindeki StrategyConfig normal stratejiyi, TradeParamsConfig hesap kurallarını ve ConfirmedTraderConfig teyit profilini seçer.

[13] ile [Teyitli MultipleTrader](MultipleTrader.md#teyitli-multipletrader) aynı giriş kurallarını sanal bileşke hesabına uygular. [13a]–[13c] kendi koşum dizinini kullanır. [10d]–[10g] yalnızca teyitli SingleTrader optimizasyonu içindir.

[ConfirmedTraderConfig.json](../../codes/inputs/configs/appConfig/ConfirmedTraderConfig.json) içindeki Buy ve Sell bölümlerinde Trigger, LossConfirmationThreshold, ProfitConfirmationThreshold, MaxWaitBars ve MaxWaitMinutes bağımsız seçilir. Eşik birimleri aşağıdaki arşiv analiziyle ortaktır. Her iki yönde Both ile %0,75 ters veya %0,75 lehte hareket aranır. MaxWaitBars ve MaxWaitMinutes sıfır olduğu için sanal pozisyon açık kaldığı sürece teyit beklenir. Args ile seçilen alanlar değiştirilebilir. Menü 12 kendi EntryConfirmationConfig dosyasını okumaya devam eder.

| Eski ad | Geçerli ad | Anlamı |
|---|---|---|
| FavorableOnly | ProfitOnly | Yalnız kâr eşiği |
| AdverseOnly | LossOnly | Yalnız zarar eşiği |
| FirstReached | Both | İlk ulaşılan eşik |
| Favorable | ProfitConfirmationThreshold | Kâr teyidi için pozitif büyüklük |
| Adverse | LossConfirmationThreshold | Zarar teyidi için pozitif büyüklük |

Örneğin yalnız AL tarafında %0,75 zarar beklemek için ConfirmedTraderConfig.Args içinde `{"Buy":{"Trigger":"LossOnly","LossConfirmationThreshold":{"Match":"Any","Rules":[{"Unit":"Percent","Value":0.75}]}}}` kullanılır. Sell kendi profilini korur. Eski JSON adları, Args ve teyitli koşum arşivleri okuma sırasında dönüştürülür. Aynı ayar katmanında eski ve yeni eşik adları birlikte verilirse hata bildirilir.

[ConfirmedTrader](../../codes/src/AlgoTrade.Core/Trading/Analysis/ConfirmedTrader.cs) iki SingleTrader çalıştırır. Sanal hesap seçili stratejiyi çalıştırır. Gerçek hesapta [ConfirmationStrategy](../../codes/src/AlgoTrade.Core/Trading/Strategies/ConfirmationStrategy.cs) SetStrategy ile bağlanır. Her bar önce sanal hesapta işlenir. ConfirmationStrategy.OnStep aynı bardaki sanal pozisyonu okur. Reset ve Init bekleyen hedefi ve sayaçları temizler. Bars.csv içindeki Target stratejinin ürettiği ham hedeftir. Gerçek hesap arşivinde strateji adı ConfirmationStrategy olur. Gerçek hesap bu backtestin teyitli hesabıdır. Borsaya emir iletilmez.

1. Sanal hesaptaki gerçekleşmiş pozisyonun giriş fiyatı esas alınır. Kapanışta açılan pozisyonda ilk ölçüm sonraki bardadır. Açılışta açılan pozisyonda ilk ölçüm aynı barın kapanışındadır.
2. İlk uygun kapanışta tek giriş hedefi üretilir. Gerçek hesap seçilen ExecutionMode ile bu hedefi işler. Zaman ve yön filtreleri, büyüklük, komisyon, TP ve SL kendi merkezi işlem motorunda hesaplanır. Kaynak kapanış veya dönüş komutu bekleyen teyidi iptal eder ve gerçek hesaba FLAT hedefi gönderir.
3. Süre aşımı, reddedilen giriş veya gerçek stop sonrasında aynı sanal işlem için tekrar emir verilmez. Yeni sanal pozisyon yeni bekleme başlatır. Sanal hesap pozisyonunu kendi stratejisine göre izlemeye devam eder.
4. outputs/logs/confirmedTrader/Current altında Config.json, Run.json ve Bars.csv yer alır. Önceki koşum Archive altına taşınır. Bars.csv her barın sanal yönünü, teyit durumunu, hedefini, gerçek yönünü ve iki hesabın brüt K/Z değerlerini içerir.

Entry Confirmation menüsü, FitToScreen (Ultra) düğmesinin solunda yer alır. İki düğme arasında dikey ayraç bulunur. Seçili görünüm menüde işaretlenir ve düğmenin üzerine gelindiğinde gösterilir. Seçim yalnızca fiyat çubuklarını, giriş seviyelerini ve pozisyon etiketini etkiler. Alt paneller ve koşum sonuçları değişmez. Grafik her açıldığında Birlikte seçilir. Menüden yapılan seçim yalnızca açık grafik için geçerlidir.

- Birlikte (varsayılan) gerçek pozisyona öncelik verir. Gerçek pozisyon yokken yalnızca teyit beklenen barlarda sanal yönü gösterir.
- Sanal, sanal pozisyonu girişten çıkışa kadar gösterir. Teyit veya zaman aşımı sanal gösterimi kesmez.
- Gerçek, yalnızca teyitli hesabın açık pozisyonlarını gösterir.
- Kapalı, normal fiyat renklerini kullanır ve pozisyon seviyelerini ve etiketlerini gizler.

OHLC çubuklarında sanal AL açık mavi (#80BFFF), sanal SAT açık lila (#F0B8FF), gerçek AL zümrüt yeşili (#32D583), gerçek SAT mercan (#FF647C), boş durum beyazdır. Yatay çizgi ilgili aşamanın ilk barındaki dip veya tepeyi gösterir. İmleç konumunda aşama yazılır. Birlikte görünümünde bekleme süresi dolduğunda gerçek pozisyon yoksa OHLC beyaza döner. OHLC altında önce Sanal Signals, ardından Gerçek Signals ayrı panellerde aynı +1, 0 ve −1 ölçeğinde pozisyon yönünü gösterir. PnL % ve PnL açık brüt sonucu, Realized PnL % ve Realized PnL birikimli kapanmış brüt sonucu gösterir. Net Return ve Gross Return panelleri birikimli getiriyi tutar ve başlangıç sermayesine göre yüzde olarak gösterir. Brüt getiri açık ve kapanmış brüt sonuçların toplamıdır. Net getiride birikimli komisyon düşülür. Her seri Bars.csv içinde sanal ve gerçek hesaplar için ayrı yer alır. Menü 10’de getiri panellerinin ikinci çizgisi gerçek hesabın getirisidir. Menü 5’teki özsermaye seçeneği korunur. Sanal ve gerçek hesapların PnL %, PnL, Realized PnL % ve Realized PnL değerleri sekiz ayrı panelde gösterilir. Gerçekleşmiş sonuçlar basamaklı çizilir. Net Return ve Gross Return için her tutar ve yüzde panelinde iki hesap birlikte çizilir. Çizgilerin varsayılan kalınlığı 1 pikseldir. Sinyal, K/Z ve getiri panellerinde sanal hesap açık mavi (#80BFFF), gerçek hesap altın sarısı (#FFC857) ile gösterilir. Renk hesabı, sıfır çizgisine göre konum kâr veya zararı gösterir. Teyitli grafiğin yerleşimi ayrı saklanır.

Varsayılan sıralamada en sonda bağımsız Delta Return (TL) histogramı bulunur. Her barda gerçek net getiriden sanal net getiri çıkarılır. Sıfır çizgisinin üstündeki yeşil sütunlar gerçek hesabın önde, altındaki kırmızı sütunlar geride olduğunu gösterir. İki hesap da zarardayken fark pozitif olabilir. Grafik farkı mevcut serilerden hesaplar. Bars.csv dosyasına ek sütun yazılmaz.

### Teyit optimizasyonu · uygulandı

[10d] Auto, [10e] New ve [10f] Continue veriyi yeniden okuyarak [SingleTrader OPT motorunu](Optimization.md) çalıştırır. [10g] ayrı [Confirmed Optimization Viewer](OptimizationViewer.md) açar.

[10] ve OPT aynı sanal hesap kurulumunu ve ConfirmationStrategy karar mantığını kullanır. OPT sanal stratejiyi bir kez çalıştırır. Her barın yönünü, giriş barını, fiyatını, miktarını ve sonraki açılışa bekleyen kapanışı saklar. Her aday kendi gerçek hesabında bu diziyi okur. Sanal hesap sabittir. Teyitli hesapta çıkış ve filtre yönetimi merkezidir.

Zararlı bar sayısı ve az işlem yapan adayların işaretlenmesi öneri aşamasındadır.

## Bekleme süresi · [10] ve [12]

| MaxWaitBars | MaxWaitMinutes | Uygulanan sınır |
|---:|---:|---|
| 12 | 0 | 12 kapanış (varsayılan) |
| 0 | 0 | Süresiz |
| 12 | 10 | 10 dakika |
| 0 | 20 | 20 dakika |

Pozitif dakika değeri bar sayısına göre önceliklidir. İki alan da negatif olamaz. Süre sanal giriş anından ilgili bar kapanışına kadar geçen takvim zamanıdır. Veri boşlukları dahildir. Dakika için periyodu bilinen gün içi veri gerekir. Örneğin 10.00 açılışından itibaren 10 dakika bekleniyorsa 10.10 kapanışı geçerlidir. İlk kapanış 10.15 ise teyit alınmaz. Bar içindeki ara fiyatlar kullanılmaz. Sınır teyit anına uygulanır. Teyitten sonraki emir mevcut gerçekleşme kuralını izler. Süresiz bekleme kaynak kapanışını, yön değişimini veya etkin seans kurallarını kaldırmaz.

## Arşiv analizlerinin kullanımı

[11] ve [12] grupları ana menüde gizlidir. Numaraları ve alt komutları doğrudan girilebilir.

Önce normal SingleTrader koşumundan bir STB v2 arşivi oluşturulur. Mevcut arşivle de çalışılabilir. [Menü](../../codes/AlgoTrade.Console/Program.Analysis.cs) iki analizi birbirinden bağımsız çalıştırır.

| Analiz | Çalıştır | Son grafik | Arşiv seç | Çıktı kökü |
|---|---|---|---|---|
| Pozisyon sonrası zarar | 11 | 11a | 11b | codes/outputs/positionAnalysis |
| Sanal giriş teyidi | 12 | 12a | 12b | codes/outputs/entryConfirmation |

Başarılı koşumda RunOutput önceki Current klasörünü Archive altına taşır. Current içinde Run.json, Config.json, Summary.json ve çevrimdışı Chart.html bulunur. ChartConfig.Enabled ve LightweightCharts.OpenBrowser açıksa tarayıcı başlatılır. Kapalıysa dosya elle açılabilir.

[PositionAnalysis](../../codes/src/AlgoTrade.Core/Trading/Analysis/PositionAnalysis.cs) arşivdeki gerçekleşmiş işlemleri ve OHLC verisini okur. Strateji, SingleTrader ve STB biçimi değişmedi. Filtrede elenen ham sinyaller kaynakta yoktur. Yeni emir gönderilmez.

## Ayarlar

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) altında PositionAnalysisConfig ve EntryConfirmationConfig ilgili dosyayı ve Id değerini seçer. Args seçilen profil üzerine birleştirilir. Diziler tümüyle değiştirilir.

- [PositionAnalysisConfig.json](../../codes/inputs/configs/appConfig/PositionAnalysisConfig.json) ve [EntryConfirmationConfig.json](../../codes/inputs/configs/appConfig/EntryConfirmationConfig.json) için boş ArchiveFile, 9d ile aynı giriş dizinindeki BinaryFileName dosyasını kullanır. Başka bir STB için aynı dizindeki dosyanın adını verin.
- DefaultBasis grafiğin ilk görünümünü Gross veya Net yapar. Logs her tablo için Csv, Txt veya ikisini açar. Boş dizi o tabloyu kapatır.
- Trigger için LossOnly yalnız ters hareketi, ProfitOnly yalnız işlem yönündeki hareketi, Both ikisinden ilkini kabul eder. LossConfirmationThreshold ve ProfitConfirmationThreshold bağımsız kurallardır. Match değeri Any veya All olabilir. Rules dizisindeki her Value pozitiftir. Unit olarak Percent giriş fiyatına göre yüzdeyi, Points puanı, Amount hesap para birimini belirtir. Eşitlik yeterlidir.
- Yalnız %2 ters hareketi beklemek için EntryConfirmationConfig.Args alanına {"Trigger":"LossOnly","MaxWaitBars":12} yazılabilir. Profildeki LossConfirmationThreshold değeri %2 kalır. LONG 100 için 98 ve altı, SHORT 100 için 102 ve üstü ilk uygun kapanıştır. Yön teyidinde varsayılan %1 eşiği LONG 101 ve SHORT 99 olur.
- MaxWaitBars ilk uygun kapanıştan itibaren sayılır. Son izinli kapanışta eşik tutarsa sonraki açılış kullanılabilir. CancelOnSessionEnd açıksa gün içi veride seans günü değişimi veya yapılandırılmış seans sonu beklemeyi keser. Geceyi aşan saat filtresi seans gününe katılır. Gün ve saat filtreleri girişte denetlenir.

## Hesap ve loglar

NextBarOpen giriş barını kapsar ve açılışta çıkılan barı dışarıda bırakır. CurrentBarClose girişinden sonra ölçüm bir sonraki barda başlar. Kapanışta çıkış gözleme dahildir. HighLow çıkışında o barın kapanışı hesaba katılmaz. Açık işlemler tablolarda bulunur ve kapalı toplamlarına girmez.

Brüt açık K/Z = (kapanış − giriş) × yön × miktar. LONG yönü +1 ve SHORT yönü −1 olur. Miktar çarpanı içerir. Net açık K/Z yalnız ödenmiş giriş komisyonunu düşer. Yüzdenin paydası giriş fiyatı × miktardır. Gerçekleşen nette çıkış komisyonu da düşülür.

- Trades her işlem için en kötü kapanışı, ilk zarar ve toparlanma barını, toplam ve en uzun zararı, işlem içi fiyat uçlarından brüt MAE ve MFE değerlerini kaydeder.
- LossEpisodes brüt ve net her kesintisiz zarar dönemini ayrı yazar. Sıfır ve üzeri kapanış seriyi bitirir. Gözlem sonuna kadar toparlanma yoksa ilgili alan boş kalır. Süre zararlı kapanış sayısı × nominal bar dakikasıdır. Günlük ve daha uzun periyotlarda dakika üretilmez. Bar içi kesin süre bilinmez.
- Bars gözlenen kapanışlardaki brüt ve net değerleri ve seri uzunluklarını verir. Decisions aynı gözlemlere bekleme durumunu, teyidi ve gecikmeli K/Z değerlerini ekler. Comparison kaynak işlemi ve senaryoyu yan yana verir. CSV ayracı noktalı virgüldür. Zamanlar kaynak bar etiketleridir.
- Chart.html işlem numarası, yön ve teyit durumuyla gezilir. OHLC, yön, para, yüzde, ardışık zarar ve bar tablosu aynı gözlemi izler. Tıklama imleci sabitler, ok tuşları gezdirir, Esc bırakır. Durum filtresi işlem listesini daraltır. Üst özet seçilen yönün tüm kapalı işlemlerini kapsar.

## Sanal hesabın sınırları

[VirtualEntry](../../codes/src/AlgoTrade.Core/Trading/Analysis/VirtualEntry.cs) ilk giriş fiyatından itibaren yönlü brüt hareketi izler. Kapanışta teyit edilen giriş izleyen açılışta simüle edilir. Arşivdeki kayma ve giriş komisyonu uygulanır. Kaynak işlem o açılışta kapanıyorsa bekleyen emir iptal olur. İşlem dönünce yeni sanal pozisyon başlar. Teyitsiz kapalı işlemlerin senaryo getirisi sıfırdır.

Bu karşılaştırmada miktar ve çıkış fiyatı kaynak işlemden alınır. TP, SL, özsermaye, strateji ve yeni çıkış sinyalleri gecikmeli pozisyona göre yeniden hesaplanmaz. Yalnızca girilen işlemlerin karşılaştırması ile tüm kaynak işlemlerinin karşılaştırması ayrı okunmalıdır. Zararlı bar sayısı geç girişte pozisyon süresi kısaldığı için de düşebilir.

## Doğrulama

### Gerçek arşivden ilk ölçüm

Yerel SingleTrader.stb · 28.12.2026 21:36:56 · VIP-X030-T · 5 dk · SimpleStrategy EMA 20/50 · NextBarOpen · 567.983 bar. SHA-256 değeri acb65b7c4d81e76222ce1ec77e52fcc9c69f0521769e306c2dc18a37d4a14c73. Özet 10.194 kapanmış işlemi kapsar. Son açık işlem hariçtir. Giriş ve çıkış fiyatlarının ilgili açılışla eşleştiği kontrol edildi.

| Ölçüm | Long | Short | Toplam | Oran |
|---|---:|---:|---:|---:|
| Kapalı işlem | 5.097 | 5.097 | 10.194 | %100 |
| İlk kapanışta fiyat aleyhte | 2.428 | 2.473 | 4.901 | %48,08 |
| İlk kapanışta giriş komisyonu dahil zarar | 4.267 | 4.206 | 8.473 | %83,12 |
| En az bir kapanışta fiyat aleyhte | 4.632 | 4.645 | 9.277 | %91,00 |
| En az bir kapanışta giriş komisyonu dahil zarar | 4.950 | 4.941 | 9.891 | %97,03 |

İlk kapanışı brüt ekside olan 4.901 işlemin 3.135'i çıkıştan önce en az bir kapanışta giriş fiyatına döndü veya lehine geçti. 1.766'sında böyle bir kapanış görülmedi. Bu sayı nihai kazanç sayısını ifade etmez. Bir kez brüt zarara girip sonunda net kârla kapanan toplam 1.580 işlem var.

| Örnek | Long #7381 | Short #10032 |
|---|---:|---:|
| Gün | 06.12.2022 | 14.09.2026 |
| Giriş → çıkış | 5.378,75 → 5.407,00 | 17.660 → 17.644 |
| İlk kapanışta brüt K/Z | −127,50 TL | −340 TL |
| En kötü brüt kapanış | −237,50 TL (%−0,442) | −350 TL (%−0,198) |
| Bar içinde en kötü brüt değer | −312,50 TL | −580 TL |
| Zararlı kapanış / gözlem | 7 / 70 | 6 / 60 |
| Zararlı barların nominal süresi | 35 dk | 30 dk |
| En uzun kesintisiz zarar | 6 bar · 30 dk | 3 bar · 15 dk |
| Gerçekleşen net | +242,50 TL | +120 TL |

#7381 ilk bar kapanışında zararda, ikinci kapanışta kârda. Daha sonra 11:10–11:35 etiketli altı bar tekrar zararda. Yalnızca ilk toparlanmayı izlemek ikinci dönemi kaçırır.

### Aynı arşivde teyit

12 bar bekleme ve seans sonunda iptal ile %2 ters hareketi bekleyen 13 işlem bulundu. Dördü LONG, dokuzu SHORT. Bu 13 işlemin toplam brüt zararlı kapanış sayısı 377’den 53’e, net sonucu −5.517,50 TL’den −1.327,50 TL’ye değişti. Geri kalan 10.181 işleme girilmedi. %1 yön teyidi de açıldığında 492 ek işlem geldi. İki eşikle girilen 505 işlemin kaynak neti +221.475 TL, gecikmeli neti +327,50 TL oldu. Bu sonuçlar yalnızca belirtilen arşive aittir.

## Sonraki çalışmalar

Eşik ve süre optimizasyonu, ham sinyal kaynağı ve gecikmeli işlem için bağımsız TP/SL hesabı henüz uygulanmadı. Eşik değerlendirmesi [AnalysisSettings.Evaluate](../../codes/src/AlgoTrade.Core/Trading/Analysis/AnalysisSettings.cs) içinde dosya ve grafik işlemlerinden ayrıdır.
