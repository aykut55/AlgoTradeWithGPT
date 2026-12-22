# Çalışma dosyaları ve ayar dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

## Ayar profilleri

Bu liste Git tarafından izlenen dosyalarla sınırlıdır. Üretilmiş önizlemeler çalışma dizininde ayrıca bulunabilir.

### inputs/configs

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [AppConfig/AppConfig.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig.json) | .json | — |
| [AppConfig/AppConfig_BistEndex.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_BistEndex.json) | .json | — |
| [AppConfig/AppConfig_BistHisse.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_BistHisse.json) | .json | — |
| [AppConfig/AppConfig_BistMetal.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_BistMetal.json) | .json | — |
| [AppConfig/AppConfig_BistParite.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_BistParite.json) | .json | — |
| [AppConfig/AppConfig_Crypto.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_Crypto.json) | .json | — |
| [AppConfig/AppConfig_FxCrypto.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_FxCrypto.json) | .json | — |
| [AppConfig/AppConfig_FxEndex.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_FxEndex.json) | .json | — |
| [AppConfig/AppConfig_FxHisse.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_FxHisse.json) | .json | — |
| [AppConfig/AppConfig_FxMetal.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_FxMetal.json) | .json | — |
| [AppConfig/AppConfig_FxParite.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_FxParite.json) | .json | — |
| [AppConfig/AppConfig_ViopEndex.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_ViopEndex.json) | .json | — |
| [AppConfig/AppConfig_ViopHisse.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_ViopHisse.json) | .json | — |
| [AppConfig/AppConfig_ViopMetal.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_ViopMetal.json) | .json | — |
| [AppConfig/AppConfig_ViopParite.json](../../../../AlgoTrade/inputs/configs/AppConfig/AppConfig_ViopParite.json) | .json | — |
| [AppConfig/ConfirmingMultipleTraderRunPreview.json](../../../../AlgoTrade/inputs/configs/AppConfig/ConfirmingMultipleTraderRunPreview.json) | .json | — |
| [AppConfig/ConfirmingSingleTraderRunPreview.json](../../../../AlgoTrade/inputs/configs/AppConfig/ConfirmingSingleTraderRunPreview.json) | .json | — |
| [AppConfig/LastStartupSequence.json](../../../../AlgoTrade/inputs/configs/AppConfig/LastStartupSequence.json) | .json | — |
| [AppConfig/MultipleTraderRunPreview.json](../../../../AlgoTrade/inputs/configs/AppConfig/MultipleTraderRunPreview.json) | .json | — |
| [AppConfig/SingleTraderOptRunPreview.json](../../../../AlgoTrade/inputs/configs/AppConfig/SingleTraderOptRunPreview.json) | .json | — |
| [AppConfig/SingleTraderRunPreview.json](../../../../AlgoTrade/inputs/configs/AppConfig/SingleTraderRunPreview.json) | .json | — |
| [EquityCurveFilterConfig.txt](../../../../AlgoTrade/inputs/configs/EquityCurveFilterConfig.txt) | .txt | — |
| [GridReportConfig.json](../../../../AlgoTrade/inputs/configs/GridReportConfig.json) | .json | — |
| [OhlcMetricCells.json](../../../../AlgoTrade/inputs/configs/OhlcMetricCells.json) | .json | — |
| [OptOverlayRuns.json](../../../../AlgoTrade/inputs/configs/OptOverlayRuns.json) | .json | — |
| [OptimizationConfig.txt](../../../../AlgoTrade/inputs/configs/OptimizationConfig.txt) | .txt | — |
| [QueryConfig.txt](../../../../AlgoTrade/inputs/configs/QueryConfig.txt) | .txt | — |
| [StatisticsExporterConfig.json](../../../../AlgoTrade/inputs/configs/StatisticsExporterConfig.json) | .json | — |
| [StrategyConfig.txt](../../../../AlgoTrade/inputs/configs/StrategyConfig.txt) | .txt | — |
| [SwingAnnotationConfig.json](../../../../AlgoTrade/inputs/configs/SwingAnnotationConfig.json) | .json | — |
| [enumFields.json](../../../../AlgoTrade/inputs/configs/enumFields.json) | .json | — |
| [reportConfig.json](../../../../AlgoTrade/inputs/configs/reportConfig.json) | .json | — |

### inputs/python

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [dearImGuiBundleDataPlotter/.keepme](../../../../AlgoTrade/inputs/python/dearImGuiBundleDataPlotter/.keepme) |  | — |
| [dearPyGuiDataPlotter/.keepme](../../../../AlgoTrade/inputs/python/dearPyGuiDataPlotter/.keepme) |  | — |
| [dearPyGuiDataPlotter/input.json](../../../../AlgoTrade/inputs/python/dearPyGuiDataPlotter/input.json) | .json | — |
| [offlineReplay/combined.view.json](../../../../AlgoTrade/inputs/python/offlineReplay/combined.view.json) | .json | — |
| [offlineReplay/input.json](../../../../AlgoTrade/inputs/python/offlineReplay/input.json) | .json | — |
| [offlineReplay/playlist.json](../../../../AlgoTrade/inputs/python/offlineReplay/playlist.json) | .json | — |
| [pythonPlotter/.keepme](../../../../AlgoTrade/inputs/python/pythonPlotter/.keepme) |  | — |
| [pythonPlotter/input.json](../../../../AlgoTrade/inputs/python/pythonPlotter/input.json) | .json | — |

### inputs/scripts

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [01_RunSingleTraderWithProgressAsync.csx](../../../../AlgoTrade/inputs/scripts/01_RunSingleTraderWithProgressAsync.csx) | .csx | `ConfigureUserFlagsOnce`, `ConfigureEquityCurveFilter`, `ReadMetaData`, `ReadDataFast`, `SetData`, `ConfigureStrategy`, `ConfigureQuery`, `Initialize`, `CreateIndicators`, `CreateConfiguredStrategy` |
| [02_RunMultipleTraderWithProgressAsync.csx](../../../../AlgoTrade/inputs/scripts/02_RunMultipleTraderWithProgressAsync.csx) | .csx | `ApplyUserFlags`, `ApplyFileNamesAndExport`, `ReadMetaData`, `ReadDataFast`, `SetData`, `AddStrategyConfig`, `AddQueryConfig`, `Initialize`, `CreateIndicators`, `ConfigureUserFlagsOnce` |
| [03_RunSingleTraderOptWithProgressAsync.csx](../../../../AlgoTrade/inputs/scripts/03_RunSingleTraderOptWithProgressAsync.csx) | .csx | `Stopwatch`, `ReadMetaData`, `ReadDataFast`, `SetData`, `AddOptimizationParameterRange`, `CreateStrategyFromRegistry`, `BuildInitialTradeParams`, `ConfigureEquityCurveFilterFromConfig`, `Initialize`, `RunSingleTraderOptWithProgressAsync` |
| [04_GenerateDearPyGuiDataPlotterBundle.csx](../../../../AlgoTrade/inputs/scripts/04_GenerateDearPyGuiDataPlotterBundle.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `ConfigureStrategy`, `Initialize`, `CreateIndicators`, `CreateConfiguredStrategy`, `ConfigureUserFlagsOnce`, `StartNew`, `Run` |
| [05_RunDearPyGuiDataPlotterTest.csx](../../../../AlgoTrade/inputs/scripts/05_RunDearPyGuiDataPlotterTest.csx) | .csx | `StartPlotter`, `LoadBundle`, `StopPlotter` |
| [06_RunConfirmingSingleTraderWithProgressAsync.csx](../../../../AlgoTrade/inputs/scripts/06_RunConfirmingSingleTraderWithProgressAsync.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `ConfigureStrategy`, `BuildInitialTradeParams`, `ConfigureEquityCurveFilterFromConfig`, `Initialize`, `RunConfirmingSingleTraderWithProgressAsync`, `WriteTraderDataToFilesAsync`, `PlotSingleTraderAsync` |
| [07_RunConfirmingMultipleTraderWithProgressAsync.csx](../../../../AlgoTrade/inputs/scripts/07_RunConfirmingMultipleTraderWithProgressAsync.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `BuildInitialTradeParams`, `ConfigureEquityCurveFilterFromConfig`, `AddStrategyConfig`, `ApplyFrom`, `Initialize`, `RunConfirmingMultipleTraderWithProgressAsync`, `WriteTraderDataToFilesAsync` |
| [08_RunSymbolScan.csx](../../../../AlgoTrade/inputs/scripts/08_RunSymbolScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildSymbolScanOptions`, `Write`, `Run`, `WriteSortedResults` |
| [09_RunTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/09_RunTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildTimeframeScanOptions`, `Write`, `Run`, `WriteSortedResults` |
| [10_RunMultiStrategyTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/10_RunMultiStrategyTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `ApplyMultipleTrader`, `Write`, `RunAsync`, `WriteSortedResults` |
| [11_RunSymbolTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/11_RunSymbolTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildSymbolTimeframeScanOptions`, `Write`, `Run`, `WriteSortedResults` |
| [12_RunMultiStrategySymbolScan.csx](../../../../AlgoTrade/inputs/scripts/12_RunMultiStrategySymbolScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `ApplyMultipleTrader`, `Write`, `RunAsync`, `WriteSortedResults` |
| [13_RunMultiStrategySymbolTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/13_RunMultiStrategySymbolTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `ApplyMultipleTrader`, `Write`, `RunAsync`, `WriteSortedResults` |
| [14_RunQuerySymbolScan.csx](../../../../AlgoTrade/inputs/scripts/14_RunQuerySymbolScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildQuerySymbolScanOptions`, `Write`, `Run` |
| [15_RunQueryTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/15_RunQueryTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildQueryTimeframeScanOptions`, `Write`, `Run` |
| [16_RunMultiQueryTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/16_RunMultiQueryTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildMultiQueryTimeframeScanOptions`, `Write`, `Run` |
| [17_RunQuerySymbolTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/17_RunQuerySymbolTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildQuerySymbolTimeframeScanOptions`, `Write`, `Run` |
| [18_RunMultiQuerySymbolScan.csx](../../../../AlgoTrade/inputs/scripts/18_RunMultiQuerySymbolScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildMultiQuerySymbolScanOptions`, `Write`, `Run` |
| [19_RunMultiQuerySymbolTimeframeScan.csx](../../../../AlgoTrade/inputs/scripts/19_RunMultiQuerySymbolTimeframeScan.csx) | .csx | `CreateSampleIfNotExists`, `Load`, `BuildMultiQuerySymbolTimeframeScanOptions`, `Write`, `Run` |
| [Config_01_SingleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_01_SingleTrader.csx) | .csx | — |
| [Config_02_MultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_02_MultipleTrader.csx) | .csx | — |
| [Config_03_SingleTraderOpt.csx](../../../../AlgoTrade/inputs/scripts/Config_03_SingleTraderOpt.csx) | .csx | — |
| [Config_06_ConfirmingSingleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_06_ConfirmingSingleTrader.csx) | .csx | — |
| [Config_07_ConfirmingMultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/Config_07_ConfirmingMultipleTrader.csx) | .csx | — |
| [CustomConsensusExample.csx](../../../../AlgoTrade/inputs/scripts/CustomConsensusExample.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `Initialize`, `CreateStrategyFromRegistry`, `ConfigureUserFlagsOnce`, `AddChild`, `AddTrader`, `StartNew`, `Run` |
| [EditOfflineReplay.csx](../../../../AlgoTrade/inputs/scripts/EditOfflineReplay.csx) | .csx | `Load`, `LoadInputJson`, `ReadSources`, `BuildChoice0`, `AddSignal`, `AddPnL`, `BuildChoice1`, `Add`, `BuildChoice2`, `BuildChoice3` |
| [GenerateReplaySampleBundles.csx](../../../../AlgoTrade/inputs/scripts/GenerateReplaySampleBundles.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `ConfigureStrategy`, `Initialize`, `CreateIndicators`, `CreateConfiguredStrategy`, `ConfigureUserFlagsOnce`, `StartNew`, `Run` |
| [MergeOfflineReplayPlaylist.csx](../../../../AlgoTrade/inputs/scripts/MergeOfflineReplayPlaylist.csx) | .csx | `Load`, `MergeToBundle`, `WriteInputJson` |
| [RunOfflineReplay.csx](../../../../AlgoTrade/inputs/scripts/RunOfflineReplay.csx) | .csx | `Load`, `LoadInputJson`, `StartPlotter`, `LoadBundle`, `Initialize`, `Run`, `PlotBundlePlaylist` |
| [TestOldPlotterFromBundle.csx](../../../../AlgoTrade/inputs/scripts/TestOldPlotterFromBundle.csx) | .csx | `Initialize`, `Run`, `PlotBundleFile` |
| [console_scripts.csx](../../../../AlgoTrade/inputs/scripts/console_scripts.csx) | .csx | — |
| [csharpBridge/calculate.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/calculate.csx) | .csx | `Load`, `SetData`, `ApplySingleTrader`, `ConfigureStrategy`, `Initialize`, `RunSingleTraderWithProgressAsync` |
| [csharpBridge/createBundle.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/createBundle.csx) | .csx | `ConvertSingleTrader` |
| [csharpBridge/filter.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/filter.csx) | .csx | `ApplyPositionFilter`, `Add`, `ApplyTakeProfitStopLoss`, `ApplyManualPositionClose`, `ApplyEndOfDayClose`, `ApplyTimeWindow`, `ApplyDayWindow`, `ApplyWarmup`, `ApplyEquityCurveFilter` |
| [csharpBridge/readData.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/readData.csx) | .csx | `ReadFromAppConfig`, `Load`, `ApplyAppSettings`, `ReadData`, `ReadFromSingleTraderConfig`, `ReadAllText`, `ExecuteAsync`, `ReadDataScriptGlobals`, `ReadFromManualSettings`, `ReadMetaData` |
| [csharpBridge/run.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/run.csx) | .csx | — |
| [csharpBridge/signal.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/signal.csx) | .csx | — |
| [csharpBridge/writeToDisk.csx](../../../../AlgoTrade/inputs/scripts/csharpBridge/writeToDisk.csx) | .csx | `WriteTraderDataToFilesAsync` |
| [mainScript.csx](../../../../AlgoTrade/inputs/scripts/mainScript.csx) | .csx | `Write`, `WriteLine`, `ConfigureStrategy`, `ConfigureStrategyFromConfig`, `ConfigureQuery`, `ConfigureQueryFromConfig`, `ConfigureEquityCurveFilter`, `ReadMetaData`, `StopTimer`, `ReadKey` |
| [mainScriptMultipleTrader.csx](../../../../AlgoTrade/inputs/scripts/mainScriptMultipleTrader.csx) | .csx | `Write`, `WriteLine`, `ConfigureStrategies`, `AddStrategyConfig`, `ConfigureQueries`, `AddQueryConfig`, `ConfigureEquityCurveFilters`, `AddEquityCurveFilterConfig`, `ReadMetaData`, `StopTimer` |
| [mainScriptMultipleTraderSimplified.csx](../../../../AlgoTrade/inputs/scripts/mainScriptMultipleTraderSimplified.csx) | .csx | `Write`, `WriteLine`, `ConfigureStrategies`, `AddStrategyConfig`, `ConfigureQueries`, `AddQueryConfig`, `ConfigureEquityCurveFilters`, `AddEquityCurveFilterConfig`, `ReadMetaData`, `StopTimer` |
| [mainScriptSimplified.csx](../../../../AlgoTrade/inputs/scripts/mainScriptSimplified.csx) | .csx | `Write`, `WriteLine`, `ConfigureStrategy`, `ConfigureStrategyFromConfig`, `ConfigureQuery`, `ConfigureQueryFromConfig`, `ConfigureEquityCurveFilter`, `ReadMetaData`, `StopTimer`, `ReadDataFast` |
| [paramSweep.csx](../../../../AlgoTrade/inputs/scripts/paramSweep.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `ConfigureStrategy`, `Initialize`, `RunSingleTraderWithProgressAsync`, `Add` |
| [readme.txt](../../../../AlgoTrade/inputs/scripts/readme.txt) | .txt | — |
| [runMultiTraderWithStrategies.csx](../../../../AlgoTrade/inputs/scripts/runMultiTraderWithStrategies.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `AddStrategyConfig`, `AddQueryConfig`, `AddEquityCurveFilterConfig`, `Initialize`, `RunMultipleTraderWithProgressAsync` |
| [runSingleTraderWithStrategy.csx](../../../../AlgoTrade/inputs/scripts/runSingleTraderWithStrategy.csx) | .csx | `ReadMetaData`, `ReadDataFast`, `SetData`, `ConfigureStrategy`, `Initialize`, `RunSingleTraderWithProgressAsync` |
| [test_hello.csx](../../../../AlgoTrade/inputs/scripts/test_hello.csx) | .csx | — |

### src/ConfigEditor

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [AlgoTrade_Config_Editor.ini](../../../../AlgoTrade/src/ConfigEditor/AlgoTrade_Config_Editor.ini) | .ini | — |

### src/DearPyGuiDataPlotter

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [config/config.json](../../../../AlgoTrade/src/DearPyGuiDataPlotter/config/config.json) | .json | — |
| [docs/panelManagerMethods.txt](../../../../AlgoTrade/src/DearPyGuiDataPlotter/docs/panelManagerMethods.txt) | .txt | — |
| [inputs/input.json](../../../../AlgoTrade/src/DearPyGuiDataPlotter/inputs/input.json) | .json | — |
| [runDearPyGuiDemo.bat](../../../../AlgoTrade/src/DearPyGuiDataPlotter/runDearPyGuiDemo.bat) | .bat | — |
| [runMe.bat](../../../../AlgoTrade/src/DearPyGuiDataPlotter/runMe.bat) | .bat | — |
| [scripts/readMe.txt](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/readMe.txt) | .txt | — |
| [setup.bat](../../../../AlgoTrade/src/DearPyGuiDataPlotter/setup.bat) | .bat | — |

### src/DearImGuiBundleDataPlotter

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [config/config.json](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/config/config.json) | .json | — |
| [inputs/chart_study.view.json](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/inputs/chart_study.view.json) | .json | — |
| [inputs/input.json](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/inputs/input.json) | .json | — |
| [inputs/opt_overlay_bundle.view.json](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/inputs/opt_overlay_bundle.view.json) | .json | — |
| [inputs/swing_annotation_bundle.view.json](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/inputs/swing_annotation_bundle.view.json) | .json | — |
| [runMe.bat](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/runMe.bat) | .bat | — |
| [setup.bat](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/setup.bat) | .bat | — |

### tools

| Dosya | Tür | Kaynakta görülen çağrılardan seçki |
|---|---|---|
| [python/runMe.bat](../../../../AlgoTrade/tools/python/runMe.bat) | .bat | — |

## TXT tanımlarının dosya görünümü

Sınıf sayısı ile parametre profili sayısı farklıdır. Aşağıdaki liste, satır başında yorum işareti olmayan ve dikey çizgi içeren satırları gruplar. Kayıtların çalışma anında başarılı olup olmadığı bu tablodan çıkartılamaz.

### StrategyConfig

[StrategyConfig.txt](../../../../AlgoTrade/inputs/configs/StrategyConfig.txt) · 178 tanım satırı

| İlk alan | Satır sayısı | İkinci alan ve satırı |
|---|---|---|
| `SimpleMostStrategy` | 8 | `v1` L4, `v2` L5, `v3` L6, `v4` L7, `v5` L8, `v6` L9, `v7` L10, `v100` L11 |
| `SimpleMAStrategy` | 8 | `v1` L13, `v2` L14, `v3` L15, `v4` L16, `v5` L17, `v6` L18, `v7` L19, `v100` L20 |
| `SimpleRSIStrategy` | 8 | `v1` L22, `v2` L23, `v3` L24, `v4` L25, `v5` L26, `v6` L27, `v7` L28, `v100` L29 |
| `SimpleOTTStrategy` | 8 | `v1` L31, `v2` L32, `v3` L33, `v4` L34, `v5` L35, `v6` L36, `v7` L37, `v100` L38 |
| `SimpleSuperTrendStrategy` | 8 | `v1` L40, `v2` L41, `v3` L42, `v4` L43, `v5` L44, `v6` L45, `v7` L46, `v100` L47 |
| `SimpleParabolicSARStrategy` | 8 | `v1` L49, `v2` L50, `v3` L51, `v4` L52, `v5` L53, `v6` L54, `v7` L55, `v100` L56 |
| `SimpleADXStrategy` | 7 | `v1` L58, `v2` L59, `v3` L60, `v4` L61, `v5` L62, `v6` L63, `v7` L64 |
| `SimpleDIStrategy` | 7 | `v1` L66, `v2` L67, `v3` L68, `v4` L69, `v5` L70, `v6` L71, `v7` L72 |
| `SimpleMACDStrategy` | 7 | `v1` L74, `v2` L75, `v3` L76, `v4` L77, `v5` L78, `v6` L79, `v7` L80 |
| `SimpleStochasticStrategy` | 7 | `v1` L82, `v2` L83, `v3` L84, `v4` L85, `v5` L86, `v6` L87, `v7` L88 |
| `SimpleWaveTrendStrategy` | 7 | `v1` L90, `v2` L91, `v3` L92, `v4` L93, `v5` L94, `v6` L95, `v7` L96 |
| `SimpleBollingerStrategy` | 7 | `v1` L98, `v2` L99, `v3` L100, `v4` L101, `v5` L102, `v6` L103, `v7` L104 |
| `SimpleATRStrategy` | 7 | `v1` L106, `v2` L107, `v3` L108, `v4` L109, `v5` L110, `v6` L111, `v7` L112 |
| `SimpleCMFStrategy` | 7 | `v1` L114, `v2` L115, `v3` L116, `v4` L117, `v5` L118, `v6` L119, `v7` L120 |
| `SimpleMFIStrategy` | 7 | `v1` L122, `v2` L123, `v3` L124, `v4` L125, `v5` L126, `v6` L127, `v7` L128 |
| `SimpleKairiStrategy` | 7 | `v1` L130, `v2` L131, `v3` L132, `v4` L133, `v5` L134, `v6` L135, `v7` L136 |
| `SimpleMomentumStrategy` | 7 | `v1` L138, `v2` L139, `v3` L140, `v4` L141, `v5` L142, `v6` L143, `v7` L144 |
| `SimpleHHVLLVStrategy` | 7 | `v1` L146, `v2` L147, `v3` L148, `v4` L149, `v5` L150, `v6` L151, `v7` L152 |
| `SimpleHYLYStrategy` | 7 | `v1` L154, `v2` L155, `v3` L156, `v4` L157, `v5` L158, `v6` L159, `v7` L160 |
| `SimpleIchimokuStrategy` | 7 | `v1` L162, `v2` L163, `v3` L164, `v4` L165, `v5` L166, `v6` L167, `v7` L168 |
| `SimpleMavilimWStrategy` | 7 | `v1` L170, `v2` L171, `v3` L172, `v4` L173, `v5` L174, `v6` L175, `v7` L176 |
| `SimplePMaxStrategy` | 7 | `v1` L178, `v2` L179, `v3` L180, `v4` L181, `v5` L182, `v6` L183, `v7` L184 |
| `SimpleTillsonT3Strategy` | 7 | `v1` L186, `v2` L187, `v3` L188, `v4` L189, `v5` L190, `v6` L191, `v7` L192 |
| `SimpleAlphaTrendStrategy` | 7 | `v1` L194, `v2` L195, `v3` L196, `v4` L197, `v5` L198, `v6` L199, `v7` L200 |
| `Strategy002_MaDamar` | 3 | `v1` L202, `v2` L203, `v3` L204 |
| `Strategy003_SaatReferansi` | 1 | `v1` L206 |

### OptimizationConfig

[OptimizationConfig.txt](../../../../AlgoTrade/inputs/configs/OptimizationConfig.txt) · 171 tanım satırı

| İlk alan | Satır sayısı | İkinci alan ve satırı |
|---|---|---|
| `SimpleMostStrategy` | 7 | `v1` L7, `v2` L8, `v3` L9, `v4` L10, `v5` L11, `v6` L12, `v7` L13 |
| `SimpleMAStrategy` | 7 | `v1` L15, `v2` L16, `v3` L17, `v4` L18, `v5` L19, `v6` L20, `v7` L21 |
| `SimpleRSIStrategy` | 7 | `v1` L23, `v2` L24, `v3` L25, `v4` L26, `v5` L27, `v6` L28, `v7` L29 |
| `SimpleOTTStrategy` | 7 | `v1` L31, `v2` L32, `v3` L33, `v4` L34, `v5` L35, `v6` L36, `v7` L37 |
| `SimpleSuperTrendStrategy` | 10 | `v1` L39, `v2` L40, `v3` L41, `v4` L42, `v5` L43, `v6` L44, `v7` L45, `v100` L46, `v8` L47, `v9` L48 |
| `SimpleParabolicSARStrategy` | 7 | `v1` L50, `v2` L51, `v3` L52, `v4` L53, `v5` L54, `v6` L55, `v7` L56 |
| `SimpleADXStrategy` | 7 | `v1` L58, `v2` L59, `v3` L60, `v4` L61, `v5` L62, `v6` L63, `v7` L64 |
| `SimpleDIStrategy` | 7 | `v1` L66, `v2` L67, `v3` L68, `v4` L69, `v5` L70, `v6` L71, `v7` L72 |
| `SimpleMACDStrategy` | 7 | `v1` L74, `v2` L75, `v3` L76, `v4` L77, `v5` L78, `v6` L79, `v7` L80 |
| `SimpleStochasticStrategy` | 7 | `v1` L82, `v2` L83, `v3` L84, `v4` L85, `v5` L86, `v6` L87, `v7` L88 |
| `SimpleWaveTrendStrategy` | 7 | `v1` L90, `v2` L91, `v3` L92, `v4` L93, `v5` L94, `v6` L95, `v7` L96 |
| `SimpleBollingerStrategy` | 7 | `v1` L98, `v2` L99, `v3` L100, `v4` L101, `v5` L102, `v6` L103, `v7` L104 |
| `SimpleATRStrategy` | 7 | `v1` L106, `v2` L107, `v3` L108, `v4` L109, `v5` L110, `v6` L111, `v7` L112 |
| `SimpleCMFStrategy` | 7 | `v1` L114, `v2` L115, `v3` L116, `v4` L117, `v5` L118, `v6` L119, `v7` L120 |
| `SimpleMFIStrategy` | 7 | `v1` L122, `v2` L123, `v3` L124, `v4` L125, `v5` L126, `v6` L127, `v7` L128 |
| `SimpleKairiStrategy` | 7 | `v1` L130, `v2` L131, `v3` L132, `v4` L133, `v5` L134, `v6` L135, `v7` L136 |
| `SimpleMomentumStrategy` | 7 | `v1` L138, `v2` L139, `v3` L140, `v4` L141, `v5` L142, `v6` L143, `v7` L144 |
| `SimpleHHVLLVStrategy` | 7 | `v1` L146, `v2` L147, `v3` L148, `v4` L149, `v5` L150, `v6` L151, `v7` L152 |
| `SimpleHYLYStrategy` | 7 | `v1` L154, `v2` L155, `v3` L156, `v4` L157, `v5` L158, `v6` L159, `v7` L160 |
| `SimpleIchimokuStrategy` | 7 | `v1` L162, `v2` L163, `v3` L164, `v4` L165, `v5` L166, `v6` L167, `v7` L168 |
| `SimpleMavilimWStrategy` | 7 | `v1` L170, `v2` L171, `v3` L172, `v4` L173, `v5` L174, `v6` L175, `v7` L176 |
| `SimplePMaxStrategy` | 7 | `v1` L178, `v2` L179, `v3` L180, `v4` L181, `v5` L182, `v6` L183, `v7` L184 |
| `SimpleTillsonT3Strategy` | 7 | `v1` L186, `v2` L187, `v3` L188, `v4` L189, `v5` L190, `v6` L191, `v7` L192 |
| `SimpleAlphaTrendStrategy` | 7 | `v1` L194, `v2` L195, `v3` L196, `v4` L197, `v5` L198, `v6` L199, `v7` L200 |

### QueryConfig

[QueryConfig.txt](../../../../AlgoTrade/inputs/configs/QueryConfig.txt) · 2 tanım satırı

| İlk alan | Satır sayısı | İkinci alan ve satırı |
|---|---|---|
| `SimpleQuery` | 2 | `v1` L2, `v2` L3 |

### EquityCurveFilterConfig

[EquityCurveFilterConfig.txt](../../../../AlgoTrade/inputs/configs/EquityCurveFilterConfig.txt) · 7 tanım satırı

| İlk alan | Satır sayısı | İkinci alan ve satırı |
|---|---|---|
| `v1` | 1 | `Disabled` L7 |
| `v2` | 1 | `PercentBoth` L8 |
| `v3` | 1 | `PercentProfitOnly` L9 |
| `v4` | 1 | `PercentLossOnly` L10 |
| `v5` | 1 | `AbsoluteBoth` L11 |
| `v6` | 1 | `AbsoluteProfitOnly` L12 |
| `v7` | 1 | `AbsoluteLossOnly` L13 |
