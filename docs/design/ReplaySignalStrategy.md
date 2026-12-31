# ReplaySignalStrategy ve sinyal aktarımı

30.12.2026 · İlk sürüm. CSV ve bellek testleri, gerçek veri karşılaştırmaları ve Menü 8 doğrulaması tamamlandı. Grafik arayüzü bu testlerde kapalıydı.

## Ne zaman kullanılır?

Bir göstergeyi tekrar hesaplamadan, başka bir uygulamanın veya önceki bir koşumun **karar barlarını** mevcut işlem motoruna vermek için kullanılır. Örneğin aynı AL ve SAT kararlarına farklı işlem maliyetleri uygulayabilir veya [10] ile giriş teyidini deneyebilirsin. Emir zamanı, pozisyon, komisyon ve sonuçlar SingleTrader tarafından hesaplanır.

Yeni menü yok. [2] veriyi bellekte kullanır, [5] yeniden okur. [8] üzerinden 01 betiği de aynı profili kullanır. İlk denemede tek sembol ve tek periyot seç. Varsayılan strateji değiştirilmedi. Sinyal dışa aktarımı kapalıdır.

## 1. Dışarıdan CSV ile çalıştırma

Örnek için OHLC verisinde bu zamanların bulunduğunu varsayalım. Dosyada yerel bar zaman damgasını olduğu gibi kullan. Seçilen OHLC aralığı dışındaki satırları çıkar.

~~~text
Date;Time;Signal
2026.12.01;10:00:00;AL
2026.12.01;10:15:00;SAT
2026.12.01;10:32:00;FLAT
~~~

1. UTF-8 dosyayı örneğin codes/inputs/signals/VIP-X030-T_01.csv olarak kaydet. Uygulamanın okuduğu StrategyConfig.json konumunu esas al. Ayrı bir derleme dizininde çalışıyorsan oradaki inputs dizinini kullan veya tam yol ver.
2. [AppConfig.json](../../codes/inputs/configs/appConfig/AppConfig.json) içinde AppSettings altındaki mevcut StrategyConfig bağlantısını şu şekilde seç. Diğer alanların sırasını koru.

~~~json
{
  "StrategyConfig": {
    "File": "StrategyConfig.json",
    "Id": "ReplaySignalStrategy",
    "Version": "v1",
    "Args": {}
  }
}
~~~

3. [StrategyConfig.json](../../codes/inputs/configs/appConfig/StrategyConfig.json) içindeki v1 profili aşağıdaki değerleri kullanır. Yalnız değiştirmek istediğin alanları bağlantının Args bölümüne koy.

| Alan | Varsayılan | Anlamı |
|---|---|---|
| SignalFile | ../../signals/{Symbol}_{Period}.csv | StrategyConfig.json dizinine göre çözülür. Tam yol da kabul edilir. |
| SignalColumn | Signal | Okunacak karar sütunu. Dışa aktarılan dosyada bunu değiştir. |
| SignalMode | RawSignals | RawSignals veya FinalSignals |
| RecordMode | Sparse | Sparse veya Full |

4. [5] ile çalıştır. Sonuçları mevcut grafik ve raporlardan izle. Normal çalışmaya dönmek için eski strateji kimliğini, sürümünü ve Args değerlerini geri getir.

GrafikSembol alanı VIP'VIP-X030-T ise {Symbol} değeri VIP-X030-T olur. 1 dakikada {Period} değeri 01, 5 dakikada 05 olur. G gibi metin periyotları büyük harfe çevrilir. Farklı piyasalarda aynı kısa sembol kullanılıyorsa dosyaları ayrı dizinlerde sakla.

## 2. Mevcut stratejiden sinyal kaydetme ve yeniden oynatma

1. Örneğin SimpleStrategy seçiliyken [ReportConfig.json](../../codes/inputs/configs/appConfig/ReportConfig.json) profil 0 içindeki SignalExport ayarını aç. AppConfig üzerinden de aşağıdaki gibi geçersiz kılabilirsin. Üst rapor profili açık olmalı.

~~~json
{
  "ReportConfig": {
    "File": "ReportConfig.json",
    "Id": 0,
    "Args": {
      "Enabled": true,
      "SignalExport": { "Enabled": true, "RecordMode": "Sparse" }
    }
  }
}
~~~

2. [5] ile çalıştır ve çıktıların tamamlanmasını bekle. outputs/logs/singleTrader/Current altındaki hesap dizininde Signals.csv oluşur. Dosyayı yeni koşumdan önce sabit bir girdi dizinine kopyala. Current her koşumda yenilenir.
3. StrategyConfig bağlantısında ReplaySignalStrategy v1 seç. Örneğin aşağıdaki Args ile yayımlanan son kararı kullan.

~~~json
{
  "SignalFile": "../../signals/VIP-X030-T_01.csv",
  "SignalColumn": "LastSignal",
  "SignalMode": "FinalSignals",
  "RecordMode": "Sparse"
}
~~~

4. Aynı OHLC aralığı, işlem zamanı ve maliyetlerle çalıştır. Önce giriş ve çıkış barlarını, ardından kapalı işlem sayısını, komisyonu ve net sonucu karşılaştır. Çıkış seviyeleri veya seans sonu etkisi varsa aşağıdaki sınırlara bak. Yeni sinyal dosyası istemiyorsan SignalExport.Enabled değerini tekrar false yap.

### Dört sütun neyi gösterir?

~~~text
Date;Time;Symbol;Period;RawStrategySignal;StrategySignal;LastSignal;AppliedCommand
2026.12.01;10:00:00;VIP'VIP-X030-T;1;Buy;Buy;Buy;None
2026.12.01;10:01:00;VIP'VIP-X030-T;1;None;None;None;Buy
~~~

| Sütun | Karar noktası | Önerilen kullanım |
|---|---|---|
| RawStrategySignal | Stratejinin açıkça yakaladığı ilk sinyal | Yeni filtre veya çıkış denemelerinde RawSignals. Ham sinyal bildirmeyen hesaplarda None kalır. |
| StrategySignal | Strateji kararı veya çözümlenmiş pozisyon hedefi | Strateji çıktısını inceleme veya yeniden işleme |
| LastSignal | Motor kurallarından sonraki karar | FinalSignals ile kararları yeniden gönderme |
| AppliedCommand | İlgili barda uygulanan komut | Yalnız karşılaştırma. Okuyucu giriş olarak reddeder. |

Örnekte NextBarOpen ile 10:00 kararının emri 10:01 açılışında işlenir. Arada eksik bar varsa sıradaki mevcut bar kullanılır. Son barda sıradaki açılış bulunmaz. CurrentBarClose aynı barın kapanışını kullanır. Bir bar içinde açılış emri ve ikinci bir çıkış gerçekleşirse AppliedCommand tek değer taşır.

### Mod seçimi

- **RawSignals** ortak ResolveSignals akışını kullanır. Sinyal izinleri, gün, saat, yön ve çıkış kontrolleri ilgili profil ayarlarına bağlıdır. Strategy yönetiminde açık pozisyona gelen TP ve SL için ilgili izin aranır. Central yönetiminde motorun kendi çıkış kararı önceliklidir ve harici FLAT, TP, SL veya SKIP elenebilir. Harici çıkışların doğrudan işlenmesi için FinalSignals seç.
- **FinalSignals** yeni strateji filtresi, seans sonu kapatma veya otomatik TP/SL üretmez. Ham sinyal izinlerini tekrar uygulamaz. EnableLong, EnableShort, pozisyon büyüklüğü, bütçe, işlem zamanı, kayma ve komisyon kuralları geçerlidir. Bu davranış yalnız Replay hesabına uygulanır.
- NONE mevcut pozisyonu koruyan boş karardır. FLAT açık pozisyonu kapatma talebidir. SAT bir satış sinyalidir ve profil izin veriyorsa kısa pozisyon açabilir.
- Kararlar fiyat veya gerçekleşme kaydı taşımaz. Bar içi HighLow çıkışları, seans kapanışı, pozisyona bağlı özel strateji koşulları, kapanışta zorunlu emirler ve aynı bardaki birden çok olay yalnız bu dosyayla birebir üretilemeyebilir. Geçmiş kararlar değişen pozisyon durumuna göre yeniden hesaplanmaz.

## 3. Dosya sözleşmesi ve hatalar

- Ayraca göre bölünen sade CSV kullanılır. Ayraç noktalı virgüldür. Tırnaklı, ayraç içeren veya çok satırlı hücre desteklenmez. Tarih yyyy.MM.dd, zaman HH:mm:ss, isteğe bağlı en fazla 7 kesir hanesi. Saat dilimi dönüşümü yok.
- Date, Time ve seçilen sütun zorunludur. Symbol ve Period varsa kısa sembol ve normalleştirilmiş periyotla karşılaştırılır. Yoksa doğru dosyayı seçme sorumluluğu kullanıcıdadır.
- AL / BUY, SAT / SELL, FLAT, TP / TAKEPROFIT, SL / STOPLOSS, SKIP, NONE kabul edilir. Harf büyüklüğü önemsizdir. Boş bir hücre geçerli sinyal sayılmaz.
- Sparse dosyada yazılmayan barlar None olur. Dışa aktarım dört sütunun tamamı None ise satırı atlar. Full dosyada her OHLC barına tam bir satır gerekir.
- Sıra artan olmalı. Mükerrer zaman, yanlış sembol veya periyot, eşleşmeyen bar, tanımsız sinyal ve eksik sütun hata üretir. En yakın bara kaydırma yoktur. CSV hatalarında dosya ve satır numarası verilir. Boş sinyal kümesi için Sparse başlığı yeterlidir.

## 4. C# ve sınıf bağlantıları

~~~csharp
TradeSignals[] signals = [TradeSignals.Buy, TradeSignals.None, TradeSignals.Flat];
singleTrader.SetStrategy(new ReplaySignalStrategy(signals, ReplayMode.RawSignals));
~~~

Bu örnek üç bar içindir. Dizi kurucuda kopyalanır. Uzunluk ve enum doğrulaması Init sırasında yapılır. Reset ve yeniden Init atanan girdiyi korur. Dosya profili her Init çağrısında tekrar okunur.

| Kaynak | Görev |
|---|---|
| [CSX giriş dosyası](../../codes/inputs/scripts/strategies/ReplaySignalStrategy.csx) | StrategyManager üzerinden her hesaba ayrı yerleşik strateji oluşturur. |
| [ReplaySignalStrategy](../../codes/src/AlgoTrade.Core/Trading/Strategies/ReplaySignalStrategy.cs) | CSV veya bellek girdisini bağlar ve bar sinyalini sağlar. |
| [SignalReader](../../codes/src/AlgoTrade.Core/Trading/Strategies/SignalReader.cs) | Doğrulama ve zaman eşleştirmeyi sıralı tek geçişte yapar. Dosya özetini hesaplar. |
| [SingleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) | Son karar modunu hesaba özel uygular. İsteğe bağlı sinyal kaydını hazırlar. |
| [SignalWriter](../../codes/src/AlgoTrade.Core/Trading/Traders/SignalWriter.cs) | Ayrı kayıt etkinse bar başına dört bayt ayırır. Hazır kayıt önce geçici dosyaya, ardından Signals.csv dosyasına yazılır. |

### Diğer koşumlar

- [6] içinde bir veya daha fazla çocuğun StrategyConfig alanına Replay profilini ver. Her çocuğun Args değerleri kendine aittir. Çıktı hesap rapor profiline göre Main ve Children altında ayrılır.
- [10] sanal stratejiyi, [13] çocuk stratejilerini kullanır. Teyit kuralları ve gerçek hesap ayrı çalışır. Aktarım açıksa Virtual, Actual ve varsa Children klasörlerini incele. Main ve teyit hesabında özellikle StrategySignal veya LastSignal kullan.
- [14] taramasında Strategies listesine aşağıdaki kaydı ekleyebilirsin. Her sembol ve periyot için dosya gerekir. Tarama toplu Signals.csv yazmaz. Eksik girdi ilgili işte hatadır.

~~~json
{ "Key": "replay", "Id": "ReplaySignalStrategy", "Version": "v1", "Enabled": true, "Args": {} }
~~~

Tarama ve optimizasyon devam kontrollerinde harici CSV içeriği de dikkate alınır. Tarama sırasında dosya boyutu ve son yazma zamanı doğrulanır. Çalışma devam ederken girdi dosyalarını değiştirme. Grafik tekrar çalıştırmasında Replay için STB önbellek eşleşmesi kullanılmaz. Mevcut arşivlerin görüntülenmesi korunur.

### Sınırlar ve kabul planı

### STB kararlarını okuma

Mevcut CSV seçimi korunur. StrategyConfig.Args içinde SignalFile olarak tam .stb yolunu, SignalMode için FinalSignals ve SignalColumn için LastSignal seçerek kayıtlı son kararlar kullanılabilir. StrategySignal sütunu da desteklenir. RawSignals seçilirse StrategySignal üzerindeki izinler yeniden değerlendirilir. STB içindeki StrategySignal strateji çıktısıdır, ham koşul değildir. RawStrategySignal ve AppliedCommand reddedilir. Bar aralığı tam olmalıdır. Sembol, periyot, zaman sırası ve OHLC doğrulanır. Mevcut STB okuyucu tüm arşivi belleğe yükler. Çok büyük serilerde CSV daha az bellek kullanabilir.

Uygulanan emirler tekrar karar olarak kullanılamaz. Özel Replay optimizasyon profili yok. Sinyal ayarları mevcut StrategyConfig ve ReportConfig profillerindedir. Ayrı bir SignalConfig dosyası gerekmiyor.

## 30.12.2026 doğrulaması

Release test paketinde [ReplaySignalTests](../../codes/tests/AlgoTrade.Tests/ReplaySignalTests.cs) dahil 138 test geçti. Başarısız veya atlanan test yok. Bellek dizisi, Sparse ve Full kayıt, zaman eşleştirme, mükerrer veya yanlış girdi, yeniden Init, Reset ve NextBarOpen denetlendi.

Gerçek veri VIP-X030-T, 1 dakika, 2.040.966 bar. Referans koşum 20261230_170546, SimpleStrategy v1. İlk karşılaştırmada [5] ile LastSignal ve FinalSignals kullanıldı. Sonraki denemeler ayrı kopyalarda grafik kapalı yapıldı. Her RawSignals denemesinde aynı orijinal CSV kullanıldı. Otomatik 01 betiği ve konsolda [8] → Enter → 1 üzerinden koşum ayrı ayrı doğrulandı. [8] ile otomatik 01 arasındaki sinyal, işlem geçmişi ve metrik dosyaları altı senaryoda bayt düzeyinde aynıydı.

| Senaryo | Kapalı işlem | Net sonuç | Toplam komisyon |
|---|---:|---:|---:|
| Temel RawSignals ve ayrıca FinalSignals | 40.357 | -1.360.276,50 | 1.614.300 |
| SAT kapalı | 0 | 130.267,50 | 20 |
| TP ve SL ayrı ayrı %0,50 | 39.948 | -1.501.571,00 | 1.597.940 |
| Saat filtresi 11.00–16.00 | 18.887 | -620.567,50 | 755.480 |
| Gün filtresi pazartesi, çarşamba ve cuma | 24.109 | -805.334,00 | 964.380 |
| Merkezi izleyen stop, aktivasyon 200, mesafe 100 | 40.320 | -1.433.619,00 | 1.612.820 |

Her satırda aynı ayarlardaki SimpleStrategy ile Replay işlem geçmişi ve metrik CSV’leri birebir eşleşti. Temel profilde 148 metrik ve 79.079 sinyal satırı karşılaştırıldı. SAT kapalıyken Replay ham sütununda 20.179 Sell saklandı. Tamamı StrategySignal ve LastSignal aşamasında None oldu. SimpleStrategy SAT kapalıyken bu ham kararları üretmediği için iki sinyal dosyası farklıdır. Bir uzun pozisyon açık kaldı. Net sonuç açık pozisyonu içerir. TP/SL koşumunda 7.333 kâr al, 860 zarar kes çıkışı, izleyen stop koşumunda 5.767 izleyen stop çıkışı görüldü.

### Diğer betikler

İlk 30.000 bar ve aynı aralığa kesilmiş sinyaller kullanıldı. 02 ve 06 içinde ilk çocuk sırayla SimpleStrategy v1 ve ReplaySignalStrategy seçildi. Diğer çocuklar sabit kaldı.

| Betik | Kontrol |
|---|---|
| 02 | Çocuk ve Main sonuçları eşleşti. Ana hesapta 617 kapalı işlem, net -25.455,00. |
| 05 | Teyitli tekli hesapta 96 kapalı işlem, net -4.042,50. Sanal ve gerçek hesap sonuçları iki kaynakta eşleşti. |
| 06 | Teyitli çoklu hesapta 82 kapalı işlem, net -3.517,50. Sanal ve gerçek hesap sonuçları iki kaynakta eşleşti. |
| 07 ve 08 | BuyOnly ilk 3 adayda parametreler ve 12 metrik eşleşti. CSV içeriği değişince Continue reddedildi. Özgün içerikle 4. adaydan devam edildi. Tam optimizasyon yapılmadı. |
| 09 | 1 ve 5 dakikalık iki seride ilk 30.000’er bar, Independent modunda iki strateji. Seri ve iki çalışanlı Results.csv aynı. 1 dakikada 617, 5 dakikada 496 işlem. Ayrı devam kontrolünde yalnız sinyal CSV’si değişince plan reddedildi, geri yüklenince aynı koşum kimliği kabul edildi. |

Bu sonuçlar denenen profil ve dönemlere aittir. Grafik üzerinde görsel kontrol, her stratejinin özel filtresi ve bar içi çıkışların eksiksiz yeniden üretimi bu karşılaştırmaların dışında kalır.
