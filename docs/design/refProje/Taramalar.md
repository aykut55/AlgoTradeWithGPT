# Tarayıcılar ve seçenek sınıfları — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs160"></a>
## MultiQuerySymbolScanner.cs

[src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolScanner.cs) · 229 kaynak satırı

<a id="cs160-15"></a>
### MultiQuerySymbolScanner

`AlgoTrade.Core.Trading` · `public class MultiQuerySymbolScanner : IDisposable` · [L15](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolScanner.cs#L15)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 24 | `public` | `MultiQuerySymbolScanner(LogManager? logger)` |
| 34 | `public void` | `Run(MultiQuerySymbolScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 86 | `private List<(string Symbol, string FilePath)>` | `ResolveSymbols(MultiQuerySymbolScannerOptions options)` |
| 107 | `private MultiQuerySymbolScanResult` | `RunSingleSymbol(string symbol, string filePath, MultiQuerySymbolScannerOptions options, QueryRegistry queryRegistry)` |
| 174 | `private static string` | `BuildQueryHeaderSuffix(List<QuerySignalInfo> queries)` |
| 183 | `private static string` | `BuildQueryRowSuffix(List<QuerySignalInfo> queries)` |
| 191 | `public void` | `Dispose()` |

**Özellikler**

- 19 · `public List<MultiQuerySymbolScanResult> Results`
- 22 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 17 · `private readonly LogManager? _logger`

<a id="cs160-199"></a>
### MultiQuerySymbolScannerOptions

`AlgoTrade.Core.Trading` · `public class MultiQuerySymbolScannerOptions` · [L199](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolScanner.cs#L199)

**Özellikler**

- 201 · `public string DataFolder`
- 202 · `public bool AutoDiscover`
- 205 · `public List<string> SymbolList`
- 208 · `public List<QueryEntry> Queries`
- 210 · `public FilterMode ReadFilterMode`
- 211 · `public int N1`
- 212 · `public int N2`
- 213 · `public DateTime? Dt1`
- 214 · `public DateTime? Dt2`

<a id="cs160-218"></a>
### MultiQuerySymbolScanResult

`AlgoTrade.Core.Trading` · `public class MultiQuerySymbolScanResult` · [L218](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolScanner.cs#L218)

**Özellikler**

- 220 · `public string Symbol`
- 221 · `public string FilePath`
- 222 · `public bool Success`
- 223 · `public string? ErrorMessage`
- 224 · `public int BarCount`
- 227 · `public List<QuerySignalInfo> QuerySignals`

<a id="cs161"></a>
## MultiQuerySymbolTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolTimeframeScanner.cs) · 253 kaynak satırı

<a id="cs161-17"></a>
### MultiQuerySymbolTimeframeScanner

`AlgoTrade.Core.Trading` · `public class MultiQuerySymbolTimeframeScanner : IDisposable` · [L17](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolTimeframeScanner.cs#L17)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 26 | `public` | `MultiQuerySymbolTimeframeScanner(LogManager? logger)` |
| 37 | `public void` | `Run(MultiQuerySymbolTimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 101 | `private List<string>` | `ResolveSymbols(MultiQuerySymbolTimeframeScannerOptions options)` |
| 122 | `private MultiQuerySymbolTimeframeScanResult` | `RunSingleSymbolTimeframe(string symbol, string tf, string filePath, MultiQuerySymbolTimeframeScannerOptions options, QueryRegistry queryRegistry)` |
| 189 | `private static string` | `BuildQueryHeaderSuffix(List<QuerySignalInfo> queries)` |
| 198 | `private static string` | `BuildQueryRowSuffix(List<QuerySignalInfo> queries)` |
| 206 | `public void` | `Dispose()` |

**Özellikler**

- 21 · `public List<MultiQuerySymbolTimeframeScanResult> Results`
- 24 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 19 · `private readonly LogManager? _logger`

<a id="cs161-214"></a>
### MultiQuerySymbolTimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class MultiQuerySymbolTimeframeScannerOptions` · [L214](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolTimeframeScanner.cs#L214)

**Özellikler**

- 217 · `public string BaseFolder`
- 219 · `public bool AutoDiscover`
- 222 · `public string ReferenceTimeframe`
- 225 · `public List<string> SymbolList`
- 228 · `public List<string> Timeframes`
- 231 · `public List<QueryEntry> Queries`
- 233 · `public FilterMode ReadFilterMode`
- 234 · `public int N1`
- 235 · `public int N2`
- 236 · `public DateTime? Dt1`
- 237 · `public DateTime? Dt2`

<a id="cs161-241"></a>
### MultiQuerySymbolTimeframeScanResult

`AlgoTrade.Core.Trading` · `public class MultiQuerySymbolTimeframeScanResult` · [L241](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQuerySymbolTimeframeScanner.cs#L241)

**Özellikler**

- 243 · `public string Symbol`
- 244 · `public string Timeframe`
- 245 · `public string FilePath`
- 246 · `public bool Success`
- 247 · `public string? ErrorMessage`
- 248 · `public int BarCount`
- 251 · `public List<QuerySignalInfo> QuerySignals`

<a id="cs162"></a>
## MultiQueryTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs) · 232 kaynak satırı

<a id="cs162-21"></a>
### MultiQueryTimeframeScanner

`AlgoTrade.Core.Trading` · `public class MultiQueryTimeframeScanner : IDisposable` · [L21](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs#L21)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 30 | `public` | `MultiQueryTimeframeScanner(LogManager? logger)` |
| 40 | `public void` | `Run(MultiQueryTimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 92 | `private MultiQueryTimeframeScanResult` | `RunSingleTimeframe(string tf, string filePath, MultiQueryTimeframeScannerOptions options, QueryRegistry queryRegistry)` |
| 159 | `private static string` | `BuildQueryHeaderSuffix(List<QuerySignalInfo> queries)` |
| 168 | `private static string` | `BuildQueryRowSuffix(List<QuerySignalInfo> queries)` |
| 176 | `public void` | `Dispose()` |

**Özellikler**

- 25 · `public List<MultiQueryTimeframeScanResult> Results`
- 28 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 23 · `private readonly LogManager? _logger`

<a id="cs162-184"></a>
### MultiQueryTimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class MultiQueryTimeframeScannerOptions` · [L184](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs#L184)

**Özellikler**

- 186 · `public string BaseFolder`
- 189 · `public string Symbol`
- 192 · `public List<string> Timeframes`
- 195 · `public List<QueryEntry> Queries`
- 197 · `public FilterMode ReadFilterMode`
- 198 · `public int N1`
- 199 · `public int N2`
- 200 · `public DateTime? Dt1`
- 201 · `public DateTime? Dt2`

<a id="cs162-205"></a>
### QueryEntry

`AlgoTrade.Core.Trading` · `public class QueryEntry` · [L205](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs#L205)

**Özellikler**

- 207 · `public int QueryId`
- 208 · `public string QueryName`
- 209 · `public Dictionary<string, object> QueryParameters`

<a id="cs162-213"></a>
### MultiQueryTimeframeScanResult

`AlgoTrade.Core.Trading` · `public class MultiQueryTimeframeScanResult` · [L213](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs#L213)

**Özellikler**

- 215 · `public string Timeframe`
- 216 · `public string FilePath`
- 217 · `public bool Success`
- 218 · `public string? ErrorMessage`
- 219 · `public int BarCount`
- 222 · `public List<QuerySignalInfo> QuerySignals`

<a id="cs162-226"></a>
### QuerySignalInfo

`AlgoTrade.Core.Trading` · `public class QuerySignalInfo` · [L226](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiQueryTimeframeScanner.cs#L226)

**Özellikler**

- 228 · `public int QueryId`
- 229 · `public string QueryName`
- 230 · `public string SorguOzeti`

<a id="cs163"></a>
## MultiStrategySymbolScanner.cs

[src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolScanner.cs) · 291 kaynak satırı

<a id="cs163-29"></a>
### MultiStrategySymbolScanner

`AlgoTrade.Core.Trading` · `public class MultiStrategySymbolScanner : IDisposable` · [L29](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolScanner.cs#L29)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 39 | `public` | `MultiStrategySymbolScanner(LogManager? logger)` |
| 50 | `public async Task` | `RunAsync(MultiStrategySymbolScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 103 | `private List<(string Symbol, string FilePath)>` | `ResolveSymbols(MultiStrategySymbolScannerOptions options)` |
| 124 | `private async Task<ScanResult>` | `RunSingleSymbolAsync(string symbol, string filePath, MultiStrategySymbolScannerOptions options, CancellationToken ct)` |
| 205 | `public void` | `WriteSortedResults(MultiStrategySymbolScannerOptions options, string sortedCsvPath, string sortedTxtPath)` |
| 232 | `private static string` | `BuildChildHeaderSuffix(List<ChildSignalInfo> children)` |
| 241 | `private static string` | `BuildChildRowSuffix(List<ChildSignalInfo> children)` |
| 250 | `public ScanResult?` | `GetBestResult(MultiStrategySymbolScannerOptions options)` |
| 258 | `public void` | `Dispose()` |

**Özellikler**

- 34 · `public List<ScanResult> Results`
- 37 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 31 · `private readonly LogManager? _logger`
- 32 · `private string? _statsHeader`

<a id="cs163-266"></a>
### MultiStrategySymbolScannerOptions

`AlgoTrade.Core.Trading` · `public class MultiStrategySymbolScannerOptions` · [L266](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolScanner.cs#L266)

**Özellikler**

- 268 · `public string DataFolder`
- 269 · `public bool AutoDiscover`
- 272 · `public List<string> SymbolList`
- 280 · `public Action<AlgoTrader>? ConfigureAlgoTrader`
- 282 · `public FilterMode ReadFilterMode`
- 283 · `public int N1`
- 284 · `public int N2`
- 285 · `public DateTime? Dt1`
- 286 · `public DateTime? Dt2`
- 288 · `public string SortField`
- 289 · `public bool SortDescending`

<a id="cs164"></a>
## MultiStrategySymbolTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolTimeframeScanner.cs) · 310 kaynak satırı

<a id="cs164-28"></a>
### MultiStrategySymbolTimeframeScanner

`AlgoTrade.Core.Trading` · `public class MultiStrategySymbolTimeframeScanner : IDisposable` · [L28](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolTimeframeScanner.cs#L28)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `MultiStrategySymbolTimeframeScanner(LogManager? logger)` |
| 49 | `public async Task` | `RunAsync(MultiStrategySymbolTimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 113 | `private List<string>` | `ResolveSymbols(MultiStrategySymbolTimeframeScannerOptions options)` |
| 134 | `private async Task<SymbolTimeframeScanResult>` | `RunSingleSymbolTimeframeAsync(string symbol, string tf, string filePath, MultiStrategySymbolTimeframeScannerOptions options, CancellationToken ct)` |
| 216 | `public void` | `WriteSortedResults(MultiStrategySymbolTimeframeScannerOptions options, string sortedCsvPath, string sortedTxtPath)` |
| 243 | `private static string` | `BuildChildHeaderSuffix(List<ChildSignalInfo> children)` |
| 252 | `private static string` | `BuildChildRowSuffix(List<ChildSignalInfo> children)` |
| 261 | `public SymbolTimeframeScanResult?` | `GetBestResult(MultiStrategySymbolTimeframeScannerOptions options)` |
| 269 | `public void` | `Dispose()` |

**Özellikler**

- 33 · `public List<SymbolTimeframeScanResult> Results`
- 36 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 30 · `private readonly LogManager? _logger`
- 31 · `private string? _statsHeader`

<a id="cs164-277"></a>
### MultiStrategySymbolTimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class MultiStrategySymbolTimeframeScannerOptions` · [L277](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategySymbolTimeframeScanner.cs#L277)

**Özellikler**

- 280 · `public string BaseFolder`
- 282 · `public bool AutoDiscover`
- 285 · `public string ReferenceTimeframe`
- 288 · `public List<string> SymbolList`
- 291 · `public List<string> Timeframes`
- 299 · `public Action<AlgoTrader>? ConfigureAlgoTrader`
- 301 · `public FilterMode ReadFilterMode`
- 302 · `public int N1`
- 303 · `public int N2`
- 304 · `public DateTime? Dt1`
- 305 · `public DateTime? Dt2`
- 307 · `public string SortField`
- 308 · `public bool SortDescending`

<a id="cs165"></a>
## MultiStrategyTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/MultiStrategyTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategyTimeframeScanner.cs) · 274 kaynak satırı

<a id="cs165-31"></a>
### MultiStrategyTimeframeScanner

`AlgoTrade.Core.Trading` · `public class MultiStrategyTimeframeScanner : IDisposable` · [L31](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategyTimeframeScanner.cs#L31)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 41 | `public` | `MultiStrategyTimeframeScanner(LogManager? logger)` |
| 52 | `public async Task` | `RunAsync(MultiStrategyTimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 105 | `private async Task<TimeframeScanResult>` | `RunSingleTimeframeAsync(string tf, string filePath, MultiStrategyTimeframeScannerOptions options, CancellationToken ct)` |
| 186 | `public void` | `WriteSortedResults(MultiStrategyTimeframeScannerOptions options, string sortedCsvPath, string sortedTxtPath)` |
| 213 | `private static string` | `BuildChildHeaderSuffix(List<ChildSignalInfo> children)` |
| 222 | `private static string` | `BuildChildRowSuffix(List<ChildSignalInfo> children)` |
| 231 | `public TimeframeScanResult?` | `GetBestResult(MultiStrategyTimeframeScannerOptions options)` |
| 239 | `public void` | `Dispose()` |

**Özellikler**

- 36 · `public List<TimeframeScanResult> Results`
- 39 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 33 · `private readonly LogManager? _logger`
- 34 · `private string? _statsHeader`

<a id="cs165-247"></a>
### MultiStrategyTimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class MultiStrategyTimeframeScannerOptions` · [L247](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/MultiStrategyTimeframeScanner.cs#L247)

**Özellikler**

- 249 · `public string BaseFolder`
- 252 · `public string Symbol`
- 255 · `public List<string> Timeframes`
- 263 · `public Action<AlgoTrader>? ConfigureAlgoTrader`
- 265 · `public FilterMode ReadFilterMode`
- 266 · `public int N1`
- 267 · `public int N2`
- 268 · `public DateTime? Dt1`
- 269 · `public DateTime? Dt2`
- 271 · `public string SortField`
- 272 · `public bool SortDescending`

<a id="cs168"></a>
## QuerySymbolScanner.cs

[src/AlgoTrade.Core/Trading/Traders/QuerySymbolScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolScanner.cs) · 208 kaynak satırı

<a id="cs168-17"></a>
### QuerySymbolScanner

`AlgoTrade.Core.Trading` · `public class QuerySymbolScanner : IDisposable` · [L17](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolScanner.cs#L17)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 26 | `public` | `QuerySymbolScanner(LogManager? logger)` |
| 36 | `public void` | `Run(QuerySymbolScanOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 83 | `private List<(string Symbol, string FilePath)>` | `ResolveSymbols(QuerySymbolScanOptions options)` |
| 104 | `private QueryScanResult` | `RunSingleSymbol(string symbol, string filePath, QuerySymbolScanOptions options, QueryRegistry queryRegistry)` |
| 164 | `public void` | `Dispose()` |

**Özellikler**

- 21 · `public List<QueryScanResult> Results`
- 24 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 19 · `private readonly LogManager? _logger`

<a id="cs168-172"></a>
### QuerySymbolScanOptions

`AlgoTrade.Core.Trading` · `public class QuerySymbolScanOptions` · [L172](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolScanner.cs#L172)

**Özellikler**

- 174 · `public string DataFolder`
- 175 · `public bool AutoDiscover`
- 178 · `public List<string> SymbolList`
- 180 · `public string QueryName`
- 181 · `public Dictionary<string, object> QueryParameters`
- 183 · `public FilterMode ReadFilterMode`
- 184 · `public int N1`
- 185 · `public int N2`
- 186 · `public DateTime? Dt1`
- 187 · `public DateTime? Dt2`

<a id="cs168-196"></a>
### QueryScanResult

`AlgoTrade.Core.Trading` · `public class QueryScanResult` · [L196](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolScanner.cs#L196)

**Özellikler**

- 198 · `public string Symbol`
- 199 · `public string FilePath`
- 200 · `public bool Success`
- 201 · `public string? ErrorMessage`
- 202 · `public int BarCount`
- 204 · `public List<string> QueryColumnNames`
- 205 · `public List<object> LastQueryResult`
- 206 · `public string SorguOzeti`

<a id="cs169"></a>
## QuerySymbolTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/QuerySymbolTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolTimeframeScanner.cs) · 224 kaynak satırı

<a id="cs169-16"></a>
### QuerySymbolTimeframeScanner

`AlgoTrade.Core.Trading` · `public class QuerySymbolTimeframeScanner : IDisposable` · [L16](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolTimeframeScanner.cs#L16)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 25 | `public` | `QuerySymbolTimeframeScanner(LogManager? logger)` |
| 36 | `public void` | `Run(QuerySymbolTimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 95 | `private List<string>` | `ResolveSymbols(QuerySymbolTimeframeScannerOptions options)` |
| 116 | `private QuerySymbolTimeframeScanResult` | `RunSingleSymbolTimeframe(string symbol, string tf, string filePath, QuerySymbolTimeframeScannerOptions options, QueryRegistry queryRegistry)` |
| 176 | `public void` | `Dispose()` |

**Özellikler**

- 20 · `public List<QuerySymbolTimeframeScanResult> Results`
- 23 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 18 · `private readonly LogManager? _logger`

<a id="cs169-184"></a>
### QuerySymbolTimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class QuerySymbolTimeframeScannerOptions` · [L184](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolTimeframeScanner.cs#L184)

**Özellikler**

- 187 · `public string BaseFolder`
- 189 · `public bool AutoDiscover`
- 192 · `public string ReferenceTimeframe`
- 195 · `public List<string> SymbolList`
- 198 · `public List<string> Timeframes`
- 200 · `public string QueryName`
- 201 · `public Dictionary<string, object> QueryParameters`
- 203 · `public FilterMode ReadFilterMode`
- 204 · `public int N1`
- 205 · `public int N2`
- 206 · `public DateTime? Dt1`
- 207 · `public DateTime? Dt2`

<a id="cs169-211"></a>
### QuerySymbolTimeframeScanResult

`AlgoTrade.Core.Trading` · `public class QuerySymbolTimeframeScanResult` · [L211](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QuerySymbolTimeframeScanner.cs#L211)

**Özellikler**

- 213 · `public string Symbol`
- 214 · `public string Timeframe`
- 215 · `public string FilePath`
- 216 · `public bool Success`
- 217 · `public string? ErrorMessage`
- 218 · `public int BarCount`
- 220 · `public List<string> QueryColumnNames`
- 221 · `public List<object> LastQueryResult`
- 222 · `public string SorguOzeti`

<a id="cs170"></a>
## QueryTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/QueryTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QueryTimeframeScanner.cs) · 184 kaynak satırı

<a id="cs170-17"></a>
### QueryTimeframeScanner

`AlgoTrade.Core.Trading` · `public class QueryTimeframeScanner : IDisposable` · [L17](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QueryTimeframeScanner.cs#L17)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 26 | `public` | `QueryTimeframeScanner(LogManager? logger)` |
| 36 | `public void` | `Run(QueryTimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 83 | `private QueryTimeframeScanResult` | `RunSingleTimeframe(string tf, string filePath, QueryTimeframeScannerOptions options, QueryRegistry queryRegistry)` |
| 143 | `public void` | `Dispose()` |

**Özellikler**

- 21 · `public List<QueryTimeframeScanResult> Results`
- 24 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 19 · `private readonly LogManager? _logger`

<a id="cs170-151"></a>
### QueryTimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class QueryTimeframeScannerOptions` · [L151](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QueryTimeframeScanner.cs#L151)

**Özellikler**

- 153 · `public string BaseFolder`
- 156 · `public string Symbol`
- 159 · `public List<string> Timeframes`
- 161 · `public string QueryName`
- 162 · `public Dictionary<string, object> QueryParameters`
- 164 · `public FilterMode ReadFilterMode`
- 165 · `public int N1`
- 166 · `public int N2`
- 167 · `public DateTime? Dt1`
- 168 · `public DateTime? Dt2`

<a id="cs170-172"></a>
### QueryTimeframeScanResult

`AlgoTrade.Core.Trading` · `public class QueryTimeframeScanResult` · [L172](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/QueryTimeframeScanner.cs#L172)

**Özellikler**

- 174 · `public string Timeframe`
- 175 · `public string FilePath`
- 176 · `public bool Success`
- 177 · `public string? ErrorMessage`
- 178 · `public int BarCount`
- 180 · `public List<string> QueryColumnNames`
- 181 · `public List<object> LastQueryResult`
- 182 · `public string SorguOzeti`

<a id="cs173"></a>
## SymbolScanner.cs

[src/AlgoTrade.Core/Trading/Traders/SymbolScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolScanner.cs) · 320 kaynak satırı

<a id="cs173-22"></a>
### SymbolScanner

`AlgoTrade.Core.Trading` · `public class SymbolScanner : IDisposable` · [L22](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolScanner.cs#L22)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 32 | `public` | `SymbolScanner(LogManager? logger)` |
| 43 | `public void` | `Run(SymbolScanOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 91 | `private List<(string Symbol, string FilePath)>` | `ResolveSymbols(SymbolScanOptions options)` |
| 112 | `private ScanResult` | `RunSingleSymbol(string symbol, string filePath, SymbolScanOptions options, StrategyRegistry strategyRegistry)` |
| 209 | `public void` | `WriteSortedResults(SymbolScanOptions options, string sortedCsvPath, string sortedTxtPath)` |
| 236 | `public ScanResult?` | `GetBestResult(SymbolScanOptions options)` |
| 244 | `public void` | `Dispose()` |

**Özellikler**

- 27 · `public List<ScanResult> Results`
- 30 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 24 · `private readonly LogManager? _logger`
- 25 · `private string? _statsHeader`

<a id="cs173-252"></a>
### SymbolScanOptions

`AlgoTrade.Core.Trading` · `public class SymbolScanOptions` · [L252](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolScanner.cs#L252)

**Özellikler**

- 254 · `public string DataFolder`
- 255 · `public bool AutoDiscover`
- 258 · `public List<string> SymbolList`
- 260 · `public string StrategyName`
- 261 · `public Dictionary<string, object> StrategyParameters`
- 264 · `public InitialTradeParams TradeParams`
- 269 · `public bool AlEnabled`
- 270 · `public bool SatEnabled`
- 271 · `public bool FlatOlEnabled`
- 272 · `public bool PasGecEnabled`
- 273 · `public bool KarAlEnabled`
- 274 · `public bool ZararKesEnabled`
- 275 · `public bool GunSonuPozKapatEnabled`
- 277 · `public FilterMode ReadFilterMode`
- 278 · `public int N1`
- 279 · `public int N2`
- 280 · `public DateTime? Dt1`
- 281 · `public DateTime? Dt2`
- 283 · `public bool WriteFullStatsPerSymbol`
- 285 · `public string SortField`
- 286 · `public bool SortDescending`

<a id="cs173-290"></a>
### ScanResult

`AlgoTrade.Core.Trading` · `public class ScanResult` · [L290](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolScanner.cs#L290)

**Özellikler**

- 292 · `public string Symbol`
- 293 · `public string FilePath`
- 294 · `public bool Success`
- 295 · `public string? ErrorMessage`
- 296 · `public int BarCount`
- 299 · `public string StatisticsDataRow`
- 302 · `public Dictionary<string, string> OptimizationSummary`
- 304 · `public string SonYon`
- 305 · `public double SonKarZararFiyat`
- 306 · `public double SonKarZararYuzde`
- 307 · `public int SonSinyaldenBeriBarSayisi`
- 308 · `public string TaramaOzeti`
- 316 · `public List<ChildSignalInfo> ChildSignals`
- 318 · `public double SortValue`

<a id="cs174"></a>
## SymbolTimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/SymbolTimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolTimeframeScanner.cs) · 341 kaynak satırı

<a id="cs174-23"></a>
### SymbolTimeframeScanner

`AlgoTrade.Core.Trading` · `public class SymbolTimeframeScanner : IDisposable` · [L23](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolTimeframeScanner.cs#L23)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 33 | `public` | `SymbolTimeframeScanner(LogManager? logger)` |
| 45 | `public void` | `Run(SymbolTimeframeScanOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 105 | `private List<string>` | `ResolveSymbols(SymbolTimeframeScanOptions options)` |
| 126 | `private SymbolTimeframeScanResult` | `RunSingleSymbolTimeframe(string symbol, string tf, string filePath, SymbolTimeframeScanOptions options, StrategyRegistry strategyRegistry)` |
| 222 | `public void` | `WriteSortedResults(SymbolTimeframeScanOptions options, string sortedCsvPath, string sortedTxtPath)` |
| 249 | `public SymbolTimeframeScanResult?` | `GetBestResult(SymbolTimeframeScanOptions options)` |
| 257 | `public void` | `Dispose()` |

**Özellikler**

- 28 · `public List<SymbolTimeframeScanResult> Results`
- 31 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 25 · `private readonly LogManager? _logger`
- 26 · `private string? _statsHeader`

<a id="cs174-265"></a>
### SymbolTimeframeScanOptions

`AlgoTrade.Core.Trading` · `public class SymbolTimeframeScanOptions` · [L265](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolTimeframeScanner.cs#L265)

**Özellikler**

- 268 · `public string BaseFolder`
- 270 · `public bool AutoDiscover`
- 273 · `public string ReferenceTimeframe`
- 276 · `public List<string> SymbolList`
- 279 · `public List<string> Timeframes`
- 281 · `public string StrategyName`
- 282 · `public Dictionary<string, object> StrategyParameters`
- 285 · `public InitialTradeParams TradeParams`
- 289 · `public bool AlEnabled`
- 290 · `public bool SatEnabled`
- 291 · `public bool FlatOlEnabled`
- 292 · `public bool PasGecEnabled`
- 293 · `public bool KarAlEnabled`
- 294 · `public bool ZararKesEnabled`
- 295 · `public bool GunSonuPozKapatEnabled`
- 297 · `public FilterMode ReadFilterMode`
- 298 · `public int N1`
- 299 · `public int N2`
- 300 · `public DateTime? Dt1`
- 301 · `public DateTime? Dt2`
- 303 · `public bool WriteFullStatsPerCell`
- 305 · `public string SortField`
- 306 · `public bool SortDescending`

<a id="cs174-310"></a>
### SymbolTimeframeScanResult

`AlgoTrade.Core.Trading` · `public class SymbolTimeframeScanResult` · [L310](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/SymbolTimeframeScanner.cs#L310)

**Özellikler**

- 312 · `public string Symbol`
- 313 · `public string Timeframe`
- 314 · `public string FilePath`
- 315 · `public bool Success`
- 316 · `public string? ErrorMessage`
- 317 · `public int BarCount`
- 320 · `public string StatisticsDataRow`
- 323 · `public Dictionary<string, string> OptimizationSummary`
- 325 · `public string SonYon`
- 326 · `public double SonKarZararFiyat`
- 327 · `public double SonKarZararYuzde`
- 328 · `public int SonSinyaldenBeriBarSayisi`
- 329 · `public string TaramaOzeti`
- 337 · `public List<ChildSignalInfo> ChildSignals`
- 339 · `public double SortValue`

<a id="cs175"></a>
## TimeframeScanner.cs

[src/AlgoTrade.Core/Trading/Traders/TimeframeScanner.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/TimeframeScanner.cs) · 311 kaynak satırı

<a id="cs175-26"></a>
### TimeframeScanner

`AlgoTrade.Core.Trading` · `public class TimeframeScanner : IDisposable` · [L26](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/TimeframeScanner.cs#L26)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 36 | `public` | `TimeframeScanner(LogManager? logger)` |
| 47 | `public void` | `Run(TimeframeScannerOptions options, string csvPath, string txtPath, CancellationToken ct = default)` |
| 95 | `private TimeframeScanResult` | `RunSingleTimeframe(string tf, string filePath, TimeframeScannerOptions options, StrategyRegistry strategyRegistry)` |
| 191 | `public void` | `WriteSortedResults(TimeframeScannerOptions options, string sortedCsvPath, string sortedTxtPath)` |
| 218 | `public TimeframeScanResult?` | `GetBestResult(TimeframeScannerOptions options)` |
| 226 | `public void` | `Dispose()` |

**Özellikler**

- 31 · `public List<TimeframeScanResult> Results`
- 34 · `public Action<int, int, string>? OnProgress`

**Alanlar**

- 28 · `private readonly LogManager? _logger`
- 29 · `private string? _statsHeader`

<a id="cs175-234"></a>
### TimeframeScannerOptions

`AlgoTrade.Core.Trading` · `public class TimeframeScannerOptions` · [L234](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/TimeframeScanner.cs#L234)

**Özellikler**

- 236 · `public string BaseFolder`
- 239 · `public string Symbol`
- 242 · `public List<string> Timeframes`
- 244 · `public string StrategyName`
- 245 · `public Dictionary<string, object> StrategyParameters`
- 248 · `public InitialTradeParams TradeParams`
- 252 · `public bool AlEnabled`
- 253 · `public bool SatEnabled`
- 254 · `public bool FlatOlEnabled`
- 255 · `public bool PasGecEnabled`
- 256 · `public bool KarAlEnabled`
- 257 · `public bool ZararKesEnabled`
- 258 · `public bool GunSonuPozKapatEnabled`
- 260 · `public FilterMode ReadFilterMode`
- 261 · `public int N1`
- 262 · `public int N2`
- 263 · `public DateTime? Dt1`
- 264 · `public DateTime? Dt2`
- 266 · `public bool WriteFullStatsPerTimeframe`
- 268 · `public string SortField`
- 269 · `public bool SortDescending`

<a id="cs175-273"></a>
### TimeframeScanResult

`AlgoTrade.Core.Trading` · `public class TimeframeScanResult` · [L273](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/TimeframeScanner.cs#L273)

**Özellikler**

- 275 · `public string Timeframe`
- 276 · `public string FilePath`
- 277 · `public bool Success`
- 278 · `public string? ErrorMessage`
- 279 · `public int BarCount`
- 282 · `public string StatisticsDataRow`
- 285 · `public Dictionary<string, string> OptimizationSummary`
- 287 · `public string SonYon`
- 288 · `public double SonKarZararFiyat`
- 289 · `public double SonKarZararYuzde`
- 290 · `public int SonSinyaldenBeriBarSayisi`
- 291 · `public string TaramaOzeti`
- 299 · `public List<ChildSignalInfo> ChildSignals`
- 301 · `public double SortValue`

<a id="cs175-305"></a>
### ChildSignalInfo

`AlgoTrade.Core.Trading` · `public class ChildSignalInfo` · [L305](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Traders/TimeframeScanner.cs#L305)

**Özellikler**

- 307 · `public int ChildId`
- 308 · `public string SonYon`
- 309 · `public string TaramaOzeti`
