# Veri, log, zaman, betik ve dosya altyapısı — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs11"></a>
## MarketDataProvider.cs

[src/AlgoTrade.Core/DataProvider/MarketDataProvider.cs](../../../../AlgoTrade/src/AlgoTrade.Core/DataProvider/MarketDataProvider.cs) · 204 kaynak satırı

<a id="cs11-12"></a>
### MarketDataProvider

`AlgoTrade.Core.DataProvider` · `public class MarketDataProvider` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/DataProvider/MarketDataProvider.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 36 | `public virtual double[]` | `GetClosePrices()` |
| 45 | `public virtual double[]` | `GetOpenPrices()` |
| 54 | `public virtual double[]` | `GetHighPrices()` |
| 63 | `public virtual double[]` | `GetLowPrices()` |
| 72 | `public virtual long[]` | `GetVolume()` |
| 81 | `public virtual long[]` | `GetLotSizes()` |
| 94 | `public virtual DateTime[]` | `GetDateTimes()` |
| 103 | `public virtual DateOnly[]` | `GetDates()` |
| 112 | `public virtual TimeOnly[]` | `GetTimes()` |
| 121 | `public virtual long[]` | `GetEpochTimes()` |
| 134 | `protected virtual void` | `ValidateInitialized()` |
| 147 | `public virtual List<StockData>` | `GetData()` |
| 152 | `public virtual List<StockData>` | `GetData(int start, int end)` |
| 164 | `public virtual int` | `GetDataCount()` |
| 170 | `public virtual int` | `GetLastBarIndex()` |
| 185 | `public virtual (DateTime Start, DateTime End)` | `GetDataRange()` |
| 191 | `public virtual StringBuilder` | `GetDataInfo()` |

**Özellikler**

- 22 · `public List<StockData> Data`
- 27 · `public virtual bool IsInitialized`
- 28 · `public virtual bool IsDataRead`
- 29 · `public virtual bool IsDataReady`
- 180 · `public virtual int LastBarIndex`

**Alanlar**

- 17 · `protected List<StockData> _data`

<a id="cs12"></a>
## ConsoleLogger.cs

[src/AlgoTrade.Core/Logging/ConsoleLogger.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/ConsoleLogger.cs) · 75 kaynak satırı

<a id="cs12-12"></a>
### ConsoleLogger

`AlgoTrade.Core.Logging` · `public class ConsoleLogger` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/ConsoleLogger.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 20 | `public void` | `Write(string message)` |
| 26 | `public void` | `WriteLine(string message)` |
| 32 | `public void` | `WriteLine()` |
| 38 | `public void` | `Write(string message, ConsoleColor color)` |
| 47 | `public void` | `WriteLine(string message, ConsoleColor color)` |
| 56 | `public void` | `Clear()` |
| 61 | `private string` | `BuildMessage(string message)` |

**Özellikler**

- 14 · `public bool IsEnabled`
- 15 · `public bool ShowTimestamp`
- 16 · `public bool ShowLevel`
- 17 · `public bool ShowSource`
- 18 · `public string Source`

<a id="cs13"></a>
## ILogSink.cs

[src/AlgoTrade.Core/Logging/ILogSink.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/ILogSink.cs) · 57 kaynak satırı

<a id="cs13-8"></a>
### ILogSink

`AlgoTrade.Core.Logging` · `public interface ILogSink : IDisposable` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/ILogSink.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 44 | `void` | `Write(LogEntry entry)` |
| 49 | `void` | `Clear()` |
| 54 | `void` | `Flush()` |

**Özellikler**

- 13 · `string Name`
- 18 · `LogSinks SinkType`
- 23 · `bool IsEnabled`
- 28 · `bool ShowTimestamp`
- 33 · `bool ShowLevel`
- 38 · `bool ShowSource`

<a id="cs14"></a>
## LogEntry.cs

[src/AlgoTrade.Core/Logging/LogEntry.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogEntry.cs) · 164 kaynak satırı

<a id="cs14-12"></a>
### LogEntry

`AlgoTrade.Core.Logging` · `public class LogEntry` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogEntry.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 69 | `public` | `LogEntry( LogLevel level, string message, string source = "", Exception? exception = null, Dictionary<string, object>? properties = null, LogSinks targetSinks = LogSinks.All, bool isRaw = false, ConsoleColor? color = null)` |
| 95 | `public override string` | `ToString()` |
| 103 | `public string` | `ToString(string format)` |
| 128 | `public string` | `ToString(bool showTimestamp, bool showLevel, bool showSource)` |
| 144 | `private string` | `GetPropertiesText()` |
| 153 | `private string` | `ToJson()` |

**Özellikler**

- 17 · `public DateTime Timestamp`
- 22 · `public LogLevel Level`
- 27 · `public int ThreadId`
- 32 · `public string? ThreadName`
- 37 · `public string Source`
- 42 · `public string Message`
- 47 · `public Exception? Exception`
- 52 · `public IReadOnlyDictionary<string, object>? Properties`
- 57 · `public LogSinks TargetSinks`
- 62 · `public bool IsRaw`
- 67 · `public ConsoleColor? Color`

<a id="cs15"></a>
## LogLevel.cs

[src/AlgoTrade.Core/Logging/LogLevel.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogLevel.cs) · 39 kaynak satırı

<a id="cs15-6"></a>
### LogLevel

`AlgoTrade.Core.Logging` · `public enum LogLevel` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogLevel.cs#L6)

`Trace` · `Debug` · `Info` · `Warning` · `Error` · `Fatal`

<a id="cs16"></a>
## LogManager.cs

[src/AlgoTrade.Core/Logging/LogManager.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogManager.cs) · 803 kaynak satırı

<a id="cs16-36"></a>
### LogManager

`AlgoTrade.Core.Logging` · `public class LogManager : IDisposable` · [L36](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogManager.cs#L36)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 110 | `private` | `LogManager()` |
| 136 | `public static LogManager` | `GetInstance()` |
| 144 | `public static LogManager` | `GetNewInstance()` |
| 158 | `public static ConsoleLogger` | `GetConsoleLogger()` |
| 167 | `public static void` | `DisableConsoleSink()` |
| 172 | `public static void` | `EnableConsoleSink()` |
| 177 | `public static void` | `DisableFileSink()` |
| 182 | `public static void` | `EnableFileSink()` |
| 187 | `public static void` | `DisableDebugSink()` |
| 192 | `public static void` | `EnableDebugSink()` |
| 198 | `public ConsoleCaptureScope` | `BeginConsoleCapture()` |
| 212 | `public static void` | `EnableTimestamp(LogSinks? sinkType = null)` |
| 213 | `public static void` | `DisableTimestamp(LogSinks? sinkType = null)` |
| 218 | `public static void` | `EnableLevel(LogSinks? sinkType = null)` |
| 219 | `public static void` | `DisableLevel(LogSinks? sinkType = null)` |
| 224 | `public static void` | `EnableSource(LogSinks? sinkType = null)` |
| 225 | `public static void` | `DisableSource(LogSinks? sinkType = null)` |
| 227 | `private void` | `SetSinkProperty(LogSinks? sinkType, Action<ILogSink, bool> setter, bool value)` |
| 248 | `public void` | `RegisterSink(ILogSink sink)` |
| 269 | `public void` | `UnregisterSink(LogSinks sinkType)` |
| 285 | `public void` | `EnableSink(LogSinks sinkType, bool enabled)` |
| 300 | `public bool` | `HasSink(LogSinks sinkType)` |
| 311 | `public void` | `ClearAllSinks()` |
| 329 | `public void` | `FlushAllSinks()` |
| 353 | `public static void` | `LogRaw(string message, LogSinks sinks = LogSinks.All)` |
| 358 | `public static void` | `LogRaw(string message, ConsoleColor? color, LogSinks sinks = LogSinks.All)` |
| 379 | `public void` | `LogRawInstance(string message, LogSinks sinks = LogSinks.All)` |
| 384 | `public void` | `LogRawInstance(string message, ConsoleColor? color, LogSinks sinks = LogSinks.All)` |
| 408 | `public static void` | `Log(params object[] args)` |
| 416 | `public static void` | `Log(ConsoleColor color, params object[] args)` |
| 424 | `public static void` | `Log(LogLevel level, LogSinks sinks, params object[] args)` |
| 432 | `public static void` | `Log(LogLevel level, string source, LogSinks sinks, params object[] args)` |
| 437 | `public static void` | `LogTrace(params object[] args)` |
| 438 | `public static void` | `LogDebug(params object[] args)` |
| 439 | `public static void` | `LogInfo(params object[] args)` |
| 440 | `public static void` | `LogWarning(params object[] args)` |
| 441 | `public static void` | `LogError(params object[] args)` |
| 442 | `public static void` | `LogFatal(params object[] args)` |
| 444 | `public static void` | `Log(string message, ConsoleColor color)` |
| 446 | `public static void` | `LogTrace(ConsoleColor color, params object[] args)` |
| 447 | `public static void` | `LogTrace(string message, ConsoleColor color)` |
| 449 | `public static void` | `LogDebug(ConsoleColor color, params object[] args)` |
| 450 | `public static void` | `LogDebug(string message, ConsoleColor color)` |
| 452 | `public static void` | `LogInfo(ConsoleColor color, params object[] args)` |
| 453 | `public static void` | `LogInfo(string message, ConsoleColor color)` |
| 455 | `public static void` | `LogWarning(ConsoleColor color, params object[] args)` |
| 456 | `public static void` | `LogWarning(string message, ConsoleColor color)` |
| 458 | `public static void` | `LogError(ConsoleColor color, params object[] args)` |
| 459 | `public static void` | `LogError(string message, ConsoleColor color)` |
| 461 | `public static void` | `LogFatal(ConsoleColor color, params object[] args)` |
| 462 | `public static void` | `LogFatal(string message, ConsoleColor color)` |
| 471 | `public void` | `WriteLog(params object[] args)` |
| 479 | `public void` | `WriteLog(LogLevel level, LogSinks sinks, params object[] args)` |
| 487 | `public void` | `WriteLog(LogLevel level, string source, LogSinks sinks, params object[] args)` |
| 492 | `public void` | `WriteTrace(params object[] args)` |
| 493 | `public void` | `WriteDebug(params object[] args)` |
| 494 | `public void` | `WriteInfo(params object[] args)` |
| 495 | `public void` | `WriteWarning(params object[] args)` |
| 496 | `public void` | `WriteError(params object[] args)` |
| 497 | `public void` | `WriteFatal(params object[] args)` |
| 503 | `public void` | `WriteRaw(string message, LogSinks sinks = LogSinks.All)` |
| 511 | `public void` | `WriteRaw(string message, ConsoleColor? color, LogSinks sinks = LogSinks.All)` |
| 523 | `private void` | `LogInternal(LogLevel level, string? source, LogSinks targetSinks, ConsoleColor? color, params object[] args)` |
| 572 | `private void` | `AddToBuffer(LogEntry entry)` |
| 582 | `private void` | `SendToSinks(LogEntry entry)` |
| 613 | `private void` | `SendToConsoleSink(LogEntry entry)` |
| 640 | `public List<LogEntry>` | `GetBufferedLogs()` |
| 648 | `public List<LogEntry>` | `GetAndClearBuffer()` |
| 661 | `public void` | `ClearBuffer()` |
| 674 | `public bool` | `HasAnyLogMessage()` |
| 682 | `public bool` | `HasLogMessage(string message, bool ignoreCase = true)` |
| 694 | `public bool` | `HasLogLevel(LogLevel level)` |
| 702 | `public bool` | `HasLogSource(string source, bool ignoreCase = true)` |
| 714 | `public List<LogEntry>` | `GetLogsByLevel(LogLevel level)` |
| 722 | `public List<LogEntry>` | `GetLogsByMessage(string message, bool ignoreCase = true)` |
| 735 | `public void` | `Dispose()` |

**Özellikler**

- 98 · `public bool IsEnabled`
- 103 · `public int MaxBufferSize`
- 108 · `public string DefaultSource`
- 115 · `public static LogManager Instance`
- 669 · `public int BufferCount`

**Alanlar**

- 38 · `private static LogManager? _instance`
- 39 · `private static readonly object _instanceLock`
- 41 · `private readonly ConcurrentQueue<LogEntry> _buffer`
- 42 · `private readonly List<ILogSink> _sinks`
- 43 · `private readonly object _sinksLock`
- 44 · `private bool _isDisposed`
- 45 · `private static readonly System.Threading.AsyncLocal<ConsoleCaptureScope?> _consoleCapture`
- 153 · `private ConsoleLogger? _consoleLogger`

<a id="cs16-47"></a>
### LogManager.ConsoleCaptureScope

`AlgoTrade.Core.Logging` · `public sealed class ConsoleCaptureScope : IDisposable` · [L47](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogManager.cs#L47)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 56 | `internal` | `ConsoleCaptureScope(LogManager owner, ConsoleCaptureScope? previous)` |
| 62 | `internal bool` | `TryCapture(LogEntry entry)` |
| 72 | `public void` | `Replay()` |
| 85 | `public void` | `Dispose()` |

**Alanlar**

- 49 · `private readonly LogManager _owner`
- 50 · `private readonly ConsoleCaptureScope? _previous`
- 51 · `private readonly Queue<LogEntry> _entries`
- 52 · `private readonly object _gate`
- 53 · `private bool _isCapturing`
- 54 · `private bool _disposed`

<a id="cs17"></a>
## LogSinks.cs

[src/AlgoTrade.Core/Logging/LogSinks.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogSinks.cs) · 108 kaynak satırı

<a id="cs17-22"></a>
### LogSinks

`AlgoTrade.Core.Logging` · `public enum LogSinks` · [L22](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/LogSinks.cs#L22)

`None` · `Console` · `File` · `Network` · `RichTextBox` · `TextBox` · `ListBox` · `Debug` · `Gui` · `Storage` · `Remote` · `Local` · `AllButNetwork` · `All`

<a id="cs18"></a>
## ConsoleSink.cs

[src/AlgoTrade.Core/Logging/Sinks/ConsoleSink.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/ConsoleSink.cs) · 89 kaynak satırı

<a id="cs18-8"></a>
### ConsoleSink

`AlgoTrade.Core.Logging.Sinks` · `public class ConsoleSink : ILogSink` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/ConsoleSink.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 21 | `public void` | `Write(LogEntry entry)` |
| 52 | `private static ConsoleColor` | `GetColor(LogLevel level)` |
| 66 | `public void` | `Clear()` |
| 78 | `public void` | `Flush()` |
| 83 | `public void` | `Dispose()` |

**Özellikler**

- 13 · `public string Name`
- 14 · `public LogSinks SinkType`
- 15 · `public bool IsEnabled`
- 17 · `public bool ShowTimestamp`
- 18 · `public bool ShowLevel`
- 19 · `public bool ShowSource`

**Alanlar**

- 10 · `private readonly object _lock`
- 11 · `private bool _isDisposed`

<a id="cs19"></a>
## DebugSink.cs

[src/AlgoTrade.Core/Logging/Sinks/DebugSink.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/DebugSink.cs) · 52 kaynak satırı

<a id="cs19-8"></a>
### DebugSink

`AlgoTrade.Core.Logging.Sinks` · `public class DebugSink : ILogSink` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/DebugSink.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 20 | `public void` | `Write(LogEntry entry)` |
| 36 | `public void` | `Clear()` |
| 41 | `public void` | `Flush()` |
| 46 | `public void` | `Dispose()` |

**Özellikler**

- 12 · `public string Name`
- 13 · `public LogSinks SinkType`
- 14 · `public bool IsEnabled`
- 16 · `public bool ShowTimestamp`
- 17 · `public bool ShowLevel`
- 18 · `public bool ShowSource`

**Alanlar**

- 10 · `private bool _isDisposed`

<a id="cs20"></a>
## FileSink.cs

[src/AlgoTrade.Core/Logging/Sinks/FileSink.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/FileSink.cs) · 128 kaynak satırı

<a id="cs20-13"></a>
### FileSink

`AlgoTrade.Core.Logging.Sinks` · `public class FileSink : ILogSink` · [L13](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/FileSink.cs#L13)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 34 | `public` | `FileSink(string filePath, bool appendMode = false)` |
| 52 | `public` | `FileSink(string fileDirectory, string fileName, bool appendMode = false)` |
| 57 | `public void` | `Write(LogEntry entry)` |
| 70 | `public void` | `Flush()` |
| 101 | `public void` | `Clear()` |
| 117 | `public void` | `Dispose()` |

**Özellikler**

- 21 · `public string Name`
- 22 · `public LogSinks SinkType`
- 23 · `public bool IsEnabled`
- 25 · `public bool ShowTimestamp`
- 26 · `public bool ShowLevel`
- 27 · `public bool ShowSource`
- 32 · `public int FlushIntervalMs`

**Alanlar**

- 15 · `private readonly string _filePath`
- 16 · `private readonly ConcurrentQueue<LogEntry> _writeQueue`
- 17 · `private readonly System.Threading.Timer _flushTimer`
- 18 · `private readonly object _fileLock`
- 19 · `private bool _isDisposed`

<a id="cs21"></a>
## NetworkSink.cs

[src/AlgoTrade.Core/Logging/Sinks/NetworkSink.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/NetworkSink.cs) · 87 kaynak satırı

<a id="cs21-13"></a>
### NetworkSink

`AlgoTrade.Core.Logging.Sinks` · `public class NetworkSink : ILogSink` · [L13](../../../../AlgoTrade/src/AlgoTrade.Core/Logging/Sinks/NetworkSink.cs#L13)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 33 | `public` | `NetworkSink(string remoteHost, int remotePort)` |
| 39 | `public void` | `Write(LogEntry entry)` |
| 48 | `private void` | `SendPendingLogs()` |
| 65 | `public void` | `Flush()` |
| 70 | `public void` | `Clear()` |
| 75 | `public void` | `Dispose()` |

**Özellikler**

- 20 · `public string Name`
- 21 · `public LogSinks SinkType`
- 22 · `public bool IsEnabled`
- 24 · `public bool ShowTimestamp`
- 25 · `public bool ShowLevel`
- 26 · `public bool ShowSource`
- 31 · `public string LogFormat`

**Alanlar**

- 15 · `private readonly UdpClient _udpClient`
- 16 · `private readonly IPEndPoint _remoteEndPoint`
- 17 · `private readonly ConcurrentQueue<LogEntry> _sendQueue`
- 18 · `private bool _isDisposed`

<a id="cs32"></a>
## FilterScriptGlobals.cs

[src/AlgoTrade.Core/Scripting/FilterScriptGlobals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/FilterScriptGlobals.cs) · 27 kaynak satırı

<a id="cs32-13"></a>
### FilterScriptGlobals

`AlgoTrade.Core.Scripting` · `public class FilterScriptGlobals` · [L13](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/FilterScriptGlobals.cs#L13)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 20 | `public` | `FilterScriptGlobals(List<StockData> data, int[] rawSignals)` |

**Özellikler**

- 15 · `public List<StockData> Data`
- 18 · `public int[] RawSignals`

<a id="cs33"></a>
## ReadDataScriptGlobals.cs

[src/AlgoTrade.Core/Scripting/ReadDataScriptGlobals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ReadDataScriptGlobals.cs) · 20 kaynak satırı

<a id="cs33-8"></a>
### ReadDataScriptGlobals

`AlgoTrade.Core.Scripting` · `public class ReadDataScriptGlobals` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ReadDataScriptGlobals.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 13 | `public` | `ReadDataScriptGlobals(string filePath, int lastN)` |

**Özellikler**

- 10 · `public string FilePath`
- 11 · `public int LastN`

<a id="cs34"></a>
## ReplaySimulationGlobals.cs

[src/AlgoTrade.Core/Scripting/ReplaySimulationGlobals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ReplaySimulationGlobals.cs) · 51 kaynak satırı

<a id="cs34-8"></a>
### ReplayTimingWindow

`AlgoTrade.Core.Scripting` · `public sealed record ReplayTimingWindow(int Mode, DateTime Start, DateTime EndExclusive)` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ReplaySimulationGlobals.cs#L8)

<a id="cs34-16"></a>
### ReplaySimulationGlobals

`AlgoTrade.Core.Scripting` · `public class ReplaySimulationGlobals` · [L16](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ReplaySimulationGlobals.cs#L16)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 28 | `public` | `ReplaySimulationGlobals(List<StockData> data, int[] signalCodes, string symbolName, string symbolPeriod)` |
| 33 | `public` | `ReplaySimulationGlobals(List<StockData> data, int[] signalCodes, string symbolName, string symbolPeriod, Func<SingleTrader, int, TradeSignals>? exitRule)` |
| 39 | `public` | `ReplaySimulationGlobals(List<StockData> data, int[] signalCodes, string symbolName, string symbolPeriod, Func<SingleTrader, int, TradeSignals>? exitRule, ReplayTimingWindow? timingWindow)` |

**Özellikler**

- 18 · `public List<StockData> Data`
- 21 · `public int[] SignalCodes`
- 23 · `public string SymbolName`
- 24 · `public string SymbolPeriod`
- 25 · `public Func<SingleTrader, int, TradeSignals>? ExitRule`
- 26 · `public ReplayTimingWindow? TimingWindow`

<a id="cs35"></a>
## ScriptExecutor.cs

[src/AlgoTrade.Core/Scripting/ScriptExecutor.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ScriptExecutor.cs) · 255 kaynak satırı

<a id="cs35-17"></a>
### ScriptExecutor

`AlgoTrade.Core.Scripting` · `public class ScriptExecutor` · [L17](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ScriptExecutor.cs#L17)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 23 | `public` | `ScriptExecutor()` |
| 63 | `private string` | `PreProcessLoadDirectives(string code, string? sourceDirectory)` |
| 128 | `public ScriptExecutionResult` | `CompileScript(string code, string? sourceDirectory = null, Type? globalsType = null)` |
| 172 | `public async Task<ScriptExecutionResult>` | `RunCompiledAsync( object globals, CancellationToken cancellationToken = default)` |
| 219 | `public async Task<ScriptExecutionResult>` | `ExecuteAsync( string code, object globals, CancellationToken cancellationToken = default, string? sourceDirectory = null, Type? globalsType = null)` |
| 236 | `public void` | `Cancel()` |

**Alanlar**

- 19 · `private readonly ScriptOptions _scriptOptions`
- 20 · `private CancellationTokenSource? _cancellationTokenSource`
- 21 · `private Script<object>? _compiledScript`

<a id="cs35-245"></a>
### ScriptExecutionResult

`AlgoTrade.Core.Scripting` · `public class ScriptExecutionResult` · [L245](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ScriptExecutor.cs#L245)

**Özellikler**

- 247 · `public bool Success`
- 248 · `public object? ReturnValue`
- 249 · `public string? Error`
- 250 · `public string? StackTrace`
- 251 · `public List<string>? CompilationErrors`
- 252 · `public TimeSpan ExecutionTime`

<a id="cs36"></a>
## ScriptGlobals.cs

[src/AlgoTrade.Core/Scripting/ScriptGlobals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ScriptGlobals.cs) · 399 kaynak satırı

<a id="cs36-20"></a>
### ScriptGlobals

`AlgoTrade.Core.Scripting` · `public class ScriptGlobals` · [L20](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/ScriptGlobals.cs#L20)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 46 | `public void` | `SetCancellationTokenSource(CancellationTokenSource cts)` |
| 51 | `public` | `ScriptGlobals( AlgoTrader trader, List<StockData> data, Action<string> outputCallback, Action<string, object>? resultCallback = null)` |
| 68 | `public void` | `Log(string message)` |
| 78 | `public void` | `Log(string format, params object[] args)` |
| 86 | `public void` | `ClearOutput()` |
| 99 | `public void` | `SendResult(string key, object value)` |
| 108 | `public void` | `SendMessage(string message)` |
| 121 | `public void` | `OnProgress(Action<int, int> callback, int intervalBars = 1000)` |
| 148 | `public void` | `OnSignal(Action<string, int> callback)` |
| 173 | `public void` | `Cleanup()` |
| 218 | `public void` | `RunAll(int progressInterval = 0)` |
| 248 | `public void` | `Setup(string strategyName, Dictionary<string, object>? parameters = null)` |
| 299 | `public Task<string?>` | `PlotSingleTraderAsync(SingleTrader trader, int plotBackend, int pythonPlotterEnabled, string label = "SingleTrader")` |
| 309 | `public Task<string?>` | `PlotMultipleTraderAsync(MultipleTrader multipleTrader, int plotBackend, int pythonPlotterEnabled)` |
| 319 | `public void` | `CreateBundleReports(string? bundlePath, string traderType, bool enabled)` |
| 334 | `private async Task<string?>` | `PlotCoreAsync( Func<Task> pythonPlot, Func<string, (string bundlePath, string viewPath)> convert, int plotBackend, int pythonPlotterEnabled, string label)` |

**Özellikler**

- 25 · `public AlgoTrader algoTrader`
- 30 · `public List<StockData> stockData`
- 44 · `public bool IsCancellationRequested`
- 199 · `public SingleTrader? Trader`
- 204 · `public IndicatorManager? Indicators`
- 209 · `public int TotalBars`
- 285 · `public ImGuiBundlePlotter? DearImGuiBundlePlotter`
- 290 · `public PyGuiPlotter? DearPyGuiPlotter`

**Alanlar**

- 32 · `private readonly Action<string> _outputCallback`
- 33 · `private readonly Action<string, object>? _resultCallback`
- 36 · `private Action<SingleTrader, int, int, double>? _progressHandler`
- 37 · `private Action<SingleTrader, string, int>? _signalHandler`
- 43 · `private CancellationTokenSource? _cts`

<a id="cs37"></a>
## SignalScriptGlobals.cs

[src/AlgoTrade.Core/Scripting/SignalScriptGlobals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/SignalScriptGlobals.cs) · 40 kaynak satırı

<a id="cs37-15"></a>
### SignalScriptGlobals

`AlgoTrade.Core.Scripting` · `public class SignalScriptGlobals : IDisposable` · [L15](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/SignalScriptGlobals.cs#L15)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 28 | `public` | `SignalScriptGlobals(List<StockData> data)` |
| 33 | `public void` | `Dispose()` |

**Özellikler**

- 17 · `public List<StockData> Data`
- 24 · `public IndicatorManager Indicators`

**Alanlar**

- 26 · `private IndicatorManager? _indicators`

<a id="cs38"></a>
## WriteToDiskScriptGlobals.cs

[src/AlgoTrade.Core/Scripting/WriteToDiskScriptGlobals.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/WriteToDiskScriptGlobals.cs) · 29 kaynak satırı

<a id="cs38-12"></a>
### WriteToDiskScriptGlobals

`AlgoTrade.Core.Scripting` · `public class WriteToDiskScriptGlobals` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Scripting/WriteToDiskScriptGlobals.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 17 | `public` | `WriteToDiskScriptGlobals(AlgoTrader trader)` |
| 22 | `public` | `WriteToDiskScriptGlobals(AlgoTrader trader, IReadOnlyDictionary<string, double[]>? strategyIndicators)` |

**Özellikler**

- 14 · `public AlgoTrader Trader`
- 15 · `public IReadOnlyDictionary<string, double[]>? StrategyIndicators`

<a id="cs39"></a>
## StockData.cs

[src/AlgoTrade.Core/StockData/StockData.cs](../../../../AlgoTrade/src/AlgoTrade.Core/StockData/StockData.cs) · 95 kaynak satırı

<a id="cs39-6"></a>
### StockData

`AlgoTrade.Core` · `public struct StockData` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/StockData/StockData.cs#L6)

**Özellikler**

- 11 · `public int Id`
- 12 · `public DateTime DateTime`
- 13 · `public DateTime Date`
- 14 · `public TimeSpan Time`
- 15 · `public double Open`
- 16 · `public double High`
- 17 · `public double Low`
- 18 · `public double Close`
- 19 · `public long Volume`
- 20 · `public long Size`
- 29 · `public readonly long EpochTime`
- 34 · `public readonly double Diff`
- 39 · `public readonly double ChangePct`
- 44 · `public readonly bool IsBullish`
- 49 · `public readonly bool IsBearish`
- 55 · `public readonly bool IsNeutral`
- 60 · `public readonly double Range`
- 65 · `public readonly double BodySize`
- 70 · `public readonly double UpperShadow`
- 75 · `public readonly double LowerShadow`
- 80 · `public readonly double MidPrice`
- 86 · `public readonly double TypicalPrice`
- 92 · `public readonly double WeightedClose`

<a id="cs40"></a>
## StockDataReader.cs

[src/AlgoTrade.Core/StockDataReader/StockDataReader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs) · 344 kaynak satırı

<a id="cs40-9"></a>
### StockDataReader

`AlgoTrade.Core.StockDataReader` · `public class StockDataReader : MarketDataProvider, IDisposable` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 41 | `public int` | `GetMetaDataCount()` |
| 42 | `public ConcurrentDictionary<string, string>` | `GetMetaData()` |
| 43 | `public List<string>` | `GetMetaDataLines()` |
| 44 | `public int` | `GetMetaDataLinesCount()` |
| 50 | `public void` | `StartTimer()` |
| 51 | `public void` | `ReStartTimer()` |
| 52 | `public void` | `StopTimer()` |
| 53 | `public long` | `GetElapsedTimeMsec()` |
| 54 | `public TimeSpan` | `GetElapsedTime()` |
| 56 | `public void` | `Clear()` |
| 66 | `public ConcurrentDictionary<string, string>` | `ReadMetaData(string filePath)` |
| 119 | `public List<StockData>` | `ReadDataFast(string filePath, FilterMode mode = FilterMode.All, int n1 = 0, int n2 = 0, DateTime? dt1 = null, DateTime? dt2 = null)` |
| 161 | `private static List<StockData>` | `ApplyFilter(List<StockData> data, FilterMode mode, int n1, int n2, DateTime? dt1, DateTime? dt2)` |
| 180 | `public string` | `Head(int n = 5)` |
| 185 | `public string` | `Tail(int n = 5)` |
| 190 | `public string` | `ToTable()` |
| 195 | `public string` | `ToTable(int start, int end)` |
| 203 | `public void` | `WriteToCsvFile(string filePath, List<StockData> data)` |
| 222 | `public void` | `WriteToTxtFile(string filePath, List<StockData> data)` |
| 240 | `private string` | `BuildCsvHeader(List<StockData> data)` |
| 256 | `private string` | `BuildTxtHeader(List<StockData> data)` |
| 272 | `private static string` | `FormatTable(List<StockData> data)` |
| 292 | `private static string` | `FormatSigned(double value)` |
| 297 | `public void` | `Dispose()` |
| 308 | `private static StockData` | `CreateStockData(string[] parts, CultureInfo culture)` |

**Olaylar**

- 46 · `public Action<StockDataReader, ConcurrentDictionary<string, string>>? OnReadMetaData`
- 47 · `public Action<StockDataReader, List<StockData>, long>? OnReadData`
- 48 · `public Action<StockDataReader, int, bool>? OnProgress`

**Özellikler**

- 28 · `public bool IsMetaDataRead`

**Alanlar**

- 22 · `private readonly ConcurrentDictionary<string, string> _metaData`
- 23 · `private readonly List<string> _metaDataLines`
- 24 · `private readonly Stopwatch _stopwatch`
- 26 · `private bool _isDisposed`

<a id="cs40-11"></a>
### StockDataReader.FilterMode

`AlgoTrade.Core.StockDataReader` · `public enum FilterMode` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/StockDataReader/StockDataReader.cs#L11)

`All` · `LastN` · `FirstN` · `IndexRange` · `AfterDateTime` · `BeforeDateTime` · `DateTimeRange`

<a id="cs41"></a>
## TimeManager.cs

[src/AlgoTrade.Core/Timer/TimeManager.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Timer/TimeManager.cs) · 289 kaynak satırı

<a id="cs41-21"></a>
### TimeManager

`AlgoTrade.Core.Timer` · `public sealed class TimeManager` · [L21](../../../../AlgoTrade/src/AlgoTrade.Core/Timer/TimeManager.cs#L21)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 36 | `public static TimeManager` | `GetInstance()` |
| 46 | `public static TimeManager` | `GetNewInstance()` |
| 51 | `private` | `TimeManager()` |
| 61 | `public void` | `StartTimer(string timerId)` |
| 78 | `public void` | `StopTimer(string timerId)` |
| 96 | `public void` | `ResetTimer(string timerId)` |
| 113 | `public void` | `RestartTimer(string timerId)` |
| 125 | `public void` | `StartAll()` |
| 142 | `public void` | `StopAll()` |
| 159 | `public void` | `ResetAll()` |
| 176 | `public long` | `GetElapsedTime(string timerId)` |
| 194 | `public bool` | `IsRunning(string timerId)` |
| 212 | `public bool` | `TimerExists(string timerId)` |
| 225 | `public bool` | `RemoveTimer(string timerId)` |
| 237 | `public IEnumerable<string>` | `GetAllTimerIds()` |
| 246 | `public Dictionary<string, TimerInfo>` | `GetAllTimers()` |
| 266 | `public void` | `Clear()` |

**Özellikler**

- 30 · `public static TimeManager Instance`

**Alanlar**

- 23 · `private static readonly Lazy<TimeManager> _instance`
- 24 · `private readonly ConcurrentDictionary<string, Stopwatch> _timers`
- 25 · `private readonly object _lockObject`

<a id="cs41-282"></a>
### TimerInfo

`AlgoTrade.Core.Timer` · `public class TimerInfo` · [L282](../../../../AlgoTrade/src/AlgoTrade.Core/Timer/TimeManager.cs#L282)

**Özellikler**

- 284 · `public string TimerId`
- 285 · `public bool IsRunning`
- 286 · `public long ElapsedMilliseconds`

<a id="cs178"></a>
## FileUtils.cs

[src/AlgoTrade.Core/Utils/FileUtils/FileUtils.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Utils/FileUtils/FileUtils.cs) · 290 kaynak satırı

<a id="cs178-12"></a>
### FileOpResult

`AlgoTrade.Core.Utils` · `public class FileOpResult` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Utils/FileUtils/FileUtils.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 19 | `private` | `FileOpResult(bool success, string filePath, string errorMessage, Exception exception)` |
| 27 | `public static FileOpResult` | `Ok(string filePath)` |
| 30 | `public static FileOpResult` | `Fail(string filePath, string message, Exception ex = null)` |
| 33 | `public override string` | `ToString()` |

**Özellikler**

- 14 · `public bool Success`
- 15 · `public string FilePath`
- 16 · `public string ErrorMessage`
- 17 · `public Exception Exception`

<a id="cs178-46"></a>
### FileUtils

`AlgoTrade.Core.Utils` · `public static class FileUtils` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Utils/FileUtils/FileUtils.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 55 | `public static FileOpResult` | `WriteTxt(string filePath, string content)` |
| 59 | `public static FileOpResult` | `AppendTxt(string filePath, string content)` |
| 63 | `public static FileOpResult` | `AppendLineTxt(string filePath, string line)` |
| 67 | `public static FileOpResult` | `AppendLinesTxt(string filePath, IEnumerable<string> lines)` |
| 75 | `public static FileOpResult` | `WriteTextShared(string filePath, string content, bool append = false)` |
| 79 | `public static FileOpResult` | `AppendLineShared(string filePath, string line)` |
| 83 | `public static FileOpResult` | `AppendLinesShared(string filePath, IEnumerable<string> lines)` |
| 87 | `public static string` | `ReadTextShared(string filePath)` |
| 91 | `public static string[]` | `ReadLinesShared(string filePath)` |
| 99 | `public static FileOpResult` | `WriteCsv(string filePath, string content)` |
| 103 | `public static FileOpResult` | `AppendCsv(string filePath, string row)` |
| 107 | `public static FileOpResult` | `WriteCsvWithHeader(string filePath, string header, IEnumerable<string> rows)` |
| 126 | `public static StreamWriter` | `CreateWriter(string filePath, bool append = false)` |
| 152 | `public static string` | `ReadText(string filePath)` |
| 174 | `public static string[]` | `ReadLines(string filePath)` |
| 189 | `public static FileOpResult` | `DeleteFile(string filePath)` |
| 217 | `public static (int deleted, int skipped)` | `DeleteAllFiles(string directoryPath, bool includeSubdirectories = false)` |
| 239 | `public static bool` | `FileExists(string filePath)` |
| 240 | `public static bool` | `DirectoryExists(string dirPath)` |
| 242 | `public static void` | `EnsureDirectory(string filePath)` |
| 253 | `private static FileOpResult` | `WriteInternal(string filePath, string content, bool append)` |
| 284 | `private static void` | `Report(FileOpResult result)` |

**Alanlar**

- 48 · `private static readonly Encoding DefaultEncoding`
