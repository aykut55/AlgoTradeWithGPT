# Aykut • 5 numaralı menü seçeneğinin kod akışı

[Program.cs](../../codes/AlgoTrade.Console/Program.cs) içindeki ilk işaretten başla. Aşağıdaki sıra Interactive → 5 → SingleData → SimpleStrategy → LightweightCharts yolunu gösterir. IDE'de kaynak dosyalar arasında **Aykut Boorkmark** ve üç basamaklı numarayı arayabilirsin. CSX için aramaya `*.csx` dosyalarını da dahil et.

## Tekrar eden veya atlanan adımlar

- 052–055 CSV satırları için tekrarlanır. Paralel okuma nedeniyle ilerleme bildirimlerinin sırası değişebilir. 057 son kez 055'e gider ve ardından 058 çalışır.
- 069–075 eksik trader sayısı kadar çalışır. Yeterli trader varsa 068 → 076. Derlenmiş script değişmediyse 081 → 085.
- 087–089 her trader için tekrarlanır. Tüm atamalar bitince RunTraders içinde önce algoTrader.Reset(), ardından algoTrader.Init() çağrılır. 090–093 her trader için tekrarlanır. 100–105 aynı bar için tüm trader'lar bitene kadar tekrarlanır. Ardından 097'de bir sonraki bara geçilir. Son bardan sonra 106 çalışır.
- 110–114 her trader için tekrarlanır. Grafik kapalıysa 115 → 132. 128–130 yalnızca tarayıcı veri istediğinde çalışır.
- 132 → 024 menüye döner. Yeni seçim 0 veya Esc olursa 133–136 ile çıkılır. Satır bağlantıları kaynak değiştikçe kayabilir. Bu durumda işaret numarasını ara.

## Başlangıç ve ayarlar

- [001 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L22) — Başlangıçta loglamayı hazırla.
- [002 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L270) — Log ayarlarını burada kur.
- [003 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L274) — Önce eski logları temizle.
- [004 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L314) — Log dizinini kontrol et ve içeriğini sil.
- [005 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L277) — Ortak log hedeflerini bağla.
- [006 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L25) — JSON ayarlarını yükle.
- [007 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L290) — AppConfig.json yolunu belirle.
- [008 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L294) — Dosyayı merkezi yükleyiciye ver.
- [009 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L12) — JSON dosyasını aç.
- [010 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L22) — AppSettings altındaki okuma ayarlarını çöz.
- [011 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L51) — Grafik, menü, trader sayısı ve strateji ayarlarını oku.
- [012 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L75) — AppConfig nesnesini Program.LoadConfig metoduna döndür.
- [013 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L30) — AlgoTrader nesnesini oluştur.
- [014 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L36) — Her AlgoTrader için strateji ve trader yöneticilerini oluştur.
- [015 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L49) — Parametresiz kurucu önce çalışır.
- [016 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L58) — Ayarları sakla ve Main metoduna dön.
- [017 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L32) — Grafik yöneticisini oluştur.
- [018 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L24) — Grafik etkinliğini JSON ayarından al.
- [019 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L34) — Menü yöneticisini oluştur.
- [020 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L9) — İlk açılıştaki bekleme süresini sakla.
- [021 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L37) — Interactive için aşağıdaki RunMenu çağrısına geç.

## Ana menü ve 5 seçimi

- [022 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L44) — Menü döngüsünü başlat.
- [023 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L71) — Program.RunMenu içinde seçimleri işle.
- [024 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L76) — Menüyü göster ve seçimi al.
- [025 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L15) — Menü ekranını hazırla.
- [026 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L19) — Kullanıcının seçimini veya sürenin dolmasını bekle.
- [027 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L66) — Elle 5 girilebilir, süre dolunca varsayılan 5 seçilir.
- [028 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L22) — Seçimi Program.RunMenu metoduna döndür.
- [029 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L81) — Seçime göre ilgili dala geç.
- [030 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L93) — [5] Veriyi oku ve SingleTrader çalıştır.
- [031 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L95) — Okuma başarılı olursa devam et.

## SingleData ile CSV okuma

- [032 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L15) — Program.ReadData ile okuma akışına gir.
- [033 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L18) — Önceki veri bağlantılarını temizle.
- [034 · AlgoTrader.ClearData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.ClearData.cs#L40) — Aktif seri ve sembol kayıtlarını bırak.
- [035 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L23) — SingleData için tek dosya yolunu izle.
- [036 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L25) — Önce ayarları bul, sonra ReadSingleData çağır.
- [037 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L17) — SingleData için yapılandırılmış CSV ayarlarını döndür.
- [038 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L48) — Tek CSV dosyasını oku.
- [039 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L54) — Okuyucuya ayarları ve üç callback metodunu ver.
- [040 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L51) — Olayları alan ReadData metodu.
- [041 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L61) — Okuyucu olaylarını bu okuma için bağla.
- [042 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L68) — Okuyucu ve ayarlarla okumaya geç.
- [043 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L81) — Okuma öncesi parametreleri doğrula.
- [044 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L88) — CSV okuma işlemini başlat.
- [045 · AlgoTrader.ReadStockData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.ReadStockData.cs#L9) — Okuyucuyu ve dosya yolunu hazırla.
- [046 · AlgoTrader.ReadStockData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.ReadStockData.cs#L24) — Önce CSV üst bilgisini oku.
- [047 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L66) — Dosyadaki üst bilgileri ayrıştır.
- [048 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L116) — Üst bilgi hazır olduğunda Program metoduna bildir.
- [049 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L167) — Sembol, periyot ve tarih aralığını yaz.
- [050 · AlgoTrader.ReadStockData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.ReadStockData.cs#L37) — Seçilen filtre ile barları oku.
- [051 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L121) — Paralel CSV okumasını başlat.
- [052 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L142) — Her geçerli satırı StockData nesnesine dönüştür.
- [053 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L315) — CSV alanlarından bir bar oluştur.
- [054 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L146) — Her 1000 kayıtta ilerleme bildir.
- [055 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L184) — Ara sayacı veya son kayıt sayısını göster.
- [056 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L156) — Barları sırala ve filtreyi uygula.
- [057 · StockDataReader.cs](../../codes/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L162) — Son sayıyı bildir, ardından OnReadData çağır.
- [058 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L199) — Okuma tamamlandığında çalışan callback.
- [059 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L74) — Okuyucunun geçici olay aboneliklerini kaldır.
- [060 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L59) — Okunan seriyi aktif veri olarak ata.
- [061 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L94) — Okuyucunun listesini kopyalamadan paylaş.
- [062 · AlgoTrader.ReadStockData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.ReadStockData.cs#L54) — Bar listesini ve üst bilgiyi LoadedStockData içinde birleştir.
- [063 · AlgoTrader.SingleData.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.SingleData.cs#L97) — Veriyi ve kullanılan okuma ayarlarını sakla.
- [064 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L256) — Aktif seri ile sembol ve periyot dizinini güncelle.
- [065 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L38) — Okuma sonucunu menüye döndür.

## SingleTrader oluşturma

- [066 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L98) — [5] Okuma başarılı. SingleTrader akışını başlat.
- [067 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L140) — Program.RunSingleTrader içinde veriyi kontrol et.
- [068 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L145) — Kayıtlı ve hedef trader sayılarını karşılaştır.
- [069 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L152) — Her eksik trader için yeni kimlik al.
- [070 · Trader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/Trader.cs#L56) — Ortak sayacı artır ve kimliği döndür.
- [071 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L154) — Kimliği yöneticiye geçir.
- [072 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L28) — SingleTrader oluştur ve kaydet.
- [073 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L61) — Kimliği temel Trader kurucusuna ilet.
- [074 · Trader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/Trader.cs#L67) — Kimliği doğrula ve sakla.
- [075 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L164) — Trader nesnesini yönetici listesine ekle.
- [076 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L159) — Tüm SingleTrader nesnelerini yapılandır.

## Configure ve Init

- [077 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L67) — Aktif seriyi al.
- [078 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L72) — Önceki koşumun bittiğini doğrula.
- [079 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L81) — Yapılandırmayı başlat.
- [080 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L97) — Seçili script için strateji üretim fonksiyonunu al.
- [081 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L15) — Script kaynağını kontrol et.
- [082 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L33) — İlk yüklemede veya içerik değiştiğinde derle.
- [083 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L59) — CSX derleyicisini hazırla.
- [084 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L69) — Derlenmiş koddan çağrılabilir fonksiyon oluştur.
- [085 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L99) — Veriyi ve strateji üretim fonksiyonunu aktar.
- [086 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L57) — Bu koşuma katılacak trader grubunu belirle.
- [087 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L164) — Sıradaki trader için parametre ve strateji oluştur.
- [088 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/SimpleStrategy.csx#L75) — Script yeni SimpleStrategy nesnesini döndürür.
- [089 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L169) — Veri, işlem parametreleri ve stratejiyi ata.
- [090 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L107) — Tüm atamalar tamamlandı. Sıradaki trader için Init çağır.
- [091 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L98) — Yapılandırılan SingleTrader nesnesini başlat.
- [092 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L107) — Barları stratejiye bir kez bağla.
- [093 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/SimpleStrategy.csx#L19) — Kapanışlardan EMA(20) ve EMA(50) serilerini bir kez hesapla.
- [094 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L152) — Tüm trader'lar hazır. Program.RunTraders metoduna dön.

## Bar döngüsü ve sinyal

- [095 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L225) — Bar döngüsünü başlat.
- [096 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L166) — AlgoTrader.Run içinde koşum durumunu kontrol et.
- [097 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L198) — Her bar için aynı akışı tekrarla.
- [098 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L203) — İlk ve son barı belirleyip yöneticiye ilet.
- [099 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L112) — Aynı indeks için kayıtlı trader grubunu dolaş.
- [100 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L119) — Sıradaki trader'a bar indeksini ve ilk/son bar bilgisini ver.
- [101 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L115) — Aktif barı ve indeksi güncelle.
- [102 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L156) — Aynı indeksle stratejiyi bir kez çalıştır.
- [103 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/SimpleStrategy.csx#L38) — Önceki ve güncel barda EMA kesişimini kontrol et.
- [104 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/SimpleStrategy.csx#L62) — Sinyali SingleTrader.Run metoduna döndür.
- [105 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L169) — Sinyali say ve seçilen işlem zamanına göre değerlendir.

## Terminate ve özet

Başarılı döngüden sonra konsol `PrepareLogExport` ile veri bağlantısı bırakılmadan rapor görevini hazırlar. `SingleTrader.Terminate` özet ve hesaplamaları tamamlar. Grafik sunucusu hazır olduğunda `WriteTraderDataToFilesAsync` [raporları](Trader.md#singletrader-raporları) arka planda yazar. Grafik kapalıysa yazım hemen başlar. Menüye dönmeden görev tamamlanır.

- [106 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L230) — Döngü bittiğinde veya hata durumunda kapanışı başlat.
- [107 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L230) — AlgoTrader kapanış durumunu kontrol eder.
- [108 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L245) — Yönetici üzerinden trader grubunu sonlandır.
- [109 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L130) — Başlatılan trader'ları sırayla kapat.
- [110 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L139) — İlgili trader'ın Terminate metodunu çağır.
- [111 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L471) — Önce stratejiyi sonlandır.
- [112 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/SimpleStrategy.csx#L66) — EMA dizilerinin referanslarını bırak.
- [Koşum sonu analizi](Trader.md#koşum-sonu-analizi) — Son bar tamamlandıysa CalculateStatistics(), CalculatePerformances() ve CalculateMetrics() çalışır.
- [113 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L487) — Trader sinyal sayılarını ve işlenen bar sayısını yaz.
- [114 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L149) — Init tamamlanmasa da tüm grubun veri ve strateji bağlantılarını bırak.

## Grafik ve menüye dönüş

- [115 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L209) — Grafik hazır olduğunda raporları arka planda yaz.
- [116 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L230) — Grafik sunucusu hazır olduğunda yazımı başlat.
- [117 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L31) — Veriyi ve grafik sağlayıcısını kontrol et.
- [118 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L50) — LightweightCharts sağlayıcısını çalıştır.
- [119 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L58) — Grafik nesnesini oluştur.
- [120 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L64) — SingleData için aktif seriyi grafiğe ekle.
- [121 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L29) — Sembol ve periyodu grafik kataloğuna ekle.
- [122 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L72) — Yerel sunucuyu başlat ve kapanmasını bekle.
- [123 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L66) — Grafik sayfası ve veri yollarını hazırla.
- [124 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L111) — Tarayıcıdaki bar isteklerini WriteBarsAsync ile eşleştir.
- [125 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L123) — Sunucuyu dinlemeye başlat.
- [126 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L136) — OpenBrowser etkinse tarayıcıyı aç.
- [127 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L140) — Enter beklenirken tarayıcı bar isteği gönderebilir.
- [128 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L162) — Tarayıcı /bars istediğinde ilgili seriyi bul.
- [129 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L174) — Seriyi grafik yanıtına dönüştür.
- [130 · ChartFrame.cs](../../codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs#L11) — Bar sütunlarını HTTP yanıtına yaz.
- [131 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L148) — Enter sonrasında sunucuyu durdur.
- [132 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L105) — [5] bitti. Menü döngüsüne dön.

## Uygulamadan çıkış

- [133 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L125) — [0] veya Esc seçilince menüden çık.
- [134 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L58) — Main içindeki finally bloğunda kaynakları bırak.
- [135 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L303) — Trader yöneticisini ve okuyucuyu kapat.
- [136 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L66) — Log hedeflerini kapat ve uygulamayı bitir.
