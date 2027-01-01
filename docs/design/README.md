# AlgoTrade mimarisi

[Pine Script](PineScript.md) yerel grafik verisiyle tarayıcıda çalışan PineTS işçisini ve çizim sınırlarını açıklar.

[Gösterge karşılaştırması](IndicatorComparison.md) ve [yerleşik parametreler](IndicatorParameters.md) paketler ile incelenen kaynakları ayırır. [CSX araçları](ScriptTools.md) yedi aşamalı koşumu, tanılamayı, bileşke örneklerini ve Replay işlemlerini açıklar.

[Harici gösterge testleri](ExternalIndicators.md) [20] ve [8] üzerinden dört C# paketini aynı örnek seriyle doğrular.

[Strategy Comparison Viewer](StrategyComparison.md) [9n] ve Report Viewer üzerinden kayıtlı STB hesaplarını karşılaştırır. Benchmark Comparison bölümünde tek hesap, BIST 100, BIST 30 ve al-tut da karşılaştırılabilir.

[PortfolioTrader](PortfolioTrader.md) farklı sembol ve periyotlarda çalışan SingleTrader ve MultipleTrader hesaplarını ortak sermayeyle yürütür.

[Query ve Query Scanner](Query.md) için çalışma modları, CSX profilleri, tarama ve Viewer ayrı belgelenmiştir.

[Çevrimdışı Replay listeleri](ReplayPlaylist.md) · [ReplaySignalStrategy ve sinyal aktarımı](ReplaySignalStrategy.md) · [CSharpBridge kullanımı ve mimarisi](CSharpBridge.md)

[Kalıcı regresyon testleri](MarketRegression.md) · [Menü 5 kod akışı](Aykut-05.md) · [Yapılacaklar](TODO.md) · [Query yol haritası](QueryRoadmap.md) · [Strategy Scanner ve Viewer](StrategyScanner.md) · [İşlem motoru kararları](Trader.md) · [MultipleTrader çalışma akışı](MultipleTrader.md) · [refProje kaynak haritası](refProje/README.md) · [Pozisyon analizi ve giriş teyidi](PositionAnalysis.md)

[Çözüm](../../codes/AlgoTrade.sln) dört uygulama, iki .NET 10 kütüphanesi ve AlgoTrade.Tests test projesinden oluşur. Aşağıdaki oklar proje bağımlılıklarını gösterir.

```mermaid
flowchart LR
    Bridge[AlgoTrade.Bridge] --> Console[AlgoTrade.Console]
    Console --> Core[AlgoTrade.Core]
    Console --> Charts[AlgoTrade.LightweightCharts]
    Charts --> Core
    WinForms[AlgoTrade.WinForms] --> Core
    Console -.->|9g / 9h / 9n / V| Viewer
    Viewer --> Opt[(Optimizasyon kayıtları)]
    Viewer --> Core
    Viewer[AlgoTrade.ReportViewer] --> STB[(STB v2 / TXT / CSV)]
```

| Bileşen | Bugünkü sorumluluğu |
| --- | --- |
| [Bridge / BridgeHost.cs](../../codes/AlgoTrade.Bridge/BridgeHost.cs) | Yeni çalışma dizininde kayıtlı CSX veya harici program çağrısı için oturum kurar. Konsol iş akışını ve Core içindeki [CSharpBridge](CSharpBridge.md) sınıfını kullanır. |
| [Console / Program.cs](../../codes/AlgoTrade.Console/Program.cs) | Log hedeflerini kaydeder, bir AlgoTrader oluşturur ve kapanışı yönetir. |
| [LightweightCharts](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs) | Bellekteki serileri tarayıcıya sunar. Mum grafiği, gösterge panelleri ve çizimler burada yönetilir. |
| [WinForms / Program.Main](../../codes/AlgoTrade.WinForms/Program.cs) | Form1 penceresini açar. Henüz AlgoTrader veya loglama kullanmıyor. |
| [Core / Trading / AlgoTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) | Tek dosya okur, dizin tarama API’sini sağlar ve yüklenen verileri `Bars` ve `Metadata` üzerinden sunar. Seçili stratejinin yüklenmesini ve trader yaşam döngüsünü yönetir. |
| [Core / Trading / Traders / Trader](../../codes/src/AlgoTrade.Core/Trading/Traders/Trader.cs) | Ortak Data, Init(), Run(int barIndex, bool isFirstBar, bool isLastBar) ve Terminate() üyelerini tanımlar. |
| [Core / Trading / Traders / SingleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) | Kendi [pozisyonunu](../../codes/src/AlgoTrade.Core/Trading/Traders/Position.cs) tutar. Bar geçmişini [TraderLists](TraderLists.md) içinde saklar ve seçili işlem zamanında pozisyonu simüle eder. Açık işlemi ve kapanan işlemleri [TradeHistory](../../codes/src/AlgoTrade.Core/Trading/Traders/TradeHistory.cs) içinde tutar. ValidateTrader açıksa son barda [TraderValidator](Trader.md#koşum-doğrulaması) ile hesapları doğrular. |
| [TradeFilter](Trader.md#işlem-filtreleri) | SingleTrader yeni girişleri gerçekleşme saatinde denetler. Strateji ek kısıt koyabilir. Seans sonunda kapatma bağımsızdır. |
| [TakeProfitStopLoss](Trader.md#otomatik-kâr-al-ve-zarar-kes) | Sabit kâr al ve zarar kes, izleyen stop ve seviyeli çıkış kurallarını değerlendirir. Emirleri SingleTrader gerçekleştirir. |
| [SingleTrader sonuçları](Trader.md#koşum-sonu-analizi) | Strateji sonlandıktan sonra Statistics kapanan işlemleri All/Long/Short için brüt ve net olarak, Performances işlem ve dönem sonuçlarını, Metrics portföy getirisini ve riski hesaplar. |
| [Core / Data / DataDirectoryScanner](../../codes/src/AlgoTrade.Core/Data/DataDirectoryScanner.cs) | Verilen dizinleri tarar. Dosya listelerini ayar adına göre saklar. |
| [Core / Logging / LogManager](../../codes/src/AlgoTrade.Core/Logging/LogManager.cs) | Log kayıtlarını etkin hedeflere dağıtır ve kapanışta hedefleri kapatır. |
| [Core / Timer / TimeManager](../../codes/src/AlgoTrade.Core/Timer/TimeManager.cs) | Adlandırılmış kronometreleri yönetir. Süreleri milisaniye cinsinden verir. |

[Çoklu ZigZag analizi](ZigZag.md) bağımsız CSX ile PriceAction göstergesini kullanır ve her profil için ayrı sütun içeren TXT ve CSV üretir. Yeni ZigZag hesaplarında aynı bar teyidi için açılış veya kapanış iki ucun sırasını doğrulamalıdır. Kayıtlı olaylar korunur. Grafik ve seçili dışa aktarımlar aynı ZigZagQuality hesabını kullanır. Kalite filtreleri koşumun ham dönüşlerini korur. ZigZagTrend, seçilen bar kapanışında teyit edilmiş dönüşlerden profil bazında piyasa yapısını hesaplar. ZigZagStatistics profil istatistiklerini ve erken teyitleri, ZigZagReversals ise seçilen kapanışa kadarki tamamlayıcı yöntemleri hesaplar. Her iki rapor grafik düğmesinden istendiğinde hazırlanır. ZigZagOverview, seçili kapanışın trendini, yeni teyitleri ve dönüş analizini birleştirir.

## Konsol menüsü

[CSX koşum scriptleri, menü eşlemesi ve test planı](RunScripts.md)

[Program.cs](../../codes/AlgoTrade.Console/Program.cs) logları, AppConfig ve AlgoTrader nesnesini hazırlar. Başlangıç mesajını yeşil yazar. Tek seferlik çalışmayı veya menü döngüsünü seçer. RunMenu içindeki switch her seçimin hangi işlemleri hangi sırayla başlattığını gösterir.

- [MenuManager](../../codes/AlgoTrade.Console/MenuManager.cs) yalnızca menüyü çizer, geri sayımı ve klavye girişini yönetir, seçimi döndürür. Uygulama nesnelerine erişmez.
- [Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs) aynı Program sınıfının veriyle ilgili bölümüdür. AlgoTrader üzerinden tekli ve çoklu okumaları, konsol olaylarını ve veri kullanım örneklerini içerir.
- [ChartManager](../../codes/AlgoTrade.Console/ChartManager.cs) sağlayıcı seçimi, veri aktarımı ve grafik gösterimini üstlenir. Grafik bağımlılığı Core projesine taşınmaz.

- Etkileşimli açılışta AppSettings.MenuTimeoutSeconds varsayılan 5 saniyedir. 0 süre sınırını kaldırır. T duraklatır veya devam ettirir. Yazmaya başlayınca sayaç durur. İlk süre dolduğunda veya boş Enter ile 5 seçilir. Menüye dönüşte tekrar sayım yapılmaz. Ana menüde Esc doğrudan çıkar. Q veya 0 girip Enter ile de çıkılabilir. Alt menülerde Esc bir önceki seviyeye döner.
- [2] ve [5] SingleTrader koşumlarında ana serinin ilerlemesi AppSettings.SingleTraderProgressEveryPercent aralığıyla gösterilir. Varsayılan %5’tir. Son bar %100 olarak yazılır. Optimizasyon ve arka plandaki ek periyotlar bu çıktıyı kullanmaz.
- 1 seçili ReadMode ile veri yükler. 2 ve 5 mevcut SingleTrader sayısını AppSettings.SingleTraderCount değerine tamamlar. Her trader için [işlem parametreleri](Trader.md#işlem-parametreleri) etkin sembolün profilinden kopyalanır. 3 ve 6 seçilen [MultipleTrader](MultipleTrader.md) grubunu bağımsız çalıştırır. 2 veri yoksa önce okur, varsa bellekteki seriyi kullanır. 3 mevcut veriyi kullanır. 5 ve 6 önce veriyi okur. Grafikler etkinse 5 tekli grafiği, 3 ve 6 tamamlanan grubun ana hesap grafiğini ve ortak Signals panelini açar. 2 ve 5 için ConfigureSingleTraders, 3 ve 6 için ConfigureMultipleTrader çağrılır. Reset, Init, Run ve Terminate sırası korunur. Yalnızca etkin nesnelere bar iletilir. SingleTrader, AppSettings.StrategyFile ile seçilen CSX stratejisini çalıştırır. Yeniden oluşturulan nesneler TraderManager'da kapanışa kadar tutulur.
- 9a grafik açıksa bellekteki veriyi kullanır. 4, 4a ve 4b veri yoksa önce okur ve bellekteki etkin seriyle [SingleTrader optimizasyonunu](Optimization.md) çalıştırır. 7, 7a ve 7b önce veriyi okur. Her grupta sırasıyla Auto, New ve Continue uygulanır. 8, [script seçim menüsünü](RunScripts.md) açar. Otomatik koşumda ScriptConfig.File kullanılır. 9, [ZigZag Analysis](ZigZag.md) scriptini doğrudan çalıştırır. 9i, kayıtlı ZigZag grafiklerini ZZB veya eski CSV dosyalarından açar. 9j seçilen [MultipleTrader grup arşivini](MultipleTrader.md#grup-arşivi-ve-yeniden-açma), 9k son grup arşivini açar. 9l seçilen grubun raporlarını yeniden yazar. Bu işlemlerde stratejiler yeniden çalıştırılmaz. 9b ve 9c henüz uygulanmadığına ilişkin bilgi verir.
- [8] içindeki [07 ve 08 betikleri](RunScripts.md#teyitli-optimizasyon-betikleri) tekli ve çoklu teyit optimizasyonlarının menüyle aynı devam kayıtlarını kullanır.
- 10, [05 koşum scripti](RunScripts.md#teyitli-koşum) üzerinden [Teyitli SingleTrader](PositionAnalysis.md#teyitli-singletrader) koşumunu başlatır. 10a son grafiği, 10b seçilen arşiv grafiğini açar. 10c seçilen koşumun sanal ve gerçek hesap raporlarını ayrı yazar.
- 13, [06 koşum scripti](RunScripts.md#teyitli-koşum) ile [Teyitli MultipleTrader](MultipleTrader.md#teyitli-multipletrader) çalıştırır. 13a son grafiği, 13b seçilen arşivi açar. 13c grup ve hesap raporlarını yeniden üretir.
- 13d, 13e ve 13f [Confirmed MultipleTrader Optimization](Optimization.md#confirmed-multipletrader-optimization) için sırasıyla Auto, New ve Continue seçer. 13g veya bu tarama sırasında V, çoklu teyit sonuçlarını açar.
- Ana menüde gizlenen 11 ve 12 gruplarına numarayla erişilebilir. 11 ve 12, [pozisyon ve giriş teyidi analizlerini](PositionAnalysis.md) SingleTrader arşivi üzerinden çalıştırır. 11a ve 12a son grafiği, 11b ve 12b seçilen arşiv grafiğini açar.
- Menüde veri yeniden okumaya veya kapanışa kadar saklanır. Tek seferlik çalışmada RunOnce sonunda temizlenir. AppSettings.RunMode için Interactive (varsayılan) menüyü gösterir. Automatic menüyü atlar. ScriptConfig.RunOnAutomatic açıksa veri okuma dahil tüm adımları script belirler. Bu seçenek kapalıysa veri bir kez okunur. OptimizationConfig ile çözülen RunOnAutomatic açıksa optimizasyonu çalıştırır. Kapalıysa strateji çalıştırmadan etkin grafiği gösterir. Çalışma ve grafik ayarları yalnızca AppConfig.json üzerinden seçilir. Yönlendirilmiş girişte seçimler satır satır okunur, sayaç yoktur.

## Verileri grafikte gösterme

`codes` dizininde `dotnet run --project AlgoTrade.Console` çalıştırılır. Script dışındaki varsayılan veri okuma akışında `AppSettings.ChartConfig.Enabled` değeri `0` ise veriler okunur ve grafik açılmaz. `1` ise başarılı okumanın ardından `Provider` ile seçilen grafik açılır. `SingleData` ve `SingleSymbolSinglePeriod` için CSV başlığındaki tek periyot seçilir. Çoklu sembol modlarında `DefaultSymbol` ile aktif sembol seçilir. `MultiSymbolSinglePeriod` için tek periyot `"Period": "05"` biçiminde yazılır. Eski tek elemanlı Periods dizisi de okunur. İki alan birlikte kullanılamaz. Birden fazla periyot varsa `DefaultPeriod` başlangıç periyodunu belirler. Seçimler ilgili listelerde bulunmalıdır. Belirtilmeyen seçim için listenin ilk öğesi kullanılır. Grafik ve SingleTrader aynı seriyle başlar. Grafikte daha sonra yapılan seçim henüz analizi tetiklemez. Grafik her sembol için bellekteki periyot listesini alır. 12 standart periyot her zaman görünür. Yalnızca seçili sembolde verisi bulunanlar etkinleşir. Standart liste dışındaki yüklü periyotlar da eklenir.

- ChartConfig.json içindeki `Charts` altında her grafik motoru için ayrı bir ayar bölümü bulunur. Yalnızca `LightweightCharts` uygulanmıştır. `DearImGuiBundleDataPlotter` ve `DearPyGuiDataPlotter` gelecekteki ayarlar için ayrılmıştır. Grafik etkinse desteklenmeyen bir motor seçildiğinde hata bildirilir.
- OHLC yanındaki **Filigran** düğmesi fiyat panelinin ortasındaki yarı saydam sembol ve periyot bilgisini açıp kapatır. Başlangıç görünürlüğünü ChartConfig.json içindeki LightweightCharts profilinin `ShowWatermark` alanı belirler. `0` gizli, `1` görünür anlamına gelir. Düğme her zaman görünür. Periyot değiştiğinde filigran güncellenir.
- Kullanıcı girişi beklemeyen testler için `RunMode` değerini `Automatic`, `ChartConfig.Enabled` değerini `0` yap.
- ChartConfig.json içindeki LightweightCharts profilinin `OpenBrowser` alanı varsayılan olarak 1 değerini alır. Grafik etkin ve bu ayar 0 olduğunda tarayıcı açılmadan sunucu başlatılır ve adres konsola yazılır. Enter ile sunucu durdurulur. Interactive modunda grafik açıkken konsolda Enter veya Esc grafiği kapatır, Q çıkış ister. Bekleyen raporların yazımı tamamlanır. Grafik açık kaldıysa hatırlatma raporların sonunda tekrarlanır. Automatic modunda örnek işlemler tamamlanır, veriler temizlenir ve uygulama kapanır.
- Sunucu yalnızca 127.0.0.1 üzerinde çalışır. Önce 18765 portu denenir. Doluysa işletim sistemi başka bir port seçer. Çizimler tarayıcının yerel deposunda sembol ve periyoda göre ayrılır. Port veya tarayıcı profili değişirse kayıtlı çizimlere aynı depodan erişilemez.
- [ChartFrame](../../codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs) bellekteki barları kopya liste oluşturmadan okur. `/bars` üzerinden istenen serinin zamanı, OHLC, lot ve hacmi yedi sütun halinde aktarılır. Analizle eşleşen seriye on bir sonuç sütunu ve ardından `GetPlotIndicators()` ile bildirilen her gösterge ve PlotSeries ile bildirilen her çizim için birer sütun eklenir. Periyot değiştirilirken CSV tekrar okunmaz.
- Menüde 5 seçildiğinde ilk SingleTrader sonuçları ChartManager.SetAnalysis ile bağlanır. Kaynak veri zayıf referansla izlenir. Yalnızca aynı LoadedStockData nesnesi için sonuç aktarılır. Renko görünümünde ve analiz edilmeyen serilerde pozisyon renkleri, işlem çizgileri ve sonuç panelleri gizlenir.
- Sol alt sayaç toplam bar sayısını, sıfır tabanlı ilk ve son indeksi, kaydırılabilir mesafenin yüzdesini ve görünür bar sayısını gösterir. İki uç da sayılır. Tüm veri ekrandaysa ilerleme sıfırdır. Gruplama katsayısı sayacın üzerine gelince görünür.
- ChartConfig.json içindeki PanelLayout.Default panel ağırlığını, piksel cinsinden minimum yüksekliği ve görünürlüğü belirler. Overrides içinde Panel adına göre yalnızca değişen alanlar yazılır. OHLC daima açıktır. Analiz görünümünde teknik göstergeler açıkça seçilmedikçe gizli başlar. Örneğin `{ "Panel": "TotalCommission", "Visible": false }` komisyon panelini gizler.
- VerticalScrollEnabled açıkken başlangıç yüksekliği, Default.MinHeight ile panelin Default değerine göre ağırlık oranının çarpımıdır. Her panel en az kendi MinHeight değeriyle açılır. Sağdaki kaydırma çubuğu veya Shift ve fare tekerleği ile paneller arasında gezinilir. Kapalıyken paneller HeightWeight oranında ekrana sığdırılır. Araç çubuğu ve alt sayaç yerinde kalır.
- GetPlotSeries ile bildirilen ek grafik serileri, gösterge sütunlarından sonra bildirim sırasıyla aktarılır. Panel ve seri adları ilgili sembol ve periyodun kataloğundan okunur. Özel paneller StrategyIndicators yükseklik kuralını kullanır. Parametreler GetParameters ile bildirilir. SimpleStrategy varsayılan olarak kalır. AppConfig.json içinde StrategyConfig.Id alanına SuperTrendStrategy yazılırsa periyot ve çarpanla çalışan ikinci strateji seçilir. SuperTrend çizgisi ile yön serisi ayrı panellerde gösterilir.
- Panels menüsü OHLC'yi korur. Default, PanelLayout ayarlarını geri getirir. Signals, PnL, Realized PnL, Net Return, Gross Return ve Total Commission seçenekleri analiz sırasındaki ilgili satıra kadar yüzde satırlarını da açar. SingleTrader görünümünde Full işlem sonuçlarını, strateji göstergelerini ve katalogdan eklenmiş C# göstergelerinin alt panellerini açar. Kendi alt paneline eklenen göstergeler Panels listesinde parametreleriyle görünür. Panels kutusu panelin açık olduğunu gösterir. Göz düğmesi yalnızca göstergeyi gizler ve panelin işaretini değiştirmez. Panels üzerinden kapatılıp açılan panelde göstergelerin gizlilik durumu korunur. Alt paneli silmek menü satırını da kaldırır ve OHLC kopyasını korur. Yalnızca OHLC üzerine eklenen gösterge için alt panel kaydı açılmaz. Göstergeler → Grafiğe eklenenler bölümünden kaldırılan kayıt Panels listesinden de çıkar. Tümünü seç kutusu ve ayrı panel kutuları ile özel kombinasyonlar oluşturulur. Her seçim grafiği anında günceller. Menü başka bir seçim için açık kalır. Ekrana sığdır kutusu seçili panelleri kaydırmadan gösterir. Başlangıçta VerticalScrollEnabled kapalıysa işaretlidir. Hazır veya özel panel seçimi bu kutuyu değiştirmez.
- Strategy Mode, canlı çoklu periyot grafiğinde stratejisi bulunan sembolde Panels düğmesinin solundadır. ChartConfig.json içindeki StrategyExecution.Mode başlangıçta OnDemand seçer. DefaultOnly yalnızca varsayılan sonucu gösterir. OnDemand ilk seçimde, Manual düğmeyle çalıştırır. SelectedPeriods işaretlenenleri tek düğmeyle, AllPeriods tümünü sırayla çalıştırır. Varsayılan periyot zaten hazırdır. Toplu modlar sonuçları bellekte tutar. Diğer modlarda CacheResults tercihi geçerlidir.
- ShowPeriodStatus açıksa gri nokta henüz hesaplanmamış, mavi sırada, sarı çalışıyor, yeşil hazır, kırmızı hata anlamına gelir. Önbelleği temizle bekleyen koşumları iptal eder. İlk koşum dosyası korunur.
- Çizimler kutusunun solundaki saat düğmesinde gösterilen Son güncelleme, görüntülenen verinin veya strateji sonucunun tarayıcıya son yüklenme zamanıdır. Yerel saatle gösterilir. Pan, zoom, dikey kaydırma, başarısız istekler ve başka periyotların arka planda tamamlanması bu zamanı değiştirmez.
- Pan Step adı seçim kutusunun üzerine gelince görünür. Pan Step üst araç çubuğunun ve grafik içindeki gezinme düğmelerinin sağ ve sol oklarını yönetir. VisibleScreenWidth görünür bar sayısı kadar kaydırır. Son mumu sağa hizala düğmesi yakınlaştırmayı koruyarak tüm panellerde sağ boşluğu kaldırır. Sol alttaki tarih kısayolları son barı esas alır. Düğmenin yazısı kayıtlı süreyi uygular, ok süre seçimini açar. Saat (1–24), gün (1–30), hafta (1–12), ay (1–12) ve yıl (1–20) listelerinin her biri özel değer de kabul eder. Gün seçimi veri olan günleri sayar. Saat ve hafta geçen süreyi, ay ve yıl takvim aralığını kullanır. Bu sene son barın yıl başından itibaren veriyi gösterir. Tümü ve Full Data aynı komutu çalıştırır. Takvim mevcut tarihe git seçicisini açar. Full Data solundaki FitToScreen (Ultra) düğmesi View / Range menüsündeki aynı seçimi uygular. Full Data tüm veriyi gösterir. Yanındaki dönüş oku önceki zaman aralığını, sağ boşluğu, gruplamayı ve elle ayarlanmış fiyat ölçeklerini geri yükler. Yeniden Full Data seçilirse ilk kayıt korunur. Veri yenilendiğinde veya View / Range menüsünden farklı bir görünüm seçildiğinde kayıt temizlenir. Alt kaydırıcı ve indeks bilgisi ekranda görünen ilk ve son mumun ham bar sınırlarını izler. Kaydırıcının ortasından sürüklerken gruplama korunur. Büyüteç düğmesi ekran merkezindeki barı koruyarak ViewRange açılış genişliğine döner. Gruplanmış mumlarda merkez, mumun temsil ettiği ham bar aralığından bulunur. Dikey ortalama düğmesi yalnızca OHLC fiyat ölçeğini kaydırır ve görünür son kapanışı fiyat alanının ortasına getirir. Hazır adımlar 10, 50, 100, 500 ve 1000 bardır. UserDefined pozitif tam sayı alır ve 100 ile başlar. Sınırlarda kaydırma durur ve pencere genişliği korunur.
- Tarih alanının solundaki View / Range menüsü hazır seçimlerde hemen, First N Data, Last N Data ve Range için Uygula düğmesi veya Enter ile ortak zaman eksenini, alt kaydırıcıyı ve otomatik fiyat ölçeklerini günceller. Range başlangıç indeksi sıfır tabanlıdır. Bar sayısı pozitif tam sayı olmalıdır. Boş veya geçersiz değerler mevcut görünümü değiştirmez. Görünümü sıfırla son uygulanan seçimi aynı veri üzerinde tekrarlar. Default seçimi ilk açılıştaki bar sayısıyla son bara döner.
- ChartConfig.json içindeki LightweightCharts profilinde ViewRange.Mode menü etiketiyle birebir eşleşir. Seçenekler `Default`, `FitToScreen (Normal)`, `FitToScreen (Wide)`, `FitToScreen (Ultra)`, `Full Data`, `Last N Data`, `First N Data` ve `Range`. Veri yüklenince seçim uygulanır. Bar genişlikleri piksel cinsindendir. LastN ve FirstN ayrı tutulur. RangeCount sıfırsa RangeStart konumundan son bara kadar gösterilir.
- **Bar Kopyala** düğmesi Aralık Analizi’nin sağındadır. Tek bar veya iki sınır dahil bir aralık seçilir. Aralık Analizi ile Bar Kopyala arasında geçişte mevcut sınırlar korunur. Tek bar, Aralık Analizi’ne geçerken başlangıç olur. Seçim çizgisi kaynak bar numarasını ve zamanı gösterir. Bar numaralarında binlik ayırıcı kullanılmaz (örneğin #567254). Grafiklerde ondalık ayırıcı noktadır (örneğin 0.55). Seçim sırasında OHLC bilgileri imlecin gösterdiği barı, tek bar seçimi tamamlanınca seçili barı izler. Seçim değişince önceki tablo önizlemesi kaldırılır. Her kaynak bar için zaman, fiyat, hacim, lot, değişim ve varsa pozisyon bilgilerine görünür panel ve gösterge serileri eklenir. Kopyalanan Tablo önizlemesi 50 satırlık sayfalar gösterir. Tek bar modundaki Tıklayınca otomatik kopyala kutusu başlangıçta kapalıdır. Açıldığında grafikteki bir muma tıklamak seçili pano biçimiyle kopyalama yapar. Aralık modunda ve panel kapalıyken otomatik kopyalama yapılmaz. Tek bar kopyalandığında tablonun altında BarNo ile Change% arasındaki 11 alan ayrıca alt alta gösterilir. Satırları Kopyala yalnızca bu alanları hizalı metin olarak panoya yazar. Temizle, seçimi, bar bilgilerini ve tablo önizlemesinin tüm sayfalarını kaldırır. Sistem panosundaki veri korunur. Panoya tüm seçim hizalı metin veya sekmeli Excel tablosu olarak yazılır. Ondalık ayırıcı noktadır. Hizalı metinde başlık üstünde eşittir, altında tire çizgisi bulunur. İlk 11 sütun SingleTrader bar raporunun sırasını ve asgari genişliklerini kullanır. Tarih yyyy.MM.dd, saat HH:mm:ss biçimindedir. Change ve Change% önceki kapanışı baz alır. İlk barda bu iki hücre boş kalır. Yüzdeler ve parasal sonuçlar iki ondalık basamakla gösterilir. Sembol ve periyot sonda yer alır. Strateji ve elle eklenen gösterge değerleri üç basamakla, daha hassas enstrümanlarda fiyat hassasiyetiyle gösterilir.
- **Aralık Analizi** sağ panelinde iki bar seçilir. Başlangıç ve bitiş çizgileri sürüklenebilir veya odaklandığında sağ ve sol oklarla ayarlanabilir. İki sınır tutamacı OHLC bölümünün ortasında hizalanır. Aradaki mavi tutamaç sürüklendiğinde iki sınır birlikte hareket eder ve seçilen bar sayısı korunur. Tutamaç odaktayken klavye okları aralığı N bar taşır. Sağ paneldeki oklar ve çizgi odaktayken klavye okları Adım (N) kadar ilerler. Sınırlar birbirini geçmez. Min/Max etiketlerinin yüzdeleri ve imleç bilgi kutusu başlangıç kapanışına göredir. Varsayılan olarak kapalı olan Mum üstünde değişim % seçeneği, aralıktaki mum kapanışlarının ilk kapanışa göre yüzdesini gösterir. Yüzde etiketleri yatay gösterilir. Başlangıç ve bitişe öncelik verilir, sıkışan etiketler seyreltilir ve yakınlaştırıldıkça aradaki mumlar da etiketlenir. Gösterim ayarlarıyla başlangıç fiyatı çizgisi ve OHLC altında sıfır bazlı yüzdesel değişim paneli açılabilir. CSV seçimindeki çizgi katmanı paylaşılır. Gruplu mumda başlangıç ilk, bitiş son ham barı kapsar. İki sınır da dahildir. Değişim, en yüksek ve en düşük fiyat yüzdelerinde ilk kapanış baz alınır. Maksimum geri çekilme önceki en yüksek kapanıştan, maksimum yükseliş önceki en düşük kapanıştan ölçülür. OHLC üzerinde değişim eğrisi (%) seçeneği kapanışları doğrudan fiyat ölçeğinde birleştirir. Başlangıç kapanışı %0 kabul edilir. Üstü yeşil, altı kırmızı çizilir. Mum yüzdeleri kapalıysa eğri sonunda değişim yüzdesi gösterilir. OHLC büyütüldüğünde etkin yüzde paneli OHLC ile birlikte görünür. Yüzde panelini kapatmak büyütülmüş OHLC görünümünü korur. Seçim geçicidir ve panel kapatıldığında temizlenir. Periyot geçişinde yeni veri doğrulandıktan sonra, eski veri değiştirilmeden önce aralık analizi kapatılır ve eski görünüm indeksleri temizlenir. Boş veri dönerse mevcut grafik korunur.
- **İki nokta ölçümü** ve **Oklu yay** başlangıçta kapalıdır. Ölçüm açıldığında yay ayrıca seçilebilir. Ölçüm açıkken seçili OHLC aralığındaki iki sol tıklama, tıklanan fiyatlar arasındaki farkı ve ilk fiyata göre yüzdeyi hesaplar. İkinci tıklamaya kadar sonuç imleci takip eder. Oklu yay ayrı kapatılabilir. Yeni tıklama ölçümü yeniden başlatır. Esc veya sonuçtaki çarpı yalnızca ölçümü temizler. Aralık sınırı değişince ölçüm silinir.
- **Ayraçlar** menüsünde başlangıçta günlük çizgi açıktır. 1S (saat), 1G (gün), 1H (hafta), 1A (ay) ve 1Y (yıl) sabit onay kutularıyla birlikte kullanılabilir. Özel satırlar dakikadan yıla uzanan aralıkları destekler. Haftalar pazartesi başlar. Çizgi örneği veya renk kutusu tip, kalınlık, renk ve opaklık ayarlarını açar. Tarayıcı, tercihleri varsayılan olarak grafik periyoduna göre saklar. Periyoda göre hatırlama kapatılırsa ortak profil kullanılır.
- Ayraçlar doğrudan grafik panellerine bağlanır. Görünür mumlardaki dönem geçişleri bir kez hesaplanıp paneller arasında paylaşılır. Gruplu mumda aynı konuma düşen çizgilerde büyük dönem önceliklidir. Otomatik seyrekleştirme açıkken çizgiler arasında en az 48 piksel bırakılır. İsteğe bağlı etiketler yalnızca fiyat panelinde gösterilir.
- PanStep.Mode seçenekleri `VisibleScreenWidth`, `10 Bar`, `50 Bar`, `100 Bar`, `500 Bar`, `1000 Bar` ve `UserDefined`. Son seçenek PanStep.UserDefined değerini kullanır. Grafik içinde yapılan değişiklikler dosyaya yazılmaz.
- Grafik ilk açılışta Çubuklar (OHLC) görünümünü kullanır. Kaydedilen düzende seçilen grafik türü önceliklidir.
- Grafik ve Renko dönüşümü örnek EMA, RSI, MACD, stokastik veya momentum hesaplamaz. Göstergeler analizden veya kullanıcının katalog seçiminden gelir. Grafik CSV aktarımında zaman, OHLC, hacim ve lot sütunlarından sonra Bar Kopyala ile aynı görünür analiz ve gösterge serileri kullanılır. CSV sayısal hassasiyetini korur.
- “OHLC EMA 20/50 stili” görsel referansı, sol üstte alt alta hizalanan ayrı gösterge satırlarını ifade eder. Her satırda ad ve periyot, yanında çizgi renginde değer, üzerine gelince görünürlük ve ayar düğmeleri bulunur. Eski çizgiler altın sarısı ve mavi, 2 piksel kalınlığındaydı.
- **Göstergeler** düğmesi arama ve favoriler içeren pencereyi açar. Gösterge eklendiğinde yalnızca parametre penceresi kapanır. Katalog arama ve filtre seçimlerini korur, çarpı veya dışarı tıklamayla kapanır. Bizim ve OnSite onay kutuları başlangıçta işaretlidir. Seçimler tarayıcıda saklanır ve arama, favoriler ve Grafiğe eklenenler dahil tüm katalog listelerini filtreler. Kaynağın işaretini kaldırmak grafikteki çizimleri etkilemez. Gizlenen çizim menülerden geri açılabilir. Son çizimi ve kendi paneli kaldırılan gösterge Grafiğe eklenenler listesinden de silinir. Bizim bölümünde IndicatorRegistry kataloğu, aktif strateji ve bu stratejinin serileri, OnSite bölümünde grafiğin mevcut teknik göstergeleri listelenir. OnSite strateji kaynağı henüz bağlı değildir. Strateji serileri kullanıcı seçimiyle OHLC üzerine kopyalanır. Alt panel görünürlüğü bağımsızdır. Gösterge seçimi /indicator üzerinden etkin sembol ve periyot için yalnızca istenen çıktıları Float64 dizileri olarak alır. Bağımsız C# göstergeleri yeni alt panelde açılır veya kullanıcı OHLC seçer. Her Ekle işlemi bağımsız bir gösterge oluşturur. Aynı gösterge OHLC’ye, mevcut bir panele veya yeni alt panellere tekrar eklenebilir. Tekrarlanan örnekler #2, #3 gibi numaralarla ayırt edilir. Grafiğe eklenenler bölümünden görünümler yönetilebilir. Bu seriler sembol veya periyot değişiminde temizlenir. Gösterge adı başka bir panel üzerine sürüklenerek taşınır. Ctrl ile sürükleme kopyalar. Katalogdan eklenen göstergenin adına veya çizgisine tıklamak parametre, renk ve kalınlık ayarlarını açar. Uygula ile aynı gösterge ve panel kopyaları güncellenir. Gösterge başlıklarında Hacim ile aynı Gizle, Ayarlar, Kaldır ve Daha Fazla düğmeleri bulunur. İmleç hareketinde OHLC ve alt panel başlıkları aynı bardaki değerleri gösterir. Çok çizgili göstergelerde her çıktının adı ve değeri kendi çizgi renginde görünür. Gizle yalnızca ilgili paneldeki çizimi etkiler. Daha Fazla menüsünden Taşı veya kopyala seçilebilir. Kopyalar grafik oturumuyla sınırlıdır. Favoriler tarayıcıda saklanır.
- Ortak gösterge panelinin başlığı seçili sembol ve periyot için “Strateji Göstergeleri · StratejiAdı” biçimindedir. Altındaki her satır türü, periyodu ve değerleri doğrudan stratejiden alır. SimpleStrategy için Parametreler penceresi iki ortalamanın türünü, periyotlarını ve ilk sinyal barını birlikte düzenler. Pencere ve paneldeki Çalıştır düğmeleri aynı barları yeniden işler. [Koşum akışı](Trader.md#strateji-parametreleri-ve-grafik-serileri) grafik oturumuna özeldir. Örneğin `MaType=SMA`, `FastEmaPeriod=9` ve `SlowEmaPeriod=21` seçildiğinde `SMA(9)` ve `SMA(21)` çizilir. Pozisyon Long iken çubuk veya mum yeşil, Short iken kırmızı, Flat iken açık gridir. Long çizgisi giriş barının en düşük, Short çizgisi en yüksek fiyatından pozisyon değişene kadar uzanır.
- Net Return ve Net Equity aynı panelde iki ayrı satırda gösterilir. Gross Return ve Gross Equity de aynı düzeni kullanır. Her satırın göz düğmesi yalnızca kendi çizgisini açar veya kapatır. Varsayılan olarak Net Equity ve Gross Equity görünür, yüzde karşılıkları gizlidir. Tümü düz çizgidir. Tutar panellerinde Equity sol ekseni, getiri sağ ekseni kullanır. Başlangıç sermayesi X-Initial-Capital başlığından alınır. Tarayıcı her barda tutar cinsinden getiriye bu sermayeyi ekler. Net Return % ve Gross Return % panellerinde Net Equity % ve Gross Equity % ayrı satırlardır. Yüzde değerleri eşit olduğu için iki düz çizgi aynı eksende üst üste gelir.
- Alt paneller sırayla Signals, PnL %, PnL, Realized PnL %, Realized PnL, Net Return %, Net Return, Gross Return %, Gross Return ve Total Commission gösterir. Signals stratejinin yönünü, çubuk ve mum renkleri gerçekleşen pozisyonu izler. NextBarOpen kullanıldığında bunlar farklı barlarda değişebilir. PnL açık pozisyonun brüt tutarıdır. PnL % giriş fiyatına göredir. Realized PnL % birikimli gerçekleşmiş brüt sonucun başlangıç sermayesine oranını GrossRealizedProfitPercentList üzerinden gösterir. Realized PnL, kapanan işlemlerin birikimli brüt sonucunu GrossRealizedProfitAmountList üzerinden basamaklı çizgiyle gösterir. Getiriler açık sonuç dahil birikimlidir ve yüzdeleri başlangıç sermayesine göredir. Total Commission, TotalCommissionAmountList değerlerini basamaklı çizgiyle gösterir. İlk kesintiye kadar sıfırdır. Her kesinti toplama eklenir. Son işlenen bardaki değer koşumun toplam komisyonudur. İzleme listesinde günlük fiyat bilgisi için G serisi yüklenmiş olmalıdır.
- [Web arayüzü](../../codes/src/AlgoTrade.LightweightCharts/Web/Chart.html) 15-pylightcharts menülerini ve panellerini, 26-tradingview-advanced-drawing projesindeki Lightweight Charts 5.4.0 ve lightweight-charts-drawing 0.11.2 ile kullanır. Dosyalar derlemeye gömülür. Çalışma sırasında Python veya Node.js gerekmez. Pine betiği çalıştırma ve gerçek zamanlı alarm hizmeti yoktur.

## Sembole göre profil seçimi

`inputs/configs/appConfig/AppConfig.json` içinde `ReadData` ile sembol ve periyot seçilir. SingleData modunda dosya adının uzantısız kısmı, diğer modlarda seçilen sembol veya sembol listesi kullanılır. Örneğin `VIP'VIP-X030-T` ve `VIP-X030-T` aynı profile gider.

| Dosya | Değiştirilecek ayarlar |
| --- | --- |
| AppConfig.json | Okuma modu, ortak DefaultFilter, moda özel filtre alanları, çalışma modu, grafik açma ve profil seçimleri |
| TradeParamsConfig.json | Başlangıç sermayesi, kayma, yönler, filtreler ve çıkış kuralları |
| MarketConfig.json | Piyasa grubu, piyasa türü, para birimi, işlem miktarı, komisyon ve sözleşme çarpanları |
| StrategyConfig.json | CSX dosyası, ortak Default.Args, stratejinin Args, Overrides ve Versions değerleri |
| ChartConfig.json | Grafik motoru, tarayıcı, filigran, ViewRange ve PanStep başlangıç ayarları |
| [ReportConfig.json](../../codes/inputs/configs/appConfig/ReportConfig.json) | SingleTrader raporlarının dosya adları ve etkinlik durumları |

### Kaydedilmiş SingleTrader koşumunu açma

- OnDemand modunda periyot seçimi önce tarayıcı önbelleğini, sonra etkinse inputs/binaries dizinindeki uyumlu STB kaydını kullanır. Kayıt yoksa strateji çalışır. Parametre düzenleyicisindeki yeniden hesaplama her zaman yeni bir koşumdur.
- [2] ve [5] için SingleSymbolMultiPeriod veya MultiSymbolMultiPeriod altında UseDefaultPeriod açıkken yalnızca varsayılan seri çalışır. Kapalıysa önce varsayılan seri hazırlanır. Çoklu sembolde yalnızca DefaultSymbol işlenir. Kalan periyotlar arka planda sırayla çalışır. Kayıt açıkken her ek periyodun sabit dosyasında sembol ve periyot eki bulunur. Raporlar ayrı bir kuyrukta yazılır. Grafik içindeki yeni hesaplamaların kayıt izinleri ChartConfig.json içinde ayrıca seçilir.
- [9f] seçilen sürüm 2 STB dosyasından güncel ReportConfig.json seçimleriyle raporları outputs/logs/replay/Run_<dosya> altına üretir. Grafik kapalı olabilir. Sürüm 1 dosyaları [9d] ve [9e] ile açılabilir.
- STB arşivinde JSON dosyalarının içeriği ve strateji kaynak kodu bulunur. Dosyayı paylaşmadan önce özel bilgileri kontrol edin. Arşivdeki kod çalıştırılmaz.

- [9d] doğrudan `inputs/binaries/SingleTrader.stb` dosyasını açar. [9e] eski alt klasörlerdeki kayıtları da listeler. [9e] LoadBinary.FilePath doluysa o dosyayı açar. Boşsa listeden numara veya dosya yolu girilir. Göreli dosya yolları LoadBinary.Directory altında çözülür. Menü çıktılardan okumaz. İlk menüde T geri sayımı durdurur. Süre dolarsa varsayılan [5] yeni koşum başlatır.
- ReportConfig.json içinde SingleTrader.SaveBinary.Enabled ve LoadBinary.Enabled bağımsız ayarlardır. Profil kapalıyken yazılmaz, okuma açık kalabilir. BundleNpz.Enabled yalnızca NPZ yazımını kontrol eder.
- Göreli yollar codes dizininden çözülür. Varsayılan kayıt yolu `outputs/binaries/singleTrader/SingleTrader.stb` şeklindedir. Sabit ad son başarılı kaydı gösterir. SaveBinary.KeepHistory açıkken aynı klasörde ayrıca sembol, periyot ve koşumun yerel başlangıç zamanıyla `SingleTrader_VIP-X030-T_01_20261224_141204.stb` biçiminde bir kopya saklanır. Aynı saniyedeki çakışmalarda sıra numarası eklenir. Girdi kopyalarının geçmişi korunur. Aynı koşumda ek trader dosyalarına `_Trader2`, `_Trader3` gibi sıra ekleri verilir. Sembol ve periyot arşivin içindedir.
- Sabit ve tarihli STB çıktıları aynı kayıt işlemi sırasında doğrudan inputs/binaries altına kopyalanır. Girdi kopyaları için alt klasör oluşturulmaz. SaveBinary ve LoadBinary açıkken normal koşumun grafiği bu girdi kopyasından açılır. Biri kapalıysa normal grafik bellekteki veriyi kullanır. LoadBinary kapalıyken kayıt kopyalanır ancak arşiv menüsü devre dışıdır.
- Açılışta outputs/logs içindeki singleTrader, multipleTrader ve confirmedTrader klasörleri korunur. Diğer loglar ve outputs/binaries/singleTrader temizlenir. Aynı oturumda ilgili ana menü işlemlerinden önce yalnızca outputs/binaries/singleTrader temizlenir. [9g], çıkış, geçersiz seçim ve grafik içi işlemler temizlik başlatmaz. Diğer binary klasörleri ve inputs/binaries korunur. Kaydı açmak için grafik etkin olmalıdır. STB grafiği CSV okumadan ve strateji çalıştırmadan açılır. Grafik üzerinden yeni bir koşum yapılırsa StrategyExecution.SaveBinary ve WriteReports, etkin rapor profilinin izinleri dahilinde STB ve rapor üretimini ayrı ayrı yönetir.

Her bağlantıda `File` ana JSON'a göre çözülür. `TradeParamsConfig.Id`, `TradeParams` dizisinde aynı sayısal `Id` değerini taşıyan kaydın `Params` alanını seçer. Dizi sırası önemli değildir. Profil 0 tüm seçili semboller için ortaktır. Örneğin `Args` içine `{"StopLoss":{"Value":3}}` yazıldığında diğer StopLoss alanları korunur. Piyasa ayarları bu ortak parametrelerden sonra uygulanır.

MarketConfig.json dosyasının başındaki Viop düğümü ViopEndex, ViopHisse, ViopMetal ve ViopParite bölümlerini içerir. Diğer ana gruplar Bist, Fx, Crypto, Opsiyon ve Varant olarak sıralanır. Opsiyon ve Varant, Viop ile aynı dört alt türü kullanır. Endex, Hisse, Metal ve Parite adlarının önüne grup adı gelir. Örneğin OpsiyonHisse ve VarantEndex için tam sembol kodları ilgili Overrides grubunda tanımlanır. Liste boşsa açık MarketId ile Default seçilebilir. MarketType, [işlem birimini](Trader.md#işlem-parametreleri) belirler.

MarketConfig.Id değeri Auto olduğunda beş okuma modu da sembolü kullanır. Örneğin tekli seçimde `{"Symbol":"VIP-X030-T","Period":"05"}` yeterlidir. Çoklu seçimde her sembol bağımsız çözümlenir.

```json
"Symbols": [
  { "Symbol": "VIP-X030-T" },
  { "Symbol": "THYAO" },
  { "Symbol": "GARAN" }
]
```

VIP- ve F_ önekleri VİOP seçer. Program piyasayı Overrides gruplarındaki Symbols listelerinden belirler. Kayıt yoksa IMKBH dizininde CSV dosyası bulunan pay dayanakları ViopHisse olarak değerlendirilir. VİOP dışındaki semboller diğer ana grupların Symbols listelerinde tam adla aranır. EURUSD, GBPUSD ve USDTRY FxParite seçer. Yeni FX ürünleri ilgili alt türün Overrides listesine eklenir. CRP dizinindeki semboller özel eşleşme yoksa Crypto seçer. FxCrypto ayrı bir FX türüdür. Eşleşme yoksa IMKBX dizinindeki semboller BistEndeks, IMKBH dizinindekiler BistHisse seçer. Örneğin THYAO spot paydır, VIP-THYAO ise ViopHisse grubundadır. Tanınmayan sembol için hata verilir. Otomatik eşleşme dışındaki piyasalar için açık MarketId kullanılabilir.

Viop altında her piyasanın Default bölümünde ContractCount, ContractMultiplier ve CommissionPerContract bulunur. Overrides listesinde Symbols ile grup tanımlanır. Yalnızca değişen alanlar yazılır. Sadece Symbols içeren gruplar tüm ayarları Default bölümünden alır. ViopEndex altında Symbols tam seri adlarını kullanır. VIP-X030-T, VIP-X10XB ve VIP-XLBNK ayrı gruplarda 1 kontrat ve 10 çarpan kullanır. VIP-X030 aynı dayanak üzerinden ViopEndex olarak tanınır. Tam adı Symbols içinde yoksa ViopEndex.Default kullanılır. Komisyon Default üzerinden 20 TL gelir. ViopHisse de tam adla eşleşir. Aynı sembol bir piyasa ailesinde iki grupta olamaz. Konsolda Settings satırı eşleşen grubun sembollerini veya Default değerini gösterir.

Tüm piyasalarda miktar ve birim komisyon Default bölümüne yazılır. Örneğin BistHisse.Overrides içinde iki payın miktarını birlikte değiştirmek için aşağıdaki kayıt kullanılabilir. Komisyon Default üzerinden gelir.

```json
{ "Symbols": ["THYAO", "GARAN"], "ShareCount": 500 }
```

FX ve kripto için Currency, LotStep, CommissionPerLot ve CommissionRate aynı bölümden okunur. XAUUSD, FxMetal grubuna tanımlıdır. Fiyat verisi ve aracı kuruma özgü çarpan ile masraflar ayrıca sağlanmalıdır.

Strateji ve grafik profillerini ilgili bağlantının Id alanı seçer. StrategyConfig.Version stratejinin Versions listesinden parametre sürümünü seçer. Default.Args, stratejinin Args ve Overrides alanları, sürümün Overrides alanı ve AppConfig içindeki StrategyConfig.Args sırayla birleştirilir. İç içe nesnelerin yalnızca belirtilen alanları, dizilerin ise tamamı değiştirilir. Çözümlenen TradeFilter, sembolün işlem filtrelerine uygulanır. [Strateji ayarları ve örnekler](../../codes/inputs/configs/appConfig/StrategyConfig.md) bu sırayı açıklar. Ana dosyadaki `Args` aynı adlı profil alanlarını tüm seçili semboller için geçersiz kılar. Örneğin `StrategyConfig.Args` içine `{"FastEmaPeriod": 12}` yazmak yalnızca hızlı EMA periyodunu değiştirir. Boş nesne profil değerlerini korur.

Konsol, CSV taraması tamamlandığında ve ilk dosyanın üst bilgisi okunmadan önce ayar özetini bir kez yazar. Doğrudan dosya yolu verilen SingleData modunda tarama yapılmaz. Özet doğrudan dosya okunmadan önce yazılır. Bağlantılardaki Id ve Args girdileri ile her sembol için uygulanan değerler ayrı gösterilir.

AppSettings.ReportConfig.File rapor dosyasını, sayısal Id ise Reports dizisindeki profili seçer. Args, seçilen profile iç içe uygulanır. [SingleTrader raporları](Trader.md#singletrader-raporları) için varsayılan profil 0 ve tüm dosyalar açıktır. ChartConfig.Enabled rapor seçimini etkilemez.

Her seçili sembol için ayrı ayarlar hazırlanır. `AppSettings.ForSymbol(symbol)` etkin sembolün profilini verir. AppConfig.json beş profil bağlantısını içerir. Eski gömülü ayarlar ve kimlikli miktar/komisyon tabloları kaldırılmıştır.

CSV okuyucu paralel olarak en fazla 8.192 satırlık blokları işler. Alanları metin dilimleriyle ayrıştırır. Geçerli barları dosya sırasında biriktirir ve yalnızca kimlik sırası bozulmuşsa sıralar. Filtreler bu aşamadan sonra uygulanır.

## Merkezi ayarlar ve verinin tekrar kullanımı

[AppConfigLoader.Load](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs) normal başlangıçta ve çoklu sembol modunda JSON dosyasını bir kez okuyup bir [AppConfig](../../codes/src/AlgoTrade.Core/AppConfig/AppConfig.cs) nesnesi oluşturur. Tarayıcıya `appConfig.AppSettings.DataDirectories`, tekli okumaya `ReadData.ReadSingleData`, çoklu okumaya `ReadData.ReadMultipleData` verilir. Grafik ayarları veri okuma modunu değiştirmez.

Bir çalıştırmaya özel değişiklik için `var settings = appConfig.AppSettings.ReadData.ReadSingleData with { N1 = 50 };` kullanılabilir. Bu işlem ilk ayarları ve JSON dosyasını korur. `AppConfigLoader.Load(configPath)` tekrar çağrıldığında yeni ayarlar döner. Mevcut barlar değişmez. Farklı dosyanın veya filtrenin uygulanması için açıkça yeni bir okuma başlatılır.

Aynı bar listesini `StockDataReader` ve [LoadedStockData](../../codes/src/AlgoTrade.Core/Data/LoadedStockData.cs) paylaşır. `AlgoTrader.SetData(reader, settings)` yalnızca metadata sözlüğünü kopyalar. `Bars` listeyi salt okunur gösterir. `AlgoTrader` yeni okuma ve kapanış öncesinde kendi iç okuyucusunu paylaşılan listeden ayırır. Okuyucunun listesini doğrudan değiştirmek veya okuyucuda `Clear()` ya da `Dispose()` çağırmak paylaşılan veriyi etkiler. Bağımsız bir kopya istenirse çağıran kod `Bars.ToList()` kullanabilir.

```csharp
if (algoTrader.IsDataReady)
{
    var data = algoTrader.LoadedData;
    var lowest = data.Bars.Min(bar => bar.Low);
    var highest = data.Bars.Max(bar => bar.High);

    using var otherTrader = new AlgoTrader();
    otherTrader.SetData(data);
}
```

Bu örnekte ikinci bir CSV okuması yapılmaz. Ayrı uygulama çalıştırmaları arasında veri saklanmaz.

## CSV okuma

[StockDataReader](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs), [MarketDataProvider](../../codes/src/AlgoTrade.Core/DataProvider/MarketDataProvider.cs) sınıfından türetilmiştir. `ReadMetaData(path)` başlık bilgilerini, `ReadDataFast(path, mode, n1, n2, dt1, dt2)` ise [StockData](../../codes/src/AlgoTrade.Core/StockData/StockData.cs) kayıtlarını okur. Okuyucu barları kimlik sırasına dizer ve filtreyi uygular. Dosya yolu ve filtre değerleri çağıran kod tarafından verilir.

`All` tüm barları, `FirstN` ve `LastN` ilk veya son N1 barı seçer. `IndexRange` sıfır tabanlı N1 ve N2 sınırlarını dahil eder. `AfterDateTime` başlangıç için Dt1, `BeforeDateTime` bitiş için Dt2 kullanır. Referans okuyucu `BeforeDateTime` için ilk tarih parametresini kullandığından `AlgoTrader` bu parametreye Dt2 değerini verir. `DateTimeRange` her iki sınırı da dahil eder.

### Okuma metotları ve periyotlar

Uygulama açılırken `AppSettings.ReadData.ReadMode` okunur. JSON değiştirildikten sonra uygulamayı yeniden başlatmak yeterlidir. Tekli ayarlar ve seçilen çoklu ayarlar başlangıçta doğrulanır. Tekli modda çoklu okuma için varsayılan ayarlar `MultiSymbolMultiPeriod` bölümünden alınır. Yalnızca seçilen akışın CSV dosyaları okunur.

| ReadMode | Ayar bölümü | Sembol | Periyot |
| --- | --- | --- | --- |
| SingleData | ReadSingleData.SingleData | 1 | 1 |
| SingleSymbolSinglePeriod | ReadSingleData.SingleSymbolSinglePeriod | 1 | 1 |
| SingleSymbolMultiPeriod | ReadMultipleData.SingleSymbolMultiPeriod | 1 | En az 2 |
| MultiSymbolSinglePeriod | ReadMultipleData.MultiSymbolSinglePeriod | En az 2 | 1 |
| MultiSymbolMultiPeriod | ReadMultipleData.MultiSymbolMultiPeriod | En az 2 | En az 2 |

Yüzde filtreleri her sembol ve periyotta geçerli barlar kimlik sırasına alındıktan sonra uygulanır. CSV başlığındaki tahmini sayı kullanılmaz. `FirstPercent` için [0, P1), `LastPercent` için [100 − P1, 100), `PercentRange` için [P1, P2) seçilir. İndeks hesaplanırken bar sayısı yüzdeyle çarpılır, 100 ile bölünür ve aşağı yuvarlanır. Ortak sınır iki dilimde aynı hesaplandığı için bitişik dilimler çakışmaz. Tekli ve çoklu ayarlar P1 ve P2 değerlerini her dosya için okuyucuya iletir. N1 ve N2 mutlak bar sayısı veya indeks anlamını korur. Yüzde filtresi CSV okumasını kısaltmaz, işlem motoruna ve grafiğe aktarılan seriyi sınırlar.

`ReadMode` eksikse `SingleSymbolMultiPeriod` kullanılır. `SingleSymbolSinglePeriod` modunda `GetSingleDataSettings()` sembol ve periyot için `CsvFilesDir` altında tek bir CSV bulur. `SingleData` modunda doğrudan `StockDataFile` kullanılır. Tüm modlarda `DefaultFilter` temel alınır. Seçilen modda belirtilen filtre alanları önceliklidir. Diğer üç modda `ReadMultipleData()` verilen listelerdeki tüm kombinasyonları okur. Tekrarlar çıkarıldıktan sonra sembol veya periyot sayısı moda uymuyorsa CSV okunmadan hata bildirilir.

Kod içinden ayar değiştirme örnekleri gerektiğinde kullanılabilir. Aşağıdaki örnekler otomatik çalışmaz.

```csharp
var single = algoTrader.Settings.ReadData.ReadSingleData.SingleData with
{
    StockDataFile = @"C:\data\csvFiles\IMKBH\05\THYAO.csv",
    Mode = StockDataReader.FilterMode.LastN,
    N1 = 1000
};

var multiple = algoTrader.Settings.ReadData.ReadMultipleData with
{
    Mode = StockDataReader.FilterMode.LastN,
    N1 = 1000
};
```

Tekli okuma veriyi aktardığında başarılıdır. Çoklu okuma `ScanFiles(symbols, periods, skipMissing: true)` çağrısıyla eksik dosyaları loglar ve bulunan dosyaları işler. Her dosyada sembol ve periyot kontrol edilir. Tüm seriler hazırsa `UseMultipleSample()` çalışır. Eksik veya boş seri varsa çıkış kodu 1 olur. Her iki akışta da `finally` veriyi temizler.

Tekli okuma için `with` kullanılarak yalnızca dosya yolu, filtre modu ve bar sayısı değiştirilir. JSON ve çoklu okuma ayarları korunur. Config değerlerini doğrudan kullanmak için `ReadSingleData(algoTrader.GetSingleDataSettings())` çağrılır. `algoTrader.LoadData(dosyaYolu)` yalnızca o çağrıda yolu değiştirir. `ScanFiles` yalnızca `CsvFilesDir` altında dosyaları bulur. `foreach` döngüsünde `ReadData` okuyucuyu hazırlar, `SetData` hazır seriyi belleğe ekler. `ReadData` önceki serileri temizlemez. Her sembol için istenen periyotları listedeki sırayla işler. Periyot verilmezse her sembolün bulunan tüm periyotları seçilir. Çoklu okumada her dosyaya `ReadMultipleData` filtreleri uygulanır. `ReadSingleData(settings)` tek dosyayı okur. `UseSingleSample()` aktif seriye erişir. `ClearAllData()` sonrasında döngü seçilen tüm dosyaları yeniden okur.

Liste yüklemesi önceki seçimi değiştirir. Seçilen tüm sembol ve periyotlar bellekte birlikte tutulur. Parametresiz `GetData()` başarılı çoklu okumanın ardından seçilen aktif seriyi döndürür. Ayrı bir metot olan `LoadAllSymbols` tüm CSV dosyalarını sırayla işler ve her turda önceki seriyi bırakır.

Kök dizin, piyasa, sembol ve periyot listesi birlikte verildiğinde `AlgoTrader.ResolveFiles` doğrudan `kök/piyasa/periyot/sembol.csv` yollarını oluşturur. Dönen liste `LoadMultipleData` metoduna verilir. Dizin taraması yapmaz. Tüm dosyaların varlığını okumadan önce kontrol eder. `List<string>` veya tek tek periyotlar verilebilir. Tekrarlanan periyotlar ilk geçtikleri sırayla bir kez okunur. Boş liste kabul edilmez.

Periyot metotlarında `symbol` dosyanın uzantısız adıdır. Piyasa adı gerekmez. CSV’nin bulunduğu klasör periyodu gösterir. Aynı sembol farklı üst dizinlerde bulunursa tarama durur. Varsayılan tarama eksik periyotta da durur. Tüm periyotlar okunurken önce sayısal periyotlar küçükten büyüğe, ardından harfli periyotlar alfabetik sırada işlenir. Dosyanın sembol ve periyot başlıkları denetlenir. Filtre sonucu boş olan dosya atlanır.

Console üç callback’i `ReadData` çağrısına verir. `AlgoTrader` olayları okuma boyunca bağlar ve hata durumunda da `finally` içinde ayırır. Callback gerekmiyorsa `ReadData(settings)` kullanılabilir. `SetData(data)` aktif veriyi değiştirir. Sembol ve periyot birlikte anahtar olarak kullanılır. Boş veri atandığında veya nesne kapatıldığında tüm seriler bırakılır.

```csharp
var active = algoTrader.GetData();
if (algoTrader.HasData("VIP-X030-T", "05", "60", "G"))
{
    var data05 = algoTrader.GetData("VIP-X030-T", "05");
    var data60 = algoTrader.GetData("VIP-X030-T", "60");
    var dataG = algoTrader.GetData("VIP-X030-T", "G");
}
```

`HasData` belirtilen periyotların tamamının bellekte olup olmadığını kontrol eder. Parametresiz çağrı `LoadedData` ile aynı nesneyi, ilk yükleme öncesinde `LoadedStockData.Empty` döndürür. İki parametreli çağrı aktif veriyi değiştirmez ve CSV okumaz. `5` ile `05` aynı periyodu belirtir. Yüklenmemiş bir periyot veya farklı bir sembol istenirse `KeyNotFoundException` oluşur.

### Bellekteki verileri bırakma

[AlgoTrader.ClearData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.ClearData.cs) içindeki metotlar yalnızca bellekteki referansları yönetir. CSV dosyaları değişmez.

| Çağrı | Etki |
| --- | --- |
| `ClearActiveData()` | Aktif seçimi kaldırır. `GetData()` boş döner. Sembol ve periyotla erişim devam eder. |
| `ClearData("THYAO", "05")` | THYAO’nun 5 dakikalık serisini kaldırır. |
| `ClearData("THYAO")` | THYAO’nun tüm periyotlarını hem kısa hem de piyasa önekli adla erişimden kaldırır. |
| `ClearAllData()` | Aktif seçimi, tüm serileri ve iç okuyucunun tuttuğu verileri bırakır. |

Kaldırılan seri aktifse aktif seçim de temizlenir. İç okuyucu aynı listeyi tutuyorsa önce listeyi bırakır. Dışarıdaki `active` veya `bars` gibi değişkenler veriyi kullanmaya devam edebilir. Belleği ancak son referans bırakıldıktan sonra .NET geri alabilir.

Dosya başına işlem yaparken sonuçları kaydettikten sonra `ClearAllData()` çağrılabilir. Yalnızca bir seriyi bırakmak için `ClearData(symbol, period)` yeterlidir. Mevcut Console döngüsü tüm serileri saklamaya devam eder.

## Süre ölçümü

`TimeManager.GetInstance()` ve `TimeManager.Instance` aynı yöneticiyi döndürür. `GetNewInstance()` bağımsız bir yönetici oluşturur. Her yönetici, kronometreleri ve toplu işlemleri aynı kilitle korur. Kilit ölçülen iş boyunca tutulmaz. Paralel işlerin sürelerini ayrı ölçmek için farklı kimlikler veya bağımsız yöneticiler kullanılır.

`RestartTimer(id)` sıfırdan başlatır. `StopTimer(id)` durdurur, `StartTimer(id)` kaldığı yerden devam eder. `GetElapsedTime(id)` geçen süreyi, `GetAllTimers()` tüm kronometrelerin anlık durumunu verir. Başlangıç taraması henüz bu sınıfı kullanmıyor.

## İş akışının merkezi

`Main()` içinde `LoadConfig()` bir `AppConfig` döndürür. `AlgoTrader` aynı nesneyi alır. `ReadSingleData(settings)` için `algoTrader.GetSingleDataSettings()`, `ReadMultipleData(settings)` için `algoTrader.Settings.ReadData.ReadMultipleData` kullanılır. Önce `algoTrader.ReadData(settings, OnReadMetaData, OnProgress, OnReadData)` çağrılır. Veri hazırsa `SetData(stockDataReader, settings)` barları, başlık bilgilerini ve okuma ayarlarını saklar. Çoklu okuma örneğinde `ScanFiles()` sonrasında her yeni dosya için aynı okuma ve aktarma adımları uygulanır. `SingleData` dizinleri taramaz. `LoadAllSymbols` içinde `ScanInputFiles()` yalnızca CSV kökünü tarar.

Tarayıcı her kök dizini ve alt klasörlerini tarar. Dosyaların adını ve tam yolunu saklar. Aynı adı taşıyan farklı dosyalar korunur. Bağlantılar takip edilmez. Tüm taramalar tamamlanınca yeni listeler birlikte yayımlanır. Başlangıç taraması başarısız olursa hata kaydedilir ve uygulama kapanır.

### Sembol verilerinin konumu

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) dosyasının tek kök bölümü `AppSettings` olur. Bu bölümde önce `DataDirectories`, ardından `ReadData` gelir. `ReadData` içinde `ReadMode` seçimi ile `ReadSingleData` ve `ReadMultipleData` bölümleri yer alır. `AppSettings.DataDirectories` altında adı `Dir` ile biten her ayar bir tarama köküdür. `CsvFilesDir` ve `ConfigDir` zorunludur.

Çoklu okuma için `AppSettings.ReadData.ReadMultipleData` altında her çoklu modun kendi bölümü bulunur. `SingleSymbolMultiPeriod` bölümünde `Symbol` tek elemanlı bir dizidir. Çok sembollü iki bölümde `Symbols` kullanılır. Her bölümde `Periods` listesi ile `FilterMode`, `N1`, `N2`, `Dt1` ve `Dt2` yer alır. JSON yüklenirken iki liste de dolu olmalıdır. Sembol ve periyot tekrarları kaldırılır. Örneğin `5` ve `05` tek periyot sayılır. `settings.ForFile(file.FullName)` seçilen dosya yolunu bu filtrelerle birleştirir. Tekli okuma ayarları korunur.

`AppSettings.ReadData.ReadSingleData.SingleData.StockDataFile` tek dosya modunda okunacak veri dosyasını belirtir. Başlangıç değeri `C:\data\csvFiles\VIP\05\VIP-X030-T.csv`. Aynı bölümde `FilterMode` varsayılan olarak `All` değerini alır. `N1` ve `N2` bar sayısı veya indeks aralığı, `Dt1` ve `Dt2` tarih sınırları için kullanılır. Filtre açıklamaları geçerli JSON metin alanları olarak `Comment1` ile `Comment6` arasında tutulur. `GetSingleDataSettings()` seçilen tekli mod için [ReadDataSettings](../../codes/src/AlgoTrade.Core/Data/ReadDataSettings.cs) döndürür. `AlgoTrader.ReadStockData()` tek bir CSV okur. Bu metot başlık ve veri okuma sürelerini ayrı ölçer, ilerlemeyi gösterir. `addHeadTailInfo` açıldığında ilk ve son kayıtları da gösterir. Veri hazırsa `SetData()` ile barlar ve başlık bilgileri birlikte aktarılır.

| Ayar | Dizin | İçerik |
| --- | --- | --- |
| `CsvFilesDir` | `C:\data\csvFiles` | Sembollerin CSV verileri |
| `TxtFilesDir` | `C:\data\txtFiles` | Sembollerin TXT verileri |
| `ConfigDir` | `C:\data\config` | Sembol ayarları ve referans dosyaları |

CSV kök dizininde `CRP`, `DFN`, `FX`, `IMKBH`, `IMKBX`, `KIYM` ve `VIP` klasörleri bulunuyor.

Sembol verilerine ait yapılandırma ve referans dosyaları `C:\data\config` altında bulunur. Bu dizinde `semboller.csv`, `teminatlar.csv`, `bistEndeksleri.csv`, `bistEndeksBilesenleri.csv` ve `sembolIstatistikleri` dosyasının CSV, JSON ve TXT sürümleri yer alır.

### Agent ve WinForms için veri okuma

[AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs) içindeki tek dosya API’si Core üzerinde çalışır. Uygulama, yüklediği `AppConfig` nesnesini doğrudan `AlgoTrader` kurucusuna verir. `AlgoTrader` aynı nesnenin `AppSettings` bölümünü kullanır. Console olaylarına abone olmak isteğe bağlıdır.

```csharp
using var trader = new AlgoTrader(config);
trader.LoadData();
var series = trader.GetData();
```

Her bağımsız çalışma kendi `AlgoTrader` nesnesini kullanır. Aynı nesne üzerinde eş zamanlı yükleme desteklenmez. Parametresiz kurucu hazır veriyi `SetData` ile devralan tüketiciler için kullanılabilir.

[AlgoTrader.Scan.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.Scan.cs) dosya arama ve seçimi yönetir. [AlgoTrader.MultipleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.MultipleData.cs) seçilen dosyaları yükler. Agent kendi listelerini verebilir.

```csharp
var files = trader.ScanFiles(symbols, periods);
var result = trader.LoadMultipleData(files);
if (result.Failed == 0 && result.Skipped == 0)
{
    var bars = trader.GetData(symbols[0], periods[0]).Bars;
}
```

Bu örnekte iki liste de doludur. Bu örnek yalnızca veri erişimini gösterir.

### Trader yönetimi ve göstergeler

[StrategyManager](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs) seçili CSX kodunu derler. [SimpleStrategy.csx](../../codes/inputs/scripts/strategies/simpleStrategies/SimpleStrategy.csx) ilk örnektir. Her trader kendi [IStrategy](../../codes/src/AlgoTrade.Core/Trading/Strategies/IStrategy.cs) örneğini alır. SetStrategy, StrategyBase türevlerini sahibine bağlar. SimpleStrategy, Trader özelliğinden kendi SingleTrader nesnesine erişir. [Stratejilerin yaşam döngüsü](Trader.md) bölümünde davranış ve sınırlar açıklanır.

[TraderManager](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs) her AlgoTrader için bir kez oluşturulur. [SingleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) ve [MultipleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs) aynı Trader tabanından türetilir. [Tasarım kararları](Trader.md) mevcut API ile gelecek planlarını ayırır.

[IndicatorManager](../../codes/src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.cs) ve C# gösterge sınıfları refProje’den alındı. MA, Trend, Momentum, Volatility, VolumeInd, PriceAction, SupportResistance ve Utils üzerinden hesaplama yapılabilir. [Kaynak üye dizini](refProje/Gostergeler.md) yöntemleri listeler. [AlgoTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) her yüklü veri serisi için ilk erişimde bir gösterge yöneticisi oluşturur. [StrategyBase](../../codes/src/AlgoTrade.Core/Trading/Strategies/IStrategy.cs) aktif seriye `Indicators`, diğer yüklü serilere `GetIndicators(symbol, period)` ile erişir. [Sahiplik ve önbellek](Trader.md#merkezi-gösterge-yönetimi) kuralları trader ve strateji yaşam döngüsüne dahildir.

## Konsol renkleri

[AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içindeki AppSettings.ConsoleColors bölümü konsol ve Report Viewer uygulamaları açılırken okunur. Bölüm yoksa [varsayılan palet](../../codes/src/AlgoTrade.Core/AppConfig/ConsoleColorSettings.cs) kullanılır. Renk alanları .NET ConsoleColor adlarını alır.

| Ayar | Davranış |
|---|---|
| Enabled = false | Başlıklar ve uyarılar dahil renkleri kapatır. |
| TableColorMode = Cell | Optimizasyon ve Scanner tablolarında kâr, getiri ve fark sütunlarını sıfıra, PF sütunlarını bire göre renklendirir. Eşiğe eşit değerler ve boş hücreler normal yazılır. |
| TableColorMode = Row | Net kâra göre satırın tüm fiziksel satırları aynı renkte yazılır. |
| TableColorMode = None | Tablo başlıklarını ve satırlarını düz metin gösterir. Diğer mesaj renklerini korur. |

[ConsoleOutput](../../codes/src/AlgoTrade.Core/Logging/ConsoleOutput.cs) konsola yazarken seçilen renkleri uygular ve önceki rengi geri yükler. Positive ve Negative, Buy ve Sell, Flat, Success, Error, Warning, Progress, Header ve Path ayrı ayarlanabilir. Normal bilgiler terminal rengini kullanır. Hatalar ve atlanan kayıtlar satır boyunca işaretlenir. Özetlerde yalnız tanınan değerler vurgulanır. Sütun konumları satır bölünürken hesaplandığı için dar ekranlarda da renkler ilgili değerle kalır. Dosya hedeflerine, optimizasyon kayıtlarına ve yönlendirilmiş çıktıya terminal kontrol kodları eklenmez.

## Ortak loglama kararı

Aynı uygulama sürecindeki tüm sınıflar tek bir `LogManager` kullanır. `GetInstance()` ve `Instance` aynı nesneyi döndürür. Statik `LogError()` da bu nesneye yazar. `GetNewInstance()` ayrı bir nesne ürettiği için ortak loglama akışında kullanılmaz.

Console ve WinForms ayrı çalıştırıldığında her sürecin kendi logger'ı olur. Bir uygulamanın kaydettiği hedefler diğerine aktarılmaz.

### Console nasıl çalışır?

1. `Program.cs` ortak logger'ı alır. Başlangıçta `outputs/logs` oluşturulur ve singleTrader, multipleTrader ve confirmedTrader dışındaki içeriği temizlenir. Dosya hedefleri oturum boyunca açık kalır. Menü değişiklikleri app.log, debug.log ve error.log geçmişini silmez. [Koşum raporları](Trader.md#singletrader-raporları) sembol ve periyoda göre ayrılır. Ardından aşağıdaki beş hedefi kaydeder. Temizlik başarısız olursa program hata koduyla çıkar.
2. `new AlgoTrader(appConfig)` aynı logger'ı alır ve oluşturulduğunu kaydeder.
3. Hata olursa `catch` hatayı kaydeder ve çıkış kodunu 1 yapar. Konsol hedefi henüz kaydedilmemişse hata standart hata akışına da yazılır.
4. `finally` içinde `AlgoTrader` kapatılırken kendi okuyucusunu da kapatır. Ardından programın bitişini kaydeder ve en son logger'ı kapatır. Böylece kapanış mesajları da hedeflere ulaşır.

| Hedef | Varsayılan davranış |
| --- | --- |
| [ConsoleSink](../../codes/src/AlgoTrade.Core/Logging/Sinks/ConsoleSink.cs) | Kendisine yönlendirilen mesajları konsola yazar. |
| [TraceSink](../../codes/src/AlgoTrade.Core/Logging/Sinks/TraceSink.cs) | Debug ve Release sürümlerinde `System.Diagnostics.Trace` dinleyicilerine yazar. IDE özelinde kod içermez. |
| [DebugSink](../../codes/src/AlgoTrade.Core/Logging/Sinks/DebugSink.cs) | Kendisine yönlendirilen kayıtları debug.log dosyasına ekler. |
| [LogSink](../../codes/src/AlgoTrade.Core/Logging/Sinks/LogSink.cs) | Kendisine yönlendirilen mesajları app.log dosyasına ekler. |
| [ErrorSink](../../codes/src/AlgoTrade.Core/Logging/Sinks/ErrorSink.cs) | Yalnızca Error ve Fatal kayıtlarını error.log dosyasına yazar ve hemen diske aktarmayı dener. |

Dosyalar çözümün yanındaki `outputs/logs` altında tutulur. Çözüm bulunamazsa uygulama dizinindeki `outputs/logs` kullanılır. [NetworkSink](../../codes/src/AlgoTrade.Core/Logging/Sinks/NetworkSink.cs) UDP üzerinden gönderim için mevcut, ancak kayıtlı değil.

`WriteDebug()` ve `LogDebug()` varsayılan olarak `LogSinks.Diagnostics` grubuna gider. Bu grup `DebugSink` ve `TraceSink` hedeflerini içerir. Her iki derlemede de ilgili kayıt satırı yorum yapılarak dosya ve Trace çıktıları bağımsız kapatılır. İki satır da kapatılırsa bu mesajlar yalnızca bellek tamponunda kalır. `WriteLog()` ile açıkça hedef seçilebilir. Hatalar varsayılan olarak tüm etkin hedeflere gider.

### Koşullu bilgi mesajları

`logger.WriteInfo(1 == 1, "Program started.")` koşul doğru olduğu için `logger.WriteInfo("Program started.")` ile aynı şekilde çalışır. Koşul `1 == 0` olduğunda bu çağrı için kayıt oluşturulmaz. Mesaj bellekteki tampona veya herhangi bir hedefe gitmez. Bu seçenek ortak logger'ın ayarlarını değiştirmez.

### Düz metin ve boş satırlar

`logger.Write("Süre: ")` satırı açık bırakır. Ardından `logger.Write("125", ConsoleColor.Green)` ve `logger.WriteLine(" ms.")` aynı satırı tamamlar. `logger.WriteLine()` tek başına satır sonu ekler. Her iki metot da ilk parametre olarak isteğe bağlı bir koşul alır. Örneğin `logger.WriteLine(1 == 0, "Test")` hiçbir kayıt üretmez.

Bu çağrılar konsol, Trace, app.log ve debug.log hedeflerine ön eksiz yazılır. Renk yalnızca konsola uygulanır. Her çağrı ayrı işlendiğinden paralel işlerde tek satırın bölünmemesi için mesajın tamamını bir `WriteLine` çağrısıyla gönder.

`logger.WriteBlankLines()` bir boş satır, `logger.WriteBlankLines(5)` beş boş satır yazar. `logger.WriteBlankLines(1 == 1, 5)` aynı işlemi koşula bağlar. Koşul yanlışsa hiçbir kayıt oluşmaz. Boş satırlarda zaman damgası, seviye veya kaynak bilgisi görünmez.

### Eş zamanlı kullanım

`LogManager` ve `ConsoleLogger` ortak örneklerini `Lazy<T>` oluşturur. Logger aynı kilitle kayıtları tamponlar, hedeflere dağıtır ve kapanışı yönetir. Kapanıştan sonra yazılan kayıtlar yok sayılır. Uygulama arka plan işlerinin tamamlanmasını bekledikten sonra logger'ı kapatmalıdır.

## Doğrulama

Depo kökünde `dotnet run --project codes/AlgoTrade.Console` çalıştırıldığında aşağıdaki örnek akış görülür. Programın başlangıç ve bitiş mesajları, AlgoTrader oluşturma ve kapatma mesajları, dizin sayımları ve çoklu okuma özetleri düz metin olarak yazılır. Sayılar ve süre değişebilir.

```text
AlgoTrader created.
Reading Meta Data from   : ...
    Chart Symbol     : VIP'VIP-X030-T
    ...
is completed in 1 ms.
Loading data from        : ...
    Record count     : 567983
is completed in 760 ms.
    Data count       : 567983
AlgoTrader disposed.
Program finished.
```

## refProje ile farklar

Referans dosya `D:\Aykut\Projects\AlgoTrade\AlgoTrade.Console\Program.cs`. Orada üst düzey kod `await main()` çağırır. Bu metot dizinleri hazırlar, konsol, debug ve dosya hedeflerini kaydeder, log dizinini temizler ve `AppConfig.json` ayarlarını yükler. Otomatik çalıştırma ve menü aynı dosyadadır. İşlem modları `AlgoTrader` oluşturup ortak logger'ı `RegisterLogger(logger)` ile aktarır.

Console uygulaması `Program.Main()` ile başlar. `AlgoTrader` ortak logger'a doğrudan erişiyor. Log klasörünü ilk mesajdan önce temizliyoruz. Referans projede Program.cs, StockDataReader ile barları okuyup AlgoTrader.SetData() üzerinden listeyi paylaşır. Bu projede Console, callback’leri `AlgoTrader.ReadData` çağrısına verir. Hazır veriyi `SetData` ile aktarır. Referanstaki menü ve otomatik çalıştırma davranışları taşınmadı.

## Grafik rapor seçimi

Reports menüsü, canlı strateji grafiğindeki yeni hesaplamaların rapor seçimlerini oturumda tutar. Başlangıçta Standard ve STB açıktır. Uygula, seçili periyodun raporlarını mevcut koşumdan hemen üretir. Grafikte STB kaydını sunucu, StrategyExecution.SaveBinary ve ana profilin kayıt iznine göre belirler. [Grafik ayarları](../../codes/inputs/configs/appConfig/ChartConfig.md) ve [rapor profilleri](../../codes/inputs/configs/appConfig/ReportConfig.md) dosyalarında ayrıntılar bulunur.


## Bağımsız Report Viewer

[RunOutput](../../codes/src/AlgoTrade.Core/Trading/RunOutput.cs) SingleTrader, MultipleTrader ve ZigZag raporlarını geçici klasörde hazırlar. Başarıyla tamamlandığında eski Current dizinini Archive altına taşır ve yeni dizini Current yapar. Run.json koşum kimliğini saklar. Windows dizin taşımasını geçici olarak engellerse hedef mevcut olmadığı sürece en fazla beş kez yeniden denenir. OPT aynı dizin adlarını kullanır ancak yarıda kalan çalışmayı sürdürebilmek için kendi OptimizationStore sınıfıyla doğrudan Current üzerinde çalışır.

[MultipleTrader grup arşivlerinde](MultipleTrader.md#report-viewer-içinde-bar-kararları) başlık ve sol menü seçilen STB yoluna göre değişir. Bar Kararları, koşum kimliğine göre outputs/logs/multipleTrader içindeki Current veya Archive klasöründen ortak CSV veya TXT kaydını okur. Tekli arşivlerin menüsü değişmez.

[ReportViewer](../../codes/src/AlgoTrade.ReportViewer/AlgoTrade.ReportViewer.csproj) .NET 10 ile çalışan bağımsız bir yerel web uygulamasıdır. Ana menüde [9g] ile geçici bir kopyadan ayrı süreçte açılır. Böylece açık görüntüleyici yeniden derlemeyi engellemez. Çalışma dizini konsolun veri köküdür. Konsol hâlâ açıksa görüntüleyici sonlandığında geçici kopya kaldırılır. Konsol derlemesi görüntüleyiciyi de derler ve çalışması için gereken dosyaları konsolun yanına kopyalar. [9g] çıktıları temizlemez, strateji çalıştırmaz ve ana menüyü bekletmez. Visual Studio içinde başlangıç projesi seçilebilir. Proje dizininden `dotnet run` ile de açılır. Tarayıcı otomatik açılmazsa konsoldaki yerel adres kullanılır. Ctrl+C ile sunucu kapatılır.

- Uygulama çözümün bulunduğu codes dizinini kullanır. Ayrı yayımlandığında inputs ve outputs klasörleri uygulamanın yanına yerleştirilir.
- inputs/binaries altındaki STB v2 dosyalarından manifest.json ve results.json okunur. Son açılan analiz bellekte tutulur. Strateji çalıştırılmaz, dosyalar değiştirilmez. results.json için üst sınır 512 MB.
- Genel Bakış /run özetiyle kartları, işlem dağılımını, performansı ve son işlemleri hemen gösterir. İlk brüt getiri net kâr ve toplam komisyonun toplamıdır. /curves/{id} ve /risk/{id} aynı SingleTraderBinary.LoadBinary görevini paylaşır. Risk özeti JSON olarak bağımsız döner. Grafik ve risk hesapları önbellek kilidi dışında çalışır, diğer sekmeler bu hesapları beklemez. /curves/{id} işlem sayaçlarını, açık pozisyon uçlarını, brüt MaxDD yüzdesini, net ve brüt bakiye alt ve üst sınırlarını, brüt düşüşün dip barı indeksini, başlangıç sermayesini ve tüm barların zaman ve getiri değerlerini Float64 olarak aktarır. Açılışta ve tüm döneme dönüşte veri aralığının solunda %5, sağında %2,5 pay bırakılır. Grafikler tam dönem görünümünde de fareyle sağa ve sola sürüklenebilir. Tarayıcı çizim için en fazla 1500 aralıkta ilk, son ve net/brüt uç değerleri korur. Net Return %, Net Return, Gross Return % ve Gross Return ayrı Lightweight Charts grafiklerinde gösterilir. Her panelin kendi zaman ekseni vardır. Ayarlar içindeki Grafik navigasyonu seçimi ortak düğmeleri ilk panelin sağ üstünde sabit, son panelin alt ortasında otomatik veya her panelin alt ortasında otomatik gösterir. Varsayılan son paneldir. Otomatik düğmeler fare paneldeyken veya klavye odağındayken görünür, dokunmatik ekranlarda açık kalır. Paneller solda hizalanır ve en çok 1300 piksel genişler. Eşit panel yükseklikleri ekran boyuna göre 187–257 piksel arasında değişir. İmleç, tekerlekle yakınlaştırma, sürükleme ve ortak gezinme düğmeleri dört panelde eşzamanlı çalışır. Her satırın göz düğmesi kendi çizgisini yönetir. Net ve brüt Equity tutarları başlangıç sermayesi ile ilgili getirinin toplamıdır. Equity tutarları ayrı bir gizli ölçek kullanır. Yalnızca sağdaki getiri ekseninde sayılar gösterilir. Yüzde eksenleri kısaltılmaz. Mutlak değeri 1000 ve üzeri olan tutar ekseni değerleri bin için K, milyon için M ve milyar için B ile kısaltılır. Gösterge satırlarındaki değerler tam kalır. Yenile düğmesinin sağındaki Ayarlar penceresinde **Fare ucunda göster** kutusu varsayılan olarak işaretlidir. Dört panelin bilgi kutularını birlikte yönetir, senkron imleci etkilemez. Fareyle bir panelde gezinirken dört panelde de aynı tarihin bilgi kutusu kendi imleç kesişiminin yanında görünür. Kutular tarih, saat ve ilgili panelin görünür serilerinin tam değerlerini gösterir. Grafik alanından çıkıldığında birlikte kapanırlar. Otomatik ölçekte serilerin üstünde ve altında ek seviyeler için pay bırakılır. Panel başlığının altında Return ve Equity değerleri EMA gösterge satırları gibi alt alta okunur. Yüzde serileri getiriyle çakıştığından Equity % çizgileri başlangıçta gizlidir. Tüm dönem görünürken başa ve sona git düğmeleri ilk veya son çeyreği açar. Son koşumun grafik verisi bellekte tutulur. Geçici Viewer kopyasına AlgoTrade.Core.dll de eklenir.
- Genel bakışta grafiklerin sağında Net Kar/Zarar, Son Sermaye, Al ve Tut Getirisi, Brüt Kar/Zarar, Brüt Sermaye ve Toplam Komisyon kartları ile İşlem dağılımı yer alır. Al ve tut kartında başlangıç sermayesi üzerinden hesaplanan kazanç veya kayıp, altında getiri yüzdesi ve para birimi gösterilir. Performans bölümünde kapanan işlemlerin net ve brüt kazanma oranları, kâr faktörleri ve işlem başına ortalama K/Z değerleri yan yana gösterilir. Al ve tut kartı Son sermaye kartının sağında, Toplam komisyon kartının üstündedir. Al ve tut getirisi ilk barın açılışından son barın kapanışına yüzde fiyat değişimidir. Dört paneldeki göz düğmeleri başlangıçta gizli turuncu karşılaştırma çizgilerini ayrı ayrı açar. Buy & Hold % her barın kapanışındaki getiriyi, Buy & Hold ise bu getirinin başlangıç sermayesine göre parasal karşılığını gösterir. Kazanç ve kayıp seçimi ortalama kazancı, ortalama kaybı ve bunların mutlak oranını gösterir. İşlem kâr faktörü kapanan işlemlerin pozitif sonuçları toplamının negatif sonuçlar toplamının mutlak değerine oranıdır. Statistics raporunun ilk kısmındaki ProfitFactor ve ProfitFactorNet ise ardışık barların özsermaye farklarını kullanır. Ortalama K/Z, kapanan işlemlerin toplam kâr veya zararının kapanan işlem sayısına bölümüdür. Toplam komisyon kartındaki tutarın altında gösterilen Komisyon / Brüt Kâr, toplam komisyonun son barın brüt getirisine yüzde oranıdır. Brüt getiri pozitif değilse oran yerine çizgi gösterilir. İşlem dağılımı kapanan işlemleri net ve brüt olarak ayrı sınıflandırır. Açık pozisyon toplamın dışındadır. GenelBakış2’de kazanma oranı kartta, komisyon dağılım satırında kalır. Brüt kartlar son barın brüt getirisini, getiri yüzdesini ve başlangıç sermayesi ile brüt getirinin toplamını gösterir. Diğer kartlar ve dağılım GenelBakış2 ile aynı verileri paylaşır. Risk bölümünde net MaxDD Metrics üzerinden, brüt MaxDD barların GrossDrawdownPercentList değerlerinden alınır. MaxDD altında net ve brüt özsermayenin en yüksek yüzdesel düşüşüne karşılık gelen kayıp tutarı, dip tarihi ve saati, bakiye sınırları altında başlangıç sermayesine göre yüzde değişim gösterilir. RefProjedeki gibi her iki skor ilgili yüzde getiri / brüt MaxDD yüzdesidir. Payda sıfırsa skor sıfırdır. Bakiye menüsü ilk açılışta açık pozisyonları içeren net ve brüt özsermaye sınırlarını gösterir. Bakiye seçimi NetBalanceAmountList ve GrossBalanceAmountList serilerine geçer. Her iki görünümde uç değerlerin ilk tarihi gösterilir. Performans menüsünde Açık Pozisyon K/Z, net ve brüt gerçekleşmemiş kâr ve zarar uçlarını gösterir. Ondalık ayırıcı noktadır. Ayarlarda ilk açılışta işaretli Binlik ayırıcı kutusu virgülle gruplamayı açıp kapatır. İşlem dağılımına işlem, alış, satış, flat, pas, kâr al, zarar kes ve komisyon işlem sayıları ayrı ayrı eklenebilir. Görünüm tercihleri Uygula ile sayfa açık kaldığı sürece korunur, arşivi değiştirmez. Net Kar/Zarar kartının alt satırı yüzdesel değişimin büyüklüğünü, üst satırı işaretli tutarı gösterir. Dar ekranlarda özet grafiklerin üstüne geçer.
- SavedRun.GetRiskSummary arşivden rapor girdilerini hazırlar. SingleTraderReport.RiskSummary dosya yazmadan Statistics ile aynı işlem içi zarar ve günlük düşüş hesaplarını çağırır. Risk menüsünde Risk Özeti, İşlem İçi Risk, Günlük Performans ve En Uzun Drawdown bulunur. İşlem dağılımında Net / Brüt tüm kapalı işlemleri, Long / Short ise yön bazında brüt sonuçları gösterir. Performans yanındaki Son İşlemler, GenelBakış2 ile aynı son beş kaydı işlem ID’si, giriş zamanı, yön ve net K/Z ile gösterir. Açık işlem işaretlenir ve satır seçimi ortak işlem ayrıntılarını açar. Başlıkta piyasa ve para birimi stratejinin, koşum zamanı bar sayısının yanındadır.
- GenelBakış2 sekmesinde sermaye ve zirveden düşüş grafikleri günlük kapanışlara dayanır. Maksimum düşüş kartı motorun bar bazlı metriğini gösterir. İşlem istatistikleri kapalı pozisyonları kapsar. İşlem geçmişinde açık pozisyon ayrıca gösterilir.
- Bölüm başlığındaki ilgili rapor adları STB içinde saklanan rapor profilinden alınır. Adların görünmesi dosyaların diskte bulunduğunu göstermez. Ayrı raporu olmayan bölümlerde results.json içindeki alan belirtilir.
- Grafiğin sağ araç çubuğunda Pine Editörü altındaki Report Viewer simgesi seçili koşumun inputs/binaries kopyasını ayrı süreçte açar. İstek yalnızca grafiğin kendi koşum kimliğiyle eşleşirse kabul edilir. TXT ve CSV kuyruğu beklenmez. STB yoksa uyarı verilir.
- İşlem Geçmişi giriş zamanına göre iki tarih arasını (iki gün dahil) veya koşumun son barından geriye saat, gün, hafta, takvim ayı ve yıl aralığını süzer. Arama, yön, sonuç ve zaman filtrelerinden sonra ilk N işlem eskiden yeniye, son N işlem yeniden eskiye sıralanır. Sayfalama bu seçime uygulanır. Değişim % komisyon öncesi yönlü fiyat değişimini iki ondalıkla gösterir.
- İşlem Geçmişi açılınca /history/{id} seçili STB’deki Performances.Rows alanlarından tablo için gerekli değerleri getirir. Web/history.js tarayıcıda ID, net sonuç, süre, bar, MAE/MFE, giriş saati, gün, çıkış nedeni ve komisyon etkisini filtreler. En iyi/kötü N kapalı işlem net K/Z ile sıralanır. Ayarlar görünür sütunları belirler. Satırdaki işlem numarası bilgileri, çift tıklama ise seçilen arşivin /ohlc/{id} üzerinden gelen barlarını giriş ve çıkış işaretleriyle açar. Son arşivin fiyat verisi grafik ve risk görevleriyle aynı okumadan elde edilip bellekte tutulur.
- Performans New, İşlem Geçmişi’nin ardından gelir. /performance-file/{id} yalnızca katalogdaki SingleTraderPerformans.txt dosyasını okur. Dosyanın üretim zamanı arşivden bağımsızdır. Sekme açıldığında 18 sütun TXT sırasıyla ayrıştırılır. KontratSayisi alanı Quantity, Bakiye Puan ve Getiri Puan ise brüt parasal değerlerdir. Açık satırda kapanış alanları son değerlemeyi gösterir. Kâr filtresi ve sıralama brüt sonuçları kullanır. Mevcut Performans dönem özeti olarak korunur.
- İki tabloda özet oranları filtrelenen kapanmış işlemlerden, tutarlar seçimin tamamından hesaplanır. Sütun sıralaması, genişlik ayarı, sayfa boyutu ve görünür sütunlardan tüm filtrelenmiş sonuçları CSV olarak indirme desteklenir.
- Performans sekmesindeki Dönemsel Performans tablosu SingleTrader ve MultipleTrader hesaplarında ortak çalışır. 1–4 saatlik gruplar arşivdeki bar saatleri ve komisyon sonrası net özsermaye üzerinden oluşturulur. Saat aralıkları gece yarısından başlar. 1–5 işlem günü, pazartesi başlayan 1–4 hafta, 1–11 ay ve 1 yıl seçenekleri günlük kayıtlardan hesaplanır. Sabit dönem görünümünde ilk ve son grup eksik dönem içerebilir.
- Varsayılan kayan pencere görünümünde her satır bir saat, işlem günü, hafta veya ay ilerler. 1 yıl seçimi 12 aylık pencerelerle ay ay ilerler. Seçilen sayıda ardışık birim gerekir. Hafta sonu ve seans araları saatlik pencerelerde birleştirilmez. İlk veya son birimdeki mevcut barlar kullanılır. Örtüşen dönemlerin kârları toplanmaz.
- Dönem net kârı son özsermaye ile ilk özsermayenin farkıdır. Varsayılan yüzde koşum başı sermayeye göre hesaplanır. Dönem başı sermaye seçeneğinde ilgili dönemin başlangıç değeri kullanılır. Payda sıfır veya negatifse yüzde tanımsızdır. Tarih filtresi aralıkla kesişen dönemleri tam olarak gösterir. Net sonuç filtresi kârlı, zararlı ve başabaş dönemleri ayırır. Sayfa başına 100 dönem en yeniden eskiye sıralanır.
- TXT ve CSV sekmesi outputs/logs altındaki güncel dosyaları seçilen arşivden bağımsız listeler. İşlem Geçmişi ve Dönemsel Performans tablolarında sayfa sayısı seçili filtreye veya döneme göre hesaplanır. TXT ve CSV önizlemesinde sayfa başına en çok 100 satır ve 512 KB okunur. İlk sayfa bekletilmeden gösterilir. Seçilen dosyanın toplam sayfa sayısı aynı sınırlarla ayrı bir istekte hesaplanır. Dosya sekmesi açıkken liste üç saniyede bir güncellenir. Arşiv listesini güncellemek için Yenile kullanılır.
- Tarayıcı yalnızca yerel sunucuya bağlanır. Rapor ekranı mevcut grafik ve konsol uygulamalarından bağımsızdır.

### Optimizasyon sonuçları

[OptimizationViewer](OptimizationViewer.md), ReportViewer işleminin ayrı bir sayfasıdır. 9h veya etkileşimli tarama sırasında V ile açılır. Sonuç takibi motoru yeniden çalıştırmaz. HeatMap sayfası iki tarama parametresine göre kayıtlı metrikleri gösterir. Metrik Karşılaştırma varsayılan olarak ortak koşum numarasına göre sekiz çıktıyı dört sırada izler. Ortak Y metriği veya tamamen bağımsız eksenler de seçilebilir. Tarayıcıdaki metric-comparison.js kayıtlı satırları ve ortak filtreleri kullanır. İsteğe bağlı paralel optimizasyonda her çalışan ayrı SingleTrader kullanır ve sonuçları motor aday sırasıyla kaydeder. Kullanıcının seçtiği tek aday için Core içindeki OptimizationReplay güncel ayarlarla yeniden koşum yapabilir.

## Walk-Forward Optimization

[Walk-Forward](WalkForward.md) için [19] etkin SingleTrader optimizasyon planını zaman sıralı eğitim ve sınama dilimlerine uygular. [19b] teyitli tekli, [19c] teyitli çoklu hesapları tarar. Üç akış da paralel çalışmayı ve kesintiden devamı destekler. [19a] tamamlanan kayıtları açar. Strateji karşılaştırması, işlem sırası, korelasyon ve maliyet analizleri [Strategy Comparison Viewer](StrategyComparison.md) belgesindedir.
