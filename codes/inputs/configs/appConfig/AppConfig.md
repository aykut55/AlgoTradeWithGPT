# AppConfig.json ayarları

[AppConfig.json](AppConfig.json) uygulamanın başlangıç ayarlarını ve diğer dosyalardan hangi profillerin kullanılacağını belirler. Tüm alanlar `AppSettings` altındadır.

`SingleTraderProgressEveryPercent` menü [2] ve [5] için yüzde adımıdır. 1–100 arası tam sayı kullanılır. Varsayılan 5 ile %5, %10, …, %100 yazılır. Son bar her zaman bildirilir.

## Koşum scriptleri

Menü 8 doğrudan dosya veya klasör yolu kabul eder. Boş Enter ile `inputs/scripts/runs` listesinden seçim yapılır. Otomatik çalışmada `ScriptConfig.File` kullanılır. Varsayılan dosya `01_RunSingleTraderWithProgressAsync.csx`. `Args` bir JSON nesnesidir. Otomatik script için `RunMode` değerini `Automatic`, `ScriptConfig.RunOnAutomatic` değerini true, `OptimizationConfig.Args.RunOnAutomatic` değerini false yap. `ArchiveFile` boşsa grafik ve ReportViewer üzerindeki CSX seçeneği kapalıdır. [Örnekler ve sonuç dosyası](../../../../docs/design/RunScripts.md)

## Hangi ayar nerede?

| Değiştirmek istediğim ayar | Rehber |
|---|---|
| Strateji ve gösterge parametreleri | [StrategyConfig](StrategyConfig.md) |
| Sermaye, sinyal izinleri, filtreler, kâr al ve zarar kes | [TradeParamsConfig](TradeParamsConfig.md) |
| Piyasa, miktar, çarpan ve komisyon | [MarketConfig](MarketConfig.md) |
| Periyotların çalıştırılması, görünüm ve paneller | [ChartConfig](ChartConfig.md) |
| Raporlar ve STB arşivleri | [ReportConfig](ReportConfig.md) |

`File` dosyayı, `Id` seçimi belirtir. `Args` ile desteklenen profil değerlerini bu koşum için değiştirebilirsin. Profildeki ayarları kullanmak için `Args` alanını `{}` bırak.

## ReadData.ReadMode

| Değer | Okunan bölüm | İlk açılacak veri |
|---|---|---|
| `SingleData` | ReadSingleData.SingleData | `StockDataFile` yolundaki CSV |
| `SingleSymbolSinglePeriod` | ReadSingleData.SingleSymbolSinglePeriod | `Symbol` ve `Period` |
| `SingleSymbolMultiPeriod` | ReadMultipleData.SingleSymbolMultiPeriod | Tek sembolün `DefaultPeriod` periyodu |
| `MultiSymbolSinglePeriod` | ReadMultipleData.MultiSymbolSinglePeriod | `DefaultSymbol` ve `Period` |
| `MultiSymbolMultiPeriod` | ReadMultipleData.MultiSymbolMultiPeriod | `DefaultSymbol` ve `DefaultPeriod` |

`StockDataFile1` gibi numaralı yollar alternatif örneklerdir. Kullanmak istediğin yolu `StockDataFile` alanına yaz. Tek periyotta `Period` bir metindir. Çoklu periyotta `Periods` listedir. Örneğin `"05"` değerindeki baştaki sıfırı koru.

## Çoklu periyotlarda koşum seçimi

`AppSettings → ReadData → ReadMultipleData` içinde hem `SingleSymbolMultiPeriod` hem de `MultiSymbolMultiPeriod` kendi `UseDefaultPeriod` ayarını kullanır. Çoklu sembolde koşum `DefaultSymbol` ile sınırlıdır. [2], [4], [4a] ve [4b] veri yoksa okur, varsa etkin seriyi kullanır. [5], [7], [7a] ve [7b] önce veriyi yeniden okur.

| UseDefaultPeriod | Konsolda çalıştırılan periyotlar |
|---|---|
| `true` | Yalnızca `DefaultPeriod`. Alan yoksa bu seçenek kullanılır. |
| `false` | Önce `DefaultPeriod`, ardından `Periods` listesindeki diğer periyotlar. Her periyot için etkin raporlar üretilir. |

Örneğin `MultiSymbolMultiPeriod` için `DefaultSymbol` değeri `VIP-X030-T` ve `DefaultPeriod` değeri `"05"` ise ilk sonuç VIP-X030-T 5 dakikadır. `UseDefaultPeriod=false` aynı sembolün diğer periyotlarını da çalıştırır. İki seçenekte de grafikten diğer periyotlara geçebilmek için listedeki veriler okunur. Grafik açıldıktan sonraki davranış [ChartConfig](ChartConfig.md) içindeki `StrategyExecution.Mode` ile belirlenir.

## ReadData.DefaultFilter.FilterMode

- `All` tüm barları okur.
- `FirstN` ve `LastN` baştan veya sondan `N1` bar seçer.
- `FirstPercent` baştan, `LastPercent` sondan `P1` yüzdesini seçer. İlk %25 için FirstPercent ve P1=25, son %30 için LastPercent ve P1=30 kullanılır. P2 bu iki modda okunmaz. P1 sıfırdan büyük ve en fazla 100 olmalıdır.
- `PercentRange` için 0 ≤ P1 < P2 ≤ 100 olmalıdır. Örneğin P1=25 ve P2=70, ilk %25 ile son %30 arasında kalan kısmı seçer. Yüzdeler ondalıklı olabilir.
- Her dosyanın geçerli bar sayısı esas alınır. Sınır indeksleri aşağı yuvarlanır. Başlangıç dahildir, bitiş sonraki dilime aittir. 101 barda ilk %25, %25–70 arası ve son %30 sırasıyla 25, 45 ve 31 bar içerir. Çok dar bir aralık boş olabilir.
- `IndexRange` için `N1` ve `N2` kullanılır.
- Tarih seçenekleri `AfterDateTime`, `BeforeDateTime` ve `DateTimeRange` değerleridir. Tarih biçimi `yyyy.MM.dd HH:mm:ss` şeklindedir.

## Başlangıç

`RunMode` için `Interactive` menüyü açar, `Automatic` kullanıcı seçimi beklemeden otomatik akışı başlatır. `MenuTimeoutSeconds` menünün bekleme süresini, `SingleTraderCount` trader sayısını belirler. Grafik açılışını ayrıca `ChartConfig.Enabled` ile yönetebilirsin.
