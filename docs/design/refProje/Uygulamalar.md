# Console, WinForms, ReplayRunner ve tarayıcı sunucusu — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs1"></a>
## Program.cs

[AlgoTrade.Console/Program.cs](../../../../AlgoTrade/AlgoTrade.Console/Program.cs) · 5391 kaynak satırı

### Üst düzey yerel işlevler

| Satır | İşlev |
|---|---|
| 70 | `RunOutputInBackground(string operationName, Func<Task> operation)` |
| 98 | `WaitForBackgroundOutputsAsync()` |
| 112 | `OnReadMetaData(StockDataReader sender, ConcurrentDictionary<string, string> metaData)` |
| 129 | `OnProgress(StockDataReader sender, int count, bool isCompleted)` |
| 142 | `OnReadData(StockDataReader sender, List<StockData> data, long elapsedMs)` |
| 144 | `OnTraderProgress(int currentBar, int totalBars, double percentage)` |
| 154 | `MenuInput(string defaultReturn = "")` |
| 165 | `ReadMenuInput()` |
| 185 | `ReadMenuInputWithTimeout(int timeoutSeconds, string? defaultReturn = "")` |
| 267 | `ShowConfigSelectionMenu( string configType, List<(string name, string version, string display)> configs, int timeoutSeconds = 10)` |
| 307 | `ShowMultiConfigSelectionMenu( string configType, List<(string name, string version, string display)> configs, int timeoutSeconds = 15)` |
| 360 | `showRunModeMenu(int timeoutSeconds = 10)` |
| 396 | `ParseRunMode(string s)` |
| 403 | `saveStartupSequence(string operation, TraderRunMode? runMode = null)` |
| 418 | `runLastStartupSequence()` |
| 470 | `editAndReloadAppConfig()` |
| 489 | `reloadAppConfig()` |
| 497 | `DeleteFilesInGivenDirectory(string directoryPath, bool includeSubdirectories = true)` |
| 523 | `ConfigureStrategy(bool bShowConfigSelectionMenu = true)` |
| 557 | `ConfigureQuery(bool bShowConfigSelectionMenu = true)` |
| 588 | `ConfigureEquityCurveFilter(bool bShowConfigSelectionMenu = true)` |
| 614 | `ConfigureOptimization(bool bShowConfigSelectionMenu = true)` |
| 642 | `ConfigureStrategies()` |
| 676 | `ConfigureQueries()` |
| 708 | `ConfigureEquityCurveFilters()` |
| 740 | `readStockData(ReadDataConfig? cfg = null)` |
| 824 | `showReadDataPreview()` |
| 860 | `handleReadData()` |
| 891 | `runSingleTraderAlgoTrade()` |
| 1065 | `runMultipleTraderAlgoTrade()` |
| 1231 | `runConfirmingSingleTraderAlgoTrade()` |
| 1389 | `runConfirmingMultipleTraderAlgoTrade()` |
| 1547 | `runSingleTraderOptimization()` |
| 1584 | `runSymbolScan()` |
| 1641 | `runTimeframeScan()` |
| 1698 | `runMultiStrategyTimeframeScan()` |
| 1812 | `runSymbolTimeframeScan()` |
| 1869 | `runMultiStrategySymbolScan()` |
| 1976 | `runMultiStrategySymbolTimeframeScan()` |
| 2085 | `runQuerySymbolScan()` |
| 2130 | `runQueryTimeframeScan()` |
| 2175 | `runMultiQueryTimeframeScan()` |
| 2224 | `runQuerySymbolTimeframeScan()` |
| 2269 | `runMultiQuerySymbolScan()` |
| 2318 | `runMultiQuerySymbolTimeframeScan()` |
| 2371 | `showModeConfigSummary(string title)` |
| 2923 | `showSingleTraderRunPreview(TraderRunMode mode)` |
| 3073 | `showSingleTraderOptRunPreview()` |
| 3203 | `showMultipleTraderRunPreview()` |
| 3345 | `showConfirmingSingleTraderRunPreview()` |
| 3438 | `showConfirmingMultipleTraderRunPreview()` |
| 3560 | `handleSingleTrader()` |
| 3633 | `handleOptOverlayRuns()` |
| 3875 | `handleMultipleTrader()` |
| 3931 | `handleConfirmingSingleTrader()` |
| 3987 | `handleConfirmingMultipleTrader()` |
| 4043 | `handleSingleTraderOpt()` |
| 4098 | `handleSymbolScan()` |
| 4135 | `handleTimeframeScan()` |
| 4172 | `handleMultiStrategyTimeframeScan()` |
| 4209 | `handleSymbolTimeframeScan()` |
| 4246 | `handleMultiStrategySymbolScan()` |
| 4283 | `handleMultiStrategySymbolTimeframeScan()` |
| 4320 | `handleQuerySymbolScan()` |
| 4357 | `handleQueryTimeframeScan()` |
| 4394 | `handleMultiQueryTimeframeScan()` |
| 4431 | `handleQuerySymbolTimeframeScan()` |
| 4468 | `handleMultiQuerySymbolScan()` |
| 4505 | `handleMultiQuerySymbolTimeframeScan()` |
| 4549 | `readScriptFromFile()` |
| 4578 | `executeScriptWithCancellation(string code, ScriptGlobals globals, string? sourceDirectory = null)` |
| 4597 | `printScriptResult(ScriptExecutionResult result)` |
| 4622 | `runFullScript()` |
| 4660 | `runInteractiveScript()` |
| 4698 | `handleSwingAnnotation()` |
| 4832 | `handleChartStudy()` |
| 4926 | `showMainMenu()` |
| 5018 | `handleDearPyGuiPlotterTest()` |
| 5075 | `handleDearImGuiBundlePlotterTest()` |
| 5126 | `handleLightweightChartsTest()` |
| 5149 | `handleCSharpBridgePlotter()` |
| 5183 | `main()` |

<a id="cs2"></a>
## StartupSequence.cs

[AlgoTrade.Console/StartupSequence.cs](../../../../AlgoTrade/AlgoTrade.Console/StartupSequence.cs) · 36 kaynak satırı

<a id="cs2-3"></a>
### StartupSequence

`global` · `internal sealed class StartupSequence` · [L3](../../../../AlgoTrade/AlgoTrade.Console/StartupSequence.cs#L3)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 16 | `public static StartupSequence?` | `Load(string path)` |
| 29 | `public void` | `Save(string path)` |

**Özellikler**

- 5 · `public string Operation`
- 6 · `public bool ReadData`
- 7 · `public string RunMode`
- 8 · `public DateTime SavedAtUtc`

**Alanlar**

- 10 · `private static readonly JsonSerializerOptions JsonOptions`

<a id="cs3"></a>
## Program.cs

[AlgoTrade.ReplayRunner/Program.cs](../../../../AlgoTrade/AlgoTrade.ReplayRunner/Program.cs) · 196 kaynak satırı

### Üst düzey yerel işlevler

| Satır | İşlev |
|---|---|
| 144 | `WriteResult(string path, ReplayResult result)` |

<a id="cs3-154"></a>
### ReplayInput

`global` · `internal sealed class ReplayInput` · [L154](../../../../AlgoTrade/AlgoTrade.ReplayRunner/Program.cs#L154)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 162 | `public static ReplayInput` | `LoadFromFile(string path)` |

**Özellikler**

- 156 · `public string StockDataFilePath`
- 157 · `public string AppConfigPath`
- 158 · `public string[] Signals`
- 159 · `public string OutputBundleDir`
- 160 · `public string OutputBundleName`

<a id="cs3-189"></a>
### ReplayResult

`global` · `internal sealed class ReplayResult` · [L189](../../../../AlgoTrade/AlgoTrade.ReplayRunner/Program.cs#L189)

**Özellikler**

- 191 · `public bool Success`
- 192 · `public string? BundlePath`
- 193 · `public string? ViewPath`
- 194 · `public string? Error`

<a id="cs4"></a>
## MainForm.cs

[AlgoTrade.WinForms/MainForm.cs](../../../../AlgoTrade/AlgoTrade.WinForms/MainForm.cs) · 52 kaynak satırı

<a id="cs4-6"></a>
### MainForm

`AlgoTrade.WinForms` · `public class MainForm : Form` · [L6](../../../../AlgoTrade/AlgoTrade.WinForms/MainForm.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 13 | `public` | `MainForm()` |
| 38 | `private void` | `StartTrader()` |
| 45 | `private void` | `StopTrader()` |

**Alanlar**

- 8 · `private readonly AlgoTrader _trader`
- 9 · `private readonly ListBox _logList`
- 10 · `private readonly Button _startButton`
- 11 · `private readonly Button _stopButton`

<a id="cs5"></a>
## Program.cs

[AlgoTrade.WinForms/Program.cs](../../../../AlgoTrade/AlgoTrade.WinForms/Program.cs) · 15 kaynak satırı

<a id="cs5-5"></a>
### Program

`AlgoTrade.WinForms` · `static class Program` · [L5](../../../../AlgoTrade/AlgoTrade.WinForms/Program.cs#L5)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 7 | `static void` | `Main()` |

<a id="cs179"></a>
## ChartFrame.cs

[src/AlgoTrade.LightweightCharts/ChartFrame.cs](../../../../AlgoTrade/src/AlgoTrade.LightweightCharts/ChartFrame.cs) · 102 kaynak satırı

<a id="cs179-10"></a>
### ChartFrame

`AlgoTrade.LightweightCharts` · `internal sealed record ChartFrame(long Revision, byte[] Header, double[][] Columns)` · [L10](../../../../AlgoTrade/src/AlgoTrade.LightweightCharts/ChartFrame.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 12 | `internal static ChartFrame` | `Capture(long revision, IReadOnlyList<StockData> data, string symbol, string period, SingleTrader? trader)` |

<a id="cs180"></a>
## LightweightChartsPlotter.cs

[src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs](../../../../AlgoTrade/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs) · 172 kaynak satırı

<a id="cs180-16"></a>
### LightweightChartsPlotter

`AlgoTrade.LightweightCharts` · `public sealed class LightweightChartsPlotter : IAsyncDisposable` · [L16](../../../../AlgoTrade/src/AlgoTrade.LightweightCharts/LightweightChartsPlotter.cs#L16)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 28 | `public` | `LightweightChartsPlotter(int port = 0)` |
| 30 | `public Task` | `PlotAsync(SingleTrader trader)` |
| 33 | `public Task` | `PlotAsync(IReadOnlyList<StockData> data, string symbol, string period)` |
| 36 | `private async Task` | `PublishAsync(IReadOnlyList<StockData> data, string symbol, string period, SingleTrader? trader)` |
| 50 | `private static string` | `Resource(string name)` |
| 59 | `private async Task` | `StartAsync()` |
| 101 | `private async Task` | `WriteFrameAsync(HttpContext context)` |
| 122 | `private async Task` | `WatchAsync(HttpContext context)` |
| 147 | `public async Task` | `StopAsync()` |
| 165 | `public async ValueTask` | `DisposeAsync()` |

**Özellikler**

- 25 · `public string? Url`
- 26 · `public bool IsRunning`

**Alanlar**

- 18 · `private WebApplication? app`
- 19 · `private ChartFrame? latest`
- 20 · `private long revision`
- 21 · `private readonly ConcurrentDictionary<Guid, Channel<long>> viewers`
- 22 · `private readonly SemaphoreSlim gate`
- 23 · `private CancellationTokenSource stopping`
- 24 · `private readonly int port`
