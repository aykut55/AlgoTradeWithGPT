# Çözüm, bağımlılıklar ve dosya haritası

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

## Proje bağlantıları

### AlgoTrade.Console

[AlgoTrade.Console/AlgoTrade.Console.csproj](../../../../AlgoTrade/AlgoTrade.Console/AlgoTrade.Console.csproj) · `net8.0`

**Proje başvuruları**

- `..\src\AlgoTrade.Core\AlgoTrade.Core.csproj`
- `..\src\AlgoTrade.LightweightCharts\AlgoTrade.LightweightCharts.csproj`

### AlgoTrade.ReplayRunner

[AlgoTrade.ReplayRunner/AlgoTrade.ReplayRunner.csproj](../../../../AlgoTrade/AlgoTrade.ReplayRunner/AlgoTrade.ReplayRunner.csproj) · `net8.0`

**Proje başvuruları**

- `..\src\AlgoTrade.Core\AlgoTrade.Core.csproj`

### AlgoTrade.WinForms

[AlgoTrade.WinForms/AlgoTrade.WinForms.csproj](../../../../AlgoTrade/AlgoTrade.WinForms/AlgoTrade.WinForms.csproj) · `net8.0-windows10.0.19041.0`

**Proje başvuruları**

- `..\src\AlgoTrade.Core\AlgoTrade.Core.csproj`

**NuGet paketleri**

- `OpenTK` 4.9.4
- `OpenTK.GLControl` 4.0.2
- `ScottPlot.WinForms` 5.1.57
- `SkiaSharp.Views.WindowsForms` 3.119.2

### AlgoTrade.Core

[src/AlgoTrade.Core/AlgoTrade.Core.csproj](../../../../AlgoTrade/src/AlgoTrade.Core/AlgoTrade.Core.csproj) · `net8.0`

**NuGet paketleri**

- `Microsoft.CodeAnalysis.CSharp.Scripting` 5.0.0
- `Newtonsoft.Json` 13.0.4
- `Newtonsoft.Json.Bson` 1.0.3
- `OoplesFinance.StockIndicators` 1.0.53
- `pythonnet` 3.1.0
- `ScottPlot` 5.1.57
- `Serilog` 4.3.0
- `Serilog.Enrichers.Thread` 4.0.0
- `Serilog.Extensions.Logging` 10.0.0
- `Serilog.Formatting.Compact` 3.0.0
- `Serilog.Sinks.Console` 6.1.1
- `Serilog.Sinks.FastConsole` 2.4.0
- `Serilog.Sinks.File` 7.0.0
- `Skender.Stock.Indicators` 2.7.1
- `TALib.NETCore` 0.5.0
- `Tulip.NETCore` 0.8.0.1

### AlgoTrade.LightweightCharts

[src/AlgoTrade.LightweightCharts/AlgoTrade.LightweightCharts.csproj](../../../../AlgoTrade/src/AlgoTrade.LightweightCharts/AlgoTrade.LightweightCharts.csproj) · `net8.0`

**Proje başvuruları**

- `../AlgoTrade.Core/AlgoTrade.Core.csproj`

**Çatı başvuruları**

- `Microsoft.AspNetCore.App`

**Gömülü kaynaklar**

- `Chart.html`
- `Bridge.js`

## C# kaynak dosyaları

Satır sayıları boş satırlar dahil Roslyn kaynak sayılarıdır. Dosya bağlantısı ilgili üye dizinini açar.

### AlgoTrade.Console

| Dosya | Satır | Türler |
|---|---|---|
| [Program.cs](Uygulamalar.md#cs1) | 5391 | Üst düzey program |
| [StartupSequence.cs](Uygulamalar.md#cs2) | 36 | StartupSequence |

### AlgoTrade.ReplayRunner

| Dosya | Satır | Türler |
|---|---|---|
| [Program.cs](Uygulamalar.md#cs3) | 196 | ReplayInput, ReplayResult |

### AlgoTrade.WinForms

| Dosya | Satır | Türler |
|---|---|---|
| [MainForm.cs](Uygulamalar.md#cs4) | 52 | MainForm |
| [Program.cs](Uygulamalar.md#cs5) | 15 | Program |

### src/AlgoTrade.Core

| Dosya | Satır | Türler |
|---|---|---|
| [AppSettings.cs](Konfigurasyon.md#cs10) | 123 | AppSettings |

### src/AlgoTrade.Core/AppConfig

| Dosya | Satır | Türler |
|---|---|---|
| [AppConfig.cs](Konfigurasyon.md#cs6) | 1095 | AppConfig, SwingAnnotationAppConfig, ZigZagExportConfig, ZigZagProfileConfig, AppSettingsConfig, ReadDataConfig, TraderExportConfig, StrategyRef, QueryRef, EcfRef, OptRef, TradeParamsConfig, TraderSignalsConfig, TraderSaveConfig, TraderPlotConfig, TraderOptimizationConfig, SingleTraderConfig, MultipleTraderSaveConfig, ConsensusConfig, MainTraderConfig, ChildTraderEntry, MultipleTraderConfig, ConfirmingSingleTraderSaveConfig, SignalTraderConfig, ConfirmationConfig, ConfirmingMainTraderConfig, ConfirmingSingleTraderConfig, ConfirmingMultipleTraderSaveConfig, ConfirmingMultipleTraderConfig, SingleTraderOptConfig, SingleTraderOptRangeConfig, SingleTraderOptSaveConfig, SingleTraderOptSortConfig, SingleTraderOptTraderConfig, SymbolScanConfig, SymbolScanSortConfig, SymbolScanSaveConfig, TimeframeScanConfig, TimeframeScanSortConfig, TimeframeScanSaveConfig, MultiStrategyTimeframeScanConfig, MultiStrategyTimeframeScanSortConfig, MultiStrategyTimeframeScanSaveConfig, SymbolTimeframeScanConfig, SymbolTimeframeScanSortConfig, SymbolTimeframeScanSaveConfig, MultiStrategySymbolScanConfig, MultiStrategySymbolScanSortConfig, MultiStrategySymbolScanSaveConfig, MultiStrategySymbolTimeframeScanConfig, MultiStrategySymbolTimeframeScanSortConfig, MultiStrategySymbolTimeframeScanSaveConfig, QuerySymbolScanConfig, QuerySymbolScanSaveConfig, QueryTimeframeScanConfig, QueryTimeframeScanSaveConfig, MultiQueryTimeframeScanConfig, MultiQueryTimeframeScanSaveConfig, QuerySymbolTimeframeScanConfig, QuerySymbolTimeframeScanSaveConfig, MultiQuerySymbolScanConfig, MultiQuerySymbolScanSaveConfig, MultiQuerySymbolTimeframeScanConfig, MultiQuerySymbolTimeframeScanSaveConfig |
| [AppConfigApplier.cs](Konfigurasyon.md#cs7) | 1422 | AppConfigApplier |
| [AppConfigLoader.cs](Konfigurasyon.md#cs8) | 170 | AppConfigLoader |
| [SwingAnnotationConfig.cs](Konfigurasyon.md#cs9) | 60 | SwingAnnotationConfig, SwingAnnotationWindowConfig, SwingAnnotationRenderingConfig |

### src/AlgoTrade.Core/DataProvider

| Dosya | Satır | Türler |
|---|---|---|
| [MarketDataProvider.cs](Altyapi.md#cs11) | 204 | MarketDataProvider |

### src/AlgoTrade.Core/Logging

| Dosya | Satır | Türler |
|---|---|---|
| [ConsoleLogger.cs](Altyapi.md#cs12) | 75 | ConsoleLogger |
| [ILogSink.cs](Altyapi.md#cs13) | 57 | ILogSink |
| [LogEntry.cs](Altyapi.md#cs14) | 164 | LogEntry |
| [LogLevel.cs](Altyapi.md#cs15) | 39 | LogLevel |
| [LogManager.cs](Altyapi.md#cs16) | 803 | LogManager, LogManager.ConsoleCaptureScope |
| [LogSinks.cs](Altyapi.md#cs17) | 108 | LogSinks |

### src/AlgoTrade.Core/Logging/Sinks

| Dosya | Satır | Türler |
|---|---|---|
| [ConsoleSink.cs](Altyapi.md#cs18) | 89 | ConsoleSink |
| [DebugSink.cs](Altyapi.md#cs19) | 52 | DebugSink |
| [FileSink.cs](Altyapi.md#cs20) | 128 | FileSink |
| [NetworkSink.cs](Altyapi.md#cs21) | 87 | NetworkSink |

### src/AlgoTrade.Core/Python

| Dosya | Satır | Türler |
|---|---|---|
| [BundleReportPackager.cs](Gorsellestirme.md#cs22) | 159 | BundleReportPackager, BundleReportIndex, BundleReportEntry |
| [PythonPlotter.cs](Gorsellestirme.md#cs31) | 961 | PythonPlotter |

### src/AlgoTrade.Core/Python/DearImGuiBundleDataPlotter

| Dosya | Satır | Türler |
|---|---|---|
| [DearImGuiBundleDataPlotter.cs](Gorsellestirme.md#cs23) | 386 | DearImGuiBundleDataPlotter |

### src/AlgoTrade.Core/Python/DearPyGuiDataPlotter

| Dosya | Satır | Türler |
|---|---|---|
| [DearPyGuiDataPlotter.cs](Gorsellestirme.md#cs24) | 297 | DearPyGuiDataPlotter |
| [NpzReader.cs](Gorsellestirme.md#cs25) | 174 | NpzReader |
| [NpzWriter.cs](Gorsellestirme.md#cs26) | 158 | NpzWriter |
| [OfflineReplayPlaylist.cs](Gorsellestirme.md#cs27) | 554 | PlaylistEntry, ReplaySource, ViewPanelBuilder, OfflineReplayPlaylist |
| [OhlcAnnotationBundleConverter.cs](Gorsellestirme.md#cs28) | 202 | OhlcAnnotationBundleConverter, OhlcZigZagSeries |
| [TradeDataBundleConverter.cs](Gorsellestirme.md#cs29) | 481 | TradeDataBundleConverter, TradeDataBundleConverter.ChildOverlaySeries |
| [ZigZagMatrixExporter.cs](Gorsellestirme.md#cs30) | 188 | ZigZagMatrixExporter |

### src/AlgoTrade.Core/Scripting

| Dosya | Satır | Türler |
|---|---|---|
| [FilterScriptGlobals.cs](Altyapi.md#cs32) | 27 | FilterScriptGlobals |
| [ReadDataScriptGlobals.cs](Altyapi.md#cs33) | 20 | ReadDataScriptGlobals |
| [ReplaySimulationGlobals.cs](Altyapi.md#cs34) | 51 | ReplayTimingWindow, ReplaySimulationGlobals |
| [ScriptExecutor.cs](Altyapi.md#cs35) | 255 | ScriptExecutor, ScriptExecutionResult |
| [ScriptGlobals.cs](Altyapi.md#cs36) | 399 | ScriptGlobals |
| [SignalScriptGlobals.cs](Altyapi.md#cs37) | 40 | SignalScriptGlobals |
| [WriteToDiskScriptGlobals.cs](Altyapi.md#cs38) | 29 | WriteToDiskScriptGlobals |

### src/AlgoTrade.Core/StockData

| Dosya | Satır | Türler |
|---|---|---|
| [StockData.cs](Altyapi.md#cs39) | 95 | StockData |

### src/AlgoTrade.Core/StockDataReader

| Dosya | Satır | Türler |
|---|---|---|
| [StockDataReader.cs](Altyapi.md#cs40) | 344 | StockDataReader, StockDataReader.FilterMode |

### src/AlgoTrade.Core/Timer

| Dosya | Satır | Türler |
|---|---|---|
| [TimeManager.cs](Altyapi.md#cs41) | 289 | TimeManager, TimerInfo |

### src/AlgoTrade.Core/Trading

| Dosya | Satır | Türler |
|---|---|---|
| [AlgoTrader.cs](Motor.md#cs42) | 3542 | TraderApplyMode, AlgoTrader, StrategyConfigEntry, QueryConfigEntry, EquityCurveFilterConfigEntry, OptimizationParameterRangeEntry, SingleTraderSignalsConfig, MultipleTraderObjectSaveConfig, MultipleTraderConsensusConfig, SingleTraderSaveConfig, SingleTraderPlotConfig, SingleTraderOptimizationConfig, SingleTraderExportConfig, ConfirmingSingleTraderObjectSaveConfig, ConfirmingSingleTraderConfirmationConfig, ConfirmingMultipleTraderObjectSaveConfig, ConfirmingMultipleTraderConfirmationConfig, SingleTraderOptRangeConfig, SingleTraderOptTradeParamsConfig, SingleTraderOptLogConfig, SingleTraderOptSortOutputConfig, ChildTraderConfigEntry |

### src/AlgoTrade.Core/Trading/ChartStudies

| Dosya | Satır | Türler |
|---|---|---|
| [BaseChartStudy.cs](Gorsellestirme.md#cs43) | 10 | BaseChartStudy |
| [ChartStudyBundleConverter.cs](Gorsellestirme.md#cs44) | 131 | ChartStudyBundleConverter |
| [ChartStudyRegistry.cs](Gorsellestirme.md#cs45) | 39 | ChartStudyRegistry |
| [IChartStudy.cs](Gorsellestirme.md#cs46) | 14 | IChartStudy |
| [IndicatorDashboardChartStudy.cs](Gorsellestirme.md#cs47) | 113 | IndicatorDashboardChartStudy |

### src/AlgoTrade.Core/Trading/Core

| Dosya | Satır | Türler |
|---|---|---|
| [Flags.cs](Durum.md#cs48) | 98 | Flags |
| [InitialTradeParams.cs](Durum.md#cs49) | 651 | MarketTypes, InitialTradeParams |
| [KarAlZararKes.cs](Durum.md#cs50) | 560 | KarAlZararKes |
| [KarZarar.cs](Durum.md#cs51) | 420 | KarZarar |
| [Lists.cs](Durum.md#cs52) | 463 | Lists |
| [Signals.cs](Durum.md#cs53) | 280 | Signals |
| [Statistics.cs](Durum.md#cs54) | 3204 | Statistics, Statistics.PerformansRow, Statistics.OptimizationSummary, Statistics.OptimizationSummaryMinimal |
| [Status.cs](Durum.md#cs55) | 252 | Status |
| [TimeUtils.cs](Durum.md#cs56) | 220 | TimeUtils |
| [TradeSignals.cs](Durum.md#cs57) | 17 | TradeSignals |
| [VirtualPositionConfirmer.cs](Durum.md#cs58) | 176 | SignalConflictMode, VirtualPositionConfirmer |
| [zTradeStatistics.cs](Durum.md#cs59) | 163 | TradeStatistics |

### src/AlgoTrade.Core/Trading/EquityCurve

| Dosya | Satır | Türler |
|---|---|---|
| [EquityCurveFilterConfigLoader.cs](Durum.md#cs60) | 181 | EquityCurveFilterConfiguration, EquityCurveFilterConfigLoader |

### src/AlgoTrade.Core/Trading/Indicators

| Dosya | Satır | Türler |
|---|---|---|
| [IndicatorManager.cs](Gostergeler.md#cs64) | 297 | IndicatorManager |
| [IndicatorTest.cs](Gostergeler.md#cs65) | 463 | IndicatorTest |

### src/AlgoTrade.Core/Trading/Indicators/Base

| Dosya | Satır | Türler |
|---|---|---|
| [IndicatorConfig.cs](Gostergeler.md#cs61) | 78 | IndicatorConfig |
| [MAMethod.cs](Gostergeler.md#cs62) | 240 | MAMethod, MAMethodExtensions |
| [PriceSource.cs](Gostergeler.md#cs63) | 26 | PriceSource |

### src/AlgoTrade.Core/Trading/Indicators/Momentum

| Dosya | Satır | Türler |
|---|---|---|
| [MomentumIndicators.cs](Gostergeler.md#cs66) | 701 | MomentumIndicators |

### src/AlgoTrade.Core/Trading/Indicators/Momentum/Results

| Dosya | Satır | Türler |
|---|---|---|
| [MACDResult.cs](Gostergeler.md#cs67) | 65 | MACDResult |
| [OTTOResult.cs](Gostergeler.md#cs68) | 68 | OTTOResult |
| [RSIResult.cs](Gostergeler.md#cs69) | 65 | RSIResult |
| [StochasticOTTResult.cs](Gostergeler.md#cs70) | 82 | StochasticOTTResult |
| [StochasticResult.cs](Gostergeler.md#cs71) | 63 | StochasticResult |
| [WaveTrendResult.cs](Gostergeler.md#cs72) | 54 | WaveTrendResult |

### src/AlgoTrade.Core/Trading/Indicators/MovingAverages

| Dosya | Satır | Türler |
|---|---|---|
| [MovingAverageCalculator.Advanced.cs](Gostergeler.md#cs73) | 284 | MovingAverageCalculator |
| [MovingAverageCalculator.Advanced2.cs](Gostergeler.md#cs74) | 236 | MovingAverageCalculator |
| [MovingAverageCalculator.Compound.cs](Gostergeler.md#cs75) | 159 | MovingAverageCalculator |
| [MovingAverageCalculator.Exotic.cs](Gostergeler.md#cs76) | 568 | MovingAverageCalculator |
| [MovingAverageCalculator.Specialized.cs](Gostergeler.md#cs77) | 377 | MovingAverageCalculator |
| [MovingAverageCalculator.Statistical.cs](Gostergeler.md#cs78) | 146 | MovingAverageCalculator |
| [MovingAverageCalculator.cs](Gostergeler.md#cs79) | 474 | MovingAverageCalculator |

### src/AlgoTrade.Core/Trading/Indicators/PriceAction

| Dosya | Satır | Türler |
|---|---|---|
| [PriceActionIndicators.cs](Gostergeler.md#cs80) | 408 | PriceActionIndicators |

### src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results

| Dosya | Satır | Türler |
|---|---|---|
| [FractalsResult.cs](Gostergeler.md#cs81) | 49 | FractalsResult |
| [HHVLLVResult.cs](Gostergeler.md#cs82) | 54 | HHVLLVResult |
| [HeikinAshiResult.cs](Gostergeler.md#cs83) | 65 | HeikinAshiResult |
| [HigherHighLowerLowResult.cs](Gostergeler.md#cs84) | 71 | HigherHighLowerLowResult |
| [SwingPointsResult.cs](Gostergeler.md#cs85) | 57 | SwingPointsResult |
| [ZigZagResult.cs](Gostergeler.md#cs86) | 59 | ZigZagResult |

### src/AlgoTrade.Core/Trading/Indicators/SupportResistance

| Dosya | Satır | Türler |
|---|---|---|
| [SupportResistanceIndicators.cs](Gostergeler.md#cs93) | 846 | SupportResistanceIndicators |

### src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results

| Dosya | Satır | Türler |
|---|---|---|
| [CPRPivotPointsResult.cs](Gostergeler.md#cs87) | 118 | CPRPivotPointsResult |
| [CamarillaPivotPointsResult.cs](Gostergeler.md#cs88) | 108 | CamarillaPivotPointsResult |
| [ExtendedPivotPointsResult.cs](Gostergeler.md#cs89) | 126 | ExtendedPivotPointsResult |
| [FibonacciRetracementAutoResult.cs](Gostergeler.md#cs90) | 95 | FibonacciRetracementAutoResult |
| [FibonacciRetracementResult.cs](Gostergeler.md#cs91) | 83 | FibonacciRetracementResult |
| [PivotPointsResult.cs](Gostergeler.md#cs92) | 91 | PivotPointsResult |

### src/AlgoTrade.Core/Trading/Indicators/Trend

| Dosya | Satır | Türler |
|---|---|---|
| [TrendIndicators.cs](Gostergeler.md#cs107) | 1404 | TrendIndicators |

### src/AlgoTrade.Core/Trading/Indicators/Trend/Results

| Dosya | Satır | Türler |
|---|---|---|
| [ADXResult.cs](Gostergeler.md#cs94) | 73 | ADXResult |
| [AlphaTrendResult.cs](Gostergeler.md#cs95) | 45 | AlphaTrendResult |
| [AroonResult.cs](Gostergeler.md#cs96) | 62 | AroonResult |
| [HOTTLOTTResult.cs](Gostergeler.md#cs97) | 65 | HOTTLOTTResult |
| [IchimokuResult.cs](Gostergeler.md#cs98) | 96 | IchimokuResult |
| [MOSTResult.cs](Gostergeler.md#cs99) | 57 | MOSTResult |
| [MavilimWResult.cs](Gostergeler.md#cs100) | 57 | MavilimWResult |
| [OTTResult.cs](Gostergeler.md#cs101) | 65 | OTTResult |
| [PMaxResult.cs](Gostergeler.md#cs102) | 65 | PMaxResult |
| [PTTResult.cs](Gostergeler.md#cs103) | 65 | PTTResult |
| [ParabolicSARResult.cs](Gostergeler.md#cs104) | 63 | ParabolicSARResult |
| [SuperTrendResult.cs](Gostergeler.md#cs105) | 30 | SuperTrendResult |
| [VortexResult.cs](Gostergeler.md#cs106) | 59 | VortexResult |

### src/AlgoTrade.Core/Trading/Indicators/Utils

| Dosya | Satır | Türler |
|---|---|---|
| [PriceUtils.cs](Gostergeler.md#cs108) | 408 | PriceUtils |

### src/AlgoTrade.Core/Trading/Indicators/Volatility

| Dosya | Satır | Türler |
|---|---|---|
| [VolatilityIndicators.cs](Gostergeler.md#cs112) | 190 | VolatilityIndicators |

### src/AlgoTrade.Core/Trading/Indicators/Volatility/Results

| Dosya | Satır | Türler |
|---|---|---|
| [BollingerBandsResult.cs](Gostergeler.md#cs109) | 69 | BollingerBandsResult |
| [DonchianChannelResult.cs](Gostergeler.md#cs110) | 61 | DonchianChannelResult |
| [KeltnerChannelResult.cs](Gostergeler.md#cs111) | 65 | KeltnerChannelResult |

### src/AlgoTrade.Core/Trading/Indicators/Volume

| Dosya | Satır | Türler |
|---|---|---|
| [VolumeIndicators.cs](Gostergeler.md#cs113) | 276 | VolumeIndicators |

### src/AlgoTrade.Core/Trading/OptOverlay

| Dosya | Satır | Türler |
|---|---|---|
| [OptOverlayConfig.cs](Motor.md#cs114) | 298 | OptOverlayConfig, OptOverlayCompositeSignalConfig, OptOverlayBaseConfig, OptOverlayRunEntry, OptOverlaySignalsOverride, OptOverlayConfigLoader, OptOverlaySignalCompositor |

### src/AlgoTrade.Core/Trading/Queries

| Dosya | Satır | Türler |
|---|---|---|
| [QueryConfigLoader.cs](Stratejiler.md#cs115) | 187 | QueryParameterInfo, QueryConfiguration, QueryConfigLoader |
| [QueryRegistry.cs](Stratejiler.md#cs116) | 288 | QueryRegistry |
| [SimpleQuery.cs](Stratejiler.md#cs117) | 148 | SimpleQuery |

### src/AlgoTrade.Core/Trading/Query

| Dosya | Satır | Türler |
|---|---|---|
| [BaseQuery.cs](Stratejiler.md#cs118) | 146 | BaseQuery |
| [IQuery.cs](Stratejiler.md#cs119) | 45 | IQuery |

### src/AlgoTrade.Core/Trading/Strategies

| Dosya | Satır | Türler |
|---|---|---|
| [OptimizationConfigLoader.cs](Stratejiler.md#cs124) | 239 | OptimizationParameterRange, OptimizationConfiguration, OptimizationConfigLoader |
| [StrategyConfigLoader.cs](Stratejiler.md#cs154) | 239 | ParameterInfo, StrategyConfiguration, StrategyConfigLoader |
| [StrategyRegistry.cs](Stratejiler.md#cs155) | 291 | StrategyRegistry |

### src/AlgoTrade.Core/Trading/Strategies/CustomStrategies

| Dosya | Satır | Türler |
|---|---|---|
| [Strategy001_BarAcilisi.cs](Stratejiler.md#cs120) | 553 | Strategy001_BarAcilisi |
| [Strategy002_MaDamar.cs](Stratejiler.md#cs121) | 419 | Strategy002_MaDamar |
| [Strategy003_SaatReferansi.cs](Stratejiler.md#cs122) | 197 | Strategy003_SaatReferansi |
| [Strategy004_MAStrategy.cs](Stratejiler.md#cs123) | 180 | Strategy004_MAStrategy |

### src/AlgoTrade.Core/Trading/Strategies/ReplayStrategies

| Dosya | Satır | Türler |
|---|---|---|
| [ReplaySignalStrategy.cs](Stratejiler.md#cs125) | 104 | ReplaySignalStrategy |

### src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies

| Dosya | Satır | Türler |
|---|---|---|
| [SimpleADXStrategy.cs](Stratejiler.md#cs126) | 523 | SimpleADXStrategy |
| [SimpleATRStrategy.cs](Stratejiler.md#cs127) | 556 | SimpleATRStrategy |
| [SimpleAlphaTrendStrategy.cs](Stratejiler.md#cs128) | 529 | SimpleAlphaTrendStrategy |
| [SimpleBollingerStrategy.cs](Stratejiler.md#cs129) | 533 | SimpleBollingerStrategy |
| [SimpleCMFStrategy.cs](Stratejiler.md#cs130) | 510 | SimpleCMFStrategy |
| [SimpleComboStrategy.cs](Stratejiler.md#cs131) | 557 | SimpleComboStrategy |
| [SimpleComboStrategyRule001.cs](Stratejiler.md#cs132) | 403 | SimpleComboStrategyRule001 |
| [SimpleComboStrategyRule002.cs](Stratejiler.md#cs133) | 429 | SimpleComboStrategyRule002 |
| [SimpleComboStrategyRule003.cs](Stratejiler.md#cs134) | 421 | SimpleComboStrategyRule003 |
| [SimpleDIStrategy.cs](Stratejiler.md#cs135) | 514 | SimpleDIStrategy |
| [SimpleHHVLLVStrategy.cs](Stratejiler.md#cs136) | 589 | SimpleHHVLLVStrategy |
| [SimpleHYLYStrategy.cs](Stratejiler.md#cs137) | 552 | SimpleHYLYStrategy |
| [SimpleIchimokuStrategy.cs](Stratejiler.md#cs138) | 534 | SimpleIchimokuStrategy |
| [SimpleKairiStrategy.cs](Stratejiler.md#cs139) | 528 | SimpleKairiStrategy |
| [SimpleMACDStrategy.cs](Stratejiler.md#cs140) | 534 | SimpleMACDStrategy |
| [SimpleMAStrategy.cs](Stratejiler.md#cs141) | 651 | SimpleMAStrategy |
| [SimpleMFIStrategy.cs](Stratejiler.md#cs142) | 518 | SimpleMFIStrategy |
| [SimpleMavilimWStrategy.cs](Stratejiler.md#cs143) | 521 | SimpleMavilimWStrategy |
| [SimpleMomentumStrategy.cs](Stratejiler.md#cs144) | 518 | SimpleMomentumStrategy |
| [SimpleMostStrategy.cs](Stratejiler.md#cs145) | 659 | SimpleMostStrategy |
| [SimpleOTTStrategy.cs](Stratejiler.md#cs146) | 662 | SimpleOTTStrategy |
| [SimplePMaxStrategy.cs](Stratejiler.md#cs147) | 532 | SimplePMaxStrategy |
| [SimpleParabolicSARStrategy.cs](Stratejiler.md#cs148) | 657 | SimpleParabolicSARStrategy |
| [SimpleRSIStrategy.cs](Stratejiler.md#cs149) | 650 | SimpleRSIStrategy |
| [SimpleStochasticStrategy.cs](Stratejiler.md#cs150) | 516 | SimpleStochasticStrategy |
| [SimpleSuperTrendStrategy.cs](Stratejiler.md#cs151) | 655 | SimpleSuperTrendStrategy |
| [SimpleTillsonT3Strategy.cs](Stratejiler.md#cs152) | 521 | SimpleTillsonT3Strategy |
| [SimpleWaveTrendStrategy.cs](Stratejiler.md#cs153) | 278 | SimpleWaveTrendStrategy |

### src/AlgoTrade.Core/Trading/Strategy

| Dosya | Satır | Türler |
|---|---|---|
| [BaseStrategy.cs](Stratejiler.md#cs156) | 402 | BaseStrategy |
| [IStrategy.cs](Stratejiler.md#cs157) | 54 | IStrategy |

### src/AlgoTrade.Core/Trading/Traders

| Dosya | Satır | Türler |
|---|---|---|
| [ConfirmingMultipleTrader.cs](Motor.md#cs158) | 484 | ConfirmingMultipleTrader |
| [ConfirmingSingleTrader.cs](Motor.md#cs159) | 470 | ConfirmingSingleTrader |
| [MultiQuerySymbolScanner.cs](Taramalar.md#cs160) | 229 | MultiQuerySymbolScanner, MultiQuerySymbolScannerOptions, MultiQuerySymbolScanResult |
| [MultiQuerySymbolTimeframeScanner.cs](Taramalar.md#cs161) | 253 | MultiQuerySymbolTimeframeScanner, MultiQuerySymbolTimeframeScannerOptions, MultiQuerySymbolTimeframeScanResult |
| [MultiQueryTimeframeScanner.cs](Taramalar.md#cs162) | 232 | MultiQueryTimeframeScanner, MultiQueryTimeframeScannerOptions, QueryEntry, MultiQueryTimeframeScanResult, QuerySignalInfo |
| [MultiStrategySymbolScanner.cs](Taramalar.md#cs163) | 291 | MultiStrategySymbolScanner, MultiStrategySymbolScannerOptions |
| [MultiStrategySymbolTimeframeScanner.cs](Taramalar.md#cs164) | 310 | MultiStrategySymbolTimeframeScanner, MultiStrategySymbolTimeframeScannerOptions |
| [MultiStrategyTimeframeScanner.cs](Taramalar.md#cs165) | 274 | MultiStrategyTimeframeScanner, MultiStrategyTimeframeScannerOptions |
| [MultipleQuery.cs](Motor.md#cs166) | 75 | MultipleQuery |
| [MultipleTrader.cs](Motor.md#cs167) | 909 | MultipleTrader |
| [QuerySymbolScanner.cs](Taramalar.md#cs168) | 208 | QuerySymbolScanner, QuerySymbolScanOptions, QueryScanResult |
| [QuerySymbolTimeframeScanner.cs](Taramalar.md#cs169) | 224 | QuerySymbolTimeframeScanner, QuerySymbolTimeframeScannerOptions, QuerySymbolTimeframeScanResult |
| [QueryTimeframeScanner.cs](Taramalar.md#cs170) | 184 | QueryTimeframeScanner, QueryTimeframeScannerOptions, QueryTimeframeScanResult |
| [SingleTrader.cs](Motor.md#cs171) | 2750 | TraderRunMode, ConfirmationTrigger, TraderReportContext, SingleTrader |
| [SingleTraderOptimizer.cs](Motor.md#cs172) | 998 | StrategyFactory, ParameterRange, OptimizationResult, SingleTraderOptimizer |
| [SymbolScanner.cs](Taramalar.md#cs173) | 320 | SymbolScanner, SymbolScanOptions, ScanResult |
| [SymbolTimeframeScanner.cs](Taramalar.md#cs174) | 341 | SymbolTimeframeScanner, SymbolTimeframeScanOptions, SymbolTimeframeScanResult |
| [TimeframeScanner.cs](Taramalar.md#cs175) | 311 | TimeframeScanner, TimeframeScannerOptions, TimeframeScanResult, ChildSignalInfo |

### src/AlgoTrade.Core/Trading/Utils

| Dosya | Satır | Türler |
|---|---|---|
| [StatisticsExporter.cs](Durum.md#cs176) | 2432 | StatisticsExporter, StatisticsExporter.GridReportConfig, StatisticsExporter.GridReportModeConfig, StatisticsExporter.GridReportSectionConfig, StatisticsExporter.StatisticsExporterConfig, StatisticsExporter.SingleTraderNode, StatisticsExporter.VersionedColumnsNode, StatisticsExporter.SingleTraderStatisticsNode, StatisticsExporter.SingleTraderListsNode, StatisticsExporter.TraderListProfile, StatisticsExporter.SingleTraderPerformansNode, StatisticsExporter.SingleTraderOptimizationNode, StatisticsExporter.ListOutputs, StatisticsExporter.FullOutput, StatisticsExporter.ColumnConfig |
| [Utils.cs](Durum.md#cs177) | 297 | Utils |

### src/AlgoTrade.Core/Utils/FileUtils

| Dosya | Satır | Türler |
|---|---|---|
| [FileUtils.cs](Altyapi.md#cs178) | 290 | FileOpResult, FileUtils |

### src/AlgoTrade.LightweightCharts

| Dosya | Satır | Türler |
|---|---|---|
| [ChartFrame.cs](Uygulamalar.md#cs179) | 102 | ChartFrame |
| [LightweightChartsPlotter.cs](Uygulamalar.md#cs180) | 172 | LightweightChartsPlotter |
