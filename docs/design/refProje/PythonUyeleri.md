# Python modülleri, sınıfları ve metotları

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Git tarafından izlenen Python kaynakları AST ile okundu. Her modül için doğrudan tanımlanan sınıflar ve işlevler gösterilir. İç işlevler, çalışma anında eklenen üyeler ve ithal edilen sınıflar sayıya dahil edilmedi. İmzalarda varsayılan değerler çıkarıldı.

<a id="py1"></a>
## inputs/scripts/csharpBridge/plot.py

[Kaynak dosyası](../../../../AlgoTrade/inputs/scripts/csharpBridge/plot.py)

Modül düzeyinde içe aktarılanlar — `numpy`, `src.plotting.metricGrid`, `src.plotting.pctChangePanel`


<a id="py2"></a>
## src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.py)

Modül düzeyinde içe aktarılanlar — `typing`, `numpy`, `pandas`, `enum`, `dataclasses`, `functools`, `warnings`, `src.Base`


### MAMethod · L23

Taban — `Enum`


### IndicatorConfig · L97


### CIndicatorManager · L111

Taban — `CBase`

| Satır | İşlev veya metot |
|---|---|
| 124 | `__init__(self, config)` |
| 150 | `initialize(self, EpochTime, DateTime, Date, Time, Open, High, Low, Close, Volume, Lot)` |
| 172 | `reset(self)` |
| 199 | `calculate_sma(self, source, period)` |
| 223 | `calculate_ema(self, source, period)` |
| 247 | `calculate_wma(self, source, period)` |
| 278 | `calculate_hull_ma(self, source, period)` |
| 309 | `calculate_dema(self, source, period)` |
| 325 | `calculate_tema(self, source, period)` |
| 342 | `calculate_vwma(self, source, period)` |
| 371 | `calculate_lsma(self, source, period)` |
| 398 | `calculate_kama(self, source, period, fast_period, slow_period)` |
| 438 | `calculate_vidya(self, source, period)` |
| 472 | `calculate_zlema(self, source, period)` |
| 491 | `calculate_t3(self, source, period, v_factor)` |
| 519 | `calculate_alma(self, source, period, sigma, offset)` |
| 549 | `calculate_jma(self, source, period, phase, power)` |
| 592 | `calculate_frama(self, source, period)` |
| 599 | `calculate_mama(self, source, fast_limit, slow_limit)` |
| 606 | `calculate_mcginley(self, source, period)` |
| 613 | `calculate_vama(self, source, period)` |
| 620 | `calculate_covwma(self, source, period)` |
| 627 | `calculate_covwema(self, source, period)` |
| 634 | `calculate_fama(self, source, period)` |
| 641 | `calculate_srwma(self, source, period)` |
| 648 | `calculate_swma(self, source, period)` |
| 655 | `calculate_evwma(self, source, period)` |
| 662 | `calculate_regma(self, source, period)` |
| 669 | `calculate_rema(self, source, period)` |
| 676 | `calculate_repma(self, source, period)` |
| 683 | `calculate_rsima(self, source, period)` |
| 690 | `calculate_etma(self, source, period)` |
| 697 | `calculate_trema(self, source, period)` |
| 704 | `calculate_trsma(self, source, period)` |
| 711 | `calculate_thma(self, source, period)` |
| 718 | `calculate_dwma(self, source, period)` |
| 725 | `calculate_twma(self, source, period)` |
| 732 | `calculate_dvwma(self, source, period)` |
| 739 | `calculate_tvwma(self, source, period)` |
| 746 | `calculate_dhull(self, source, period)` |
| 753 | `calculate_thull(self, source, period)` |
| 760 | `calculate_dzlema(self, source, period)` |
| 767 | `calculate_tzlema(self, source, period)` |
| 774 | `calculate_dssma(self, source, period)` |
| 781 | `calculate_tssma(self, source, period)` |
| 788 | `calculate_dsmma(self, source, period)` |
| 795 | `calculate_tsmma(self, source, period)` |
| 802 | `calculate_dsma(self, source, period)` |
| 809 | `calculate_tsma(self, source, period)` |
| 816 | `calculate_adema(self, source, period)` |
| 823 | `calculate_edma(self, source, period)` |
| 830 | `calculate_edsma(self, source, period)` |
| 837 | `calculate_ahma(self, source, period)` |
| 844 | `calculate_ehma(self, source, period)` |
| 851 | `calculate_alsma(self, source, period)` |
| 858 | `calculate_aarma(self, source, period)` |
| 865 | `calculate_mcma(self, source, period)` |
| 872 | `calculate_leoma(self, source, period)` |
| 879 | `calculate_cma(self, source, period)` |
| 886 | `calculate_corma(self, source, period)` |
| 893 | `calculate_autol(self, source, period)` |
| 900 | `calculate_median(self, source, period)` |
| 907 | `calculate_gma(self, source, period)` |
| 914 | `calculate_xema(self, source, period)` |
| 921 | `calculate_zsma(self, source, period)` |
| 928 | `calculate_ma(self, source, method, period)` |
| 1096 | `_calculate_wilder_ma(self, source, alpha)` |
| 1125 | `calculate_rsi(self, source, period)` |
| 1195 | `calculate_macd(self, source, fast_period, slow_period, signal_period)` |
| 1245 | `fill_ma_list(self, source, methods, periods)` |
| 1279 | `fill_rsi_list(self, source, periods)` |
| 1306 | `fill_macd_list(self, source, fast_periods, slow_periods, signal_period)` |
| 1341 | `get_cache_stats(self)` |
| 1350 | `clear_cache(self)` |
| 1356 | `__repr__(self)` |
| 1360 | `calculate_most(self, period, percent)` |
| 1422 | `calculate_supertrend(self, period, multiplier)` |
| 1488 | `calculate_hhv(self, source, period)` |
| 1516 | `calculate_llv(self, source, period)` |

<a id="py3"></a>
## src/ConfigEditor/main.py

[Kaynak dosyası](../../../../AlgoTrade/src/ConfigEditor/main.py)

Modül düzeyinde içe aktarılanlar — `os`, `subprocess`, `sys`, `imgui_bundle`, `src.leftMenuPanel`, `src.configPanel`, `src.menuBar`, `src.activeSettingsPanel`


### App · L27

| Satır | İşlev veya metot |
|---|---|
| 28 | `__init__(self)` |
| 46 | `_onFileSelected(self, path)` |
| 49 | `_onExit(self)` |
| 52 | `toggleTheme(self)` |
| 59 | `_togglePanel(self, title)` |
| 64 | `_applyThemeForFrame(self)` |
| 72 | `renderTopDockContent(self)` |
| 76 | `run(self)` |

<a id="py4"></a>
## src/ConfigEditor/src/activeSettingsPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/ConfigEditor/src/activeSettingsPanel.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `imgui_bundle`


### ActiveSettingsPanel · L7

| Satır | İşlev veya metot |
|---|---|
| 12 | `__init__(self, previewPath)` |
| 19 | `setDockWindow(self, dockWindow)` |
| 22 | `_reload(self)` |
| 41 | `renderDockContent(self)` |
| 55 | `_renderValue(self, key, value)` |

<a id="py5"></a>
## src/ConfigEditor/src/configPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/ConfigEditor/src/configPanel.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `imgui_bundle`, `src.jsonc`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 12 | `_loadEnumFields()` |

### ConfigPanel · L20

| Satır | İşlev veya metot |
|---|---|
| 21 | `__init__(self)` |
| 33 | `setDockWindow(self, dockWindow)` |
| 36 | `setSelectedFile(self, path)` |
| 40 | `_load(self)` |
| 64 | `_checkForExternalChanges(self)` |
| 74 | `_parsePipeLines(self, text)` |
| 86 | `_readFile(self, path)` |
| 96 | `renderDockContent(self)` |
| 115 | `_renderToolbar(self, isJsonGrid, isPipeGrid)` |
| 145 | `_saveTextFile(self)` |
| 154 | `_addPipeRow(self)` |
| 166 | `_savePipeFile(self)` |
| 181 | `_saveJsonFile(self)` |
| 193 | `_renderGrid(self)` |
| 206 | `_renderNode(self, container, key, enumNode)` |
| 258 | `_renderPipeTree(self)` |

<a id="py6"></a>
## src/ConfigEditor/src/jsonc.py

[Kaynak dosyası](../../../../AlgoTrade/src/ConfigEditor/src/jsonc.py)

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 1 | `strip_jsonc(text)` |

<a id="py7"></a>
## src/ConfigEditor/src/leftMenuPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/ConfigEditor/src/leftMenuPanel.py)

Modül düzeyinde içe aktarılanlar — `os`, `subprocess`, `imgui_bundle`


### LeftMenuPanel · L10

| Satır | İşlev veya metot |
|---|---|
| 11 | `__init__(self, rootDir)` |
| 17 | `setOnFileSelected(self, callback)` |
| 20 | `setDockWindow(self, dockWindow)` |
| 23 | `renderDockContent(self)` |
| 31 | `_renderDir(self, dirPath, isRoot)` |

<a id="py8"></a>
## src/ConfigEditor/src/menuBar.py

[Kaynak dosyası](../../../../AlgoTrade/src/ConfigEditor/src/menuBar.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### MenuBar · L4

| Satır | İşlev veya metot |
|---|---|
| 7 | `__init__(self)` |
| 11 | `set_callback(self, **callbacks)` |
| 14 | `set_panel_titles(self, titles)` |
| 17 | `_call(self, name, *args)` |
| 22 | `render(self)` |

<a id="py9"></a>
## src/DearImGuiBundleDataPlotter/main.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/main.py)

Modül düzeyinde içe aktarılanlar — `locale`, `os`, `subprocess`, `sys`, `imgui_bundle`, `src.config.configManager`, `src.plotting.guiManager`


### App · L14

| Satır | İşlev veya metot |
|---|---|
| 15 | `__init__(self)` |
| 43 | `gui(self)` |
| 46 | `run(self)` |

<a id="py10"></a>
## src/DearImGuiBundleDataPlotter/scripts/chart_study_indicator_dashboard.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/chart_study_indicator_dashboard.py)

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 31 | `full_length(values)` |
| 38 | `make_panel(spec, sync_id)` |

<a id="py11"></a>
## src/DearImGuiBundleDataPlotter/scripts/default.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/default.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `sys`, `datetime`, `numpy`, `imgui_bundle`, `src.plotting.metricGrid`, `src.plotting.pctChangePanel`


### PreparedData · L84

| Satır | İşlev veya metot |
|---|---|
| 85 | `__init__(self)` |

### App · L107

| Satır | İşlev veya metot |
|---|---|
| 117 | `__init__(self)` |
| 130 | `run(self)` |
| 208 | `createTestBundle(self)` |
| 212 | `addSeparators(self, mode)` |
| 255 | `loadInputConfig(self)` |
| 267 | `_readJsonConfig(self, path)` |
| 276 | `resolveBundlePath(self, inputConfig)` |
| 286 | `resolveViewPath(self, inputConfig, bundlePath)` |
| 297 | `_resolvePath(self, path, baseDir)` |
| 315 | `loadViewDescription(self, viewPath)` |
| 322 | `defaultViewDescription(self)` |
| 331 | `configureInitialWindow(self, view)` |
| 355 | `_resetUi(self)` |
| 363 | `stage2LoadPreparedData(self, path)` |
| 399 | `_readMeta(self, bundle)` |
| 408 | `_readTimestamps(self, bundle, n)` |
| 419 | `_readIndicators(self, bundle, n)` |
| 429 | `_readMatrix(self, bundle, name, n)` |
| 437 | `_readSignals(self, bundle, n)` |
| 443 | `_readSignalSteps(self, bundle, signals, n)` |
| 458 | `_readSignalDetails(self, bundle, n)` |
| 474 | `_arrayToFloatList(self, arr)` |
| 477 | `stage3BuildPanels(self)` |
| 480 | `stage3BuildPanelsFromView(self, view)` |
| 503 | `_createPanelFromSpec(self, panelSpec)` |
| 522 | `stage3FillPanels(self)` |
| 559 | `_viewHasSeries(self)` |
| 562 | `stage3FillPanelsFromView(self)` |
| 639 | `_applyViewLevels(self, panel, panelSpec)` |
| 665 | `stage3FillPool(self)` |
| 682 | `_computeHeikinAshi(self, opens, highs, lows, closes)` |
| 701 | `stage3Draw(self)` |
| 719 | `stage3DrawEmptyPlots(self)` |
| 723 | `stage3DrawPanelDataOnly(self)` |

<a id="py12"></a>
## src/DearImGuiBundleDataPlotter/scripts/external_window.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/external_window.py)


<a id="py13"></a>
## src/DearImGuiBundleDataPlotter/scripts/replay_bridge.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/replay_bridge.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `re`, `subprocess`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 33 | `loadJsonc(path)` |
| 73 | `findRunnerExePath(rootDir)` |
| 88 | `runReplay(rootDir, signals, stockDataFilePath, outputBundleDir, outputBundleName, appConfigPath, exchangeDir, timeoutSeconds)` |

### ReplayRunnerError · L29

Taban — `RuntimeError`


<a id="py14"></a>
## src/DearImGuiBundleDataPlotter/scripts/replay_signal_filter.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/replay_signal_filter.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `shutil`, `sys`, `time`, `numpy`, `replay_bridge`, `signal_filters`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 71 | `resolveStockDataFilePath()` |
| 80 | `deriveViewPath(bundlePath)` |
| 85 | `loadBundleIntoPlotter(bundlePath, viewPath)` |
| 92 | `backupCurrentBundle(bundlePath, viewPath)` |
| 111 | `run()` |

<a id="py15"></a>
## src/DearImGuiBundleDataPlotter/scripts/signal_filters.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/scripts/signal_filters.py)

Modül düzeyinde içe aktarılanlar — `numpy`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 23 | `extractSegments(signalSteps)` |
| 47 | `filterByReturnThreshold(signalCodes, signalSteps, pnlPct, longThresholdPct, shortThresholdPct)` |
| 74 | `filterByDirection(signalCodes, signalSteps, keepDirection)` |
| 94 | `forceSeparateSameDirectionReentries(signalCodes, signalSteps)` |
| 139 | `applyEarlyExitOnProfit(signalCodes, signalSteps, pnl, profitThresholdTl)` |
| 190 | `signalCodesToNames(signalCodes)` |

<a id="py16"></a>
## src/DearImGuiBundleDataPlotter/src/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/__init__.py)


<a id="py17"></a>
## src/DearImGuiBundleDataPlotter/src/config/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/config/__init__.py)


<a id="py18"></a>
## src/DearImGuiBundleDataPlotter/src/config/configManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/config/configManager.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`


### ConfigManager · L5

| Satır | İşlev veya metot |
|---|---|
| 73 | `__init__(self)` |
| 79 | `load(self)` |
| 90 | `save(self)` |
| 95 | `get(self, key, default)` |
| 98 | `set(self, key, value)` |
| 101 | `_deepCopy(self, value)` |
| 104 | `_mergeMissingDefaults(self, target, defaults)` |

<a id="py19"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/__init__.py)


<a id="py20"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/candleRenderer.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/candleRenderer.py)

Modül düzeyinde içe aktarılanlar — `numpy`, `imgui_bundle`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 5 | `toImVec4(rgba255, alphaOverride)` |
| 14 | `drawCandles(tagPrefix, xs, opens, highs, lows, closes, label, bullColor, bearColor, bodyWidth)` |

<a id="py21"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/consolePanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/consolePanel.py)

Modül düzeyinde içe aktarılanlar — `sys`, `collections`, `imgui_bundle`


### ConsolePanel · L7

| Satır | İşlev veya metot |
|---|---|
| 25 | `__init__(self)` |
| 35 | `attachStdout(self)` |
| 42 | `write(self, text)` |
| 49 | `clear(self)` |
| 54 | `copy(self)` |
| 57 | `isVisible(self)` |
| 60 | `getVisible(self)` |
| 63 | `setDockWindow(self, dockWindow)` |
| 66 | `setVisible(self, visible)` |
| 70 | `toggle(self)` |
| 73 | `show(self)` |
| 76 | `hide(self)` |
| 79 | `build(self, x, y, width, height, onClose)` |
| 83 | `setGeometry(self, x, y, width, height)` |
| 86 | `_fullText(self)` |
| 93 | `renderDockContent(self)` |
| 96 | `_renderContents(self)` |
| 125 | `render(self)` |

### _ConsoleTee · L141

| Satır | İşlev veya metot |
|---|---|
| 142 | `__init__(self, original, panel)` |
| 146 | `write(self, text)` |
| 150 | `flush(self)` |

<a id="py22"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/csharpBridgePanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/csharpBridgePanel.py)

Modül düzeyinde içe aktarılanlar — `os`, `threading`, `time`, `traceback`, `types`, `pathlib`, `imgui_bundle`, `..trading`, `.panel`, `.panelData`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 667 | `_openInEditor(path)` |
| 698 | `_ensureDefaultScriptsExist()` |

### CSharpBridgePanel · L49

| Satır | İşlev veya metot |
|---|---|
| 62 | `__init__(self, panelManager, tradeSignalRenderer, poolDataManager, poolPanel)` |
| 87 | `_resetSessionData(self)` |
| 103 | `_clearStatus(self)` |
| 107 | `_clearSession(self)` |
| 115 | `_prepareOutputDeletion(self)` |
| 131 | `_renderOutputDeletion(self)` |
| 147 | `_deleteOutputFiles(self)` |
| 170 | `setDockWindow(self, dockWindow)` |
| 173 | `getVisible(self)` |
| 176 | `setVisible(self, visible)` |
| 182 | `toggle(self)` |
| 186 | `renderDockContent(self)` |
| 195 | `_renderSingleTraderPage(self)` |
| 315 | `_dataStatusLabel(self)` |
| 320 | `_rawSignalStatusLabel(self)` |
| 328 | `_signalStatusLabel(self)` |
| 345 | `_replaySummaryLabel(self)` |
| 353 | `_setStatus(self, text)` |
| 361 | `_isWriting(self)` |
| 364 | `_startRun(self, fromSignal)` |
| 395 | `_advanceRun(self)` |
| 415 | `_onReadData(self)` |
| 442 | `_onRunSignal(self)` |
| 477 | `_onRunFilter(self)` |
| 509 | `_effectiveSignals(self)` |
| 517 | `_onRunPlot(self)` |
| 557 | `_onClearPlot(self)` |
| 563 | `_onCalculateReplay(self)` |
| 594 | `_onWriteReplayToDisk(self)` |
| 636 | `_onCreateBundle(self)` |

<a id="py23"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/dataManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/dataManager.py)

Modül düzeyinde içe aktarılanlar — `os`, `datetime`, `imgui_bundle`, `..trading.stockDataReader`


### DataManager · L9

| Satır | İşlev veya metot |
|---|---|
| 43 | `__init__(self)` |
| 87 | `isVisible(self)` |
| 90 | `setDockWindow(self, dockWindow)` |
| 93 | `setVisible(self, v)` |
| 97 | `getVisible(self)` |
| 100 | `toggle(self)` |
| 103 | `show(self)` |
| 104 | `hide(self)` |
| 106 | `build(self, x, y, width, height, onClose)` |
| 110 | `setGeometry(self, x, y, width, height)` |
| 115 | `applyInitialState(self, coords, visible)` |
| 125 | `renderDockContent(self)` |
| 128 | `_renderContents(self)` |
| 143 | `render(self)` |
| 162 | `_renderDirectoryRow(self)` |
| 170 | `_renderFilterRow(self)` |
| 189 | `_renderSymbolRow(self)` |
| 206 | `_renderTree(self)` |
| 238 | `_renderPathRow(self)` |
| 251 | `_renderReadModeAndMetadata(self)` |
| 284 | `_onScan(self)` |
| 314 | `_getSymbols(self, market)` |
| 323 | `_updateSymbolCombo(self)` |
| 340 | `_onMarketChanged(self)` |
| 349 | `_onSymbolChanged(self, symbol)` |
| 355 | `_onSymbolInput(self)` |
| 362 | `_onPeriodChanged(self)` |
| 369 | `_setPeriods(self, symbol)` |
| 379 | `_onSymbolLeafClicked(self, symbol)` |
| 383 | `_onPeriodLeafClicked(self, symbol, period)` |
| 391 | `_updatePathLabel(self)` |
| 395 | `_selectedFilePath(self)` |
| 408 | `_quickSelectSymbol(self, market, symbol, period)` |
| 425 | `_onReadModeChanged(self, newMode)` |
| 431 | `_saveModeValues(self, mode)` |
| 439 | `_restoreModeValues(self, mode)` |
| 446 | `_selectedReadFilter(self)` |
| 464 | `_parseDatetimeValue(self, value)` |
| 478 | `_onRead(self)` |
| 488 | `_onReadMetadata(self)` |
| 496 | `_readMetadataFile(self, filePath)` |
| 514 | `_applyMetadataDefaults(self, meta)` |
| 519 | `_seedReadModeInputs(self)` |
| 529 | `_metadataInt(self, meta, wantedKey)` |
| 540 | `_metadataDate(self, meta, start)` |
| 553 | `_onClear(self)` |
| 563 | `_readFile(self, filePath)` |
| 586 | `_decomposeFullPath(self, filePath)` |
| 603 | `hasReader(self)` |
| 606 | `getReader(self)` |
| 609 | `getSembolFullPath(self)` |
| 612 | `getSembolBaseDir(self)` |
| 615 | `getSembolMarket(self)` |
| 618 | `getSembolName(self)` |
| 621 | `getSembolFileName(self)` |
| 624 | `getSembolPeriyod(self)` |
| 627 | `getSembolDataCount(self)` |
| 630 | `getPeriod(self)` |
| 633 | `getSymbol(self)` |
| 636 | `isIntraday(self)` |
| 639 | `setReader(self, reader)` |
| 642 | `setSembolFullPath(self, path)` |
| 645 | `setSembolBaseDir(self, baseDir)` |
| 649 | `setSembolMarket(self, market)` |
| 653 | `setSembolName(self, name)` |
| 658 | `setSembolFileName(self, filename)` |
| 663 | `setSembolPeriyod(self, period)` |
| 668 | `_applySelectionPath(self)` |
| 674 | `readData(self, filePath)` |
| 680 | `getReadSource(self)` |

<a id="py24"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/externalIndicatorWindowManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/externalIndicatorWindowManager.py)

Modül düzeyinde içe aktarılanlar — `math`, `bisect`, `numpy`, `imgui_bundle`


### ExternalIndicatorWindowManager · L8

| Satır | İşlev veya metot |
|---|---|
| 36 | `__init__(self, panelManager)` |
| 46 | `openDefaultIndicatorWindow(self, sourcePanelId)` |
| 60 | `openIndicatorWindow(self, sourcePanelId, series, title, followSource)` |
| 91 | `closeWindow(self, windowId)` |
| 94 | `openIndicatorWindowSelector(self)` |
| 106 | `_selectorPanels(self)` |
| 112 | `_allVisibleLineSeries(self, panel)` |
| 124 | `_setSelectorPanel(self, panel)` |
| 130 | `_normalizeSeries(self, series)` |
| 142 | `_resolveSourcePanelId(self, sourcePanelId)` |
| 163 | `_pickDefaultSeries(self, panel)` |
| 177 | `_pickTimestamps(self, panel)` |
| 183 | `_pickIntraday(self, panel)` |
| 189 | `_finite(self, value)` |
| 196 | `render(self)` |
| 208 | `_renderSelector(self)` |
| 264 | `_renderWindow(self, state)` |
| 275 | `_renderToolbar(self, state)` |
| 297 | `_renderPlot(self, state)` |
| 350 | `_fullXRange(self, series)` |
| 361 | `_applyExternalXToSourceIfChanged(self, state, xLimits)` |
| 368 | `_applyExternalXToSource(self, state, xLimits, forceFollowers)` |
| 381 | `_lodSeries(self, xs, ys, xMin, xMax)` |
| 394 | `_visibleYLimits(self, series, xMin, xMax)` |
| 409 | `_drawCrosshair(self, state, xMin, xMax)` |
| 421 | `_applyDatetimeTicks(self, state, xMin, xMax)` |
| 432 | `_buildDatetimeTicks(self, timestamps, isIntraday, xMin, xMax, n)` |
| 463 | `_maxTicksForPlot(self, timestamps, fmt)` |

<a id="py25"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/guiManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/guiManager.py)

Modül düzeyinde içe aktarılanlar — `os`, `time`, `imgui_bundle`, `.panel`, `.panelData`, `.panelManager`, `.interactionManager`, `.tradeSignalRenderer`, `.rangeSliderBar`, `.runtimeCommandManager`, `.scriptRunner`, `.dataManager`, `.poolDataManager`, `.poolPanel`, `.consolePanel`, `.externalIndicatorWindowManager`, `.menuBar`, `.leftMenuPanel`, `.panelManagerWindow`, `.panelManagerWindow2`, `.reportsWindow`, `.report2Window`, `.swingAnnotationController`, `.rangeMeasureTool`, `.measurePanel`, `.csharpBridgePanel`, `..trading.stockDataReader`, `..trading.indicatorManager`, `..trading.indicators`


### GuiManager · L34

| Satır | İşlev veya metot |
|---|---|
| 80 | `__init__(self, configManager)` |
| 218 | `_loadTopPanelConfig(self)` |
| 234 | `build(self)` |
| 276 | `_applyConfiguredPanelVisibility(self)` |
| 325 | `applySwingWorkspaceMode(self, enabled)` |
| 349 | `_enforceSwingWorkspaceVisibility(self)` |
| 366 | `_onPoolItemDroppedOnPanel(self, panelId, dragId)` |
| 376 | `toggleTheme(self)` |
| 394 | `_applyLegacyDarkPalette()` |
| 409 | `_applyDebugConfig(self)` |
| 414 | `requestShutdown(self)` |
| 426 | `_applyThemeForFrame(self)` |
| 436 | `renderTopDockContent(self)` |
| 448 | `render(self)` |
| 461 | `renderChartsDockContent(self)` |
| 522 | `sync(self)` |
| 527 | `buildLayout(self)` |
| 530 | `destroyLayout(self)` |
| 533 | `deferFrames(self, frameCount, callback)` |
| 541 | `_processDeferredFrameCallbacks(self)` |
| 557 | `toggleScript(self)` |
| 560 | `toggleDataManager(self)` |
| 561 | `toggleLeftMenu(self)` |
| 562 | `togglePanelManagerWindow(self)` |
| 563 | `togglePanelManagerWindow2(self)` |
| 564 | `toggleReportsWindow(self)` |
| 565 | `toggleReport2Window(self)` |
| 566 | `toggleMeasurePanel(self)` |
| 567 | `togglePoolPanel(self)` |
| 569 | `_onCommandQuery(self, query)` |
| 595 | `_renderTopPanel(self)` |
| 613 | `_renderRangeNavigatorHeader(self, detached)` |
| 639 | `_getRangeNavigatorHeight(self)` |
| 650 | `_renderDetachedRangeNavigator(self)` |
| 667 | `_renderTopBox1(self)` |
| 705 | `_renderTopBox2(self)` |
| 732 | `_renderTopBox3(self)` |
| 756 | `_renderTopBox5(self)` |
| 792 | `_renderTopBox4(self)` |
| 866 | `_renderBottomPanel(self)` |
| 878 | `_setStatusText(self, text)` |
| 881 | `_onReadSrcParams(self)` |
| 888 | `_onApplySrcParams(self)` |
| 895 | `_onAdjustYAxisSrc(self)` |
| 900 | `_onAdjustYAxisAll(self, updateStatus)` |
| 905 | `_onResetViewSrc(self)` |
| 915 | `_onResetViewAll(self)` |
| 920 | `_onAdjustXAxisAll(self, updateStatus)` |
| 933 | `_onAdjustAllAxes(self)` |
| 943 | `_onTopViewApply(self)` |
| 954 | `_handlePlotKeyboard(self)` |
| 1010 | `_nudgeX(self, direction)` |
| 1025 | `_centerCurrentWindow(self)` |
| 1044 | `_nudgeY(self, direction)` |
| 1058 | `_doPan(self, direction, mode)` |
| 1075 | `_onRangeNavigatorViewChanged(self, panelId, xLimits)` |
| 1078 | `_syncPanStatusFromSource(self)` |
| 1092 | `_doZoom(self, axes, direction)` |
| 1108 | `_resetZoom(self, axes)` |
| 1132 | `_ensureZoomState(self, panelId)` |
| 1142 | `_incrementZoomCounters(self, panelId, axes, direction)` |
| 1150 | `_updateZoomStatusLabel(self, panelId)` |
| 1157 | `_updateViewStatusText(self, panelId, xLimits)` |
| 1160 | `_formatViewStatusText(self, panelId, xLimits)` |
| 1172 | `_saveTopViewModeValues(self, mode)` |
| 1182 | `_restoreTopViewModeValues(self, mode)` |
| 1191 | `seedTopViewRangeInputs(self, barCount)` |
| 1203 | `_refreshActivePanelCombo(self)` |
| 1210 | `_updateAutoSyncX(self)` |
| 1219 | `_updateAutoSyncY(self)` |

<a id="py26"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/interactionManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/interactionManager.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### InteractionManager · L4

| Satır | İşlev veya metot |
|---|---|
| 64 | `__init__(self)` |
| 79 | `setPrintFormatted(self, formatted)` |
| 82 | `setEventLoggingEnabled(self, enabled)` |
| 87 | `setPanelManager(self, panelManager)` |
| 95 | `registerPanel(self, panelId, plotId, xAxis, yAxis)` |
| 103 | `unregisterPanel(self, panelId)` |
| 108 | `getLastEvent(self)` |
| 112 | `ensureHandlers(self)` |
| 122 | `onTick(self)` |
| 128 | `scheduleSyncOthers(self, params, mode)` |
| 152 | `syncOthers(self)` |
| 166 | `getPendingSyncCount(self)` |
| 169 | `_applyPendingSyncToPanel(self, panelId)` |
| 174 | `flushEventLog(self)` |
| 191 | `_pollMouseAndKeyboardEvents(self)` |
| 260 | `_emit(self, action, panelInfo, sender, appData, log)` |
| 287 | `_emitKeyEvent(self, action, keyCode)` |
| 309 | `_nextEventId(self)` |
| 313 | `_printEvent(self, event, fields, formatted)` |
| 325 | `_getRegisteredPanelInfo(self, panelId)` |
| 330 | `_fetchPanelHoverInfo(self, panelId)` |
| 347 | `_panActionFromDelta(self, prefix)` |
| 355 | `_getMouseDragDelta(self)` |
| 363 | `_getZoomScope(self, panelInfo)` |
| 366 | `_getRectRegion(self, panelInfo)` |
| 386 | `_getHoveredRegion(self, panelInfo)` |
| 389 | `_getPanelUnderMouse(self)` |

<a id="py27"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/leftMenuPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/leftMenuPanel.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### LeftMenuPanel · L4

| Satır | İşlev veya metot |
|---|---|
| 7 | `__init__(self)` |
| 23 | `setPanelManager(self, manager)` |
| 24 | `setPoolDataManager(self, manager)` |
| 25 | `setAddPoolItemCallback(self, callback)` |
| 26 | `build(self, x, y, width, height, onClose)` |
| 29 | `refresh(self)` |
| 30 | `buildTree(self)` |
| 31 | `sync(self)` |
| 32 | `setDockWindow(self, dockWindow)` |
| 33 | `isVisible(self)` |
| 34 | `toggle(self)` |
| 37 | `show(self)` |
| 40 | `hide(self)` |
| 43 | `setGeometry(self, x, y, width, height)` |
| 45 | `renderDockContent(self)` |
| 50 | `_renderContents(self)` |
| 72 | `render(self)` |
| 92 | `_renderPanelNode(self, panel)` |
| 120 | `_setAllTreeNodesOpen(self, opened)` |
| 126 | `_applyTreeNodeInitialState(self, nodeKey, defaultOpened)` |
| 135 | `_renderAddPanelDialog(self)` |
| 155 | `_renderAddPoolDialog(self)` |

<a id="py28"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/measurePanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/measurePanel.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### MeasurePanel · L4

| Satır | İşlev veya metot |
|---|---|
| 11 | `__init__(self, measureTool)` |
| 18 | `setDockWindow(self, dockWindow)` |
| 21 | `getVisible(self)` |
| 24 | `setVisible(self, visible)` |
| 30 | `toggle(self)` |
| 33 | `show(self)` |
| 36 | `hide(self)` |
| 39 | `bringToFront(self)` |
| 44 | `setPctChangePanel(self, panel)` |
| 50 | `handleKeyboard(self)` |
| 61 | `renderDockContent(self)` |
| 64 | `_renderContents(self)` |
| 75 | `render(self)` |

<a id="py29"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/menuBar.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/menuBar.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### MenuBar · L4

| Satır | İşlev veya metot |
|---|---|
| 7 | `__init__(self)` |
| 12 | `set_callback(self, **callbacks)` |
| 15 | `_call(self, name, *args)` |
| 20 | `render(self)` |
| 89 | `build(self)` |

<a id="py30"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/metricGrid.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/metricGrid.py)

Modül düzeyinde içe aktarılanlar — `json`, `math`, `pathlib`, `imgui_bundle`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 11 | `attachConfiguredMetricGrid(pm, defaultPanel, getMetric, bundleConfig)` |
| 57 | `attachMetricGrid(pm, panel, cells, inline, cellWidth)` |

<a id="py31"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/panel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/panel.py)

Modül düzeyinde içe aktarılanlar — `.panelData`


### Panel · L4

| Satır | İşlev veya metot |
|---|---|
| 17 | `__init__(self, panelId, name, caption, parent, alignment)` |
| 42 | `addData(self, dataId, name, dataType, xs, ys, timestamps, intraday, color)` |
| 67 | `deleteData(self, dataId)` |
| 70 | `deleteAllData(self)` |
| 73 | `getData(self, dataId)` |
| 77 | `getDataId(self, name)` |
| 82 | `findData(self, key)` |
| 88 | `removeData(self, dataId)` |
| 92 | `getAllData(self)` |
| 95 | `iterateAllData(self)` |
| 99 | `hideData(self, dataId)` |
| 104 | `showData(self, dataId)` |
| 109 | `hideAllData(self)` |
| 113 | `showAllData(self)` |
| 118 | `_findDataIndex(self, dataId)` |
| 124 | `swapDataUp(self, dataId)` |
| 132 | `swapDataDown(self, dataId)` |
| 139 | `resetDataOrder(self)` |
| 147 | `_addLevel(self, value, vertical, color, thickness, label)` |
| 153 | `addHline(self, y, color, thickness, label)` |
| 157 | `addVline(self, x, color, thickness, label)` |
| 161 | `deleteAllLevels(self)` |
| 164 | `setCandleData(self, source, opens, highs, lows, closes, volumes, sizes, dateTime, name, dataId, intraday)` |
| 187 | `setHeight(self, h)` |
| 190 | `setWidth(self, w)` |
| 193 | `setVisible(self, v)` |
| 196 | `setName(self, name)` |
| 199 | `setCaption(self, caption)` |
| 202 | `setYLabel(self, label)` |
| 208 | `setParent(self, parent)` |
| 211 | `setId(self, panelId)` |
| 214 | `setYSync(self, mode, syncId, fixedRange)` |
| 223 | `setYSyncId(self, syncId)` |
| 228 | `setInfoFields(self, fields)` |
| 241 | `clearInfoFields(self)` |
| 244 | `getInfoFields(self)` |
| 247 | `setInfoPanelVisible(self, visible)` |
| 254 | `getInfoPanelVisible(self)` |
| 257 | `setCrossHairVisible(self, visible)` |
| 263 | `getCrossHairVisible(self)` |
| 266 | `getId(self)` |
| 267 | `getName(self)` |
| 268 | `getCaption(self)` |
| 269 | `getYLabel(self)` |
| 270 | `getParent(self)` |
| 271 | `getAlignment(self)` |
| 272 | `getX(self)` |
| 273 | `getY(self)` |
| 274 | `getWidth(self)` |
| 275 | `getHeight(self)` |
| 276 | `getVisible(self)` |
| 279 | `draw(self)` |
| 284 | `drawData(self)` |
| 290 | `sync(self)` |
| 296 | `render(self)` |

<a id="py32"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/panelData.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/panelData.py)

Modül düzeyinde içe aktarılanlar — `numpy`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 204 | `_decimateOhlc(xs, opens, highs, lows, closes, maxPoints)` |
| 240 | `_decimateStride(xs, ys, maxPoints)` |
| 277 | `makeCandlePanelData(source, opens, highs, lows, closes, volumes, sizes, dateTime, name, dataId, intraday)` |

### PanelData · L4

| Satır | İşlev veya metot |
|---|---|
| 8 | `__init__(self, dataId, name, dataType, xs, ys, color)` |
| 46 | `updateStats(self)` |
| 60 | `setVisible(self, v)` |
| 63 | `setParent(self, panel)` |
| 68 | `getParent(self)` |
| 72 | `setOhlc(self, openData, highData, lowData, closeData)` |
| 79 | `setVolume(self, volumeData)` |
| 82 | `setSize(self, sizeData)` |
| 85 | `setOpenInterest(self, oiData)` |
| 88 | `setTradeCount(self, tcData)` |
| 91 | `setFullData(self)` |
| 109 | `setTimestamps(self, dateTime, date, time, epochTime)` |
| 118 | `getLodSlice(self, xMin, xMax, maxPoints)` |
| 179 | `getLodXY(self, xMin, xMax, maxPoints)` |

<a id="py33"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/panelManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/panelManager.py)

Modül düzeyinde içe aktarılanlar — `math`, `time`, `numpy`, `imgui_bundle`, `.panel`


### PanelManager · L76

| Satır | İşlev veya metot |
|---|---|
| 84 | `__init__(self)` |
| 159 | `setInteractionManager(self, interactionManager)` |
| 162 | `setTradeSignalRenderer(self, tradeSignalRenderer)` |
| 171 | `getPanelHoverInfo(self, panelId)` |
| 194 | `setPoolDropHandler(self, handler)` |
| 199 | `addPanelDrawHook(self, panelId, callback)` |
| 209 | `removePanelDrawHooks(self, panelId)` |
| 212 | `setRangeMeasureTool(self, tool)` |
| 218 | `getRangeMeasureTool(self)` |
| 221 | `setSeparatorInfo(self, mode, starts, color, weight, maxVisible)` |
| 232 | `getSeparatorInfo(self)` |
| 235 | `_drawSeparatorsInline(self, panelId)` |
| 251 | `isAnyPlotHovered(self)` |
| 256 | `createPanel(self, name, caption, parent, alignment)` |
| 261 | `addPanel(self, panel)` |
| 270 | `getPanel(self, panelId)` |
| 273 | `getPanelId(self, name)` |
| 277 | `findPanel(self, key)` |
| 282 | `deletePanel(self, panelId)` |
| 308 | `removePanel(self, panelId)` |
| 311 | `getAllPanels(self)` |
| 314 | `iterateAllPanels(self)` |
| 330 | `deleteAllPanels(self)` |
| 364 | `_deletePanelUi(self, panelId)` |
| 368 | `getPanelOrder(self)` |
| 371 | `swapPanelUp(self, panelId)` |
| 381 | `swapPanelDown(self, panelId)` |
| 391 | `applyPanelOrder(self)` |
| 397 | `resetPanelOrder(self)` |
| 402 | `setContainer(self, tag)` |
| 410 | `getContainer(self)` |
| 413 | `setShowCaptions(self, visible)` |
| 416 | `detachPanel(self, panelId)` |
| 423 | `attachPanel(self, panelId)` |
| 428 | `isPanelDetached(self, panelId)` |
| 438 | `addPoolItemToPanel(self, panelId, poolItem)` |
| 466 | `_handlePoolDrop(self, panelId)` |
| 483 | `_nextDataId(self, panel)` |
| 487 | `_uniqueDataName(self, panel, baseName)` |
| 498 | `drawPanel(self, panelId)` |
| 509 | `drawPanelData(self, panelId)` |
| 526 | `_drawCandleBar(self, x, o, h, l, c, color_bull, color_bear, label, weight)` |
| 551 | `_drawCandleSeries(self, panelId, d, xMin, xMax, colorBull, colorBear, denseStates, colorBySignal, showLegend)` |
| 598 | `_drawLineOrBarSeries(self, panelId, d, xMin, xMax)` |
| 623 | `_colorTuple(self, color)` |
| 630 | `_drawLevels(self, panelId, panel)` |
| 647 | `updateLod(self)` |
| 657 | `_getFixedYRange(self, panel)` |
| 662 | `_fullXRangeForPanel(self, panel)` |
| 675 | `_isFiniteNumber(self, value)` |
| 681 | `_visibleYRangeForData(self, data, xMin, xMax)` |
| 713 | `_visibleYRangeForDataSlow(self, data, xMin, xMax)` |
| 744 | `_visibleYRangeForPanel(self, panelId, xLimits)` |
| 767 | `_setAxisOverride(self, panelId, axis, vMin, vMax, sticky)` |
| 778 | `_setAxisAutoFit(self, panelId, axis)` |
| 782 | `_applyAxisPadding(self, panelId, panel, xMarginRatio, yMarginRatio)` |
| 812 | `adjustYAxis(self, panelId, yMarginRatio, xLimits)` |
| 834 | `adjustAllYAxes(self, yMarginRatio)` |
| 843 | `adjustAllYAxesForXRange(self, xMin, xMax, yMarginRatio)` |
| 858 | `resetPanelView(self, panelId, xMarginRatio, yMarginRatio)` |
| 866 | `resetAllPanelViews(self, xMarginRatio, yMarginRatio)` |
| 876 | `_panStepDelta(self, mode, step, span)` |
| 886 | `panPanel(self, panelId, direction, mode, step)` |
| 924 | `_zoomAxisLimits(self, panelId, axis, scale, clampRange)` |
| 952 | `zoomPanel(self, panelId, axes, direction, ratio)` |
| 981 | `setPanelAxisLimits(self, panelId, xLimits, yLimits)` |
| 996 | `panToFraction(self, panelId, fraction, liveOnly)` |
| 1018 | `zoomToFractionRange(self, panelId, startFraction, endFraction, liveOnly)` |
| 1040 | `unlockXAxis(self, panelId)` |
| 1053 | `setFitToScreenBarWidth(self, normal, wide, ultra)` |
| 1065 | `getPanelDataCount(self, panelId)` |
| 1077 | `_plotPixelWidth(self, panelId)` |
| 1083 | `applyViewMode(self, panelId, mode, n, n2)` |
| 1131 | `applyViewModeToAllPanels(self, mode, n, n2)` |
| 1140 | `setDefaultViewMode(self, mode, n, n2)` |
| 1145 | `_maybeApplyDefaultViewOnLoad(self, panelId)` |
| 1154 | `readPanelPlotParams(self, panelId, plotId)` |
| 1169 | `getLastReadPlotParams(self)` |
| 1172 | `isPanelReadyForSourceParams(self, panelId)` |
| 1178 | `applySourceParamsToPanel(self, panelId, params, yMarginRatio)` |
| 1194 | `applySourceXAxisToPanel(self, panelId, params)` |
| 1209 | `getXAxisLimits(self, panelId)` |
| 1213 | `getYAxisLimits(self, panelId)` |
| 1217 | `getFullXRange(self, panelId)` |
| 1224 | `getOverviewSeries(self, panelId)` |
| 1245 | `setXAxisMode(self, mode, dateTimeFormat)` |
| 1252 | `setDebugAxisTicks(self, enabled)` |
| 1255 | `getXAxisMode(self)` |
| 1258 | `getXAxisDateTimeFormat(self)` |
| 1261 | `_pickTimestampData(self, panel)` |
| 1267 | `_buildDatetimeTicks(self, panelId, data, xMin, xMax, n)` |
| 1302 | `_fmtHasDateToken(self, fmt)` |
| 1305 | `_dayBoundaryIndices(self, data, left, right, n)` |
| 1320 | `_chooseTickStep(self, panelId, barsInRange, data, fmt)` |
| 1327 | `_maxTicksForWidth(self, panelId, data, fmt)` |
| 1333 | `_plotWidthPx(self, panelId)` |
| 1339 | `_estimateLabelPixelWidth(self, data, fmt)` |
| 1345 | `_estimateYAxisLabelWidth(self, panel)` |
| 1366 | `updateXAxisTicks(self, panelId)` |
| 1375 | `hidePanel(self, panelId)` |
| 1381 | `showPanel(self, panelId)` |
| 1387 | `hideAllPanels(self)` |
| 1391 | `showAllPanels(self)` |
| 1395 | `collapseAllPanels(self)` |
| 1400 | `expandAllPanels(self)` |
| 1405 | `collapsePanel(self, panelId)` |
| 1412 | `expandPanel(self, panelId)` |
| 1424 | `_findOhlcPanelId(self)` |
| 1436 | `maximizePanel(self, panelId)` |
| 1472 | `restoreMaximizedPanel(self)` |
| 1503 | `isPanelMaximized(self, panelId)` |
| 1506 | `minimizePanel(self, panelId)` |
| 1524 | `restoreMinimizedPanel(self, panelId)` |
| 1538 | `isPanelMinimized(self, panelId)` |
| 1542 | `setInfoPanelMode(self, mode)` |
| 1548 | `getInfoPanelMode(self)` |
| 1551 | `setInfoPanelsVisible(self, visible)` |
| 1554 | `setActiveInfoPanel(self, panelId)` |
| 1557 | `setInfoSharedIndex(self, index)` |
| 1562 | `_shouldShowInfoPanel(self, panelId, hoveredPanelId)` |
| 1575 | `_resolveInfoIndex(self, panelId, data, hoveredPanelId, hoveredIndex)` |
| 1587 | `_clampInfoIndex(self, data, idx)` |
| 1593 | `_pickInfoSourceData(self, panel)` |
| 1602 | `_infoDataLen(self, d)` |
| 1619 | `_valueAtIndex(self, d, idx)` |
| 1634 | `_buildHoverLabel(self, panel, d, idx)` |
| 1773 | `setCrossHairMode(self, mode)` |
| 1779 | `getCrossHairMode(self)` |
| 1782 | `setCrossHairPersist(self, persist)` |
| 1785 | `getCrossHairPersist(self)` |
| 1788 | `getCrossHairLastPos(self)` |
| 1792 | `setActiveUpdateMode(self, mode)` |
| 1798 | `getActiveUpdateMode(self)` |
| 1801 | `getActivePanelId(self)` |
| 1807 | `sync(self)` |
| 1812 | `render(self)` |
| 1872 | `_renderPanelFrame(self, panelId, panel, detached)` |
| 2052 | `_renderPanelHeader(self, panelId, panel, detached)` |
| 2120 | `_applyAxisOverrideForFrame(self, panelId, axis, axisEnum)` |
| 2129 | `_applyDatetimeTicksForFrame(self, panelId, panel, xMin, xMax)` |
| 2149 | `_drawCrossHairInline(self, panelId)` |
| 2169 | `_drawOverlayTextInline(self, panelId, panel)` |

<a id="py34"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/panelManagerWindow.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/panelManagerWindow.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### PanelManagerWindow · L4

| Satır | İşlev veya metot |
|---|---|
| 7 | `__init__(self)` |
| 23 | `setPanelManager(self, manager)` |
| 24 | `build(self, x, y, width, height, onClose)` |
| 26 | `setDockWindow(self, dockWindow)` |
| 27 | `isVisible(self)` |
| 28 | `getVisible(self)` |
| 29 | `setVisible(self, visible)` |
| 32 | `toggle(self)` |
| 33 | `show(self)` |
| 34 | `hide(self)` |
| 35 | `refresh(self)` |
| 36 | `sync(self)` |
| 37 | `setGeometry(self, x, y, width, height)` |
| 40 | `render(self)` |
| 55 | `renderDockContent(self)` |
| 59 | `_renderContents(self)` |
| 89 | `_renderData(self, panel)` |
| 105 | `_renderView(self, panelId)` |

<a id="py35"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/panelManagerWindow2.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/panelManagerWindow2.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### PanelManagerWindow2 · L4

| Satır | İşlev veya metot |
|---|---|
| 22 | `__init__(self)` |
| 42 | `setPanelManager(self, manager)` |
| 45 | `build(self, x, y, width, height, onClose)` |
| 49 | `setDockWindow(self, dockWindow)` |
| 52 | `isVisible(self)` |
| 55 | `getVisible(self)` |
| 58 | `setVisible(self, visible)` |
| 64 | `toggle(self)` |
| 67 | `show(self)` |
| 70 | `hide(self)` |
| 73 | `refresh(self)` |
| 76 | `sync(self)` |
| 79 | `render(self)` |
| 96 | `renderDockContent(self)` |
| 100 | `_selectedPanel(self, panels)` |
| 107 | `_renderContents(self)` |
| 133 | `_renderPanelList(self, panels, panel, width)` |
| 164 | `_renderPanelVisibility(self, panels, width)` |
| 188 | `_renderPanelOrder(self, panels, panel, width)` |
| 214 | `_renderData(self, panel)` |
| 252 | `_renderGlobalActions(self)` |
| 262 | `_renderViewAndPan(self, panel)` |

<a id="py36"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/pctChangePanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/pctChangePanel.py)

Modül düzeyinde içe aktarılanlar — `numpy`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 4 | `attachPctChangeUpdater(pm, panel, dataId, ohlcPanel, swingController)` |
| 52 | `_pctChangeMeasureSegment(arr, closeArr, startIndex, endIndex)` |
| 74 | `_pctChangeSeparatorSegments(pm, arr, closeArr)` |
| 97 | `_clearPctChangeData(data)` |
| 107 | `_applyPctChangeData(data, xs, pct, timestamps, isIntraday)` |

<a id="py37"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/poolDataManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/poolDataManager.py)

Modül düzeyinde içe aktarılanlar — `dataclasses`, `itertools`, `.panelData`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 151 | `_copySeq(seq)` |
| 160 | `_fullOrCurrent(fullSeq, currentSeq)` |
| 164 | `clonePanelData(source, dataId, name)` |

### PoolItem · L8


### PoolDataManager · L17

| Satır | İşlev veya metot |
|---|---|
| 22 | `__init__(self)` |
| 27 | `clear(self)` |
| 31 | `replaceFromPanels(self, panels, symbol)` |
| 47 | `getAllItems(self)` |
| 50 | `iterateAllItems(self)` |
| 54 | `getItem(self, itemId)` |
| 57 | `_match(self, item, label, symbol, group)` |
| 62 | `findItem(self, label, symbol, group)` |
| 71 | `findAllItems(self, label, symbol, group)` |
| 77 | `searchItems(self, text, symbol, group)` |
| 86 | `removeItem(self, itemId)` |
| 93 | `removeGroup(self, symbol, group)` |
| 101 | `removeSymbol(self, symbol)` |
| 108 | `addItem(self, label, group, data, key, symbol)` |
| 129 | `_dedupeKey(self, key)` |
| 139 | `_dedupeIdentity(self, label, group, symbol, keepKey)` |

<a id="py38"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/poolPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/poolPanel.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`


### PoolPanel · L4

| Satır | İşlev veya metot |
|---|---|
| 29 | `__init__(self)` |
| 39 | `setPoolDataManager(self, poolDataManager)` |
| 42 | `build(self, x, y, width, height, onClose)` |
| 52 | `refresh(self)` |
| 73 | `renderDockContent(self)` |
| 79 | `render(self)` |
| 101 | `_renderTree(self)` |
| 118 | `_renderDragItem(self, item)` |
| 127 | `resolveDragData(self, dragId)` |
| 138 | `setDockWindow(self, dockWindow)` |
| 141 | `isVisible(self)` |
| 144 | `getVisible(self)` |
| 147 | `setVisible(self, visible)` |
| 151 | `toggle(self)` |
| 154 | `show(self)` |
| 157 | `hide(self)` |
| 160 | `setGeometry(self, x, y, width, height)` |

<a id="py39"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/rangeMeasureTool.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/rangeMeasureTool.py)

Modül düzeyinde içe aktarılanlar — `csv`, `os`, `datetime`, `numpy`, `imgui_bundle`


### RangeMeasureTool · L9

| Satır | İşlev veya metot |
|---|---|
| 44 | `__init__(self, panelManager)` |
| 60 | `addEnabledListener(self, callback)` |
| 64 | `setEnabled(self, enabled)` |
| 82 | `toggle(self)` |
| 85 | `setSuspended(self, suspended)` |
| 91 | `clear(self)` |
| 101 | `reset(self)` |
| 106 | `selectBar(self, index, panelId)` |
| 122 | `getEffectiveEndIndex(self)` |
| 126 | `handleKeyboard(self)` |
| 137 | `drawInPlot(self, panelId)` |
| 148 | `handlePlotClick(self, panelId, index, clicked)` |
| 162 | `_validateMarkerInput(self, value, label)` |
| 171 | `_setMarkerAFromInput(self)` |
| 184 | `_setMarkerBFromInput(self)` |
| 196 | `_applyMarkerInputs(self)` |
| 209 | `_array(data, name)` |
| 215 | `_positionOf(self, data, index)` |
| 229 | `_valueAt(self, data, index, field)` |
| 243 | `_timestampAt(self, data, index)` |
| 250 | `_iterPanels(self)` |
| 256 | `_totalBars(self)` |
| 265 | `pickPriceData(self)` |
| 285 | `computeMetrics(self, data)` |
| 329 | `rangeStats(xs, highs, lows, closes, timestamps, startPos, endPos, startValue, difference)` |
| 390 | `toDatetime(value)` |
| 421 | `elapsedSeconds(startValue, endValue)` |
| 433 | `formatDuration(seconds)` |
| 444 | `formatTime(value)` |
| 455 | `metricsRows(metrics)` |
| 517 | `formatMetricsText(metrics)` |
| 527 | `_csvRow(metrics, stamp, source, bundleName)` |
| 553 | `saveMeasurement(self, metrics, source)` |
| 602 | `renderMetrics(metrics, tableId)` |
| 654 | `_helpTooltip(label)` |
| 667 | `_renderHelpSection(tableId, labels)` |
| 690 | `renderMeasurementSection(self, compact)` |

<a id="py40"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/rangeSliderBar.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/rangeSliderBar.py)

Modül düzeyinde içe aktarılanlar — `numpy`, `imgui_bundle`


### RangeSliderBar · L5

| Satır | İşlev veya metot |
|---|---|
| 33 | `__init__(self)` |
| 43 | `setPanelManager(self, panelManager)` |
| 46 | `setViewChangeCallback(self, callback)` |
| 49 | `_notifyViewChanged(self, panelId, xLimits)` |
| 53 | `build(self, parentTag)` |
| 61 | `setSliderVisible(self, visible)` |
| 64 | `setScrollbarVisible(self, visible)` |
| 67 | `getSliderVisible(self)` |
| 70 | `getScrollbarVisible(self)` |
| 73 | `getSourcePanelId(self)` |
| 88 | `sync(self)` |
| 94 | `syncScrollToView(self, panelId)` |
| 105 | `syncSliderToView(self, panelId)` |
| 112 | `render(self)` |
| 140 | `_fractionsFromLimits(self, dataRange, xLimits)` |
| 154 | `_renderOverview(self, pm, panelId, dataRange, xLimits)` |
| 206 | `_toFractionSeries(self, xs, ys)` |
| 223 | `_renderScrollbar(self, pm, panelId, barCount, dataRange, xLimits)` |

<a id="py41"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/report2Window.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/report2Window.py)

Modül düzeyinde içe aktarılanlar — `os`, `re`, `imgui_bundle`, `.reportsWindow`, `.reportConfig`, `.reportTableView`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 13 | `statisticsGroup(key)` |
| 51 | `parseStatistics(content)` |

### Report2Window · L62

Taban — `ReportsWindow`

| Satır | İşlev veya metot |
|---|---|
| 65 | `__init__(self, guiManager)` |
| 76 | `_loadIndex(self, bundlePath)` |
| 93 | `_loadSelected(self)` |
| 99 | `_moveGroup(self, name, destination)` |
| 106 | `_openConfigFolder(self)` |
| 113 | `_renderCustomSettings(self)` |
| 130 | `_renderContents(self)` |
| 143 | `_renderStatistics(self)` |

<a id="py42"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/reportConfig.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/reportConfig.py)

Modül düzeyinde içe aktarılanlar — `json`, `pathlib`


### ReportConfig · L11

| Satır | İşlev veya metot |
|---|---|
| 12 | `__init__(self, path)` |
| 19 | `load(self)` |
| 32 | `_validate(data)` |
| 65 | `save(self)` |
| 78 | `sync(self, groups, legacyOrder)` |
| 101 | `rows(self, groups, query)` |

<a id="py43"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/reportTableData.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/reportTableData.py)

Modül düzeyinde içe aktarılanlar — `array`, `concurrent.futures`, `pathlib`, `threading`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 9 | `splitRow(line)` |
| 13 | `readHeader(path)` |
| 25 | `scanReport(path, headers, start, filters, sort, cancel)` |

### PagedReportData · L73

| Satır | İşlev veya metot |
|---|---|
| 77 | `__init__(self)` |
| 91 | `busy(self)` |
| 94 | `open(self, path)` |
| 109 | `apply(self, filters, sort)` |
| 119 | `poll(self)` |
| 131 | `readPage(self, page)` |

<a id="py44"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/reportTableView.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/reportTableView.py)

Modül düzeyinde içe aktarılanlar — `datetime`, `imgui_bundle`, `.reportTableData`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 10 | `columnGroup(name)` |

### ReportTableView · L26

| Satır | İşlev veya metot |
|---|---|
| 27 | `__init__(self, config, performance)` |
| 40 | `setPath(self, path)` |
| 47 | `_settings(self)` |
| 51 | `_syncColumns(self)` |
| 61 | `_apply(self)` |
| 79 | `_visibleColumns(self)` |
| 87 | `render(self)` |
| 150 | `_renderColumnSettings(self)` |
| 170 | `_renderTable(self)` |
| 200 | `_renderDetails(self)` |

<a id="py45"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/reportsWindow.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/reportsWindow.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `time`, `imgui_bundle`


### ReportsWindow · L8

| Satır | İşlev veya metot |
|---|---|
| 14 | `__init__(self, guiManager)` |
| 29 | `setDockWindow(self, dockWindow)` |
| 32 | `getVisible(self)` |
| 35 | `setVisible(self, visible)` |
| 41 | `toggle(self)` |
| 44 | `show(self)` |
| 47 | `hide(self)` |
| 55 | `_indexPathFor(bundlePath)` |
| 62 | `_fileStamp(path)` |
| 71 | `_syncBundle(self)` |
| 88 | `_reloadIndex(self, bundlePath)` |
| 95 | `_loadIndex(self, bundlePath)` |
| 120 | `_entryValue(self, entry, name, default)` |
| 123 | `_loadSelected(self)` |
| 144 | `renderDockContent(self)` |
| 148 | `_renderContents(self)` |
| 186 | `render(self)` |

<a id="py46"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/runtimeCommandManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/runtimeCommandManager.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `shutil`


### RuntimeCommandManager · L6

| Satır | İşlev veya metot |
|---|---|
| 15 | `__init__(self, gm)` |
| 36 | `processPendingCommands(self)` |
| 40 | `_listPendingCommandFiles(self)` |
| 45 | `_processCommandFile(self, fileName)` |
| 87 | `_moveTo(self, path, targetDir, fileName)` |
| 98 | `_handleLoadBundle(self, command)` |
| 116 | `_handleClearPanel(self, command)` |
| 132 | `_handleClearAllPanels(self, command)` |
| 141 | `_handleReloadCurrent(self, command)` |
| 147 | `_handleAddSeriesFromBundle(self, command)` |
| 199 | `_handleOpenScript(self, command)` |
| 206 | `_handleShutdown(self, command)` |

<a id="py47"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/scriptRunner.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/scriptRunner.py)

Modül düzeyinde içe aktarılanlar — `os`, `traceback`, `imgui_bundle`


### NullPool · L7

| Satır | İşlev veya metot |
|---|---|
| 10 | `clear(self)` |
| 13 | `addItem(self, *args, **kwargs)` |

### ScriptRunner · L17

| Satır | İşlev veya metot |
|---|---|
| 45 | `__init__(self, scriptsDir)` |
| 64 | `setGlobals(self, **kwargs)` |
| 69 | `set_globals(self, **kwargs)` |
| 71 | `namespace(self)` |
| 72 | `setDockWindow(self, dockWindow)` |
| 73 | `isVisible(self)` |
| 74 | `is_visible(self)` |
| 75 | `show(self)` |
| 78 | `hide(self)` |
| 81 | `toggle(self)` |
| 84 | `set_on_run_complete(self, callback)` |
| 85 | `set_on_open_console(self, callback)` |
| 86 | `set_geometry(self, x, y, width, height)` |
| 87 | `setGeometry(self, x, y, width, height)` |
| 88 | `build(self, x, y, width, height, onClose)` |
| 91 | `runScriptFile(self, fileName)` |
| 102 | `openScriptFile(self, fileName, run)` |
| 120 | `setVisible(self, visible)` |
| 124 | `getVisible(self)` |
| 127 | `renderDockContent(self)` |
| 132 | `setOnRunComplete(self, callback)` |
| 139 | `_readFile(self, path)` |
| 153 | `_saveTo(self, path)` |
| 165 | `runEditorText(self)` |
| 185 | `render(self)` |
| 204 | `_renderMainWindowContents(self)` |
| 242 | `_pollMainDialogs(self)` |
| 258 | `_openExternalScriptWindow(self)` |
| 276 | `_renderExternalWindows(self)` |
| 293 | `_renderExternalWindowContents(self, windowId, state)` |
| 322 | `_pollExternalDialogs(self, windowId, state)` |
| 338 | `_runExternalWindow(self, windowId)` |
| 357 | `_saveExternalWindow(self, windowId, path)` |

<a id="py48"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/swingAnnotationController.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/swingAnnotationController.py)

Modül düzeyinde içe aktarılanlar — `imgui_bundle`, `datetime`, `.swingAnnotationStore`, `.rangeMeasureTool`


### SwingAnnotationController · L8

| Satır | İşlev veya metot |
|---|---|
| 11 | `__init__(self, panelManager)` |
| 44 | `setDockWindow(self, dockWindow)` |
| 49 | `getVisible(self)` |
| 53 | `deactivate(self)` |
| 59 | `configure(self, view, panelId, totalBars, preparedData)` |
| 112 | `render(self)` |
| 144 | `renderDockContent(self)` |
| 150 | `_renderControls(self)` |
| 227 | `_renderRangeMeasurement(self)` |
| 267 | `_measureMetrics(self)` |
| 303 | `_copyMeasurement(self)` |
| 312 | `_saveMeasurement(self)` |
| 321 | `_clearMeasurement(self)` |
| 327 | `_selectMeasurementBar(self, index)` |
| 337 | `_renderSegmentSummary(self)` |
| 399 | `_formatDuration(seconds)` |
| 408 | `_handleKeyboard(self)` |
| 458 | `_drawAnnotationsAndHandleClick(self, pm, panelId, panel)` |
| 532 | `_addAnnotationAtHoveredBar(self, annotationType)` |
| 558 | `_deleteAnnotationAtHoveredBar(self)` |
| 573 | `_deleteAllAnnotations(self)` |
| 588 | `_undo(self)` |
| 611 | `_redo(self)` |
| 633 | `_applyWindow(self)` |
| 647 | `_clampWidth(self, value)` |
| 654 | `_lastStart(self)` |
| 657 | `_clampStart(self, value)` |
| 660 | `_syncPresetIndex(self)` |
| 664 | `_updateStatus(self)` |

<a id="py49"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/swingAnnotationStore.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/swingAnnotationStore.py)

Modül düzeyinde içe aktarılanlar — `csv`, `json`, `os`, `tempfile`, `datetime`


### SwingAnnotationStore · L8

| Satır | İşlev veya metot |
|---|---|
| 11 | `__init__(self, sessionConfig, data)` |
| 21 | `load(self)` |
| 46 | `record(self, action, index, annotation, windowStart, windowWidth)` |
| 63 | `saveSnapshots(self, annotations, windowStart, windowWidth)` |
| 79 | `_saveSegments(self, annotations)` |
| 104 | `calculateSegment(self, startIndex, start, endIndex, end)` |
| 140 | `saveState(self, windowStart, windowWidth, selectedIndex, annotationCount)` |
| 155 | `_readJson(self, name)` |
| 162 | `_atomicJson(self, name, value)` |
| 172 | `_atomicCsv(self, name, header, rows)` |
| 185 | `_elapsedSeconds(startValue, endValue)` |

<a id="py50"></a>
## src/DearImGuiBundleDataPlotter/src/plotting/tradeSignalRenderer.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/plotting/tradeSignalRenderer.py)

Modül düzeyinde içe aktarılanlar — `bisect`, `numpy`, `imgui_bundle`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 7 | `_toImVec4(color)` |

### TradeSignalRenderer · L13

| Satır | İşlev veya metot |
|---|---|
| 64 | `__init__(self, panelManager)` |
| 70 | `draw(self, panelId, dataId, signals, showSignals, showLevelLines, colorBars)` |
| 123 | `_getPanelData(self, panelId, dataId)` |
| 130 | `_computeRuns(self, signals, n)` |
| 152 | `isColorBarsActive(self, panelId, dataId)` |
| 161 | `getDenseStates(self, panelId, dataId)` |
| 172 | `getColorBySignal(self)` |
| 179 | `renderInPlot(self, panelId, dataId, xMin, xMax)` |
| 205 | `_drawSignalLetters(self, data, signals, eventIndices, loIdx, hiIdx)` |
| 231 | `_drawLevelLines(self, data, levelRuns, levelRunStarts, n, loIdx, hiIdx)` |
| 273 | `clearAll(self)` |
| 276 | `setOhlcVisible(self, panelId, dataId, visible)` |
| 283 | `toggleOhlcVisible(self, panelId, dataId)` |
| 286 | `setActiveOhlcVisible(self, visible)` |

<a id="py51"></a>
## src/DearImGuiBundleDataPlotter/src/trading/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/__init__.py)


<a id="py52"></a>
## src/DearImGuiBundleDataPlotter/src/trading/csharpBridge.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/csharpBridge.py)

Modül düzeyinde içe aktarılanlar — `os`, `sys`, `datetime`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 33 | `_ensure_loaded()` |
| 88 | `run_csharp_file(path, globals_obj)` |
| 108 | `read_data_from_file(path, csv_path, last_n)` |
| 136 | `_to_bridge_signal_codes(signals)` |
| 146 | `run_signal_script_from_file(path, net_data)` |
| 195 | `run_filter_script_from_file(path, net_data, raw_signals)` |
| 221 | `run_replay_from_file(path, net_data, signals, symbol_name, symbol_period, exit_rule, timing_window)` |
| 236 | `read_run_steps(path)` |
| 248 | `create_bundle_from_file(path, algo_trader, signal_indicators)` |
| 266 | `write_to_disk_from_file(path, algo_trader, progress_callback)` |
| 304 | `read_data(file_path, last_n)` |
| 337 | `run_signal_script(code, net_data)` |
| 394 | `to_ohlc_lists(net_data)` |
| 461 | `run_replay_simulation(net_data, signals, symbol_name, symbol_period)` |
| 489 | `get_replay_summary(algo_trader)` |
| 515 | `write_replay_to_disk(algo_trader, progress_callback)` |
| 557 | `get_logs_dir()` |
| 589 | `extract_trader_series(algo_trader)` |

<a id="py53"></a>
## src/DearImGuiBundleDataPlotter/src/trading/indicatorManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/indicatorManager.py)

Modül düzeyinde içe aktarılanlar — `.indicators`


### IndicatorManager · L4

| Satır | İşlev veya metot |
|---|---|
| 18 | `__init__(self, xs, opens, highs, lows, closes, volumes, sizes)` |
| 29 | `length(self)` |
| 32 | `sma(self, period)` |
| 36 | `ema(self, period)` |
| 40 | `rsi(self, period)` |
| 44 | `macd(self, fast, slow, signal)` |
| 48 | `stochastic(self, kPeriod, dPeriod)` |
| 53 | `momentum(self, period)` |

<a id="py54"></a>
## src/DearImGuiBundleDataPlotter/src/trading/indicators.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/indicators.py)


### Indicators · L1

| Satır | İşlev veya metot |
|---|---|
| 3 | `sma(data, period)` |
| 16 | `ema(data, period)` |
| 28 | `macd(data, fast, slow, signal)` |
| 39 | `rsi(data, period)` |
| 62 | `stochastic(high, low, close, kPeriod, dPeriod)` |
| 81 | `momentum(data, period)` |

<a id="py55"></a>
## src/DearImGuiBundleDataPlotter/src/trading/stockData.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/stockData.py)

Modül düzeyinde içe aktarılanlar — `datetime`


### StockData · L4

| Satır | İşlev veya metot |
|---|---|
| 5 | `__init__(self)` |
| 26 | `length(self)` |
| 30 | `date(self)` |
| 34 | `time(self)` |
| 38 | `epochTime(self)` |
| 42 | `epochDate(self)` |
| 46 | `dateTimeStr(self)` |
| 52 | `dateStr(self)` |
| 56 | `timeStr(self)` |
| 59 | `clear(self)` |
| 77 | `setDateTime(self, dateTimeList)` |
| 81 | `setDate(self, dateList, timeList)` |
| 89 | `setTime(self, timeList)` |
| 98 | `setEpochTime(self, epochList)` |

<a id="py56"></a>
## src/DearImGuiBundleDataPlotter/src/trading/stockDataReader.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/src/trading/stockDataReader.py)

Modül düzeyinde içe aktarılanlar — `datetime`, `enum`, `time`, `.stockData`, `.indicators`


### FilterMode · L8

Taban — `Enum`


### StockDataReaderException · L18

Taban — `Exception`


### StockDataReader · L22

| Satır | İşlev veya metot |
|---|---|
| 23 | `__init__(self)` |
| 30 | `data(self)` |
| 34 | `metaData(self)` |
| 38 | `elapsedMs(self)` |
| 41 | `clear(self)` |
| 46 | `readMetaData(self, filePath)` |
| 63 | `readData(self, filePath, mode, n1, n2, dt1, dt2)` |
| 106 | `readDataWithPandas(self, filePath, mode, n1, n2, dt1, dt2)` |
| 143 | `_applyFilterDataFrame(self, df, mode, n1, n2, dt1, dt2)` |
| 160 | `_applyFilter(self, rows, mode, n1, n2, dt1, dt2)` |
| 183 | `head(self, n)` |
| 195 | `tail(self, n)` |
| 208 | `calculateSma(self, period)` |
| 211 | `calculateEma(self, period)` |
| 214 | `calculateMacd(self, fast, slow, signal)` |
| 221 | `calculateRsi(self, period)` |
| 224 | `calculateStochastic(self, kPeriod, dPeriod)` |

<a id="py57"></a>
## src/DearImGuiBundleDataPlotter/tests/test_report_tables.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearImGuiBundleDataPlotter/tests/test_report_tables.py)

Modül düzeyinde içe aktarılanlar — `json`, `pathlib`, `sys`, `tempfile`, `unittest`, `threading`, `src.plotting.reportConfig`, `src.plotting.reportTableData`, `src.plotting.reportTableView`


### ReportTableTests · L15

Taban — `unittest.TestCase`

| Satır | İşlev veya metot |
|---|---|
| 16 | `setUp(self)` |
| 31 | `scan(self, filters, sort)` |
| 35 | `rows(self, offsets)` |
| 43 | `test_binary_offsets_and_numeric_sort(self)` |
| 48 | `test_filters_apply_to_entire_file(self)` |
| 58 | `test_inserted_percentage_column_does_not_shift_pnl_filter(self)` |
| 71 | `test_bounded_pages_and_reset(self)` |
| 88 | `test_cancel_and_bad_header(self)` |
| 96 | `test_custom_columns_preserve_statistics_config(self)` |
| 117 | `test_invalid_table_settings_do_not_overwrite_file(self)` |

<a id="py58"></a>
## src/DearPyGuiDataPlotter/main.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/main.py)

Modül düzeyinde içe aktarılanlar — `locale`, `subprocess`, `dearpygui.dearpygui`, `src.config.configManager`, `src.plotting.guiManager`


### App · L8

| Satır | İşlev veya metot |
|---|---|
| 9 | `__init__(self)` |
| 33 | `_setupFont(self)` |
| 52 | `run(self)` |

<a id="py59"></a>
## src/DearPyGuiDataPlotter/scripts/create_test_bundle.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/create_test_bundle.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `datetime`, `numpy`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 8 | `ema(values, period)` |
| 17 | `main()` |

<a id="py60"></a>
## src/DearPyGuiDataPlotter/scripts/default.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/default.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `sys`, `datetime`, `numpy`


### PreparedData · L42

| Satır | İşlev veya metot |
|---|---|
| 43 | `__init__(self)` |

### App · L60

| Satır | İşlev veya metot |
|---|---|
| 69 | `__init__(self)` |
| 80 | `run(self)` |
| 133 | `createTestBundle(self)` |
| 137 | `loadInputConfig(self)` |
| 148 | `_readJsonConfig(self, path)` |
| 157 | `resolveBundlePath(self, inputConfig)` |
| 166 | `resolveViewPath(self, inputConfig, bundlePath)` |
| 176 | `_resolvePath(self, path, baseDir)` |
| 194 | `loadViewDescription(self, viewPath)` |
| 201 | `defaultViewDescription(self)` |
| 210 | `_resetUi(self)` |
| 221 | `stage2LoadPreparedData(self, path)` |
| 249 | `_readMeta(self, bundle)` |
| 258 | `_readTimestamps(self, bundle, n)` |
| 269 | `_readIndicators(self, bundle, n)` |
| 279 | `_readSignals(self, bundle, n)` |
| 285 | `_readSignalSteps(self, bundle, signals, n)` |
| 300 | `_readSignalDetails(self, bundle, n)` |
| 316 | `_arrayToFloatList(self, arr)` |
| 319 | `stage3BuildPanels(self)` |
| 322 | `stage3BuildPanelsFromView(self, view)` |
| 343 | `_createPanelFromSpec(self, panelSpec)` |
| 362 | `stage3FillPanels(self)` |
| 399 | `_viewHasSeries(self)` |
| 402 | `stage3FillPanelsFromView(self)` |
| 465 | `_applyViewLevels(self, panel, panelSpec)` |
| 491 | `stage3FillPool(self)` |
| 508 | `stage3Draw(self)` |
| 527 | `stage3DrawEmptyPlots(self)` |
| 532 | `stage3DrawPanelDataOnly(self)` |

<a id="py61"></a>
## src/DearPyGuiDataPlotter/scripts/default_full_pipeline.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/default_full_pipeline.py)

Modül düzeyinde içe aktarılanlar — `math`, `os`


### App · L62

| Satır | İşlev veya metot |
|---|---|
| 67 | `__init__(self)` |
| 101 | `buildPanels(self)` |
| 130 | `quickReadData(self, market, symbol, period)` |
| 144 | `loadData(self)` |
| 171 | `hasData(self)` |
| 174 | `computeIndicators(self)` |
| 212 | `generateTradeSignalsRsi(self, rsiYs, level30, level70, warmup)` |
| 252 | `generateTradeSignalsMa(self, ema1Ys, ema2Ys, takeProfitPct, stopLossPct, useHighLow, warmup)` |
| 347 | `_tradeEntryDetail(self, signal, index, entryPrice, takeProfitPct, stopLossPct)` |
| 368 | `_tradeSkipDetail(self, candidateSignal, index, position, entryIndex, entryPrice, reason)` |
| 380 | `_tradeSkipReason(self, candidateSignal, index, position, entryIndex, entryPrice)` |
| 385 | `_tradeExitDetail(self, position, entryPrice, high, low, close, takeProfitPct, stopLossPct)` |
| 408 | `generateTradeSignalsEma(self, *args, **kwargs)` |
| 411 | `generateSignalSteps(self, signals)` |
| 428 | `fillPanels(self)` |
| 475 | `_makeLinePd(self, dataId, name, ys)` |
| 485 | `fillPool(self)` |
| 514 | `draw(self)` |
| 536 | `drawTradeSignals(self)` |
| 544 | `scheduleTradeSignals(self, delayFrames)` |
| 561 | `run(self)` |

<a id="py62"></a>
## src/DearPyGuiDataPlotter/scripts/default_full_pipeline_template.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/default_full_pipeline_template.py)

Modül düzeyinde içe aktarılanlar — `json`, `math`, `os`, `sys`, `datetime`, `numpy`


### PreparedData · L77

| Satır | İşlev veya metot |
|---|---|
| 78 | `__init__(self)` |

### FullPipelineTemplate · L95

| Satır | İşlev veya metot |
|---|---|
| 102 | `__init__(self)` |
| 132 | `run(self)` |
| 202 | `stage1LoadData(self)` |
| 220 | `hasData(self)` |
| 223 | `stage1ComputeIndicators(self)` |
| 257 | `stage1GenerateSignals(self)` |
| 268 | `stage1ExportBundle(self)` |
| 310 | `stage1WriteViewDescription(self)` |
| 315 | `buildViewDescription(self)` |
| 397 | `stage1WriteInputConfig(self)` |
| 405 | `stage2Stage3RunViewerTemplate(self)` |
| 416 | `stage3DrawDirectFromMemory(self)` |
| 437 | `buildPreparedDataInMemory(self)` |
| 461 | `_resetUi(self)` |
| 472 | `stage3BuildPanelsFromView(self, view)` |
| 494 | `stage3DrawEmptyPlots(self)` |
| 499 | `stage3FillPanelsFromView(self, view, data)` |
| 545 | `_applyViewLevels(self, panel, panelSpec, data)` |
| 571 | `stage3FillPoolFromPanels(self, data)` |
| 588 | `stage3DrawPanelDataOnly(self, view, data)` |
| 606 | `generateTradeSignalsEma(self, ema1Ys, ema2Ys, takeProfitPct, stopLossPct, useHighLow, warmup)` |
| 685 | `generateSignalSteps(self, signals)` |
| 698 | `_tradeEntryDetail(self, signal, index, entryPrice, takeProfitPct, stopLossPct)` |
| 718 | `_tradeSkipDetail(self, candidateSignal, index, position, entryIndex, entryPrice, reason)` |
| 730 | `_tradeExitDetail(self, position, entryPrice, high, low, close, takeProfitPct, stopLossPct)` |
| 758 | `_finite(self, value)` |
| 764 | `_timestampToIso(self, value)` |
| 769 | `_writeJson(self, path, data)` |
| 774 | `printSummary(self)` |

<a id="py63"></a>
## src/DearPyGuiDataPlotter/scripts/default_template.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/default_template.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `sys`, `datetime`, `numpy`


### PreparedData · L42

| Satır | İşlev veya metot |
|---|---|
| 43 | `__init__(self)` |

### App · L60

| Satır | İşlev veya metot |
|---|---|
| 69 | `__init__(self)` |
| 80 | `run(self)` |
| 129 | `createTestBundle(self)` |
| 133 | `loadInputConfig(self)` |
| 144 | `_readJsonConfig(self, path)` |
| 153 | `resolveBundlePath(self, inputConfig)` |
| 162 | `resolveViewPath(self, inputConfig, bundlePath)` |
| 172 | `_resolvePath(self, path, baseDir)` |
| 190 | `loadViewDescription(self, viewPath)` |
| 197 | `defaultViewDescription(self)` |
| 206 | `_resetUi(self)` |
| 217 | `stage2LoadPreparedData(self, path)` |
| 245 | `_readMeta(self, bundle)` |
| 254 | `_readTimestamps(self, bundle, n)` |
| 265 | `_readIndicators(self, bundle, n)` |
| 275 | `_readSignals(self, bundle, n)` |
| 281 | `_readSignalSteps(self, bundle, signals, n)` |
| 296 | `_readSignalDetails(self, bundle, n)` |
| 312 | `_arrayToFloatList(self, arr)` |
| 315 | `stage3BuildPanels(self)` |
| 318 | `stage3BuildPanelsFromView(self, view)` |
| 339 | `_createPanelFromSpec(self, panelSpec)` |
| 352 | `stage3FillPanels(self)` |
| 389 | `_viewHasSeries(self)` |
| 392 | `stage3FillPanelsFromView(self)` |
| 453 | `_applyViewLevels(self, panel, panelSpec)` |
| 479 | `stage3FillPool(self)` |
| 496 | `stage3Draw(self)` |
| 515 | `stage3DrawEmptyPlots(self)` |
| 520 | `stage3DrawPanelDataOnly(self)` |

<a id="py64"></a>
## src/DearPyGuiDataPlotter/scripts/external_window.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/external_window.py)

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 31 | `finite(value)` |
| 39 | `init()` |
| 50 | `compute()` |
| 59 | `draw()` |
| 75 | `getPreparedData()` |
| 83 | `indicatorNameAccepted(name)` |
| 90 | `getPrimitiveData(data)` |
| 113 | `getPrimitiveSeriesFromBundle(data)` |
| 134 | `getIndicatorSeriesFromBundle(data)` |
| 151 | `getSignalSeriesFromBundle(data)` |
| 165 | `computeCustomSeries(data)` |
| 177 | `assignSeriesToWindow(data)` |
| 187 | `panelHasAnyData(panel)` |
| 191 | `resolveSourcePanelId()` |
| 210 | `run()` |

<a id="py65"></a>
## src/DearPyGuiDataPlotter/scripts/open_indicator_window_silinecek.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/scripts/open_indicator_window_silinecek.py)

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 24 | `finite(value)` |
| 32 | `init()` |
| 42 | `compute()` |
| 51 | `draw()` |
| 67 | `getPreparedData()` |
| 75 | `indicatorNameAccepted(name)` |
| 82 | `getIndicatorSeriesFromBundle(data)` |
| 99 | `getSignalSeriesFromBundle(data)` |
| 113 | `computeCustomSeries(data)` |
| 125 | `assignSeriesToWindow(data)` |
| 134 | `panelHasAnyData(panel)` |
| 138 | `resolveSourcePanelId()` |
| 157 | `run()` |

<a id="py66"></a>
## src/DearPyGuiDataPlotter/src/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/__init__.py)


<a id="py67"></a>
## src/DearPyGuiDataPlotter/src/config/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/config/__init__.py)


<a id="py68"></a>
## src/DearPyGuiDataPlotter/src/config/configManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/config/configManager.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`


### ConfigManager · L5

| Satır | İşlev veya metot |
|---|---|
| 73 | `__init__(self)` |
| 79 | `load(self)` |
| 90 | `save(self)` |
| 95 | `get(self, key, default)` |
| 98 | `set(self, key, value)` |
| 101 | `_deepCopy(self, value)` |
| 104 | `_mergeMissingDefaults(self, target, defaults)` |

<a id="py69"></a>
## src/DearPyGuiDataPlotter/src/plotting/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/__init__.py)


<a id="py70"></a>
## src/DearPyGuiDataPlotter/src/plotting/consolePanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/consolePanel.py)

Modül düzeyinde içe aktarılanlar — `sys`, `dearpygui.dearpygui`


### ConsolePanel · L6

| Satır | İşlev veya metot |
|---|---|
| 25 | `__init__(self)` |
| 31 | `attachStdout(self)` |
| 35 | `build(self, x, y, width, height, onClose)` |
| 61 | `_onResize(self, sender, appData)` |
| 66 | `_onOutputDoubleClick(self, sender, appData)` |
| 70 | `_onAdd(self)` |
| 75 | `_onClose(self)` |
| 80 | `isVisible(self)` |
| 83 | `toggle(self)` |
| 88 | `show(self)` |
| 93 | `hide(self)` |
| 98 | `setGeometry(self, x, y, width, height)` |
| 106 | `write(self, text)` |
| 110 | `clear(self)` |
| 114 | `copy(self)` |
| 117 | `_refresh(self)` |
| 121 | `_wrappedText(self)` |
| 128 | `_wrapLine(self, line)` |

### _ConsoleTee · L147

| Satır | İşlev veya metot |
|---|---|
| 148 | `__init__(self, original, panel)` |
| 152 | `write(self, text)` |
| 156 | `flush(self)` |

<a id="py71"></a>
## src/DearPyGuiDataPlotter/src/plotting/dataManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/dataManager.py)

Modül düzeyinde içe aktarılanlar — `os`, `datetime`, `dearpygui.dearpygui`, `..trading.stockDataReader`


### DataManager · L9

| Satır | İşlev veya metot |
|---|---|
| 73 | `__init__(self)` |
| 103 | `build(self, x, y, width, height, onClose)` |
| 232 | `_onReadModeArrowKey(self, sender, appData, userData)` |
| 245 | `_onClose(self)` |
| 251 | `_onDirSelected(self, sender, appData)` |
| 255 | `_onScan(self)` |
| 294 | `_getSymbols(self, market)` |
| 305 | `_populateTree(self, market, filterText, period)` |
| 370 | `_resolveClickedNode(self, *cands)` |
| 391 | `_onTreeLeafClick(self, sender, appData)` |
| 413 | `_updateSymbolCombo(self, filterText)` |
| 434 | `_onMarketChanged(self)` |
| 447 | `_onSymbolChanged(self, sender, appData)` |
| 455 | `_onSymbolInput(self, sender, appData)` |
| 470 | `_onPeriodChanged(self)` |
| 478 | `_setPeriods(self, symbol)` |
| 490 | `_updatePathLabel(self)` |
| 502 | `_selectedFilePath(self)` |
| 527 | `_quickRead(self)` |
| 532 | `_quickSelectVipX0301Dk(self)` |
| 536 | `_quickSelectSymbol(self, market, symbol, period)` |
| 559 | `_onReadModeChanged(self, sender, appData, userData)` |
| 590 | `_saveModeValues(self, mode)` |
| 600 | `_restoreModeValues(self, mode)` |
| 609 | `_onClear(self)` |
| 627 | `_onRead(self)` |
| 640 | `_onReadMetadata(self)` |
| 649 | `_readMetadataFile(self, filePath)` |
| 677 | `_setMetadataText(self, text)` |
| 681 | `_applyMetadataDefaults(self, meta)` |
| 686 | `_seedReadModeInputs(self)` |
| 706 | `_metadataInt(self, meta, wantedKey)` |
| 717 | `_metadataDate(self, meta, start)` |
| 731 | `_selectedReadFilter(self)` |
| 752 | `_getIntValue(self, tag, default)` |
| 760 | `_parseDatetimeValue(self, tag)` |
| 782 | `_readFile(self, filePath)` |
| 822 | `hasReader(self)` |
| 826 | `getReader(self)` |
| 830 | `getSembolFullPath(self)` |
| 834 | `getSembolBaseDir(self)` |
| 838 | `getSembolMarket(self)` |
| 842 | `getSembolName(self)` |
| 846 | `getSembolFileName(self)` |
| 850 | `getSembolPeriyod(self)` |
| 854 | `getSembolDataCount(self)` |
| 858 | `getPeriod(self)` |
| 862 | `getSymbol(self)` |
| 866 | `isIntraday(self)` |
| 870 | `setReader(self, reader)` |
| 875 | `setSembolFullPath(self, path)` |
| 882 | `setSembolBaseDir(self, baseDir)` |
| 888 | `setSembolMarket(self, market)` |
| 893 | `setSembolName(self, name)` |
| 900 | `setSembolFileName(self, filename)` |
| 907 | `setSembolPeriyod(self, period)` |
| 913 | `_applySelectionPath(self)` |
| 924 | `readData(self, filePath)` |
| 935 | `getReadSource(self)` |
| 943 | `_decomposeFullPath(self, filePath)` |
| 962 | `isVisible(self)` |
| 965 | `toggle(self)` |
| 970 | `show(self)` |
| 975 | `hide(self)` |
| 980 | `setGeometry(self, x, y, width, height)` |

<a id="py72"></a>
## src/DearPyGuiDataPlotter/src/plotting/externalIndicatorWindowManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/externalIndicatorWindowManager.py)

Modül düzeyinde içe aktarılanlar — `math`, `bisect`, `dearpygui.dearpygui`


### ExternalIndicatorWindowManager · L7

| Satır | İşlev veya metot |
|---|---|
| 18 | `__init__(self, panelManager)` |
| 23 | `openDefaultIndicatorWindow(self, sourcePanelId)` |
| 38 | `openIndicatorWindow(self, sourcePanelId, series, title, followSource)` |
| 108 | `_normalizeSeries(self, series)` |
| 120 | `_onFollowChanged(self, sender, appData, userData)` |
| 135 | `_onUpdateSourceChanged(self, sender, appData, userData)` |
| 147 | `_onApplyToSource(self, sender, appData, userData)` |
| 159 | `_applyExternalXToSourceIfChanged(self, state)` |
| 175 | `_applyExternalXToSource(self, state, xLimits, forceFollowers)` |
| 194 | `_findWindowState(self, windowTag)` |
| 200 | `_resolveSourcePanelId(self, sourcePanelId)` |
| 218 | `render(self)` |
| 236 | `_syncDetachedWindow(self, state)` |
| 253 | `_unlockWindowAxes(self, state)` |
| 260 | `_pickDefaultSeries(self, panel)` |
| 274 | `_syncWindow(self, state, force)` |
| 297 | `_syncAxisOnly(self, state, xMin, xMax)` |
| 303 | `_updateStatusText(self, state, xMin, xMax)` |
| 308 | `_updateVisibleSeries(self, state, xMin, xMax)` |
| 315 | `_lodSeries(self, xs, ys, xMin, xMax)` |
| 328 | `_syncCrosshair(self, state)` |
| 350 | `_visibleYLimits(self, series, xMin, xMax)` |
| 365 | `_pickTimestamps(self, panel)` |
| 371 | `_pickIntraday(self, panel)` |
| 377 | `_updateXAxisTicks(self, state, xMin, xMax)` |
| 407 | `_buildDatetimeTicks(self, timestamps, isIntraday, xMin, xMax, plotTag)` |
| 439 | `_maxTicksForPlot(self, plotTag, timestamps, fmt)` |
| 454 | `_finite(self, value)` |

<a id="py73"></a>
## src/DearPyGuiDataPlotter/src/plotting/guiManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/guiManager.py)

Modül düzeyinde içe aktarılanlar — `time`, `dearpygui.dearpygui`, `.consolePanel`, `.dataManager`, `.externalIndicatorWindowManager`, `.interactionManager`, `.leftMenuPanel`, `.menuBar`, `.panel`, `.panelData`, `.panelManager`, `.panelManagerWindow`, `.poolDataManager`, `.poolPanel`, `.rangeSliderBar`, `.runtimeCommandManager`, `.scriptPanel`, `.tradeSignalRenderer`, `..trading.indicatorManager`, `..trading.stockDataReader`


### GuiManager · L25

| Satır | İşlev veya metot |
|---|---|
| 78 | `__init__(self, configManager)` |
| 185 | `_loadTopPanelConfig(self)` |
| 210 | `_applyDebugConfig(self)` |
| 217 | `build(self)` |
| 233 | `_startRenderLoop(self)` |
| 241 | `_scheduleRenderLoop(self)` |
| 246 | `_onRenderTick(self)` |
| 262 | `requestShutdown(self)` |
| 272 | `render(self)` |
| 297 | `deferFrames(self, callback, frames)` |
| 301 | `_runDeferredCallbacks(self)` |
| 317 | `_updateAutoSyncX(self)` |
| 343 | `_updateAutoSyncY(self)` |
| 358 | `_syncViewStatusText(self)` |
| 371 | `sync(self)` |
| 380 | `_onActiveUpdateModeChanged(self, sender, appData)` |
| 383 | `_applyTopPanelInitialState(self)` |
| 407 | `_onTopViewModeChanged(self, sender, appData)` |
| 425 | `_onTopPanModeChanged(self, sender, appData)` |
| 431 | `_onShowSliderRangeChanged(self, sender, appData)` |
| 434 | `_onShowScrollBarChanged(self, sender, appData)` |
| 437 | `_onShowInfoPanelChanged(self, sender, appData)` |
| 440 | `_onShowBarNumbersChanged(self, sender, appData)` |
| 447 | `_onCrossHairModeChanged(self, sender, appData)` |
| 450 | `_onAutoSyncXChanged(self, sender, appData)` |
| 453 | `_onAutoSyncYChanged(self, sender, appData)` |
| 456 | `_onShowOhlcChanged(self, sender, appData)` |
| 459 | `_onShowPlotCaptionsChanged(self, sender, appData)` |
| 467 | `_onPoolItemDroppedOnPanel(self, panelId, poolItemId)` |
| 478 | `_onReadSrcParams(self, sender, appData)` |
| 486 | `_onApplySrcParams(self, sender, appData)` |
| 493 | `_onAdjustYAxisSrc(self, sender, appData)` |
| 498 | `_onAdjustYAxisAll(self, sender, appData, updateStatus)` |
| 503 | `_onResetViewSrc(self, sender, appData)` |
| 518 | `_onResetViewAll(self, sender, appData)` |
| 525 | `_onAdjustXAxisAll(self, sender, appData, updateStatus)` |
| 535 | `_onAdjustAllAxes(self, sender, appData)` |
| 551 | `_onTopViewApply(self, sender, appData)` |
| 568 | `_onPanToStart(self, sender, appData)` |
| 571 | `_onPanLeft(self, sender, appData)` |
| 574 | `_onPanRight(self, sender, appData)` |
| 577 | `_onPanToEnd(self, sender, appData)` |
| 580 | `_doPan(self, direction)` |
| 599 | `_onZoomInX(self, sender, appData)` |
| 602 | `_onZoomOutX(self, sender, appData)` |
| 605 | `_onZoomInY(self, sender, appData)` |
| 608 | `_onZoomOutY(self, sender, appData)` |
| 611 | `_onZoomInXY(self, sender, appData)` |
| 614 | `_onZoomOutXY(self, sender, appData)` |
| 617 | `_onResetZoomX(self, sender, appData)` |
| 620 | `_onResetZoomY(self, sender, appData)` |
| 623 | `_onResetZoomXY(self, sender, appData)` |
| 626 | `_doZoom(self, axes, direction)` |
| 642 | `_resetZoom(self, axes)` |
| 669 | `_ensureZoomState(self, panelId)` |
| 680 | `_incrementZoomCounters(self, panelId, axes, direction)` |
| 688 | `_updateZoomStatusLabel(self, panelId)` |
| 697 | `_getTopZoomRatio(self)` |
| 707 | `_updateViewStatusText(self, panelId, xLimits)` |
| 720 | `_setStatusText(self, text)` |
| 724 | `_saveTopViewModeValues(self, mode)` |
| 734 | `_restoreTopViewModeValues(self, mode)` |
| 743 | `seedTopViewRangeInputs(self, barCount)` |
| 759 | `_alignTopViewNRow(self)` |
| 780 | `_alignAutoSyncCheckboxes(self)` |
| 797 | `_refreshActivePanelCombo(self)` |
| 814 | `buildLayout(self, layoutId)` |
| 821 | `destroyLayout(self)` |
| 830 | `_buildLayoutDefault(self)` |
| 1092 | `_panelInitialCoords(self, panelName)` |
| 1096 | `_panelInitialVisible(self, panelName, default)` |
| 1101 | `_setPanelObjectVisible(self, panelObj, visible)` |
| 1107 | `_applyConfiguredPanelVisibility(self)` |
| 1127 | `_computeGeometry(self)` |
| 1162 | `_relayout(self, *args)` |
| 1183 | `toggleScript(self)` |
| 1187 | `toggleDataManager(self)` |
| 1191 | `toggleLeftMenu(self)` |
| 1195 | `togglePoolPanel(self)` |
| 1198 | `togglePanelManagerWindow(self)` |
| 1201 | `_onCommandQuery(self, query)` |
| 1222 | `_runCommand(self, action)` |
| 1230 | `_isRightSlotOccupied(self)` |
| 1233 | `_isLeftSlotOccupied(self)` |
| 1236 | `_buildMenuBarHeightTheme(self)` |
| 1245 | `_buildPanelTheme(self)` |
| 1251 | `_buildCompactControlTheme(self)` |
| 1271 | `_buildLightTheme(self)` |
| 1293 | `toggleTheme(self)` |

<a id="py74"></a>
## src/DearPyGuiDataPlotter/src/plotting/interactionManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/interactionManager.py)

Modül düzeyinde içe aktarılanlar — `dearpygui.dearpygui`


### InteractionManager · L4

| Satır | İşlev veya metot |
|---|---|
| 36 | `__init__(self)` |
| 51 | `setPrintFormatted(self, formatted)` |
| 54 | `setEventLoggingEnabled(self, enabled)` |
| 59 | `setPanelManager(self, panelManager)` |
| 67 | `registerPanel(self, panelId, plotId, xAxis, yAxis)` |
| 76 | `unregisterPanel(self, panelId)` |
| 81 | `getLastEvent(self)` |
| 85 | `ensureHandlers(self)` |
| 122 | `onTick(self)` |
| 127 | `scheduleSyncOthers(self, params, mode)` |
| 151 | `syncOthers(self)` |
| 165 | `getPendingSyncCount(self)` |
| 168 | `_applyPendingSyncToPanel(self, panelId)` |
| 173 | `flushEventLog(self)` |
| 193 | `_onMouseMove(self, sender, appData)` |
| 201 | `_onMouseWheel(self, sender, appData)` |
| 209 | `_onLeftMouseDrag(self, sender, appData)` |
| 212 | `_onMiddleMouseDrag(self, sender, appData)` |
| 216 | `_onRightMouseDrag(self, sender, appData)` |
| 219 | `_onRightMouseDown(self, sender, appData)` |
| 224 | `_onRightMouseRelease(self, sender, appData)` |
| 231 | `_onMiddleMouseDown(self, sender, appData)` |
| 236 | `_onMiddleMouseRelease(self, sender, appData)` |
| 241 | `_onMiddleMouseClick(self, sender, appData)` |
| 244 | `_onRightMouseClick(self, sender, appData)` |
| 247 | `_onLeftMouseClick(self, sender, appData)` |
| 250 | `_onMouseDoubleClick(self, sender, appData)` |
| 253 | `_onKeyPress(self, sender, appData)` |
| 257 | `_onKeyRelease(self, sender, appData)` |
| 261 | `_isRealKeyboardKey(self, keyCode)` |
| 273 | `_emit(self, action, panelInfo, sender, appData, log)` |
| 300 | `_emitKeyEvent(self, action, keyCode)` |
| 322 | `_nextEventId(self)` |
| 326 | `_printEvent(self, event, fields, formatted)` |
| 338 | `_getAxisLimits(self, axis)` |
| 349 | `_getItemScreenRect(self, item)` |
| 359 | `_getPlotMousePos(self)` |
| 371 | `_panActionFromDelta(self, prefix)` |
| 379 | `_getMouseDragDelta(self)` |
| 388 | `_getZoomScope(self, panelInfo)` |
| 391 | `_getRectRegion(self, panelInfo)` |
| 411 | `_getHoveredRegion(self, panelInfo)` |
| 414 | `_getPanelUnderMouse(self)` |

<a id="py75"></a>
## src/DearPyGuiDataPlotter/src/plotting/leftMenuPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/leftMenuPanel.py)

Modül düzeyinde içe aktarılanlar — `dearpygui.dearpygui`


### LeftMenuPanel · L4

| Satır | İşlev veya metot |
|---|---|
| 25 | `__init__(self)` |
| 35 | `setPanelManager(self, panelManager)` |
| 38 | `setPoolDataManager(self, poolDataManager)` |
| 41 | `setAddPoolItemCallback(self, callback)` |
| 44 | `build(self, x, y, width, height, onClose)` |
| 55 | `buildTree(self)` |
| 100 | `refresh(self)` |
| 105 | `_onDeleteDataClicked(self, sender, appData, userData)` |
| 117 | `_onAddFromPoolClicked(self, sender, appData, userData)` |
| 123 | `_onAddPanelClicked(self, sender, appData, userData)` |
| 126 | `_openAddPanelWindow(self)` |
| 146 | `_onAddPanelConfirmed(self, sender, appData, userData)` |
| 163 | `_closeAddPanelWindow(self, sender, appData, userData)` |
| 167 | `_onDeletePanelClicked(self, sender, appData, userData)` |
| 174 | `_onDeleteAllPanelsClicked(self, sender, appData, userData)` |
| 181 | `_openAddFromPoolWindow(self, panelId)` |
| 214 | `_onAddSelectedPoolItem(self, sender, appData, userData)` |
| 224 | `_closeAddFromPoolWindow(self, sender, appData, userData)` |
| 228 | `_onClose(self)` |
| 233 | `isVisible(self)` |
| 236 | `toggle(self)` |
| 241 | `show(self)` |
| 246 | `hide(self)` |
| 251 | `setGeometry(self, x, y, width, height)` |
| 257 | `_treeSignature(self)` |
| 269 | `sync(self)` |
| 278 | `render(self)` |

<a id="py76"></a>
## src/DearPyGuiDataPlotter/src/plotting/menuBar.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/menuBar.py)

Modül düzeyinde içe aktarılanlar — `dearpygui.dearpygui`


### MenuBar · L4

| Satır | İşlev veya metot |
|---|---|
| 5 | `__init__(self)` |
| 22 | `set_callback(self, on_build_layout, on_destroy_layout, on_manage_panels, on_manage_data, on_toggle_script, on_toggle_console, on_toggle_left_menu, on_toggle_pool, on_open_all, on_collapse_all, on_expand_all, on_cascade_all, on_close_all, on_toggle_theme, on_command_query)` |
| 45 | `_show_about(self)` |
| 49 | `build(self)` |

<a id="py77"></a>
## src/DearPyGuiDataPlotter/src/plotting/panel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/panel.py)

Modül düzeyinde içe aktarılanlar — `.panelData`


### Panel · L4

| Satır | İşlev veya metot |
|---|---|
| 17 | `__init__(self, panelId, name, caption, parent, alignment)` |
| 42 | `addData(self, dataId, name, dataType, xs, ys, timestamps, intraday, color)` |
| 67 | `deleteData(self, dataId)` |
| 70 | `deleteAllData(self)` |
| 73 | `getData(self, dataId)` |
| 77 | `getDataId(self, name)` |
| 82 | `findData(self, key)` |
| 88 | `removeData(self, dataId)` |
| 92 | `getAllData(self)` |
| 95 | `iterateAllData(self)` |
| 99 | `hideData(self, dataId)` |
| 104 | `showData(self, dataId)` |
| 109 | `hideAllData(self)` |
| 113 | `showAllData(self)` |
| 118 | `_findDataIndex(self, dataId)` |
| 124 | `swapDataUp(self, dataId)` |
| 132 | `swapDataDown(self, dataId)` |
| 139 | `resetDataOrder(self)` |
| 147 | `_addLevel(self, value, vertical, color, thickness, label)` |
| 153 | `addHline(self, y, color, thickness, label)` |
| 157 | `addVline(self, x, color, thickness, label)` |
| 161 | `deleteAllLevels(self)` |
| 164 | `setCandleData(self, source, opens, highs, lows, closes, volumes, sizes, dateTime, name, dataId, intraday)` |
| 187 | `setHeight(self, h)` |
| 190 | `setWidth(self, w)` |
| 193 | `setVisible(self, v)` |
| 196 | `setName(self, name)` |
| 199 | `setCaption(self, caption)` |
| 202 | `setYLabel(self, label)` |
| 208 | `setParent(self, parent)` |
| 211 | `setId(self, panelId)` |
| 214 | `setYSync(self, mode, syncId, fixedRange)` |
| 223 | `setYSyncId(self, syncId)` |
| 228 | `setInfoFields(self, fields)` |
| 241 | `clearInfoFields(self)` |
| 244 | `getInfoFields(self)` |
| 247 | `setInfoPanelVisible(self, visible)` |
| 254 | `getInfoPanelVisible(self)` |
| 257 | `setCrossHairVisible(self, visible)` |
| 263 | `getCrossHairVisible(self)` |
| 266 | `getId(self)` |
| 267 | `getName(self)` |
| 268 | `getCaption(self)` |
| 269 | `getYLabel(self)` |
| 270 | `getParent(self)` |
| 271 | `getAlignment(self)` |
| 272 | `getX(self)` |
| 273 | `getY(self)` |
| 274 | `getWidth(self)` |
| 275 | `getHeight(self)` |
| 276 | `getVisible(self)` |
| 279 | `draw(self)` |
| 284 | `drawData(self)` |
| 290 | `sync(self)` |
| 296 | `render(self)` |

<a id="py78"></a>
## src/DearPyGuiDataPlotter/src/plotting/panelData.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/panelData.py)

Modül düzeyinde içe aktarılanlar — `numpy`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 204 | `_decimateOhlc(xs, opens, highs, lows, closes, maxPoints)` |
| 240 | `_decimateStride(xs, ys, maxPoints)` |
| 277 | `makeCandlePanelData(source, opens, highs, lows, closes, volumes, sizes, dateTime, name, dataId, intraday)` |

### PanelData · L4

| Satır | İşlev veya metot |
|---|---|
| 8 | `__init__(self, dataId, name, dataType, xs, ys, color)` |
| 46 | `updateStats(self)` |
| 60 | `setVisible(self, v)` |
| 63 | `setParent(self, panel)` |
| 68 | `getParent(self)` |
| 72 | `setOhlc(self, openData, highData, lowData, closeData)` |
| 79 | `setVolume(self, volumeData)` |
| 82 | `setSize(self, sizeData)` |
| 85 | `setOpenInterest(self, oiData)` |
| 88 | `setTradeCount(self, tcData)` |
| 91 | `setFullData(self)` |
| 109 | `setTimestamps(self, dateTime, date, time, epochTime)` |
| 118 | `getLodSlice(self, xMin, xMax, maxPoints)` |
| 179 | `getLodXY(self, xMin, xMax, maxPoints)` |

<a id="py79"></a>
## src/DearPyGuiDataPlotter/src/plotting/panelManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/panelManager.py)

Modül düzeyinde içe aktarılanlar — `math`, `time`, `numpy`, `dearpygui.dearpygui`, `.panel`, `.poolDataManager`


### PanelManager · L11

| Satır | İşlev veya metot |
|---|---|
| 18 | `__init__(self)` |
| 66 | `setInteractionManager(self, interactionManager)` |
| 69 | `setPoolDropHandler(self, handler)` |
| 72 | `createPanel(self, name, caption, parent, alignment)` |
| 79 | `addPanel(self, panel)` |
| 94 | `getPanel(self, panelId)` |
| 97 | `getPanelId(self, name)` |
| 104 | `findPanel(self, key)` |
| 110 | `deletePanel(self, panelId)` |
| 126 | `removePanel(self, panelId)` |
| 130 | `getAllPanels(self)` |
| 133 | `iterateAllPanels(self)` |
| 137 | `deleteAllPanels(self)` |
| 167 | `_deletePanelUi(self, panelId)` |
| 174 | `getPanelOrder(self)` |
| 178 | `swapPanelUp(self, panelId)` |
| 187 | `swapPanelDown(self, panelId)` |
| 196 | `applyPanelOrder(self)` |
| 209 | `resetPanelOrder(self)` |
| 216 | `setContainer(self, tag)` |
| 221 | `setShowCaptions(self, visible)` |
| 239 | `getContainer(self)` |
| 242 | `addPoolItemToPanel(self, panelId, poolItem)` |
| 259 | `_nextDataId(self, panel)` |
| 263 | `_uniqueDataName(self, panel, baseName)` |
| 273 | `_onPoolItemDroppedOnPlot(self, panelId, appData)` |
| 280 | `_extractPoolItemId(self, appData)` |
| 295 | `_poolDropCallback(self, panelId)` |
| 300 | `drawPanel(self, panelId)` |
| 315 | `drawPanelData(self, panelId)` |
| 352 | `_seriesTag(self, panelId, d)` |
| 359 | `_drawOrUpdateSeries(self, panelId, d, xMin, xMax, yTag)` |
| 409 | `_applySeriesColorTheme(self, tag, color)` |
| 423 | `_lodRangeChanged(self, prev, current)` |
| 440 | `updateLod(self)` |
| 470 | `_getFixedYRange(self, panel)` |
| 479 | `_applyAxisPadding(self, panelId, panel, xMarginRatio, yMarginRatio)` |
| 544 | `_drawLevels(self, panelId, panel)` |
| 572 | `adjustYAxis(self, panelId, yMarginRatio, xLimits)` |
| 605 | `adjustAllYAxes(self, yMarginRatio)` |
| 616 | `resetPanelView(self, panelId, xMarginRatio, yMarginRatio)` |
| 630 | `resetAllPanelViews(self, xMarginRatio, yMarginRatio)` |
| 642 | `panPanel(self, panelId, direction, mode, step)` |
| 694 | `zoomPanel(self, panelId, axes, direction, ratio)` |
| 740 | `_zoomAxisLimits(self, axisTag, scale, clampRange)` |
| 770 | `setPanelAxisLimits(self, panelId, xLimits, yLimits)` |
| 805 | `panToFraction(self, panelId, fraction, liveOnly)` |
| 843 | `zoomToFractionRange(self, panelId, startFraction, endFraction, liveOnly)` |
| 878 | `unlockXAxis(self, panelId)` |
| 887 | `setFitToScreenBarWidth(self, normal, wide, ultra)` |
| 900 | `applyViewMode(self, panelId, mode, n, n2)` |
| 962 | `applyViewModeToAllPanels(self, mode, n, n2)` |
| 974 | `_plotPixelWidth(self, panelId)` |
| 987 | `setDefaultViewMode(self, mode, n, n2)` |
| 998 | `_maybeApplyDefaultViewOnLoad(self, panelId)` |
| 1015 | `_panStepDelta(self, mode, step, span)` |
| 1026 | `_fullXRangeForPanel(self, panel)` |
| 1039 | `readPanelPlotParams(self, panelId, plotId)` |
| 1061 | `getLastReadPlotParams(self)` |
| 1064 | `isPanelReadyForSourceParams(self, panelId)` |
| 1081 | `applySourceParamsToPanel(self, panelId, params, yMarginRatio)` |
| 1115 | `applySourceXAxisToPanel(self, panelId, params)` |
| 1142 | `_visibleYRangeForPanel(self, panelId, xLimits)` |
| 1162 | `_visibleYRangeForData(self, data, xMin, xMax)` |
| 1206 | `_visibleYRangeForDataSlow(self, data, xMin, xMax)` |
| 1241 | `_axisLimits(self, axis)` |
| 1252 | `_isFiniteNumber(self, value)` |
| 1259 | `setXAxisMode(self, mode, dateTimeFormat)` |
| 1287 | `setDebugAxisTicks(self, enabled)` |
| 1294 | `getXAxisMode(self)` |
| 1297 | `getXAxisDateTimeFormat(self)` |
| 1300 | `updateXAxisTicks(self, panelId)` |
| 1341 | `_pickTimestampData(self, panel)` |
| 1350 | `_xAxisLimits(self, panelId, n)` |
| 1365 | `_buildDatetimeTicks(self, panelId, data, xMin, xMax, n)` |
| 1417 | `_fmtHasDateToken(self, fmt)` |
| 1423 | `_dayBoundaryIndices(self, data, left, right, n)` |
| 1442 | `_chooseTickStep(self, panelId, barsInRange, data, fmt)` |
| 1458 | `_maxTicksForWidth(self, panelId, data, fmt)` |
| 1468 | `_plotWidthPx(self, panelId)` |
| 1483 | `_estimateLabelPixelWidth(self, data, fmt)` |
| 1497 | `_estimateYAxisLabelWidth(self, panel)` |
| 1529 | `_buildPanelUi(self, panel, width, height)` |
| 1610 | `_onPlotDoubleClicked(self, sender, appData, userData)` |
| 1623 | `hidePanel(self, panelId)` |
| 1633 | `showPanel(self, panelId)` |
| 1643 | `hideAllPanels(self)` |
| 1647 | `showAllPanels(self)` |
| 1651 | `collapseAllPanels(self)` |
| 1661 | `expandAllPanels(self)` |
| 1671 | `setInfoPanelMode(self, mode)` |
| 1683 | `getInfoPanelMode(self)` |
| 1686 | `setInfoPanelsVisible(self, visible)` |
| 1690 | `setActiveInfoPanel(self, panelId)` |
| 1694 | `setInfoSharedIndex(self, index)` |
| 1702 | `updateInfoOverlays(self)` |
| 1737 | `updateMousePosOverlays(self)` |
| 1779 | `_valueAtIndex(self, d, idx)` |
| 1801 | `setCrossHairMode(self, mode)` |
| 1818 | `getCrossHairMode(self)` |
| 1821 | `setCrossHairPersist(self, persist)` |
| 1828 | `getCrossHairPersist(self)` |
| 1831 | `getCrossHairLastPos(self)` |
| 1834 | `updateCrossHairOverlays(self)` |
| 1878 | `_currentHoverMousePos(self)` |
| 1892 | `_showCrossHairTags(self, vTag, hTag, x, y)` |
| 1906 | `_hideCrossHairTags(self, vTag, hTag)` |
| 1912 | `_hideAllCrossHairs(self)` |
| 1917 | `setActiveUpdateMode(self, mode)` |
| 1928 | `getActiveUpdateMode(self)` |
| 1931 | `getActivePanelId(self)` |
| 1942 | `getFullXRange(self, panelId)` |
| 1952 | `getXAxisLimits(self, panelId)` |
| 1959 | `getYAxisLimits(self, panelId)` |
| 1964 | `getPanelDataCount(self, panelId)` |
| 1979 | `getOverviewSeries(self, panelId)` |
| 2015 | `updateActivePanel(self)` |
| 2032 | `_onPlotClicked(self, sender, appData, userData)` |
| 2040 | `_panelIdUnderMouseByRect(self)` |
| 2059 | `_currentHoverInfoIndex(self)` |
| 2073 | `_shouldShowInfoPanel(self, panelId, plotTag, hoveredPanelId)` |
| 2091 | `_resolveInfoIndex(self, panelId, data, hoveredPanelId, hoveredIndex)` |
| 2103 | `_clampInfoIndex(self, data, idx)` |
| 2109 | `_pickInfoSourceData(self, panel)` |
| 2120 | `_infoDataLen(self, d)` |
| 2137 | `_buildHoverLabel(self, panel, d, idx)` |
| 2285 | `sync(self)` |
| 2296 | `render(self)` |

<a id="py80"></a>
## src/DearPyGuiDataPlotter/src/plotting/panelManagerWindow.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/panelManagerWindow.py)

Modül düzeyinde içe aktarılanlar — `math`, `dearpygui.dearpygui`, `.panel`


### PanelManagerWindow · L8

| Satır | İşlev veya metot |
|---|---|
| 39 | `__init__(self)` |
| 49 | `setPanelManager(self, panelManager)` |
| 52 | `build(self, x, y, width, height, onClose)` |
| 130 | `_buildCol1(self)` |
| 155 | `_buildCol2(self)` |
| 182 | `_buildCol3(self)` |
| 196 | `_buildDataOps(self)` |
| 226 | `_buildDataHideShow(self)` |
| 243 | `_buildDataOrder(self)` |
| 258 | `_refreshPanelCombos(self)` |
| 274 | `_refreshPanelOrderListbox(self)` |
| 291 | `_selectedPanelOrderId(self)` |
| 297 | `_panelLabel(self, panel)` |
| 300 | `_refreshDataPanelCombos(self)` |
| 319 | `_selectedDataPanelId(self, comboTag)` |
| 324 | `_refreshDataIdCombo(self)` |
| 333 | `_refreshDataHideShowCombos(self)` |
| 347 | `_refreshDataOrderListbox(self)` |
| 362 | `_selectedDataPanel(self, comboTag)` |
| 366 | `_selectedDataOrderId(self)` |
| 371 | `_selectDataOrderId(self, dataId)` |
| 377 | `_nextDataId(self, panelId)` |
| 390 | `_generateSignal(self, signalType, xs)` |
| 407 | `_refreshAll(self)` |
| 420 | `_panelsSignature(self)` |
| 437 | `_onAddPanel(self)` |
| 449 | `_onDeletePanel(self)` |
| 456 | `_onDeleteAllPanels(self)` |
| 462 | `_onHidePanel(self)` |
| 469 | `_onHideAllPanels(self)` |
| 475 | `_onShowPanel(self)` |
| 482 | `_onShowAllPanels(self)` |
| 488 | `_onCollapseAllPlots(self)` |
| 493 | `_onExpandAllPlots(self)` |
| 498 | `_onMovePanelUp(self)` |
| 505 | `_onMovePanelDown(self)` |
| 512 | `_onApplyPanelOrder(self)` |
| 517 | `_onResetPanelOrder(self)` |
| 524 | `_onDataPanelChanged(self)` |
| 527 | `_onAddData(self)` |
| 539 | `_onAddDataAll(self)` |
| 554 | `_onDeleteData(self)` |
| 563 | `_onDeleteAllPanelData(self)` |
| 572 | `_onDataHidePanelChanged(self)` |
| 575 | `_onHideVisibleData(self)` |
| 584 | `_onShowHiddenData(self)` |
| 593 | `_onHideAllPanelData(self)` |
| 601 | `_onShowAllHiddenData(self)` |
| 610 | `_onDataOrderPanelChanged(self)` |
| 613 | `_onMoveDataUp(self)` |
| 622 | `_onMoveDataDown(self)` |
| 631 | `_onApplyDataOrder(self)` |
| 639 | `_onResetDataOrder(self)` |
| 647 | `_onReadPanels(self)` |
| 653 | `_onClearAllData(self)` |
| 663 | `_onHideAllDataGlobal(self)` |
| 671 | `_onShowAllDataGlobal(self)` |
| 680 | `sync(self)` |
| 690 | `render(self)` |
| 695 | `_onClose(self)` |
| 701 | `isVisible(self)` |
| 704 | `toggle(self)` |
| 709 | `show(self)` |
| 714 | `hide(self)` |
| 719 | `setGeometry(self, x, y, width, height)` |

<a id="py81"></a>
## src/DearPyGuiDataPlotter/src/plotting/poolDataManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/poolDataManager.py)

Modül düzeyinde içe aktarılanlar — `dataclasses`, `itertools`, `.panelData`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 135 | `_copySeq(seq)` |
| 144 | `_fullOrCurrent(fullSeq, currentSeq)` |
| 148 | `clonePanelData(source, dataId, name)` |

### PoolItem · L8


### PoolDataManager · L17

| Satır | İşlev veya metot |
|---|---|
| 22 | `__init__(self)` |
| 27 | `clear(self)` |
| 31 | `getAllItems(self)` |
| 34 | `iterateAllItems(self)` |
| 38 | `getItem(self, itemId)` |
| 41 | `_match(self, item, label, symbol, group)` |
| 46 | `findItem(self, label, symbol, group)` |
| 55 | `findAllItems(self, label, symbol, group)` |
| 61 | `searchItems(self, text, symbol, group)` |
| 70 | `removeItem(self, itemId)` |
| 77 | `removeGroup(self, symbol, group)` |
| 85 | `removeSymbol(self, symbol)` |
| 92 | `addItem(self, label, group, data, key, symbol)` |
| 113 | `_dedupeKey(self, key)` |
| 123 | `_dedupeIdentity(self, label, group, symbol, keepKey)` |

<a id="py82"></a>
## src/DearPyGuiDataPlotter/src/plotting/poolPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/poolPanel.py)

Modül düzeyinde içe aktarılanlar — `dearpygui.dearpygui`


### PoolPanel · L4

| Satır | İşlev veya metot |
|---|---|
| 18 | `__init__(self)` |
| 23 | `setPoolDataManager(self, poolDataManager)` |
| 26 | `build(self, x, y, width, height, onClose)` |
| 35 | `refresh(self)` |
| 61 | `_onClose(self)` |
| 66 | `isVisible(self)` |
| 69 | `toggle(self)` |
| 74 | `show(self)` |
| 79 | `hide(self)` |
| 84 | `setGeometry(self, x, y, width, height)` |

<a id="py83"></a>
## src/DearPyGuiDataPlotter/src/plotting/rangeSliderBar.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/rangeSliderBar.py)

Modül düzeyinde içe aktarılanlar — `numpy`, `dearpygui.dearpygui`


### RangeSliderBar · L5

| Satır | İşlev veya metot |
|---|---|
| 51 | `__init__(self)` |
| 85 | `setPanelManager(self, panelManager)` |
| 88 | `setSliderVisible(self, visible)` |
| 94 | `setScrollbarVisible(self, visible)` |
| 99 | `build(self, parentTag)` |
| 154 | `_applyContainerPaddingTheme(self, containerTag)` |
| 169 | `_applyScrollTheme(self)` |
| 184 | `_applyCloseShadeTheme(self)` |
| 213 | `_syncCloseOverview(self)` |
| 258 | `_applySpacingTheme(self)` |
| 269 | `_applyVisibility(self)` |
| 282 | `_updateLabelText(self)` |
| 299 | `_anyPanelVisible(self)` |
| 305 | `sync(self)` |
| 324 | `_syncScrollToActivePanel(self)` |
| 363 | `syncScrollToView(self, panelId)` |
| 397 | `_onScrollDragged(self, sender, appData)` |
| 430 | `_syncSliderToActivePanel(self)` |
| 465 | `syncSliderToView(self, panelId)` |
| 486 | `_onSliderRectDragged(self, sender, appData)` |
| 523 | `_syncContainerHeight(self)` |
| 536 | `render(self)` |

<a id="py84"></a>
## src/DearPyGuiDataPlotter/src/plotting/runtimeCommandManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/runtimeCommandManager.py)

Modül düzeyinde içe aktarılanlar — `json`, `os`, `shutil`


### RuntimeCommandManager · L6

| Satır | İşlev veya metot |
|---|---|
| 15 | `__init__(self, gm)` |
| 35 | `processPendingCommands(self)` |
| 39 | `_listPendingCommandFiles(self)` |
| 44 | `_processCommandFile(self, fileName)` |
| 72 | `_moveTo(self, path, targetDir, fileName)` |
| 83 | `_handleLoadBundle(self, command)` |
| 101 | `_handleClearPanel(self, command)` |
| 117 | `_handleClearAllPanels(self, command)` |
| 126 | `_handleReloadCurrent(self, command)` |
| 132 | `_handleAddSeriesFromBundle(self, command)` |
| 184 | `_handleShutdown(self, command)` |

<a id="py85"></a>
## src/DearPyGuiDataPlotter/src/plotting/scriptPanel.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/scriptPanel.py)

Modül düzeyinde içe aktarılanlar — `os`, `traceback`, `dearpygui.dearpygui`


### ScriptPanel · L7

| Satır | İşlev veya metot |
|---|---|
| 29 | `__init__(self)` |
| 41 | `set_globals(self, **kwargs)` |
| 45 | `set_on_run_complete(self, callback)` |
| 48 | `set_on_open_console(self, callback)` |
| 52 | `namespace(self)` |
| 56 | `_read_file(self, path)` |
| 70 | `_load_path(self, path)` |
| 76 | `_update_file_label(self)` |
| 81 | `build(self, x, y, width, height, on_close)` |
| 117 | `_on_close(self)` |
| 123 | `is_visible(self)` |
| 127 | `_run(self)` |
| 139 | `runScriptFile(self, fileName)` |
| 144 | `_run_script_file(self, fileName)` |
| 157 | `_open_external_script_window(self)` |
| 224 | `_on_external_run_clicked(self, sender, app_data, user_data)` |
| 227 | `_on_external_open_clicked(self, sender, app_data, user_data)` |
| 231 | `_on_external_reopen_clicked(self, sender, app_data, user_data)` |
| 234 | `_on_external_save_clicked(self, sender, app_data, user_data)` |
| 237 | `_on_external_saveas_clicked(self, sender, app_data, user_data)` |
| 241 | `_on_external_clear_clicked(self, sender, app_data, user_data)` |
| 246 | `_on_external_copy_clicked(self, sender, app_data, user_data)` |
| 257 | `_run_external_window(self, windowId)` |
| 283 | `_on_external_saveas_selected(self, windowId, app_data)` |
| 303 | `_on_external_open_selected(self, windowId, app_data)` |
| 312 | `_load_external_window_path(self, windowId, path)` |
| 324 | `_reopen_external_window(self, windowId)` |
| 330 | `_save_external_window(self, windowId)` |
| 344 | `_reopen(self)` |
| 349 | `_new(self)` |
| 358 | `_copy(self)` |
| 367 | `_save(self)` |
| 370 | `_save_to(self, path)` |
| 381 | `_on_open_selected(self, sender, app_data)` |
| 386 | `_on_saveas_selected(self, sender, app_data)` |
| 394 | `toggle(self)` |
| 399 | `show(self)` |
| 404 | `hide(self)` |
| 409 | `set_geometry(self, x, y, width, height)` |
| 416 | `isVisible(self)` |
| 419 | `setGeometry(self, x, y, width, height)` |

<a id="py86"></a>
## src/DearPyGuiDataPlotter/src/plotting/tradeSignalRenderer.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/plotting/tradeSignalRenderer.py)

Modül düzeyinde içe aktarılanlar — `numpy`, `dearpygui.dearpygui`, `.panelData`


### _DeprecatedTradeSignalRenderer · L7

| Satır | İşlev veya metot |
|---|---|
| 61 | `__init__(self, panelManager)` |
| 67 | `draw(self, panelId, dataId, signals, showSignals, showLevelLines, colorBars)` |
| 113 | `_computeRuns(self, signals, n)` |
| 136 | `_drawColoredRuns(self, panelId, dataId, data, runs, yTag)` |
| 169 | `_drawSignalLetters(self, panelId, dataId, data, signals, signalEvents, plotTag)` |
| 186 | `_drawLevelLines(self, panelId, dataId, data, runs, n, yTag)` |
| 198 | `_applyLineTheme(self, panelId, dataId, tag, color)` |
| 207 | `_track(self, panelId, dataId, tag)` |
| 210 | `_clear(self, panelId, dataId)` |
| 215 | `clearAll(self)` |
| 219 | `setOhlcVisible(self, panelId, dataId, visible)` |
| 258 | `toggleOhlcVisible(self, panelId, dataId)` |
| 270 | `setActiveOhlcVisible(self, visible)` |

### TradeSignalRenderer · L284

| Satır | İşlev veya metot |
|---|---|
| 303 | `__init__(self, panelManager)` |
| 310 | `draw(self, panelId, dataId, signals, showSignals, showLevelLines, colorBars)` |
| 350 | `_getPanelData(self, panelId, dataId)` |
| 357 | `_originalTag(self, panelId, dataId)` |
| 360 | `_deleteOriginal(self, panelId, dataId)` |
| 365 | `_restoreOriginal(self, panelId, dataId)` |
| 377 | `_computeRuns(self, signals, n)` |
| 395 | `_drawColoredRuns(self, panelId, dataId, data, runs, yTag)` |
| 435 | `_firstSeriesTagAfter(self, panelId, dataId)` |
| 451 | `_drawSignalLetters(self, panelId, dataId, data, signals, signalEvents, plotTag)` |
| 472 | `_drawLevelLines(self, panelId, dataId, data, runs, n, yTag)` |
| 491 | `_applyLineTheme(self, panelId, dataId, tag, color)` |
| 500 | `_track(self, panelId, dataId, tag)` |
| 503 | `_clear(self, panelId, dataId)` |
| 508 | `clearAll(self)` |
| 514 | `setOhlcVisible(self, panelId, dataId, visible)` |
| 528 | `toggleOhlcVisible(self, panelId, dataId)` |
| 531 | `setActiveOhlcVisible(self, visible)` |

<a id="py87"></a>
## src/DearPyGuiDataPlotter/src/trading/__init__.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/trading/__init__.py)


<a id="py88"></a>
## src/DearPyGuiDataPlotter/src/trading/indicatorManager.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/trading/indicatorManager.py)

Modül düzeyinde içe aktarılanlar — `.indicators`


### IndicatorManager · L4

| Satır | İşlev veya metot |
|---|---|
| 18 | `__init__(self, xs, opens, highs, lows, closes, volumes, sizes)` |
| 29 | `length(self)` |
| 32 | `sma(self, period)` |
| 36 | `ema(self, period)` |
| 40 | `rsi(self, period)` |
| 44 | `macd(self, fast, slow, signal)` |
| 48 | `stochastic(self, kPeriod, dPeriod)` |

<a id="py89"></a>
## src/DearPyGuiDataPlotter/src/trading/indicators.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/trading/indicators.py)


### Indicators · L1

| Satır | İşlev veya metot |
|---|---|
| 3 | `sma(data, period)` |
| 16 | `ema(data, period)` |
| 28 | `macd(data, fast, slow, signal)` |
| 39 | `rsi(data, period)` |
| 62 | `stochastic(high, low, close, kPeriod, dPeriod)` |

<a id="py90"></a>
## src/DearPyGuiDataPlotter/src/trading/stockData.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/trading/stockData.py)

Modül düzeyinde içe aktarılanlar — `datetime`


### StockData · L4

| Satır | İşlev veya metot |
|---|---|
| 5 | `__init__(self)` |
| 26 | `length(self)` |
| 30 | `date(self)` |
| 34 | `time(self)` |
| 38 | `epochTime(self)` |
| 42 | `epochDate(self)` |
| 46 | `dateTimeStr(self)` |
| 52 | `dateStr(self)` |
| 56 | `timeStr(self)` |
| 59 | `clear(self)` |
| 77 | `setDateTime(self, dateTimeList)` |
| 81 | `setDate(self, dateList, timeList)` |
| 89 | `setTime(self, timeList)` |
| 98 | `setEpochTime(self, epochList)` |

<a id="py91"></a>
## src/DearPyGuiDataPlotter/src/trading/stockDataReader.py

[Kaynak dosyası](../../../../AlgoTrade/src/DearPyGuiDataPlotter/src/trading/stockDataReader.py)

Modül düzeyinde içe aktarılanlar — `datetime`, `enum`, `time`, `.stockData`, `.indicators`


### FilterMode · L8

Taban — `Enum`


### StockDataReaderException · L18

Taban — `Exception`


### StockDataReader · L22

| Satır | İşlev veya metot |
|---|---|
| 23 | `__init__(self)` |
| 30 | `data(self)` |
| 34 | `metaData(self)` |
| 38 | `elapsedMs(self)` |
| 41 | `clear(self)` |
| 46 | `readMetaData(self, filePath)` |
| 63 | `readData(self, filePath, mode, n1, n2, dt1, dt2)` |
| 106 | `readDataWithPandas(self, filePath, mode, n1, n2, dt1, dt2)` |
| 143 | `_applyFilterDataFrame(self, df, mode, n1, n2, dt1, dt2)` |
| 160 | `_applyFilter(self, rows, mode, n1, n2, dt1, dt2)` |
| 183 | `head(self, n)` |
| 195 | `tail(self, n)` |
| 208 | `calculateSma(self, period)` |
| 211 | `calculateEma(self, period)` |
| 214 | `calculateMacd(self, fast, slow, signal)` |
| 221 | `calculateRsi(self, period)` |
| 224 | `calculateStochastic(self, kPeriod, dPeriod)` |

<a id="py92"></a>
## src/PythonPlotter/bundle_loader.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/bundle_loader.py)

Modül düzeyinde içe aktarılanlar — `json`, `datetime`, `numpy`, `trade_data`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 37 | `_parse_iso(ts)` |
| 47 | `build_trade_data_from_bundle(bundle_path, view_path)` |

<a id="py93"></a>
## src/PythonPlotter/data_plotter.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/data_plotter.py)

Modül düzeyinde içe aktarılanlar — `trade_data`, `panel`, `panel_data`


### DataPlotter · L10

| Satır | İşlev veya metot |
|---|---|
| 40 | `__init__(self, trade_data)` |
| 50 | `AddPanel(self, panel_id, name)` |
| 60 | `RemovePanel(self, panel_id)` |
| 68 | `GetPanelById(self, panel_id)` |
| 72 | `GetPanelByName(self, name)` |
| 77 | `panel_count(self)` |
| 84 | `plot(self)` |
| 91 | `print_indicators(self)` |
| 120 | `print_info(self)` |
| 177 | `AddIndicatorToPanel(self, panel_id, indicator_name, data_type)` |
| 209 | `_setup_default_panels(self)` |
| 218 | `_setup_panels_example(self)` |
| 269 | `_plot_imgui(self)` |

<a id="py94"></a>
## src/PythonPlotter/data_plotter_img_bundle.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/data_plotter_img_bundle.py)

Modül düzeyinde içe aktarılanlar — `enum`, `typing`, `numpy`, `imgui_bundle`, `dataclasses`


### DataType · L13

Taban — `Enum`


### DataItem · L28


### _ArrayOHLCReader · L37

| Satır | İşlev veya metot |
|---|---|
| 39 | `__init__(self, ohlc_array)` |
| 43 | `ohlc(self)` |
| 47 | `bars(self)` |

### Panel · L52

| Satır | İşlev veya metot |
|---|---|
| 58 | `__init__(self, index)` |
| 89 | `setTitle(self, title)` |
| 93 | `setYAxisLabel(self, label)` |
| 97 | `setHeightRatio(self, ratio)` |
| 103 | `setHeghtRato(self, ratio)` |
| 108 | `setHeight(self, height_px)` |
| 113 | `setWidth(self, width_px)` |
| 119 | `setHeght(self, height_px)` |
| 122 | `setWdth(self, width_px)` |
| 125 | `setOHLCData(self, csv_reader)` |
| 130 | `setOHLC(self, ohlc)` |
| 136 | `setInfoPanelPosition(self, dx, dy)` |
| 141 | `setInfoPanelOffsets(self, label_dx, value_dx)` |
| 148 | `setYSyncGroup(self, group_id)` |
| 152 | `setXSyncGroup(self, group_id)` |
| 157 | `setLODPanelInfoPosition(self, dx, dy)` |
| 165 | `BuildPanelInfo(self, idx, ohlc_src, shared_labels, shared_crosshair)` |
| 244 | `BuildPanelInfoOHLC(self, idx, ohlc_src, shared_crosshair, dl, label_x, value_x, row_y)` |
| 324 | `BuildPanelInfoVolume(self, idx, item, dl, label_x, value_x, row_y)` |
| 343 | `BuildPanelInfoLine(self, idx, item, dl, label_x, value_x, row_y)` |
| 356 | `BuildPanelInfoHistogram(self, idx, item, dl, label_x, value_x, row_y)` |
| 369 | `BuildPanelInfoSignals(self, idx, item, dl, label_x, value_x, row_y)` |
| 388 | `BuildPanelInfoLevels(self, item, dl, label_x, value_x, row_y)` |
| 403 | `BuildPanelInfoStairs(self, idx, item, dl, label_x, value_x, row_y)` |
| 428 | `BuildLODPanelInfo(self, visible_bars, plotted_bars)` |
| 462 | `BuildLODPanelInfoBottomRight(self, visible_bars, plotted_bars)` |
| 489 | `_fmt_time_label(self, idx, shared_labels)` |
| 505 | `setDateTime(self, labels)` |
| 523 | `setData(self, index, data_type, data, label, color)` |
| 546 | `_calculate_lod_ohlc(self, time_data, ohlc, visible_range, plot_width_pixels)` |
| 596 | `_calculate_lod_line(self, x_data, y_data, visible_range, plot_width_pixels)` |
| 659 | `_calculate_lod_bars(self, x_data, y_data, visible_range, plot_width_pixels)` |
| 716 | `_calculate_lod_stairs(self, x_data, y_data, visible_range, plot_width_pixels)` |
| 808 | `render(self, time_data, plot_width_pixels, offset, visible_count, needs_update, desired_size, shared_labels, shared_crosshair, shared_lod, event_handler, panel_x_overrides, panel_y_overrides, shared_xaxis_enabled)` |

### DataPlotterImgBundle · L1708

| Satır | İşlev veya metot |
|---|---|
| 1714 | `__init__(self)` |
| 1764 | `AddPanel(self, index)` |
| 1778 | `GetPanel(self, index)` |
| 1790 | `ClearPlots(self)` |
| 1799 | `DeletePlots(self)` |
| 1809 | `setConfigFile(self, config_file_path)` |
| 1813 | `setDataDict(self, data_dict)` |
| 1817 | `LoadPlots(self)` |
| 1860 | `eventHandler(self, event)` |
| 1912 | `_event_end_update_other_plots_xy(self, event)` |
| 1944 | `setTimeData(self, time_data)` |
| 1953 | `setWindowTitle(self, title)` |
| 1957 | `setDateTimeLabels(self, labels)` |
| 1970 | `setOHLCData(self, source)` |
| 1991 | `getOHLCData(self)` |
| 2002 | `setVolumeData(self, source)` |
| 2024 | `getVolumeData(self)` |
| 2027 | `setLotData(self, source)` |
| 2049 | `getLotData(self)` |
| 2052 | `setDeltaData(self, source)` |
| 2075 | `getDeltaData(self)` |
| 2078 | `setDeltaPctData(self, source)` |
| 2101 | `getDeltaPctData(self)` |
| 2104 | `setEnableVerticalScrollBar(self, enabled)` |
| 2109 | `setEnableSharedCrossHar(self, enabled)` |
| 2112 | `setEnableSharedCrossHair(self, enabled)` |
| 2115 | `setShowInfoOnAllPanels(self, enabled)` |
| 2119 | `RegisterYSyncGroup(self, group_id, panel)` |
| 2123 | `RegisterXSyncGroup(self, group_id, panel)` |
| 2127 | `setTradeSignals(self, signals)` |
| 2136 | `setShowTradeSignals(self, enabled)` |
| 2146 | `setEnableSharedXAxis(self, enabled)` |
| 2150 | `setEnableSharedXAxs(self, enabled)` |
| 2154 | `setEnableSharedXAxis(self, enabled)` |
| 2161 | `setEnableRangeSlider(self, enabled)` |
| 2165 | `setEnableRangeSldr(self, enabled)` |
| 2169 | `setRangeSliderHeight(self, height)` |
| 2173 | `Plot(self)` |

<a id="py95"></a>
## src/PythonPlotter/main.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/main.py)

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 1 | `hello()` |
| 4 | `print_data_info(trade_data)` |
| 8 | `print_multiple_trader_data(trader_list)` |

<a id="py96"></a>
## src/PythonPlotter/multiple_data_plotter.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/multiple_data_plotter.py)

Modül düzeyinde içe aktarılanlar — `numpy`


### MultipleDataPlotter · L31

| Satır | İşlev veya metot |
|---|---|
| 37 | `__init__(self, trader_list)` |
| 48 | `plot(self)` |
| 57 | `_print_info(self)` |
| 79 | `_plot_imgui(self)` |

<a id="py97"></a>
## src/PythonPlotter/panel.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/panel.py)

Modül düzeyinde içe aktarılanlar — `panel_data`


### Panel · L4

| Satır | İşlev veya metot |
|---|---|
| 16 | `__init__(self, panel_id, name)` |
| 27 | `AddData(self, data_id, name, data_type)` |
| 38 | `RemoveData(self, data_id)` |
| 44 | `GetDataById(self, data_id)` |
| 48 | `GetDataByName(self, name)` |
| 52 | `ResetData(self)` |
| 57 | `ResetDataById(self, data_id)` |
| 63 | `ResetDataByName(self, name)` |
| 69 | `Clear(self)` |
| 74 | `Reset(self)` |
| 81 | `data_count(self)` |
| 84 | `__repr__(self)` |

<a id="py98"></a>
## src/PythonPlotter/panel_data.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/panel_data.py)


### PanelData · L1

| Satır | İşlev veya metot |
|---|---|
| 8 | `__init__(self, data_id, name, data_type)` |
| 19 | `__repr__(self)` |

<a id="py99"></a>
## src/PythonPlotter/plotter.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/plotter.py)

Modül düzeyinde içe aktarılanlar — `__future__`, `typing`, `imgui_bundle`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 30 | `show_optimization_results(data)` |
| 71 | `_gui()` |
| 118 | `_summary_bar()` |
| 141 | `_table()` |
| 206 | `_charts()` |
| 238 | `show_single_trader_data(data)` |
| 271 | `_st_gui()` |
| 296 | `_st_header()` |
| 321 | `_st_charts()` |

<a id="py100"></a>
## src/PythonPlotter/trade_data.py

[Kaynak dosyası](../../../../AlgoTrade/src/PythonPlotter/trade_data.py)


### TradeData · L1

| Satır | İşlev veya metot |
|---|---|
| 4 | `__init__(self)` |

<a id="py101"></a>
## tools/python/filter_performans.py

[Kaynak dosyası](../../../../AlgoTrade/tools/python/filter_performans.py)

Modül düzeyinde içe aktarılanlar — `argparse`, `csv`, `operator`, `sys`, `pathlib`

### Modül işlevleri

| Satır | İşlev veya metot |
|---|---|
| 82 | `parse_args()` |
| 97 | `coerce(value)` |
| 104 | `row_matches(row, field, op, raw_value)` |
| 120 | `split_pipe_line(line)` |
| 129 | `read_txt(path)` |
| 152 | `read_csv(path)` |
| 160 | `read_rows(path)` |
| 166 | `write_csv(path, fieldnames, rows)` |
| 173 | `write_txt(path, fieldnames, rows)` |
| 198 | `write_rows(path, fieldnames, rows)` |
| 206 | `main()` |
