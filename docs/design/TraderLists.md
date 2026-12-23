# TraderLists

[SingleTrader](../../codes/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) her koşumda kendi [listelerini](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.cs) kullanır. refProje içindeki [Lists.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Lists.cs) dosyasında tanımlı 43 listeye ek olarak stratejinin yönü ayrı tutulur.

```csharp
var lists = trader.GetLists();
if (lists.BarCount > 0)
{
    int i = lists.LastBarIndex;
    var signal = lists.SignalsList[i];
    var position = lists.PositionsList[i];
    var balance = lists.GrossBalanceAmountList[i];
}
```

[Bar güncellemeleri](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.Record.cs) her bar için tek kayıt kullanır. Pozisyon değişimlerine ait bilgiler yalnızca değişim olduğunda saklanır. Her sütun salt okunur bir görünümdür. Bar ve işlem kayıtları paylaşılır. Liste başına bar sayısı kadar yeni dizi oluşturulmaz.

- Reset ve Init sonrasında bütün listelerin Count değeri DataCount, yani Data.Bars.Count olur. BarCount tamamlanan bar sayısıdır. İşlenmemiş sayısal alanlar 0, yön metni boş, bayraklar false, emirler None değerindedir. BarIndexList[i] her zaman i değerini verir. Brüt ve net bakiye ile özsermaye başlangıç sermayesiyle, normalize özsermaye 100 ile başlar. Henüz hesaplanmayan sütunların değeri 0 olarak kalır.
- Reset ve Init geçmişi temizler. Ayrılan kapasite sonraki koşumda yeniden kullanılır. Terminate sonrasında kayıtlar okunabilir. Aynı trader yazarken eş zamanlı okuma desteklenmez.
- SignalsList nihai sinyal yönünü taşır. PositionsList emir işlendikten sonraki gerçek yönü taşır. İkisinde de Short -1, Flat 0, Long +1 değerindedir. DirectionList yalnızca değişim barında Long, Short veya Flat yazar. ExecutionPriceList bardaki son gerçekleşme fiyatıdır. Aynı barda açılış ve bar içi çıkış varsa komisyonlar toplanır. Her bacağın fiyatı TradeHistory üzerinden okunur.
- OrderCommandList stratejinin ürettiği TradeSignals değeridir. Sayısal kodlar refProje ile birebir aynı değildir. OrderStatusList gerçekleşme barında geçişi gösterir. Aynı barda Skip gelirse gerçekleşen geçiş önceliklidir.
- TradeCountList pozisyon değişimlerini sayar. Ters işlem bir değişim, iki emir bacağı sayılır. CommissionTradeCountList ve CommissionQuantityList toplam emir bacağı sayısını ve işlem miktarını gösterir. Kapanan işlem sayısı için TradeHistory.Count kullanılır.
- Açık pozisyonun brüt sonucu bar kapanışında hesaplanır. Kârlı ve zararlı barlar bu sonuca göre birikimli sayılır.
- TakeProfitList ve StopLossList ilgili sinyalle gerçekleşen kapanışı gösterir. StopLossLevelList ve TakeProfitLevelList değerlendirme sırasında geçerli fiyatları taşır. Pasif seviyeler null olur. EffectiveCommandList koruyucu çıkış dahil nihai komuttur. OrderCommandList ham strateji komutudur. `TrailingStopLevelList` pasifken null, aynı seviyeyi taşıyan `TrailingStopList` ise 0 verir. Üç mikro miktar alanı henüz hesaplanmaz.
- EffectiveCommandList sinyal barında alınan karardır. NextBarOpen için yeni giriş izni sonraki bar açılışında kesinleşir. AppliedCommandList gerçekleşme barındaki son işlenen komutu gösterir. Aynı barda birden fazla işlem için TradeHistory kullanılır.
- EntryBlockReasonList giriş engelleme nedenini tutar. None, Day, Time, LongDisabled, ShortDisabled, Strategy ve EndOfSession değerlerini alır. SessionEndedList kapanış kuralının etkin olduğu barları işaretler. IsTradeEnabledList genel gün, saat, seans ve en az bir yön iznini gösterir. Stratejinin yön bazlı veto kararı aday oluştuğunda kaydedilir.
- TrailingStopLevelList ve SteppedExitLevelList o barda kontrol edilen fiyatları gösterir. Etkinleşmeyen seviyeler null olur. İki kural da kapalıysa bu seviyeler için bar kaydı ayrılmaz. StopLossList izleyen stopu, TakeProfitList seviyeli çıkışı da kapsar. Kesin neden TradeHistory içindeki ExitReason alanındadır.

## Açık pozisyonun brüt sonucu

GrossUnrealizedProfitContractPointsList açık puanı o barın birim sayısıyla çarpar. UnitCountList açık miktarı, QuantityList çarpan dahil miktarı gösterir. ContractCountList, ShareCountList ve LotCountList yalnızca ilgili birim aktif olduğunda miktarı gösterir. CommissionQuantityList birim sayısını temel alır. Açılış 100, kapanış 110, Long 2 kontrat ve çarpan 10 olduğunda açık sonuç 10 puan, %10, 20 kontrat-puan ve 200 TL olur.

## Komisyon, gerçekleşen sonuç ve özsermaye

CommissionAmountList ilgili bardaki komisyonu, TotalCommissionAmountList o ana kadar ödenen toplamı gösterir. İşlemsiz barda ilk değer sıfırdır. İkincisi korunur. CommissionPerOrder varsa birim sayısından bağımsız olarak her işlem bacağına bir kez uygulanır. Hisse başına 0,10 TL komisyonla 1.000 adetlik yön değişimi 100 TL kapanış ve 100 TL açılış ücreti doğurur. Birim bazlı modelde birim sayısı CommissionMultiplier ile çarpılır. Bir kontrat ve 20 TL katsayıyla açılış 20 TL, yön değişimi 40 TL tutar. Bu iki bar sonunda toplam 60 TL olur.

| Liste | Hesap |
|---|---|
| GrossRealizedProfitPointsList | Kapanan işlemlerin yönlü puan toplamı |
| GrossRealizedProfitContractPointsList | Her kapanışın puanı kendi birim sayısıyla çarpılıp toplanır |
| GrossRealizedProfitAmountList | Gerçekleşen brüt parasal sonuç |
| NetRealizedProfitAmountList | Gerçekleşen brüt sonuçtan kapanmış işlemlerin giriş ve çıkış komisyonları düşülür |
| GrossBalanceAmountList | Başlangıç sermayesi + gerçekleşen brüt sonuç |
| NetBalanceAmountList | Brüt bakiyeden açık pozisyonun giriş ücreti dahil tüm komisyonlar düşülür |
| GrossEquityAmountList | Brüt bakiye + açık pozisyonun brüt sonucu |
| NetEquityAmountList | Net bakiye + açık pozisyonun brüt sonucu |

Açık pozisyonun yüzdesi giriş fiyatına göredir. CommissionPercentList ve TotalCommissionPercentList başlangıç sermayesine oranı gösterir. Gerçekleşen sonuç, bakiye ve özsermaye yüzdeleri başlangıç sermayesine göre değişimi gösterir. Örneğin 100.000 TL'den 105.000 TL'ye çıkış %5 olur.

## Puan, parasal tutar ve yüzde

| Sonuç | Puan | Tutar | Yüzde |
|---|---|---|---|
| Açık brüt | GrossUnrealizedProfitPointsList | GrossUnrealizedProfitAmountList | GrossUnrealizedProfitPercentList |
| Açık net | NetUnrealizedProfitPointsList | NetUnrealizedProfitAmountList | NetUnrealizedProfitPercentList |
| Gerçekleşmiş brüt | GrossRealizedProfitPointsList | GrossRealizedProfitAmountList | GrossRealizedProfitPercentList |
| Gerçekleşmiş net | NetRealizedProfitPointsList | NetRealizedProfitAmountList | NetRealizedProfitPercentList |
| Brüt getiri | GrossReturnPointsList | GrossReturnAmountList | GrossReturnAmountPercentList |
| Net getiri | NetReturnPointsList | NetReturnAmountList | NetReturnAmountPercentList |
| Bar komisyonu | CommissionPointsList | CommissionAmountList | CommissionPercentList |
| Toplam komisyon | TotalCommissionPointsList | TotalCommissionAmountList | TotalCommissionPercentList |

Açık net sonuçtan yalnızca ödenen giriş komisyonu düşülür. Kapanışta iki komisyon da gerçekleşmiş net sonuca geçer. Yön değişiminde eski çıkış ve yeni giriş ücretleri ayrı ayrı kendi birim sayısı × sözleşme çarpanına bölünür. Örneğin 2 kontrat, 10 çarpan ve kontrat başına 20 TL komisyon için tek yönde 40 TL, yani 2 puan kesilir.

Açık ve gerçekleşmiş net sonuçların toplamı, puan ve tutar cinsinden net getiriyi verir. Açık pozisyon yüzdesi giriş fiyatına, birikimli gerçekleşmiş sonuç yüzdesi başlangıç sermayesine göre hesaplanır. Bu yüzdeler toplanmaz. Strateji çağrısından önceki değerler için ilk altı satırdaki adlara ve toplam komisyon alanlarına BeforeStrategy öneki eklenir.

Balance ve Equity sermaye dahil parasal büyüklüklerdir. Return başlangıçta 0, Equity başlangıç sermayesi kadardır. Puan bakiyeleri, raporlardaki başlangıç değerini (`InitialCapital`) brüt veya net puan getirisine ekler. Puan getiri yüzdesi aynı başlangıç değeri üzerinden hesaplanır. Payda sıfırsa sonuç 0 olur. Parasal getiri yüzdesi için `AmountPercentList` alanları kullanılır.

## Bar indeksleri

AlgoTrader.Run(15, 30) iki sınır dahil 16 barı işler. İlk çağrı Run(15, true, false) olur. Strateji ve tüm liste okuyucuları aynı veri indeksini kullanır. SignalsList[15] ilk işlenen sinyaldir. 0–14 ve 30 sonrasındaki kayıtlar başlangıç değerlerinde kalır. FirstBarIndex 15, LastBarIndex 30, BarCount 16 olur. Tek barlık aralıkta iki bayrak da true olur.

## Koşumun aşamaları

- Reset() tüm serileri ve özetleri temizler. Init() yeni koşumu önceki kapasiteyi kullanarak hazırlar.

1. OnFirstBar(this) çağıranın ilk olarak işaretlediği bar için ilk veri indeksini ve Flat durumunu bir kez hazırlar. Ek bar oluşturmaz.
2. UpdateBeforeStrategy(this) bekleyen emrin açılışta uygulanmasından sonra, Strategy.Run(i, isFirstBar, isLastBar) öncesinde kaydı açar. Kapanış fiyatıyla değerleme yapılır. Bu sırada BarIndexList ve aşağıdaki listeler güncel i indeksini içerir. BarCount henüz tamamlanan bar sayısıdır.
3. UpdateAfterStrategy(this) sinyal değerlendirildikten sonra aynı kaydı tamamlar. BarCount bir artar. CurrentBarClose ile yön değiştiğinde önceki pozisyonun kârı ilk aşamada görünür. Yeni pozisyonun açık sonucu gerçekleşme fiyatı ve bar kapanışı üzerinden hesaplanır.
4. [FinalizeLists()](../../codes/src/AlgoTrade.Core/Trading/Traders/TraderLists.Finalize.cs) SingleTrader.Run() sonunda isLastBar true olduğunda son barın kaydı tamamlandıktan sonra bir kez çalışır. Yarım kalan koşumda bar kayıtları korunur, sonuç serileri başlangıç değerlerinde kalır. Sonuçlar okunmadan önce IsFinalized kontrol edilir.

| Strateji öncesi liste | Anlamı |
|---|---|
| BeforeStrategyPositionsList | Açılış işlemleri sonrası pozisyon yönü |
| BeforeStrategyGrossUnrealizedProfitPointsList | Açık brüt kâr/zarar, puan |
| BeforeStrategyGrossUnrealizedProfitContractPointsList | Açık puan × strateji öncesi birim sayısı |
| BeforeStrategyGrossUnrealizedProfitAmountList | Açık brüt kâr/zarar, tutar |
| BeforeStrategyGrossUnrealizedProfitPercentList | Giriş fiyatına göre yüzde |
| BeforeStrategyGrossRealizedProfitAmountList | Gerçekleşmiş toplam brüt sonuç |
| BeforeStrategyGrossBalanceAmountList | Başlangıç sermayesi + gerçekleşen brüt sonuç |
| BeforeStrategyNetBalanceAmountList | Ödenen komisyonlar düşüldükten sonraki bakiye |
| BeforeStrategyTotalCommissionAmountList | Strateji öncesi birikimli komisyon |
| BeforeStrategyGrossEquityAmountList ve BeforeStrategyNetEquityAmountList | İlgili bakiye + açık pozisyon sonucu |
| IsTradeEnabledList | Genel giriş izni ve en az bir etkin yön |
| IsCloseEnabledList | Kapatılabilir açık pozisyon var |

Bu değerler SingleTrader üzerinden okunur. IStrategy arayüzüne liste parametresi eklenmedi.

| Sonuç | Hesap |
|---|---|
| GrossDrawdownAmountList | Başlangıç sermayesi dahil o ana kadarki en yüksek brüt özsermaye eksi mevcut brüt özsermaye |
| GrossDrawdownPercentList | Düşüş tutarının o ana kadarki zirveye yüzde oranı |
| NormalizedGrossEquityList | Başlangıç sermayesi 100 kabul edilen brüt özsermaye |
| MaxDrawdownAmount, MaxDrawdownPercent | Tutar ve yüzde olarak ayrı ayrı en büyük düşüş |
| CumulativeReturnPercent | Son barın başlangıç sermayesine göre brüt getiri yüzdesi |

Sonuç serileri tek bir zirve dizisini paylaşır. Ek depolama bar başına 8 bayttır. Komisyon dahil değildir. Kayma etkin olduğunda gerçekleşme fiyatına yansır.

## Bar ve yön

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| BarIndexList | BarIndexList | int | Aktif |
| YonList | DirectionList | string | Aktif |
| SeviyeList | ExecutionPriceList | double | Aktif |
| SinyalList | PositionsList | sbyte | Aktif |
| Ek strateji yönü | SignalsList | sbyte | Aktif |

## İşlem izinleri ve emirler

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| IsTradeEnabledList | IsTradeEnabledList | bool | Aktif |
| IsPozKapatEnabledList | IsCloseEnabledList | bool | Aktif |
| EmirKomutList | OrderCommandList | TradeSignals | Aktif |
| EmirStatusList | OrderStatusList | OrderStatus | Aktif |

## Açık kâr/zarar ve çıkışlar

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| KarZararPuanList | GrossUnrealizedProfitPointsList | double | Aktif |
| KarZararFiyatList | GrossUnrealizedProfitAmountList | double | Aktif |
| KarZararPuanYuzdeList | GrossUnrealizedProfitPercentList | double | Aktif |
| KarZararFiyatYuzdeList | GrossUnrealizedProfitPercentList | double | Aktif |
| KarAlList | TakeProfitList | bool | Aktif |
| ZararKesList | StopLossList | bool | Aktif |
| IzleyenStopList | TrailingStopList | double | TrailingStopLevelList seviyesi, pasifse 0 |

## Sayaçlar

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| IslemSayisiList | TradeCountList | int | Aktif |
| AlisSayisiList | BuyCountList | int | Aktif |
| SatisSayisiList | SellCountList | int | Aktif |
| FlatSayisiList | FlatCountList | int | Aktif |
| PassSayisiList | SkipCountList | int | Aktif |
| KardaBarSayisiList | ProfitableBarCountList | int | Aktif |
| ZarardaBarSayisiList | LosingBarCountList | int | Aktif |

## Miktar ve komisyon

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| KontratSayisiList | ContractCountList | double | Aktif |
| VarlikAdedSayisiList | QuantityList | double | Aktif |
| VarlikAdedSayisiMicroList | MicroQuantityList | double | Başlangıç değeri |
| SonVarlikAdedSayisiList | LastQuantityList | double | Aktif |
| SonVarlikAdedSayisiMicroList | LastMicroQuantityList | double | Başlangıç değeri |
| KomisyonVarlikAdedSayisiList | CommissionQuantityList | double | Aktif |
| KomisyonVarlikAdedSayisiMicroList | CommissionMicroQuantityList | double | Başlangıç değeri |
| KomisyonIslemSayisiList | CommissionTradeCountList | int | Aktif |
| KomisyonFiyatList | CommissionAmountList | double | Aktif |

## Brüt bakiye ve getiri

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| BakiyePuanList | GrossBalancePointsList | double | Başlangıç değeri + brüt puan getirisi |
| BakiyeFiyatList | GrossBalanceAmountList | double | Aktif |
| GetiriPuanList | GrossReturnPointsList | double | Aktif |
| GetiriFiyatList | GrossReturnAmountList | double | Aktif |
| GetiriPuanYuzdeList | GrossReturnPointsPercentList | double | Brüt puan getirisinin başlangıç değerine oranı (%) |
| GetiriFiyatYuzdeList | GrossReturnAmountPercentList | double | Aktif |

## Net bakiye ve getiri

| refProje | TraderLists | Eleman tipi | Durum |
|---|---|---|---|
| BakiyePuanNetList | NetBalancePointsList | double | Başlangıç değeri + net puan getirisi |
| BakiyeFiyatNetList | NetBalanceAmountList | double | Aktif |
| GetiriPuanNetList | NetReturnPointsList | double | Aktif |
| GetiriFiyatNetList | NetReturnAmountList | double | Aktif |
| GetiriPuanYuzdeNetList | NetReturnPointsPercentList | double | Net puan getirisinin başlangıç değerine oranı (%) |
| GetiriFiyatYuzdeNetList | NetReturnAmountPercentList | double | Aktif |
