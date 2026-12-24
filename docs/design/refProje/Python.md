# Python mantığı ve grafik veri yolları

[Ana harita](README.md) · [C# bağlantı sınıfları](Gorsellestirme.md) · [Python sınıfları](PythonSiniflari.md) · [Python dosya ve fonksiyon dizini](PythonUyeleri.md)

## Hangi süreç kimi çağırıyor?

| Başlatan | Hedef | Aradaki veri | İlk bakılacak dosya |
|---|---|---|---|
| Console | Aynı süreçte CPython | Python nesneleri ve çizim yöntemine bağlı veri | `PythonPlotter.cs` |
| Console | Ayrı DearImGuiBundle veya DearPyGui süreci | NPZ dizileri, görünüm JSON'u ve komut dosyaları | `TradeDataBundleConverter.cs` ve seçilen plotter |
| DearImGuiBundle | Aynı süreçte .NET CoreCLR | pythonnet ile .NET nesneleri, CSX girdileri ve sonuçları | `src/trading/csharpBridge.py` |
| Python betiği | Ayrı ReplayRunner süreci | Giriş JSON'u, çıkış JSON'u ve yeni grafik paketi | `scripts/replay_bridge.py` |
| Console | Tarayıcı | Yerel HTTP ile ikili sütunlar, WebSocket ile yenileme | `AlgoTrade.LightweightCharts` |

Bu yolları ayırmak için ilk soru şudur. Grafik için C#'ta bitmiş bir çalışmanın sonuçları mı gönderiliyor, yoksa Python'daki bir işlem C# motorunu yeniden mi çağırıyor?

## 1. Console seçim mantığı

[SingleTrader sonrası çizim, Program.cs 925–1000](../../../../AlgoTrade/AlgoTrade.Console/Program.cs#L925) için çizim açık olmalı ve koşum QueryOnly olmamalı.

- `PlotBackend = 0` bağımsız DearPyGui'yi, `1` DearImGuiBundle'ı, `2` tarayıcıyı önceliklendirir.
- `LightweightChartsEnabled` etkinse 0 veya 1 ile de tarayıcı açılabilir. `browserStarted` tarayıcı çağrısının başarılı olup olmadığını tutar.
- 2 seçilip tarayıcı başarıyla başladıysa Python kolu atlanır. Tarayıcı başlatılamazsa kod Python koluna geçebilir.
- Python kolunda `PythonPlotterEnabled == 1` gömülü çizimi seçer. Diğer durumda veri paketi hazırlanır. `PlotBackend is 1 or 2` koşulunda ImGui, kalan durumda DearPyGui kullanılır.

Dolayısıyla incelenen ayarlarda `PythonPlotterEnabled = 0` iken Python penceresi açılabilir. Bu alan gömülü yolu yönetir. MultipleTrader ve teyitli akışlar için Console'daki kendi çizim dallarını kontrol et.

## 2. C# sürecinde Python

[PythonPlotter.Initialize](../../../../AlgoTrade/src/AlgoTrade.Core/Python/PythonPlotter.cs#L100) birden fazla başlatmayı kontrol eder. Python DLL yolunu ayarlar, `PythonEngine.Initialize()` çağırır ve `Py.GIL()` kapsamına girer. `sys.path` içine sanal ortamın `Lib\site-packages` dizini gibi arama yolları eklenir. DLL bulunması ile Python modülünün bulunması iki ayrı aşamadır.

`PlotSingleTraderData` (275), çoklu çizim (320), paketle çizim (399) ve `Shutdown` (201) giriş noktalarıdır. `src/PythonPlotter` altında main.py ve plotter.py çağrı girişlerini, trade_data.py veri modelini, bundle_loader.py paket okumasını, panel.py ve panel_data.py panel tarafını verir. `data_plotter.py`, `data_plotter_img_bundle.py` ve `multiple_data_plotter.py` çizim uygulamalarını içerir.

## 3. Bağımsız pencereye hangi veri gidiyor?

[TradeDataBundleConverter](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs#L33) DearPyGui adlı klasörde durur. ImGui akışı da bu dönüştürücüyü kullanır. Tekli (33), çoklu (53) ve optimizasyon karşılaştırma (94) girişlerinden sonra ortak dönüşüm `ConvertCore` (111) içinde yapılır.

| NPZ anahtarı | İçerik ve boyut |
|---|---|
| open, high, low, close, volume | Her biri n barlık sayısal seri |
| size, timestamps | Bar başına tamsayı büyüklük ve tarih metni |
| signal_codes | İlk durum ve yön değişimlerinde üretilen işaretler |
| signal_steps | Bar bazlı sinyal adımları |
| meta_json | Tek JSON metni |
| indicator_names, indicator_values | Seri varsa adlar ve [seri sayısı, bar sayısı] matrisi. Aynı sıra iki alanda da korunur. |

[BuildSignalCodes](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs#L309) yön 1 olduğunda 1, −1 olduğunda −1, 0 olduğunda 2 yazar. Önceki yönle aynıysa dizi elemanı 0 kalır. Örneğin `[0, 1, 1, 0, -1]` için işaretler `[2, 1, 0, 2, -1]` olur. İşaret dizisindeki 0 yeni olay yok demektir. Replay girişine doğrudan bu sayıları vermek yanlış anlam üretir.

`NpzWriter.Save` sayısal paketi kaydeder. `BuildAndWriteView` (351) görünüm açıklamasını üretir. Aynı taban adında `.npz` ile `.view.json` birlikte döner. Biri veri, diğeri panel ve seri düzenidir. Getiri, bakiye, strateji göstergeleri ve alt trader karşılaştırmaları seçilen dönüştürme yoluna göre eklenebilir.

## 4. İlk yükleme ve açık pencereyi yenileme

```mermaid
sequenceDiagram
    participant C as Console
    participant F as Dosya sistemi
    participant G as ImGui
    C->>F: NPZ ve görünümü yaz
    alt İlk açılış
        C->>F: inputs/input.json hazırla
        C->>G: main.py başlat
    else Pencere açık
        C->>F: runtime_commands altında load_bundle
        G->>F: Komutu al ve input.json güncelle
    end
    G->>G: default.py ile panelleri kur
    G->>F: Komut varsa processed veya failed
```

1. ImGui C# sarmalayıcısı `PrepareStartupBundle` (54) ile başlangıç seçimini geçici dosyadan taşır. `StartPlotter` (84) sanal ortamın `Scripts\python.exe` dosyasıyla main.py'yi kendi çalışma dizininde başlatır. `--empty` boş başlangıç seçeneğidir.
2. Açık pencere için `LoadBundle` (154) ve `WriteCommand` (336) sıra numaralı bir JSON komutu yazar. Geçici addan son ada taşıma, okuyucunun yarım yazılmış komut görme riskini azaltır. `WaitForCommandProcessedAsync` (179) işlem onayını bekler.
3. [GuiManager](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/guiManager.py#L519) her çizim çevriminde [processPendingCommands](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/runtimeCommandManager.py#L36) çağırır. `inputs/runtime_commands` altındaki JSON'lar sırayla alınır. Komut adına göre handler seçilir. Başarılı komut processed, bilinmeyen veya hatalı komut failed dizinine taşınır.
4. `load_bundle` için `bundlePath` zorunlu, `viewPath` isteğe bağlıdır. [Handler](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/runtimeCommandManager.py#L100) bunları `bundle` ve `view` alanlarıyla input.json'a yazar. Ardından `scriptPanel.runScriptFile("default.py")` çağrılır.
5. [default.py.run](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/default.py#L130) yolları çözer, görünümden panelleri kurar, [stage2LoadPreparedData](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/default.py#L363) içinde `np.load(path, allow_pickle=False)` kullanır. Üst bilgi, zaman, gösterge matrisi ve işaretler okunur. stage3FillPanels, stage3FillPool ve stage3DrawPanelDataOnly çizimi tamamlar.

ImGui komutları arasında `clear_panel`, `clear_all_panels`, `reload_current`, `add_series_from_bundle`, `open_script` ve `shutdown` da bulunur. DearPyGui ayrı bir main.py ve komut yöneticisi kullanır. İki uygulamanın desteklediği komutları kendi handler tablolarında doğrula.

### ImGui içinde hangi dosya?

| İhtiyaç | `src/DearImGuiBundleDataPlotter` altında başlangıç |
|---|---|
| Pencere ve ayar | main.py → src/config/configManager.py ve src/plotting/guiManager.py |
| Veri seçimi, sembol tarama, veri havuzu | dataManager.py, poolDataManager.py, poolPanel.py |
| Panel düzeni ve çizim | panelManager.py, panel.py, panelData.py, candleRenderer.py, tradeSignalRenderer.py |
| Fare, aralık ve ölçüm | interactionManager.py, rangeSliderBar.py, rangeMeasureTool.py, measurePanel.py |
| Pan durumu | guiManager.py içindeki _formatViewStatusText toplam / [ilk-son] / [ilerleme yüzdesi] / indeks farkı gösterir. Referansta son alan end − offset olarak hesaplanır. AlgoTradeWithGPT iki ucu da sayar. |
| Pan Controls | guiManager.py içindeki PAN_MODES ve panelManager.py içindeki _panStepDelta ile panPanel. Referans VisibleScreenWidth, 1, 10, 100, 1000 bar ve UserDefined sunar. config/config.json içinde varsayılan adım ekran genişliği, özel değer 100 bardır. |
| View / Range | guiManager.py içinde _onTopViewApply ve seedTopViewRangeInputs, panelManager.py içinde applyViewMode. Referans aktif paneli günceller. Normal, Wide, Ultra için config/config.json sırasıyla 4, 2,5 ve 1,5 piksel kullanır. First ve Last başlangıçta 1000 bar gösterir. Range sıfır tabanlı başlangıç ve bar sayısı alır. İki kenarda en az bir bar veya %1,5 pay bırakılır. |
| Rapor | reportsWindow.py, report2Window.py, reportTableData.py, reportTableView.py, metricGrid.py |
| Swing işaretleri | swingAnnotationController.py, swingAnnotationStore.py |
| Betik ve haricî pencere | scriptRunner.py, externalIndicatorWindowManager.py, scripts/ dizini |
| Python içinden veri okuma ve gösterge | src/trading/stockDataReader.py, stockData.py, indicatorManager.py, indicators.py |

### OHLC üzerindeki koşum istatistikleri

[TradeDataBundleConverter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs#L221) istatistikleri `run_metrics` içine yazar. [default.py](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/default.py#L171) bu değerleri OHLC paneline bağlar. [metricGrid.py](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/metricGrid.py#L11) yerel [OhlcMetricCells.json](../../../../AlgoTrade/inputs/configs/OhlcMetricCells.json) dosyasını öncelikli okur. Dosya yoksa görünümdeki `ohlcMetricGrid` kullanılır. Bunlar koşum özetidir, imleçle değişen bar bilgileri ayrı gösterilir.

| Satır | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| 1 | Brüt Getiri | Net Getiri | Brüt Getiri % | Net Getiri % | |
| 2 | Komisyon | Win Rate % | Profit Factor | Profit Factor Net | Komisyon / Brüt Kâr % |
| 3 | MaxDD (Brüt) % | MaxDD (Net) % | Score (Brüt) | Score (Net) | |
| 4 | İşlem Sayısı | Kazandıran İşlem | Kaybettiren İşlem | Nötr İşlem | |
| 5 | Min Balance (Brüt) | Max Balance (Brüt) | Min Balance (Net) | Max Balance (Net) | |

- [Statistics.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L1263) iki skoru da ilgili yüzde getiriyi **brüt** MaxDD yüzdesine bölerek hesaplar. Payda sıfırsa sonuç sıfırdır. [Komisyon oranı](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L1168) pozitif brüt getiride 100 × komisyon / brüt getiridir. Diğer durumlarda −1 döner.
- [SingleTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L1089) işlem sonucunu komisyon öncesi fiyat farkından sınıflandırır. İşlem sayısı ayrı artar. [Win Rate](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Core/Statistics.cs#L1249) kazandıran işlem sayısını bu toplamla karşılaştırır. Min ve maksimum değerler brüt ve net bakiye listelerinden alınır.
- AlgoTradeWithGPT ReportViewer mevcut Kazanma oranı ve İşlem dağılımı için kapanmış işlemlerin net sonuçlarını kullanır. RefProjedeki 21 hücrenin tamamı bu ekrana aktarılmış değildir.

## 5. Python içinden .NET nesneleri kullanma

[csharpBridge.py](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/csharpBridge.py#L33) içinde `_ensure_loaded` CoreCLR'ı çalışma zamanı ayarıyla yükler. `clr.AddReference("AlgoTrade.Core")` sonrasında Python, .NET tipleriyle çalışabilir. `run_csharp_file` bir CSX dosyası ve globals alır. `read_data_from_file` veriyi, `run_signal_script_from_file` ham sinyali, `run_filter_script_from_file` filtrelenmiş sinyali, `run_replay_from_file` işlem sonucunu üretmek için kullanılır.

[csharpBridgePanel.py](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/csharpBridgePanel.py#L364) içinde _startRun ve _advanceRun adımları yönetir. Veri okuma (415), sinyal (442), filtre (477), kullanılacak sinyal (509), çizim (517), hesap (563), diske yazma (594) ve paket oluşturma (636) bölümlerini izle. İlgili dosyalar `inputs/scripts/csharpBridge` altındadır. `net_data` bu yol boyunca .NET nesnesi olarak taşınabilir.

## 6. Ayrı süreçte tekrar yürütme

[replay_bridge.py](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/replay_bridge.py#L88) → [AlgoTrade.ReplayRunner](../../../../AlgoTrade/AlgoTrade.ReplayRunner/Program.cs) yolunda süreç sınırı JSON ile geçilir. Komut biçimi `AlgoTrade.ReplayRunner.exe <inputJsonPath> <outputJsonPath>` şeklindedir.

| Alan | Anlam |
|---|---|
| stockDataFilePath | Orijinal CSV. Runner FilterMode.All ile okur. |
| appConfigPath | İsteğe bağlı yapılandırma yolu |
| signals | Bar başına None, Buy, Sell veya Flat. Dizinin uzunluğu okunan bar sayısıyla eşit olmalı. |
| outputBundleDir | Yeni paketin kaydedileceği yer |
| outputBundleName | Verilmezse replay_bundle |

Runner SingleTrader ayarlarını uygular, stratejiyi ReplaySignalStrategy ile değiştirir ve motoru yürütür. Böylece komisyon, kâr alma, zarar kesme ve bakiye aynı C# kodundan çıkar. Başarı durumunda `success`, `bundlePath` ve `viewPath` döner. Hatada `success = false` ve `error` beklenir. Örneğin yalnızca son 1.000 bar için üretilen sinyaller 100.000 satırlık tam CSV ile bu uzunluk kontrolünden geçmez.

## 7. Tarayıcı ve diğer Python araçları

[ChartFrame.Capture](../../../../AlgoTrade/src/AlgoTrade.LightweightCharts/ChartFrame.cs) bir revizyona ait sayısal sütunları hazırlar. `/frame` yanıtında küçük uçlu başlık uzunluğu, JSON başlık, sekiz bayta hizalama ve sütun sıralı float64 veriler taşınır. Zaman Unix başlangıcından dakika, OHLC ×100, Size, EMA20 ve EMA50 ×10000, RSI ×100 (geçersizse −100) ve Volume ilk on sütundur. MACD, sinyal, histogram, stokastik K/D ve momentum ek sütunlar arasındadır. `/updates` WebSocket bağlantısı revizyonları bildirir. Chart.html ve Bridge.js tüketici tarafıdır.

`src/ConfigEditor` içindeki main.py, configPanel, activeSettingsPanel, leftMenuPanel, menuBar ve jsonc modülleri düzenleyiciyi oluşturur. `tools/python/filter_performans.py` ayrı yardımcı betiktir. [Python dizininde](PythonUyeleri.md) aynı adlı modülleri tam dizinleriyle ayır.

**Grafik boşsa izlenecek sıra** — Önce seçilen çizim dalını ve işlem modunu belirle. Bağımsız pencerede NPZ ile görünüm yollarını, input.json'u, komutun processed/failed durumunu ve default.py'nin okuduğu dizi boyutlarını kontrol et. Gömülü çizimde Python DLL ve modül yollarına, CoreCLR yolunda runtime config ve Core derlemesine, tarayıcıda ise sunucunun hâlâ açık olup olmadığına ve frame revizyonuna bak.
