# OptimizationViewer

Her iki OPT ekranında ondalık ayıracı noktadır. Örneğin 0.75 ve 12345.67 gösterilir. Binlik ayıracı kullanılmaz.

## ConfirmedOptimizationViewer

[10g] ile açılan /confirmed-optimization, OptimizationViewer sınıfından türetilir. /confirmed-opt üzerinden yalnız teyit optimizasyonunun Current ve Archive kayıtlarına erişir. Ortak tablo, filtre, sıralama ve karşılaştırma bileşenlerini kullanır. Tek adayı tekrar çalıştırma, güncel sanal stratejiyi hazırlayıp kayıt kimliğini ve metrikleri doğrular. Teyitli hesabın STB dosyasını inputs/binaries/ConfirmedOptimization altına yazar.

Viewer.json içindeki Reference, sanal hesabın sonuçlarını ve etkinse örneklenmiş getiri eğrilerini tutar. Sanal satır tablo başlığında sabit kalır. Filtre, sıralama, seçim ve aday sayısına katılmaz. Kesikli beyaz çizgi sanal getiridir. DeltaPnL net kâr farkını, DeltaReturn net getiri farkını yüzde puan olarak gösterir. Pozitif fark yeşil, negatif fark kırmızıdır.

## ConfirmedMultipleOptimizationViewer

[13g] ve [13d]–[13f] sırasında V ile açılan /confirmed-multiple-optimization sayfası, ConfirmedOptimizationViewer sınıfından türetilir. /confirmed-multiple-opt yalnız outputs/confirmedMultipleOptimization altındaki sonuçları okur. Sabit sanal satır MultipleTrader ana hesabını gösterir. Konsolun Custom sütunları ConfirmedMultipleOptimizationConfig profilinden alınır. Aday tekrarında grup ve teyitli hesap yeniden çalıştırılır. Kayıtla eşleşen gerçek hesap inputs/binaries/ConfirmedMultipleOptimization altına STB olarak yazılır.


Entries kapalı işlemlerle varsa son açık pozisyonun toplamıdır. MissedEntries sanal ve gerçek giriş sayılarının farkıdır. CoveragePercent gerçek giriş sayısının sanal giriş sayısına yüzde oranıdır. Sanal giriş yoksa oran boş kalır.

### Teyitli koşumda Son Kayıtlar

ConfirmedOptimizationConfig.json içinde ConsoleFields terminale yazılan metrikleri ve sıralarını belirler. Konsol görünümü kaydedilen satırı aynen kullanır. Entries girişleri, Trades pozisyon değişimlerini sayar. Önceden kaydedilmiş satırlarda eski başlıklar korunur.

Custom görünümünde Number ve Status sabittir. Diğer sütunlar koşumun CustomFields sırasını izler. Metrikler ResultFields içinden seçilir. Taranmayan yönün parametreleri gösterilmez. Sonuçlar tablosunda sütun gizlemek Custom seçimini değiştirmez. Sanal giriş varsa referansın CoveragePercent değeri 100 olur.

Yeni taramalarda sütun seçimi Viewer.json içinde Reference.CustomFields alanında saklanır. Bu alanı içermeyen kayıtlar ve boş seçimler için ResultFields, taranan parametreler ve Milliseconds kullanılır. StatisticsProfile içindeki Custom ayrıntılı CSV/TXT istatistik profilidir ve bu görünümden bağımsızdır.

### Metrik Karşılaştırma kontrolleri

Teyitli görünümde Koşum Bazlı ekranının sekiz Y alanı NetReturnPercent, DeltaReturn, NetProfit, DeltaPnL, Entries, CoveragePercent, MaxDrawdownPercent ve MissedEntries olarak başlar. Normal OPT görünümünün önceki varsayılanları korunur. Kılavuzun bilgi satırları metin türündeki Trigger parametrelerini de gösterir.

29.12.2026 tarihinde Chrome’da izole kopyada normal OPT için 804 kayıt (590 tamamlanan), teyitli OPT için 5625 tamamlanan aday okundu. Sayfa yenileme, canlı izleme, sabit kılavuz, fare tekerleğiyle yakınlaştırma, Shift ile sürükleme ve Tam Görünüm kontrol edildi. Koşum bazlı seçimler #412 ve #2867 olarak korundu. Kopyada son kaydın görünürlük sınırı 5624’ten 5625’e taşındığında canlı güncelleme 5625 farklı aday gösterdi.

### Yerel ölçüm

Release derlemesinde aynı makinedeki test sunucusuna bir ısınma sonrası 20 sıralı okuma yapıldı. Tam okuma, /read uç noktasının tüm sayfalarının aktarımı ve istemcide JSON çözümlemesidir. Getiri eğrilerinin ayrı indirilmesini ve tarayıcı çizimini içermez.

| Kayıt | Sayfa | Tam okuma medyan / p95 (ms) | Yeni kayıt yokken medyan / p95 (ms) | OPT RAM medyan / en yüksek (MiB) | Tamamlanan aday süresi medyan / p95 (ms) |
|---|---:|---:|---:|---:|---:|
| Normal 804 | 1 | 9.65 / 10.36 | 1.10 / 2.44 | 1744 / 1884 | 1272 / 1548 |
| Teyitli 5625 | 4 | 73.52 / 83.73 | 1.38 / 1.73 | 790 / 884 | 1523 / 2414 |

RAM ve aday süreleri özgün taramalardaki Results.jsonl kayıtlarından alındı. RAM, aday kaydı anındaki süreç çalışma kümesidir. Ara zirveler örneklenmemiş olabilir. Farklı bar sayıları ve işçi ayarları nedeniyle iki satır performans yarışı olarak yorumlanmamalıdır. Ayrı test sunucusu çalışma kümesi 20 okuma boyunca en fazla 150 MiB örneklendi. Son tarayıcı kontrolünde Metrik Karşılaştırma sekmesinin açılışından ikinci animasyon karesine kadar geçen süre normal sonuçlarda 11.4 ms, teyitli sonuçlarda 28 ms oldu. Sekiz panelin her birinde normal taramada 590, teyitli taramada 5625 nokta vardı. Bu çizim ölçümleri tek koşuma aittir.

## HeatMap

Sol menüde Getiri Eğrileri ile Koşum Bilgisi arasındadır. En az iki taranan parametre gerekir. İlk parametre satırları (Y), ikinci parametre sütunları (X) oluşturur. SimpleStrategy v1 için FastEmaPeriod satırda ve SlowEmaPeriod sütundadır. İlk renk metriği varsa NetReturnPercent olur. Diğer parametreler tek bir değere sabitlenir. Örneğin v2’de alış ve satış modlarını seçerek aynı EMA çiftini farklı modlarda inceleyebilirsin. Aday Dağılımı değişmedi.

- Renk listesinden veya hemen altındaki 12 hızlı seçim düğmesinden metriği seç. Seçili düğme vurgulanır. Sabit parametre ve filtre seçimlerine uyan sayısal değeri olmayan düğmeler pasiftir. Renk değişince eksenler, yakınlaştırma ve diğer sayfaların sıralaması korunur. Getiri ve kâr sıfır çevresinde kırmızıdan sarıya ve yeşile geçer. Komisyon, düşüş ve sürede düşük değerler yeşildir. Otomatik renk ölçeğini kapatınca o anki sınırlar sabit kalır. Metrik değişince ölçek yeniden hesaplanır.
- Geçersiz, hatalı, filtre dışında kalan, metriği eksik ve kaydı olmayan hücreler ayrı gösterilir. Kaydı olmayan hücre henüz çalışmamış veya seçilen aralığın dışında olabilir. Getiri ve komisyon filtreleri eksenleri daraltmaz.
- Tekerlek ve ± ile yakınlaştır, sürükleyerek gez, Sığdır ile başlangıca dön. Yeterli alan varsa hücre değerleri yazılır. Hücrenin üzerine gelince değerler grafiğin altında görünür. Sol tık karşılaştırma seçimini değiştirir. Sağ tık tek adayı Karşılaştırma sayfasında açar.
- Canlı ve arşiv sonuçları aynı görünümü kullanır. Yeni taramalarda Viewer.json içindeki Ranges etkin aralıkları saklar. Eski kayıtlarda Config altındaki profil kullanılır. Profil yoksa veya aday sırasıyla uyuşmuyorsa yalnızca kayıtlarda görülen değerler kullanılır. Getiri eğrisi dosyası gerekmez.

## Tasarım ve ilk kapsam

ReportViewer işlemi içinde ayrı bir sayfa kullanılır. Yerel sunucu ve tema ortaktır. Konsolun [9h] seçimi ve tarama sırasında V bu sayfayı ayrı süreçte açar. Report Viewer başlığından da geçilebilir. İzleme optimizasyon motoruna, grafik açılmasına veya SaveBinary ayarına bağlı değildir.

- Genel Bakış aday sayılarını, durumları, en iyi sonucu, parametreleri ve aday numarasına göre metrik dağılımını gösterir. Aday sırası zaman içindeki getiri değildir.
- Genel Bakış sağındaki Konsol / Custom seçimi Son Kayıtlar tablosunun düzenini değiştirir. Geliş Sırası son altı kaydı en yeni üstte gösterir. Seçili Metriğe Göre seçeneği ilgili görünümdeki tamamlanan adayların tümünden üstteki metrik ve yöne göre ilk altısını gösterir. Varsayılan Konsol görünümü, konsola yazılan sütun sırasını kullanır. Metrik listesinde NetProfit ve GrossProfit birlikte bulunur. GrossProfit son bardaki komisyon öncesi portföy kârıdır. Eski satırlarda net kâr ve komisyon varsa toplamları kullanılır.
- Sol menüdeki Konsol son 100 satırı takip eder. Önceki ve Sonraki ile geçmişe gidilir. Yeni taramalarda Results.jsonl içindeki ConsoleTitles ve ConsoleCells aynı konsol satırını taşır. Eski kayıtlarda bulunmayan zaman ve RAM değerleri yeniden hesaplanmaz.
- Başlık altındaki bilgi satırında periyot yanında taramanın toplam bar sayısı gösterilir. Genel Bakış aynı alanda Aday Dağılımı ve Getiri Eğrileri sekmelerini gösterir. İlk açılışta dağılım seçilidir. Eğriler sekmesi ortak filtreye uyan tüm tamamlanan adayları gösterir. Net veya brüt getiri TL ya da yüzde olarak seçilebilir. Büyüt düğmesi ayrıntılı Getiri Eğrileri sayfasını açar.
- Genel Bakış sayfasındaki Aday Dağılımı bölümünde ve Sonuçlar sayfasında filtrelerin üstünde aynı 12 hızlı seçim bulunur. Sonuçlar sayfasında hızlı seçim metrik listesini, filtrelerin uygulandığı alanı ve tablo sıralamasını birlikte değiştirir. Net Profit, Gross Profit, Net %, Gross %, Score ve Commission ilk sıradadır. MaxDD, MaxDD %, Win %, PF Net, PF Brüt ve Trades ikinci sıradadır. Varsayılan Net % olur. MaxDD seçimlerinde düşük değerler üstte gösterilir. Yön elle değiştirilebilir. PF Brüt kapanan işlemlerin komisyon öncesi kazanç toplamının mutlak kayıp toplamına oranıdır. Kaydedilmemiş veya tanımsız bir metrik için düğme pasif kalır.
- Tüm sayfalarda Getiri Filtresi bulunur. Varsayılan olarak kapalıdır. Net Getiri %, Brüt Getiri %, Net Getiri (TL) veya Brüt Getiri (TL) için > ya da ≥ seçilir. Negatif ve ondalıklı eşikler girilebilir. Ölçüt veya karşılaştırma seçimi ilgili filtreyi açar. Getiri filtresi ilk açıldığında ve ölçüt değiştirildiğinde Genel Bakış grafikleri seçilen getiri türüne geçer. Sonrasında farklı bir metrik seçmek mümkündür. Filtre koşum sonundaki değerleri sınar. Eşleşen adayın geçmiş eğrisi bütünüyle çizilir. Grafiğin yanında aday sayısı ve tamamlanan toplam gösterilir. Yalnız Kârlılar seçilen ölçütü > 0 olarak ayarlar. Komisyon (TL) ayrı bir koşuldur. ≤, <, ≥ ve > desteklenir. İkisi de açıksa yalnızca iki koşulu birlikte sağlayan adaylar gösterilir. Yalnız Kârlılar komisyon koşulunu korur. Tümünü Göster her iki koşulu kaldırır. Sonuçlar sayfasının yerel sınırları bağımsızdır.
- Ortak filtre yalnızca seçilen ölçütü kayıtlı, tamamlanan adayları gösterir. Genel Bakış, Son Kayıtlar, Konsol, Sonuçlar, Karşılaştırma ve Getiri Eğrileri aynı koşulu kullanır. Tarama ilerlemesi ve koşum bilgileri tüm taramayı gösterir. Filtre dışındaki seçimler korunur. Canlı gelen adaylar da süzülür. Eğri dosyasındaki sıra numaraları filtrelemeden önce atanır. Filtre değiştiğinde grafik katmanı yeniden oluşturulur.
- Sonuçlar sütun seçimi ve sırası, çoklu sıralama, sayfalama, durum ve metrik sınırlarını içerir. Ayrıntı ve karşılaştırma seçilen adayların tüm kayıtlı alanlarını kullanır.
- Getiri Eğrileri bar sırasına göre net ve brüt tutarları TL veya yüzde olarak gösterir. Yüzdeler adayın başlangıç sermayesi kullanılarak hesaplanır. İlk ve son bar korunur. Örnekler arasında kalan zirve ve dipler görünmeyebilir. Kesin düşüş değerleri metriklerden okunur. Genel Bakış içindeki Aday Dağılımı ayrı bir grafiktir.
- Tüm Adaylar görünümünde geçmiş çizgiler ortak bir tuvalde birikir. Yeni adaylar geldikçe yalnızca eksik kayıtlar okunur. En iyi beş, son tamamlanan ve elle seçilen adaylar renkli gösterilir. Sunucudan bir istekte en çok 64 kayıt gelir. Net ve brüt örnekler için tarayıcıda sınırlı bir önbellek kullanılır.
- Current için OptimizationState.json ve Run.json kimlikleri eşleşmelidir. Durum dosyasındaki bayt sınırından sonrası okunmaz. Yeni tarama eski sonuçlarla birleştirilmez. Archive altı ve eski koşum klasörleri çevrimdışı açılır.
- Results.jsonl temel metrik ve parametre kaynağıdır. CSV veya TXT ayrıntıları satır konumlarından alınır. Tarayıcı sadece gereken sütunları parça parça alır. Tam satırlar ve binary analiz seçime göre okunur. Dosyalar kısa süreli paylaşılmış okuma ile açılır.
- Koşum Bilgisi tarama kimliğini, parametreleri, sabit ayarları ve mevcut dosyaları gösterir. Yeni koşumlarda Viewer.json temel bilgileri taşır. Eski kayıtlarda yalnızca bulunan alanlar gösterilir.

## Kullanım

1. Konsolda 9h yazıp Enter tuşuna bas. Tarama zaten çalışıyorsa konsolda V tuşuna basman yeterli. Ayrı bir ReportViewer sürecinde Optimization bağlantısını da kullanabilirsin.
2. Current iki saniyede bir kontrol edilir. Canlı kutusunu kapatınca yeni sorgular durur. Yenile dosya listesini ve sonuçları yeniden okur. Eski koşumlar tarama listesinden seçilir. Viewer tek başına dışarıdan alınmış bir STB yerine Run.json ve Results.jsonl bulunan tarama klasörleriyle çalışır.
3. Sonuçlar sayfasında Alt sınır ve Üst sınır seçilen metriğe uygulanır. Sütun başlığına tıklayarak sırala, Shift ile ikinci sıralamayı ekle. Sürükleyerek sütunları taşı. Sütunlar penceresi aynı anda en çok 40 alan seçer. Sayfada 50 aday gösterilir. Tarayıcı yüklenen adayların seçili alanlarını bellekte tutar.
4. Aday numarası tek adayın karşılaştırmasını açar. Birden çok adayı kutulardan seç. Getiri Eğrileri tüm adayları, elle seçilenleri, son sekiz tamamlanan adayı veya seçili metriğe göre ilk beşi ya da ilk onu izleyebilir. Eski OPT1 kayıtlarında örnekler yoksa seri uydurulmaz.
5. Karşılaştırma içindeki SingleTrader düğmesi onayla birlikte etkin AppConfig ve yerel stratejiyi kullanır. Arşivdeki CSX çalıştırılmaz. Aynı anda bir yeniden koşum yapılır. Veri ve profil parmak izi ile kayıtlı sonuç metrikleri eşleşirse inputs/binaries/Optimization altında benzersiz bir STB yazılır. Raporu aç bağlantısı ReportViewer içinde bu kaydı seçer. Grafik için 9e kullanılabilir. Grafik ve arşiv okuma ayarlarının açık olması gerekir.
6. Özel CSX bar adımları otomatik yeniden üretilmez. Kaynak kimliği bulunmayan eski script koşumları veya sonuçları farklı olan adaylar yeniden çalıştırma denetiminden geçmeyebilir. İzleme sırasında yeniden koşum ek veri ve bellek kullanır.

## Sonraki çalışmalar

Heatmap ve 3D yüzey grafikleri en son değerlendirilecektir.

Getiri eğrilerinde bar indeksi 0’dan başlar. N bar ve K örnek için i numaralı örnek `floor(i × (N − 1) / max(1, K − 1))` indeksine karşılık gelir. Bu hesap, ilk barı 0 olan SingleTraderOptimizer koşumlarında OptimizationStore ile aynıdır. Bar numaralarında binlik ayırıcı kullanılmaz. İmleç örneklenmemiş bir bardaysa bilgi kutusu hem imlecin barını hem de getirinin alındığı en yakın kayıtlı barı gösterir. Bölge özetinde hesapta kullanılan örneklerin barları yazılır.

Grafiklerde dikey kılavuz en yakın kayıtlı bar veya aday numarasına hizalanır. Kaydırılabilir tablolarda fareyle izlenen sütun ve hücre vurgulanır.

Genel Bakış ve Getiri Eğrileri grafiklerinde yakın eğri ayrı katmanda vurgulanır. Bilgi kutusu parametreleri, sonuç metriklerini ve imlece en yakın kayıtlı örneği gösterir. Tek tıklama eğriyi sabitler. Esc sabitlemeyi kaldırır ve fare grafik alanından çıkana veya yeniden tıklanana kadar kutuyu gizler. İki görünümdeki Bilgi Kutusu seçeneği ortaktır. Kapatılınca eğri vurgusu ve dikey çizgi çalışmaya devam eder. Çift tıklama mevcut ayrıntı görünümünde adayı açar ve karşılaştırma seçimini bu adayla değiştirir. Canlı veri geldiğinde görünür sabit aday korunur. Tarama veya filtre değişince sabitleme kaldırılır. Arka plandaki adaylar için 1600 × 640 boyutlu sabit bir seçim haritası kullanılır. Üst üste binen çizgilerde seçim ekran çözünürlüğüyle sınırlıdır.

### Getiri eğrilerinde bölge inceleme

Genel Bakış ve Getiri Eğrileri sayfalarında tekerlek imleç etrafında, + ve − düğmeleri merkezde yakınlaştırır veya uzaklaştırır. Sol tuşla dikdörtgen çizildiğinde iki eksen, yatay sürüklemede yalnızca bar aralığı değişir. Sıfırla tam grafiğe döner. Canlı veri eklendiğinde seçili aralık korunur. Filtre, eğri türü veya aday grubu değişince yakınlaştırma sıfırlanır.

Özet seçilen bar aralığında dikey sınırlarla kesişen eğrileri dikkate alır. Değişim, aralığın başlangıç ve bitişine en yakın kayıtlı örneklerin farkıdır. TL veya yüzde puan (yp) olarak gösterilir. Yukarı ve aşağı oklar en yüksek pozitif ve en düşük negatif değişimi, En dar aralık ise en küçük maksimum eksi minimum farkını gösterir. Düğme ilgili koşumu sabitler. Yakınlaştırma yeni bar verisi üretmez. Ara zirveler ve dipler örnekleme yüzünden görünmeyebilir.

### Yakın eğriler

Genel Bakış ve Getiri Eğrileri grafiklerinde Panel düğmesi koşum penceresini açar ve kapatır. Panel açılırken seçili eğri, seçim yoksa ilk vurgulu eğri esas alınır. Koşumlar başlığı sürüklenerek taşınır. Konum tarayıcının görünür alanına göre sabit kalır ve aynı sayfa açıkken yeniden kullanılır. Sayfa yenilenince konum sıfırlanır. Grafikte sağ tıklama açık paneli taşımadan listeyi yeni noktaya göre günceller.

Sağ tıklamada önce imlecin altındaki çizgi belirlenir. İki örnek arasındaki doğrusal geçiş yalnızca çizgiyi bulmak için kullanılır. Yakındakiler listesi en yakın kayıtlı barda seçilen eğrinin en fazla 12 piksel yukarısında veya aşağısında kalan adayları gösterir. Çizgi bulunmazsa karşılaştırma düzeyi imlecin yüksekliğidir. En yakın eğri başta gelir. Eşit mesafede koşum numarası küçük olan önce gösterilir. Arama koşum numarasına göre yapılır. Liste 50 satırlık gruplar halinde kaydırıldıkça uzar. Satır üzerine gelince eğri vurgulanır, tıklanınca sabitlenir. Pencere sağ tıklanan noktayı izler. Varsayılan Birlikte sekmesi üstte listeyi, altta seçili koşumun detaylarını gösterir. Yakındakiler ve Detay sekmeleri alanın tamamını ilgili bölüme ayırır. Numarayı yazmak yakın listeyi süzer. Seç veya Enter, ortak filtreye uyan tamamlanmış koşumlar arasında arar. Panel açıkken grafik tıklaması ve ok tuşları detayları aynı yerde günceller. Canlı kayıt geldiğinde liste ve grafik yenilenir. Arama, sekme, kaydırma konumu ve görünür seçim korunur. Esc veya × pencereyi kapatır. İkinci Esc sabitlemeyi kaldırır.

### Koşum seçimi ve ok tuşları

Genel Bakış ve Getiri Eğrileri grafiklerindeki # düğmesiyle koşum numarası girilebilir. Seçim etkin filtrelere uymalı ve tamamlanmış olmalıdır. Koşum gösterilen alt grupta yoksa Tüm Adaylar açılır. Numarayla seçim tam grafiğin orta barını, fareyle seçim tıklanan barı esas alır. Seçili numara bilgi kutusu kapalıyken de düğmede görünür.

Sabit seçimden sonra ↑ daha yüksek, ↓ daha düşük getiriye sahip komşu eğriye geçer. Aynı değerde koşum numarası küçük olan üstte yer alır. Sıralama ilk ok tuşunda seçimin yapıldığı noktadan hesaplanır. İmleci hareket ettirmek bu noktayı değiştirmez. Tüm Adaylar görünümünde sağ tık penceresi açıksa yeni sonuçlar gezinme sırasına eklenir. Kapalıysa sıralama yeni bir seçim yapılana kadar korunur. Esc sabitlemeyi bırakır. Giriş kutuları ve açılır listelerde ok tuşlarının normal işlevleri korunur.

## Metrik Karşılaştırma

Sol menüde HeatMap’in altındadır. Her nokta ortak getiri ve komisyon filtrelerini geçen tamamlanmış bir koşumdur. Görünüm değiştirildiğinde sabit koşum korunur. Her görünüm kendi eksen seçimlerini saklar.

| Görünüm | X ekseni | Y ekseni |
| --- | --- | --- |
| Koşum Bazlı (varsayılan) | Ortak Koşum No | İlk sırada Net Getiri % ve Brüt Getiri %, ikinci sırada Net ve Brüt Profit Factor, üçüncü sırada İşlem Sayısı ve Komisyon (TL), son sırada Net ve Brüt MaxDD %. Her biri değiştirilebilir. |
| Metrik Bazlı | Ayrı ayrı MaxDD %, İşlem Sayısı, Komisyon (TL), Profit Factor | Ortak metrik ve ölçek, başlangıçta Net Getiri % |
| Bağımsız | Her grafikte ayrı | Her grafikte ayrı |

Koşum Bazlı görünümde imlecin yatay konumu en yakın görünür koşumu seçer. Dikey kılavuz sekiz grafikte de o koşuma hizalanır. Artı modunda yatay çizgi grafiğin kendi Y değerini gösterir. Bir çıktısı eksik olan koşum için ilgili grafikte yalnızca dikey çizgi görünür. ← ve → filtreyi geçen önceki ve sonraki koşuma gider. Özgün numaralar korunur.

- **Büyüt** seçili grafiği açar. **Tek grafik** ilk grafiği açar. **Tüm grafikler** ile Koşum Bazlı görünümde 2 × 4, diğer görünümlerde 2 × 2 düzene dönülür. Dar ekranlarda grafikler alt alta gelir.
- Metrik Bazlı ve Bağımsız görünümlerde **Kılavuz** menüsündeki **Artı (+)** fareyi iki yönde izler ve her iki eksende imlecin koordinatlarını gösterir. **Dikey** yalnızca X konumunu gösterir. Bilgi satırındaki değerler ise işaretlenen koşuma aittir.
- Grafiğe tıkladıktan sonra ← → ↑ ↓ ile ekranda o yöndeki komşu noktaya geçilir. İlk seçim yoksa ilk görünür aday seçilir. Esc sabitlemeyi kaldırır.
- Tekerlek imleç çevresinde yakınlaştırır ve uzaklaştırır. Sol tuşla dikdörtgen çizmek seçili bölgeyi büyütür. Grafik içinde tek yönde sürüklemek yalnızca o ekseni değiştirir. Sol Y ölçeğini yukarı veya alt X ölçeğini sağa sürüklemek basılan değer çevresinde yakınlaştırır. Ters yönde sürüklemek uzaklaştırır. Eksene çift tıklamak yalnızca o ölçeği sıfırlar. Sabit koşum korunur. Koşum Bazlı görünümde X, Metrik Bazlı görünümde Y aralığı ortaktır. Bağımsız görünümde yalnızca ilgili grafik etkilenir. Shift + sol tuş veya orta tuş ile sürüklemek, yakınlaştırma yapılmadan da grafiği ölçeği değiştirmeden dört yönde kaydırır. Veri sınırlarının dışına çıkılabilir. Ortak eksenler birlikte kayar. Sabit koşum korunur. Yakınlaştırma adayları filtrelemez. **Tam Görünüm** eksen seçimlerini ve sabit koşumu koruyarak tüm grafiklerin yakınlaştırmasını kaldırır. Eksen veya görünüm modu değişince yakınlaştırma sıfırlanır.
- Üstteki **Fare** satırı açık mavi kılavuzu izler. Tıklanan koşumun numarası, parametreleri ve metrikleri alttaki **Sabit** satırında kalır. Turuncu sabit kılavuz fare hareketinden ve grafikten çıkıştan etkilenmez. Yeni bir nokta veya ok tuşları seçimi değiştirir. Boş alana tıklayarak, Esc veya **Seçimi kaldır** ile seçim bırakılır.
- **Koşumu incele** veya çift tıklama Karşılaştırma sayfasını yalnızca o koşumla açar. Önceki karşılaştırma seçimi değişir.
- Filtre dışında kalan sabit koşum filtre kaldırıldığında tekrar görünür. Sayısal olmayan veya sonsuz koordinatlar sıfır kabul edilmez. İlgili grafikte eksik veri sayısı gösterilir. İşlem Sayısı alanı yoksa ve ClosedTrades kayıtlıysa Kapanan İşlem Sayısı kullanılır.
- **Canlı** açıkken aynı taramaya yeni adaylar geldikçe grafikler ve sayaçlar güncellenir. Açık eksen ve kılavuz listeleri korunur. Bir metrik ilk sayısal değerini seçim sırasında alırsa odaktaki listenin seçenekleri odak ayrılınca güncellenir.
- **↺ Varsayılana Dön** tüm eksen seçimlerini sıfırlar, sabit seçimi kaldırır ve Artı kılavuzuyla sekiz grafikli Koşum Bazlı görünümü açar. Ortak filtreleri değiştirmez. Seçimler tarama değişiminde veya sayfa yeniden yüklendiğinde sıfırlanır.

### 28.12.2026 doğrulaması

Koşum Bazlı görünüm sekiz grafiğe genişletildikten sonra Chrome’da her grafikte 308 nokta görüldü. #166 seçildiğinde net Profit Factor 0,7839 ve brüt Profit Factor 1,0617 olarak gösterildi.

Ayrı kopyada Chrome ile 353 kombinasyon ve 308 tamamlanmış aday incelendi. HeatMap 40 × 40 eksenleri, MaxDD % renk seçimi ve 5/10 EMA hücresinin #2 koşumuyla eşleşmesi doğrulandı. Yalnız Kârlılar filtresinde 21 aday kaldı. Metrik Karşılaştırma’da dört grafik, büyütme, #2 seçimi, TL ve X değişimi, filtre sonrası seçimin geri gelmesi ve tek koşuma geçiş doğrulandı. Koşum No ekseni, artı ve dikey kılavuz seçimi, dört ok tuşu ve Esc ayrıca denendi. Üç eksen düzeni, #166 seçiminin korunması ve tek grafik için Y değişimi Chrome’da doğrulandı. 21 filtreli koşumun iki yönde geçişi ve tek aday durumu ayrı JavaScript kontrolünden geçti. İlk kontrollerde kayıtlar sabitti. Ayrı bir Chrome denemesinde kayıtlı sonuçlar sırayla görünür hale getirildi. Aday sayısı 65’ten 69’a çıkarken Y, 76’dan 77’ye çıkarken X, 77’den 80’e çıkarken Kılavuz listesi açık kaldı. Seçimler uygulandı.
