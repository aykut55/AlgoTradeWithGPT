# SingleTrader’dan MultipleTrader’a geçiş incelemesi

28.12.2026 · [Tasarım kararları](Trader.md) · [refProje senaryoları](refProje/Senaryolar.md)

**Geçiş öncesi durum** — Başarısız ilklemeye ilişkin hata giderildi ve SingleTrader testleri genişletildi. MultipleTrader tasarımında oy kaynağı, emir zamanı ve pozisyon kapatma davranışı hâlâ karara bağlanmalı.

**Uygulama güncellemesi** — [MultipleTrader ilk sürümü](MultipleTrader.md) tamamlandı. Aşağıdaki inceleme geliştirme öncesine aittir.

## İki projenin çalışma biçimi

refProje (d5ef151) aynı seride her çocuğu çalıştırır. [MultipleTrader.cs](../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs#L217) son yönleri sayar. Net, Majority, All, Any veya özel fonksiyon ile karar verir. Ana trader filtre ve emir adımlarını çalıştırır. İlk indekste ana emir aşamasına geçmez. Bu yapı çok sembollü portföy yönetimi değildir.

İnceleme sırasında AlgoTradeWithGPT içinde [MultipleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs) boş bir Trader alt sınıfıydı. [TraderManager](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderManager.cs#L127) kayıtlı her nesneyi her barda çağırır. [StrategyBase](../../codes/src/AlgoTrade.Core/Trading/Strategies/IStrategy.cs#L84) işlem bağlamı için SingleTrader bekler. İlk sürümde MultipleTrader yalnızca grubu yönetsin. Ana hesap ve çocuklar ayrı SingleTrader olsun. Yöneticide yalnızca grup kaydedilsin. Böylece çocukların aynı barda iki kez çağrılması önlenir. Grup için Configure sırasında varsayılan strateji bağlayan dal ayrıca ele alınmalı.

## Öncelikli bulgular

### 1. Başarısız Init sonrasında eski sonuçların kalması giderildi

[SingleTrader.Init](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L180) artık [Lists.Init](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.Record.cs#L81) çağrısını parametre doğrulamasından önce yapıyor. Reset çağrılmadan geçersiz parametrelerle yeniden başlatıldığında önceki koşumun IsFinalized bayrağı ve bar sayısı temizleniyor. Terminate eski listelerden analiz üretmiyor.

[SingleTraderTests](../../codes/tests/AlgoTrade.Tests/SingleTraderTests.cs) içindeki regresyon testi düzeltme öncesinde IsFinalized kontrolünde başarısız oldu. Düzeltme sonrasında geçersiz Init, Terminate ve aynı nesnede yeniden geçerli koşum doğrulandı. Yeni 19 test senaryosu bekleyen ters emir ve stop, son bar, yön kısıtı, yetersiz bütçe, kayma, komisyon, ters pozisyon, açılış boşluğu, aynı bar içinde stop ve hedef önceliği ile iz süren stopu da kapsıyor.

Ayrı derleme çıktısında 19 yeni senaryo ve 6 mevcut test geçti. Seçili testler arasında kesilen koşumu yeniden başlatma ve 512 bar üzerinde SingleTrader ile optimizasyon sonucunun karşılaştırılması var. Tüm test paketi çalıştırılmadı.

### 2. Oy kaynağı ve emir zamanı birlikte seçilmeli

[SingleTrader.Run](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L223) önce bekleyen emri işler, sonra strateji önerisini ve filtrelenmiş kararı üretir. [TraderLists](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.Record.cs#L119) sinyal ile gerçekleşmeyi ayrı kaydeder. LastSignal ve SignalsList gerçekleşmiş pozisyon yerine kullanılamaz. Örneğin bütçe yetersizse Buy önerisine rağmen çocuk Flat kalabilir. İşlem yapılmayan barda None gelirken Long pozisyon devam edebilir.

Öneri — Oyları çocukların bar sonundaki Position.Type değerlerinden üret. TradeParamsConfig.json içindeki Default profilinde NextBarOpen seçili. Hem çocuk hem ana hesap bu modeli kullanırsa 10. bar kapanışındaki Buy, 11. bar açılışında çocuğa yansır. Çocuk 11. bar sonunda hâlâ Long ise ve çoğunluk sağlanırsa ana hesap 12. bar açılışında girer. Bu ek gecikme tasarım kararıdır. Ana hesabı 11. bar açılışında çalıştırmak için 11. bar kapanışındaki oyu geriye taşımak gelecek bilgi kullanır. Aynı açılış hedeflenirse önceki kapanıştaki kararları kullanan ayrı bir model tanımlanmalı.

### 3. Flat ve None ayrı sonuçlar

[Merkezi çıkış dalı](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L280) otomatik çıkış ve strateji engeli yokken stratejiden gelen Flat komutunu None yapabiliyor. Bu davranış mevcut tekli akışta koşulludur. Default profilde ExitManagementMode ve FilterManagementMode Strategy olarak tanımlı. Birleşik kararı doğrudan strateji sinyali olarak vermek Central modunda kapatma talebini kaybettirebilir. Strategy modunda da yalnızca oy döndüren bir strateji kendi çıkış kontrollerini çalıştırmaz.

Öneri — Ana hesapta açıkça tanımlanmış bir hedef yön kullan. Eşit oyda Flat mevcut pozisyonu kapatsın. None mevcut durumu korusun. Stop, hedef, seans kapanışı ve yeniden giriş öncelikleri tek bir emir yolundan geçsin. Çocuk kârları ve komisyonları ana hesaba eklenmesin.

## Mevcut kapsam ve sonraki işler

| Konu | AlgoTradeWithGPT’de doğrulanan kod | Karar |
|---|---|---|
| Emir ve pozisyon | [Enter ve Flat](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L542) ters yönde önce kapatır. Aynı yön ek miktar açmaz. Yetersiz bütçede giriş reddedilir. | Sabit miktarla ters işlem ve iki bacağın komisyonu doğrulandı. PyramidingEnabled alanı tek başına pozisyon artırmıyor. |
| Çıkışlar | [Çıkış kuralları](Trader.md) kapanış, HighLow, stop, hedef, iz süren ve kademeli çıkışları kapsıyor. Aynı barda iki temasın önceliği Central ve SimpleStrategy arasında farklı olabiliyor. | İki mod için beklenen fiyatı ve yönü ayrı doğrula. |
| Maliyet ve performans | [TradeParams](../../codes/src/AlgoTrade.Core/Trading/Traders/TradeParams.cs#L62) sabit ve oransal komisyonu, [işlem fiyatı](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L395) HighLow, sabit ve yüzdesel kaymayı destekliyor. Terminate istatistik, performans ve metrikleri hesaplıyor. | Kaymayı ikinci kez düşme. Ana hesap ile çocuk dökümlerini ayrı tut. |
| Strateji ve filtreler | Strateji sahipliği kontrolü, zaman, gün, seans, yön ve strateji filtreleri var. [TradeParams.Copy](../../codes/src/AlgoTrade.Core/Trading/Traders/TradeParams.cs#L118) iç ayarları da kopyalıyor. | Çocuklara ayrı strateji ve ayar kopyası ver. Gösterge dizilerini salt okunur kullan. refProje sorgu ve getiri eğrisi filtresi ilk sürüm için ön koşul değil. |
| Doğrulama | [TraderValidator](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderValidator.cs#L18) bar ve işlem geçmişini kontrol ediyor. SingleTrader doğrulama sonucunu logluyor. | Testlerde başarıyı doğrudan doğrula. Sadece koşumun bitmesini başarı sayma. |
| Optimizasyon | [WorkflowTests](../../codes/tests/AlgoTrade.Tests/WorkflowTests.cs#L257) paralel sıralama, metrik, eğri ve devam noktası karşılaştırmalarını içeriyor. | Yeni performans ölçümü yapılmadı. Büyük tarama ölçümü ve MultipleTraderOptimizer ertelenmiş durumda. |

## İlk birleşik koşum için kabul örnekleri

- Tek çocukta oy ve ana yönü, seçilen gerçekleşme gecikmesini hesaba katarak karşılaştır.
- Long, Long, Short için Majority alış, All ve Any Flat üretmeli. Net eşik 1 ve 2 için sırasıyla alış ve Flat beklenir.
- Açık Long üzerinde eşit oy, sinyalsiz bar, reddedilen giriş ve stop sonrası yeniden giriş ayrı örneklerde izlenmeli.
- N bar sonunda her çocuk ve ana hesap tam N bar işlemeli. Son barın bekleyen emri sonraki koşuma aktarılmamalı.
- Bir çocuk Init sırasında hata verdiğinde diğerlerinin temizlendiğini ve tekrar başlatmanın bağımsız sonuç verdiğini doğrula.
