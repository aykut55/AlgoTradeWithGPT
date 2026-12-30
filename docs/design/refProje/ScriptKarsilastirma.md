## refProje — Numaralı scriptlerin karşılaştırılması

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| 01 | [RunSingleTrader](../../../../AlgoTrade/inputs/scripts/01_RunSingleTraderWithProgressAsync.csx) | Tek strateji çalıştırma | ✅ Var |
| 02 | [RunMultipleTrader](../../../../AlgoTrade/inputs/scripts/02_RunMultipleTraderWithProgressAsync.csx) | Çoklu strateji ve bileşke sinyal | ✅ Var |
| 03 | [RunSingleTraderOpt](../../../../AlgoTrade/inputs/scripts/03_RunSingleTraderOptWithProgressAsync.csx) | Strateji optimizasyonu | ✅ Var |
| 04 | [GenerateDearPyGuiDataPlotterBundle](../../../../AlgoTrade/inputs/scripts/04_GenerateDearPyGuiDataPlotterBundle.csx) | Grafik veri paketi oluşturma | 🟡 Kısmen |
| 05 | [RunDearPyGuiDataPlotterTest](../../../../AlgoTrade/inputs/scripts/05_RunDearPyGuiDataPlotterTest.csx) | DearPyGui grafik uygulaması | ❌ Yok |
| 06 | [RunConfirmingSingleTrader](../../../../AlgoTrade/inputs/scripts/06_RunConfirmingSingleTraderWithProgressAsync.csx) | Teyitli SingleTrader | ✅ Var |
| 07 | [RunConfirmingMultipleTrader](../../../../AlgoTrade/inputs/scripts/07_RunConfirmingMultipleTraderWithProgressAsync.csx) | Teyitli MultipleTrader | ✅ Var |
| 08 | [RunSymbolScan](../../../../AlgoTrade/inputs/scripts/08_RunSymbolScan.csx) | Tek strateji, çok sembol | ❌ Yok |
| 09 | [RunTimeframeScan](../../../../AlgoTrade/inputs/scripts/09_RunTimeframeScan.csx) | Tek strateji, çok periyot | ❌ Yok |
| 10 | [RunMultiStrategyTimeframeScan](../../../../AlgoTrade/inputs/scripts/10_RunMultiStrategyTimeframeScan.csx) | Çok strateji, çok periyot | ❌ Yok |
| 11 | [RunSymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/11_RunSymbolTimeframeScan.csx) | Tek strateji, çok sembol ve periyot | ❌ Yok |
| 12 | [RunMultiStrategySymbolScan](../../../../AlgoTrade/inputs/scripts/12_RunMultiStrategySymbolScan.csx) | Çok strateji, çok sembol | ❌ Yok |
| 13 | [RunMultiStrategySymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/13_RunMultiStrategySymbolTimeframeScan.csx) | Çok strateji, çok sembol ve periyot | ❌ Yok |
| 14 | [RunQuerySymbolScan](../../../../AlgoTrade/inputs/scripts/14_RunQuerySymbolScan.csx) | Tek sorgu, çok sembol | ❌ Yok |
| 15 | [RunQueryTimeframeScan](../../../../AlgoTrade/inputs/scripts/15_RunQueryTimeframeScan.csx) | Tek sorgu, çok periyot | ❌ Yok |
| 16 | [RunMultiQueryTimeframeScan](../../../../AlgoTrade/inputs/scripts/16_RunMultiQueryTimeframeScan.csx) | Çok sorgu, çok periyot | ❌ Yok |
| 17 | [RunQuerySymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/17_RunQuerySymbolTimeframeScan.csx) | Tek sorgu, çok sembol ve periyot | ❌ Yok |
| 18 | [RunMultiQuerySymbolScan](../../../../AlgoTrade/inputs/scripts/18_RunMultiQuerySymbolScan.csx) | Çok sorgu, çok sembol | ❌ Yok |
| 19 | [RunMultiQuerySymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/19_RunMultiQuerySymbolTimeframeScan.csx) | Çok sorgu, çok sembol ve periyot | ❌ Yok |

### İşlev grupları

| Grup | Scriptler | Durum |
|---|---|---|
| Trader | 01–03 | ✅ Ana işlevler mevcut |
| DearPyGui | 04–05 | 🟡 Kısmen |
| Entry Confirmation | 06–07 | ✅ Var |
| Strategy Scanner | 08–13 | ❌ Yok |
| Query Scanner | 14–19 | ❌ Yok |

**19 numaralı scriptin 5’inin ana işlevi var, 1’i kısmen karşılanıyor, 13’ünün hazır karşılığı yok.** Bu sayılar yalnız numaralı grubu kapsar. Örneğin 01 ve 02’de işlem akışı mevcut, sorgu modları eksik. [Menü karşılıkları ve kapsam farkları](NumaraliScriptler.md) ayrı belgede yer alıyor.

### Bizim projede ayrıca bulunanlar

- [04 · ZigZag Analysis](../../../codes/inputs/scripts/runs/04_ZigZagAnalysis.csx)
- [Confirmed SingleTrader Optimization](../Optimization.md) · [10d]–[10f]
- [Confirmed Optimization Viewer](../OptimizationViewer.md) · [10g]
- [Confirmed MultipleTrader Optimization](../Optimization.md#confirmed-multipletrader-optimization) ve [Viewer](../OptimizationViewer.md#confirmedmultipleoptimizationviewer) · [13d]–[13g]

Bizde [05 · Confirmed SingleTrader](../../../codes/inputs/scripts/runs/05_RunConfirmedSingleTrader.csx) referanstaki 06’ya karşılık gelir. [06 · Confirmed MultipleTrader](../../../codes/inputs/scripts/runs/06_RunConfirmedMultipleTrader.csx) referanstaki 07’ye karşılık gelir. İki projede 04 ve 05 numaraları farklı işler için kullanılıyor.

### Öneriler

- **04–05** için DearPyGui çalışmasını şimdilik erteleyelim.
- **08–13** için ortak bir Strategy Scanner altyapısı planlayalım.
- **14–19** için ortak bir Query Scanner altyapısı planlayalım.

Bu öneriler henüz uygulanmadı. Sembol ve periyot taraması, strateji parametrelerini değiştiren optimizasyondan ayrı bir işlevdir.

## refProje — Numarasız scriptlerin karşılaştırılması

Kök dizinde numarayla başlamayan 20 CSX dosyası var. Alt dizin `csharpBridge` içinde 7 CSX ve 1 Python scripti daha bulunuyor. **28 numarasız dosyanın** bir bölümü yardımcı ayar, örnek veya iş akışı adımıdır. Tek başına menüden çalıştırılabilen 28 ayrı uygulama olarak değerlendirilmemelidir.

✅ Var ana işlevin bizde bulunduğunu, 🟡 Kısmen işin bir bölümünün başka bir akışla yapılabildiğini, ❌ Yok hazır karşılığın bulunmadığını gösterir. Dosya adları referans kaynaklarına bağlantıdır.

### Ayar scriptleri

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [Config_01_SingleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_01_SingleTrader.csx) | 01 ve 04 için strateji, sorgu, özsermaye filtresi ve işlem ayarları. | 🟡 Kısmen · Strateji ve işlem profilleri JSON’da. Sorgu modu yok. |
| — | [Config_02_MultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_02_MultipleTrader.csx) | 02 için çocuk stratejileri, sorguları ve filtreleri tanımlar. | 🟡 Kısmen · MultipleTraderConfig ile çocuk hesaplar ve bileşke tanımlanır. |
| — | [Config_03_SingleTraderOpt.csx](../../../../AlgoTrade/inputs/scripts/Config_03_SingleTraderOpt.csx) | 03 için sabit değerleri, tarama aralıklarını ve strateji üretimini ayarlar. | ✅ Var · OptimizationConfig ve strateji profilleri. |
| — | [Config_06_ConfirmingSingleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_06_ConfirmingSingleTrader.csx) | 06 için strateji, işlem ve sanal giriş teyidi ayarlarını tanımlar. | ✅ Var · ConfirmedTraderConfig ile strateji ve işlem profilleri. |
| — | [Config_07_ConfirmingMultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_07_ConfirmingMultipleTrader.csx) | 07 için çocuk hesapları, bileşkeyi ve bileşke sonrası teyidi ayarlar. | ✅ Var · MultipleTraderConfig ve ConfirmedTraderConfig birlikte kullanılır. |

### Koşum örnekleri ve testler

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [mainScript.csx](../../../../AlgoTrade/inputs/scripts/mainScript.csx) | Tekli koşum, alt menü, tam veya etkileşimli script çalıştırma ve iptal örneği. | 🟡 Kısmen · Tekli koşum ve [8] mevcut. Aynı iç içe menü yok. |
| — | [mainScriptSimplified.csx](../../../../AlgoTrade/inputs/scripts/mainScriptSimplified.csx) | Veriyi okur, tekli koşumu başlatır ve kaynakları serbest bırakır. | ✅ Var · 01. |
| — | [mainScriptMultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/mainScriptMultipleTrader.csx) | Veri, strateji grubu, sorgular ve filtrelerle çoklu koşum örneği. | 🟡 Kısmen · 02 mevcut. Çocuk sorguları yok. |
| — | [mainScriptMultipleTraderSimplified.csx](../../../../AlgoTrade/inputs/scripts/mainScriptMultipleTraderSimplified.csx) | Çoklu strateji grubunun kısa veri okuma ve koşum örneği. | ✅ Var · 02 ana koşum akışı. |
| — | [runSingleTraderWithStrategy.csx](../../../../AlgoTrade/inputs/scripts/runSingleTraderWithStrategy.csx) | Script içinde seçilen stratejiyi bir kez çalıştırıp özet döndürür. | ✅ Var · 01 ve StrategyConfig. |
| — | [runMultiTraderWithStrategies.csx](../../../../AlgoTrade/inputs/scripts/runMultiTraderWithStrategies.csx) | Sabit çocuk ayarlarıyla çoklu koşum yapıp hesap özetlerini döndürür. | 🟡 Kısmen · 02 ile grup raporu var, sorgu tarafı eksik. |
| — | [CustomConsensusExample.csx](../../../../AlgoTrade/inputs/scripts/CustomConsensusExample.csx) | İlk çocuğun yönünü kullanan bileşke örneği. Ağırlıklı ve uzlaşmalı kurallar da tanımlı. | 🟡 Kısmen · Özel CSX bileşke desteği var. Hazır Net ve Majority kuralları farklı. |
| — | [paramSweep.csx](../../../../AlgoTrade/inputs/scripts/paramSweep.csx) | Veriyi bir kez okur. Seçilen stratejinin iki parametresini tarar ve sonuçları listeler. | ✅ Var · 03 ile iki parametre taranabilir. |
| — | [test_hello.csx](../../../../AlgoTrade/inputs/scripts/test_hello.csx) | Script ortamını, yüklü bar sayısını, ilk ve son barı loglar. | ❌ Yok · Aynı hazır tanılama scripti yok. |
| — | [console_scripts.csx](../../../../AlgoTrade/inputs/scripts/console_scripts.csx) | Veri kontrolü ve tekli koşum örnekleri içerir. Bütün satırlar yorumdur. | ⚪ Örnek metin · Çalışan kod yok. |

### Çevrimdışı grafik ve tekrar oynatma

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [GenerateReplaySampleBundles.csx](../../../../AlgoTrade/inputs/scripts/GenerateReplaySampleBundles.csx) | Birden fazla stratejiyi çalıştırır, strateji başına örnek grafik paketi üretir. | 🟡 Kısmen · Tekli raporda paket üretilebiliyor. Toplu örnek hazırlama yok. |
| — | [MergeOfflineReplayPlaylist.csx](../../../../AlgoTrade/inputs/scripts/MergeOfflineReplayPlaylist.csx) | Oynatma listesindeki kaynakları tek pakette birleştirip input.json yazar. | ❌ Yok |
| — | [EditOfflineReplay.csx](../../../../AlgoTrade/inputs/scripts/EditOfflineReplay.csx) | Birleşik paketin panel, sinyal ve K/Z yerleşimini yeniden düzenleyip ayrı paket yazar. | ❌ Yok |
| — | [RunOfflineReplay.csx](../../../../AlgoTrade/inputs/scripts/RunOfflineReplay.csx) | Oynatma listesini veya hazırlanmış paketi Python grafik uygulamasında açar. | ❌ Yok · Yerel arşiv görüntüleyicisi bu oynatma listesini kullanmıyor. |
| — | [TestOldPlotterFromBundle.csx](../../../../AlgoTrade/inputs/scripts/TestOldPlotterFromBundle.csx) | Eski Python çizicisini NPZ ve görünüm dosyasından başlatır. | ❌ Yok |

### csharpBridge alt klasörü

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [run.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/run.csx) | Yedi adımı sıralar ve her birini açıp kapatır. | ❌ Yok · Aynı köprü ve adım yöneticisi bulunmuyor. |
| — | [readData.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/readData.csx) | AppConfig, SingleTraderConfig veya elle seçilen kaynaktan barları ve üst veriyi okur. | 🟡 Kısmen · Veri okuma var, köprüye özgü üçlü seçim yok. |
| — | [signal.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/signal.csx) | Bollinger kırılımı ve HY/LY ile sinyal üretir. MACD histogramını da çıktı serisine ekler. | 🟡 Kısmen · Gösterge ve strateji altyapısı var, bu köprü adımı yok. |
| — | [filter.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/filter.csx) | Ham sinyallere seçilebilir çıkış, ısınma, zaman, tarih ve özsermaye filtreleri uygular. | 🟡 Kısmen · Bazı filtreler işlem motorunda var. Aynı toplu sinyal dönüşümü yok. |
| — | [calculate.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/calculate.csx) | Hazır sinyal kodlarını ReplaySignalStrategy ile SingleTrader üzerinde çalıştırır. | ❌ Yok · Hazır sinyal dizisini kullanan bu akış yok. |
| — | [plot.py](../../../../AlgoTrade/inputs/scripts/csharpBridge/plot.py) | Python panel yöneticisiyle OHLC, sinyal, K/Z, getiri ve gösterge panellerini çizer. | 🟡 Kısmen · Benzer paneller LightweightCharts ile çiziliyor. Python köprüsü yok. |
| — | [writeToDisk.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/writeToDisk.csx) | Hesaplanan SingleTrader çıktılarını diske yazar. | ✅ Var · SingleTrader rapor ve log çıktıları. |
| — | [createBundle.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/createBundle.csx) | NPZ veri paketi, görünüm dosyası ve rapor indeksi üretir. | 🟡 Kısmen · Üç çıktı türü destekleniyor. Python tarafıyla uyumluluk doğrulanmadı. |

### Kapsam ve kaynaklar

- 29.12.2026 tarihinde refProje `d5ef151` ve AlgoTradeWithGPT `4cf27a6` çalışma dizinleri karşılaştırıldı. Kaynak kod tarandı, referans scriptleri çalıştırılmadı.
- Kök dizin ve alt klasörler toplam **48 dosya** içeriyor. 46 CSX ve 1 Python dosyası tablolarda yer alıyor. Kalan [readme.txt](../../../../AlgoTrade/inputs/scripts/readme.txt) kullanım belgesidir.
- [Koşum scriptleri](../RunScripts.md) · [Bileşke kuralları](../MultipleTrader.md) · [Referans dosya ve çağrı listesi](Girdiler.md#inputsscripts) · [Python akışı](Python.md)
