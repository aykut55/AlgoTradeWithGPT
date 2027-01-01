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
| 08 | [RunSymbolScan](../../../../AlgoTrade/inputs/scripts/08_RunSymbolScan.csx) | Tek strateji, çok sembol | ✅ [14] · 09 |
| 09 | [RunTimeframeScan](../../../../AlgoTrade/inputs/scripts/09_RunTimeframeScan.csx) | Tek strateji, çok periyot | ✅ [14] · 09 |
| 10 | [RunMultiStrategyTimeframeScan](../../../../AlgoTrade/inputs/scripts/10_RunMultiStrategyTimeframeScan.csx) | Çok strateji, çok periyot | ✅ [14] · 09 |
| 11 | [RunSymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/11_RunSymbolTimeframeScan.csx) | Tek strateji, çok sembol ve periyot | ✅ [14] · 09 |
| 12 | [RunMultiStrategySymbolScan](../../../../AlgoTrade/inputs/scripts/12_RunMultiStrategySymbolScan.csx) | Çok strateji, çok sembol | ✅ [14] · 09 |
| 13 | [RunMultiStrategySymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/13_RunMultiStrategySymbolTimeframeScan.csx) | Çok strateji, çok sembol ve periyot | ✅ [14] · 09 |
| 14 | [RunQuerySymbolScan](../../../../AlgoTrade/inputs/scripts/14_RunQuerySymbolScan.csx) | Tek sorgu, çok sembol | ✅ [17] · 10 |
| 15 | [RunQueryTimeframeScan](../../../../AlgoTrade/inputs/scripts/15_RunQueryTimeframeScan.csx) | Tek sorgu, çok periyot | ✅ [17] · 10 |
| 16 | [RunMultiQueryTimeframeScan](../../../../AlgoTrade/inputs/scripts/16_RunMultiQueryTimeframeScan.csx) | Çok sorgu, çok periyot | ✅ [17] · 10 |
| 17 | [RunQuerySymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/17_RunQuerySymbolTimeframeScan.csx) | Tek sorgu, çok sembol ve periyot | ✅ [17] · 10 |
| 18 | [RunMultiQuerySymbolScan](../../../../AlgoTrade/inputs/scripts/18_RunMultiQuerySymbolScan.csx) | Çok sorgu, çok sembol | ✅ [17] · 10 |
| 19 | [RunMultiQuerySymbolTimeframeScan](../../../../AlgoTrade/inputs/scripts/19_RunMultiQuerySymbolTimeframeScan.csx) | Çok sorgu, çok sembol ve periyot | ✅ [17] · 10 |

### İşlev grupları

| Grup | Scriptler | Durum |
|---|---|---|
| Trader | 01–03 | ✅ Ana işlevler mevcut |
| DearPyGui | 04–05 | 🟡 Kısmen |
| Entry Confirmation | 06–07 | ✅ Var |
| Strategy Scanner | 08–13 | ✅ [14] · 09 |
| Query Scanner | 14–19 | ✅ [17] · 10 |

**19 numaralı betiğin 17’sinin ana işlevi mevcut. 04 kısmen karşılanıyor, 05 için çalışan bir karşılık yok.** 04 için Bundle.npz ve Bundle.view.json üretilebiliyor. DearPyGui ile uyumluluk sınanmadı. 05 için [9c] bir menü yer tutucusudur. Ana işlev, aynı taramayı seçebilme veya aynı tür koşumu başlatabilme ölçütüyle değerlendirildi. [Menü karşılıkları](NumaraliScriptler.md) ayrı belgededir.

### AlgoTradeWithGPT — [8] menüsündeki betikler

| Bizde | refProje | İşlev | Doğrudan menü |
|---|---|---|---|
| [01](../../../codes/inputs/scripts/runs/01_RunSingleTraderWithProgressAsync.csx) | 01 | SingleTrader | [2] / [5] |
| [02](../../../codes/inputs/scripts/runs/02_RunMultipleTraderWithProgressAsync.csx) | 02 | MultipleTrader | [3] / [6] |
| [03](../../../codes/inputs/scripts/runs/03_RunSingleTraderOptWithProgressAsync.csx) | 03 | SingleTrader Optimization | [4] / [7] · Viewer [9h] |
| [04](../../../codes/inputs/scripts/runs/04_ZigZagAnalysis.csx) | — | ZigZag Analysis | [9] |
| [05](../../../codes/inputs/scripts/runs/05_RunConfirmedSingleTrader.csx) | 06 | Confirmed SingleTrader | [10]–[10c] |
| [06](../../../codes/inputs/scripts/runs/06_RunConfirmedMultipleTrader.csx) | 07 | Confirmed MultipleTrader | [13]–[13c] |
| [07](../../../codes/inputs/scripts/runs/07_RunConfirmedSingleTraderOptWithProgressAsync.csx) | — | Confirmed SingleTrader Optimization | [10d]–[10f] · Viewer [10g] |
| [08](../../../codes/inputs/scripts/runs/08_RunConfirmedMultipleTraderOptWithProgressAsync.csx) | — | Confirmed MultipleTrader Optimization | [13d]–[13f] · Viewer [13g] |
| [09](../../../codes/inputs/scripts/runs/09_RunStrategyScannerWithProgressAsync.csx) | 08–13 | Strategy Scanner | [14]–[14b] · Viewer [14c] |
| [10](../../../codes/inputs/scripts/runs/10_RunQueryScannerWithProgressAsync.csx) | 14–19 | Query Scanner | [17]–[17b] · Viewer [17c] |
| [11](../../../codes/inputs/scripts/runs/11_RunSingleQueryWithProgressAsync.csx) | 01 sorgu modu | Single Query | [15]–[15d] · Viewer [16g] |
| [12](../../../codes/inputs/scripts/runs/12_RunMultipleQueryWithProgressAsync.csx) | 02 sorgu modu | Multiple Query | [16]–[16d] · Viewer [16g] |
| [13](../../../codes/inputs/scripts/runs/13_RunPortfolioTrader.csx) | — | PortfolioTrader · Ortak sermaye ve çoklu sembol | [18] · Viewer [18a] / [18b] |
| [14](../../../codes/inputs/scripts/runs/14_BridgePipeline.csx) | csharpBridge/run | Yedi adımlı koşum | [8] → [1] → 14 |
| [15](../../../codes/inputs/scripts/runs/15_ScriptDiagnostic.csx) | test_hello | Ortam ve veri tanılama | [8] → [1] → 15 |
| [16](../../../codes/inputs/scripts/runs/16_GenerateReplaySamples.csx) | GenerateReplaySampleBundles | Toplu STB ve liste | [8] → [1] → 16 |
| [17](../../../codes/inputs/scripts/runs/17_EditReplayPlaylist.csx) | Merge ve Edit | Replay listesi oluşturma ve düzenleme | [8] → [1] → 17 |

**08 numarası iki projede farklı işler yapar.** Bizde 08 çoklu teyit parametrelerini tarar. refProje 08 aynı stratejiyi birden fazla sembolde çalıştırır. Bizdeki 04, 07, 08 ve 13 için refProje’nin 19 numaralı betiği arasında doğrudan karşılık bulunmuyor.

[07 ve 08](../RunScripts.md#teyitli-optimizasyon-betikleri) kendi menüleriyle aynı optimizasyon motorunu ve devam kayıtlarını kullanır. [Doğrulama sonuçları](../Optimization.md#menü-ve-betik-doğrulaması--30122026) ve [Viewer](../OptimizationViewer.md) ayrı belgelerde yer alıyor.

### Önerilen sonraki işler

[Strategy Scanner](../StrategyScanner.md) için ana işlevler kodda mevcut. Motor ve devam testleri geçti. Canlı arşiv bağlantısı ayrıca kontrol edilmeli. [Query Scanner](../Query.md) için altı referans taraması dahil sekiz eksen birleşimi örnek serilerle sınandı. DearPyGui, DearPyGuiDataPlotter, DearImGuiBundleDataPlotter ve PythonPlotter entegrasyonları ertelendi.

## refProje — Numarasız scriptlerin karşılaştırılması

28 dosyanın 14’ünde ana işlev mevcut, 12’sinde kısmi destek var, 1’inin karşılığı yok. Kalan 1 dosya örnek metindir.

Kök dizinde numarayla başlamayan 20 CSX dosyası var. Alt dizin `csharpBridge` içinde 7 CSX ve 1 Python scripti daha bulunuyor. **28 numarasız dosyanın** bir bölümü yardımcı ayar, örnek veya iş akışı adımıdır. Tek başına menüden çalıştırılabilen 28 ayrı uygulama olarak değerlendirilmemelidir.

✅ Var ana işlevin bizde bulunduğunu, 🟡 Kısmen işin bir bölümünün başka bir akışla yapılabildiğini, ❌ Yok hazır karşılığın bulunmadığını gösterir. Dosya adları referans kaynaklarına bağlantıdır.

### Ayar scriptleri

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [Config_01_SingleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_01_SingleTrader.csx) | 01 ve 04 için strateji, sorgu, özsermaye filtresi ve işlem ayarları. | 🟡 Kısmen · Strateji ve sorgu profilleri JSON’da. CSX 11 karma koşumu destekler. Aynı özsermaye filtresi yok. |
| — | [Config_02_MultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_02_MultipleTrader.csx) | 02 için çocuk stratejileri, sorguları ve filtreleri tanımlar. | 🟡 Kısmen · MultipleTraderConfig ve CSX 12 ile çocuk hesap ve sorgu eşlenir. Ortak özsermaye filtresi farklıdır. |
| — | [Config_03_SingleTraderOpt.csx](../../../../AlgoTrade/inputs/scripts/Config_03_SingleTraderOpt.csx) | 03 için sabit değerleri, tarama aralıklarını ve strateji üretimini ayarlar. | ✅ Var · OptimizationConfig ve strateji profilleri. |
| — | [Config_06_ConfirmingSingleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_06_ConfirmingSingleTrader.csx) | 06 için strateji, işlem ve sanal giriş teyidi ayarlarını tanımlar. | ✅ Var · ConfirmedTraderConfig ile strateji ve işlem profilleri. |
| — | [Config_07_ConfirmingMultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_07_ConfirmingMultipleTrader.csx) | 07 için çocuk hesapları, bileşkeyi ve bileşke sonrası teyidi ayarlar. | ✅ Var · MultipleTraderConfig ve ConfirmedTraderConfig birlikte kullanılır. |

### Koşum örnekleri ve testler

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [mainScript.csx](../../../../AlgoTrade/inputs/scripts/mainScript.csx) | Tekli koşum, alt menü, tam veya etkileşimli script çalıştırma ve iptal örneği. | 🟡 Kısmen · Tekli koşum ve [8] mevcut. Aynı iç içe menü yok. |
| — | [mainScriptSimplified.csx](../../../../AlgoTrade/inputs/scripts/mainScriptSimplified.csx) | Veriyi okur, tekli koşumu başlatır ve kaynakları serbest bırakır. | ✅ Var · 01. |
| — | [mainScriptMultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/mainScriptMultipleTrader.csx) | Veri, strateji grubu, sorgular ve filtrelerle çoklu koşum örneği. | 🟡 Kısmen · 02 ve 12 ile işlem ve gözlemci sorgular mevcut. Referans filtre zinciri birebir uygulanmıyor. |
| — | [mainScriptMultipleTraderSimplified.csx](../../../../AlgoTrade/inputs/scripts/mainScriptMultipleTraderSimplified.csx) | Çoklu strateji grubunun kısa veri okuma ve koşum örneği. | ✅ Var · 02 ana koşum akışı. |
| — | [runSingleTraderWithStrategy.csx](../../../../AlgoTrade/inputs/scripts/runSingleTraderWithStrategy.csx) | Script içinde seçilen stratejiyi bir kez çalıştırıp özet döndürür. | ✅ Var · 01 ve StrategyConfig. |
| — | [runMultiTraderWithStrategies.csx](../../../../AlgoTrade/inputs/scripts/runMultiTraderWithStrategies.csx) | Sabit çocuk ayarlarıyla çoklu koşum yapıp hesap özetlerini döndürür. | ✅ Var · 02 ile [Main ve Children özetleri](../../../codes/src/AlgoTrade.Core/Scripting/WorkflowScript.cs#L16) döner. Örnekteki AddEquityCurveFilterConfig akışı yok. |
| — | [CustomConsensusExample.csx](../../../../AlgoTrade/inputs/scripts/CustomConsensusExample.csx) | İlk çocuğun yönünü kullanan bileşke örneği. Ağırlıklı ve uzlaşmalı kurallar da tanımlı. | ✅ Var · [CustomConsensus](../ScriptTools.md) etkin hesap pozisyonlarından First, All ve Weighted hedeflerini üretir. |
| — | [paramSweep.csx](../../../../AlgoTrade/inputs/scripts/paramSweep.csx) | Veriyi bir kez okur. Seçilen stratejinin iki parametresini tarar ve sonuçları listeler. | ✅ Var · 03 ile iki parametre taranabilir. |
| — | [test_hello.csx](../../../../AlgoTrade/inputs/scripts/test_hello.csx) | Script ortamını, yüklü bar sayısını, ilk ve son barı loglar. | ✅ Var · CSX 15 ortamı, bar sayısını, ilk ve son barı gösterir. |
| — | [console_scripts.csx](../../../../AlgoTrade/inputs/scripts/console_scripts.csx) | Veri kontrolü ve tekli koşum örnekleri içerir. Bütün satırlar yorumdur. | ⚪ Örnek metin · Çalışan kod yok. |

### Çevrimdışı grafik ve tekrar oynatma

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [GenerateReplaySampleBundles.csx](../../../../AlgoTrade/inputs/scripts/GenerateReplaySampleBundles.csx) | Birden fazla stratejiyi çalıştırır, strateji başına örnek grafik paketi üretir. | ✅ Var · CSX 16 her strateji için STB üretir ve [9m] listesi oluşturur. |
| — | [MergeOfflineReplayPlaylist.csx](../../../../AlgoTrade/inputs/scripts/MergeOfflineReplayPlaylist.csx) | Oynatma listesindeki kaynakları tek pakette birleştirip input.json yazar. | 🟡 Kısmen · CSX 17 mevcut listeleri yeni bir JSON içinde birleştirir. NPZ üretmez. |
| — | [EditOfflineReplay.csx](../../../../AlgoTrade/inputs/scripts/EditOfflineReplay.csx) | Birleşik paketin panel, sinyal ve K/Z yerleşimini yeniden düzenleyip ayrı paket yazar. | 🟡 Kısmen · CSX 17 sıra, etiket ve panel seçimini yeni listeye kaydeder. Python paket düzeni farklıdır. |
| — | [RunOfflineReplay.csx](../../../../AlgoTrade/inputs/scripts/RunOfflineReplay.csx) | Oynatma listesini veya hazırlanmış paketi Python grafik uygulamasında açar. | 🟡 Kısmen · [9m] kendi STB listesini WebChart içinde açar. Python paketini okuyamaz. |
| — | [TestOldPlotterFromBundle.csx](../../../../AlgoTrade/inputs/scripts/TestOldPlotterFromBundle.csx) | Eski Python çizicisini NPZ ve görünüm dosyasından başlatır. | ❌ Yok |

### csharpBridge alt klasörü

| No | Script | İşlevi | Bizde |
|---|---|---|---|
| — | [run.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/run.csx) | Yedi adımı sıralar ve her birini açıp kapatır. | ✅ Var · [CSX 14](../ScriptTools.md) yedi adımı bağımlılıklarıyla yönetir. |
| — | [readData.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/readData.csx) | AppConfig, SingleTraderConfig veya elle seçilen kaynaktan barları ve üst veriyi okur. | 🟡 Kısmen · CSX 14 AppConfig veya belleği kullanır. Özel kaynak seçimi farklıdır. |
| — | [signal.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/signal.csx) | Bollinger kırılımı ve HY/LY ile sinyal üretir. MACD histogramını da çıktı serisine ekler. | 🟡 Kısmen · CSX 14 hızlı ve yavaş EMA kesişimini kullanır. |
| — | [filter.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/filter.csx) | Ham sinyallere seçilebilir çıkış, ısınma, zaman, tarih ve özsermaye filtreleri uygular. | 🟡 Kısmen · CSX 14 SMA yön filtresi ve motorun mevcut işlem kurallarını uygular. |
| — | [calculate.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/calculate.csx) | Hazır sinyal kodlarını ReplaySignalStrategy ile SingleTrader üzerinde çalıştırır. | ✅ Var · [ReplaySignalStrategy](../ReplaySignalStrategy.md) CSV, bellek ve STB kararlarını alır. Python çağrıları için ayrı köprü var. |
| — | [plot.py](../../../../AlgoTrade/inputs/scripts/csharpBridge/plot.py) | Python panel yöneticisiyle OHLC, sinyal, K/Z, getiri ve gösterge panellerini çizer. | 🟡 Kısmen · Benzer paneller LightweightCharts ile çiziliyor. Python üzerinden CSX çalışır. Aynı Python panel yöneticisi yok. |
| — | [writeToDisk.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/writeToDisk.csx) | Hesaplanan SingleTrader çıktılarını diske yazar. | ✅ Var · SingleTrader rapor ve log çıktıları. |
| — | [createBundle.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/createBundle.csx) | NPZ veri paketi, görünüm dosyası ve rapor indeksi üretir. | 🟡 Kısmen · CSX 14 STB, CSV ve JSON üretir. NPZ ve Python görünüm dosyası üretilmez. |

### Kapsam ve kaynaklar

- 01.01.2027 kontrolünde refProje `d5ef151` altında dosya sayıları korundu. AlgoTradeWithGPT `3928746` sürümünde [13](../PortfolioTrader.md) ortak sermayeli portföy çalıştırır. refProje 13 ise çoklu strateji taramasıdır. Karşılığı bizde 09 olarak kaldı. [9c] hâlâ yer tutucudur. Referans betikleri çalıştırılmadı.

- 31.12.2026 tarihinde refProje `d5ef151` ve AlgoTradeWithGPT `60dd465` karşılaştırması güncellendi. Kaynak kod tarandı, referans scriptleri çalıştırılmadı.
- Kök dizin ve alt klasörler toplam **48 dosya** içeriyor. 46 CSX ve 1 Python dosyası tablolarda yer alıyor. Kalan [readme.txt](../../../../AlgoTrade/inputs/scripts/readme.txt) kullanım belgesidir.
- [Koşum scriptleri](../RunScripts.md) · [Bileşke kuralları](../MultipleTrader.md) · [Referans dosya ve çağrı listesi](Girdiler.md#inputsscripts) · [Python akışı](Python.md)
