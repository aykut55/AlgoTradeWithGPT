# Çoklu ZigZag analizi

## Çalıştırma

Ana menüde **[9] ZigZag Analysis** doğrudan koşumu başlatır. Alternatif olarak menüden 8’i seç, ardından `04_ZigZagAnalysis.csx` yaz. Enter ile listeyi açıp dosyayı seçmek de mümkün. [Script](../../codes/inputs/scripts/runs/04_ZigZagAnalysis.csx) AppConfig.json içindeki ReadData seçimini okur ve etkin sembol ile periyodu işler. SingleTrader ve optimizasyon çalışmaz. Grafik etkinse hesaplanan veri doğrudan LightweightCharts ile açılır. Otomatik koşum için [CSX ayarları](RunScripts.md) geçerlidir.

[ZigZagConfig.json](../../codes/inputs/configs/appConfig/ZigZagConfig.json) her script çağrısında tekrar okunur.

- DeviationPercents yüzde cinsinden pozitif, benzersiz eşiklerdir. 0.05 değeri yüzde 0,05 anlamına gelir. Listedeki sıra tablo sırasıdır. Varsayılan liste refProje’de etkin 23 profili kapsar.
- IncludeUnconfirmedLastPivot varsayılan olarak false. True olduğunda her profilin son açık ucu tabloya ve sayılara girer. Bu durumda ayrıntı dosyasında Confirmed 0 ve ConfirmationBarNo boş olur.
- LeftBarCount ve RightBarCount merkez barın solunda ve sağında kaç bar gösterileceğini bağımsız belirler. Sıfır veya pozitif tam sayı girilir. Varsayılan değerler 2 ve 2’dir.
- WriteTxt ve WriteCsv bar matrisini, WritePivotCsv ve WritePivotTxt dönüş listesini, WriteNeighborTxt ve WriteNeighborCsv ayrı komşu tablolarını yönetir. SaveBinary varsayılan olarak açıktır. En az bir çıktı etkin olmalıdır.

## Grafik ve arşiv

- **[9] ZigZag Analysis** tarihli arşiv ve etkinse yedek hazır olduğunda bellekteki barları ve dönüşleri açar. Güncel dosyalar Current altına aynı anda arka planda kopyalanır. Menüye dönmeden önce kopyalama beklenir. Grafik sunucusunun adresi konsola ve loga yazılır. Bu, koşumun anlık görüntüsüdür. Yeni fiyat akışı yoktur. AppConfig.json içindeki AppSettings.ChartConfig.Enabled 0 ise yalnızca dosya üretilir. ChartConfig.json içindeki LightweightCharts ayarları tarayıcı açılışını ve panel ölçülerini belirler.
- **[9i] Plot ZigZag Archive** geçmiş koşumları yeniden hesaplamadan açar. Enter en yeniyi, sıra numarası ilgili koşumu seçer. 0 menüye döner. Archive altındaki ve önceki sürümlerde doğrudan kökte tutulan tarihli klasörler taranır. Current sabit kopya olduğu için listede ayrıca gösterilmez. Çıktı ve yedek koşum kimliği ile birleştirilir. Sırasıyla tarihli klasördeki ZigZag.zzb, inputs/binaries/zigzag altındaki koşum kimlikli .zzb ve eski CSV çifti denenir. CSV yolu aynı klasörde ZigZagPivotLists.csv, ZigZagPivots.csv, Summary.json ve ZigZagConfig.json gerektirir.
- [ZigZagChartData](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagChartData.cs) ZZB1 sürümünde üst bilgiyi, ayarları, barları ve profil başına işaretli (BarNo + 1) ile teyit indeksini saklar. Eksi işareti dip, artı işareti tepedir. Teyit indeksi −1 açık uçtur. SaveBinary kapalıysa bellekteki grafik çalışır. Daha sonra açabilmek için iki CSV çıktısını da etkin tut.
- Grafik ortak LightweightCharts şablonunun ZigZag görünümünü ve ayrı yerleşim anahtarını kullanır. SingleTrader grafiği ZigZag kaynaklarını yüklemez. OHLC üstünde başlangıçta mevcut olan %1, %2, %3, %4 ve %5 çizilir. Hiçbiri yoksa ilk profil seçilir. Profiller düğmesi çizgileri ve işaretleri yönetir. Renkli yüzde düğmesi okların izleyeceği profili seçer. En az profil filtresi aynı yönü bildiren profil sayısına göre çizgileri ve gezinmeyi sınırlar. Ham kayıtlar değişmez.
- Alt panel tüm profillerin dip sayısını pozitif, tepe sayısını negatif gösterir. Birleştirilmiş mumlarda her yönün en yüksek sayısı kullanılır. Muma tıklayarak veya Bar alanına numara girerek komşuları, fiyatları ve teyit bilgisini incele. Bar numaraları özgün seriye aittir. Renko dönüşümünde özgün indeks eşleşmediği için ZigZag gizlenir.

### Profil kontrolleri

- ZigZag görünümünde hacim başlangıçta gizlidir. Hacim satırının gözüyle tekrar açılabilir. Altında tek ZigZag satırı bulunur. Grup gözü seçili çizgileri geçici olarak gizler ve aynı seçimi geri getirir. Başlık, ayar düğmesi ve araç çubuğundaki Profiller düğmesi aynı ortalanmış paneli açar. Profiller yapılandırmadaki sırayla sütun başına 15 satır halinde gösterilir. 16. profil sağdaki sütunun ilk satırında başlar. 23 profilin her biri için göz, ayarlar ve kaldır düğmeleri bulunur. Kaldırılan profil artı düğmesiyle geri eklenebilir. Tümünü göster ve Tümünü gizle toplu seçim yapar.
- Tümünü Gizle yanındaki Filtre, sapma yüzdesi için <, ≤, =, ≥, > veya iki ucu dahil aralık seçer. Virgül ve nokta kabul edilir. Yazarken yalnızca liste süzülür. Grafiğe uygula eşleşen OHLC çizgilerini seçer. Temizle listeyi sıfırlar, çizgi seçimi korunur. Tümünü Göster süzgeci temizler ve tüm çizgileri açar. Alt panel sayıları bütün profillere aittir.
- Paneldeki D ve T imlecin bulunduğu bara kadar kaydedilmiş son dip ve tepe fiyatlarını gösterir. Nokta dönüşün o barda olduğunu belirtir. Teyit gecikmesi Komşular penceresinden izlenir. Profiller, Komşular ve Ayarlar başlıklarından taşınabilir.
- İmleç çizgiye yaklaştığında isabet eden profiller kendi renkleriyle en yakından başlayarak listelenir. Seçim ekranda çizilmiş doğru parçalarına göre yapılır. Tıklama eşleşmeleri Komşular penceresine ekler ve OHLC üzerindeki en yakın etkin profili gezinme için seçer.
- Dönüş etiketi BarNo, fiyat ve yüzde değişimini gösterir. Değişim aynı profilin filtreye uyan bir önceki dönüşüne göre (yeni fiyat − önceki fiyat) / önceki fiyat olarak hesaplanır. Örneğin 100’den 100,25’e geçiş +0.25% olur. İlk noktada ve önceki fiyat sıfırsa yüzde gösterilmez. Yakınlaştırma veya ekrandaki fiyat aralığı yüzdeyi değiştirmez.
- Başlığa veya ayar simgesine tıklayarak sapma, renk, kalınlık, çizgi biçimi ve işaretler değiştirilebilir. Sapma değişikliği /zigzag/preview üzerinden mevcut barlarla PriceAction.ZigZag hesabını sadece ilgili profil için çalıştırır. Önizleme alt paneli ve ortak dönüşleri günceller. Değişiklikler açık grafikle sınırlıdır. CSV, ZZB ve yapılandırma korunur.
- Başlığı başka panele sürüklemek profili taşır. Ctrl ile sürüklemek kopyalar. Aynı profilin kopyaları parametre ve çizgi ayarlarını paylaşır. Alt panelde fiyat için ayrı ölçek kullanılır.

## Grafikten dışa aktarma

[9] ve [9i] grafiklerinde **ZigZag Profilleri → Export** ile seçim yapılır. Tüm profiller, OHLC üzerinde görünür olanlar veya sapma filtresine uyanlar seçilebilir. Ekrandaki çizgileri sadeleştiren en az profil filtresi ham olayları değiştirmez. Sonuç alanları yalnızca seçilen profiller üzerinden hesaplanır.

Tüm barlar, görünür aralık, elle girilen BarNo değerleri veya Grafikten seç ile iki sınır kullanılabilir. Grafikte Başlangıç ve Bitiş çizgilerini yerleştirip Capture ile seçimi onayla. Her iki sınır dahildir. Özgün bar indeksleri korunur. Geçmiş dönüşün teyit barı seçimin dışında olabilir. Komşu fiyatlarında seçim dışındaki alanlar boş kalır.

[ZigZagExport](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagExport.cs) grafiğin barları ile kayıtlı dönüşlerini kullanır. Yeni sapma değerlerini tam seride hesaplar. PivotLists, Pivots ve Neighbors tablolarından seçilenler CSV ve/veya TXT olarak `codes/outputs/zigzag/Exports` altında benzersiz bir klasöre yazılır. ExportConfig.json sembolü, aralığı ve ayarları saklar. Otomatik çıktı ayarları, Current ve Archive değişmez.

## Hesap ve çıktılar

[ZigZagAnalysis](../../codes/src/AlgoTrade.Core/Trading/Analysis/ZigZagAnalysis.cs) mevcut PriceAction.ZigZag hesabını kullanır. İlk kapanışa göre eşik aşıldığında yön belirlenir. Yukarı yönde en yüksek High, aşağı yönde en düşük Low izlenir. Ters hareket eşik yüzdesine ulaştığında dönüş kesinleşir. Aynı barda yeni uç ve ters hareket oluşabilir. OHLC tek başına bar içindeki fiyat sırasını göstermez.

Her koşum `codes/outputs/zigzag/Archive` altında tarih ve koşum kimliğiyle yeni bir klasör açar. Çıktılar tamamlanınca geçici klasör son adını alır. Aynı dosyaların bağımsız kopyaları `codes/outputs/zigzag/Current` altında güncellenir. Editörde bu sabit yolları açabilirsin. Kilitli veya ayarlardan kapalı bir çıktı güncellenemezse eski kopyası korunur ve konsola bilgi yazılır. Summary.json sembol, periyot, bar, profil ve dönüş sayılarını içerir. ZigZagConfig.json etkin ayarların kopyasıdır.

- ZigZagPivotLists.txt hizalı tablo, ZigZagPivotLists.csv aynı alanların noktalı virgülle ayrılmış halidir. Sayısal ondalık ayracı noktadır. BarNo etkin seride sıfırdan başlar.
- Önce BarNo, Date, Time, Open, High, Low, Close, Volume, Size gelir. Ardından her profil için bir ZZ sütunu bulunur. 0 dönüş yok, -1 dip, 1 tepe, 2 aynı profil ve barda her iki dönüş anlamındadır. 2 bir ağırlık değildir.
- Dip ve Tepe ilgili olayı bildiren profil sayılarıdır. Result örneğin 3D,2T biçimindedir. Score = Tepe − Dip. Çift olay iki sayaca da eklenir ve skora net katkısı sıfırdır. DipPct ve TepePct ayrı ayrı profil sayısına bölünür, toplamları 100 olmak zorunda değildir. DipPrice ve TepePrice ilgili olay varsa Low ve High değerlerini taşır.
- ZigZagNeighbors.csv ve sekmeyle ayrılmış ZigZagNeighbors.txt bar matrisini aynen içerir. Sonuna her profil için ayrı Dip ve Tepe grupları eklenir. Her grupta −2, −1, 0, +1, +2 ofsetlerinin her biri için Low, Close, High yazılır. Merkez o profilin dönüş bildirdiği BarNo değeridir. İşaret 2 ise iki grup da doldurulur. Dönüş olmayan yön, profil veya seri dışındaki barlar boş kalır. 23 profil ve ±2 için 40 + 23 × 2 × 5 × 3 = 730 sütun vardır. Result ve Score komşu fiyatlarını etkilemez. Pozitif ofsetler gelecek fiyatlarını içerir ve merkez bardaki model girdisi olarak kullanılmamalıdır.
- ZigZagPivots.csv ve hizalı metin karşılığı ZigZagPivots.txt profil başına her dönüş için ayrı satır içerir. DeviationPercent, BarNo, Date, Time, Type, Price, ConfirmationBarNo ve Confirmed alanları bulunur. Geçmiş dönüşün hangi barda bilinebildiğini ConfirmationBarNo gösterir. Pivot ve bunlardan türetilen sayımlar geçmişe dönük etiketlerdir. Model girdilerinde gelecek bilgisi olarak kullanılmamalıdır.

[refProje](refProje/Gorsellestirme.md#zigzagmatrixexportercs) son dizi değerini dışa aktarır. Burada olaylar hesaplanırken kaydedildiği için aynı barın iki dönüşü ve açık ucun üzerine yazacağı teyitli dönüş de korunur. Mevcut göstergenin dışarıdan çağrılan ZigZag metodu aynı sonucu döndürür.

## Doğrulama — 27 Aralık 2026

Ayrı uygulama kopyasında VIP-X030-T, 05, All ile 567.983 bar ve 23 profil işlendi. Komşu fiyat sütunları eklenmeden önce TXT ve CSV’de tüm satırlar ve 40 sütun karşılaştırıldı. Ayrıntıdaki 1.260.141 olay matrisle karşılaştırıldı. 630.064 dip ve 630.077 tepe profil bazındaki toplamdır. 323.714 hücre çift olay içerdi. 88 barda tüm profiller dip, 91 barda tüm profiller tepe bildirdi. Bu sayımlar ters yönde hiçbir olay bulunmadığını garanti etmez.

## Sonraki aşamalar

1. Aynı bar içindeki çift olaylar için filtre kararını görsel örneklerle doğrula.
2. Ortak dönüş sayısı, hareket yüzdesi, bar uzaklığı ve tolerans filtrelerini ekle. Ham sonuçlarla filtreli sonuçları karşılaştır.
3. Dönüş çevresinde −2, −1, 0, +1, +2 ve AL/SAT etiketlerini üret. Çakışan pencereleri ve seri sınırlarını ele al. Etiketleri grafikte göster.
4. OHLC, hacim ve geçmişe dayalı göstergelerle eğitim verisi oluştur. Zaman sıralı ayırma, model eğitimi ve SingleTrader testlerini planla.

Bu aşamalar henüz uygulanmadı.
