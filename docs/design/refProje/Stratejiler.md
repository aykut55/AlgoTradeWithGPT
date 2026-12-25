# Strateji ve sorgu sınıfları — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs115"></a>
## QueryConfigLoader.cs

[src/AlgoTrade.Core/Trading/Queries/QueryConfigLoader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/QueryConfigLoader.cs) · 187 kaynak satırı

<a id="cs115-11"></a>
### QueryParameterInfo

`AlgoTrade.Core.Trading.Queries` · `public class QueryParameterInfo` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/QueryConfigLoader.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 17 | `public` | `QueryParameterInfo()` |
| 21 | `public` | `QueryParameterInfo(string name, string type, object defaultValue)` |
| 32 | `public static object` | `ParseValue(string type, string value)` |

**Özellikler**

- 13 · `public string Name`
- 14 · `public string Type`
- 15 · `public object DefaultValue`

<a id="cs115-48"></a>
### QueryConfiguration

`AlgoTrade.Core.Trading.Queries` · `public class QueryConfiguration` · [L48](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/QueryConfigLoader.cs#L48)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 59 | `public Dictionary<string, object>` | `GetParameterValues()` |
| 72 | `public string` | `GetParametersDisplayString()` |

**Özellikler**

- 50 · `public string QueryName`
- 51 · `public string Version`
- 52 · `public string DisplayName`
- 53 · `public Dictionary<string, QueryParameterInfo> Parameters`

<a id="cs115-83"></a>
### QueryConfigLoader

`AlgoTrade.Core.Trading.Queries` · `public class QueryConfigLoader` · [L83](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/QueryConfigLoader.cs#L83)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 88 | `public` | `QueryConfigLoader(string configFilePath)` |
| 93 | `public void` | `LoadFromFile()` |
| 122 | `private static QueryConfiguration` | `ParseConfigurationLine(string line)` |
| 152 | `public List<QueryConfiguration>` | `GetAllConfigurations()` |
| 157 | `public List<string>` | `GetUniqueQueryNames()` |
| 166 | `public List<string>` | `GetVersionsForQuery(string queryName)` |
| 174 | `public QueryConfiguration?` | `GetConfiguration(string queryName, string version)` |
| 181 | `public QueryConfiguration?` | `GetFirstConfigurationForQuery(string queryName)` |

**Alanlar**

- 85 · `private readonly string _configFilePath`
- 86 · `private readonly List<QueryConfiguration> _configurations`

<a id="cs116"></a>
## QueryRegistry.cs

[src/AlgoTrade.Core/Trading/Queries/QueryRegistry.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/QueryRegistry.cs) · 288 kaynak satırı

<a id="cs116-10"></a>
### QueryRegistry

`AlgoTrade.Core.Trading.Queries` · `public sealed class QueryRegistry` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/QueryRegistry.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 14 | `public` | `QueryRegistry()` |
| 19 | `public void` | `AutoRegister(Assembly? assembly = null)` |
| 32 | `public IReadOnlyCollection<string>` | `GetQueryNames()` |
| 37 | `public IQuery` | `CreateQuery( List<StockData> data, IndicatorManager indicators, LogManager? logger, string? queryName = null, Dictionary<string, object>? parameters = null)` |
| 78 | `private static void` | `Log(LogManager? logger, string message)` |
| 89 | `private static bool` | `TryCreateViaStaticFactory( Type queryType, List<StockData> data, IndicatorManager indicators, Dictionary<string, object> parameters, out IQuery query)` |
| 126 | `private static IQuery` | `CreateFromBestMatchingConstructor( Type queryType, List<StockData> data, IndicatorManager indicators, Dictionary<string, object> parameters)` |
| 210 | `private static object` | `ConvertToTargetType(object value, Type targetType)` |
| 264 | `private static object` | `ConvertJsonElement(JsonElement element, Type targetType)` |

**Alanlar**

- 12 · `private readonly Dictionary<string, Type> _queryTypes`

<a id="cs117"></a>
## SimpleQuery.cs

[src/AlgoTrade.Core/Trading/Queries/SimpleQuery.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/SimpleQuery.cs) · 148 kaynak satırı

<a id="cs117-18"></a>
### SimpleQuery

`AlgoTrade.Core.Trading.Queries` · `public class SimpleQuery : BaseQuery` · [L18](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Queries/SimpleQuery.cs#L18)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 29 | `public` | `SimpleQuery(int ma8Period = 8, int ma200Period = 200, int choice = 0)` |
| 41 | `public` | `SimpleQuery(List<StockData> data, IndicatorManager indicators, int ma8Period = 8, int ma200Period = 200, int choice = 0)` |
| 56 | `public override void` | `OnInit()` |
| 69 | `public override List<object>` | `OnExecute(int lastBarIndex)` |

**Özellikler**

- 20 · `public override string Name`

**Alanlar**

- 22 · `private readonly int _ma8Period`
- 23 · `private readonly int _ma200Period`
- 24 · `private readonly int _choice`
- 25 · `private double[]? _ma8`
- 26 · `private double[]? _ma200`

<a id="cs118"></a>
## BaseQuery.cs

[src/AlgoTrade.Core/Trading/Query/BaseQuery.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Query/BaseQuery.cs) · 146 kaynak satırı

<a id="cs118-12"></a>
### BaseQuery

`AlgoTrade.Core.Trading.Query` · `public abstract class BaseQuery : IQuery` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Query/BaseQuery.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 39 | `protected` | `BaseQuery()` |
| 53 | `public void` | `Initialize(List<StockData> data, IndicatorManager indicators)` |
| 64 | `public virtual void` | `OnInit()` |
| 74 | `public abstract List<object>` | `OnExecute(int lastBarIndex)` |
| 79 | `public virtual void` | `Reset()` |
| 88 | `public void` | `SetParameter(string key, object value)` |
| 96 | `public T` | `GetParameter(string key, T defaultValue = default)` |
| 107 | `public void` | `SetTrader(SingleTrader trader)` |
| 112 | `public void` | `SetLogger(LogManager? logger)` |
| 117 | `protected void` | `Log(string message)` |
| 128 | `protected void` | `LogWarning(string message)` |
| 139 | `public virtual void` | `Dispose()` |

**Özellikler**

- 16 · `public abstract string Name`
- 17 · `public Dictionary<string, object> Parameters`
- 20 · `public List<string> ColumnNames`
- 23 · `protected List<StockData> Data`
- 26 · `protected IndicatorManager Indicators`
- 29 · `protected SingleTrader Trader`
- 32 · `protected bool IsInitialized`
- 33 · `protected LogManager? Logger`

<a id="cs119"></a>
## IQuery.cs

[src/AlgoTrade.Core/Trading/Query/IQuery.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Query/IQuery.cs) · 45 kaynak satırı

<a id="cs119-10"></a>
### IQuery

`AlgoTrade.Core.Trading.Query` · `public interface IQuery : IDisposable` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Query/IQuery.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 25 | `void` | `OnInit()` |
| 38 | `List<object>` | `OnExecute(int lastBarIndex)` |
| 43 | `void` | `Reset()` |

**Özellikler**

- 15 · `string Name`
- 20 · `Dictionary<string, object> Parameters`
- 30 · `List<string> ColumnNames`

<a id="cs120"></a>
## Strategy001_BarAcilisi.cs

[src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy001_BarAcilisi.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy001_BarAcilisi.cs) · 553 kaynak satırı

<a id="cs120-40"></a>
### Strategy001_BarAcilisi

`AlgoTrade.Core.Trading.Strategies` · `public class Strategy001_BarAcilisi : BaseStrategy` · [L40](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy001_BarAcilisi.cs#L40)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 73 | `public` | `Strategy001_BarAcilisi(List<StockData> data, IndicatorManager indicators, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = 0, int stopLossExitModeIndex = 0, int flatModeIndex = 0, int skipModeIndex = 0, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0)` |
| 131 | `public override void` | `OnInit()` |
| 151 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 550 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 42 · `public override string Name`

**Alanlar**

- 58 · `private double dayOpenPrice`
- 62 · `private readonly int adxPeriod`
- 63 · `private readonly double adxThreshold`
- 64 · `private double[]? adx`
- 68 · `private readonly double karAlFiyatSeviyesi`
- 69 · `private readonly double zararKesFiyatSeviyesi`
- 70 · `private readonly double karAlYuzdesi`
- 71 · `private readonly double zararKesYuzdesi`

<a id="cs121"></a>
## Strategy002_MaDamar.cs

[src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy002_MaDamar.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy002_MaDamar.cs) · 419 kaynak satırı

<a id="cs121-59"></a>
### Strategy002_MaDamar

`AlgoTrade.Core.Trading.Strategies` · `public class Strategy002_MaDamar : BaseStrategy` · [L59](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy002_MaDamar.cs#L59)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 86 | `public` | `Strategy002_MaDamar(List<StockData> data, IndicatorManager indicators, int fastPeriod = 10, int midPeriod = 20, int slowPeriod = 40, MAMethod maMethod = MAMethod.EMA, PriceSource priceSource = PriceSource.Close, int slopeLookback = 1, int buySignalModeIndex = 2, int sellSignalModeIndex = 2, int takeProfitExitModeIndex = 0, int stopLossExitModeIndex = 0, int flatModeIndex = 0, int skipModeIndex = 0, int signalModeIndex = -1, int firstEntryModeIndex = 0, double takeProfitTL = 0.0, int triggerPeriod = 5, bool gunSonuKapat = false, bool islemPenceresi = false, string pencereBaslangic = "10:00:00", string pencereBitis = "18:00:00")` |
| 176 | `public override void` | `OnInit()` |
| 209 | `private int` | `DirectionFor(int mode, int i)` |
| 235 | `private static int` | `Sign(double value)` |
| 238 | `private static TimeOnly` | `SaatOku(string deger, string parametreAdi)` |
| 251 | `private double` | `GidisDonusKomisyonFiyat()` |
| 262 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 397 | `public override bool` | `IsValidParameterCombination()` |
| 408 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 61 · `public override string Name`

**Alanlar**

- 63 · `private readonly int fastPeriod`
- 64 · `private readonly int midPeriod`
- 65 · `private readonly int slowPeriod`
- 66 · `private readonly MAMethod maMethod`
- 67 · `private readonly PriceSource priceSource`
- 68 · `private readonly int slopeLookback`
- 70 · `private readonly int firstEntryModeIndex`
- 71 · `private readonly double takeProfitTL`
- 72 · `private readonly int triggerPeriod`
- 73 · `private double[]? triggerMA`
- 78 · `private readonly bool gunSonuKapat`
- 79 · `private bool salterUyarisiYazildi`
- 81 · `private double[]? source`
- 82 · `private double[]? fastMA`
- 83 · `private double[]? midMA`
- 84 · `private double[]? slowMA`

<a id="cs122"></a>
## Strategy003_SaatReferansi.cs

[src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy003_SaatReferansi.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy003_SaatReferansi.cs) · 197 kaynak satırı

<a id="cs122-26"></a>
### Strategy003_SaatReferansi

`AlgoTrade.Core.Trading.Strategies` · `public class Strategy003_SaatReferansi : BaseStrategy` · [L26](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy003_SaatReferansi.cs#L26)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 39 | `public` | `Strategy003_SaatReferansi(List<StockData> data, IndicatorManager indicators, PriceSource priceSource = PriceSource.Close, double takeProfitTL = 2000.0, string referansSaat = "10:00:00", string pencereBaslangic = "10:00:00", string pencereBitis = "18:00:00")` |
| 69 | `public override void` | `OnInit()` |
| 92 | `private static TimeOnly` | `SaatOku(string deger, string parametreAdi)` |
| 106 | `private double` | `GidisDonusKomisyonFiyat()` |
| 117 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 189 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 28 · `public override string Name`

**Alanlar**

- 30 · `private readonly PriceSource priceSource`
- 31 · `private readonly double takeProfitTL`
- 33 · `private double[]? source`
- 34 · `private double[]? referansSeries`
- 35 · `private double gununReferansFiyati`
- 36 · `private bool referansBelirlendiMi`
- 37 · `private bool salterUyarisiYazildi`

<a id="cs123"></a>
## Strategy004_MAStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy004_MAStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy004_MAStrategy.cs) · 180 kaynak satırı

<a id="cs123-28"></a>
### Strategy004_MAStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class Strategy004_MAStrategy : BaseStrategy` · [L28](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/CustomStrategies/Strategy004_MAStrategy.cs#L28)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 50 | `public` | `Strategy004_MAStrategy(List<StockData> data, IndicatorManager indicators, int ma1Period = 21, int ma2Period = 50, int ma3Period = 100, int ma4Period = 200, MAMethod maMethod = MAMethod.EMA, PriceSource priceSource = PriceSource.Close, int confirmBars = 0, double minCloseMa1Pct = 0.0, double minSpreadPct = 0.0)` |
| 87 | `public override void` | `OnInit()` |
| 121 | `private int` | `AlignmentAt(int i)` |
| 129 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 169 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 30 · `public override string Name`

**Alanlar**

- 32 · `private readonly int ma1Period`
- 33 · `private readonly int ma2Period`
- 34 · `private readonly int ma3Period`
- 35 · `private readonly int ma4Period`
- 36 · `private readonly MAMethod maMethod`
- 37 · `private readonly PriceSource priceSource`
- 40 · `private readonly int confirmBars`
- 41 · `private readonly double minCloseMa1Pct`
- 42 · `private readonly double minSpreadPct`
- 44 · `private double[]? source`
- 45 · `private double[]? ma1`
- 46 · `private double[]? ma2`
- 47 · `private double[]? ma3`
- 48 · `private double[]? ma4`

<a id="cs124"></a>
## OptimizationConfigLoader.cs

[src/AlgoTrade.Core/Trading/Strategies/OptimizationConfigLoader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/OptimizationConfigLoader.cs) · 239 kaynak satırı

<a id="cs124-11"></a>
### OptimizationParameterRange

`AlgoTrade.Core.Trading.Strategies` · `public class OptimizationParameterRange` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/OptimizationConfigLoader.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public` | `OptimizationParameterRange()` |
| 20 | `public` | `OptimizationParameterRange(string name, double min, double max, double step)` |

**Özellikler**

- 13 · `public string Name`
- 14 · `public double Min`
- 15 · `public double Max`
- 16 · `public double Step`

<a id="cs124-32"></a>
### OptimizationConfiguration

`AlgoTrade.Core.Trading.Strategies` · `public class OptimizationConfiguration` · [L32](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/OptimizationConfigLoader.cs#L32)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 40 | `public` | `OptimizationConfiguration()` |
| 42 | `public` | `OptimizationConfiguration(string strategyName, string version, string displayName = "")` |
| 52 | `public Dictionary<string, object>` | `GetFixedParameterValues()` |
| 71 | `public string` | `GetDisplayString()` |

**Özellikler**

- 34 · `public string StrategyName`
- 35 · `public string Version`
- 36 · `public string DisplayName`
- 37 · `public List<OptimizationParameterRange> ParameterRanges`
- 38 · `public Dictionary<string, ParameterInfo> FixedParameters`

<a id="cs124-83"></a>
### OptimizationConfigLoader

`AlgoTrade.Core.Trading.Strategies` · `public class OptimizationConfigLoader` · [L83](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/OptimizationConfigLoader.cs#L83)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 88 | `public` | `OptimizationConfigLoader(string configFilePath)` |
| 96 | `public void` | `LoadFromFile()` |
| 131 | `private OptimizationConfiguration` | `ParseConfigurationLine(string line)` |
| 191 | `public List<OptimizationConfiguration>` | `GetAllConfigurations()` |
| 199 | `public OptimizationConfiguration?` | `GetConfiguration(string strategyName, string version)` |
| 209 | `public OptimizationConfiguration?` | `GetFirstConfigurationForStrategy(string strategyName)` |
| 218 | `public List<string>` | `GetUniqueStrategyNames()` |
| 230 | `public List<string>` | `GetVersionsForStrategy(string strategyName)` |

**Alanlar**

- 85 · `private readonly string _configFilePath`
- 86 · `private List<OptimizationConfiguration> _configurations`

<a id="cs125"></a>
## ReplaySignalStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/ReplayStrategies/ReplaySignalStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/ReplayStrategies/ReplaySignalStrategy.cs) · 104 kaynak satırı

<a id="cs125-25"></a>
### ReplaySignalStrategy

`AlgoTrade.Core.Trading.Strategies.ReplayStrategies` · `public class ReplaySignalStrategy : BaseStrategy` · [L25](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/ReplayStrategies/ReplaySignalStrategy.cs#L25)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 32 | `public` | `ReplaySignalStrategy(List<StockData> data, IndicatorManager indicators, TradeSignals[] signals)` |
| 37 | `public` | `ReplaySignalStrategy(List<StockData> data, IndicatorManager indicators, TradeSignals[] signals, Func<SingleTrader, int, TradeSignals>? exitRule)` |
| 58 | `public override void` | `OnInit()` |
| 71 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 101 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 27 · `public override string Name`

**Alanlar**

- 29 · `private readonly TradeSignals[] signals`
- 30 · `private readonly Func<SingleTrader, int, TradeSignals>? exitRule`

<a id="cs126"></a>
## SimpleADXStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleADXStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleADXStrategy.cs) · 523 kaynak satırı

<a id="cs126-53"></a>
### SimpleADXStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleADXStrategy : BaseStrategy` · [L53](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleADXStrategy.cs#L53)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 82 | `public` | `SimpleADXStrategy(List<StockData> data, IndicatorManager indicators, int period = 14, double adxThreshold = 25, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 150 | `public override void` | `OnInit()` |
| 189 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 499 | `public override bool` | `IsValidParameterCombination()` |
| 506 | `public double[]?` | `GetADX()` |
| 507 | `public double[]?` | `GetPlusDI()` |
| 508 | `public double[]?` | `GetMinusDI()` |
| 513 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 55 · `public override string Name`

**Alanlar**

- 60 · `private readonly int period`
- 61 · `private readonly double adxThreshold`
- 63 · `private readonly double karAlFiyatSeviyesi`
- 64 · `private readonly double zararKesFiyatSeviyesi`
- 65 · `private readonly double karAlYuzdesi`
- 66 · `private readonly double zararKesYuzdesi`
- 75 · `private double[]? adx`
- 76 · `private double[]? plusDI`
- 77 · `private double[]? minusDI`

<a id="cs127"></a>
## SimpleATRStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleATRStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleATRStrategy.cs) · 556 kaynak satırı

<a id="cs127-50"></a>
### SimpleATRStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleATRStrategy : BaseStrategy` · [L50](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleATRStrategy.cs#L50)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 83 | `public` | `SimpleATRStrategy(List<StockData> data, IndicatorManager indicators, int atrPeriod = 14, int maPeriod = 20, double multiplier = 2.0, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 156 | `public override void` | `OnInit()` |
| 211 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 532 | `public override bool` | `IsValidParameterCombination()` |
| 539 | `public double[]?` | `GetATR()` |
| 540 | `public double[]?` | `GetUpperBand()` |
| 541 | `public double[]?` | `GetLowerBand()` |
| 546 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 52 · `public override string Name`

**Alanlar**

- 57 · `private readonly int atrPeriod`
- 58 · `private readonly int maPeriod`
- 59 · `private readonly double multiplier`
- 60 · `private readonly double karAlFiyatSeviyesi`
- 61 · `private readonly double zararKesFiyatSeviyesi`
- 62 · `private readonly double karAlYuzdesi`
- 63 · `private readonly double zararKesYuzdesi`
- 69 · `private readonly PriceSource priceSource`
- 74 · `private double[]? source`
- 75 · `private double[]? atr`
- 76 · `private double[]? ma`
- 77 · `private double[]? upper`
- 78 · `private double[]? lower`

<a id="cs128"></a>
## SimpleAlphaTrendStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleAlphaTrendStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleAlphaTrendStrategy.cs) · 529 kaynak satırı

<a id="cs128-48"></a>
### SimpleAlphaTrendStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleAlphaTrendStrategy : BaseStrategy` · [L48](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleAlphaTrendStrategy.cs#L48)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 76 | `public` | `SimpleAlphaTrendStrategy(List<StockData> data, IndicatorManager indicators, int atrPeriod = 14, double coefficient = 1.0, int momentumPeriod = 14, bool useMFI = true, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 149 | `public override void` | `OnInit()` |
| 178 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 509 | `public override bool` | `IsValidParameterCombination()` |
| 516 | `public double[]?` | `GetAlphaTrend()` |
| 521 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 50 · `public override string Name`

**Alanlar**

- 55 · `private readonly int atrPeriod`
- 56 · `private readonly double coefficient`
- 57 · `private readonly int momentumPeriod`
- 58 · `private readonly bool useMFI`
- 59 · `private readonly double karAlFiyatSeviyesi`
- 60 · `private readonly double zararKesFiyatSeviyesi`
- 61 · `private readonly double karAlYuzdesi`
- 62 · `private readonly double zararKesYuzdesi`
- 71 · `private double[]? alphaTrend`

<a id="cs129"></a>
## SimpleBollingerStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleBollingerStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleBollingerStrategy.cs) · 533 kaynak satırı

<a id="cs129-48"></a>
### SimpleBollingerStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleBollingerStrategy : BaseStrategy` · [L48](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleBollingerStrategy.cs#L48)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 79 | `public` | `SimpleBollingerStrategy(List<StockData> data, IndicatorManager indicators, int period = 20, double multiplier = 2.0, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 150 | `public override void` | `OnInit()` |
| 189 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 509 | `public override bool` | `IsValidParameterCombination()` |
| 516 | `public double[]?` | `GetUpper()` |
| 517 | `public double[]?` | `GetMiddle()` |
| 518 | `public double[]?` | `GetLower()` |
| 523 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 50 · `public override string Name`

**Alanlar**

- 55 · `private readonly int period`
- 56 · `private readonly double multiplier`
- 57 · `private readonly double karAlFiyatSeviyesi`
- 58 · `private readonly double zararKesFiyatSeviyesi`
- 59 · `private readonly double karAlYuzdesi`
- 60 · `private readonly double zararKesYuzdesi`
- 66 · `private readonly PriceSource priceSource`
- 71 · `private double[]? source`
- 72 · `private double[]? upper`
- 73 · `private double[]? middle`
- 74 · `private double[]? lower`

<a id="cs130"></a>
## SimpleCMFStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleCMFStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleCMFStrategy.cs) · 510 kaynak satırı

<a id="cs130-46"></a>
### SimpleCMFStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleCMFStrategy : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleCMFStrategy.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 73 | `public` | `SimpleCMFStrategy(List<StockData> data, IndicatorManager indicators, int period = 20, double positiveThreshold = 0.1, double negativeThreshold = -0.1, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 144 | `public override void` | `OnInit()` |
| 172 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 490 | `public override bool` | `IsValidParameterCombination()` |
| 497 | `public double[]?` | `GetCMF()` |
| 502 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 53 · `private readonly int period`
- 54 · `private readonly double positiveThreshold`
- 55 · `private readonly double negativeThreshold`
- 56 · `private readonly double karAlFiyatSeviyesi`
- 57 · `private readonly double zararKesFiyatSeviyesi`
- 58 · `private readonly double karAlYuzdesi`
- 59 · `private readonly double zararKesYuzdesi`
- 68 · `private double[]? cmf`

<a id="cs131"></a>
## SimpleComboStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategy.cs) · 557 kaynak satırı

<a id="cs131-91"></a>
### SimpleComboStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleComboStrategy : BaseStrategy` · [L91](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategy.cs#L91)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 119 | `public` | `SimpleComboStrategy(List<StockData> data, IndicatorManager indicators, int ruleModeIndex = 0, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1)` |
| 173 | `public override void` | `OnInit()` |
| 214 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 466 | `private static Dictionary<string, double[]>` | `BuildSeriesCatalog(IndicatorManager ind)` |
| 496 | `private void` | `BuildSignals(int ruleModeIndex)` |
| 554 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 93 · `public override string Name`

**Alanlar**

- 98 · `private readonly double karAlFiyatSeviyesi`
- 99 · `private readonly double zararKesFiyatSeviyesi`
- 100 · `private readonly double karAlYuzdesi`
- 101 · `private readonly double zararKesYuzdesi`
- 102 · `private Dictionary<string, double[]>? series`
- 106 · `private bool[]? buySignals`
- 107 · `private bool[]? sellSignals`
- 108 · `private bool[]? flatSignals`

<a id="cs132"></a>
## SimpleComboStrategyRule001.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule001.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule001.cs) · 403 kaynak satırı

<a id="cs132-46"></a>
### SimpleComboStrategyRule001

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleComboStrategyRule001 : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule001.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 67 | `public` | `SimpleComboStrategyRule001(List<StockData> data, IndicatorManager indicators, int ma1Period = 5, int ma2Period = 8, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1)` |
| 124 | `public override void` | `OnInit()` |
| 144 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 389 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 50 · `private readonly int ma1Period`
- 51 · `private readonly int ma2Period`
- 52 · `private readonly double karAlFiyatSeviyesi`
- 53 · `private readonly double zararKesFiyatSeviyesi`
- 54 · `private readonly double karAlYuzdesi`
- 55 · `private readonly double zararKesYuzdesi`
- 60 · `private double[]? ma1`
- 61 · `private double[]? ma2`

<a id="cs133"></a>
## SimpleComboStrategyRule002.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule002.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule002.cs) · 429 kaynak satırı

<a id="cs133-46"></a>
### SimpleComboStrategyRule002

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleComboStrategyRule002 : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule002.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 71 | `public` | `SimpleComboStrategyRule002(List<StockData> data, IndicatorManager indicators, int ma1Period = 5, int ma2Period = 8, int ma3Period = 13, int rsiPeriod = 14, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1)` |
| 132 | `public override void` | `OnInit()` |
| 162 | `private bool` | `BuyLevel(int i)` |
| 163 | `private bool` | `SellLevel(int i)` |
| 165 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 409 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 50 · `private readonly int ma1Period`
- 51 · `private readonly int ma2Period`
- 52 · `private readonly int ma3Period`
- 53 · `private readonly int rsiPeriod`
- 54 · `private readonly double karAlFiyatSeviyesi`
- 55 · `private readonly double zararKesFiyatSeviyesi`
- 56 · `private readonly double karAlYuzdesi`
- 57 · `private readonly double zararKesYuzdesi`
- 62 · `private double[]? ma1`
- 63 · `private double[]? ma2`
- 64 · `private double[]? ma3`
- 65 · `private double[]? rsi`

<a id="cs134"></a>
## SimpleComboStrategyRule003.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule003.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule003.cs) · 421 kaynak satırı

<a id="cs134-40"></a>
### SimpleComboStrategyRule003

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleComboStrategyRule003 : BaseStrategy` · [L40](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleComboStrategyRule003.cs#L40)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 66 | `public` | `SimpleComboStrategyRule003(List<StockData> data, IndicatorManager indicators, int macdFastPeriod = 12, int macdSlowPeriod = 26, int macdSignalPeriod = 9, int superTrendPeriod = 10, double superTrendMultiplier = 3.0, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1)` |
| 130 | `public override void` | `OnInit()` |
| 157 | `private bool` | `BuyLevel(int i)` |
| 158 | `private bool` | `SellLevel(int i)` |
| 160 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 404 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 42 · `public override string Name`

**Alanlar**

- 44 · `private readonly int macdFastPeriod`
- 45 · `private readonly int macdSlowPeriod`
- 46 · `private readonly int macdSignalPeriod`
- 47 · `private readonly int superTrendPeriod`
- 48 · `private readonly double superTrendMultiplier`
- 49 · `private readonly double karAlFiyatSeviyesi`
- 50 · `private readonly double zararKesFiyatSeviyesi`
- 51 · `private readonly double karAlYuzdesi`
- 52 · `private readonly double zararKesYuzdesi`
- 57 · `private double[]? macd`
- 58 · `private double[]? macdSignal`
- 59 · `private double[]? superTrend`
- 60 · `private double[]? close`

<a id="cs135"></a>
## SimpleDIStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleDIStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleDIStrategy.cs) · 514 kaynak satırı

<a id="cs135-46"></a>
### SimpleDIStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleDIStrategy : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleDIStrategy.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 73 | `public` | `SimpleDIStrategy(List<StockData> data, IndicatorManager indicators, int period = 14, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 139 | `public override void` | `OnInit()` |
| 174 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 492 | `public override bool` | `IsValidParameterCombination()` |
| 499 | `public double[]?` | `GetPlusDI()` |
| 500 | `public double[]?` | `GetMinusDI()` |
| 505 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 53 · `private readonly int period`
- 55 · `private readonly double karAlFiyatSeviyesi`
- 56 · `private readonly double zararKesFiyatSeviyesi`
- 57 · `private readonly double karAlYuzdesi`
- 58 · `private readonly double zararKesYuzdesi`
- 67 · `private double[]? plusDI`
- 68 · `private double[]? minusDI`

<a id="cs136"></a>
## SimpleHHVLLVStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleHHVLLVStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleHHVLLVStrategy.cs) · 589 kaynak satırı

<a id="cs136-54"></a>
### SimpleHHVLLVStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleHHVLLVStrategy : BaseStrategy` · [L54](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleHHVLLVStrategy.cs#L54)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 85 | `public` | `SimpleHHVLLVStrategy(List<StockData> data, IndicatorManager indicators, int period = 20, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 154 | `public override void` | `OnInit()` |
| 202 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 565 | `public override bool` | `IsValidParameterCombination()` |
| 572 | `public double[]?` | `GetHHV()` |
| 573 | `public double[]?` | `GetLLV()` |
| 574 | `public double[]?` | `GetHHLL()` |
| 579 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 56 · `public override string Name`

**Alanlar**

- 61 · `private readonly int period`
- 62 · `private readonly double karAlFiyatSeviyesi`
- 63 · `private readonly double zararKesFiyatSeviyesi`
- 64 · `private readonly double karAlYuzdesi`
- 65 · `private readonly double zararKesYuzdesi`
- 71 · `private readonly PriceSource priceSource`
- 76 · `private double[]? source`
- 77 · `private double[]? hhv`
- 78 · `private double[]? llv`
- 79 · `private double[]? mid`
- 80 · `private double[]? hhll`

<a id="cs137"></a>
## SimpleHYLYStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleHYLYStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleHYLYStrategy.cs) · 552 kaynak satırı

<a id="cs137-68"></a>
### SimpleHYLYStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleHYLYStrategy : BaseStrategy` · [L68](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleHYLYStrategy.cs#L68)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 98 | `public` | `SimpleHYLYStrategy(List<StockData> data, IndicatorManager indicators, int period = 20, double threshold = 80, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 169 | `public override void` | `OnInit()` |
| 209 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 530 | `public override bool` | `IsValidParameterCombination()` |
| 537 | `public double[]?` | `GetHY()` |
| 538 | `public double[]?` | `GetLY()` |
| 543 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 70 · `public override string Name`

**Alanlar**

- 75 · `private readonly int period`
- 76 · `private readonly double threshold`
- 77 · `private readonly double karAlFiyatSeviyesi`
- 78 · `private readonly double zararKesFiyatSeviyesi`
- 79 · `private readonly double karAlYuzdesi`
- 80 · `private readonly double zararKesYuzdesi`
- 86 · `private readonly PriceSource priceSource`
- 91 · `private double[]? source`
- 92 · `private double[]? hy`
- 93 · `private double[]? ly`

<a id="cs138"></a>
## SimpleIchimokuStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleIchimokuStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleIchimokuStrategy.cs) · 534 kaynak satırı

<a id="cs138-45"></a>
### SimpleIchimokuStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleIchimokuStrategy : BaseStrategy` · [L45](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleIchimokuStrategy.cs#L45)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 75 | `public` | `SimpleIchimokuStrategy(List<StockData> data, IndicatorManager indicators, int tenkanPeriod = 9, int kijunPeriod = 26, int senkouPeriod = 52, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 146 | `public override void` | `OnInit()` |
| 182 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 508 | `public override bool` | `IsValidParameterCombination()` |
| 515 | `public double[]?` | `GetTenkan()` |
| 516 | `public double[]?` | `GetKijun()` |
| 517 | `public double[]?` | `GetSenkouA()` |
| 518 | `public double[]?` | `GetSenkouB()` |
| 523 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 47 · `public override string Name`

**Alanlar**

- 52 · `private readonly int tenkanPeriod`
- 53 · `private readonly int kijunPeriod`
- 54 · `private readonly int senkouPeriod`
- 55 · `private readonly double karAlFiyatSeviyesi`
- 56 · `private readonly double zararKesFiyatSeviyesi`
- 57 · `private readonly double karAlYuzdesi`
- 58 · `private readonly double zararKesYuzdesi`
- 67 · `private double[]? tenkan`
- 68 · `private double[]? kijun`
- 69 · `private double[]? senkouA`
- 70 · `private double[]? senkouB`

<a id="cs139"></a>
## SimpleKairiStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleKairiStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleKairiStrategy.cs) · 528 kaynak satırı

<a id="cs139-47"></a>
### SimpleKairiStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleKairiStrategy : BaseStrategy` · [L47](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleKairiStrategy.cs#L47)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 78 | `public` | `SimpleKairiStrategy(List<StockData> data, IndicatorManager indicators, int period = 20, double positiveThreshold = 5, double negativeThreshold = -5, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 151 | `public override void` | `OnInit()` |
| 189 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 507 | `public override bool` | `IsValidParameterCombination()` |
| 514 | `public double[]?` | `GetKairi()` |
| 515 | `public double[]?` | `GetMA()` |
| 520 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 49 · `public override string Name`

**Alanlar**

- 54 · `private readonly int period`
- 55 · `private readonly double positiveThreshold`
- 56 · `private readonly double negativeThreshold`
- 57 · `private readonly double karAlFiyatSeviyesi`
- 58 · `private readonly double zararKesFiyatSeviyesi`
- 59 · `private readonly double karAlYuzdesi`
- 60 · `private readonly double zararKesYuzdesi`
- 66 · `private readonly PriceSource priceSource`
- 71 · `private double[]? source`
- 72 · `private double[]? ma`
- 73 · `private double[]? kairi`

<a id="cs140"></a>
## SimpleMACDStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMACDStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMACDStrategy.cs) · 534 kaynak satırı

<a id="cs140-47"></a>
### SimpleMACDStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleMACDStrategy : BaseStrategy` · [L47](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMACDStrategy.cs#L47)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 79 | `public` | `SimpleMACDStrategy(List<StockData> data, IndicatorManager indicators, int fastPeriod = 12, int slowPeriod = 26, int signalPeriod = 9, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 151 | `public override void` | `OnInit()` |
| 190 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 512 | `public override bool` | `IsValidParameterCombination()` |
| 519 | `public double[]?` | `GetMACDLine()` |
| 520 | `public double[]?` | `GetSignalLine()` |
| 525 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 49 · `public override string Name`

**Alanlar**

- 54 · `private readonly int fastPeriod`
- 55 · `private readonly int slowPeriod`
- 56 · `private readonly int signalPeriod`
- 62 · `private readonly PriceSource priceSource`
- 64 · `private readonly double karAlFiyatSeviyesi`
- 65 · `private readonly double zararKesFiyatSeviyesi`
- 66 · `private readonly double karAlYuzdesi`
- 67 · `private readonly double zararKesYuzdesi`
- 72 · `private double[]? source`
- 73 · `private double[]? macd`
- 74 · `private double[]? signal`

<a id="cs141"></a>
## SimpleMAStrategy.cs

refProje kurucusu varsayılan olarak SIMPLE 10/20 kullanır. Parameters sözlüğüne yöntemleri, çıkış eşiklerini ve zaman ayarlarını da yazar. RuleModeIndex saklanır ancak OnStep içinde kullanılmaz. Flat ve Skip için 0 numaralı dallar false atar. AlgoTradeWithGPT SimpleStrategy varsayılanı EMA 20/50’dir. GetParameters iki ortalamanın türlerini ve periyotlarını, fiyat kaynağını ve ilk sinyal indeksini döndürür. Strateji yönetiminde Flat 0 açık pozisyonda kapanış iki ortalama arasındaysa, Skip 0 ise ısınma sonrasında ilk sinyal indeksine henüz ulaşılmamışsa veya ortalamalar sonlu değilse aday üretir.

refProje OnStep içinde seçilen fiyat serisi ve iki ortalamanın güncel ve önceki değerlerini yerel değişkenlere alır. Alış ve satış izinlerini yöntemlerden önce denetler. İki yön için 0–7 yöntemleri vardır. Etkin saat veya tarih aralığının dışında girişleri iptal eder ve Flat adayı üretir. AlgoTradeWithGPT SimpleStrategy içinde OnStep ısınma süresini, EvaluateSignals alış ve satış için 0–7 yöntemlerini denetler. Aralık dışında girişler engellenir ve Flat adayı Signals.FlatEnabled iznine bağlıdır.

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMAStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMAStrategy.cs) · 651 kaynak satırı

<a id="cs141-60"></a>
### SimpleMAStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleMAStrategy : BaseStrategy` · [L60](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMAStrategy.cs#L60)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 80 | `public` | `SimpleMAStrategy(List<StockData> data, IndicatorManager indicators, int fastPeriod = 10, int slowPeriod = 20, MAMethod fastMaMethod = MAMethod.SIMPLE, MAMethod slowMaMethod = MAMethod.SIMPLE, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 155 | `public override void` | `OnInit()` |
| 200 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 602 | `public override bool` | `IsValidParameterCombination()` |
| 614 | `public double[]?` | `GetFastMA()` |
| 619 | `public double[]?` | `GetSlowMA()` |
| 637 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 62 · `public override string Name`
- 624 · `public int FastPeriod`
- 629 · `public int SlowPeriod`

**Alanlar**

- 64 · `private readonly int fastPeriod`
- 65 · `private readonly int slowPeriod`
- 67 · `private readonly MAMethod fastMaMethod`
- 68 · `private readonly MAMethod slowMaMethod`
- 69 · `private readonly PriceSource priceSource`
- 71 · `private readonly double karAlFiyatSeviyesi`
- 72 · `private readonly double zararKesFiyatSeviyesi`
- 73 · `private readonly double karAlYuzdesi`
- 74 · `private readonly double zararKesYuzdesi`
- 76 · `private double[]? source`
- 77 · `private double[]? fastMA`
- 78 · `private double[]? slowMA`

<a id="cs142"></a>
## SimpleMFIStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMFIStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMFIStrategy.cs) · 518 kaynak satırı

<a id="cs142-46"></a>
### SimpleMFIStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleMFIStrategy : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMFIStrategy.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 73 | `public` | `SimpleMFIStrategy(List<StockData> data, IndicatorManager indicators, int period = 14, double oversold = 20, double overbought = 80, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 144 | `public override void` | `OnInit()` |
| 172 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 498 | `public override bool` | `IsValidParameterCombination()` |
| 505 | `public double[]?` | `GetMFI()` |
| 510 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 53 · `private readonly int period`
- 54 · `private readonly double oversold`
- 55 · `private readonly double overbought`
- 56 · `private readonly double karAlFiyatSeviyesi`
- 57 · `private readonly double zararKesFiyatSeviyesi`
- 58 · `private readonly double karAlYuzdesi`
- 59 · `private readonly double zararKesYuzdesi`
- 68 · `private double[]? mfi`

<a id="cs143"></a>
## SimpleMavilimWStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMavilimWStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMavilimWStrategy.cs) · 521 kaynak satırı

<a id="cs143-45"></a>
### SimpleMavilimWStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleMavilimWStrategy : BaseStrategy` · [L45](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMavilimWStrategy.cs#L45)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 72 | `public` | `SimpleMavilimWStrategy(List<StockData> data, IndicatorManager indicators, int param1 = 3, int param2 = 5, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 141 | `public override void` | `OnInit()` |
| 173 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 499 | `public override bool` | `IsValidParameterCombination()` |
| 506 | `public double[]?` | `GetMavilimW()` |
| 507 | `public double[]?` | `GetTrendline()` |
| 512 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 47 · `public override string Name`

**Alanlar**

- 52 · `private readonly int param1`
- 53 · `private readonly int param2`
- 54 · `private readonly double karAlFiyatSeviyesi`
- 55 · `private readonly double zararKesFiyatSeviyesi`
- 56 · `private readonly double karAlYuzdesi`
- 57 · `private readonly double zararKesYuzdesi`
- 66 · `private double[]? mavilimW`
- 67 · `private double[]? trendline`

<a id="cs144"></a>
## SimpleMomentumStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMomentumStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMomentumStrategy.cs) · 518 kaynak satırı

<a id="cs144-47"></a>
### SimpleMomentumStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleMomentumStrategy : BaseStrategy` · [L47](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMomentumStrategy.cs#L47)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 77 | `public` | `SimpleMomentumStrategy(List<StockData> data, IndicatorManager indicators, int period = 12, double positiveThreshold = 0, double negativeThreshold = 0, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 150 | `public override void` | `OnInit()` |
| 181 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 498 | `public override bool` | `IsValidParameterCombination()` |
| 505 | `public double[]?` | `GetMomentum()` |
| 510 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 49 · `public override string Name`

**Alanlar**

- 54 · `private readonly int period`
- 55 · `private readonly double positiveThreshold`
- 56 · `private readonly double negativeThreshold`
- 57 · `private readonly double karAlFiyatSeviyesi`
- 58 · `private readonly double zararKesFiyatSeviyesi`
- 59 · `private readonly double karAlYuzdesi`
- 60 · `private readonly double zararKesYuzdesi`
- 66 · `private readonly PriceSource priceSource`
- 71 · `private double[]? source`
- 72 · `private double[]? momentum`

<a id="cs145"></a>
## SimpleMostStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMostStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMostStrategy.cs) · 659 kaynak satırı

<a id="cs145-57"></a>
### SimpleMostStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleMostStrategy : BaseStrategy` · [L57](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleMostStrategy.cs#L57)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 92 | `public` | `SimpleMostStrategy(List<StockData> data, IndicatorManager indicators, int period = 21, double percent = 1.0, MAMethod mostMaMethod = MAMethod.EMA, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 165 | `public override void` | `OnInit()` |
| 209 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 612 | `public override bool` | `IsValidParameterCombination()` |
| 622 | `public double[]?` | `GetMOST()` |
| 627 | `public double[]?` | `GetEXMOV()` |
| 645 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 59 · `public override string Name`
- 632 · `public int Period`
- 637 · `public double Percent`

**Alanlar**

- 64 · `private readonly int period`
- 65 · `private readonly double percent`
- 69 · `private readonly PriceSource priceSource`
- 70 · `private readonly MAMethod mostMaMethod`
- 72 · `private readonly double karAlFiyatSeviyesi`
- 73 · `private readonly double zararKesFiyatSeviyesi`
- 74 · `private readonly double karAlYuzdesi`
- 75 · `private readonly double zararKesYuzdesi`
- 84 · `private double[]? source`
- 85 · `private double[]? most`
- 86 · `private double[]? exmov`

<a id="cs146"></a>
## SimpleOTTStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleOTTStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleOTTStrategy.cs) · 662 kaynak satırı

<a id="cs146-56"></a>
### SimpleOTTStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleOTTStrategy : BaseStrategy` · [L56](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleOTTStrategy.cs#L56)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 91 | `public` | `SimpleOTTStrategy(List<StockData> data, IndicatorManager indicators, int period = 2, double percent = 1.4, MAMethod ottMaMethod = MAMethod.VIDYA, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 164 | `public override void` | `OnInit()` |
| 209 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 615 | `public override bool` | `IsValidParameterCombination()` |
| 625 | `public double[]?` | `GetOTT()` |
| 630 | `public double[]?` | `GetMA()` |
| 648 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 58 · `public override string Name`
- 635 · `public int Period`
- 640 · `public double Percent`

**Alanlar**

- 63 · `private readonly int period`
- 64 · `private readonly double percent`
- 68 · `private readonly PriceSource priceSource`
- 69 · `private readonly MAMethod ottMaMethod`
- 71 · `private readonly double karAlFiyatSeviyesi`
- 72 · `private readonly double zararKesFiyatSeviyesi`
- 73 · `private readonly double karAlYuzdesi`
- 74 · `private readonly double zararKesYuzdesi`
- 83 · `private double[]? source`
- 84 · `private double[]? ott`
- 85 · `private double[]? ma`

<a id="cs147"></a>
## SimplePMaxStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimplePMaxStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimplePMaxStrategy.cs) · 532 kaynak satırı

<a id="cs147-49"></a>
### SimplePMaxStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimplePMaxStrategy : BaseStrategy` · [L49](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimplePMaxStrategy.cs#L49)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 81 | `public` | `SimplePMaxStrategy(List<StockData> data, IndicatorManager indicators, int atrPeriod = 10, double multiplier = 3.0, int maPeriod = 10, MAMethod pmaxMaMethod = MAMethod.EMA, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 154 | `public override void` | `OnInit()` |
| 188 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 509 | `public override bool` | `IsValidParameterCombination()` |
| 516 | `public double[]?` | `GetPMax()` |
| 517 | `public double[]?` | `GetMA()` |
| 518 | `public int[]?` | `GetDirection()` |
| 523 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 51 · `public override string Name`

**Alanlar**

- 56 · `private readonly int atrPeriod`
- 57 · `private readonly double multiplier`
- 58 · `private readonly int maPeriod`
- 59 · `private readonly double karAlFiyatSeviyesi`
- 60 · `private readonly double zararKesFiyatSeviyesi`
- 61 · `private readonly double karAlYuzdesi`
- 62 · `private readonly double zararKesYuzdesi`
- 69 · `private readonly MAMethod pmaxMaMethod`
- 74 · `private double[]? pmax`
- 75 · `private double[]? pmaxMA`
- 76 · `private int[]? direction`

<a id="cs148"></a>
## SimpleParabolicSARStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleParabolicSARStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleParabolicSARStrategy.cs) · 657 kaynak satırı

<a id="cs148-58"></a>
### SimpleParabolicSARStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleParabolicSARStrategy : BaseStrategy` · [L58](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleParabolicSARStrategy.cs#L58)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 93 | `public` | `SimpleParabolicSARStrategy(List<StockData> data, IndicatorManager indicators, double step = 0.02, double max = 0.2, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 164 | `public override void` | `OnInit()` |
| 209 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 613 | `public override bool` | `IsValidParameterCombination()` |
| 623 | `public double[]?` | `GetSAR()` |
| 628 | `public bool[]?` | `GetTrend()` |
| 646 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 60 · `public override string Name`
- 633 · `public double Step`
- 638 · `public double Max`

**Alanlar**

- 65 · `private readonly double step`
- 66 · `private readonly double max`
- 70 · `private readonly PriceSource priceSource`
- 72 · `private readonly double karAlFiyatSeviyesi`
- 73 · `private readonly double zararKesFiyatSeviyesi`
- 74 · `private readonly double karAlYuzdesi`
- 75 · `private readonly double zararKesYuzdesi`
- 85 · `private double[]? source`
- 86 · `private double[]? sar`
- 87 · `private bool[]? trend`

<a id="cs149"></a>
## SimpleRSIStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleRSIStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleRSIStrategy.cs) · 650 kaynak satırı

<a id="cs149-55"></a>
### SimpleRSIStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleRSIStrategy : BaseStrategy` · [L55](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleRSIStrategy.cs#L55)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 89 | `public` | `SimpleRSIStrategy(List<StockData> data, IndicatorManager indicators, int period = 14, double oversold = 30, double overbought = 70, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 162 | `public override void` | `OnInit()` |
| 202 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 606 | `public override bool` | `IsValidParameterCombination()` |
| 616 | `public double[]?` | `GetRSI()` |
| 639 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 57 · `public override string Name`
- 621 · `public int Period`
- 626 · `public double Oversold`
- 631 · `public double Overbought`

**Alanlar**

- 62 · `private readonly int period`
- 63 · `private readonly double oversold`
- 64 · `private readonly double overbought`
- 67 · `private readonly PriceSource priceSource`
- 69 · `private readonly double karAlFiyatSeviyesi`
- 70 · `private readonly double zararKesFiyatSeviyesi`
- 71 · `private readonly double karAlYuzdesi`
- 72 · `private readonly double zararKesYuzdesi`
- 82 · `private double[]? source`
- 83 · `private double[]? rsi`

<a id="cs150"></a>
## SimpleStochasticStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleStochasticStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleStochasticStrategy.cs) · 516 kaynak satırı

<a id="cs150-46"></a>
### SimpleStochasticStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleStochasticStrategy : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleStochasticStrategy.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 76 | `public` | `SimpleStochasticStrategy(List<StockData> data, IndicatorManager indicators, int kPeriod = 14, int dPeriod = 3, double centerLine = 50, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 146 | `public override void` | `OnInit()` |
| 181 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 494 | `public override bool` | `IsValidParameterCombination()` |
| 501 | `public double[]?` | `GetK()` |
| 502 | `public double[]?` | `GetD()` |
| 507 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 53 · `private readonly int kPeriod`
- 54 · `private readonly int dPeriod`
- 55 · `private readonly double centerLine`
- 57 · `private readonly double karAlFiyatSeviyesi`
- 58 · `private readonly double zararKesFiyatSeviyesi`
- 59 · `private readonly double karAlYuzdesi`
- 60 · `private readonly double zararKesYuzdesi`
- 70 · `private double[]? k`
- 71 · `private double[]? d`

<a id="cs151"></a>
## SimpleSuperTrendStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleSuperTrendStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleSuperTrendStrategy.cs) · 655 kaynak satırı

<a id="cs151-58"></a>
### SimpleSuperTrendStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleSuperTrendStrategy : BaseStrategy` · [L58](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleSuperTrendStrategy.cs#L58)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 92 | `public` | `SimpleSuperTrendStrategy(List<StockData> data, IndicatorManager indicators, int period = 10, double multiplier = 3.0, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 163 | `public override void` | `OnInit()` |
| 209 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 611 | `public override bool` | `IsValidParameterCombination()` |
| 621 | `public double[]?` | `GetSuperTrend()` |
| 626 | `public int[]?` | `GetDirection()` |
| 644 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 60 · `public override string Name`
- 631 · `public int Period`
- 636 · `public double Multiplier`

**Alanlar**

- 65 · `private readonly int period`
- 66 · `private readonly double multiplier`
- 70 · `private readonly PriceSource priceSource`
- 72 · `private readonly double karAlFiyatSeviyesi`
- 73 · `private readonly double zararKesFiyatSeviyesi`
- 74 · `private readonly double karAlYuzdesi`
- 75 · `private readonly double zararKesYuzdesi`
- 84 · `private double[]? source`
- 85 · `private double[]? superTrend`
- 86 · `private int[]? direction`

<a id="cs152"></a>
## SimpleTillsonT3Strategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleTillsonT3Strategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleTillsonT3Strategy.cs) · 521 kaynak satırı

<a id="cs152-46"></a>
### SimpleTillsonT3Strategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleTillsonT3Strategy : BaseStrategy` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleTillsonT3Strategy.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 74 | `public` | `SimpleTillsonT3Strategy(List<StockData> data, IndicatorManager indicators, int period = 5, PriceSource priceSource = PriceSource.Close, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 143 | `public override void` | `OnInit()` |
| 174 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 501 | `public override bool` | `IsValidParameterCombination()` |
| 508 | `public double[]?` | `GetT3()` |
| 513 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |

**Özellikler**

- 48 · `public override string Name`

**Alanlar**

- 53 · `private readonly int period`
- 54 · `private readonly double karAlFiyatSeviyesi`
- 55 · `private readonly double zararKesFiyatSeviyesi`
- 56 · `private readonly double karAlYuzdesi`
- 57 · `private readonly double zararKesYuzdesi`
- 63 · `private readonly PriceSource priceSource`
- 68 · `private double[]? source`
- 69 · `private double[]? t3`

<a id="cs153"></a>
## SimpleWaveTrendStrategy.cs

[src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleWaveTrendStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleWaveTrendStrategy.cs) · 278 kaynak satırı

<a id="cs153-23"></a>
### SimpleWaveTrendStrategy

`AlgoTrade.Core.Trading.Strategies` · `public class SimpleWaveTrendStrategy : BaseStrategy` · [L23](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/SimpleStrategies/SimpleWaveTrendStrategy.cs#L23)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 44 | `public` | `SimpleWaveTrendStrategy( List<StockData> data, IndicatorManager indicators, int channelLength = 10, int averageLength = 21, int signalLength = 4, double overboughtLevel1 = 60.0, double overboughtLevel2 = 53.0, double oversoldLevel1 = -60.0, double oversoldLevel2 = -53.0, double karAlFiyatSeviyesi = 1000.0, double zararKesFiyatSeviyesi = -500.0, double karAlYuzdesi = 3.0, double zararKesYuzdesi = -2.0, int buySignalModeIndex = 0, int sellSignalModeIndex = 0, int takeProfitExitModeIndex = -1, int stopLossExitModeIndex = -1, int flatModeIndex = -1, int skipModeIndex = -1, int ruleModeIndex = -1)` |
| 120 | `public override void` | `OnInit()` |
| 151 | `public override TradeSignals` | `OnStep(int currentIndex)` |
| 244 | `public override bool` | `IsValidParameterCombination()` |
| 249 | `public double[]?` | `GetWT1()` |
| 250 | `public double[]?` | `GetWT2()` |
| 251 | `public double[]?` | `GetHistogram()` |
| 253 | `public override Dictionary<string, double[]>?` | `GetPlotIndicators()` |
| 270 | `private double[]` | `CreateLevelSeries(double level)` |

**Özellikler**

- 25 · `public override string Name`

**Alanlar**

- 27 · `private readonly int channelLength`
- 28 · `private readonly int averageLength`
- 29 · `private readonly int signalLength`
- 30 · `private readonly double overboughtLevel1`
- 31 · `private readonly double overboughtLevel2`
- 32 · `private readonly double oversoldLevel1`
- 33 · `private readonly double oversoldLevel2`
- 35 · `private readonly double karAlFiyatSeviyesi`
- 36 · `private readonly double zararKesFiyatSeviyesi`
- 37 · `private readonly double karAlYuzdesi`
- 38 · `private readonly double zararKesYuzdesi`
- 40 · `private double[]? wt1`
- 41 · `private double[]? wt2`
- 42 · `private double[]? histogram`

<a id="cs154"></a>
## StrategyConfigLoader.cs

refProje, satırları StrategyName|Version|DisplayName biçiminde okur. Sonraki alanlar parametre adı, türü ve değerini taşır. AppConfigApplier, ad ve sürümle yapılandırmayı seçer ve GetParameterValues sonucunu strateji kaydına iletir. [AppConfigApplier.cs](../../../../AlgoTrade/src/AlgoTrade.Core/AppConfig/AppConfigApplier.cs#L266) ve [AlgoTrader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/AlgoTrader.cs#L552) bu akışı gösterir.

AlgoTradeWithGPT karşılığı StrategyConfig.json ve AppConfigLoader içindeki ProfileFile sınıfıdır. StrategyConfig.Id betiği, StrategyConfig.Version aynı betiğin Versions listesindeki parametre kaydını seçer. Betikteki Version özelliği seçimi etkilemez. refProje inputs/configs/StrategyConfig.txt içinde SimpleSuperTrendStrategy için v1–v7 ve v100 bulunur. Pozisyon tutarı ve yüzdesi için refProje çıkış indeksleri 4 ve 5, AlgoTradeWithGPT karşılıkları 5 ve 6 olur.

[src/AlgoTrade.Core/Trading/Strategies/StrategyConfigLoader.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyConfigLoader.cs) · 239 kaynak satırı

<a id="cs154-11"></a>
### ParameterInfo

`AlgoTrade.Core.Trading.Strategies` · `public class ParameterInfo` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyConfigLoader.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 17 | `public` | `ParameterInfo()` |
| 19 | `public` | `ParameterInfo(string name, string type, object defaultValue)` |
| 30 | `public static object` | `ParseValue(string type, string value)` |

**Özellikler**

- 13 · `public string Name`
- 14 · `public string Type`
- 15 · `public object DefaultValue`

<a id="cs154-46"></a>
### StrategyConfiguration

`AlgoTrade.Core.Trading.Strategies` · `public class StrategyConfiguration` · [L46](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyConfigLoader.cs#L46)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 54 | `public` | `StrategyConfiguration()` |
| 56 | `public` | `StrategyConfiguration(string strategyName, string version, string displayName = "")` |
| 67 | `public Dictionary<string, object>` | `GetParameterValues()` |
| 88 | `public string` | `GetParametersDisplayString()` |

**Özellikler**

- 48 · `public string StrategyName`
- 49 · `public string Version`
- 51 · `public string DisplayName`
- 52 · `public Dictionary<string, ParameterInfo> Parameters`

<a id="cs154-99"></a>
### StrategyConfigLoader

`AlgoTrade.Core.Trading.Strategies` · `public class StrategyConfigLoader` · [L99](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyConfigLoader.cs#L99)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 104 | `public` | `StrategyConfigLoader(string configFilePath)` |
| 112 | `public void` | `LoadFromFile()` |
| 149 | `private StrategyConfiguration` | `ParseConfigurationLine(string line)` |
| 191 | `public List<StrategyConfiguration>` | `GetAllConfigurations()` |
| 199 | `public List<string>` | `GetUniqueStrategyNames()` |
| 211 | `public List<string>` | `GetVersionsForStrategy(string strategyName)` |
| 222 | `public StrategyConfiguration?` | `GetConfiguration(string strategyName, string version)` |
| 232 | `public StrategyConfiguration?` | `GetFirstConfigurationForStrategy(string strategyName)` |

**Alanlar**

- 101 · `private readonly string _configFilePath`
- 102 · `private List<StrategyConfiguration> _configurations`

<a id="cs155"></a>
## StrategyRegistry.cs

refProje kayıt sırasında derlenmiş BaseStrategy türevlerini bulur. Oluşturma sırasında statik Create metodunu, ardından parametrelerle eşleşen kurucuyu dener. AlgoTrader ve TimeframeScanner bu kayıtları kullanır. AlgoTradeWithGPT içinde katalogdaki File doğrudan CSX betiğine gider. StrategyManager derlediği betiği tekrar kullanır ve her trader için ayrı strateji nesnesi üretir. Dosyaları bulmak için ek bir assembly taraması gerekmez.

[src/AlgoTrade.Core/Trading/Strategies/StrategyRegistry.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyRegistry.cs) · 291 kaynak satırı

<a id="cs155-11"></a>
### StrategyRegistry

`AlgoTrade.Core.Trading.Strategies` · `public sealed class StrategyRegistry` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategies/StrategyRegistry.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 15 | `public` | `StrategyRegistry()` |
| 20 | `public void` | `AutoRegister(Assembly? assembly = null)` |
| 33 | `public IReadOnlyCollection<string>` | `GetStrategyNames()` |
| 38 | `public IStrategy` | `CreateStrategy( List<StockData> data, IndicatorManager indicators, LogManager? logger, string? strategyName = null, Dictionary<string, object>? parameters = null)` |
| 79 | `private static void` | `Log(LogManager? logger, string message)` |
| 90 | `private static bool` | `TryCreateViaStaticFactory( Type strategyType, List<StockData> data, IndicatorManager indicators, Dictionary<string, object> parameters, out IStrategy strategy)` |
| 127 | `private static IStrategy` | `CreateFromBestMatchingConstructor( Type strategyType, List<StockData> data, IndicatorManager indicators, Dictionary<string, object> parameters)` |
| 211 | `private static object` | `ConvertToTargetType(object value, Type targetType)` |
| 267 | `private static object` | `ConvertJsonElement(JsonElement element, Type targetType)` |

**Alanlar**

- 13 · `private readonly Dictionary<string, Type> _strategyTypes`

<a id="cs156"></a>
## BaseStrategy.cs

refProje içinde Initialize, Data ve Indicators atandıktan sonra IsInitialized değerini true yapar. Ardından LoadCommonSeries ve OnInit çağrılır. Reset bayrağı kapatır. SimpleMAStrategy.OnInit girişindeki kontrol, Initialize öncesinde veya Reset sonrasında doğrudan çağrıyı engeller. Bayrak OnInit işleminin başarıyla bittiğini göstermez. AlgoTradeWithGPT içinde StrategyBase.Init, korumalı OnInit başarıyla döndükten sonra IsInitialized değerini true yapar. Bu yüzden OnInit başında bayrak kontrolü yapılmaz.

refProje içinde ResolveRunContext çağrısını strateji yapar. Gün, hafta, ay ve SonYon bilgilerini her barda, periyot ve optimizasyon bilgisini koşumda bir kez çözer. AlgoTradeWithGPT içinde çağrıyı StrategyBase.Run yapar. Yön güncel pozisyondan gelir ve optimizasyon bayrağı eklenmemiştir.

[src/AlgoTrade.Core/Trading/Strategy/BaseStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategy/BaseStrategy.cs) · 402 kaynak satırı

<a id="cs156-14"></a>
### BaseStrategy

`AlgoTrade.Core.Trading.Strategy` · `public abstract class BaseStrategy : IStrategy` · [L14](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategy/BaseStrategy.cs#L14)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 113 | `private void` | `LoadCommonSeries()` |
| 153 | `protected void` | `ResolveRunContext(int currentIndex)` |
| 202 | `protected bool` | `IsFirstBarOfDay(int currentIndex)` |
| 216 | `protected bool` | `IsNthBarOfDay(int currentIndex, int n)` |
| 236 | `protected bool` | `IsLastBarOfDay(int currentIndex)` |
| 248 | `protected bool` | `IsFirstBarOfWeek(int currentIndex)` |
| 267 | `protected bool` | `IsFirstBarOfMonth(int currentIndex)` |
| 282 | `protected` | `BaseStrategy()` |
| 295 | `public void` | `Initialize(List<StockData> data, IndicatorManager indicators)` |
| 307 | `public virtual void` | `OnInit()` |
| 315 | `public abstract TradeSignals` | `OnStep(int currentIndex)` |
| 320 | `public virtual void` | `Reset()` |
| 328 | `public void` | `SetParameter(string key, object value)` |
| 336 | `public T` | `GetParameter(string key, T defaultValue = default)` |
| 347 | `public void` | `SetTrader(SingleTrader trader)` |
| 352 | `public void` | `SetLogger(LogManager? logger)` |
| 357 | `protected void` | `Log(string message)` |
| 368 | `protected void` | `LogWarning(string message)` |
| 383 | `public virtual Dictionary<string, double[]>?` | `GetPlotIndicators()` |
| 392 | `public virtual bool` | `IsValidParameterCombination()` |
| 394 | `public virtual void` | `Dispose()` |

**Özellikler**

- 18 · `public abstract string Name`
- 19 · `public Dictionary<string, object> Parameters`
- 22 · `protected List<StockData> Data`
- 25 · `protected IndicatorManager Indicators`
- 28 · `protected SingleTrader Trader`
- 31 · `protected bool IsInitialized`
- 32 · `protected LogManager? Logger`

**Alanlar**

- 41 · `protected int barCount`
- 42 · `protected double[]? openPrices`
- 43 · `protected double[]? highPrices`
- 44 · `protected double[]? lowPrices`
- 45 · `protected double[]? closePrices`
- 46 · `protected long[]? volumes`
- 47 · `protected long[]? lotSizes`
- 48 · `protected DateTime[]? dateTimes`
- 49 · `protected DateOnly[]? dates`
- 50 · `protected TimeOnly[]? times`
- 51 · `protected long[]? epochTimes`
- 55 · `protected bool runContextResolved`
- 56 · `protected int timeframeMinutes`
- 57 · `protected bool isOptimizationRun`
- 60 · `protected bool isOneMinute`
- 60 · `protected bool isFiveMinute`
- 60 · `protected bool isOneHour`
- 60 · `protected bool isFourHour`
- 60 · `protected bool isOneDay`
- 65 · `protected TimeOnly startTime`
- 66 · `protected TimeOnly stopTime`
- 67 · `protected DateOnly startDay`
- 68 · `protected DateOnly stopDay`
- 69 · `protected bool isTimeEnabled`
- 70 · `protected bool isDayEnabled`
- 71 · `protected TimeOnly triggerTime`
- 72 · `protected bool isTriggerTimeEnabled`
- 81 · `protected int buySignalModeIndex`
- 82 · `protected int sellSignalModeIndex`
- 83 · `protected int takeProfitExitModeIndex`
- 84 · `protected int stopLossExitModeIndex`
- 85 · `protected int flatModeIndex`
- 86 · `protected int skipModeIndex`
- 87 · `protected int ruleModeIndex`
- 95 · `protected bool buyModeEnabled`
- 96 · `protected bool sellModeEnabled`
- 97 · `protected bool takeProfitExitModeEnabled`
- 98 · `protected bool stopLossExitModeEnabled`
- 99 · `protected bool flatModeEnabled`
- 100 · `protected bool skipModeEnabled`
- 104 · `protected bool isFirstOfDay`
- 104 · `protected bool isLastOfDay`
- 104 · `protected bool isFirstOfWeek`
- 104 · `protected bool isFirstOfMonth`
- 105 · `protected string sonYon`
- 106 · `protected bool isSonYonA`
- 106 · `protected bool isSonYonS`
- 106 · `protected bool isSonYonF`

<a id="cs157"></a>
## IStrategy.cs

[src/AlgoTrade.Core/Trading/Strategy/IStrategy.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategy/IStrategy.cs) · 54 kaynak satırı

<a id="cs157-10"></a>
### IStrategy

`AlgoTrade.Core.Trading.Strategy` · `public interface IStrategy : IDisposable` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Strategy/IStrategy.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 25 | `void` | `OnInit()` |
| 31 | `TradeSignals` | `OnStep(int currentIndex)` |
| 36 | `void` | `Reset()` |
| 44 | `Dictionary<string, double[]>?` | `GetPlotIndicators()` |
| 51 | `bool` | `IsValidParameterCombination()` |

**Özellikler**

- 15 · `string Name`
- 20 · `Dictionary<string, object> Parameters`
