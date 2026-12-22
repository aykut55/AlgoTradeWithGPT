# Ayar sınıfları ve uygulama metotları — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs6"></a>
## AppConfig.cs

[src/AlgoTrade.Core/AppConfig/AppConfig.cs](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs) · 1095 kaynak satırı

<a id="cs6-7"></a>
### AppConfig

`AlgoTrade.Core.AppConfig` · `public class AppConfig` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L7)

**Özellikler**

- 9 · `public AppSettingsConfig AppSettings`
- 10 · `public ReadDataConfig ReadData`
- 11 · `public SwingAnnotationAppConfig SwingAnnotation`
- 12 · `public SingleTraderConfig SingleTrader`
- 13 · `public MultipleTraderConfig MultipleTrader`
- 14 · `public ConfirmingSingleTraderConfig ConfirmingSingleTrader`
- 15 · `public ConfirmingMultipleTraderConfig ConfirmingMultipleTrader`
- 16 · `public SingleTraderOptConfig SingleTraderOptimizer`
- 17 · `public SymbolScanConfig SymbolScan`
- 18 · `public TimeframeScanConfig TimeframeScan`
- 19 · `public MultiStrategyTimeframeScanConfig MultiStrategyTimeframeScan`
- 20 · `public SymbolTimeframeScanConfig SymbolTimeframeScan`
- 21 · `public MultiStrategySymbolScanConfig MultiStrategySymbolScan`
- 22 · `public MultiStrategySymbolTimeframeScanConfig MultiStrategySymbolTimeframeScan`
- 23 · `public QuerySymbolScanConfig QuerySymbolScan`
- 24 · `public QueryTimeframeScanConfig QueryTimeframeScan`
- 25 · `public MultiQueryTimeframeScanConfig MultiQueryTimeframeScan`
- 26 · `public QuerySymbolTimeframeScanConfig QuerySymbolTimeframeScan`
- 27 · `public MultiQuerySymbolScanConfig MultiQuerySymbolScan`
- 28 · `public MultiQuerySymbolTimeframeScanConfig MultiQuerySymbolTimeframeScan`

<a id="cs6-31"></a>
### SwingAnnotationAppConfig

`AlgoTrade.Core.AppConfig` · `public class SwingAnnotationAppConfig` · [L31](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L31)

**Özellikler**

- 33 · `public bool ShowManualMarkers`
- 34 · `public bool ShowZigZagMarkers`
- 35 · `public ZigZagExportConfig ZigZagExport`
- 36 · `public List<ZigZagProfileConfig> ZigZagProfiles`

<a id="cs6-39"></a>
### ZigZagExportConfig

`AlgoTrade.Core.AppConfig` · `public class ZigZagExportConfig` · [L39](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L39)

**Özellikler**

- 41 · `public bool Enabled`
- 42 · `public bool WriteCsv`
- 43 · `public bool WriteTxt`
- 44 · `public bool IncludeUnconfirmedLastPivot`

<a id="cs6-47"></a>
### ZigZagProfileConfig

`AlgoTrade.Core.AppConfig` · `public class ZigZagProfileConfig` · [L47](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L47)

**Özellikler**

- 49 · `public string Name`
- 50 · `public bool Enabled`
- 51 · `public bool Visible`
- 52 · `public double Deviation`
- 53 · `public int[] Color`
- 54 · `public bool ShowPivotMarkers`

<a id="cs6-61"></a>
### AppSettingsConfig

`AlgoTrade.Core.AppConfig` · `public class AppSettingsConfig` · [L61](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L61)

**Özellikler**

- 64 · `public string StockDataFile`
- 70 · `public int MenuTimeoutSeconds`
- 78 · `public string AutoRunMode`
- 86 · `public int PlotBackend`
- 89 · `public bool LightweightChartsEnabled`
- 97 · `public int PythonPlotterEnabled`
- 104 · `public bool BundleReportsEnabled`

<a id="cs6-115"></a>
### ReadDataConfig

`AlgoTrade.Core.AppConfig` · `public class ReadDataConfig` · [L115](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L115)

**Özellikler**

- 117 · `public string FilterMode`
- 118 · `public int N1`
- 119 · `public int N2`
- 120 · `public string Dt1`
- 121 · `public string Dt2`

<a id="cs6-132"></a>
### TraderExportConfig

`AlgoTrade.Core.AppConfig` · `public class TraderExportConfig` · [L132](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L132)

**Özellikler**

- 134 · `public bool ExportEnabled`
- 135 · `public string ConfigFile`
- 136 · `public string Version`

<a id="cs6-144"></a>
### StrategyRef

`AlgoTrade.Core.AppConfig` · `public class StrategyRef` · [L144](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L144)

**Özellikler**

- 146 · `public string ConfigFile`
- 147 · `public string Name`
- 148 · `public string Version`

<a id="cs6-152"></a>
### QueryRef

`AlgoTrade.Core.AppConfig` · `public class QueryRef` · [L152](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L152)

**Özellikler**

- 154 · `public string ConfigFile`
- 155 · `public string Name`
- 156 · `public string Version`

<a id="cs6-160"></a>
### EcfRef

`AlgoTrade.Core.AppConfig` · `public class EcfRef` · [L160](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L160)

**Özellikler**

- 162 · `public string ConfigFile`
- 163 · `public string Name`
- 164 · `public string Version`

<a id="cs6-168"></a>
### OptRef

`AlgoTrade.Core.AppConfig` · `public class OptRef` · [L168](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L168)

**Özellikler**

- 170 · `public string ConfigFile`
- 171 · `public string Name`
- 172 · `public string Version`

<a id="cs6-186"></a>
### TradeParamsConfig

`AlgoTrade.Core.AppConfig` · `public class TradeParamsConfig` · [L186](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L186)

**Özellikler**

- 194 · `public string MarketType`
- 196 · `public double IlkBakiye`
- 199 · `public double KontratSayisi`
- 202 · `public double LotSayisi`
- 205 · `public double HisseSayisi`
- 207 · `public double KomisyonCarpan`
- 208 · `public double KaymaMiktari`
- 210 · `public bool PyramidingEnabled`

<a id="cs6-218"></a>
### TraderSignalsConfig

`AlgoTrade.Core.AppConfig` · `public class TraderSignalsConfig` · [L218](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L218)

**Özellikler**

- 220 · `public int TimeFilterMode`
- 221 · `public bool AlEnabled`
- 222 · `public bool SatEnabled`
- 223 · `public bool FlatOlEnabled`
- 224 · `public bool PasGecEnabled`
- 225 · `public bool KarAlEnabled`
- 226 · `public bool ZararKesEnabled`
- 227 · `public bool GunSonuPozKapatEnabled`
- 228 · `public bool TimeFilteringEnabled`
- 229 · `public string StartDateTime`
- 230 · `public string StopDateTime`
- 231 · `public bool TradeStartBarIndexEnabled`
- 232 · `public int TradeStartBarIndex`

<a id="cs6-236"></a>
### TraderSaveConfig

`AlgoTrade.Core.AppConfig` · `public class TraderSaveConfig` · [L236](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L236)

**Özellikler**

- 238 · `public bool SaveStatisticsToFile`
- 239 · `public bool SaveFullStatsTxtEnabled`
- 240 · `public bool SaveFullStatsCsvEnabled`
- 241 · `public bool SaveMinimalStatsTxtEnabled`
- 242 · `public bool SaveMinimalStatsCsvEnabled`
- 243 · `public bool SaveFullListsTxtEnabled`
- 244 · `public bool SaveFullListsCsvEnabled`
- 245 · `public bool SaveMinimalListsTxtEnabled`
- 246 · `public bool SaveMinimalListsCsvEnabled`
- 247 · `public bool SaveFullStatsTxtFormattedEnabled`
- 248 · `public bool SaveMinimalStatsTxtFormattedEnabled`
- 249 · `public bool SaveGridStatsTxtEnabled`
- 250 · `public bool SaveMinimalGridStatsTxtEnabled`
- 251 · `public bool SavePerformansTxtEnabled`
- 252 · `public bool SavePerformansCsvEnabled`
- 255 · `public string FullStatsTxtFileName`
- 256 · `public string FullStatsCsvFileName`
- 257 · `public string MinimalStatsTxtFileName`
- 258 · `public string MinimalStatsCsvFileName`
- 259 · `public string FullListsTxtFileName`
- 260 · `public string FullListsCsvFileName`
- 261 · `public string MinimalListsTxtFileName`
- 262 · `public string MinimalListsCsvFileName`
- 263 · `public string FullStatsTxtFormattedFileName`
- 264 · `public string MinimalStatsTxtFormattedFileName`
- 265 · `public string GridStatsTxtFileName`
- 266 · `public string MinimalGridStatsTxtFileName`
- 267 · `public string PerformansTxtFileName`
- 268 · `public string PerformansCsvFileName`

<a id="cs6-272"></a>
### TraderPlotConfig

`AlgoTrade.Core.AppConfig` · `public class TraderPlotConfig` · [L272](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L272)

**Özellikler**

- 274 · `public bool PlotEnabled`

<a id="cs6-278"></a>
### TraderOptimizationConfig

`AlgoTrade.Core.AppConfig` · `public class TraderOptimizationConfig` · [L278](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L278)

**Özellikler**

- 280 · `public bool OptimizationEnabled`

<a id="cs6-287"></a>
### SingleTraderConfig

`AlgoTrade.Core.AppConfig` · `public class SingleTraderConfig` · [L287](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L287)

**Özellikler**

- 290 · `public string RunMode`
- 292 · `public StrategyRef Strategy`
- 293 · `public QueryRef? Query`
- 294 · `public EcfRef? EquityCurveFilter`
- 295 · `public TradeParamsConfig TradeParams`
- 296 · `public TraderSignalsConfig Signals`
- 297 · `public TraderPlotConfig Plot`
- 298 · `public TraderOptimizationConfig Optimization`
- 299 · `public TraderSaveConfig Save`
- 300 · `public TraderExportConfig? Export`

<a id="cs6-311"></a>
### MultipleTraderSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultipleTraderSaveConfig` · [L311](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L311)

**Özellikler**

- 313 · `public bool SaveStatisticsToFile`
- 314 · `public bool SaveMultipleTraderListsTxtEnabled`
- 315 · `public bool SaveMultipleTraderListsCsvEnabled`
- 316 · `public string MultipleTraderListsTxtFileName`
- 317 · `public string MultipleTraderListsCsvFileName`
- 320 · `public bool WriteChildTradersDataToFiles`
- 327 · `public string FilePrefix`

<a id="cs6-340"></a>
### ConsensusConfig

`AlgoTrade.Core.AppConfig` · `public class ConsensusConfig` · [L340](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L340)

**Özellikler**

- 342 · `public string Mode`
- 343 · `public int MinNetCount`

<a id="cs6-351"></a>
### MainTraderConfig

`AlgoTrade.Core.AppConfig` · `public class MainTraderConfig` · [L351](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L351)

**Özellikler**

- 353 · `public EcfRef? EquityCurveFilter`
- 354 · `public TradeParamsConfig TradeParams`
- 355 · `public TraderSignalsConfig Signals`
- 356 · `public TraderPlotConfig Plot`
- 357 · `public TraderOptimizationConfig Optimization`
- 358 · `public TraderSaveConfig Save`
- 359 · `public TraderExportConfig? Export`

<a id="cs6-366"></a>
### ChildTraderEntry

`AlgoTrade.Core.AppConfig` · `public class ChildTraderEntry` · [L366](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L366)

**Özellikler**

- 368 · `public int ChildId`
- 369 · `public StrategyRef Strategy`
- 370 · `public QueryRef? Query`
- 371 · `public EcfRef? EquityCurveFilter`
- 372 · `public TraderSignalsConfig Signals`
- 373 · `public TraderPlotConfig Plot`
- 374 · `public TraderOptimizationConfig Optimization`
- 375 · `public TraderSaveConfig Save`
- 376 · `public TraderExportConfig? Export`

<a id="cs6-379"></a>
### MultipleTraderConfig

`AlgoTrade.Core.AppConfig` · `public class MultipleTraderConfig` · [L379](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L379)

**Özellikler**

- 382 · `public string RunMode`
- 385 · `public MultipleTraderSaveConfig Save`
- 388 · `public TraderExportConfig? Export`
- 391 · `public ConsensusConfig Consensus`
- 394 · `public MainTraderConfig MainTrader`
- 400 · `public List<ChildTraderEntry> ChildTraders`

<a id="cs6-412"></a>
### ConfirmingSingleTraderSaveConfig

`AlgoTrade.Core.AppConfig` · `public class ConfirmingSingleTraderSaveConfig` · [L412](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L412)

**Özellikler**

- 414 · `public bool SaveStatisticsToFile`
- 415 · `public bool SaveConfirmingSingleTraderListsTxtEnabled`
- 416 · `public bool SaveConfirmingSingleTraderListsCsvEnabled`
- 417 · `public string ConfirmingSingleTraderListsTxtFileName`
- 418 · `public string ConfirmingSingleTraderListsCsvFileName`
- 425 · `public string FilePrefix`

<a id="cs6-429"></a>
### SignalTraderConfig

`AlgoTrade.Core.AppConfig` · `public class SignalTraderConfig` · [L429](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L429)

**Özellikler**

- 431 · `public StrategyRef Strategy`
- 432 · `public TraderSignalsConfig Signals`
- 433 · `public TraderPlotConfig Plot`
- 434 · `public TraderSaveConfig Save`
- 435 · `public TraderExportConfig? Export`

<a id="cs6-443"></a>
### ConfirmationConfig

`AlgoTrade.Core.AppConfig` · `public class ConfirmationConfig` · [L443](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L443)

**Özellikler**

- 445 · `public bool ThresholdIsPercentage`
- 446 · `public double ProfitThreshold`
- 447 · `public double LossThreshold`
- 448 · `public string Trigger`
- 449 · `public string ConflictMode`
- 450 · `public bool FlattenImmediatelyOnFlatSignal`

<a id="cs6-457"></a>
### ConfirmingMainTraderConfig

`AlgoTrade.Core.AppConfig` · `public class ConfirmingMainTraderConfig` · [L457](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L457)

**Özellikler**

- 459 · `public EcfRef? EquityCurveFilter`
- 460 · `public TradeParamsConfig TradeParams`
- 461 · `public TraderSignalsConfig Signals`
- 462 · `public TraderPlotConfig Plot`
- 463 · `public TraderSaveConfig Save`
- 464 · `public TraderExportConfig? Export`

<a id="cs6-467"></a>
### ConfirmingSingleTraderConfig

`AlgoTrade.Core.AppConfig` · `public class ConfirmingSingleTraderConfig` · [L467](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L467)

**Özellikler**

- 470 · `public string RunMode`
- 472 · `public ConfirmingSingleTraderSaveConfig Save`
- 473 · `public SignalTraderConfig SignalTrader`
- 474 · `public ConfirmationConfig Confirmation`
- 475 · `public ConfirmingMainTraderConfig MainTrader`

<a id="cs6-486"></a>
### ConfirmingMultipleTraderSaveConfig

`AlgoTrade.Core.AppConfig` · `public class ConfirmingMultipleTraderSaveConfig` · [L486](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L486)

**Özellikler**

- 488 · `public bool SaveStatisticsToFile`
- 489 · `public bool SaveConfirmingMultipleTraderListsTxtEnabled`
- 490 · `public bool SaveConfirmingMultipleTraderListsCsvEnabled`
- 491 · `public string ConfirmingMultipleTraderListsTxtFileName`
- 492 · `public string ConfirmingMultipleTraderListsCsvFileName`
- 495 · `public string FilePrefix`
- 498 · `public bool WriteSignalMultipleTraderListsToFiles`
- 501 · `public bool WriteSignalChildTradersDataToFiles`

<a id="cs6-510"></a>
### ConfirmingMultipleTraderConfig

`AlgoTrade.Core.AppConfig` · `public class ConfirmingMultipleTraderConfig` · [L510](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L510)

**Özellikler**

- 513 · `public string RunMode`
- 515 · `public ConfirmingMultipleTraderSaveConfig Save`
- 518 · `public ConsensusConfig Consensus`
- 520 · `public ConfirmationConfig Confirmation`
- 521 · `public ConfirmingMainTraderConfig MainTrader`
- 524 · `public List<ChildTraderEntry> ChildTraders`

<a id="cs6-531"></a>
### SingleTraderOptConfig

`AlgoTrade.Core.AppConfig` · `public class SingleTraderOptConfig` · [L531](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L531)

**Özellikler**

- 533 · `public OptRef Optimization`
- 534 · `public StrategyRef Strategy`
- 535 · `public SingleTraderOptRangeConfig Range`
- 536 · `public TradeParamsConfig TradeParams`
- 537 · `public EcfRef? EquityCurveFilter`
- 538 · `public TraderSignalsConfig Signals`
- 539 · `public SingleTraderOptSaveConfig Save`
- 540 · `public TraderExportConfig? Export`
- 541 · `public SingleTraderOptSortConfig Sort`
- 542 · `public SingleTraderOptTraderConfig SingleTrader`

<a id="cs6-545"></a>
### SingleTraderOptRangeConfig

`AlgoTrade.Core.AppConfig` · `public class SingleTraderOptRangeConfig` · [L545](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L545)

**Özellikler**

- 547 · `public int OptimizationFrom`
- 548 · `public int OptimizationTo`

<a id="cs6-551"></a>
### SingleTraderOptSaveConfig

`AlgoTrade.Core.AppConfig` · `public class SingleTraderOptSaveConfig` · [L551](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L551)

**Özellikler**

- 553 · `public bool CsvFileLoggingEnabled`
- 554 · `public bool TxtFileLoggingEnabled`
- 555 · `public bool StatisticsExporterConfigFileEnabled`
- 556 · `public string CsvFileName`
- 557 · `public string TxtFileName`
- 558 · `public string StatisticsExporterConfigFile`
- 559 · `public bool AppendEnabled`
- 561 · `public int FileFlushIntervalMs`

<a id="cs6-564"></a>
### SingleTraderOptSortConfig

`AlgoTrade.Core.AppConfig` · `public class SingleTraderOptSortConfig` · [L564](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L564)

**Özellikler**

- 566 · `public string SortField`
- 567 · `public string SortedCsvFileName`
- 568 · `public string SortedTxtFileName`
- 571 · `public string SortField2`
- 572 · `public string SortedCsvFileName2`
- 573 · `public string SortedTxtFileName2`
- 576 · `public string SortField3`
- 577 · `public string SortedCsvFileName3`
- 578 · `public string SortedTxtFileName3`

<a id="cs6-582"></a>
### SingleTraderOptTraderConfig

`AlgoTrade.Core.AppConfig` · `public class SingleTraderOptTraderConfig` · [L582](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L582)

**Özellikler**

- 584 · `public TraderPlotConfig Plot`
- 585 · `public TraderOptimizationConfig Optimization`
- 586 · `public TraderSaveConfig Save`
- 587 · `public TraderExportConfig? Export`

<a id="cs6-600"></a>
### SymbolScanConfig

`AlgoTrade.Core.AppConfig` · `public class SymbolScanConfig` · [L600](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L600)

**Özellikler**

- 603 · `public string DataFolder`
- 606 · `public bool AutoDiscover`
- 609 · `public List<string> SymbolList`
- 611 · `public StrategyRef Strategy`
- 612 · `public TradeParamsConfig TradeParams`
- 613 · `public TraderSignalsConfig Signals`
- 614 · `public ReadDataConfig ReadData`
- 617 · `public bool WriteFullStatsPerSymbol`
- 619 · `public SymbolScanSortConfig Sort`
- 620 · `public SymbolScanSaveConfig Save`

<a id="cs6-623"></a>
### SymbolScanSortConfig

`AlgoTrade.Core.AppConfig` · `public class SymbolScanSortConfig` · [L623](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L623)

**Özellikler**

- 626 · `public string SortField`
- 627 · `public bool SortDescending`

<a id="cs6-630"></a>
### SymbolScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class SymbolScanSaveConfig` · [L630](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L630)

**Özellikler**

- 632 · `public string CsvFileName`
- 633 · `public string TxtFileName`
- 634 · `public string SortedCsvFileName`
- 635 · `public string SortedTxtFileName`

<a id="cs6-648"></a>
### TimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class TimeframeScanConfig` · [L648](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L648)

**Özellikler**

- 651 · `public string BaseFolder`
- 654 · `public string Symbol`
- 657 · `public List<string> Timeframes`
- 659 · `public StrategyRef Strategy`
- 660 · `public TradeParamsConfig TradeParams`
- 661 · `public TraderSignalsConfig Signals`
- 662 · `public ReadDataConfig ReadData`
- 665 · `public bool WriteFullStatsPerTimeframe`
- 667 · `public TimeframeScanSortConfig Sort`
- 668 · `public TimeframeScanSaveConfig Save`

<a id="cs6-671"></a>
### TimeframeScanSortConfig

`AlgoTrade.Core.AppConfig` · `public class TimeframeScanSortConfig` · [L671](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L671)

**Özellikler**

- 673 · `public string SortField`
- 674 · `public bool SortDescending`

<a id="cs6-677"></a>
### TimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class TimeframeScanSaveConfig` · [L677](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L677)

**Özellikler**

- 679 · `public string CsvFileName`
- 680 · `public string TxtFileName`
- 681 · `public string SortedCsvFileName`
- 682 · `public string SortedTxtFileName`

<a id="cs6-697"></a>
### MultiStrategyTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategyTimeframeScanConfig` · [L697](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L697)

**Özellikler**

- 700 · `public string BaseFolder`
- 703 · `public string Symbol`
- 706 · `public List<string> Timeframes`
- 709 · `public MultipleTraderConfig MultipleTrader`
- 711 · `public ReadDataConfig ReadData`
- 713 · `public MultiStrategyTimeframeScanSortConfig Sort`
- 714 · `public MultiStrategyTimeframeScanSaveConfig Save`

<a id="cs6-717"></a>
### MultiStrategyTimeframeScanSortConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategyTimeframeScanSortConfig` · [L717](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L717)

**Özellikler**

- 719 · `public string SortField`
- 720 · `public bool SortDescending`

<a id="cs6-723"></a>
### MultiStrategyTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategyTimeframeScanSaveConfig` · [L723](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L723)

**Özellikler**

- 725 · `public string CsvFileName`
- 726 · `public string TxtFileName`
- 727 · `public string SortedCsvFileName`
- 728 · `public string SortedTxtFileName`

<a id="cs6-742"></a>
### SymbolTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class SymbolTimeframeScanConfig` · [L742](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L742)

**Özellikler**

- 745 · `public string BaseFolder`
- 748 · `public bool AutoDiscover`
- 751 · `public string ReferenceTimeframe`
- 754 · `public List<string> SymbolList`
- 757 · `public List<string> Timeframes`
- 759 · `public StrategyRef Strategy`
- 760 · `public TradeParamsConfig TradeParams`
- 761 · `public TraderSignalsConfig Signals`
- 762 · `public ReadDataConfig ReadData`
- 765 · `public bool WriteFullStatsPerCell`
- 767 · `public SymbolTimeframeScanSortConfig Sort`
- 768 · `public SymbolTimeframeScanSaveConfig Save`

<a id="cs6-771"></a>
### SymbolTimeframeScanSortConfig

`AlgoTrade.Core.AppConfig` · `public class SymbolTimeframeScanSortConfig` · [L771](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L771)

**Özellikler**

- 773 · `public string SortField`
- 774 · `public bool SortDescending`

<a id="cs6-777"></a>
### SymbolTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class SymbolTimeframeScanSaveConfig` · [L777](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L777)

**Özellikler**

- 779 · `public string CsvFileName`
- 780 · `public string TxtFileName`
- 781 · `public string SortedCsvFileName`
- 782 · `public string SortedTxtFileName`

<a id="cs6-798"></a>
### MultiStrategySymbolScanConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategySymbolScanConfig` · [L798](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L798)

**Özellikler**

- 801 · `public string DataFolder`
- 804 · `public bool AutoDiscover`
- 807 · `public List<string> SymbolList`
- 810 · `public MultipleTraderConfig MultipleTrader`
- 812 · `public ReadDataConfig ReadData`
- 814 · `public MultiStrategySymbolScanSortConfig Sort`
- 815 · `public MultiStrategySymbolScanSaveConfig Save`

<a id="cs6-818"></a>
### MultiStrategySymbolScanSortConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategySymbolScanSortConfig` · [L818](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L818)

**Özellikler**

- 820 · `public string SortField`
- 821 · `public bool SortDescending`

<a id="cs6-824"></a>
### MultiStrategySymbolScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategySymbolScanSaveConfig` · [L824](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L824)

**Özellikler**

- 826 · `public string CsvFileName`
- 827 · `public string TxtFileName`
- 828 · `public string SortedCsvFileName`
- 829 · `public string SortedTxtFileName`

<a id="cs6-844"></a>
### MultiStrategySymbolTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategySymbolTimeframeScanConfig` · [L844](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L844)

**Özellikler**

- 847 · `public string BaseFolder`
- 850 · `public bool AutoDiscover`
- 853 · `public string ReferenceTimeframe`
- 856 · `public List<string> SymbolList`
- 859 · `public List<string> Timeframes`
- 862 · `public MultipleTraderConfig MultipleTrader`
- 864 · `public ReadDataConfig ReadData`
- 866 · `public MultiStrategySymbolTimeframeScanSortConfig Sort`
- 867 · `public MultiStrategySymbolTimeframeScanSaveConfig Save`

<a id="cs6-870"></a>
### MultiStrategySymbolTimeframeScanSortConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategySymbolTimeframeScanSortConfig` · [L870](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L870)

**Özellikler**

- 872 · `public string SortField`
- 873 · `public bool SortDescending`

<a id="cs6-876"></a>
### MultiStrategySymbolTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultiStrategySymbolTimeframeScanSaveConfig` · [L876](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L876)

**Özellikler**

- 878 · `public string CsvFileName`
- 879 · `public string TxtFileName`
- 880 · `public string SortedCsvFileName`
- 881 · `public string SortedTxtFileName`

<a id="cs6-895"></a>
### QuerySymbolScanConfig

`AlgoTrade.Core.AppConfig` · `public class QuerySymbolScanConfig` · [L895](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L895)

**Özellikler**

- 898 · `public string DataFolder`
- 901 · `public bool AutoDiscover`
- 904 · `public List<string> SymbolList`
- 906 · `public QueryRef Query`
- 907 · `public ReadDataConfig ReadData`
- 909 · `public QuerySymbolScanSaveConfig Save`

<a id="cs6-912"></a>
### QuerySymbolScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class QuerySymbolScanSaveConfig` · [L912](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L912)

**Özellikler**

- 914 · `public string CsvFileName`
- 915 · `public string TxtFileName`

<a id="cs6-927"></a>
### QueryTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class QueryTimeframeScanConfig` · [L927](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L927)

**Özellikler**

- 930 · `public string BaseFolder`
- 933 · `public string Symbol`
- 936 · `public List<string> Timeframes`
- 938 · `public QueryRef Query`
- 939 · `public ReadDataConfig ReadData`
- 941 · `public QueryTimeframeScanSaveConfig Save`

<a id="cs6-944"></a>
### QueryTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class QueryTimeframeScanSaveConfig` · [L944](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L944)

**Özellikler**

- 946 · `public string CsvFileName`
- 947 · `public string TxtFileName`

<a id="cs6-959"></a>
### MultiQueryTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class MultiQueryTimeframeScanConfig` · [L959](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L959)

**Özellikler**

- 962 · `public string BaseFolder`
- 965 · `public string Symbol`
- 968 · `public List<string> Timeframes`
- 971 · `public List<QueryRef> Queries`
- 973 · `public ReadDataConfig ReadData`
- 975 · `public MultiQueryTimeframeScanSaveConfig Save`

<a id="cs6-978"></a>
### MultiQueryTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultiQueryTimeframeScanSaveConfig` · [L978](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L978)

**Özellikler**

- 980 · `public string CsvFileName`
- 981 · `public string TxtFileName`

<a id="cs6-992"></a>
### QuerySymbolTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class QuerySymbolTimeframeScanConfig` · [L992](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L992)

**Özellikler**

- 995 · `public string BaseFolder`
- 998 · `public bool AutoDiscover`
- 1001 · `public string ReferenceTimeframe`
- 1004 · `public List<string> SymbolList`
- 1007 · `public List<string> Timeframes`
- 1009 · `public QueryRef Query`
- 1010 · `public ReadDataConfig ReadData`
- 1012 · `public QuerySymbolTimeframeScanSaveConfig Save`

<a id="cs6-1015"></a>
### QuerySymbolTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class QuerySymbolTimeframeScanSaveConfig` · [L1015](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L1015)

**Özellikler**

- 1017 · `public string CsvFileName`
- 1018 · `public string TxtFileName`

<a id="cs6-1030"></a>
### MultiQuerySymbolScanConfig

`AlgoTrade.Core.AppConfig` · `public class MultiQuerySymbolScanConfig` · [L1030](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L1030)

**Özellikler**

- 1033 · `public string DataFolder`
- 1036 · `public bool AutoDiscover`
- 1039 · `public List<string> SymbolList`
- 1042 · `public List<QueryRef> Queries`
- 1044 · `public ReadDataConfig ReadData`
- 1046 · `public MultiQuerySymbolScanSaveConfig Save`

<a id="cs6-1049"></a>
### MultiQuerySymbolScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultiQuerySymbolScanSaveConfig` · [L1049](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L1049)

**Özellikler**

- 1051 · `public string CsvFileName`
- 1052 · `public string TxtFileName`

<a id="cs6-1065"></a>
### MultiQuerySymbolTimeframeScanConfig

`AlgoTrade.Core.AppConfig` · `public class MultiQuerySymbolTimeframeScanConfig` · [L1065](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L1065)

**Özellikler**

- 1068 · `public string BaseFolder`
- 1071 · `public bool AutoDiscover`
- 1074 · `public string ReferenceTimeframe`
- 1077 · `public List<string> SymbolList`
- 1080 · `public List<string> Timeframes`
- 1083 · `public List<QueryRef> Queries`
- 1085 · `public ReadDataConfig ReadData`
- 1087 · `public MultiQuerySymbolTimeframeScanSaveConfig Save`

<a id="cs6-1090"></a>
### MultiQuerySymbolTimeframeScanSaveConfig

`AlgoTrade.Core.AppConfig` · `public class MultiQuerySymbolTimeframeScanSaveConfig` · [L1090](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfig.cs#L1090)

**Özellikler**

- 1092 · `public string CsvFileName`
- 1093 · `public string TxtFileName`

<a id="cs7"></a>
## AppConfigApplier.cs

[src/AlgoTrade.Core/AppConfig/AppConfigApplier.cs](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigApplier.cs) · 1422 kaynak satırı

<a id="cs7-16"></a>
### AppConfigApplier

`AlgoTrade.Core.AppConfig` · `public static class AppConfigApplier` · [L16](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigApplier.cs#L16)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 25 | `public static string` | `ApplyAppSettings(AppSettingsConfig cfg)` |
| 32 | `public static void` | `ApplySingleTrader(AlgoTrader algoTrader, SingleTraderConfig cfg, string configsDir)` |
| 139 | `public static void` | `ApplyMultipleTrader(AlgoTrader algoTrader, MultipleTraderConfig cfg, string configsDir)` |
| 434 | `public static void` | `ApplyConfirmingSingleTrader(AlgoTrader algoTrader, ConfirmingSingleTraderConfig cfg, string configsDir)` |
| 623 | `public static void` | `ApplyConfirmingMultipleTrader(AlgoTrader algoTrader, ConfirmingMultipleTraderConfig cfg, string configsDir)` |
| 873 | `public static void` | `ApplySingleTraderOpt(AlgoTrader algoTrader, SingleTraderOptConfig cfg, string configsDir)` |
| 1019 | `public static SymbolScanOptions` | `BuildSymbolScanOptions(SymbolScanConfig cfg, string configsDir)` |
| 1062 | `public static TimeframeScannerOptions` | `BuildTimeframeScanOptions(TimeframeScanConfig cfg, string configsDir)` |
| 1105 | `public static SymbolTimeframeScanOptions` | `BuildSymbolTimeframeScanOptions(SymbolTimeframeScanConfig cfg, string configsDir)` |
| 1154 | `public static QuerySymbolScanOptions` | `BuildQuerySymbolScanOptions(QuerySymbolScanConfig cfg, string configsDir)` |
| 1189 | `public static QueryTimeframeScannerOptions` | `BuildQueryTimeframeScanOptions(QueryTimeframeScanConfig cfg, string configsDir)` |
| 1226 | `public static MultiQueryTimeframeScannerOptions` | `BuildMultiQueryTimeframeScanOptions(MultiQueryTimeframeScanConfig cfg, string configsDir)` |
| 1254 | `public static QuerySymbolTimeframeScannerOptions` | `BuildQuerySymbolTimeframeScanOptions(QuerySymbolTimeframeScanConfig cfg, string configsDir)` |
| 1292 | `public static MultiQuerySymbolScannerOptions` | `BuildMultiQuerySymbolScanOptions(MultiQuerySymbolScanConfig cfg, string configsDir)` |
| 1320 | `public static MultiQuerySymbolTimeframeScannerOptions` | `BuildMultiQuerySymbolTimeframeScanOptions(MultiQuerySymbolTimeframeScanConfig cfg, string configsDir)` |
| 1347 | `private static List<QueryEntry>` | `BuildQueryEntries(List<QueryRef> queryRefs, string configsDir)` |
| 1379 | `public static InitialTradeParams` | `BuildInitialTradeParams(TradeParamsConfig cfg)` |

<a id="cs8"></a>
## AppConfigLoader.cs

[src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs) · 170 kaynak satırı

<a id="cs8-6"></a>
### AppConfigLoader

`AlgoTrade.Core.AppConfig` · `public static class AppConfigLoader` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigLoader.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 22 | `public static AppConfig` | `Load(string filePath)` |
| 46 | `public static void` | `Save(AppConfig config, string filePath)` |
| 56 | `public static void` | `CreateSampleIfNotExists(string filePath)` |
| 67 | `private static AppConfig` | `CreateDefault()` |

**Alanlar**

- 8 · `private static readonly JsonSerializerOptions _options`

<a id="cs9"></a>
## SwingAnnotationConfig.cs

[src/AlgoTrade.Core/AppConfig/SwingAnnotationConfig.cs](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/SwingAnnotationConfig.cs) · 60 kaynak satırı

<a id="cs9-5"></a>
### SwingAnnotationConfig

`AlgoTrade.Core.AppConfig` · `public sealed class SwingAnnotationConfig` · [L5](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/SwingAnnotationConfig.cs#L5)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 10 | `public static SwingAnnotationConfig` | `Load(string path)` |
| 21 | `private void` | `Validate()` |

**Özellikler**

- 7 · `public SwingAnnotationWindowConfig Window`
- 8 · `public SwingAnnotationRenderingConfig Rendering`

<a id="cs9-41"></a>
### SwingAnnotationWindowConfig

`AlgoTrade.Core.AppConfig` · `public sealed class SwingAnnotationWindowConfig` · [L41](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/SwingAnnotationConfig.cs#L41)

**Özellikler**

- 43 · `public string InitialViewMode`
- 44 · `public int InitialWidthBars`
- 45 · `public int NavigationStepBars`
- 46 · `public int InitialOffsetBars`
- 47 · `public int MinimumWidthBars`
- 48 · `public int MaximumWidthBars`
- 49 · `public bool ClampLastWindowToData`
- 50 · `public bool AutoSaveOnWindowChange`
- 51 · `public int[] Presets`

<a id="cs9-54"></a>
### SwingAnnotationRenderingConfig

`AlgoTrade.Core.AppConfig` · `public sealed class SwingAnnotationRenderingConfig` · [L54](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/SwingAnnotationConfig.cs#L54)

**Özellikler**

- 56 · `public int MaxCandlesWithoutAggregation`
- 57 · `public bool LoadVolume`
- 58 · `public bool LoadSize`

<a id="cs10"></a>
## AppSettings.cs

[src/AlgoTrade.Core/AppSettings.cs](../../../../AlgoTrade/src/AlgoTrade.Core/AppSettings.cs) · 123 kaynak satırı

<a id="cs10-6"></a>
### AppSettings

`AlgoTrade.Core` · `public static class AppSettings` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/AppSettings.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 83 | `public static string?` | `ResolvePythonDll()` |
| 111 | `public static void` | `EnsureDirectories()` |

**Özellikler**

- 12 · `public static string RootDir`
- 13 · `public static string InputsDir`
- 14 · `public static string ConfigsDir`
- 15 · `public static string ScriptsDir`
- 21 · `public static string PythonScriptsDir`
- 23 · `public static string DearPyGuiDataPlotterDir`
- 29 · `public static string DearImGuiBundleDataPlotterDir`
- 35 · `private static string PythonRuntimeDataDir`
- 44 · `public static string DearPyGuiPlotterBundleDir`
- 50 · `public static string DearImGuiBundlePlotterBundleDir`
- 57 · `public static string PythonPlotterBundleDir`
- 63 · `public static string OfflineReplayDir`
- 65 · `public static string OutputsDir`
- 66 · `public static string LogsDir`
- 67 · `public static string OptLogsDir`
- 68 · `public static string ScanLogsDir`
- 74 · `public static string VenvDir`

**Alanlar**

- 8 · `private static readonly string _baseDir`
