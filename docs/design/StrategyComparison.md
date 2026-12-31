# Strategy Comparison Viewer

## Kullanım

Ana menüden [9n] seçilir. Alternatif olarak [9g] Report Viewer içinde bir STB açılıp Karşılaştır bağlantısına tıklanır. İkinci yol seçili hesabı ilk sütuna taşır. Menüde yeni bir strateji çalıştırılmaz ve eski arşivler değiştirilmez.

1. Sembol, periyot veya dosya adından arayarak iki ile sekiz arasında arşiv seçin. İlk seçim A referansıdır.
2. Referans yap ile başka bir hesabı A sütununa alın. Rapor bağlantısı ilgili STB dosyasını ayrı sekmede açar.
3. Ortak günler veya Tüm dönemler görünümünde net getiri, düşüş ve özkaynak grafiklerini inceleyin. Ekrana sığdır ile yakınlaştırmayı sıfırlayın.
4. Koşum sonuçlarında Referansa göre farkları göster seçeneği her değer için ilgili hesap eksi A hesabını gösterir. Yüzde farkları yüzde puanıdır. Örneğin %6 ile %4 arasındaki fark 2 puandır.
5. Parametreler ve işlem ayarları bölümünde başlangıçta yalnızca farklı değerler görünür. Eksik alanlar uzun çizgiyle belirtilir. CSV indir seçimi, tam dönem metriklerini, açıksa referans farklarını ve görünür parametreleri noktalı virgülle ayrılmış olarak dışa aktarır. Sayısal ondalık ayraç noktadır.

## Dönem ve ölçüm kuralları

- Ortak günler görünümünde tüm hesapların Performances.Daily kaydında bulunan takvim günleri kesiştirilir. Aynı gün içinde kapanış saatleri farklı olabilir. Eksik günlere yapay değer konmaz. İki ortak günden az veri varsa uyarı gösterilir.
- Ortak günlerin ilk kapanışındaki net özkaynak başlangıç kabul edilir. O günün grafikteki getirisi sıfırdır. Sonraki getiri, gün sonu özkaynağının bu başlangıca oranının bir eksiğinin yüzde olarak ifadesidir.
- Tüm dönemlerde her hesap kendi başlangıç sermayesine göre çizilir. Günlük düşüş grafiğinde başlangıç ve gösterilen günlerin en yüksek özkaynağı baz alınır. Düşüş aşağı doğru negatif çizilir. Başlangıç pozitif değilse yüzdesel grafik hesaplanmaz.
- Tablo daima tam koşumun STB sonuçlarını gösterir. Maksimum düşüş bu tablodaki bar bazlı kayıp büyüklüğüdür. Günlük grafik kısa süreli bar içi kayıpları göstermeyebilir. Ortak gün seçimi tabloyu veya dışa aktarılan tam dönem metriklerini değiştirmez.
- Farklı para birimlerinde özkaynak grafiği ve farklı birimlerdeki parasal farklar kapatılır. Kur dönüşümü yapılmaz. Sembol, periyot veya başlangıç ve bitiş tarihleri farklıysa ekranda uyarı gösterilir.

## Veri akışı

[StrategyComparisonViewer](../../codes/src/AlgoTrade.ReportViewer/StrategyComparisonViewer.cs) mevcut katalog ile arşiv denetimlerini kullanır. /comparison/runs STB v2 başlıklarından liste verir. Bozuk başlıklar sayılarak atlanır. /comparison/run/{id} seçili arşivin sonuçlarını RunCache üzerinden okur. Tarayıcıya parametreler, metrikler, net işlem istatistikleri ve gün sonu özkaynakları gönderilir. Tam fiyat serileri ve işlemler aktarılmaz.

[Karşılaştırma ekranı](../../codes/src/AlgoTrade.ReportViewer/Web/comparison.js) tekli, çoklu ve teyitli hesapların Report Viewer kataloğuna giren STB kayıtlarını kullanır. PortfolioTrader Summary.json, sorgu arşivleri ve optimizasyon adayları doğrudan bu listeye girmez.

## Kontrol

[Otomatik test](../../codes/tests/AlgoTrade.Tests/StrategyComparisonTests.cs) iki strateji ve iki sembolden üç geçerli arşiv üretir. Boş katalog, bozuk STB, değişmiş dosyanın reddi ve Report Viewer ile metriklerin, net istatistiklerin ve her günlük kapanışın eşitliği sınanır.

Ayrı kopyada Chromium ile iki VİOP koşumunun üç ortak günü, referans değişimi, fark içeren CSV, THYAO eklendiğinde ortak gün uyarısı, tüm dönemler ve Report Viewer üzerinden seçili hesabın taşınması denendi.

## Benchmark Comparison

[9n] içinde bir STB seçin ve **Benchmark Comparison** bölümünü açın. Birden fazla hesap seçilmişse açılır listeden karşılaştırılacak hesabı belirleyin. Al-tut, BIST 100 ve BIST 30 ayrı ayrı açılıp kapatılır. **Benchmark CSV indir** özet tabloyu ve günlük yüzde getirilerini tek dosyada verir. Üstteki CSV düğmesi stratejiler arası karşılaştırmaya aittir.

- Bölüm açılınca `/comparison/benchmark/{id}` seçilen STB v2 kaydının fiyatlarını `SingleTraderBinary.ReadDailyCloses` ile sırayla okur. Her takvim günündeki son barın kapanışı saklanır. Arşivin işlem listeleri veya göstergeleri bu işlem için yüklenmez.
- `AppSettings.DataDirectories.CsvFilesDir` altında `IMKBX/G/XU100.csv` ve `IMKBX/G/XU030.csv` dosyaları StockDataReader ile okunur. Endekslerin kaynağı o anda diskte bulunan dosyalardır. Yenile ile tekrar okunabilir. Eksik veya geçersiz endeks için uyarı verilir. Diğer referanslar kullanılabilir.
- Stratejinin günlük net özkaynağı ve etkin referanslar ortak takvim günlerine indirgenir. En az iki gün gerekir. Eksik günlere fiyat eklenmez. Her seri kendi ilk ortak kapanışından itibaren yüzde getiriye çevrilir. Referans seçimi değiştiğinde başlangıç ve bitiş de değişebilir.
- Fark, strateji getirisi eksi ilgili referans getirisi olarak yüzde puanıyla gösterilir. Maksimum düşüş, gösterilen günlerde o güne kadarki zirveden en büyük yüzdesel kayıptır. Bar bazlı koşum tablosundan farklı olabilir.
- Al-tut, dayanak fiyatının basit değişimidir. VİOP için teminatlı vadeli işlem hesabını modellemez. Referanslara ek komisyon, temettü, kur dönüşümü veya kaldıraç uygulanmaz. Özellikle kısmi işlem günlerinde ve akşam seansında endeksin kapanış saati farklı olabilir.

`StrategyComparisonTests.cs` eksik endeks dosyalarını, STB kapanışını ve gün seçimini denetler. `codes` dizininde `node tests/Benchmark.test.cjs` ortak günleri, başlangıç değerini ve düşüş hesabını sınar.

## Monte Carlo Simulation

[9n] içinde tek bir STB seçin. Monte Carlo Simulation bölümünden hesabı, tekrar sayısını (1–100000), seed değerini ve düşüş eşiğini seçerek Çalıştır'a basın. İşlem tarayıcıda bir Web Worker üzerinde yürür. Durdur ile işlem iptal edilir. CSV dosyasında ayarlar, dağılım özeti ve her tekrarın maksimum düşüşü bulunur.

`/comparison/profits/{id}` yalnız kapalı işlemlerin komisyon sonrası net tutarlarını gönderir. Her tekrarda bu liste Fisher–Yates ile yerine koymadan karıştırılır. Aynı liste ve seed aynı sonucu üretir. Tutarlar ve toplam net kâr korunur. İşlem miktarı yeni sermayeye göre değiştirilmez. Bu yaklaşım işlem sırasının etkisini ölçer.

Maksimum düşüş, başlangıç sermayesi dahil işlem kapanışlarındaki en yüksek bakiyeden ölçülür. P50, P95 ve P99 sıralı örneklerin yukarı yuvarlanan sıra değerleridir. Eşik oranı, maksimum düşüşü eşiğe eşit veya daha büyük tekrarların payıdır. Sermaye sıfıra veya altına inerse maksimum düşüş en az %100 olur. Bar içindeki hareketler ve açık işlemler hesaba katılmaz.

## Correlation Matrix

En az iki STB seçin. Correlation Matrix önce günlük net özkaynak serilerini kullanır. **Sembol kapanışlarını kullan** seçilince `/comparison/closes/{id}` üzerinden STB'nin her gün son barındaki fiyatı alınır. Farklı stratejilerin aynı sembol ve dönemle çalıştığı iki kayıtta fiyat korelasyonu aynı olabilir.

Tüm serilerin ortak tarihlerindeki ardışık kapanışlardan basit getiriler hesaplanır. Eksik tarihler doldurulmaz. İki tarih arası birden fazla gün olabilir. En az üç ortak kapanış gerekir. Başlangıç değeri pozitif olmayan aralıkta hesap durur. Sabit getirili serinin hücresinde çizgi gösterilir. CSV arşiv adlarını, dönemi ve Pearson katsayılarını içerir. Az sayıda gözlemde sonuçların çok değişken olabileceğini dikkate alın.

## Trade Explorer

[9n] içindeki hesap kartında **Trade Explorer** seçilince Report Viewer ilgili STB'nin İşlem Geçmişi sekmesinde açılır. [9g] içindeki aynı sekmeden de erişilebilir. Gelişmiş filtrelere brüt kâr, komisyon, miktar ve giriş fiyatı alt ve üst sınırları eklendi. Mevcut zaman, yön, MAE, MFE, süre, ID, işlem detayı ve çift tıklamayla OHLC görünümü korunur.

Aşağıdaki iki analiz sadece filtrelenmiş kapalı işlemleri kullanır. Sıralama ve sayfalama sonuçları değiştirmez. Kâr, komisyon ve işlem sayısı seçilen gruba aittir. Düşüş, başlangıç sermayesine o grubun işlem kapanışlarını zaman sırasıyla ekleyerek hesaplanır. Her bölümün ayrı CSV düğmesi vardır.

- **Scenario Testing** arşivi, değişen komisyonu, ek kaymayı ve iki değişikliğin birlikte uygulanmasını karşılaştırır. Yeni net sonuç, eski net tutardan komisyon farkı ve iki yön için miktar × birim kayma çıkarılarak bulunur. Kayma, hesap para biriminde tek yön ve miktar birimi başınadır. İşlem zamanları, fiyatları ve miktarları sabit tutulur. Yeni emir veya farklı gerçekleşme simüle edilmez.
- **Market Regime Analysis** girişten önceki N günlük kapanışı kullanır. Varsayılan N değeri 20'dir. N−1 günlük basit getirinin anakütle standart sapması en az %2 ise oynak, aksi halde ilk ve son kapanış arasındaki getiri en az %3 ise yükselen, en çok −%3 ise düşen, diğer durumlarda yatay kabul edilir. Bu değerler ekrandan değiştirilebilir. Eksik geçmiş ayrı sayılır. Giriş gününün kapanışı sınıflandırmada kullanılmaz.

Hesaplama testleri `codes` altında `node tests/RiskTools.test.cjs` ile çalıştırılabilir.
