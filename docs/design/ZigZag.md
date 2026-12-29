# Çoklu ZigZag analizi

## Çalıştırma

Ana menüde **[9] ZigZag Analysis** doğrudan koşumu başlatır. Alternatif olarak menüden 8’i seç, ardından `04_ZigZagAnalysis.csx` yaz. Enter ile listeyi açıp dosyayı seçmek de mümkün. [Script](../../codes/inputs/scripts/runs/04_ZigZagAnalysis.csx) AppConfig.json içindeki ReadData seçimini okur ve etkin sembol ile periyodu işler. SingleTrader ve optimizasyon çalışmaz. Grafik etkinse hesaplanan veri doğrudan LightweightCharts ile açılır. Otomatik koşum için [CSX ayarları](RunScripts.md) geçerlidir.

[ZigZagConfig.json](../../codes/inputs/configs/appConfig/ZigZagConfig.json) her script çağrısında tekrar okunur.

- DeviationPercents yüzde cinsinden pozitif, benzersiz eşiklerdir. 0.05 değeri yüzde 0,05 anlamına gelir. Listedeki sıra tablo sırasıdır. Varsayılan liste refProje’de etkin 23 profili kapsar.
- DefaultVisiblePercents grafikte başlangıçta görünecek yüzdeleri belirler. Varsayılan liste [1, 2, 3, 4, 5]. **ZigZag Profilleri → Defaults** sapma liste filtresini temizler, bu yüzdelerdeki mevcut profilleri açar ve diğerlerini gizler. Boş liste tümünü gizler. Dolu listenin hiçbiri grafikte bulunmuyorsa ilk profil açılır. Grafik açıldığında [9i] de güncel yapılandırmayı kullanır. Okunamazsa arşivin ayarlarına döner. Renkler, düzenlenmiş sapmalar ve kalite ayarları korunur.
- IncludeUnconfirmedLastPivot varsayılan olarak false. True olduğunda her profilin son açık ucu tabloya ve sayılara girer. Bu durumda ayrıntı dosyasında Confirmed 0 ve ConfirmationBarNo boş olur.
- LeftBarCount ve RightBarCount merkez barın solunda ve sağında kaç bar gösterileceğini bağımsız belirler. Sıfır veya pozitif tam sayı girilir. Varsayılan değerler 2 ve 2’dir.
- WriteTxt ve WriteCsv bar matrisini, WritePivotCsv ve WritePivotTxt dönüş listesini, WriteNeighborTxt ve WriteNeighborCsv ayrı komşu tablolarını yönetir. SaveBinary varsayılan olarak açıktır. En az bir çıktı etkin olmalıdır.

## Grafik ve arşiv

- **[9] ZigZag Analysis** Current ve etkinse ZZB yedeği hazır olduğunda bellekteki barları ve dönüşleri açar. Grafik sunucusunun adresi konsola ve loga yazılır. Bu, koşumun anlık görüntüsüdür. Yeni fiyat akışı yoktur. AppConfig.json içindeki AppSettings.ChartConfig.Enabled 0 ise yalnızca dosya üretilir. ChartConfig.json içindeki LightweightCharts ayarları tarayıcı açılışını ve panel ölçülerini belirler.
- **[9i] Plot ZigZag Archive** geçmiş koşumları yeniden hesaplamadan açar. Enter en yeniyi, sıra numarası ilgili koşumu seçer. 0 menüye döner. Archive altındaki ve önceki sürümlerde doğrudan kökte tutulan tarihli klasörler taranır. Current koşumu Run.json içindeki kimliğiyle listeye katılır. Çıktı ve yedek koşum kimliği ile birleştirilir. Sırasıyla tarihli klasördeki ZigZag.zzb, inputs/binaries/zigzag altındaki koşum kimlikli .zzb ve eski CSV çifti denenir. CSV yolu aynı klasörde ZigZagPivotLists.csv, ZigZagPivots.csv, Summary.json ve ZigZagConfig.json gerektirir.
- [ZigZagChartData](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagChartData.cs) ZZB1 sürümünde üst bilgiyi, ayarları, barları ve profil başına işaretli (BarNo + 1) ile teyit indeksini saklar. Eksi işareti dip, artı işareti tepedir. Teyit indeksi −1 açık uçtur. SaveBinary kapalıysa bellekteki grafik çalışır. Daha sonra açabilmek için iki CSV çıktısını da etkin tut.
- Grafik ortak LightweightCharts şablonunun ZigZag görünümünü ve ayrı yerleşim anahtarını kullanır. SingleTrader grafiği ZigZag kaynaklarını yüklemez. OHLC üzerindeki ilk seçim DefaultVisiblePercents alanına göre yapılır. Profiller düğmesi çizgileri ve işaretleri yönetir. Renkli yüzde düğmesi okların izleyeceği profili seçer. En az profil filtresi aynı yönü bildiren profil sayısına göre çizgileri ve gezinmeyi sınırlar. Ham kayıtlar değişmez.
- Alt panel başlığında **Tüm profiller** (varsayılan) veya **Görünür profiller** seçilir. İkinci seçenek OHLC üzerinde açık olan profilleri sayar, grup gizliyken sayaçlar sıfırdır. Seçim bar ayrıntısındaki sayılara ve skora da uygulanır. Kalite ölçümlerinin referans profilleri değişmez. Panel dip sayısını negatif (yeşil), tepe sayısını pozitif (kırmızı) gösterir. Birleştirilmiş mumlarda her yönün en yüksek sayısı kullanılır. Muma tıklayarak veya Bar alanına numara girerek komşuları, fiyatları ve teyit bilgisini incele. Bar numaraları özgün seriye aittir. Renko dönüşümünde özgün indeks eşleşmediği için ZigZag gizlenir.

Trend, Kalite, İstatistikler, Dönüş Analizi ve Export pencerelerini üst başlığından sürükleyebilirsin. Ortak grafik pencereleri de aynı davranışı kullanır. Sembol aramasında büyüteçten tutabilirsin. Pencere konumu ekran sınırları içinde tutulur.

### Profil kontrolleri

Bar Kopyala ve grafik CSV aktarımı her görünür profil için çizgi değerini ve Dip/Tepe kodunu verir. Kod 0 ise dönüş yoktur, -1 dip, 1 tepe, 2 aynı barda iki dönüş anlamına gelir. Alt panel açıksa dip ve tepe sayıları seçili sayım kapsamıyla aktarılır. Analiz koşumunun dosya biçimleri değişmez.

- ZigZag görünümünde hacim başlangıçta gizlidir. Hacim satırının gözüyle tekrar açılabilir. Altında tek ZigZag satırı bulunur. Grup gözü seçili çizgileri geçici olarak gizler ve aynı seçimi geri getirir. Başlık, ayar düğmesi ve araç çubuğundaki Profiller düğmesi aynı ortalanmış paneli açar. Profiller yapılandırmadaki sırayla sütun başına 15 satır halinde gösterilir. 16. profil sağdaki sütunun ilk satırında başlar. 23 profilin her biri için göz, ayarlar ve kaldır düğmeleri bulunur. Kaldırılan profil artı düğmesiyle geri eklenebilir. Tümünü göster ve Tümünü gizle toplu seçim yapar.
- Tümünü Gizle yanındaki Filtre, sapma yüzdesi için <, ≤, =, ≥, > veya iki ucu dahil aralık seçer. Virgül ve nokta kabul edilir. Yazarken yalnızca liste süzülür. Grafiğe uygula eşleşen OHLC çizgilerini seçer. Temizle listeyi sıfırlar, çizgi seçimi korunur. Tümünü Göster süzgeci temizler ve tüm çizgileri açar. Alt panel sayıları seçilen sayım kapsamına bağlıdır.
- Paneldeki D ve T imlecin bulunduğu bara kadar kaydedilmiş son dip ve tepe fiyatlarını gösterir. Nokta dönüşün o barda olduğunu belirtir. Teyit gecikmesi Komşular penceresinden izlenir. Profiller, Komşular ve Ayarlar başlıklarından taşınabilir.
- İmleç çizgiye yaklaştığında isabet eden profiller kendi renkleriyle en yakından başlayarak listelenir. Seçim ekranda çizilmiş doğru parçalarına göre yapılır. Tıklama eşleşmeleri Komşular penceresine ekler ve OHLC üzerindeki en yakın etkin profili gezinme için seçer.
- Dönüş etiketi BarNo, fiyat ve yüzde değişimini gösterir. Değişim aynı profilin bir önceki ham dönüşüne göre 100 × (yeni fiyat − önceki fiyat) / |önceki fiyat| olarak hesaplanır. Örneğin 100’den 100,25’e geçiş +0.25% olur. İlk noktada ve önceki fiyat sıfırsa yüzde gösterilmez. Yakınlaştırma veya ekrandaki fiyat aralığı yüzdeyi değiştirmez.
- Başlığa veya ayar simgesine tıklayarak sapma, renk, kalınlık, çizgi biçimi ve işaretler değiştirilebilir. Grafik `/zigzag/quality` isteğinde açık profillerle birlikte gizli profillerin de güncel sapmalarını gönderir. Kayıtta bulunan eşiklerin dönüşleri yeniden kullanılır. Diğer eşikler için PriceAction.ZigZag tam seride çalışır. Önizleme alt paneli ve ortak dönüşleri günceller. Değişiklikler açık grafikle sınırlıdır. CSV, ZZB ve yapılandırma korunur.
- Başlığı başka panele sürüklemek profili taşır. Ctrl ile sürüklemek kopyalar. Aynı profilin kopyaları parametre ve çizgi ayarlarını paylaşır. Alt panelde fiyat için ayrı ölçek kullanılır.

## Genel Değerlendirme

[ZigZagOverview](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagOverview.cs) seçili bar kapanışını, seçim yoksa son kapanışı özetler. Kısa ölçek %1 ve altını, orta ölçek %1 ile %5 arasını, uzun ölçek %5 ve üstünü kapsar. Aynı periyottaki tüm profiller kullanılır. Her grupta yükselen ve düşen profil sayıları karşılaştırılır. Genel yorum bu farkın yönüyle Dönüş Analizi puanının yönünü karşılaştırır. Destek, direnç ve yön puanı Dönüş Analizi ile aynıdır.

Tablo yalnızca bu kapanışta yeni teyit edilen dip ve tepeleri listeler. Bağlantı dönüşün oluştuğu bara gider. Güç hesabında aynı bar ve yönde yalnızca o ana kadar teyit veren profiller sayılır. Bu yüzden geçmişin tamamını kullanan Kalite penceresindeki puan farklı olabilir. Grafik filtreleri ve tolerans bu özeti etkilemez.

## Trend

**[9] veya [9i] → Trend** seçili bar kapanışını gösterir. Bar seçilmediyse son bar kullanılır. [ZigZagTrend](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagTrend.cs) yalnızca düğmeye basıldığında çalışır. Güncel sapmaların tamamını kullanır. Kalite filtresi, profil görünürlüğü ve alt panel sayım seçimi trend hesabını etkilemez. Yalnızca seçili bara kadar teyit edilen dönüşler hesaba katılır. Örneğin #566476 barında görülen %1 tepe ancak #566493 itibarıyla trend hesabına girer.

- Her profil için son iki teyitli tepe karşılaştırılır. Daha yükseği HH, daha düşüğü LH, eşiti EQH olur. Diplerde sırasıyla HL, LL ve EQL kullanılır.
- HH ve HL yükseliş, LH ve LL düşüş, diğer tamamlanmış çiftler yatay kabul edilir. Eksik veri çizgiyle gösterilir. Süre, yönün oluştuğu teyit barı dahil geçen bar sayısıdır.
- Önceki bar sonunda bilinen son tepenin üstünde veya son dibin altında ilk kapanış izlenir. Yönlü trendde aynı yönde kırılım BOS, karşı yönde kırılım CHoCH olarak kaydedilir. Yeni seviye teyit edilene kadar aynı kırılım tekrarlanmaz. Son kırılımın barı tabloda kalır. Tek başına bir kırılım yapısal yönü değiştirmez.
- Ortak yönü yükseliş ve düşüş bildiren profil sayılarının farkı belirler. Eşitlikte yön yoktur. Güç, bu farkın mutlak değerinin toplam profil sayısına oranının yüzdesidir. Bu basit ölçü profillerin yön konusunda ne kadar uzlaştığını gösterir. Pivot Strength ayrı bir ölçümdür.

## Kalite filtreleri

**[9] veya [9i] → Kalite** panelinde sekiz ölçüme alt ve üst sınır verilebilir. Sınırlar dahildir. Boş alan kısıtlama getirmez. Ölçüm hesaplanamıyorsa o ölçüme sınır konulduğunda dönüş elenir. Tüm koşulları geçen dönüşler çizgilerde, alt panelde, oklarla gezinmede ve komşu ayrıntılarında kullanılır. Üst çubuktaki **En az** ile paneldeki ortak profil alt sınırı aynı ayardır.

**Uygula** sonrasında panel tüm profillerde kalan dönüş sayısını, ham toplamı, dip ve tepe sayılarını gösterir. Aynı bardaki farklı profiller ayrı dönüşlerdir. **Sıfırla** tüm dönüşleri geri getirir. **Koşum ayarları** kayıtlı `ZigZagConfig.json` içindeki `Quality` değerlerini geri yükler. Bu ayar ZZB1 başlığında da saklanır. Eski kayıtlarda tolerans 0, ileri pencere 20 ve ortak profil alt sınırı 1 alınır. Diğer sınırlar boştur. Grafik üzerindeki değişiklikler koşum dosyalarına yazılmaz.

[ZigZagQuality](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagQuality.cs) grafik ve dışa aktarma için aynı ham seri üzerinde çalışır. [ZigZagQualityFeed](../../codes/src/AlgoTrade.LightweightCharts/ZigZagQualityFeed.cs) grafiğe yalnızca eşleşen dönüşleri ve ölçümlerini aktarır. Filtre kararı C# tarafında, ekran için yuvarlamadan önce verilir.

| Ölçüm | Hesap |
|---|---|
| Consensus | Dönüşün merkezinde ±ToleranceBars içinde aynı yönü bildiren farklı profil sayısı. Aynı profil her yön için en fazla bir oy verir. BarNo korunur, komşu dönüşler tek satırda birleştirilmez. |
| WeightedConsensusPct | 100 × katılan profillerin sapma yüzdeleri toplamı / tüm profillerin sapma yüzdeleri toplamı. |
| PriceChangePct | Bir önceki ham dönüşe göre işaretli yüzde. Filtre mutlak büyüklüğe uygulanır. |
| BarDistance | Aynı profilin ardışık iki ham dönüşü arasındaki bar farkı. Aynı barda sıfır olabilir. |
| ConfirmationDelay | Teyit barı − dönüş barı. Teyitsiz uçta boştur. |
| Strength | 0–100 arasında deneysel puan. 50 × ortak profil oranı + 0,25 × WeightedConsensusPct + 25 × min(1, \|PriceChangePct\| / (2 × profil sapması)). İlk dönüşte veya önceki fiyat sıfırsa boştur. |
| MfePct | Dip için en yüksek High ile yükseliş, tepe için en düşük Low ile düşüş yüzdesi. |
| MaePct | Dip için en düşük Low ile düşüş, tepe için en yüksek High ile yükseliş yüzdesi. |

MFE ve MAE dönüş fiyatına göre hesaplanır. Yalnızca dönüşten sonraki 1 ile ForwardBars arasındaki barlar kullanılır. Hareket ilgili yönde oluşmazsa sonuç sıfırdır. Pencere tamamlanmadığında veya dönüş fiyatı sıfırsa iki değer de boştur. **Gelecekteki barları kullanan bu ölçümler geçmişi incelemek içindir.** Toleransın sağ tarafı ve dönüş teyidi de merkez barda henüz bilinmeyebilir. Güç puanı bir başarı olasılığı vermez.

## İstatistikler

[ZigZagStatistics](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagStatistics.cs) açık grafiğin güncel sapmalarını kullanır. Hesap düğmeye basıldığında yapılır. Görünür profil sayısı sonucu değiştirmez. Bu pencereler arşive ek veri yazmaz.

- **Profiller** tüm seride kalite koşullarından geçen teyitli dönüşleri içerir. Mesafe ve teyit gecikmesi bar ortalamasıdır. Yükseliş ve düşüş, önceki ham dönüşten itibaren hesaplanan pozitif ve negatif hareketlerin ayrı ortalamalarıdır. Sıfır değişim bu iki ortalamaya girmez.
- **Başarı**, teyit kapanışından ForwardBars sonra dip için daha yüksek, tepe için daha düşük kapanış görülen örneklerin oranıdır. Eşit kapanış başarılı sayılmaz. Pencere tamamlanmamışsa dönüş sayıya girer, ölçülen örnek sayısına girmez. Bu ölçümde işlem, komisyon veya pozisyon modeli yoktur.
- **Güç grupları** tüm profillerdeki ölçülebilir dönüşleri 0–25, 25–50, 50–75, 75–100 olarak ayırır. Alt sınırlar dahil, üst sınırlardan yalnızca 100 dahildir. Geçmişe dönük filtreler sonucu etkileyebilir.
- **MFE / MAE** teyit yerine dönüş fiyatını başlangıç alır. Tam pencerelerin sıralı değerlerinde yukarı yuvarlanan yüzde 50 ve yüzde 90 sıraları gösterilir.
- **Erken teyit** seçili bar kapanışına kadar ham teyitleri kullanır. Bar seçilmediyse son bar alınır. Hedef başlangıçta varsa %5, yoksa en büyük sapmadır. Küçük profil aynı BarNo ve yöndeki dönüşü hedeften önce teyit ettiğinde eşleşme oluşur. Aynı anda gelen teyitler erken sayılmaz. Yakalama oranının paydası hedef dönüş sayısı, isabet oranının paydası küçük profilin uyarı sayısıdır. Ortalamada yalnızca eşleşen teyitlerin bar farkı kullanılır. Henüz kesinleşmemiş hedefler isabet oranını etkileyebilir.
- **Erken dönüş adayları** yalnızca seçili kapanışta yeni teyit veren küçük profillerdir. Hedef aynı dönüşü o ana kadar teyit etmişse listeden çıkarılır. İleri pencere, tolerans ve kalite filtresi kullanılmaz. Bar bağlantısı grafikte ilgili dönüşü açar.

## Dönüş Analizi

[ZigZagReversals](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagReversals.cs) seçili bar dahil o ana kadar olan OHLC ve hacim verisini kullanır. Bar seçilmediyse son bar alınır. Tablodaki Bar ve Teyit bağlantıları ilgili mumlara gider. Aşağıdaki değerler ilk sürüm için seçilmiş sabit yöntem tanımlarıdır.

| Yöntem | Hesap |
|---|---|
| Fractal ve Swing | Son 250 barda iki tarafta sırasıyla 2 ve 5 komşudan kesin yüksek tepe veya düşük dip aranır. Teyit sağ pencerenin sonunda gelir. Aynı mum iki yönü de verirse oy sıfırdır. |
| ATR ZigZag | İlk geçerli ATR kapanışından itibaren 2 × ATR(14) kadar kapanış hareketiyle yön başlar. İzlenen uçtan ters yönde güncel eşiğe ulaşan kapanış dönüşü teyit eder. |
| Donchian | Seçili kapanış önceki 20 barın en yüksek High veya en düşük Low sınırının dışındaysa ilgili yönde oy verir. |
| RSI ve MACD uyumsuzluğu | Ardışık aynı yönlü Fractal noktalarında daha düşük dip ile yükselen gösterge veya daha yüksek tepe ile düşen gösterge aranır. RSI(14) ve MACD(12,26) çizgisi ayrı değerlendirilir. |
| Hacim | Önceki 20 barın pozitif hacim ortalamasının en az 1,5 katında kapanış değişiminin yönü kullanılır. |
| Destek / direnç | Dip ve tepeler ayrı sıralanır. İlk seviyeden en çok yarım ATR uzaklıktaki noktalar kümelenir. En az iki noktanın ortalaması alınır. Kapanışın altında en yakın destek, üstünde en yakın direnç seçilir. Mum yarım ATR içinde yalnızca bir bölgeye temas ettiğinde ilgili oy verilir. |

Son 20 barda teyit edilen en güncel Fractal, Swing, ATR ve iki uyumsuzluk sonucu oy verir. Diğer üç yöntem seçili bara bakar. Yukarı +1, aşağı −1 ve eksik veya nötr sonuç 0 sayılır. −8 ile +8 arasındaki deneysel toplam, yöntemlerin yön birliğini gösterir. Yöntemler birbirinden bağımsız değildir. Puan bir olasılık veya doğrulanmış işlem sinyali değildir.

## Grafikten dışa aktarma

[9] ve [9i] grafiklerinde **ZigZag Profilleri → Export** ile seçim yapılır. Tüm profiller, OHLC üzerinde görünür olanlar veya sapma filtresine uyanlar seçilebilir. **Kalite filtresini uygula ve dönüş ölçümlerini ekle** seçeneği, kalite kısıtları veya özel pencere ayarları varsa işaretli açılır. İşaret kaldırıldığında ham dönüşler ve eski dosya biçimi kullanılır.

- Kalite etkinse üç tabloda da yalnızca geçen dönüşler işaretlenir. PivotLists ve Neighbors her bar için bir satır tutar. Result ile Score yalnızca dışa aktarılan profillerin o bardaki eşleşmelerini sayar.
- ZigZagPivots.csv ve ZigZagPivots.txt sonuna yukarıdaki sekiz sütun eklenir. Ortaklık hesabı gizli profilleri de içerir. Ölçümler seçim dışındaki barları da kullanarak grafikteki değerleri korur.
- ExportConfig.json içinde QualityApplied seçeneğin durumunu, Settings.Quality kullanılan sınırları, ReferenceProfiles kalite hesabına katılan tüm sapmaları, Settings.DeviationPercents ise dosyalara yazılan profilleri belirtir.

Tüm barlar, görünür aralık, elle girilen BarNo değerleri veya Grafikten seç ile iki sınır kullanılabilir. Grafikte Başlangıç ve Bitiş çizgilerini yerleştirip Capture ile seçimi onayla. Her iki sınır dahildir. Özgün bar indeksleri korunur. Geçmiş dönüşün teyit barı seçimin dışında olabilir. Komşu fiyatlarında seçim dışındaki alanlar boş kalır.

[ZigZagExport](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagExport.cs) grafiğin barları ile kayıtlı dönüşlerini kullanır. Yeni sapma değerlerini tam seride hesaplar. PivotLists, Pivots ve Neighbors tablolarından seçilenler CSV ve/veya TXT olarak `codes/outputs/zigzag/Exports` altında benzersiz bir klasöre yazılır. ExportConfig.json sembolü, aralığı ve ayarları saklar. Otomatik çıktı ayarları, Current ve Archive değişmez.

## Hesap ve çıktılar

[ZigZagAnalysis](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagAnalysis.cs) mevcut PriceAction.ZigZag hesabını kullanır. İlk kapanışa göre eşik aşıldığında yön belirlenir. Yukarı yönde en yüksek High, aşağı yönde en düşük Low izlenir. Ters hareket eşik yüzdesine ulaştığında dönüş kesinleşir. Uç önceki bardaysa sonraki barın karşı ucu teyit için yeterlidir. Yeni uç aynı bardaysa iki ucun sırası da bilinmelidir. Dip için Open = Low veya Close = High, tepe için Open = High veya Close = Low gerekir. Aksi durumda aday sonraki bara taşınır. Daha uç bir fiyat gelirse aday güncellenir.

Karşı uç bir sonraki yönün başlangıç fiyatıdır. Kapanış sadece eşik kadar geri geldiyse karşı ucun hangi sırada oluştuğu hâlâ bilinmeyebilir. Bu yüzden bazı gerçek dönüşlerin teyidi gecikebilir veya aday yer değiştirebilir. Alt periyot dosyası kullanılmaz. Yeni koşumlar ve yeni hesaplanan profil önizlemeleri bu kuralı kullanır. Kayıtlı ZZB ve CSV olayları açılırken yeniden hesaplanmaz. Eski bir arşive farklı bir sapma eklenirse o yeni profil güncel kuralla hesaplanır.

[RunOutput](../../codes/src/AlgoTrade.Core/Trading/RunOutput.cs) çıktıları geçici klasörde hazırlar. Başarılı koşumda önceki Current klasörü kopyalanmadan codes/outputs/zigzag/Archive/<koşum> altına taşınır. Yeni klasör Current olur. Run.json içindeki RunId, ZZB yedeğinin adına karşılık gelir. Kapalı çıktılar eski koşumun arşivinde kalır. Summary.json sembol, periyot, bar, profil ve dönüş sayılarını içerir. ZigZagConfig.json etkin ayarların kopyasıdır.

- ZigZagPivotLists.txt hizalı tablo, ZigZagPivotLists.csv aynı alanların noktalı virgülle ayrılmış halidir. Sayısal ondalık ayracı noktadır. BarNo etkin seride sıfırdan başlar.
- Önce BarNo, Date, Time, Open, High, Low, Close, Volume, Size gelir. Ardından her profil için bir ZZ sütunu bulunur. 0 dönüş yok, -1 dip, 1 tepe, 2 aynı profil ve barda her iki dönüş anlamındadır. 2 bir ağırlık değildir.
- Dip ve Tepe ilgili olayı bildiren profil sayılarıdır. Result örneğin 3D,2T biçimindedir. Score = Tepe − Dip. Çift olay iki sayaca da eklenir ve skora net katkısı sıfırdır. DipPct ve TepePct ayrı ayrı profil sayısına bölünür, toplamları 100 olmak zorunda değildir. DipPrice ve TepePrice ilgili olay varsa Low ve High değerlerini taşır.
- ZigZagNeighbors.csv ve sekmeyle ayrılmış ZigZagNeighbors.txt bar matrisini aynen içerir. Sonuna her profil için ayrı Dip ve Tepe grupları eklenir. Her grupta −2, −1, 0, +1, +2 ofsetlerinin her biri için Low, Close, High yazılır. Merkez o profilin dönüş bildirdiği BarNo değeridir. İşaret 2 ise iki grup da doldurulur. Dönüş olmayan yön, profil veya seri dışındaki barlar boş kalır. 23 profil ve ±2 için 40 + 23 × 2 × 5 × 3 = 730 sütun vardır. Result ve Score komşu fiyatlarını etkilemez. Pozitif ofsetler gelecek fiyatlarını içerir ve merkez bardaki model girdisi olarak kullanılmamalıdır.
- ZigZagPivots.csv ve hizalı metin karşılığı ZigZagPivots.txt profil başına her dönüş için ayrı satır içerir. DeviationPercent, BarNo, Date, Time, Type, Price, ConfirmationBarNo ve Confirmed alanları bulunur. Geçmiş dönüşün hangi barda bilinebildiğini ConfirmationBarNo gösterir. Pivot ve bunlardan türetilen sayımlar geçmişe dönük etiketlerdir. Model girdilerinde gelecek bilgisi olarak kullanılmamalıdır.

[refProje](refProje/Gorsellestirme.md#zigzagmatrixexportercs) son dizi değerini dışa aktarır. Burada olaylar hesaplanırken kaydedildiği için aynı barın iki dönüşü ve açık ucun üzerine yazacağı teyitli dönüş de korunur. Göstergenin tek değerli dizisinde açık uç aynı bardaki teyitli dönüşün üzerine yazılmaz.

## Doğrulama — 27 Aralık 2026

Ayrı uygulama kopyasında VIP-X030-T, 05, All ile 567.983 bar ve 23 profil işlendi. Komşu fiyat sütunları eklenmeden önce TXT ve CSV’de tüm satırlar ve 40 sütun karşılaştırıldı. Ayrıntıdaki 1.260.141 olay matrisle karşılaştırıldı. 630.064 dip ve 630.077 tepe profil bazındaki toplamdır. 323.714 hücre çift olay içerdi. 88 barda tüm profiller dip, 91 barda tüm profiller tepe bildirdi. Bu sayımlar ters yönde hiçbir olay bulunmadığını garanti etmez.

Kalite alanı bulunmayan eski bir ZZB1 kaydında üç senaryo bağımsız hesapla karşılaştırıldı. Varsayılanlarla 1.260.141 dönüş korundu. ±2 bar tolerans, 10 ileri bar, en az 5 profil ve en az 5 bar mesafeyle 18.109 dip ve 18.846 tepe kaldı. ±5 bar, 1 ileri bar, en az 3 profil ve en az 0 bar mesafeyle 1.164.925 dönüş kaldı. 4900–5099 aralığında beş görünür profille ikinci senaryoda 200 bar ve 11 dönüş dışa aktarıldı. [Otomatik testler](../../codes/tests/AlgoTrade.Tests/ZigZagQualityTests.cs) eski başlıkları, yönleri, sınırları ve dosya tutarlılığını kapsar.

### 28 Aralık 2026

567.983 barlık ayrı grafik testinde 23 profil ve 253 profil çifti bağımsız hesapla karşılaştırıldı. #566476 için tüm profillerde 6, varsayılan görünür profillerde 1 tepe görüldü. Özel görünürlük listesiyle Defaults ve sürükleme denendi. [Trend testleri](../../codes/tests/AlgoTrade.Tests/ZigZagTrendTests.cs) ve [rapor testleri](../../codes/tests/AlgoTrade.Tests/ZigZagReportTests.cs) teyit zamanını, eşleşmeleri, gelecek barların etkisini ve kısa serileri kapsar.

## Erken aday kontrolü

29.12.2026 kontrolünde her serinin son 10000 barı ve ZigZagConfig içindeki 23 sapma profili kullanıldı. 5 dakikalık veriler 21.07.2026, 60 dakikalık veriler 05.12.2022 tarihinde başlıyor. Tümü 11.12.2026 tarihinde bitiyor.

Her seride %1 profilinin teyit barlarından eşit aralıklı 12 örnek ile 789 bar aralıklı 12 kapanış seçildi. Her kapanışta tam seriyle bulunan erken adaylar, erken teyit özeti, yöntem oyları ve puan, seri o kapanışta kesilip yeniden hesaplandığında aynı kaldı. 96 karşılaştırmada fark yoktu. Genel Değerlendirme puanı, Dönüş Analizi puanı ve yöntemlerin oy toplamı da eşleşti.

| Seri | %1 uyarı | %5 hedef | Daha erken eşleşen | Ortalama öncülük (bar) | Pozitif / nötr / negatif puan |
|---|---:|---:|---:|---:|---|
| GARAN 5 dk | 400 | 13 | 13 | 201.62 | 15 / 2 / 7 |
| GARAN 60 dk | 3080 | 278 | 239 | 12.52 | 4 / 6 / 14 |
| THYAO 5 dk | 309 | 19 | 19 | 192.00 | 7 / 5 / 12 |
| THYAO 60 dk | 2163 | 175 | 160 | 20.74 | 13 / 2 / 9 |

İlk dört sayısal sütun tüm 10000 barı, puan dağılımı seçilen 24 kapanışı kapsar. Eşleşme aynı dönüş barını ve aynı yönü gerektirir. Örneğin GARAN 5 dakikada 13 hedefin tümü yakalansa da 400 uyarıdan yalnız 13’ü bu koşulu sağladı. Bu çalışma hesap tutarlılığını kontrol eder. Yön tahmininin başarısı ve işlem getirisi ölçülmedi.

## Sonraki aşamalar

1. Aynı bar içindeki çift olaylar için filtre kararını görsel örneklerle doğrula.
2. [Yön puanı ve erken aday tutarlılığı](#erken-aday-kontrolü) dört seride kontrol edildi.
3. Dönüş çevresinde −2, −1, 0, +1, +2 ve AL/SAT etiketlerini üret. Çakışan pencereleri ve seri sınırlarını ele al. Etiketleri grafikte göster.
4. OHLC, hacim ve geçmişe dayalı göstergelerle eğitim verisi oluştur. Zaman sıralı ayırma, model eğitimi ve SingleTrader testlerini planla.

Bu aşamalar henüz uygulanmadı.

## 563341 incelemesi

28.12.2026 tarihinde VIP-X030-T 5 dakikalık serinin 30.10.2026 18.00 etiketli barı incelendi. Bar numaraları sıfır tabanlıdır. Arşiv `20261228_003705_080_b0252a3811b04df89b1e354911a1e81b` içindeki ZigZag.zzb ve ZigZagPivots.csv ile VIP-X030-T 01 ve 05 CSV verileri kullanıldı. Aşağıdaki gözlemler değişiklikten önce kaydedilen olayları açıklar.

### Kapanışta bilinenler

23 profilden 13’ü düşüş, 4’ü yükseliş, 6’sı yatay yön gösterdi. Kapanış 13461 ile önceki 20 barın en düşüğü olan 13480’in altındaydı. Dönüş puanı 0/8 idi. Fractal, RSI ve MACD pozitif oyu aynı eski dipten aldı. Swing, ATR ve Donchian negatif oy verdi.

| Bar | En düşük | Kapanış | RSI (14) | MACD (12,26) |
| --- | ---: | ---: | ---: | ---: |
| #563320 | 13651 | 13663 | 40,11 | −12,43 |
| #563332 | 13627 | 13658 | 43,21 | −9,42 |
| #563341 | 13450 | 13461 | 22,29 | −56,90 |

İlk iki dip arasındaki pozitif uyumsuzluk #563334’te teyit edildi. ZigZagReversals.At son 20 bardaki son teyidi saydığı için #563335’te önceki dip kırıldıktan sonra da bu oylar sürdü. #563341’de iki gösterge de önceki dipteki seviyesinin altındaydı. Bu barın ±2 fractal teyidi ancak #563343’te geldi.

### Aynı barın içindeki olay sırası

PriceActionIndicators.ZigZag dip ararken önce en düşüğü güncelliyor, ardından aynı barın en yükseğini kullanarak yükseliş yüzdesini ölçüyor. #563341’de en yüksek 13484 saat 18.00’da, en düşük 13450 saat 18.04’te görüldü. Son dakikanın en yükseği 13463, kapanışı 13461. %0,05 eşiği kapanışla aşılmıştı. %0,2 için gereken 13476,90 seviyesine dipten sonra ulaşılamadı. Buna rağmen arşiv iki profili de aynı barda teyitli gösteriyor. %0,1 teyidi #563342’de geldi.

02.01.2026’dan #563341 dahil 31269 adet beş dakikalık bar tarandı. Yalnızca %0,2 profilinde dönüş ve teyit barı aynı olan kayıtlar seçildi. Her birinde beş dakikanın beş ayrı bir dakikalık kaydı bulundu ve birleştirilen OHLC eşleşti. İlk uç dakikasının kapanışı veya daha sonraki dakika aralığı eşiği geçtiyse hareket doğrulandı. Eşiğe yalnızca uç dakikasının içinde erişilmiş ve kapanışla sıra kanıtlanamamışsa belirsiz sayıldı. Uç dakikası dahil kalan sürede eşiğe hiç erişilememişse hareket imkânsız sayıldı.

| %0,2 aynı bar teyidi | İncelenen | Sırası doğrulandı | Belirsiz | Uçtan sonra eşik görülmedi |
| --- | ---: | ---: | ---: | ---: |
| Dip | 2402 | 854 | 191 | 1357 |
| Tepe | 2337 | 869 | 197 | 1271 |

Bu sayılar aynı barda teyit edilen alt kümeye aittir. Sadece beş dakikalık kapanışı kullanmak 854 doğrulanmış dipten 466’sını, 869 doğrulanmış tepeden 536’sını korurdu. Bu karşılaştırma mevcut olaylar üzerinde yapılmıştır. Algoritma değişince sonraki dönüş dizisi de değişebilir.

### Sonraki kontrat geçişi

#563342 kapanışı 13468, #563343 açılışı 14101. Sürekli serideki 633 puanlık boşluk %4,70’tir. Yerel iDeal VIP 05 verisinde aynı zaman kodlarında F_XU0301226 kapanışı 14112 ve açılışı 14101 idi. Aralık kontratında fark −11 puan (%−0,078). Sürekli seri ile Aralık kontratının OHLC ve lot değerleri geçişten önceki 43 barda hiç eşleşmedi, #563343’ten itibaren 4192 bar boyunca kesintisiz eşleşti. Önceki kontratın ayrı dosyası bulunmadı.

#563343’te %0,5 ile %5 arasındaki 10 profil #563341 dibini teyit etti. Bu teyitler vade geçişinden etkileniyor. Aynı kontratta gerçekleşmiş bir yükselişin kanıtı olarak kullanılamaz.

### Değişiklik sonrası kontrol

Aynı arşivdeki 567983 barın 23 profili yeniden hesaplandı. Aynı bar teyitlerinde sırası belirsiz uç çifti ve ardışık karşıt dönüşlerde profil eşiğinin altında fiyat farkı bulunmadı. #563341 dibini %0,05 ve %0,1 profilleri #563342’de, %0,2 profili #563343’te teyit etti. %0,2 teyidi artık vade geçişinden etkileniyor.

Kontrat geçişini etiketleme ve Genel Değerlendirme’de oyların kaynak ve teyit barlarını gösterme önerileri henüz uygulanmadı.
