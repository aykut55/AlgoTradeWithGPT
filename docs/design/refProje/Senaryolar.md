# Strateji, sorgu ve çalışma senaryoları

[Ana harita](README.md) · [Tek bar](Calisma.md) · [Motor sınıfları](Motor.md) · [Stratejiler](Stratejiler.md) · [Tarama sınıfları](Taramalar.md)

## Hangi sınıf hangi problemi çözer?

| Soru | Başlangıç |
|---|---|
| Tek veri serisinde bir strateji ne yaptı? | SingleTrader |
| Aynı seride farklı stratejilerin ortak kararı ne olur? | MultipleTrader |
| Önce sanal pozisyonu izleyip eşik aşılınca gerçek motora iletmek istiyorum | ConfirmingSingleTrader |
| Birleşik yönü de teyit etmek istiyorum | ConfirmingMultipleTrader |
| Aynı stratejide farklı parametreler ne sonuç verdi? | SingleTraderOptimizer |
| Farklı sembol ve periyotlarda sonuçları karşılaştırmak istiyorum | Scanner ailesi |
| Emir üretmeden bar bazlı sütunlar istiyorum | QueryOnly, IQuery ve sorgu tarayıcıları |
| Python'da düzenlediğim sinyalleri tekrar yürütmek istiyorum | [ReplaySignalStrategy ve ReplayRunner](Python.md) |

## Strateji ve göstergenin kurulması

[StrategyRegistry.AutoRegister](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyRegistry.cs#L20) somut BaseStrategy türevlerini sınıf adıyla bulur. `CreateStrategy` için boş isimde SimpleMAStrategy seçilir. Bilinmeyen bir ad hata üretir. Registry, uygun statik üretme metodunu (90), ardından parametrelerle eşleşen kurucuyu (127) dener. Tip dönüşümü (211) ve JsonElement çözümleme (267) parametrenin stratejiye hangi biçimde ulaştığını belirler.

| Sözleşme | Kullanım |
|---|---|
| IStrategy.Name / Parameters | Çalışmanın kimliği ve kullanılan değerler |
| OnInit | Gerekli seriler ve göstergeler hazırlanır. |
| OnStep(int) | Her uygun bar için TradeSignals döner. |
| IsValidParameterCombination | Geçersiz parametreler optimizasyonda çalıştırılmadan elenebilir. Varsayılan kabul davranışı stratejide değiştirilebilir. |
| GetPlotIndicators | Grafik için gösterge serileri sunulur. |
| Reset / Dispose | Tekrar kullanıma hazırlama ve kaynakların bırakılması |

**Okuma örneği** — [SimpleMAStrategy](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMAStrategy.cs#L155) içinde OnInit (155) ile başla. OnStep (200) ilk olarak yeterli geçmiş ve kullanılabilir seri olup olmadığını kontrol eder. Örneğin dönemler 10 ve 20 ise indeks 19'da `None` döner. 20'den itibaren diğer koşullar değerlendirilir. Parametre kontrolü için 602, grafiğe aktarılan seriler için 637. satıra git.

[IndicatorManager](Gostergeler.md) gösterge dizilerini yönetir. GetOrCalculate (176) hesaplama ve önbellek yoludur. GetCachedIndicators ve GetCacheStats ile içeriği incele. ClearCache (236) ile Reset (156) arasında veri temizliği farkı vardır. Ortalama hesaplamalarında MovingAverageCalculator'ın tüm partial parçalarını [sınıf dizininden](Siniflar.md) bul. Aynı adlı Python dosyasını C# çağrısının otomatik bir parçası sayma.

**Sorgu yolu** — QueryRegistry, BaseQuery türevlerini bulur. SimpleQuery somut örnektir. IQuery.OnExecute değer listesi, ColumnNames ise sütun adları sağlar. SingleTrader.ExecuteQuery satıra indeks ve zamanı da ekler. Sütun ve değer adetlerinin uyumunu kontrol et. TradeAndQuery modunda sorgu aynı barın işlem adımlarından sonra yürür.

## Birden fazla kararın birleşmesi

[MultipleTrader.Run](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs#L313) aynı indeks için çocuk trader'ları çalıştırır. `BuildConsensusSignal` (217) çocukların son A, S, F yönlerini sayar. Özel karar sağlayıcısı varsa onun sonucu kullanılabilir. Birleşik komut ana trader'ın zaman, getiri eğrisi ve emir adımlarından geçer.

| Seçim | Kural | A, A, S için |
|---|---|---|
| majority | Çocukların yarısından fazlası aynı yöndeyse o yön, aksi halde Flat | Buy |
| all | Tüm çocuklar aynı alış veya satış yönünde olmalı | Flat |
| any | İki zıt yön birlikteyse Flat. Tek tarafta en az bir oy varsa o yön | Flat |
| net | Alış sayısı eksi satış sayısı eşikle karşılaştırılır. Tanımsız kipte de bu yol kullanılır. | Net +1. Eşik 1 ise Buy, 2 ise Flat |

Bir sonraki barda yeni bir sinyal çıkmasa da çocuk açık pozisyon taşımaya devam edebilir. Uzlaşmayı incelerken yalnızca o barın `OnStep` çıktısını saymak hatalı sonuç verebilir.

### Ortak bar raporu

**refProje** içinde [WriteMultipleTraderListsToFiles](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs#L481) varsayılan dosya adlarıyla MultipleTraderLists.csv ve MultipleTraderLists.txt üretir. [CSV başlığı ve satırları](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs#L621) bar numarası, tarih, saat, OHLC, hacim, miktar ve değişim alanlarından sonra MainTrader, Trader0, Trader1 ve devamı için Yon, Seviye, Sinyal üçlüsünü yan yana yazar. [SingleTrader](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L1951) SinyalList değerini SonYon üzerinden A için +1, S için −1, F için 0 olarak kaydeder. Bu değer yeni emir gelmeyen bir barda da taşınabilir.

**AlgoTradeWithGPT** içinde Main ve Children altındaki [hesap raporları](../MultipleTrader.md#uygulanan-hesap-raporları) ayrı yazılır. SingleTraderLists.csv her hesap için Positions, Signals, EffectiveCommand ve AppliedCommand sütunlarını taşır. Ek olarak [ortak bar raporu](../MultipleTrader.md#ortak-bar-raporu-ve-grafik-menüsü) çocuk Id değerlerini sütun öneki olarak kullanır. Sinyal ve gerçekleşmiş pozisyon ayrı tutulur. Oylar, bileşke, çıkış ve kilit bilgisi aynı satıra eklenir.

## Teyit

`ConfirmingSingleTrader.Run` (190) önce sinyal trader'ını yürütür. `ConfirmingMultipleTrader.Run` (198) çoklu kararı teyit yoluna bağlar. [VirtualPositionConfirmer.Resolve](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/VirtualPositionConfirmer.cs#L88) güncel yön, ham sinyal ve fiyatla durum tutar.

1. İlk yönde sanal giriş fiyatı kaydedilir. Teyit gelene kadar `None` dönebilir.
2. Yön değişiminde `ConflictMode`, düz konuma geçişte `FlattenImmediatelyOnFlatSignal` incelenir. `CancelAndRestart` sanal başlangıcı değiştirebilir.
3. A yönünde fiyat eksi giriş, S yönünde giriş eksi fiyat kullanılır. Yüzde seçiliyse fark giriş fiyatına oranlanır. Giriş sıfırken yüzdelik değer sıfır alınır.
4. `ProfitOnly` için sonuç ≥ ProfitThreshold, `LossOnly` için sonuç ≤ LossThreshold aranır. Diğer kolda iki koşuldan biri yeterlidir. Örneğin A konumunda giriş 100, fiyat 102, yüzde eşiği 2 ise kâr koşulu sağlanır.
5. Teyit edilen yön ana trader'a iletilir. Ana trader'ın kendi filtreleri hâlâ geçerlidir. Teyitli durumdayken düz konuma dönüş yeni döngünün sınırıdır.

### Teyit ve işlem içi zarar ölçümü · 28.12.2026

refProje d5ef151 kaynakları yeniden incelendi.

- [ConfirmingSingleTrader.ResolveConfirmedSignal](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs#L181) ilk olarak sinyal trader'ının SonYon değerini, strategySignal alanını ve bar kapanışını alır. [Run](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs#L190) ana hesabın zaman ve özsermaye filtrelerini sonradan uygular. Buradaki strategySignal, AlgoTradeWithGPT içindeki RawStrategySignal ile otomatik olarak eşdeğer kabul edilmemelidir.
- [VirtualPositionConfirmer](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/VirtualPositionConfirmer.cs#L88) sanal referansı ilk yönün görüldüğü kapanıştan alır. Yüzde kapalıyken eşik yönlü fiyat farkıdır. Miktar, kontrat çarpanı ve komisyon burada hesaba girmez. Both iki eşikten herhangi birini kabul eder. Teyit sonrası rawSignal aktarılır. Teyitli durumda yön doğrudan tersine dönerse FLAT görülmeden yeni bekleme başlatılmaz. İlk sanal giriş barında eşik değerlendirilmez.
- [ConfirmingSingleTraderLists](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs#L381) bar, kapanış, sinyal hesabı, sanal yön, teyit ve ana hesap bilgilerini kaydeder. Bu tabloda her zararlı dönemin süresi ve parasal dibi bulunmaz.
- [KarZarar](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/KarZarar.cs#L159) normal hesap yolunda yönlü puanı miktarla çarpar, yüzdeyi giriş fiyatına oranlar. [Sayaçlar](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/KarZarar.cs#L230) kârda ve zararda ters yönde artıp azalır, sıfırda ikisi de sıfırlanır. Bunlar toplam zararlı kapanış sayısını veya en uzun kesintisiz süreyi vermez.

AlgoTradeWithGPT içinde [bağımsız analiz](../PositionAnalysis.md) arşivde gerçekleşen giriş fiyatını sanal referans alır. Eşik bar kapanışında değerlendirilir. Sonraki açılışta giriş simüle edilir ve kaynak çıkışı korunur. SingleTrader emir akışı değişmez.

refProje 07 bileşke sinyaline teyit uygular. AlgoTradeWithGPT [13] [Teyitli MultipleTrader](../MultipleTrader.md#teyitli-multipletrader) koşumunda sanal referans MainTrader’ın gerçekleşen girişidir. Bileşke kararının verildiği bar ile giriş barı farklı olabilir.

## Optimizasyon

Referans projede `03_RunSingleTraderOptWithProgressAsync.csx`, `Config_03_SingleTraderOpt.csx` dosyasını yükler. Strateji fabrikası sabit parametreleri kopyalar ve aynı adlı alanlara aday değerlerini yazar.

`AlgoTrader` (2970), `Run` çağrısından önce `GenerateParameterCombinations` (860) ile tüm adayları hazırlar. Özyinelemeli yardımcı (871) her aralık için `ParameterRange.GetValues` (39) çağırır ve her kombinasyonu ayrı sözlük olarak `AllCombinations` listesine ekler. `SingleTraderOptimizer.Run` (283) hazır listeyi zorunlu tutar. Üç hızlı dönem ve dört yavaş dönem, eleme öncesinde 12 aday oluşturur.

- Her adayda strateji fabrikası çağrılır (361). `IsValidParameterCombination` başarısızsa strateji bırakılıp aday atlanır.
- Geçerli aday için ayrı bir SingleTrader oluşturulur (390). Strateji atanır, barlar yürütülür, süre alınır ve Finalize (408) çağrılır. `statistics.GetOptimizationSummary` (419) özeti verir.
- İlerleme, dosya çıktısı ve sonuç nesnelerini incelemek için 429–452 arasına bak. Strateji ve trader bırakılır. Bekleyen yazımlar döngü sonunda boşaltılır.
- `GetBestResult` (468) elde tutulan Results içinde NetProfit azalan sırayla ilk sonucu verir. Boş koleksiyonda null döner. Dosyaların sıralama seçenekleri ayrı uygulanır. `FileFlushIntervalMs` ve `FlushPendingToFiles` yazma zamanını, `WriteSortedFiles` (739) sıralanmış dışa aktarımı yönetir.

Referans projede 03 koşum scripti sıralama seçeneklerini SetSingleTraderOptSortOutputConfig ile aktarır. Optimizasyon sınıfının içinde bekleyen dosya yazımları ve üç ayrı sıralama seçeneği bulunur. AlgoTradeWithGPT uygulamasındaki New ve Continue akışı için [optimizasyon belgesine](../Optimization.md) bak.

25 Aralık 2026 tarihli örnekte konsol 874 adaylık taramanın seçilmiş sütunlarını gösterir. Ana CSV 111 sütun içerir. Bunlar CombNo, iki parametre, 107 istatistik alanı ve ExecTime(ms) sütunudur. TXT başlığının üstünde 1360 eşittir ve altında 1360 tire bulunur. AlgoTradeWithGPT geniş çıktısında bu dizilimi kendi parametre adlarıyla kullanır ve ek alanları sağa ekler. Üç sıralanmış TXT/CSV çiftinin başlıklarında sırasıyla GetiriFiyatNet, GetiriFiyat ve ScoreFiyatNet yazar. Konsolun sütun açıklamasında geçen Net Return % ifadesi bu örnekteki ilk dosyanın gerçek sıralama alanından farklıdır. Alanları koşum ayarları belirler.

refProje SingleTraderOptimizer.cs içinde ana TXT tarih ve ayraçlarla başlar (636). Ana CSV sütun adlarıyla başlar. Sıralı CSV ilk satırında # BarSayisi açıklaması yer alır (796). Sıralı TXT başlığı sıralama alanını, tarihi ve veri aralığını içerir (829–833). Gün sayısı ilk ve son bar arasındaki takvim süresidir. Yıl karşılığı 365,25 gün üzerinden hesaplanır.

refProje Trading/Core/Statistics.cs içinde ScoreFiyatNet, net getiri yüzdesinin brüt maksimum düşüş yüzdesine bölümüdür. Payda sıfırsa sonuç sıfırdır (1263, 2488–2489). İlk satırda -3931,80 / 45,50 yaklaşık -86,42 verir. Net düşüş yüzdesi 3935,78 ayrı bir sütundur. Bu gözlem AlgoTradeWithGPT için bir skor kararı değildir.

## On iki tarama yolu

Tablodaki sınıf adının sonundaki `Scanner` yerine `Scan` yazıldığında ilgili JSON kök bölümü bulunur.

| Değişen eksen | Strateji menüsü ve sınıfı | Sorgu menüsü ve sınıfı |
|---|---|---|
| Sembol | 10 SymbolScanner | 16 QuerySymbolScanner |
| Periyot | 11 TimeframeScanner | 17 QueryTimeframeScanner |
| Birden fazla strateji veya sorgu ve periyot | 12 MultiStrategyTimeframeScanner | 18 MultiQueryTimeframeScanner |
| Sembol ve periyot | 13 SymbolTimeframeScanner | 19 QuerySymbolTimeframeScanner |
| Birden fazla strateji veya sorgu ve sembol | 14 MultiStrategySymbolScanner | 20 MultiQuerySymbolScanner |
| Tüm eksenler | 15 MultiStrategySymbolTimeframeScanner | 21 MultiQuerySymbolTimeframeScanner |

`SymbolTimeframeScanner` örneğinde dosya okunur (141), IndicatorManager hazırlanır (149), SingleTrader oluşturulup TradeOnly seçilir (152–154) ve barlar çalıştırılır (175). Bu yaklaşımda her dosyanın kendi bar sayısı ve zaman aralığı olabilir. Farklı sembollerin aynı indeksinin aynı zamana karşılık geldiği varsayılmamalı.

## CSX betikleri

[Numaralı betik karşılaştırması](NumaraliScriptler.md) 01–19 için menüleri, temel işlevi ve AlgoTradeWithGPT karşılığını ayrı ayrı gösterir.

Console seçimi 8 üzerinden [ScriptExecutor](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ScriptExecutor.cs#L63) izlenir. `PreProcessLoadDirectives` dosya eklemelerini işler. `Compile` (128) derler, `RunCompiledAsync` (172) derlenmiş betiği verilen globals ile çalıştırır. `ExecuteAsync` (219) ve `Cancel` (236) yürütme ve iptal girişleridir. [Betik dizini](Girdiler.md) hangi dosyanın hangi çağrıları kullandığını gösterir. CSX dosyaları yürütülebilir koddur. Bu envanter çıkarılırken çalıştırılmadılar.

25 Aralık 2026 kaynak doğrulaması. ScriptExecutor.cs içinde metodun tam adı CompileScript (128). Ön işleme eksik #load dosyasını yorum satırına çeviriyor (83). ScriptGlobals.cs Log, SendResult, OnProgress, OnSignal, Cleanup, Setup, RunAll ve çizim yardımcılarını sunuyor. Program.cs 4578 sonrasında ESC ile iptal belirteci gönderiliyor. inputs/scripts içindeki 01_RunSingleTraderWithProgressAsync.csx ve 03_RunSingleTraderOptWithProgressAsync.csx kendi Config_01 ve Config_03 dosyalarını #load ile alıyor. 01 bar döngüsünde iptali denetliyor ve dosya ile grafik görevlerini bekliyor. 03 aralıkları, sinyalleri ve sıralama ayarlarını aktarıp RunSingleTraderOptWithProgressAsync çağırıyor. DearImGuiBundleDataPlotter içindeki scriptRunner.py Python ortamına ait. AlgoTradeWithGPT için [koşum scriptleri tasarımı](../RunScripts.md) ayrı tutulur.
