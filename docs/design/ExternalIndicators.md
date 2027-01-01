# Harici gösterge testleri

[Sağlayıcı karşılaştırması](IndicatorComparison.md) · [Yerleşik girişler ve çıktılar](IndicatorParameters.md)

Betikler `codes/inputs/scripts/indicators/external` altındadır. [20] tümünü çalıştırır. [8] Script Manager içinde [2] External Indicators ile aynı liste açılır. E kısayolu da korunur.

| Ana menü | [8] → [2] | Betik | NuGet paketi |
|---|---|---|---|
| [20] | 1 | 00_All.csx | Dördü birlikte |
| [20a] | 2 | 01_QuanTAlib.csx | QuanTAlib 1.0.0 |
| [20b] | 3 | 02_OoplesFinance.csx | OoplesFinance.StockIndicators 1.1.0 |
| [20c] | 4 | 03_StockIndicators.csx | FacioQuo.Stock.Indicators 3.2.0 |
| [20d] | 5 | 04_TaLibStandard.csx | Atypical.TechnicalAnalysis.Functions 3.6.2 |

## Kaynak revizyonları

1 Ocak 2027 tarihinde inceleme için alınan kaynak kopyaları ile yerel NuGet arşivlerindeki nuspec kayıtları aşağıda ayrı gösterilmiştir. Çalıştırılan kodu paket sütunu tanımlar. [Çevrimdışı kurulum](OfflineNuGet.md) için Git kopyaları gerekmez.

| Kaynak | İncelenen Git revizyonu | NuGet paketinin bildirdiği kaynak revizyonu |
|---|---|---|
| [QuanTAlib](https://mihakralj.github.io/QuanTAlib/#/) · [GitHub](https://github.com/mihakralj/QuanTAlib) | main · c6ffb9f48731211c8240b58ce462bae430923843 | 1.0.0 · a2af99711d22a2833af2eb18054f0049a3fb0224 |
| [OoplesFinance](https://github.com/Ooples-Finance-LLC/OoplesFinance.StockIndicators) | master · 65f59805a41aff3acfa04bc739d42e1e3c34d8e0 | 1.1.0 · a99b1b99cd6427afbdea2e99b212e40378409224 |
| [Stock Indicators .NET](https://github.com/facioquo/stock-indicators-dotnet) | main · 6abe1f9f482b1350429b2aa00ccc71314517ef75 | 3.2.0 · 6abe1f9f482b1350429b2aa00ccc71314517ef75 |
| [TaLibStandard](https://github.com/phmatray/TaLibStandard) | dev · 9f0be19cd872998bb2283031da49b7a71031079f | Functions ve Common 3.6.2 · 9f0be19cd872998bb2283031da49b7a71031079f |

OoplesFinance 1.1.0 paketinde kaynak adresi https://github.com/ooples/OoplesFinance.StockIndicators olarak kayıtlıdır. [Stock Indicators for Python](https://python.stockindicators.dev/) yalnızca dokümantasyon referansıdır. Python paketi kurulmadı ve Python deposu klonlanmadı.

## Nasıl çalışır?

Console projesi paketleri NuGet ile alır. Betik derleyicisine ek derleme referansları yalnızca external dizinindeki giriş betiklerinde verilir. AlgoTrade.Core paketlere bağımlı değildir. IndicatorManager ve strateji çağrıları korunur. Yerel inceleme için codes/external/Indicators altında tutulan Git kopyaları derlemede kullanılmaz. Kaynak depoların güncel API kapsamı paket sürümünden farklı olabilir. Örneğin QuanTAlib 1.0.0 paketinde Rsi sınıfı bulunmuyor.

Shared altındaki örnekler QuanTAlib için bar bazlı, diğer paketler için toplu hesaplama yapar. OoplesFinance için iki ayrı StockData oluşturulur. TA-Lib dizileri başlangıç indeksine göre hizalanır.

Shared/Checks.csx piyasa verisi gerektirmeyen sabit 256 bar üretir. Son 64 barda SMA(20) doğrudan pencere ortalamasıyla, EMA(20) ilk 20 barın ortalamasından başlatılan üstel ortalamayla karşılaştırılır. Başlangıç farklarının azalması için serinin son bölümü seçilmiştir. Mutlak hata 0,000001 üzerinde olduğunda, değer sonlu olmadığında veya uzunluk uyuşmadığında test başarısız olur. Son EMA 167.15961132 ve SMA 167.12500000 beklenir.

Konsolda PASS veya FAIL ve süre gösterilir. Süreye veri dönüşümü ve ilk çalıştırma maliyetleri girebilir. Bu ölçüm performans sıralaması için kullanılmamalıdır. Toplu koşumda çalışma zamanı hataları biriktirilir. Bir hata bile varsa betik başarısız sayılır. Standart betik sonucu outputs/scripts/LastRun.json dosyasına yazılır ve sonraki betik bu dosyayı günceller.
