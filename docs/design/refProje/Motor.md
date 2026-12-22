# AlgoTrader, yürütücüler ve optimizasyon — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs42"></a>
## AlgoTrader.cs

[src/AlgoTrade.Core/Trading/AlgoTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs) · 3542 kaynak satırı

<a id="cs42-21"></a>
### TraderApplyMode

`AlgoTrade.Core.Trading` · `public enum TraderApplyMode` · [L21](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L21)

`SingleTrader` · `MultipleTrader` · `SingleTraderOptimizer`

<a id="cs42-28"></a>
### AlgoTrader

`AlgoTrade.Core.Trading` · `public class AlgoTrader : MarketDataProvider, IDisposable` · [L28](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L28)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 153 | `public` | `AlgoTrader(string name)` |
| 158 | `private void` | `OnSingleTraderReset(SingleTrader trader, int mode)` |
| 163 | `private void` | `OnSingleTraderInit(SingleTrader trader, int mode)` |
| 168 | `private void` | `OnSingleTraderRun(SingleTrader trader, int mode)` |
| 173 | `private void` | `OnSingleTraderFinal(SingleTrader trader, int mode)` |
| 180 | `private void` | `OnSingleTraderBeforeOrder(SingleTrader trader, int barIndex)` |
| 188 | `private void` | `OnSingleTraderNotifySignal(SingleTrader trader, string signal, int barIndex)` |
| 195 | `private void` | `OnSingleTraderAfterOrder(SingleTrader trader, int barIndex)` |
| 200 | `private void` | `OnSingleTraderProgress(SingleTrader trader, int currentBar, int totalBars, double percentage)` |
| 224 | `private void` | `OnApplyUserFlags(SingleTrader trader)` |
| 347 | `private void` | `OnApplyUserFlags2(SingleTrader trader, TraderApplyMode mode)` |
| 521 | `public void` | `SetSingleTraderConfigureEquityCurveFilter(SingleTrader trader, int id = 0)` |
| 546 | `public IStrategy` | `GetStrategy(int id)` |
| 559 | `public IQuery` | `GetQuery(int id)` |
| 572 | `public void` | `Start()` |
| 578 | `public void` | `Stop()` |
| 584 | `public int` | `DeleteAllFilesInDirectory(string directoryPath, bool includeSubdirectories = false)` |
| 605 | `public void` | `SetData(List<StockData> data)` |
| 610 | `public void` | `RegisterLogger(LogManager logger)` |
| 615 | `public void` | `RegisterTimer(TimeManager timer)` |
| 620 | `public void` | `ConfigureStrategy(string strategyName, Dictionary<string, object> parameters)` |
| 634 | `public void` | `ConfigureStrategyFromConfig(string configFilePath, string strategyName, string? version = null)` |
| 655 | `public void` | `ConfigureQuery(string queryName, Dictionary<string, object> parameters)` |
| 666 | `public void` | `SetQueryEnabled(bool enabled)` |
| 671 | `public void` | `ConfigureQueryFromConfig(string configFilePath, string queryName, string? version = null)` |
| 692 | `public void` | `ConfigureEquityCurveFilterFromConfig(string configFilePath, string version, int id = 0)` |
| 716 | `public IndicatorManager` | `CreateIndicators()` |
| 731 | `public IStrategy` | `CreateConfiguredStrategy(IndicatorManager indicators)` |
| 743 | `public IQuery?` | `CreateConfiguredQuery(IndicatorManager indicators)` |
| 762 | `public void` | `AddStrategyConfig(int id, string strategyName, Dictionary<string, object> parameters)` |
| 767 | `public void` | `ClearStrategyConfigs()` |
| 772 | `public void` | `ConfigureStrategiesFromConfig(string configFilePath, List<(string name, string version)> selections)` |
| 794 | `public void` | `AddQueryConfig(int id, string queryName, Dictionary<string, object> parameters)` |
| 799 | `public void` | `ClearQueryConfigs()` |
| 804 | `public void` | `ConfigureQueriesFromConfig(string configFilePath, List<(string name, string version)> selections)` |
| 826 | `public void` | `AddEquityCurveFilterConfig(int id, bool enabled, bool thresholdTypeIsPercent, double profitThreshold, double lossThreshold, ConfirmationTrigger trigger)` |
| 831 | `public void` | `ClearEquityCurveFilterConfigs()` |
| 840 | `public void` | `AddChildTraderConfig(ChildTraderConfigEntry entry)` |
| 845 | `public void` | `ClearChildTraderConfigs()` |
| 854 | `public void` | `SetChildTraderCount(int count, Action<ChildTraderConfigEntry, int>? configure = null)` |
| 876 | `public void` | `SetSingleTraderTradeParams(InitialTradeParams config)` |
| 885 | `public void` | `SetSingleTraderSignalsConfig(SingleTraderSignalsConfig config)` |
| 890 | `public void` | `SetSingleTraderSaveConfig(SingleTraderSaveConfig config)` |
| 895 | `public void` | `SetMultipleTraderSaveConfig(MultipleTraderObjectSaveConfig config)` |
| 900 | `public void` | `SetMultipleTraderConsensusConfig(MultipleTraderConsensusConfig config)` |
| 909 | `public void` | `SetConfirmingSingleTraderSaveConfig(ConfirmingSingleTraderObjectSaveConfig config)` |
| 914 | `public void` | `SetConfirmingSingleTraderConfirmationConfig(ConfirmingSingleTraderConfirmationConfig config)` |
| 920 | `public void` | `SetConfirmingSignalTraderSignalsConfig(SingleTraderSignalsConfig config)` |
| 925 | `public void` | `SetConfirmingSignalTraderSaveConfig(SingleTraderSaveConfig config)` |
| 930 | `public void` | `SetConfirmingSignalTraderPlotConfig(SingleTraderPlotConfig config)` |
| 935 | `public void` | `SetConfirmingSignalTraderExportConfig(SingleTraderExportConfig config)` |
| 945 | `private void` | `ApplyConfirmingSignalTraderFlagsConfigs(SingleTrader trader)` |
| 1026 | `public void` | `SetConfirmingMultipleTraderSaveConfig(ConfirmingMultipleTraderObjectSaveConfig config)` |
| 1031 | `public void` | `SetConfirmingMultipleTraderConfirmationConfig(ConfirmingMultipleTraderConfirmationConfig config)` |
| 1036 | `public void` | `SetSingleTraderPlotConfig(SingleTraderPlotConfig config)` |
| 1041 | `public void` | `SetSingleTraderExportConfig(SingleTraderExportConfig config)` |
| 1046 | `public void` | `SetSingleTraderOptimizationConfig(SingleTraderOptimizationConfig config)` |
| 1051 | `public void` | `SetSingleTraderOptSignalsConfig(SingleTraderSignalsConfig config)` |
| 1056 | `public void` | `SetSingleTraderOptLogConfig(SingleTraderOptLogConfig config)` |
| 1061 | `public void` | `SetSingleTraderOptSortOutputConfig(SingleTraderOptSortOutputConfig config)` |
| 1070 | `private void` | `ApplySingleTraderFlagsConfigs(SingleTrader trader)` |
| 1156 | `public void` | `AddOptimizationParameterRange(string name, double min, double max, double step)` |
| 1161 | `public void` | `ClearOptimizationParameterRanges()` |
| 1166 | `public void` | `SetOptimizationStrategyFactory(StrategyFactory factory)` |
| 1171 | `public void` | `SetSingleTraderOptRangeConfig(SingleTraderOptRangeConfig config)` |
| 1176 | `public void` | `SetSingleTraderOptTradeParamsConfig(SingleTraderOptTradeParamsConfig config)` |
| 1181 | `public IStrategy` | `CreateStrategyFromRegistry(List<StockData> data, IndicatorManager ind, string strategyName, Dictionary<string, object> parameters)` |
| 1186 | `public void` | `ConfigureOptimizationFromConfig(string configFilePath, string strategyName, string? version = null)` |
| 1227 | `public void` | `Reset()` |
| 1254 | `public void` | `Initialize()` |
| 1261 | `public async Task` | `RunSingleTraderWithProgressAsync(CancellationToken cancellationToken = default)` |
| 1557 | `public async Task<SingleTrader>` | `RunIndependentSingleTraderAsync( int id, string label, string strategyName, Dictionary<string, object> strategyParams, AlgoTrade.Core.Trading.OptOverlay.OptOverlaySignalsOverride? signalsOverride = null, CancellationToken cancellationToken = default)` |
| 1648 | `public async Task` | `WriteTraderDataToFilesAsync(SingleTrader trader)` |
| 1678 | `public async Task` | `WriteTraderDataToFilesAsync(MultipleTrader trader)` |
| 1730 | `void` | `createChildTraders()` |
| 1871 | `void` | `createConfirmingChildTraders(ConfirmingMultipleTrader confirmingMultipleTrader)` |
| 1988 | `public async Task` | `RunMultipleTraderWithProgressAsync(CancellationToken cancellationToken = default)` |
| 2278 | `public async Task` | `RunConfirmingSingleTraderWithProgressAsync(CancellationToken cancellationToken = default)` |
| 2522 | `public async Task` | `WriteTraderDataToFilesAsync(ConfirmingSingleTrader trader)` |
| 2563 | `public async Task` | `RunConfirmingMultipleTraderWithProgressAsync(CancellationToken cancellationToken = default)` |
| 2780 | `public async Task` | `WriteTraderDataToFilesAsync(ConfirmingMultipleTrader trader)` |
| 2833 | `private void` | `OnOptimizationProgress(SingleTraderOptimizer singleTraderOptimizer, int current, int total, double percentage)` |
| 2850 | `private void` | `OnOptimizationSingleTraderProgress(SingleTrader trader, int currentBar, int totalBars, double percentage)` |
| 2866 | `public async Task` | `RunSingleTraderOptWithProgressAsync(CancellationToken cancellationToken = default)` |
| 3090 | `private void` | `Log(string message)` |
| 3096 | `private void` | `OnMessage(string message)` |
| 3108 | `public bool` | `SetupPython(bool runHello = true)` |
| 3180 | `public async Task` | `PlotSingleTraderData(SingleTrader? singleTrader)` |
| 3192 | `public async Task` | `PlotMultipleTraderData(MultipleTrader? multipleTrader)` |
| 3203 | `public void` | `Dispose()` |

**Olaylar**

- 2832 · `public Action<int, int, double>? OnTraderProgress`
- 3088 · `public Action<string>? MessageReceived`

**Özellikler**

- 33 · `public string Name`
- 34 · `public bool IsRunning`
- 35 · `public new bool IsInitialized`
- 38 · `public string SymbolName`
- 39 · `public string SymbolPeriod`
- 40 · `public string SystemId`
- 41 · `public string SystemName`
- 42 · `public string StrategyId`
- 43 · `public string StrategyName`
- 44 · `public string QueryId`
- 45 · `public string QueryName`
- 46 · `public bool QueryIsEnabled`
- 47 · `public TraderRunMode SingleTraderRunMode`
- 54 · `public bool ProgressLoggingEnabled`
- 57 · `public bool EquityCurveFilteringEnabled`
- 58 · `public bool ThresholdTypeIsPercent`
- 59 · `public double ProfitConfirmationThreshold`
- 60 · `public double LossConfirmationThreshold`
- 61 · `public ConfirmationTrigger ConfirmationTrigger`
- 66 · `private SingleTrader? singleTrader`
- 67 · `public SingleTrader? SingleTrader`
- 68 · `private MultipleTrader? multipleTrader`
- 69 · `public MultipleTrader? MultipleTrader`
- 70 · `private ConfirmingSingleTrader? confirmingSingleTrader`
- 71 · `public ConfirmingSingleTrader? ConfirmingSingleTrader`
- 72 · `private ConfirmingMultipleTrader? confirmingMultipleTrader`
- 73 · `public ConfirmingMultipleTrader? ConfirmingMultipleTrader`
- 74 · `private SingleTraderOptimizer? singleTraderOptimizer`
- 75 · `public SingleTraderOptimizer? SingleTraderOptimizer`
- 76 · `public IndicatorManager? indicators`
- 85 · `public IReadOnlyCollection<string> AvailableStrategies`
- 86 · `public IReadOnlyCollection<string> AvailableQueries`
- 90 · `public IReadOnlyList<StrategyConfigEntry> StrategyConfigs`
- 94 · `public IReadOnlyList<QueryConfigEntry> QueryConfigs`
- 98 · `public IReadOnlyList<OptimizationParameterRangeEntry> OptimizationParameterRanges`
- 103 · `public IReadOnlyList<EquityCurveFilterConfigEntry> EquityCurveFilterConfigs`
- 107 · `public IReadOnlyList<ChildTraderConfigEntry> ChildTraderConfigs`
- 149 · `public string PythonDll`

**Alanlar**

- 64 · `private LogManager? _logger`
- 65 · `private TimeManager? _timer`
- 77 · `private IStrategy? strategy`
- 78 · `private IQuery? query`
- 79 · `private readonly StrategyRegistry _strategyRegistry`
- 80 · `private readonly QueryRegistry _queryRegistry`
- 81 · `private string? _currentStrategyName`
- 82 · `private Dictionary<string, object>? _currentStrategyParams`
- 83 · `private string? _currentQueryName`
- 84 · `private Dictionary<string, object>? _currentQueryParams`
- 89 · `private readonly List<StrategyConfigEntry> _strategyConfigs`
- 93 · `private readonly List<QueryConfigEntry> _queryConfigs`
- 97 · `private readonly List<OptimizationParameterRangeEntry> _optimizationParameterRanges`
- 99 · `private StrategyFactory? _optimizationStrategyFactory`
- 102 · `private readonly List<EquityCurveFilterConfigEntry> _equityCurveFilterConfigs`
- 106 · `private readonly List<ChildTraderConfigEntry> _childTraderConfigs`
- 110 · `private InitialTradeParams? _singleTraderTradeParamsConfig`
- 111 · `private SingleTraderSignalsConfig? _singleTraderSignalsConfig`
- 112 · `private SingleTraderSaveConfig? _singleTraderSaveConfig`
- 113 · `private SingleTraderPlotConfig? _singleTraderPlotConfig`
- 114 · `private SingleTraderOptimizationConfig? _singleTraderOptimizationConfig`
- 115 · `private MultipleTraderObjectSaveConfig? _multipleTraderSaveConfig`
- 116 · `private MultipleTraderConsensusConfig? _multipleTraderConsensusConfig`
- 117 · `private SingleTraderOptRangeConfig? _singleTraderOptRangeConfig`
- 118 · `private SingleTraderOptTradeParamsConfig? _singleTraderOptTradeParamsConfig`
- 119 · `private SingleTraderSignalsConfig? _singleTraderOptSignalsConfig`
- 120 · `private SingleTraderOptLogConfig? _singleTraderOptLogConfig`
- 121 · `private SingleTraderOptSortOutputConfig? _singleTraderOptSortConfig`
- 122 · `private SingleTraderExportConfig? _singleTraderExportConfig`
- 127 · `private ConfirmingSingleTraderObjectSaveConfig? _confirmingSingleTraderSaveConfig`
- 128 · `private ConfirmingSingleTraderConfirmationConfig? _confirmingSingleTraderConfirmationConfig`
- 129 · `private SingleTraderSignalsConfig? _confirmingSignalTraderSignalsConfig`
- 130 · `private SingleTraderSaveConfig? _confirmingSignalTraderSaveConfig`
- 131 · `private SingleTraderPlotConfig? _confirmingSignalTraderPlotConfig`
- 132 · `private SingleTraderExportConfig? _confirmingSignalTraderExportConfig`
- 138 · `private ConfirmingMultipleTraderObjectSaveConfig? _confirmingMultipleTraderSaveConfig`
- 139 · `private ConfirmingMultipleTraderConfirmationConfig? _confirmingMultipleTraderConfirmationConfig`
- 142 · `private PythonPlotter? _pythonPlotter`

<a id="cs42-3233"></a>
### StrategyConfigEntry

`AlgoTrade.Core.Trading` · `public class StrategyConfigEntry` · [L3233](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3233)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 3239 | `public` | `StrategyConfigEntry(int id, string strategyName, Dictionary<string, object> parameters)` |

**Özellikler**

- 3235 · `public int Id`
- 3236 · `public string StrategyName`
- 3237 · `public Dictionary<string, object> Parameters`

<a id="cs42-3247"></a>
### QueryConfigEntry

`AlgoTrade.Core.Trading` · `public class QueryConfigEntry` · [L3247](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3247)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 3253 | `public` | `QueryConfigEntry(int id, string queryName, Dictionary<string, object> parameters)` |

**Özellikler**

- 3249 · `public int Id`
- 3250 · `public string QueryName`
- 3251 · `public Dictionary<string, object> Parameters`

<a id="cs42-3261"></a>
### EquityCurveFilterConfigEntry

`AlgoTrade.Core.Trading` · `public class EquityCurveFilterConfigEntry` · [L3261](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3261)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 3270 | `public` | `EquityCurveFilterConfigEntry(int id, bool enabled, bool thresholdTypeIsPercent, double profitThreshold, double lossThreshold, ConfirmationTrigger trigger)` |

**Özellikler**

- 3263 · `public int Id`
- 3264 · `public bool Enabled`
- 3265 · `public bool ThresholdTypeIsPercent`
- 3266 · `public double ProfitConfirmationThreshold`
- 3267 · `public double LossConfirmationThreshold`
- 3268 · `public ConfirmationTrigger ConfirmationTrigger`

<a id="cs42-3281"></a>
### OptimizationParameterRangeEntry

`AlgoTrade.Core.Trading` · `public class OptimizationParameterRangeEntry` · [L3281](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3281)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 3288 | `public` | `OptimizationParameterRangeEntry(string name, double min, double max, double step)` |

**Özellikler**

- 3283 · `public string Name`
- 3284 · `public double Min`
- 3285 · `public double Max`
- 3286 · `public double Step`

<a id="cs42-3303"></a>
### SingleTraderSignalsConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderSignalsConfig` · [L3303](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3303)

**Özellikler**

- 3305 · `public int TimeFilterMode`
- 3306 · `public bool AlEnabled`
- 3307 · `public bool SatEnabled`
- 3308 · `public bool FlatOlEnabled`
- 3309 · `public bool PasGecEnabled`
- 3310 · `public bool KarAlEnabled`
- 3311 · `public bool ZararKesEnabled`
- 3312 · `public bool GunSonuPozKapatEnabled`
- 3313 · `public bool TimeFilteringEnabled`
- 3314 · `public string StartDateTime`
- 3315 · `public string StopDateTime`
- 3316 · `public bool TradeStartBarIndexEnabled`
- 3317 · `public int TradeStartBarIndex`

<a id="cs42-3321"></a>
### MultipleTraderObjectSaveConfig

`AlgoTrade.Core.Trading` · `public class MultipleTraderObjectSaveConfig` · [L3321](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3321)

**Özellikler**

- 3323 · `public bool SaveStatisticsToFile`
- 3324 · `public bool SaveMultipleTraderListsTxtEnabled`
- 3325 · `public bool SaveMultipleTraderListsCsvEnabled`
- 3326 · `public string MultipleTraderListsTxtFileName`
- 3327 · `public string MultipleTraderListsCsvFileName`
- 3328 · `public bool WriteChildTradersDataToFiles`

<a id="cs42-3332"></a>
### MultipleTraderConsensusConfig

`AlgoTrade.Core.Trading` · `public class MultipleTraderConsensusConfig` · [L3332](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3332)

**Özellikler**

- 3334 · `public string Mode`
- 3335 · `public int MinNetCount`

<a id="cs42-3339"></a>
### SingleTraderSaveConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderSaveConfig` · [L3339](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3339)

**Özellikler**

- 3341 · `public bool SaveStatisticsToFile`
- 3342 · `public bool SaveFullStatsTxtEnabled`
- 3343 · `public bool SaveFullStatsCsvEnabled`
- 3344 · `public bool SaveMinimalStatsTxtEnabled`
- 3345 · `public bool SaveMinimalStatsCsvEnabled`
- 3346 · `public bool SaveFullListsTxtEnabled`
- 3347 · `public bool SaveFullListsCsvEnabled`
- 3348 · `public bool SaveMinimalListsTxtEnabled`
- 3349 · `public bool SaveMinimalListsCsvEnabled`
- 3350 · `public bool SaveFullStatsTxtFormattedEnabled`
- 3351 · `public bool SaveMinimalStatsTxtFormattedEnabled`
- 3352 · `public bool SaveGridStatsTxtEnabled`
- 3353 · `public bool SaveMinimalGridStatsTxtEnabled`
- 3354 · `public bool SavePerformansTxtEnabled`
- 3355 · `public bool SavePerformansCsvEnabled`
- 3358 · `public string FullStatsTxtFileName`
- 3359 · `public string FullStatsCsvFileName`
- 3360 · `public string MinimalStatsTxtFileName`
- 3361 · `public string MinimalStatsCsvFileName`
- 3362 · `public string FullListsTxtFileName`
- 3363 · `public string FullListsCsvFileName`
- 3364 · `public string MinimalListsTxtFileName`
- 3365 · `public string MinimalListsCsvFileName`
- 3366 · `public string FullStatsTxtFormattedFileName`
- 3367 · `public string MinimalStatsTxtFormattedFileName`
- 3368 · `public string GridStatsTxtFileName`
- 3369 · `public string MinimalGridStatsTxtFileName`
- 3370 · `public string PerformansTxtFileName`
- 3371 · `public string PerformansCsvFileName`

<a id="cs42-3374"></a>
### SingleTraderPlotConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderPlotConfig` · [L3374](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3374)

**Özellikler**

- 3376 · `public bool PlotEnabled`

<a id="cs42-3379"></a>
### SingleTraderOptimizationConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderOptimizationConfig` · [L3379](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3379)

**Özellikler**

- 3381 · `public bool OptimizationEnabled`

<a id="cs42-3384"></a>
### SingleTraderExportConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderExportConfig` · [L3384](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3384)

**Özellikler**

- 3386 · `public bool ExportEnabled`
- 3387 · `public string ExportConfigFile`
- 3388 · `public string ExportVersion`

<a id="cs42-3397"></a>
### ConfirmingSingleTraderObjectSaveConfig

`AlgoTrade.Core.Trading` · `public class ConfirmingSingleTraderObjectSaveConfig` · [L3397](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3397)

**Özellikler**

- 3399 · `public bool SaveStatisticsToFile`
- 3400 · `public bool SaveConfirmingSingleTraderListsTxtEnabled`
- 3401 · `public bool SaveConfirmingSingleTraderListsCsvEnabled`
- 3402 · `public string ConfirmingSingleTraderListsTxtFileName`
- 3403 · `public string ConfirmingSingleTraderListsCsvFileName`

<a id="cs42-3407"></a>
### ConfirmingSingleTraderConfirmationConfig

`AlgoTrade.Core.Trading` · `public class ConfirmingSingleTraderConfirmationConfig` · [L3407](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3407)

**Özellikler**

- 3409 · `public bool ThresholdIsPercentage`
- 3410 · `public double ProfitThreshold`
- 3411 · `public double LossThreshold`
- 3413 · `public string Trigger`
- 3415 · `public string ConflictMode`
- 3416 · `public bool FlattenImmediatelyOnFlatSignal`

<a id="cs42-3420"></a>
### ConfirmingMultipleTraderObjectSaveConfig

`AlgoTrade.Core.Trading` · `public class ConfirmingMultipleTraderObjectSaveConfig` · [L3420](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3420)

**Özellikler**

- 3422 · `public bool SaveStatisticsToFile`
- 3423 · `public bool SaveConfirmingMultipleTraderListsTxtEnabled`
- 3424 · `public bool SaveConfirmingMultipleTraderListsCsvEnabled`
- 3425 · `public string ConfirmingMultipleTraderListsTxtFileName`
- 3426 · `public string ConfirmingMultipleTraderListsCsvFileName`
- 3429 · `public string FilePrefix`
- 3432 · `public bool WriteSignalMultipleTraderListsToFiles`
- 3435 · `public bool WriteSignalChildTradersDataToFiles`

<a id="cs42-3439"></a>
### ConfirmingMultipleTraderConfirmationConfig

`AlgoTrade.Core.Trading` · `public class ConfirmingMultipleTraderConfirmationConfig` · [L3439](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3439)

**Özellikler**

- 3441 · `public bool ThresholdIsPercentage`
- 3442 · `public double ProfitThreshold`
- 3443 · `public double LossThreshold`
- 3444 · `public string Trigger`
- 3445 · `public string ConflictMode`
- 3446 · `public bool FlattenImmediatelyOnFlatSignal`

<a id="cs42-3449"></a>
### SingleTraderOptRangeConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderOptRangeConfig` · [L3449](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3449)

**Özellikler**

- 3451 · `public int OptimizationFrom`
- 3452 · `public int OptimizationTo`

<a id="cs42-3455"></a>
### SingleTraderOptTradeParamsConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderOptTradeParamsConfig` · [L3455](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3455)

**Özellikler**

- 3457 · `public double IlkBakiye`
- 3458 · `public int KontratSayisi`
- 3459 · `public double KomisyonCarpan`
- 3460 · `public double KaymaMiktari`

<a id="cs42-3463"></a>
### SingleTraderOptLogConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderOptLogConfig` · [L3463](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3463)

**Özellikler**

- 3465 · `public bool CsvFileLoggingEnabled`
- 3466 · `public string CsvFileName`
- 3467 · `public bool TxtFileLoggingEnabled`
- 3468 · `public string TxtFileName`
- 3469 · `public bool AppendEnabled`
- 3470 · `public bool StatisticsExporterConfigFileEnabled`
- 3471 · `public string StatisticsExporterConfigFile`
- 3472 · `public int FileFlushIntervalMs`

<a id="cs42-3475"></a>
### SingleTraderOptSortOutputConfig

`AlgoTrade.Core.Trading` · `public class SingleTraderOptSortOutputConfig` · [L3475](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3475)

**Özellikler**

- 3477 · `public string SortField`
- 3478 · `public string SortedCsvFileName`
- 3479 · `public string SortedTxtFileName`
- 3482 · `public string SortField2`
- 3483 · `public string SortedCsvFileName2`
- 3484 · `public string SortedTxtFileName2`
- 3487 · `public string SortField3`
- 3488 · `public string SortedCsvFileName3`
- 3489 · `public string SortedTxtFileName3`

<a id="cs42-3496"></a>
### ChildTraderConfigEntry

`AlgoTrade.Core.Trading` · `public class ChildTraderConfigEntry` · [L3496](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L3496)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 3534 | `public` | `ChildTraderConfigEntry(int childId, int strategyId, int? queryId = null, int? ecfConfigId = null)` |

**Özellikler**

- 3499 · `public int ChildId`
- 3502 · `public int StrategyId`
- 3505 · `public int? QueryId`
- 3508 · `public int? EcfConfigId`
- 3514 · `public InitialTradeParams TradeParams`
- 3520 · `public SingleTraderSignalsConfig? Signals`
- 3526 · `public SingleTraderSaveConfig? Save`
- 3532 · `public SingleTraderExportConfig? Export`

<a id="cs114"></a>
## OptOverlayConfig.cs

[src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs) · 298 kaynak satırı

<a id="cs114-21"></a>
### OptOverlayConfig

`AlgoTrade.Core.Trading.OptOverlay` · `public sealed class OptOverlayConfig` · [L21](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L21)

**Özellikler**

- 24 · `public OptOverlayBaseConfig? BaseConfig`
- 26 · `public List<OptOverlayRunEntry> Runs`
- 36 · `public string? MainSignalSource`
- 39 · `public OptOverlayCompositeSignalConfig? CompositeSignal`

<a id="cs114-51"></a>
### OptOverlayCompositeSignalConfig

`AlgoTrade.Core.Trading.OptOverlay` · `public sealed class OptOverlayCompositeSignalConfig` · [L51](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L51)

**Özellikler**

- 57 · `public string Mode`
- 60 · `public List<string>? RunIds`

<a id="cs114-63"></a>
### OptOverlayBaseConfig

`AlgoTrade.Core.Trading.OptOverlay` · `public sealed class OptOverlayBaseConfig` · [L63](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L63)

**Özellikler**

- 65 · `public string? StrategyName`
- 66 · `public string? Version`
- 67 · `public OptOverlaySignalsOverride? Signals`

<a id="cs114-70"></a>
### OptOverlayRunEntry

`AlgoTrade.Core.Trading.OptOverlay` · `public sealed class OptOverlayRunEntry` · [L70](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L70)

**Özellikler**

- 75 · `public string? Id`
- 78 · `public string? Label`
- 81 · `public string? StrategyName`
- 84 · `public string? Version`
- 87 · `public Dictionary<string, object>? Params`
- 90 · `public OptOverlaySignalsOverride? Signals`

<a id="cs114-100"></a>
### OptOverlaySignalsOverride

`AlgoTrade.Core.Trading.OptOverlay` · `public sealed class OptOverlaySignalsOverride` · [L100](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L100)

**Özellikler**

- 102 · `public bool? AlEnabled`
- 103 · `public bool? SatEnabled`
- 104 · `public bool? FlatOlEnabled`
- 105 · `public bool? PasGecEnabled`
- 106 · `public bool? KarAlEnabled`
- 107 · `public bool? ZararKesEnabled`
- 108 · `public bool? GunSonuPozKapatEnabled`

<a id="cs114-111"></a>
### OptOverlayConfigLoader

`AlgoTrade.Core.Trading.OptOverlay` · `public static class OptOverlayConfigLoader` · [L111](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L111)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 120 | `public static OptOverlayConfig` | `Load(string filePath)` |
| 136 | `public static (string strategyName, Dictionary<string, object> parameters, OptOverlaySignalsOverride? signals)` | `Resolve(OptOverlayConfig config, OptOverlayRunEntry run)` |
| 159 | `public static string` | `ResolveLabel(OptOverlayRunEntry run, int index)` |
| 178 | `private static string` | `JsonValueToDisplayString(object? value)` |

**Alanlar**

- 113 · `private static readonly JsonSerializerOptions _options`

<a id="cs114-200"></a>
### OptOverlaySignalCompositor

`AlgoTrade.Core.Trading.OptOverlay` · `public static class OptOverlaySignalCompositor` · [L200](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/OptOverlay/OptOverlayConfig.cs#L200)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 203 | `public static double[]` | `Compute(string? mode, IReadOnlyList<SingleTrader> participants)` |
| 213 | `public static double[]` | `ComputeUnanimous(IReadOnlyList<SingleTrader> participants)` |
| 241 | `public static double[]` | `ComputeMajority(IReadOnlyList<SingleTrader> participants)` |
| 278 | `public static TradeSignals[]` | `ToEdgeTriggeredCommands(double[] directions)` |

<a id="cs158"></a>
## ConfirmingMultipleTrader.cs

[src/AlgoTrade.Core/Trading/Traders/ConfirmingMultipleTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingMultipleTrader.cs) · 484 kaynak satırı

<a id="cs158-29"></a>
### ConfirmingMultipleTrader

`AlgoTrade.Core.Trading` · `public class ConfirmingMultipleTrader` · [L29](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingMultipleTrader.cs#L29)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 106 | `public` | `ConfirmingMultipleTrader(int id, List<StockData> data, IndicatorManager indicators, LogManager? logger)` |
| 133 | `public void` | `AddTrader(SingleTrader trader)` |
| 142 | `public void` | `Reset()` |
| 156 | `public void` | `Init()` |
| 188 | `private TradeSignals` | `ResolveConfirmedSignal(int i)` |
| 198 | `public void` | `Run(int i)` |
| 236 | `public void` | `Finalize()` |
| 261 | `public SingleTrader` | `GetMainTrader()` |
| 267 | `public MultipleTrader` | `GetSignalMultipleTrader()` |
| 270 | `public void` | `SetCallbacks( Action<SingleTrader, int>? onReset = null, Action<SingleTrader, int>? onInit = null, Action<SingleTrader, int>? onRun = null, Action<SingleTrader, int>? onFinal = null, Action<SingleTrader, int>? onBeforeOrders = null, Action<SingleTrader, string, int>? onNotifySignal = null, Action<SingleTrader, int>? onAfterOrders = null, Action<SingleTrader, int, int, double>? onProgress = null, Action<SingleTrader>? onApplyUserFlags = null)` |
| 285 | `public void` | `Stop()` |
| 298 | `private void` | `WriteConfirmingMultipleTraderListsToFiles()` |
| 307 | `private void` | `WriteConfirmingMultipleTraderListsToTxt()` |
| 342 | `private void` | `WriteHeaderTxt(System.IO.StreamWriter writer)` |
| 355 | `private void` | `WriteBarDataTxt(System.IO.StreamWriter writer, int barIndex, SingleTrader signalMain)` |
| 370 | `private void` | `WriteConfirmingMultipleTraderListsToCsv()` |
| 395 | `private void` | `WriteHeaderCsv(System.IO.StreamWriter writer)` |
| 405 | `private void` | `WriteBarDataCsv(System.IO.StreamWriter writer, int barIndex, SingleTrader signalMain)` |
| 420 | `private string` | `GetVirtualYon(int barIndex)` |
| 428 | `private string` | `GetConfirmed(int barIndex)` |
| 436 | `private string` | `GetYon(SingleTrader trader, int barIndex)` |
| 447 | `private double` | `GetSeviye(SingleTrader trader, int barIndex)` |
| 458 | `private double` | `GetSinyal(SingleTrader trader, int barIndex)` |
| 473 | `public void` | `Dispose()` |

**Özellikler**

- 33 · `public int Id`
- 34 · `public List<StockData> Data`
- 35 · `public IndicatorManager Indicators`
- 36 · `public LogManager? Logger`
- 38 · `public bool IsInitialized`
- 41 · `public bool IsStarted`
- 42 · `public bool IsRunning`
- 43 · `public bool IsStopped`
- 44 · `public bool IsStopRequested`
- 49 · `public Action<ConfirmingMultipleTrader, int, int>? OnProgress`
- 51 · `public bool SaveStatisticsToFile`
- 54 · `public string ConfirmingMultipleTraderListsTxtFileName`
- 55 · `public string ConfirmingMultipleTraderListsCsvFileName`
- 56 · `public bool SaveConfirmingMultipleTraderListsTxtEnabled`
- 57 · `public bool SaveConfirmingMultipleTraderListsCsvEnabled`
- 64 · `public string ConsensusMode`
- 65 · `public int ConsensusMinNetCount`
- 74 · `public bool ThresholdIsPercentage`
- 75 · `public double ProfitThreshold`
- 76 · `public double LossThreshold`
- 77 · `public ConfirmationTrigger Trigger`
- 78 · `public SignalConflictMode ConflictMode`
- 79 · `public bool FlattenImmediatelyOnFlatSignal`
- 88 · `public string? VirtualYon`
- 89 · `public double VirtualEntryPrice`
- 90 · `public bool IsConfirmed`
- 97 · `public List<double> VirtualSignals`
- 100 · `public List<double> Signals`

**Alanlar**

- 46 · `private MultipleTrader _signalMultipleTrader`
- 47 · `private SingleTrader _mainTrader`
- 72 · `private readonly VirtualPositionConfirmer _confirmer`
- 85 · `private string[] _virtualYonHistory`
- 86 · `private bool[] _confirmedHistory`

<a id="cs159"></a>
## ConfirmingSingleTrader.cs

[src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs) · 470 kaynak satırı

<a id="cs159-26"></a>
### ConfirmingSingleTrader

`AlgoTrade.Core.Trading` · `public class ConfirmingSingleTrader` · [L26](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/ConfirmingSingleTrader.cs#L26)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 116 | `public` | `ConfirmingSingleTrader(int id, List<StockData> data, IndicatorManager indicators, LogManager? logger)` |
| 142 | `public void` | `SetStrategy(IStrategy strategy)` |
| 151 | `public void` | `Reset()` |
| 164 | `public void` | `Init()` |
| 181 | `private TradeSignals` | `ResolveConfirmedSignal(int i)` |
| 190 | `public void` | `Run(int i)` |
| 230 | `public void` | `Finalize()` |
| 255 | `public SingleTrader` | `GetMainTrader()` |
| 256 | `public SingleTrader` | `GetSignalTrader()` |
| 259 | `public void` | `SetCallbacks( Action<SingleTrader, int>? onReset = null, Action<SingleTrader, int>? onInit = null, Action<SingleTrader, int>? onRun = null, Action<SingleTrader, int>? onFinal = null, Action<SingleTrader, int>? onBeforeOrders = null, Action<SingleTrader, string, int>? onNotifySignal = null, Action<SingleTrader, int>? onAfterOrders = null, Action<SingleTrader, int, int, double>? onProgress = null, Action<SingleTrader>? onApplyUserFlags = null)` |
| 274 | `public void` | `Stop()` |
| 287 | `private void` | `WriteConfirmingSingleTraderListsToFiles()` |
| 296 | `private void` | `WriteConfirmingSingleTraderListsToTxt()` |
| 329 | `private void` | `WriteHeaderTxt(System.IO.StreamWriter writer)` |
| 342 | `private void` | `WriteBarDataTxt(System.IO.StreamWriter writer, int barIndex)` |
| 357 | `private void` | `WriteConfirmingSingleTraderListsToCsv()` |
| 381 | `private void` | `WriteHeaderCsv(System.IO.StreamWriter writer)` |
| 391 | `private void` | `WriteBarDataCsv(System.IO.StreamWriter writer, int barIndex)` |
| 406 | `private string` | `GetVirtualYon(int barIndex)` |
| 414 | `private string` | `GetConfirmed(int barIndex)` |
| 422 | `private string` | `GetYon(SingleTrader trader, int barIndex)` |
| 433 | `private double` | `GetSeviye(SingleTrader trader, int barIndex)` |
| 444 | `private double` | `GetSinyal(SingleTrader trader, int barIndex)` |
| 459 | `public void` | `Dispose()` |

**Özellikler**

- 30 · `public int Id`
- 31 · `public List<StockData> Data`
- 32 · `public IndicatorManager Indicators`
- 33 · `public LogManager? Logger`
- 35 · `public bool IsInitialized`
- 38 · `public bool IsStarted`
- 39 · `public bool IsRunning`
- 40 · `public bool IsStopped`
- 41 · `public bool IsStopRequested`
- 46 · `public Action<ConfirmingSingleTrader, int, int>? OnProgress`
- 48 · `public bool SaveStatisticsToFile`
- 51 · `public string ConfirmingSingleTraderListsTxtFileName`
- 52 · `public string ConfirmingSingleTraderListsCsvFileName`
- 53 · `public bool SaveConfirmingSingleTraderListsTxtEnabled`
- 54 · `public bool SaveConfirmingSingleTraderListsCsvEnabled`
- 64 · `public bool ThresholdIsPercentage`
- 67 · `public double ProfitThreshold`
- 70 · `public double LossThreshold`
- 73 · `public ConfirmationTrigger Trigger`
- 76 · `public SignalConflictMode ConflictMode`
- 82 · `public bool FlattenImmediatelyOnFlatSignal`
- 92 · `public string? VirtualYon`
- 93 · `public double VirtualEntryPrice`
- 94 · `public bool IsConfirmed`
- 107 · `public List<double> VirtualSignals`
- 110 · `public List<double> Signals`

**Alanlar**

- 43 · `private SingleTrader _signalTrader`
- 44 · `private SingleTrader _mainTrader`
- 61 · `private readonly VirtualPositionConfirmer _confirmer`
- 88 · `private string[] _virtualYonHistory`
- 89 · `private bool[] _confirmedHistory`

<a id="cs166"></a>
## MultipleQuery.cs

[src/AlgoTrade.Core/Trading/Traders/MultipleQuery.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleQuery.cs) · 75 kaynak satırı

<a id="cs166-24"></a>
### MultipleQuery

`AlgoTrade.Core.Trading` · `public class MultipleQuery : IDisposable` · [L24](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleQuery.cs#L24)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 32 | `public` | `MultipleQuery(List<StockData> data, IndicatorManager indicators, LogManager? logger)` |
| 40 | `public SingleTrader` | `AddChildQuery(int id, IQuery query)` |
| 53 | `public void` | `Run(int barIndex)` |
| 61 | `public void` | `Finalize()` |
| 68 | `public void` | `Dispose()` |

**Özellikler**

- 30 · `public List<SingleTrader> Traders`

**Alanlar**

- 26 · `private readonly List<StockData> _data`
- 27 · `private readonly IndicatorManager _indicators`
- 28 · `private readonly LogManager? _logger`

<a id="cs167"></a>
## MultipleTrader.cs

[src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs) · 909 kaynak satırı

<a id="cs167-17"></a>
### MultipleTrader

`AlgoTrade.Core.Trading` · `public class MultipleTrader` · [L17](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultipleTrader.cs#L17)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 96 | `public` | `MultipleTrader()` |
| 105 | `public` | `MultipleTrader(int id, List<StockData> data, IndicatorManager indicators, LogManager? logger)` |
| 127 | `public void` | `Initialize(List<StockData> data)` |
| 140 | `public void` | `AddTrader(SingleTrader trader)` |
| 157 | `public void` | `Reset()` |
| 172 | `public void` | `Init()` |
| 217 | `public TradeSignals` | `BuildConsensusSignal()` |
| 298 | `private TradeSignals` | `BuildNetConsensus(int buyCount, int sellCount)` |
| 313 | `public void` | `Run(int i)` |
| 406 | `public void` | `Finalize()` |
| 435 | `public SingleTrader` | `GetMainTrader()` |
| 443 | `public void` | `SetCallbacks( Action<SingleTrader, int>? onReset = null, Action<SingleTrader, int>? onInit = null, Action<SingleTrader, int>? onRun = null, Action<SingleTrader, int>? onFinal = null, Action<SingleTrader, int>? onBeforeOrders = null, Action<SingleTrader, string, int>? onNotifySignal = null, Action<SingleTrader, int>? onAfterOrders = null, Action<SingleTrader, int, int, double>? onProgress = null, Action<SingleTrader>? onApplyUserFlags = null)` |
| 465 | `public void` | `Stop()` |
| 481 | `public void` | `WriteMultipleTraderListsToFiles(string logDir)` |
| 498 | `private void` | `WriteMultipleTraderListsToTxt(string logDir)` |
| 534 | `private void` | `WriteHeaderTxt(System.IO.StreamWriter writer)` |
| 560 | `private void` | `WriteBarDataTxt(System.IO.StreamWriter writer, int barIndex)` |
| 595 | `private void` | `WriteMultipleTraderListsToCsv(string logDir)` |
| 621 | `private void` | `WriteHeaderCsv(System.IO.StreamWriter writer)` |
| 637 | `private void` | `WriteBarDataCsv(System.IO.StreamWriter writer, int barIndex)` |
| 669 | `private string` | `GetYon(SingleTrader trader, int barIndex)` |
| 680 | `private double` | `GetSeviye(SingleTrader trader, int barIndex)` |
| 691 | `private double` | `GetSinyal(SingleTrader trader, int barIndex)` |
| 720 | `public void` | `WriteMultipleTraderStatistics(string logDir)` |
| 752 | `private List<(string Name, Dictionary<string, string> Map)>` | `BuildGridStatisticsRows(bool minimal)` |
| 778 | `private void` | `WriteMultipleTraderStatisticsGridToTxt(string logDir, bool minimal)` |
| 802 | `private List<(string Name, Dictionary<string, string> Summary)>` | `BuildStatisticsRows()` |
| 815 | `private void` | `WriteMultipleTraderStatisticsToTxt(string logDir)` |
| 858 | `private void` | `WriteMultipleTraderStatisticsToCsv(string logDir)` |
| 895 | `public void` | `Dispose()` |

**Özellikler**

- 21 · `public int Id`
- 22 · `public List<StockData> Data`
- 23 · `public IndicatorManager Indicators`
- 24 · `public LogManager? Logger`
- 26 · `public List<SingleTrader> Traders`
- 27 · `public bool IsInitialized`
- 28 · `public int CurrentIndex`
- 31 · `public bool IsStarted`
- 32 · `public bool IsRunning`
- 33 · `public bool IsStopped`
- 34 · `public bool IsStopRequested`
- 43 · `public bool DynamicPositionSizeEnabled`
- 50 · `public string ConsensusMode`
- 53 · `public int ConsensusMinNetCount`
- 63 · `public Func<List<SingleTrader>, TradeSignals>? CustomConsensusFunc`
- 65 · `public Action<MultipleTrader, int, int>? OnProgress`
- 67 · `public bool SaveStatisticsToFile`
- 68 · `public bool WriteChildTradersDataToFiles`
- 71 · `public string MultipleTraderListsTxtFileName`
- 72 · `public string MultipleTraderListsCsvFileName`
- 73 · `public bool SaveMultipleTraderListsTxtEnabled`
- 74 · `public bool SaveMultipleTraderListsCsvEnabled`
- 78 · `public string MultipleTraderStatisticsTxtFileName`
- 79 · `public string MultipleTraderStatisticsCsvFileName`
- 80 · `public bool SaveMultipleTraderStatisticsTxtEnabled`
- 81 · `public bool SaveMultipleTraderStatisticsCsvEnabled`
- 85 · `public string MultipleTraderStatisticsGridTxtFileName`
- 86 · `public string MultipleTraderStatisticsMinimalGridTxtFileName`
- 87 · `public bool SaveMultipleTraderStatisticsGridTxtEnabled`
- 88 · `public bool SaveMultipleTraderStatisticsMinimalGridTxtEnabled`
- 90 · `public bool PlotEnabled`

**Alanlar**

- 36 · `private SingleTrader _mainTrader`

<a id="cs171"></a>
## SingleTrader.cs

[src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs) · 2750 kaynak satırı

<a id="cs171-16"></a>
### TraderRunMode

`AlgoTrade.Core.Trading` · `public enum TraderRunMode` · [L16](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L16)

`TradeOnly` · `TradeAndQuery` · `QueryOnly`

<a id="cs171-22"></a>
### ConfirmationTrigger

`AlgoTrade.Core.Trading` · `public enum ConfirmationTrigger` · [L22](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L22)

`ProfitOnly` · `LossOnly` · `Both`

<a id="cs171-38"></a>
### TraderReportContext

`AlgoTrade.Core.Trading` · `public enum TraderReportContext` · [L38](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L38)

`SingleTrader` · `MultipleTrader` · `ConfirmingSingleTrader` · `ConfirmingMultipleTrader`

<a id="cs171-46"></a>
### SingleTrader

`AlgoTrade.Core.Trading` · `public class SingleTrader : MarketDataProvider, IDisposable` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTrader.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 52 | `public void` | `SetId(int id)` |
| 53 | `public int` | `GetId()` |
| 56 | `public void` | `SetName(string name)` |
| 57 | `public string` | `GetName()` |
| 59 | `public void` | `SetData(List<StockData> data)` |
| 85 | `public void` | `SetLogger(LogManager? logger)` |
| 91 | `public void` | `SetIndicators(IndicatorManager? indicators)` |
| 102 | `public void` | `SetStrategy(IStrategy strategy)` |
| 125 | `public void` | `SetQuery(IQuery query)` |
| 315 | `public bool` | `is_son_yon_f()` |
| 323 | `public bool` | `is_son_yon_a()` |
| 331 | `public bool` | `is_son_yon_s()` |
| 336 | `public bool` | `is_prev_yon_f()` |
| 341 | `public bool` | `is_prev_yon_a()` |
| 346 | `public bool` | `is_prev_yon_s()` |
| 351 | `public` | `SingleTrader(int id, string name, List<StockData> data, IndicatorManager indicators, LogManager? logger = null)` |
| 364 | `public SingleTrader` | `SetCallbacks( Action<SingleTrader, int>? onReset = null, Action<SingleTrader, int>? onInit = null, Action<SingleTrader, int>? onRun = null, Action<SingleTrader, int>? onFinal = null, Action<SingleTrader, int>? onBeforeOrders = null, Action<SingleTrader, string, int>? onNotifySignal = null, Action<SingleTrader, int>? onAfterOrders = null, Action<SingleTrader, int, int, double>? onProgress = null, Action<SingleTrader>? onApplyUserFlags = null)` |
| 388 | `public SingleTrader` | `ClearCallbacks()` |
| 403 | `public void` | `Reset()` |
| 464 | `public void` | `Init()` |
| 476 | `public void` | `Run(int barIndex)` |
| 556 | `public void` | `Finalize()` |
| 610 | `public SingleTrader` | `CreateModules()` |
| 653 | `public SingleTrader` | `ResetModules()` |
| 676 | `public SingleTrader` | `InitModules()` |
| 699 | `public SingleTrader` | `DeleteModules()` |
| 729 | `public TradeSignals` | `ExecuteStrategy(int barIndex)` |
| 739 | `public IReadOnlyList<object>` | `ExecuteQuery(int barIndex)` |
| 770 | `public void` | `MapStrategyCommandsToTradeCommands(TradeSignals strategySignal)` |
| 814 | `public int` | `ExecuteOrders(int barIndex)` |
| 1536 | `public void` | `ResetVariablesOnNewIteration(int barIndex)` |
| 1587 | `public void` | `UpdateVariablesOnNewIteration(int barIndex)` |
| 1627 | `public void` | `ResetTradeCommands()` |
| 1633 | `public double` | `CalculateUnrealizedPnL(int barIndex)` |
| 1655 | `public double` | `_calculateUnrealizedPnLMicro(int barIndex, string type = "C")` |
| 1749 | `public double` | `_calculateUnrealizedPnL(int barIndex, string type = "C")` |
| 1840 | `public void` | `ExecutePreOrderMethods(int barIndex)` |
| 1887 | `public void` | `ExecutePostOrderMethods(int barIndex)` |
| 1969 | `public double` | `CalculateBalance(int barIndex)` |
| 2109 | `public int` | `CheckOrderTimeEligibility(int BarIndex, int FilterMode, ref bool IsTradeEnabled, ref bool IsPozKapatEnabled, ref int CheckResult)` |
| 2275 | `public void` | `ApplyTimingFilters(int barIndex)` |
| 2292 | `public void` | `ConfigureEquityCurveFilter(bool isPercent, double profitThreshold, double lossThreshold, ConfirmationTrigger trigger)` |
| 2300 | `public void` | `ApplyEquityCurveFilter(int barIndex)` |
| 2390 | `public bool` | `ClosePositionEOD(int i, bool gunSonuPozKapatEnabled = true)` |
| 2405 | `public bool` | `ClosePositionEOD_2(int i, bool gunSonuPozKapatEnabled = true, int hour = 18, int minute = 0)` |
| 2427 | `public void` | `ResolveFilterDecisions(int barIndex)` |
| 2514 | `public SingleTrader` | `ConfigureUserFlagsOnce()` |
| 2550 | `public void` | `CalculateStatistics()` |
| 2558 | `public void` | `WriteStatisticsToFile(string outputDir, string inputsDir)` |
| 2701 | `public void` | `CalculatePerformances(double bakiyePuan = 100000, double lotSayisi = 1.0, double varlikAdedCarpani = 1.0)` |
| 2708 | `internal void` | `GetPerformansParams(out double bakiyePuan, out double lotSayisi, out double varlikAdedCarpani)` |
| 2727 | `public StringBuilder` | `GetStatisticsHeaderRow(string separator = "\|")` |
| 2733 | `public StringBuilder` | `GetStatisticsDataRow(string separator = "\|")` |
| 2739 | `private void` | `Log(string message)` |
| 2745 | `public void` | `Dispose()` |

**Olaylar**

- 186 · `public Action<SingleTrader, int>? OnReset`
- 187 · `public Action<SingleTrader, int>? OnInit`
- 188 · `public Action<SingleTrader, int>? OnRun`
- 189 · `public Action<SingleTrader, int>? OnFinal`
- 190 · `public Action<SingleTrader, int>? OnBeforeOrder`
- 191 · `public Action<SingleTrader, string, int>? OnNotifySignal`
- 192 · `public Action<SingleTrader, int>? OnAfterOrder`
- 193 · `public Action<SingleTrader, int, int, double>? OnProgress`
- 194 · `public Action<SingleTrader>? OnApplyUserFlags`

**Özellikler**

- 51 · `public int Id`
- 55 · `public string Name`
- 65 · `public string SymbolName`
- 66 · `public string SymbolPeriod`
- 67 · `public string SystemId`
- 68 · `public string SystemName`
- 69 · `public string StrategyId`
- 70 · `public string StrategyName`
- 71 · `public string QueryId`
- 72 · `public string QueryName`
- 75 · `public string LastExecutionId`
- 76 · `public string LastExecutionTime`
- 77 · `public string LastExecutionTimeStart`
- 78 · `public string LastExecutionTimeStop`
- 79 · `public string LastExecutionTimeInMSec`
- 80 · `public string LastResetTime`
- 81 · `public string LastStatisticsCalculationTime`
- 96 · `public IStrategy? Strategy`
- 97 · `public IQuery? Query`
- 98 · `public List<string> QueryColumnNames`
- 99 · `public List<object> LastQueryResult`
- 100 · `public List<Dictionary<string, object>> QueryResults`
- 152 · `public InitialTradeParams? initialTradeParams`
- 153 · `public Signals? signals`
- 154 · `public Status? status`
- 155 · `public Flags? flags`
- 156 · `public Lists? lists`
- 157 · `public TimeUtils timeUtils`
- 158 · `public TradeSignals strategySignal`
- 159 · `public KarZarar karZarar`
- 160 · `public KarAlZararKes karAlZararKes`
- 161 · `public Statistics.Statistics statistics`
- 168 · `public int TimeFilterMode`
- 169 · `public string StartDateTimeStr`
- 170 · `public string StopDateTimeStr`
- 171 · `public string StartDateStr`
- 172 · `public string StopDateStr`
- 173 · `public string StartTimeStr`
- 174 · `public string StopTimeStr`
- 196 · `public int ExecutionStepNumber`
- 197 · `public bool BakiyeInitialized`
- 198 · `public bool OptimizationEnabled`
- 199 · `public bool MultipleTraderModeEnabled`
- 200 · `public TraderReportContext ReportContext`
- 201 · `public bool PlotEnabled`
- 205 · `public bool IsStarted`
- 206 · `public bool IsRunning`
- 207 · `public bool IsStopped`
- 208 · `public bool IsStopRequested`
- 209 · `public bool SaveStatisticsToFile`
- 210 · `public TraderRunMode RunMode`
- 223 · `public string SonYon`
- 229 · `public int SonSinyalBarIndex`
- 234 · `public int SonSinyaldenBeriBarSayisi`
- 239 · `public bool AcikPozisyonVar`
- 245 · `public double SonKarZararFiyat`
- 252 · `public double SonKarZararYuzde`
- 259 · `public double SonSinyalFiyati`
- 264 · `public string TaramaOzeti`
- 269 · `public string SorguOzeti`
- 276 · `public string FullStatsTxtFileName`
- 277 · `public string FullStatsCsvFileName`
- 278 · `public string MinimalStatsTxtFileName`
- 279 · `public string MinimalStatsCsvFileName`
- 280 · `public string FullListsTxtFileName`
- 281 · `public string FullListsCsvFileName`
- 282 · `public string MinimalListsTxtFileName`
- 283 · `public string MinimalListsCsvFileName`
- 284 · `public string FullStatsTxtFormattedFileName`
- 285 · `public string MinimalStatsTxtFormattedFileName`
- 286 · `public string GridStatsTxtFileName`
- 287 · `public string MinimalGridStatsTxtFileName`
- 290 · `public string PerformansTxtFileName`
- 291 · `public string PerformansCsvFileName`
- 294 · `public bool SaveFullStatsTxtEnabled`
- 295 · `public bool SaveFullStatsCsvEnabled`
- 296 · `public bool SaveMinimalStatsTxtEnabled`
- 297 · `public bool SaveMinimalStatsCsvEnabled`
- 298 · `public bool SaveFullListsTxtEnabled`
- 299 · `public bool SaveFullListsCsvEnabled`
- 300 · `public bool SaveMinimalListsTxtEnabled`
- 301 · `public bool SaveMinimalListsCsvEnabled`
- 302 · `public bool SaveFullStatsTxtFormattedEnabled`
- 303 · `public bool SaveMinimalStatsTxtFormattedEnabled`
- 304 · `public bool SaveGridStatsTxtEnabled`
- 305 · `public bool SaveMinimalGridStatsTxtEnabled`
- 306 · `public bool SavePerformansTxtEnabled`
- 307 · `public bool SavePerformansCsvEnabled`
- 310 · `public bool ExportEnabled`
- 311 · `public string ExportConfigFile`
- 312 · `public string ExportVersion`

**Alanlar**

- 84 · `private LogManager? _logger`
- 90 · `private IndicatorManager? _indicators`
- 179 · `private bool thresholdTypeIsPercent`
- 180 · `private double profitConfirmationThreshold`
- 181 · `private double lossConfirmationThreshold`
- 182 · `private ConfirmationTrigger confirmationTrigger`
- 183 · `private bool _equityCurveConfirmed`

<a id="cs172"></a>
## SingleTraderOptimizer.cs

[src/AlgoTrade.Core/Trading/Traders/SingleTraderOptimizer.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTraderOptimizer.cs) · 998 kaynak satırı

<a id="cs172-19"></a>
### StrategyFactory

`AlgoTrade.Core.Trading` · `public delegate StrategyFactory(List<StockData> data, IndicatorManager indicators, Dictionary<string, object> parameters)` · [L19](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTraderOptimizer.cs#L19)

<a id="cs172-24"></a>
### ParameterRange

`AlgoTrade.Core.Trading` · `public class ParameterRange` · [L24](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTraderOptimizer.cs#L24)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 31 | `public` | `ParameterRange(string name, double min, double max, double step)` |
| 39 | `public List<double>` | `GetValues()` |

**Özellikler**

- 26 · `public string Name`
- 27 · `public double Min`
- 28 · `public double Max`
- 29 · `public double Step`

<a id="cs172-53"></a>
### OptimizationResult

`AlgoTrade.Core.Trading` · `public class OptimizationResult` · [L53](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTraderOptimizer.cs#L53)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 73 | `public` | `OptimizationResult()` |
| 79 | `private double` | `TryGetD(string key)` |

**Özellikler**

- 56 · `public Dictionary<string, string> Parameters`
- 59 · `public Dictionary<string, string> Values`
- 62 · `public double NetProfit`
- 63 · `public double WinRate`
- 64 · `public double ProfitFactor`
- 65 · `public double ProfitFactorNet`
- 66 · `public double MaxDrawdown`
- 67 · `public double MaxDrawdownNet`
- 68 · `public double ScoreFiyatNet`
- 69 · `public double ScoreFiyat`
- 70 · `public double ScorePuan`
- 71 · `public string StrategyName`

<a id="cs172-86"></a>
### SingleTraderOptimizer

`AlgoTrade.Core.Trading` · `public class SingleTraderOptimizer : IDisposable` · [L86](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SingleTraderOptimizer.cs#L86)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 161 | `public` | `SingleTraderOptimizer(int id, List<StockData> data, IndicatorManager indicators, LogManager? logger)` |
| 177 | `public void` | `AddParameterRange(string name, double min, double max, double step)` |
| 182 | `public void` | `SetStrategyFactory(StrategyFactory factory)` |
| 191 | `public void` | `Reset()` |
| 201 | `public void` | `Init()` |
| 205 | `public void` | `Stop()` |
| 214 | `public SingleTrader` | `createSingleTrader()` |
| 264 | `public void` | `runSingleTrader(SingleTrader singleTrader, int totalBars, CancellationToken cancellationToken = default)` |
| 283 | `public OptimizationResult?` | `Run(CancellationToken cancellationToken = default)` |
| 468 | `public OptimizationResult?` | `GetBestResult()` |
| 475 | `private void` | `AppendSingleOptSummaryToFiles(OptimizationResult optResult, int currentCombination)` |
| 492 | `private void` | `WriteResultToFiles(OptimizationResult optResult, int currentCombination)` |
| 507 | `private void` | `WriteSortedFilesIfEnabled()` |
| 517 | `private void` | `FlushPendingToFiles()` |
| 526 | `private void` | `AppendSingleOptSummaryCsvFromConfig( OptimizationResult optResult, int currentCombination, string filePath)` |
| 589 | `private void` | `AppendSingleOptSummaryTxtFromConfig( OptimizationResult optResult, int currentCombination, string filePath)` |
| 659 | `private static double` | `ParseD(Dictionary<string, string> map, string key)` |
| 662 | `private string` | `GetOptColumnValue(string field, Dictionary<string, string> optResultsMap)` |
| 679 | `private void` | `LoadOptCsvToCache()` |
| 739 | `public void` | `WriteSortedFiles()` |
| 759 | `private void` | `WriteSortedFilesFor(string sortField, string csvPath, string txtPath)` |
| 783 | `private void` | `WriteSortedCsv(List<(int CombNo, OptimizationResult Result)> sorted, string filePath)` |
| 817 | `private void` | `WriteSortedTxt(List<(int CombNo, OptimizationResult Result)> sorted, string filePath, string sortField)` |
| 860 | `public List<Dictionary<string, object>>` | `GenerateParameterCombinations()` |
| 871 | `private void` | `GenerateCombinationsRecursive(int paramIndex, Dictionary<string, object> current, List<Dictionary<string, object>> results)` |
| 893 | `private void` | `OnSingleTraderReset(SingleTrader trader, int mode)` |
| 894 | `private void` | `OnSingleTraderInit(SingleTrader trader, int mode)` |
| 895 | `private void` | `OnSingleTraderRun(SingleTrader trader, int mode)` |
| 896 | `private void` | `OnSingleTraderFinal(SingleTrader trader, int mode)` |
| 897 | `private void` | `OnSingleTraderBeforeOrder(SingleTrader trader, int barIndex)` |
| 898 | `private void` | `OnSingleTraderNotifySignal(SingleTrader trader, string signal, int barIndex)` |
| 899 | `private void` | `OnSingleTraderAfterOrder(SingleTrader trader, int barIndex)` |
| 900 | `private void` | `OnSingleTraderProgress(SingleTrader trader, int currentBar, int totalBars, double percentage)` |
| 908 | `private void` | `ApplyConfigsToTrader(SingleTrader trader)` |
| 942 | `private void` | `SetSingleTraderConfigureEquityCurveFilter(SingleTrader trader)` |
| 986 | `public void` | `Dispose()` |

**Olaylar**

- 102 · `public Action<SingleTraderOptimizer, int, int, double>? OnOptimizationProgress`
- 104 · `public Action<SingleTraderOptimizer, SingleTrader, int>? OnReadOptimizationResultsFile`
- 118 · `public Action<List<OptimizationResult>, int>? OnSaveResults`

**Özellikler**

- 90 · `public int Id`
- 91 · `public List<StockData> Data`
- 92 · `public IndicatorManager Indicators`
- 93 · `public StrategyFactory? StrategyFactoryMethod`
- 94 · `public List<ParameterRange> ParameterRanges`
- 95 · `public List<OptimizationResult> Results`
- 96 · `public List<Dictionary<string, object>> AllCombinations`
- 97 · `public bool IsInitialized`
- 99 · `private LogManager? Logger`
- 103 · `public Action<SingleTrader, int, int, double>? OnSingleTraderProgressCallback`
- 107 · `public bool IsStarted`
- 108 · `public bool IsRunning`
- 109 · `public bool IsStopped`
- 110 · `public bool IsStopRequested`
- 113 · `public int OptimizationFrom`
- 114 · `public int OptimizationTo`
- 117 · `public int SaveEveryN`
- 121 · `public bool CsvFileLoggingEnabled`
- 122 · `public string CsvFilePath`
- 123 · `public bool TxtFileLoggingEnabled`
- 124 · `public string TxtFilePath`
- 125 · `public bool AppendEnabled`
- 126 · `public string ConfigFilePath`
- 129 · `public string SortField`
- 130 · `public string SortedCsvFilePath`
- 131 · `public string SortedTxtFilePath`
- 134 · `public string SortField2`
- 135 · `public string SortedCsvFilePath2`
- 136 · `public string SortedTxtFilePath2`
- 139 · `public string SortField3`
- 140 · `public string SortedCsvFilePath3`
- 141 · `public string SortedTxtFilePath3`
- 145 · `public int FileFlushIntervalMs`
- 905 · `public EquityCurveFilterConfigEntry? EquityCurveFilterConfig`
- 906 · `public SingleTraderSignalsConfig? SignalsConfig`
- 960 · `public string SymbolName`
- 961 · `public string SymbolPeriod`
- 962 · `public string SystemId`
- 963 · `public string SystemName`
- 964 · `public string StrategyId`
- 965 · `public string StrategyName`
- 966 · `public string QueryId`
- 967 · `public string QueryName`
- 970 · `public double IlkBakiye`
- 971 · `public int KontratSayisi`
- 972 · `public double KomisyonCarpan`
- 973 · `public double KaymaMiktari`
- 980 · `public InitialTradeParams? TradeParamsOverride`

**Alanlar**

- 148 · `private readonly HashSet<string> _initializedFiles`
- 151 · `private List<(int CombNo, OptimizationResult Result)>? _cachedOptResults`
- 154 · `private readonly List<(int CombNo, OptimizationResult Result)> _pendingFlushResults`
- 155 · `private readonly System.Diagnostics.Stopwatch _flushStopwatch`
