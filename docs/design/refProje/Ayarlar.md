# Ayarlar hangi yoldan motora ulaşıyor?

[Ana harita](README.md) · [Tüm ayar özellikleri](Konfigurasyon.md) · [Gerçek dosyalar, profiller ve betikler](Girdiler.md)

## Başlangıç ve çalışma dizini

`AppSettings.cs` çalıştırılabilir dosyanın `AppContext.BaseDirectory` konumundan dört üst dizine çıkarak taban dizinini kurar. `ConfigsDir`, veri ve Python yolları bu yerleşime bağlıdır. Derleme çıktısı başka yere taşındığında ilk kontrol edilecek değer çözümlenen tam yoldur. `AppSettingsConfig` ise JSON içinde okunan bir ayar modelidir.

[AppConfigLoader.Load](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L22) dosya yoksa veya ayrıştırma hata verirse konsola bilgi yazar ve `CreateDefault()` döndürür. JSON null sonucu da varsayılana düşer. Yorum ve sondaki virgül kabul edilir. `CreateSampleIfNotExists` yalnızca eksik dosyayı oluşturur. Mevcut bozuk dosyanın içeriği düzeltilmez. Uygulamanın başlaması seçilen JSON'un başarıyla okunduğunu tek başına kanıtlamaz.

İncelenen `inputs/configs/AppConfig/AppConfig.json` içindeki başlangıç değerleri `AutoRunMode = None`, `PlotBackend = 1`, `LightweightChartsEnabled = true`, `PythonPlotterEnabled = 0` ve `BundleReportsEnabled = true` idi. Veri yolu `C:\data\csvFiles\VIP\05\VIP-X030-T.csv` idi. Bunlar incelenen dosyaya aittir. Çalışma sırasında değiştirilebilir.

## Kök model

[AppConfig](Konfigurasyon.md#cs6-7) 20 kök özellik içerir. `AppSettings` ile `ReadData` kardeştir. Bu düzen AlgoTradeWithGPT'nin tek köklü JSON düzeninden farklıdır.

| Bölüm | Neyi seçer? | Aktarım noktası |
|---|---|---|
| AppSettings | Veri dosyası, otomatik koşum ve grafik tercihleri | `ApplyAppSettings`, satır 25. Geri dönen değer veri yoludur. |
| ReadData | Filtre modu, adet, indeks veya tarih | Console `readStockData` |
| SwingAnnotation | ZigZag profilleri ve dışa aktarma | Swing işaretleme akışı |
| SingleTrader | Strateji, sorgu, işlem parametreleri, sinyal seçenekleri, getiri eğrisi filtresi, kayıt ve çizim | `ApplySingleTrader`, 32 |
| MultipleTrader | Çocuk trader tanımları, uzlaşma ve ana trader | `ApplyMultipleTrader`, 139 |
| ConfirmingSingleTrader | Sinyal üreten trader, teyit ve ana trader | Uygulayıcı, 434 |
| ConfirmingMultipleTrader | Çocuklar, uzlaşma, teyit ve ana trader | Uygulayıcı, 623 |
| SingleTraderOptimizer | Parametre aralığı, işlem ayarı, çıktı ve sıralama | Uygulayıcı, 873 |
| Altı strateji ve altı sorgu tarama bölümü | Sembol, periyot ve strateji veya sorgu kombinasyonları | `Build…ScanOptions`, 1019–1347 ve Console içinde doğrudan oluşturulan MultiStrategy seçenekleri. [Tam eşleme](Senaryolar.md) |

[AppConfigApplier](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigApplier.cs#L32) birden fazla işi ayırır. JSON modelinden isim ve sürüm seçer. `configsDir` ile ilgili dosya adını birleştirir. `ConfigureStrategyFromConfig`, `ConfigureQueryFromConfig` ve `ConfigureEquityCurveFilterFromConfig` gibi çağrılar ile profilleri yükler. `BuildInitialTradeParams` (1379) işlem parametrelerini motor biçimine dönüştürür. Aynı adla görünen model ve çalışma nesnelerinde ad alanını kontrol et.

## TXT profilleri ve sürüm seçimi

| Dosya | İlk alandaki farklı değer sayısı | Yorum dışı profil satırı | Alanların anlamı |
|---|---:|---:|---|
| StrategyConfig.txt | 26 | 178 | Strateji adı, sürüm, açıklama ve tipli parametreler |
| QueryConfig.txt | 1 | 2 | Sorgu adı ve sürümüne göre değerler |
| OptimizationConfig.txt | 24 | 171 | Değişen aralıklar ve sabit alanlar |
| EquityCurveFilterConfig.txt | 7 | 7 | İlk alan sürümdür. Bu sayı farklı strateji sayısı değildir. |

Örneğin aşağıdaki iki satırın ilki iki sabit dönem seçer. İkincisi birden fazla dönemi ve yüzdeyi denerken fiyat kaynağını Close tutar.

```text
SimpleMAStrategy|v1|Default|fastPeriod:int:10|slowPeriod:int:20
SimpleMostStrategy|v1|Default|mostMaMethod:0:2:1|period:10:50:10|percent:1.0:3.0:1.0|fixed:priceSource:string:Close
```

Örnekler alan dizilimini göstermek için kısaltılabilir. Tam satırı [profil dizinindeki](Girdiler.md) isim ve sürümden bul. TXT dosyasındaki satır sayısı, registry'de oluşturulabilen sınıf sayısı ve optimizer'ın geçerli bulduğu kombinasyon sayısı ayrı ölçülerdir.

## Önceliği takip etme örneği

1. `AppConfigLoader.Load` sonucunda `appConfig.SingleTrader` modelini kontrol et.
2. Seçilen `Strategy.ConfigFile`, `Name` ve `Version` ile hangi TXT satırına gidildiğini bul.
3. `ApplySingleTrader` sonrasında `algoTrader` üzerindeki ayarları oku.
4. [Program.cs, 911–914](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L911) içinde `algoTrader.SingleTraderRunMode` değerine kullanıcı seçimi atanır. Bu örnekte menü seçimi JSON değerinden sonra gelir.
5. `RunSingleTraderWithProgressAsync` içindeki strateji ve sorgu oluşturma dallarında gerçekten kullanılan modu doğrula. `QueryOnly` seçiliyse emir beklenmez.

`StartupSequence.Load/Save` son başlangıç seçimlerini saklar. Console içinde `saveStartupSequence` (403), `runLastStartupSequence` (418), `editAndReload` (470) ve `reload` ile başlayan bölüm (489) tekrar çalıştırma ve ayar yenileme için izlenecek noktalardır. Önceden kurulmuş nesnenin disk değişikliğini kendiliğinden gördüğünü varsayma.

## VİOP endeksinde kontrat ve komisyon

[AppConfig_ViopEndex.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_ViopEndex.json#L44) içinde MarketType ViopEndex, KontratSayisi 1, KomisyonCarpan 20 ve KaymaMiktari 0.5 olarak ayarlanmıştır. [InitialTradeParams.SetMarketType](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs#L236) bu profil için VarlikAdedCarpani değerini 10 olarak atar. Komisyon miktarı kontrat sayısına dayanır. [SetKontratParamsViopEndex](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs#L463) çarpanı parametre olarak da alır. ApplyFrom mevcut nesneye hazır ayarları kopyalar. Reset ve zincirleme setter çağrıları alternatif bir kurulum sağlar.

## Piyasa profilleri ve miktar birimleri

AppConfig dizinindeki 14 adet AppConfig_*.json piyasa dosyasında SingleTrader.TradeParams.MarketType dosya adına göre değişir. İlk bakiye 100000, kontrat sayısı 1, lot 0,01, hisse 1000, komisyon katsayısı 20 ve kayma 0,5 değerleri bu bölümde ortaktır. AppSettings.StockDataFile hepsinde VIP-X030-T bir dakikalık CSV dosyasını gösterir. Dosya adı tek başına veri kaynağını doğrulamaz. [Markets](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_BistHisse.json#L428) altında ayrıca piyasa bazlı ayarlar vardır.

[InitialTradeParams.SetMarketType](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/InitialTradeParams.cs#L236) içinde kullanılan başlangıç çarpanları aşağıdadır. Bunlar referans uygulamasının varsayımlarıdır.

| Profil | Miktar | Çarpan |
|---|---|---:|
| BistEndex, BistHisse, BistMetal, BistParite | HisseSayisi | 1 |
| ViopEndex | KontratSayisi | 10 |
| ViopHisse, ViopMetal | KontratSayisi | 100 |
| ViopParite | KontratSayisi | 1000 |
| FxEndex, FxHisse, FxMetal, FxParite, FxCrypto | LotSayisi | 100000 |
| Crypto | LotSayisi | 1 |

[SingleTrader](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L930) standart işlem bacağında komisyon katsayısını çarpan öncesi miktarla çarpar. Bir profilin komisyon katsayısı başka piyasaya otomatik taşınmamalıdır. Örneğin BistHisse için 1000 × 20 tek bacakta 20000 üretir. Bu bir hesap örneğidir. Profil değerleri güncel piyasa tarifesi olarak doğrulanmadı.
