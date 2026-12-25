# Aykut • 5 numaralı menü seçeneğinin kod akışı

[Program.cs](../../codes/AlgoTrade.Console/Program.cs) içindeki ilk işaretten başla. Aşağıdaki sıra Interactive → 5 → SingleData → SimpleStrategy → LightweightCharts yolunu gösterir. IDE'de kaynak dosyalar arasında **Aykut Boorkmark** ve üç basamaklı numarayı arayabilirsin. CSX için aramaya `*.csx` dosyalarını da dahil et.

## Tekrar eden veya atlanan adımlar

- 052–055 CSV satırları için tekrarlanır. Paralel okuma nedeniyle ilerleme bildirimlerinin sırası değişebilir. 057 son kez 055'e gider ve ardından 058 çalışır.
- 076 → 077–085 sırasında gösterge yöneticisi alınır ve strateji fabrikası hazırlanır. 088 her strateji için çalışır. 068 kayıtlı nesneleri sayar. 069–075 yalnızca eksik trader sayısı kadar çalışır.
- 086 sonrasında 087 ve 089 her trader için tekrarlanır. Ardından Reset ve Init çağrılır. 090–093 hazırlık adımlarıdır. 100–105 aynı bar için tüm trader'lar bitene kadar tekrarlanır. 097 sonraki bara geçer. Son bardan sonra 106 çalışır.
- 110–114 her trader için tekrarlanır. Grafik kapalıysa 115 → 132. 128–130 yalnızca tarayıcı veri istediğinde çalışır.
- 132 → 024 menüye döner. Yeni seçim 0 veya Esc olursa 133–136 ile çıkılır. Satır bağlantıları kaynak değiştikçe kayabilir. Bu durumda işaret numarasını ara.

## Başlangıç ve ayarlar

- [001 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L22) — Başlangıçta loglamayı hazırla.
- [002 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L339) — Log ayarlarını burada kur.
- [003 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L343) — Önce eski logları temizle.
- [004 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L383) — Log dizinini kontrol et ve içeriğini sil.
- [005 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L346) — Ortak log hedeflerini bağla.
- [006 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L25) — JSON ayarlarını yükle.
- [007 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L359) — AppConfig.json yolunu belirle.
- [008 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L363) — Dosyayı merkezi yükleyiciye ver.
- [009 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L12) — JSON dosyasını aç.
- [010 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L22) — AppSettings altındaki okuma ayarlarını çöz.
- [011 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L51) — Grafik, menü, trader sayısı ve strateji ayarlarını oku.
- [012 · AppConfigLoader.cs](../../codes/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L75) — AppConfig nesnesini Program.LoadConfig metoduna döndür.
- [013 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L28) — AlgoTrader nesnesini oluştur.
- [014 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L39) — Her AlgoTrader için strateji ve trader yöneticilerini oluştur.
- [015 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L52) — Parametresiz kurucu önce çalışır.
- [016 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L61) — Ayarları sakla ve Main metoduna dön.
- [017 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L30) — Grafik yöneticisini oluştur.
- [018 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L24) — Grafik etkinliğini JSON ayarından al.
- [019 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L32) — Menü yöneticisini oluştur.
- [020 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L9) — İlk açılıştaki bekleme süresini sakla.
- [021 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L35) — Interactive için aşağıdaki RunMenu çağrısına geç.

## Ana menü ve 5 seçimi

- [022 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L42) — Menü döngüsünü başlat.
- [023 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L69) — Program.RunMenu içinde seçimleri işle.
- [024 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L74) — Menüyü göster ve seçimi al.
- [025 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L15) — Menü ekranını hazırla.
- [026 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L19) — Kullanıcının seçimini veya sürenin dolmasını bekle.
- [027 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L66) — Elle 5 girilebilir, süre dolunca varsayılan 5 seçilir.
- [028 · MenuManager.cs](../../codes/AlgoTrade.Console/MenuManager.cs#L22) — Seçimi Program.RunMenu metoduna döndür.
- [029 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L79) — Seçime göre ilgili dala geç.
- [030 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L91) — [5] Veriyi oku ve SingleTrader çalıştır.
- [031 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L93) — Okuma başarılı olursa devam et.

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
- [064 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L330) — Aktif seri ile sembol ve periyot dizinini güncelle.
- [065 · Program.Data.cs](../../codes/AlgoTrade.Console/Program.Data.cs#L38) — Okuma sonucunu menüye döndür.

## SingleTrader oluşturma

- [066 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L96) — [5] Okuma başarılı. SingleTrader akışını başlat.
- [067 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L134) — Program.RunSingleTrader içinde veriyi kontrol et.
- [076 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L147) — Göstergeleri, stratejileri ve SingleTrader grubunu sırayla hazırla.

## Configure ve Init

- [077 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L99) — Aktif seriyi al.
- [078 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L107) — Önceki koşumun bittiğini doğrula.
- [079 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L116) — Yapılandırmayı başlat.
- [080 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L132) — Seçili script için strateji üretim fonksiyonunu al.
- [081 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L15) — Script kaynağını kontrol et.
- [082 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L33) — İlk yüklemede veya içerik değiştiğinde derle.
- [083 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L59) — CSX derleyicisini hazırla.
- [084 · StrategyManager.cs](../../codes/src/AlgoTrade.Core/Trading/Strategies/StrategyManager.cs#L69) — Derlenmiş koddan çağrılabilir fonksiyon oluştur.
- [085 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L136) — Veriyi ve strateji üretim fonksiyonunu aktar.
- [088 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/simpleStrategies/SimpleStrategy.csx#L665) — Script yeni SimpleStrategy nesnesini döndürür.
- [068 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L145) — Mevcut trader'ları koru, yalnızca eksikleri oluştur.
- [069 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L150) — Her eksik trader için yeni kimlik al.
- [070 · Trader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/Trader.cs#L83) — Ortak sayacı artır ve kimliği döndür.
- [071 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L152) — Kimliği yöneticiye geçir.
- [072 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L29) — SingleTrader oluştur ve kaydet.
- [073 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L60) — Kimliği temel Trader kurucusuna ilet.
- [074 · Trader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/Trader.cs#L94) — Kimliği doğrula ve sakla.
- [075 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L171) — Trader nesnesini yönetici listesine ekle.
- [086 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L58) — Bu koşuma katılacak trader grubunu belirle.
- [087 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L160) — Önceden oluşturulan stratejiyi ilgili trader ile eşleştir.
- [089 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L162) — Koşum girdilerini setter'larla bağla.
- [090 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L114) — Tüm atamalar tamamlandı. Sıradaki trader için Init çağır.
- [091 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L135) — Yapılandırılan SingleTrader nesnesini başlat.
- [092 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L145) — Barları stratejiye bir kez bağla.
- [093 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/simpleStrategies/SimpleStrategy.csx#L52) — Kapanışlardan hızlı ve yavaş EMA serilerini bir kez hesapla.
- [094 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L222) — Tüm trader'lar hazır. Program.RunTraders metoduna dön.

## Bar döngüsü ve sinyal

- [095 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L271) — Bar döngüsünü başlat.
- [096 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L236) — AlgoTrader.Run içinde koşum durumunu kontrol et.
- [097 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L268) — Her bar için aynı akışı tekrarla.
- [098 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L273) — İlk ve son barı belirleyip yöneticiye ilet.
- [099 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L119) — Aynı indeks için kayıtlı trader grubunu dolaş.
- [100 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L126) — Sıradaki trader'a bar indeksini ve ilk/son bar bilgisini ver.
- [101 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L153) — Aktif barı ve indeksi güncelle.
- [102 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L194) — Aynı indeksle stratejiyi bir kez çalıştır.
- [103 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/simpleStrategies/SimpleStrategy.csx#L162) — Önceki ve güncel barda EMA kesişimini kontrol et.
- [104 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/simpleStrategies/SimpleStrategy.csx#L556) — Sinyali SingleTrader.Run metoduna döndür.
- [105 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L207) — Sinyali say ve seçilen işlem zamanına göre değerlendir.

## Terminate ve özet

Başarılı döngüden sonra konsol `PrepareLogExport` ile veri bağlantısı bırakılmadan rapor görevini hazırlar. `SingleTrader.Terminate` özet ve hesaplamaları tamamlar. Grafik sunucusu hazır olduğunda `WriteTraderDataToFilesAsync` [raporları](Trader.md#singletrader-raporları) arka planda yazar. Grafik kapalıysa yazım hemen başlar. Menüye dönmeden görev tamamlanır.

- [106 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L289) — Döngü bittiğinde veya hata durumunda kapanışı başlat.
- [107 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L304) — AlgoTrader kapanış durumunu kontrol eder.
- [108 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L319) — Yönetici üzerinden trader grubunu sonlandır.
- [109 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L137) — Başlatılan trader'ları sırayla kapat.
- [110 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L146) — İlgili trader'ın Terminate metodunu çağır.
- [111 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L514) — Önce stratejiyi sonlandır.
- [112 · SimpleStrategy.csx](../../codes/inputs/scripts/strategies/simpleStrategies/SimpleStrategy.csx#L173) — EMA dizilerinin referanslarını bırak.
- [Koşum sonu analizi](Trader.md#koşum-sonu-analizi) — Son bar tamamlandıysa CalculateStatistics(), CalculatePerformances() ve CalculateMetrics() çalışır.
- [113 · SingleTrader.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L549) — Trader sinyal sayılarını ve işlenen bar sayısını yaz.
- [114 · TraderManager.cs](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L156) — Init tamamlanmasa da tüm grubun veri ve strateji bağlantılarını bırak.

## Grafik ve menüye dönüş

- [115 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L190) — Grafik hazır olduğunda raporları arka planda yaz.
- [116 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L211) — Grafik sunucusu hazır olduğunda yazımı başlat.
- [117 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L31) — Veriyi ve grafik sağlayıcısını kontrol et.
- [118 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L50) — LightweightCharts sağlayıcısını çalıştır.
- [119 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L58) — Grafik nesnesini oluştur.
- [120 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L64) — SingleData için aktif seriyi grafiğe ekle.
- [121 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L29) — Sembol ve periyodu grafik kataloğuna ekle.
- [122 · ChartManager.cs](../../codes/AlgoTrade.Console/ChartManager.cs#L72) — Yerel sunucuyu başlat ve kapanmasını bekle.
- [123 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L67) — Grafik sayfası ve veri yollarını hazırla.
- [124 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L112) — Tarayıcıdaki bar isteklerini WriteBarsAsync ile eşleştir.
- [125 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L124) — Sunucuyu dinlemeye başlat.
- [126 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L138) — OpenBrowser etkinse tarayıcıyı aç.
- [127 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L143) — Enter beklenirken tarayıcı bar isteği gönderebilir.
- [128 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L165) — Tarayıcı /bars istediğinde ilgili seriyi bul.
- [129 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L177) — Seriyi grafik yanıtına dönüştür.
- [130 · ChartFrame.cs](../../codes/src/AlgoTrade.LightweightCharts/ChartFrame.cs#L11) — Bar sütunlarını HTTP yanıtına yaz.
- [131 · LightweightChartsPlotter.cs](../../codes/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L151) — Enter sonrasında sunucuyu durdur.
- [132 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L99) — [5] bitti. Menü döngüsüne dön.

## Uygulamadan çıkış

- [133 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L119) — [0] veya Esc seçilince menüden çık.
- [134 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L56) — Main içindeki finally bloğunda kaynakları bırak.
- [135 · AlgoTrader.cs](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L381) — Trader yöneticisini ve okuyucuyu kapat.
- [136 · Program.cs](../../codes/AlgoTrade.Console/Program.cs#L64) — Log hedeflerini kapat ve uygulamayı bitir.
