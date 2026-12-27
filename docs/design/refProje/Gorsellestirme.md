# Python bağlantıları, paketler ve grafik çalışmaları — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs22"></a>
## BundleReportPackager.cs

[src/AlgoTrade.Core/Python/BundleReportPackager.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/BundleReportPackager.cs) · 159 kaynak satırı

<a id="cs22-9"></a>
### BundleReportPackager

`AlgoTrade.Core.Python` · `public static class BundleReportPackager` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Python/BundleReportPackager.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 25 | `public static string` | `Create(string bundlePath, string logsDir, string configsDir, string traderType)` |
| 45 | `public static string` | `IndexExistingReports(string bundlePath, string traderType)` |
| 68 | `private static void` | `WriteIndex(string indexPath, string bundlePath, string traderType, List<BundleReportEntry> entries)` |
| 84 | `private static void` | `CopyReports(string sourceDir, string reportsDir, List<BundleReportEntry> entries)` |
| 106 | `private static void` | `CopyConfigs(string configsDir, string reportsDir, List<BundleReportEntry> entries)` |
| 127 | `private static void` | `CopyOne(string source, string destination)` |
| 133 | `private static string` | `Classify(string path)` |
| 141 | `private static string` | `ToPortablePath(string path)` |

**Alanlar**

- 11 · `private static readonly string[] ReportPatterns`
- 18 · `private static readonly string[] ConfigNames`

<a id="cs22-144"></a>
### BundleReportIndex

`AlgoTrade.Core.Python` · `public sealed class BundleReportIndex` · [L144](../../../../AlgoTrade/src/AlgoTrade.Core/Python/BundleReportPackager.cs#L144)

**Özellikler**

- 146 · `public string Bundle`
- 147 · `public string TraderType`
- 148 · `public DateTimeOffset GeneratedAt`
- 149 · `public List<BundleReportEntry> Files`

<a id="cs22-152"></a>
### BundleReportEntry

`AlgoTrade.Core.Python` · `public sealed class BundleReportEntry` · [L152](../../../../AlgoTrade/src/AlgoTrade.Core/Python/BundleReportPackager.cs#L152)

**Özellikler**

- 154 · `public string Name`
- 155 · `public string Type`
- 156 · `public string Format`
- 157 · `public string Path`

<a id="cs23"></a>
## DearImGuiBundleDataPlotter.cs

[src/AlgoTrade.Core/Python/DearImGuiBundleDataPlotter/DearImGuiBundleDataPlotter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearImGuiBundleDataPlotter/DearImGuiBundleDataPlotter.cs) · 386 kaynak satırı

<a id="cs23-15"></a>
### DearImGuiBundleDataPlotter

`AlgoTrade.Core.Python.DearImGuiBundleDataPlotter` · `public class DearImGuiBundleDataPlotter : IDisposable` · [L15](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearImGuiBundleDataPlotter/DearImGuiBundleDataPlotter.cs#L15)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 46 | `public` | `DearImGuiBundleDataPlotter()` |
| 48 | `public void` | `SetLogger(LogManager? logger)` |
| 54 | `public void` | `PrepareStartupBundle(string bundlePath, string? viewPath = null)` |
| 84 | `public void` | `StartPlotter(bool emptyStart = false)` |
| 112 | `public void` | `StopPlotter(int gracefulTimeoutMs = 3000)` |
| 154 | `public string` | `LoadBundle(string bundlePath, string? viewPath = null, bool blockUntilClosed = false)` |
| 179 | `public async Task<bool>` | `WaitForCommandProcessedAsync( string commandFileName, TimeSpan timeout, CancellationToken cancellationToken = default)` |
| 206 | `public void` | `WaitForExit()` |
| 218 | `private string` | `ToInputsRelativePath(string path)` |
| 236 | `public void` | `ClearPanel(int panelId)` |
| 248 | `public void` | `ClearAllPanels()` |
| 261 | `public void` | `ReloadCurrent()` |
| 274 | `public string` | `OpenScript(string fileName, bool run = false)` |
| 299 | `public void` | `AddSeriesFromBundle(int panelId, string source, string? name = null, int? dataId = null)` |
| 323 | `public void` | `Shutdown()` |
| 336 | `private string` | `WriteCommand(string commandName, object payload)` |
| 369 | `protected virtual void` | `Dispose(bool disposing)` |
| 378 | `public void` | `Dispose()` |

**Özellikler**

- 20 · `public string ProjectDir`
- 23 · `public string PythonExePath`
- 26 · `public string MainScriptPath`
- 29 · `public bool IsRunning`
- 35 · `public string CommandsDir`

**Alanlar**

- 37 · `private Process? _process`
- 38 · `private LogManager? _logger`
- 39 · `private bool _disposed`
- 40 · `private int _commandSequence`

<a id="cs24"></a>
## DearPyGuiDataPlotter.cs

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/DearPyGuiDataPlotter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/DearPyGuiDataPlotter.cs) · 297 kaynak satırı

<a id="cs24-14"></a>
### DearPyGuiDataPlotter

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public class DearPyGuiDataPlotter : IDisposable` · [L14](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/DearPyGuiDataPlotter.cs#L14)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 45 | `public` | `DearPyGuiDataPlotter()` |
| 47 | `public void` | `SetLogger(LogManager? logger)` |
| 57 | `public void` | `StartPlotter()` |
| 84 | `public void` | `StopPlotter(int gracefulTimeoutMs = 3000)` |
| 126 | `public void` | `LoadBundle(string bundlePath, string? viewPath = null, bool blockUntilClosed = false)` |
| 150 | `public void` | `WaitForExit()` |
| 162 | `private string` | `ToInputsRelativePath(string path)` |
| 180 | `public void` | `ClearPanel(int panelId)` |
| 192 | `public void` | `ClearAllPanels()` |
| 205 | `public void` | `ReloadCurrent()` |
| 223 | `public void` | `AddSeriesFromBundle(int panelId, string source, string? name = null, int? dataId = null)` |
| 247 | `public void` | `Shutdown()` |
| 260 | `private void` | `WriteCommand(string commandName, object payload)` |
| 280 | `protected virtual void` | `Dispose(bool disposing)` |
| 289 | `public void` | `Dispose()` |

**Özellikler**

- 19 · `public string ProjectDir`
- 22 · `public string PythonExePath`
- 25 · `public string MainScriptPath`
- 28 · `public bool IsRunning`
- 34 · `public string CommandsDir`

**Alanlar**

- 36 · `private Process? _process`
- 37 · `private LogManager? _logger`
- 38 · `private bool _disposed`
- 39 · `private int _commandSequence`

<a id="cs25"></a>
## NpzReader.cs

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/NpzReader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/NpzReader.cs) · 174 kaynak satırı

<a id="cs25-13"></a>
### NpzReader

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public class NpzReader` · [L13](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/NpzReader.cs#L13)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 17 | `public` | `NpzReader(string path)` |
| 41 | `public bool` | `Contains(string name)` |
| 44 | `public double[]` | `ReadDoubleArray(string name)` |
| 59 | `public double[,]` | `ReadDouble2DArray(string name)` |
| 82 | `public long[]` | `ReadLongArray(string name)` |
| 97 | `public string[]` | `ReadStringArray(string name)` |
| 112 | `public string` | `ReadScalarString(string name)` |
| 122 | `private static int` | `ParseUnicodeWidth(string descr, string name)` |
| 134 | `private (string Descr, int[] Shape, byte[] Data)` | `ParseNpy(string name)` |

**Özellikler**

- 39 · `public IReadOnlyCollection<string> Names`

**Alanlar**

- 15 · `private readonly Dictionary<string, byte[]> _rawEntries`

<a id="cs26"></a>
## NpzWriter.cs

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/NpzWriter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/NpzWriter.cs) · 158 kaynak satırı

<a id="cs26-12"></a>
### NpzWriter

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public class NpzWriter` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/NpzWriter.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 19 | `public void` | `AddFloatArray(string name, IReadOnlyList<double> values)` |
| 29 | `public void` | `AddFloat2DArray(string name, double[,] values)` |
| 48 | `public void` | `AddIntArray(string name, IReadOnlyList<long> values)` |
| 62 | `public void` | `AddStringArray(string name, IReadOnlyList<string> values)` |
| 82 | `public void` | `AddScalarString(string name, string value)` |
| 94 | `public void` | `Save(string path)` |
| 124 | `private static byte[]` | `BuildNpy(string descr, string shapeTuple, byte[] data)` |

**Alanlar**

- 14 · `private const int ArrayAlign`
- 16 · `private readonly List<(string Name, byte[] NpyBytes)> _entries`

<a id="cs27"></a>
## OfflineReplayPlaylist.cs

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OfflineReplayPlaylist.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OfflineReplayPlaylist.cs) · 554 kaynak satırı

<a id="cs27-7"></a>
### PlaylistEntry

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public record PlaylistEntry(string BundlePath, string Label, int[] Color)` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OfflineReplayPlaylist.cs#L7)

<a id="cs27-16"></a>
### ReplaySource

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public record ReplaySource(string Label, int[] Color, double[] Signal, double[]? PnL)` · [L16](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OfflineReplayPlaylist.cs#L16)

<a id="cs27-28"></a>
### ViewPanelBuilder

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public class ViewPanelBuilder` · [L28](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OfflineReplayPlaylist.cs#L28)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 40 | `public` | `ViewPanelBuilder(string id, string? name = null, string? caption = null, int height = 220)` |
| 49 | `public ViewPanelBuilder` | `AddSignal(ReplaySource source)` |
| 53 | `public ViewPanelBuilder` | `AddPnL(ReplaySource source)` |
| 64 | `public ViewPanelBuilder` | `AddSeries(string seriesName, string label, int[] color, double[] data)` |

**Özellikler**

- 30 · `public string Id`
- 31 · `public string Name`
- 32 · `public string Caption`
- 33 · `public int Height`
- 34 · `public string? YLabel`
- 35 · `public double[]? YFixedRange`
- 38 · `internal IReadOnlyList<(string SeriesName, string Label, int[] Color, double[] Data)> SeriesList`

**Alanlar**

- 37 · `private readonly List<(string SeriesName, string Label, int[] Color, double[] Data)> _series`

<a id="cs27-79"></a>
### OfflineReplayPlaylist

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public static class OfflineReplayPlaylist` · [L79](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OfflineReplayPlaylist.cs#L79)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 85 | `public static List<PlaylistEntry>` | `Load(string playlistPath, string rootDirForRelativePaths)` |
| 120 | `public static (string bundlePath, string viewPath)` | `LoadInputJson( string inputJsonPath, string rootDirForRelativePaths)` |
| 146 | `public static List<ReplaySource>` | `ReadSources(string combinedBundlePath, List<PlaylistEntry> playlistEntries)` |
| 205 | `public static (string bundlePath, string viewPath)` | `WriteCustomBundle(string sourceCombinedBundlePath, List<ViewPanelBuilder> panels, string outputDir, string fileBaseName, double[]? ohlcSignal = null, bool includeOhlcSignal = true)` |
| 317 | `public static void` | `WriteInputJson(string inputJsonPath, string rootRelativeBundlePath, string rootRelativeViewPath)` |
| 342 | `public static (string bundlePath, string viewPath)` | `MergeToBundle( List<PlaylistEntry> entries, string outputDir, string fileBaseName = "combined", bool useMajorityConsensusSignal = true)` |
| 467 | `private static long[]` | `BuildSignalCodes(long[] signalSteps, int n)` |
| 491 | `private static double[]` | `PadOrTrim(double[] values, int n)` |
| 503 | `private static Dictionary<string, object?>` | `Series(string source, string? name = null, string? label = null, int? dataId = null, int[]? color = null)` |
| 514 | `private static Dictionary<string, object?>` | `Panel(string id, string name, string caption, int height, int ySyncId, List<Dictionary<string, object?>> ser, string? yLabel = null, double[]? yFixedRange = null)` |
| 531 | `private static string` | `BuildAndWriteView(string outputDir, string fileBaseName, List<(string Label, string SignalName, string? PnLName, int[] Color)> series)` |

<a id="cs28"></a>
## OhlcAnnotationBundleConverter.cs

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OhlcAnnotationBundleConverter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OhlcAnnotationBundleConverter.cs) · 202 kaynak satırı

<a id="cs28-10"></a>
### OhlcAnnotationBundleConverter

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public sealed class OhlcAnnotationBundleConverter` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OhlcAnnotationBundleConverter.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 12 | `public (string bundlePath, string viewPath)` | `Convert( IReadOnlyList<StockData> data, string outputDir, string symbol, string period, SwingAnnotationConfig config, string? sessionDirectory = null, IReadOnlyList<OhlcZigZagSeries>? zigZagSeries = null, bool showManualMarkers = true, bool showZigZagMarkers = true, string fileBaseName = "swing_annotation_bundle")` |
| 159 | `private static object[]` | `BuildViewSeries(string symbol, IReadOnlyList<OhlcZigZagSeries>? series)` |
| 178 | `private static double[,]` | `BuildMatrix( IReadOnlyList<OhlcZigZagSeries> series, int count, Func<OhlcZigZagSeries, IReadOnlyList<double>> selector)` |

<a id="cs28-193"></a>
### OhlcZigZagSeries

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public sealed record OhlcZigZagSeries( string Name, double Deviation, double[] LineValues, int[] Pivots, double[] PivotPrices, int[] Color, bool ShowPivotMarkers, bool Visible)` · [L193](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/OhlcAnnotationBundleConverter.cs#L193)

<a id="cs29"></a>
## TradeDataBundleConverter.cs

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs) · 481 kaynak satırı

<a id="cs29-27"></a>
### TradeDataBundleConverter

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public class TradeDataBundleConverter` · [L27](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs#L27)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 33 | `public (string bundlePath, string viewPath)` | `ConvertSingleTrader(SingleTrader trader, string outputDir, string fileBaseName = "latest_bundle")` |
| 53 | `public (string bundlePath, string viewPath)` | `ConvertMultipleTrader(MultipleTrader multipleTrader, string outputDir, string fileBaseName = "latest_bundle")` |
| 69 | `public (string bundlePath, string viewPath)` | `ConvertSingleTrader(SingleTrader trader, string outputDir, string fileBaseName, IReadOnlyDictionary<string, double[]> strategyIndicators)` |
| 94 | `public (string bundlePath, string viewPath)` | `ConvertOptOverlayRuns( List<SingleTrader> overlayTraders, IReadOnlyList<string> overlayLabels, string outputDir, string fileBaseName = "opt_overlay_bundle", double[]? mainSignalOverride = null, int mainTraderIndex = 0)` |
| 111 | `private static (string bundlePath, string viewPath)` | `ConvertCore(SingleTrader trader, string outputDir, string fileBaseName, List<SingleTrader> childTraders, bool includeChildReturnOverlays, bool includeRunMetrics = false, IReadOnlyDictionary<string, double[]>? strategyIndicatorOverride = null, IReadOnlyList<string>? childLabels = null, double[]? mainSignalOverride = null)` |
| 294 | `private static int[]` | `ChildColor(int traderColorIndex)` |
| 309 | `private static long[]` | `BuildSignalCodes(IReadOnlyList<double> sinyalList, int n)` |
| 333 | `private static double[]` | `PadOrTrim(double[] values, int n)` |
| 351 | `private static string` | `BuildAndWriteView(string outputDir, string fileBaseName, string? symbol, List<string> strategyIndicatorNames, List<ChildOverlaySeries> childOverlays, bool includeChildReturnOverlays, bool includeMetricGrid)` |

**Alanlar**

- 281 · `private static readonly int[][] TraderColors`

<a id="cs29-297"></a>
### TradeDataBundleConverter.ChildOverlaySeries

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `private sealed record ChildOverlaySeries(string Label, string SignalName, string PnLName, string PnLPctName, string ReturnName, string NetReturnName, string ReturnPctName, string NetReturnPctName, int[] Color)` · [L297](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/TradeDataBundleConverter.cs#L297)

<a id="cs30"></a>
## ZigZagMatrixExporter.cs

27 Aralık 2026 kaynak kontrolü. refProje’de Console, etkin ve pozitif eşikli ZigZagProfiles öğeleri için PriceAction.ZigZag çağırır. Visible çizim ayarıdır. ZigZagMatrixExporter bar başına bir satır, profil başına bir sütun üretir. Result dip ve tepe sayılarını, Score işaretli toplamı verir. IncludeUnconfirmedLastPivot kapalıyken her profilin son sıfır olmayan dizi elemanı çıkarılır. Aynı bar indeksine birden fazla dönüş yazılırsa son değer kalır. AlgoTradeWithGPT tarafındaki [bağımsız analiz](../ZigZag.md) olayları teyit anında ayrı kaydeder.

[src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/ZigZagMatrixExporter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/ZigZagMatrixExporter.cs) · 188 kaynak satırı

<a id="cs30-8"></a>
### ZigZagMatrixExporter

`AlgoTrade.Core.Python.DearPyGuiDataPlotter` · `public sealed class ZigZagMatrixExporter` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Python/DearPyGuiDataPlotter/ZigZagMatrixExporter.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 12 | `public (string? csvPath, string? txtPath)` | `Export( IReadOnlyList<StockData> data, IReadOnlyList<OhlcZigZagSeries> profiles, string outputDirectory, string symbol, string period, ZigZagExportConfig config)` |
| 43 | `private static void` | `WriteCsv( string targetPath, IReadOnlyList<StockData> data, IReadOnlyList<OhlcZigZagSeries> profiles, int[] ignoredLastPivot)` |
| 80 | `private static void` | `WriteTxt( string targetPath, IReadOnlyList<StockData> data, IReadOnlyList<OhlcZigZagSeries> profiles, int[] ignoredLastPivot, string symbol, string period)` |
| 120 | `private static string` | `BuildTxtHeader(IReadOnlyList<OhlcZigZagSeries> profiles)` |
| 135 | `private static string` | `BuildResult(int troughCount, int peakCount)` |
| 143 | `private static string` | `Number(double value)` |
| 144 | `private static string` | `CsvEscape(string value)` |
| 147 | `private static void` | `WriteAtomic(string targetPath, Action<StreamWriter> write, Encoding encoding)` |

**Alanlar**

- 10 · `private static readonly CultureInfo Invariant`

<a id="cs31"></a>
## PythonPlotter.cs

[src/AlgoTrade.Core/Python/PythonPlotter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Python/PythonPlotter.cs) · 961 kaynak satırı

<a id="cs31-21"></a>
### PythonPlotter

`AlgoTrade.Core.Python` · `public class PythonPlotter : IDisposable` · [L21](../../../../AlgoTrade/src/AlgoTrade.Core/Python/PythonPlotter.cs#L21)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 81 | `public` | `PythonPlotter()` |
| 84 | `public` | `PythonPlotter(string pythonDll)` |
| 89 | `public void` | `SetLogger(LogManager? logger)` |
| 90 | `public void` | `SetIndicators(IndicatorManager? ind)` |
| 100 | `public void` | `Initialize()` |
| 201 | `public static void` | `Shutdown()` |
| 227 | `public void` | `RunHello()` |
| 241 | `public void` | `PlotOptimizationResults(List<OptimizationResult> results)` |
| 275 | `public void` | `PlotSingleTraderData(SingleTrader trader)` |
| 320 | `public void` | `PlotMultipleTraderData(MultipleTrader multipleTrader)` |
| 399 | `public void` | `PlotBundleFile(string bundlePath, string? viewPath = null)` |
| 448 | `public void` | `PlotBundleFileFromDisk(string bundlePath, string? viewPath = null)` |
| 482 | `public void` | `PlotBundlePlaylist(IEnumerable<string> bundlePaths)` |
| 526 | `public (string bundlePath, string viewPath)` | `SaveBundleToDisk(SingleTrader trader, string outputDir, string fileBaseName = "latest_bundle")` |
| 536 | `public (string bundlePath, string viewPath)` | `SaveBundleToDisk(MultipleTrader multipleTrader, string outputDir, string fileBaseName = "latest_bundle")` |
| 551 | `private void` | `ExtractBundleData(NpzReader reader)` |
| 641 | `private void` | `ExtractTraderData(SingleTrader trader, Lists lists)` |
| 672 | `private dynamic` | `BuildPyTradeData()` |
| 776 | `private bool` | `CallPlotDataImgBundleNew(dynamic tradeData)` |
| 853 | `private void` | `CallPlotMultipleTraderData(PyList traderList)` |
| 895 | `private static void` | `SetPyIndicators(dynamic tradeData, Dictionary<string, double[]?> indicators)` |
| 907 | `private void` | `EnsureInitialized()` |
| 923 | `private string?` | `FindPythonDll()` |
| 942 | `protected virtual void` | `Dispose(bool disposing)` |
| 950 | `public void` | `Dispose()` |

**Özellikler**

- 26 · `public bool IsInitialized`
- 33 · `public string PythonDll`
- 40 · `public string PythonScriptsDir`

**Alanlar**

- 43 · `private static bool _engineStarted`
- 44 · `private static readonly object _engineLock`
- 46 · `private bool _disposed`
- 47 · `private LogManager? _logger`
- 48 · `private IndicatorManager? _indicators`
- 54 · `private List<DateTime> _dateTimes`
- 55 · `private List<DateTime> _dates`
- 56 · `private List<TimeSpan> _times`
- 57 · `private List<double> _opens`
- 58 · `private List<double> _highs`
- 59 · `private List<double> _lows`
- 60 · `private List<double> _closes`
- 61 · `private List<long> _volumes`
- 62 · `private List<long> _lots`
- 63 · `private List<double> _sinyalList`
- 64 · `private List<double> _karZararFiyatList`
- 65 · `private List<double> _bakiyeFiyatList`
- 66 · `private List<double> _getiriFiyatList`
- 67 · `private List<double> _komisyonFiyatList`
- 68 · `private List<double> _bakiyeFiyatNetList`
- 69 · `private List<double> _getiriFiyatNetList`
- 70 · `private List<double> _karZararFiyatYuzdeList`
- 71 · `private List<double> _getiriFiyatYuzdeList`
- 72 · `private List<double> _getiriFiyatNetYuzdeList`
- 73 · `private Dictionary<string, double[]>? _strategyIndicators`
- 74 · `private string _title`
- 75 · `private string _periyot`

<a id="cs43"></a>
## BaseChartStudy.cs

[src/AlgoTrade.Core/Trading/ChartStudies/BaseChartStudy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/BaseChartStudy.cs) · 10 kaynak satırı

<a id="cs43-3"></a>
### BaseChartStudy

`AlgoTrade.Core.Trading.ChartStudies` · `public abstract class BaseChartStudy : IChartStudy` · [L3](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/BaseChartStudy.cs#L3)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 8 | `public abstract string` | `BuildScript()` |

**Özellikler**

- 5 · `public abstract string Name`
- 6 · `public virtual string DisplayName`
- 7 · `public abstract string ScriptFileName`

<a id="cs44"></a>
## ChartStudyBundleConverter.cs

[src/AlgoTrade.Core/Trading/ChartStudies/ChartStudyBundleConverter.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/ChartStudyBundleConverter.cs) · 131 kaynak satırı

<a id="cs44-8"></a>
### ChartStudyBundleConverter

`AlgoTrade.Core.Trading.ChartStudies` · `public sealed class ChartStudyBundleConverter` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/ChartStudyBundleConverter.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 10 | `public (string bundlePath, string viewPath)` | `Convert( IReadOnlyList<StockData> data, string outputDir, string symbol, string period, string startupScript, string fileBaseName = "chart_study")` |
| 109 | `private static object` | `IndicatorSeries(string name, int dataId)` |
| 112 | `private static object` | `Panel( string id, string caption, int height, int ySyncId, string[] seriesNames, double[]? fixedRange = null, double[]? levels = null)` |

<a id="cs45"></a>
## ChartStudyRegistry.cs

[src/AlgoTrade.Core/Trading/ChartStudies/ChartStudyRegistry.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/ChartStudyRegistry.cs) · 39 kaynak satırı

<a id="cs45-5"></a>
### ChartStudyRegistry

`AlgoTrade.Core.Trading.ChartStudies` · `public sealed class ChartStudyRegistry` · [L5](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/ChartStudyRegistry.cs#L5)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 9 | `public` | `ChartStudyRegistry()` |
| 11 | `public void` | `AutoRegister(Assembly? assembly = null)` |
| 21 | `public IReadOnlyCollection<string>` | `GetStudyNames()` |
| 24 | `public IChartStudy` | `Create(string? studyName = null)` |

**Alanlar**

- 7 · `private readonly Dictionary<string, Type> _studyTypes`

<a id="cs46"></a>
## IChartStudy.cs

[src/AlgoTrade.Core/Trading/ChartStudies/IChartStudy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/IChartStudy.cs) · 14 kaynak satırı

<a id="cs46-7"></a>
### IChartStudy

`AlgoTrade.Core.Trading.ChartStudies` · `public interface IChartStudy` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/IChartStudy.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 12 | `string` | `BuildScript()` |

**Özellikler**

- 9 · `string Name`
- 10 · `string DisplayName`
- 11 · `string ScriptFileName`

<a id="cs47"></a>
## IndicatorDashboardChartStudy.cs

[src/AlgoTrade.Core/Trading/ChartStudies/IndicatorDashboardChartStudy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/IndicatorDashboardChartStudy.cs) · 113 kaynak satırı

<a id="cs47-8"></a>
### IndicatorDashboardChartStudy

`AlgoTrade.Core.Trading.ChartStudies` · `public sealed class IndicatorDashboardChartStudy : BaseChartStudy` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/ChartStudies/IndicatorDashboardChartStudy.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 14 | `public override string` | `BuildScript()` |

**Özellikler**

- 10 · `public override string Name`
- 11 · `public override string DisplayName`
- 12 · `public override string ScriptFileName`
