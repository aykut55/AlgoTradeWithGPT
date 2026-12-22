# İşlem motoru için tasarım kararları

22 Aralık 2026 · [Mevcut mimari](README.md)

## Bugünkü sınır

Mevcut veri okuma, ayar, loglama, zamanlama ve web grafiği korunacak. Trader, Reset(), Init(), Run(int barIndex) ve Terminate() metotlarını tanımlar. SingleTrader aktif barı ve indeksini takip eder, işlenen barları sayar ve ilk ve son barı loglar. MultipleTrader şimdilik temel metotları devralır. AlgoTrader her örneğinde bir TraderManager oluşturuyor. İlk hedef, tek sembol ve tek periyotta geçmiş CSV barlarıyla çalışan bir SingleTrader. Aşağıdaki hedefler henüz çalışan özellikler olarak kabul edilmemeli.

## Mevcut API

```csharp
var manager = algoTrader.TraderManager;
long id = Trader.GetNextId();
var single = manager.CreateSingleTrader(id);
var multiple = manager.CreateMultipleTrader();
var traders = manager.GetTraders();
manager.Remove(single);
manager.Clear();
```

Create metotları nesneyi oluşturup kaydeder. Dışarıda oluşturulan bir trader Add ile kaydedilebilir. Aynı nesne ikinci kez eklenirse false döner. Count, Add, Remove, GetTraders, Clear ve Dispose aynı kilidi kullanır. GetTraders o andaki referansları ayrı bir diziye alır. Barlar kopyalanmaz. Bu koruma kayıt koleksiyonu içindir. Trader iç durumunun paralel yürütülmesi henüz uygulanmadı.

Remove ve Clear yalnızca kayıtları kaldırır. AlgoTrader.Dispose yöneticiyi kapatır. Sonrasında Count sıfırdır ve kayıt işlemleri ObjectDisposedException üretir. Henüz otomatik trader başlatma ve çocuk trader yönetimi yok.

## Bar döngüsü

Aktif seri yüklendikten ve trader kayıtları oluşturulduktan sonra [Program.RunTraders](../../codes/AlgoTrade.Console/Program.cs) aşağıdaki sırayla [AlgoTrader](../../codes/src/AlgoTrade.Core/Trading/AlgoTrader.cs) metotlarını çağırır. SingleSymbolMultiPeriod modunda aktif seri DefaultPeriod ile seçilir.

```csharp
algoTrader.Configure();
try
{
    algoTrader.Reset();
    algoTrader.Init();
    algoTrader.Run();
}
finally
{
    algoTrader.Terminate();
}
```

RunSingleTrader içinde Configure çağrısına verilen döngü, manager.GetSingleTrader(idx) ile her trader için SetData, SetTradeParams ve SetStrategy çağırır. RunTraders önce Reset ile tüm sayaçları sıfırlar, sonra Init çağırır. Başlatma başarısız olursa TraderManager başlatmayı denediği nesneleri temizler. Run yalnızca başarılı bir Init sonrasında çağrılabilir. Run tamamlandıktan veya iptal edildikten sonra yeni koşumdan önce Terminate çağrılır. Menüden çıkmak yeni bir koşum başlatmaz.

1. TraderManager.Configure kayıtlı trader referanslarını bir kez diziye alır. Program tarafından strateji atanmamış trader nesnelerine SetData ile aynı LoadedStockData nesnesini paylaşır. SetTradeParams ve SetStrategy ile her trader için ayrı parametre ve strateji nesneleri atar. TradeParams henüz alan içermiyor. Tüm atamalar tamamlanınca TraderManager.Init() ayrı bir döngüde her trader için Init() çağırır.
2. AlgoTrader her bar öncesi iptali kontrol eder. TraderManager.Run(i) aynı indeksi gruptaki tüm trader'lara kayıt sırasıyla iletir. Bir bar tamamlanmadan sonraki bara geçilmez.
3. TraderManager.Terminate() başlatılması denenen trader'larda Terminate() çağırır ve Data bağlantılarını bırakır. Hata ve iptal durumunda da kapanış uygulanır. Kayıtlar ve AlgoTrader içindeki seriler korunur.

Aynı yönetici üzerinde ikinci bir eş zamanlı koşum reddedilir. Kayıt değişiklikleri sonraki koşuma yansır. Menüden tekrar trader oluşturulduğunda mevcut kayıtlar da yeni koşuma katılır. Bir trader hata verirse döngü durur. Çocuk trader uzlaşması henüz yok.

## Stratejilerin yaşam döngüsü

1. AppSettings.StrategyFile alanı AppConfig.json konumuna göre çözülür. Mutlak yol da kullanılabilir. Alan yoksa eski veri denemeleri için EmptyStrategy her barda None döndürür. Geçersiz dosya veya derleme hatası koşumu durdurur.
2. AlgoTrader.Configure içinde StrategyManager.Load kaynak dosyayı kontrol eder. Yol ve içerik değişmediğinde aynı derlenmiş kod kullanılır. CSX, Roslyn ile uygulama sürecinde çalışır. Yalnızca güvenilen scriptleri seç.
3. RunSingleTrader içindeki döngü, gelen üretim fonksiyonunu her trader için ayrı çağırır ve dönen IStrategy nesnesini Init öncesi Strategy özelliğine atar. Trader sınıfları StrategyManager referansı taşımaz. Script her çağrıda yeni nesne döndürmeli ve değişebilir static alan kullanmamalıdır. Terminate sonrasında strateji referansı bırakılır.
4. SingleTrader.Reset() sayaçları sıfırlar ve Strategy.Reset() çağırır. SimpleStrategy.Reset() ve Terminate() iki EMA dizisinin referanslarını bırakır. SingleTrader.Init() sırasında Strategy.Init(Data.Bars) kapanışları geçici bir diziye alır ve IndicatorManager.MA.EMA ile EMA(9) ve EMA(21) serilerini birer kez hesaplar. Her strateji kendi iki sonuç dizisini saklar. SingleTrader.Run(i) aynı indeksle Strategy.Run(i) çağırır. Yalnızca i-1 ve i indeksleri karşılaştırılır. Önceki ve güncel değerler hazır olduğunda hızlı EMA yavaş EMA değerini yukarı keserse Buy, aşağı keserse Sell, diğer durumlarda None döner. İlk olası sinyal 22. bardadır. Reset her iki ortalamayı sıfırlar. SingleTrader LastSignal ve GetSignalCount ile sonucu sunar. TradeSignals değerleri None (0), Buy (1), Sell (2), Flat (3), TakeProfit (4), StopLoss (5) ve Skip (6) olarak tanımlıdır. SimpleStrategy ortak LogManager ile Reset, Init ve Terminate çağrılarını kaydeder. Run(i) ilk ve son barda ve her kesişimde bar indeksini, iki EMA değerini ve sinyali yazar. Her koşumda sayaçlar sıfırlanır. Bar listesi ortak ve salt okunurdur. Gelecekteki barlara erişmemek stratejinin sorumluluğundadır.
5. Menüde 5 ile oku ve çalıştır. 2 ile mevcut veriyi kullanarak tekrarla. Automatic modu veri ve grafik akışını korur. MultipleTrader strateji örneğini alır, çocuk kararlarını henüz birleştirmez. Emir, bakiye ve grafiğe sinyal aktarma uygulanmadı.

## Koşumu logdan takip etme

`codes/outputs/logs/app.log` içinde [Menu] seçimi, [AlgoTrader] aktif seri, [StrategyManager] script yolu ve derlemenin durumu, [TraderManager] trader sayısı sırasıyla görünür. [AlgoTrader] Run özeti yalnızca bar döngüsünün süresini ve tüm trader'ların tamamladığı bar sayısını gösterir. Trader sayısıyla çarpılmaz. Completed, Cancelled ve Failed sonuçlarını ayır. Sinyal adetlerini ve Terminate kayıtlarını ardından kontrol et. Run hataları trader kimliği, strateji adı ve bar indeksini içerir.

## Beş SingleTrader denemesi

AppSettings.SingleTraderCount şu an 5. Alan verilmezse 1 kullanılır. Menüde 2 veya 5 seçildiğinde eksik SingleTrader nesneleri oluşturulur. Aynı seçim tekrarlanırsa mevcut nesneler yeniden kullanılır. Yöneticiye kayıtlı diğer trader'lar da koşuma katılır.

Program döngüde Trader.GetNextId() ile ortak sayaçtan kimlik alır, CreateSingleTrader(id) çağrısına geçirir ve oluşturulan kimliği loglar. Pozitif bir kimlik elle de verilebilir. Sayaç daha büyük bir kimlik verildiğinde ilerler. Aynı yönetici içinde kayıtlı kimlik tekrar kullanılamaz. SingleTrader.Reset CurrentBarIndex değerini -1 yapar, CurrentBar ve ProcessedBarCount değerlerini sıfırlar. Run(i) paylaşılan listeden yalnızca i numaralı barı CurrentBar alanına alır, CurrentBarIndex ve ProcessedBarCount değerlerini günceller. İlk ve son barın zamanı ve kapanışı loglanır. Son işlenen bar bir sonraki Reset çağrısına kadar incelenebilir. Terminate işlenen ve beklenen bar sayılarını app.log dosyasına yazar. Sembol ve periyot CSV üst bilgisindeki biçimiyle görünür. Signals satırı sinyal sayılarını gösterir.

### Gösterge entegrasyonunda dikkat

refProje’deki 53 C# dosyası hesaplama mantığı korunarak alındı. SupportResistanceIndicators.cs içindeki kullanılmayan ScottPlot importu kaldırıldı. IndicatorManager kurucusu bar listesini kopyalar. SetData ise aynı listeyi tutar ve Reset veya Dispose çağrısında o liste temizlenebilir. Önbellek normal Dictionary kullanır. Bu haliyle eş zamanlı trader'lara tek bir IndicatorManager veya temizlenebilecek ortak bir liste bağlama. Entegrasyondan önce veri sahipliği ve önbellek erişimini netleştir.

## Sorumluluklar

- Önce tek trader, daha sonra birden fazla bağımsız trader aynı anda yönetilebilecek. Başlatma, durdurma ve kaynak bırakma işlemlerini yönetici koordine edecek.
- Trader ortak temel sınıf olacak. SingleTrader kendi stratejisini ve işlem durumunu yönetecek.
- MultipleTrader da Trader sınıfından türeyecek. Kendi SingleTrader nesnelerini çalıştıracak, kararlarını seçilen kuralla birleştirecek ve kendi pozisyonunu, bakiyesini ve istatistiklerini tutacak. Yönetici açısından tek trader olacak. Çocuklar ikinci kez bağımsız olarak çalıştırılmamalı.
- Çoğunluk bir örnektir. Varsayılan birleştirme kuralı, oy eşitliği ve çelişen komutların önceliği henüz kararlaştırılmadı.

## Otomasyon ve stratejiler

- Çalışma senaryosu, script seçimi ve parametreler JSON ile yönetilecek. AppConfig.json içinde tek kök AppSettings korunacak. Çalışma sırasında açıkça verilen değerlerle başlangıç ayarları geçersiz kılınabilecek.
- Her strateji ayrı bir C# scriptinde (.csx) yazılacak. SingleTrader scripti çalıştırarak Buy (al), Sell (sat), Flat (pozisyon kapat), TakeProfit (kâr al), StopLoss (zarar kes) veya None (pas geç) komutunu alacak. None açık pozisyonu kapatma talebi değildir.
- Scripti her barda derlemekten kaçın. Derlenmiş kod yeniden kullanılabilir, her trader'ın değişken durumu ayrı tutulur. İnsan ve kod geliştiren agent, ana uygulamayı yeniden derlemeden JSON ve CSX ile grafiksiz, etkileşim gerektirmeyen denemeler yapabilmeli.

## Performans, güvenilirlik ve okunabilirlik

- Mümkün olduğunca C# property ve uygun get/set erişimi kullan. Kritik iç döngülerde gerektiğinde private alanlara doğrudan eriş. Ortak LogManager ve TimeManager kullan. Eş zamanlı çalışmalarda ölçüm kimliklerinin çakışmasını önle.
- Aynı barları gereksiz yere kopyalama. Paylaşılan piyasa verisini tüketiciler değiştirmemeli veya temizlememeli. Trader'a özgü pozisyon, bakiye, sinyal, istatistik, script durumu ve değişebilir önbellekleri ayır.
- Eş zamanlı çalışmayı, iptali ve temizlemeyi birlikte tasarla. Geçersiz ayarları, script derleme hatalarını ve çalışma hatalarını ilgili trader bilgisiyle raporla. Bir hatanın diğer trader'ların durumunu bozmasını önle.
- Kısa ve açık metotlar, izlenebilir çağrı sırası ve az sayıda sorumluluk tercih et. refProje'deki uygun hesaplamaları yeniden kullan. Mimariyi aşamalı geliştir ve kullanıcı istemeden kapsamı genişletme.

## Gelecekteki etkileşim

- Önce offline veri kullanılacak. İleride aynı strateji ve işlem mantığı canlı veriyi de işleyebilmeli. Bar bazlı işleme önerildi. Tick, açık bar, kapanış ve yeniden bağlantı davranışı açık konular.
- İşlem motoru grafikten bağımsız çalışmalı. Bugün web grafiği mevcut. İleride masaüstü sağlayıcıları eklenebilmeli. Grafik kapalıyken çizim kaynakları gereksiz yere oluşturulmamalı.
- Uygulama başlangıçtan sonra iki yönlü etkileşime açık olacak. Dışarıdan komut ve sorgu alabilecek, durum, ilerleme, sinyal, hata ve sonuç döndürebilecek. Örneğin grafikte periyot değişimi analizi yeniden tetikleyebilecek. Devam eden çalışmanın sonuçları yeni seçimle karıştırılmamalı.
- Command/Event, IChartProvider, ChartManager, REST ve WebSocket olası çözümlerdir. Taşıma protokolü ve kesin API henüz seçilmedi.
