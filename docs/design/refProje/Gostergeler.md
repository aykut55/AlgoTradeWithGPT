# Gösterge hesapları ve sonuç tipleri — C# üye dizini

[Ana harita](README.md) · [Sınıf dizini](Siniflar.md) · [Python akışları](Python.md) · [Yapılandırma](Ayarlar.md)

Numaralar refProje kaynak satırlarıdır. İmzalarda gövde ve alan değerleri çıkarıldı. Türler dosya sırasıyla, üyeler tür içinde gruplanmıştır.

<a id="cs61"></a>
## IndicatorConfig.cs

[src/AlgoTrade.Core/Trading/Indicators/Base/IndicatorConfig.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/IndicatorConfig.cs) · 78 kaynak satırı

<a id="cs61-9"></a>
### IndicatorConfig

`AlgoTrade.Core.Trading.Indicators.Base` · `public class IndicatorConfig` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/IndicatorConfig.cs#L9)

**Özellikler**

- 14 · `public List<int> FibonacciPeriods`
- 22 · `public List<int> CommonPeriods`
- 30 · `public int CacheSize`
- 35 · `public bool EnableDebugLogging`
- 40 · `public bool EnablePerformanceTiming`
- 45 · `public int DefaultRSIPeriod`
- 50 · `public int DefaultMACDFastPeriod`
- 51 · `public int DefaultMACDSlowPeriod`
- 52 · `public int DefaultMACDSignalPeriod`
- 57 · `public int DefaultATRPeriod`
- 62 · `public int DefaultBBPeriod`
- 63 · `public double DefaultBBStdDev`
- 68 · `public int DefaultSuperTrendPeriod`
- 69 · `public double DefaultSuperTrendMultiplier`
- 74 · `public int DefaultMOSTPeriod`
- 75 · `public double DefaultMOSTPercent`

<a id="cs62"></a>
## MAMethod.cs

[src/AlgoTrade.Core/Trading/Indicators/Base/MAMethod.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/MAMethod.cs) · 240 kaynak satırı

<a id="cs62-9"></a>
### MAMethod

`AlgoTrade.Core.Trading.Indicators.Base` · `public enum MAMethod` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/MAMethod.cs#L9)

`SIMPLE` · `EMA` · `WMA` · `HULL` · `TRIANGULAR` · `VWMA` · `WILDER` · `SMMA` · `DEMA` · `TEMA` · `LSMA` · `KAMA` · `VIDYA` · `ZLEMA` · `T3` · `ALMA` · `JMA` · `FRAMA` · `MAMA` · `MCGINLEY` · `VAMA` · `DHULL` · `THULL` · `DZLEMA` · `TZLEMA` · `DSMMA` · `TSMMA` · `DSMA` · `TSMA` · `DWMA` · `TWMA` · `DVWMA` · `TVWMA` · `MEDIAN` · `GMA` · `ZSMA` · `TIME_SERIES` · `COVWMA` · `COVWEMA` · `FAMA` · `SRWMA` · `SWMA` · `EVWMA` · `REGMA` · `REMA` · `REPMA` · `RSIMA` · `ETMA` · `TREMA` · `TRSMA` · `THMA` · `ADEMA` · `EDMA` · `EDSMA` · `AHMA` · `EHMA` · `ALSMA` · `AARMA` · `MCMA` · `LEOMA` · `CMA` · `CORMA` · `AUTOL` · `XEMA` · `DSSMA` · `TSSMA`

<a id="cs62-161"></a>
### MAMethodExtensions

`AlgoTrade.Core.Trading.Indicators.Base` · `public static class MAMethodExtensions` · [L161](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/MAMethod.cs#L161)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 166 | `public static string` | `GetDisplayName(this MAMethod method)` |
| 189 | `public static bool` | `IsImplemented(this MAMethod method)` |

<a id="cs63"></a>
## PriceSource.cs

[src/AlgoTrade.Core/Trading/Indicators/Base/PriceSource.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/PriceSource.cs) · 26 kaynak satırı

<a id="cs63-6"></a>
### PriceSource

`AlgoTrade.Core.Trading.Indicators.Base` · `public enum PriceSource` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Base/PriceSource.cs#L6)

`Close` · `Open` · `High` · `Low` · `Median` · `Typical` · `Weighted` · `Average`

<a id="cs64"></a>
## IndicatorManager.cs

[src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.cs) · 297 kaynak satırı

<a id="cs64-37"></a>
### IndicatorManager

`AlgoTrade.Core.Trading.Indicators` · `public class IndicatorManager : MarketDataProvider, IDisposable` · [L37](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/IndicatorManager.cs#L37)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 91 | `public` | `IndicatorManager(IndicatorConfig? config = null)` |
| 101 | `public` | `IndicatorManager(List<StockData> data, IndicatorConfig? config = null)` |
| 142 | `public IndicatorManager` | `SetData(List<StockData> data)` |
| 156 | `public void` | `Reset()` |
| 171 | `public IReadOnlyDictionary<string, double[]>` | `GetCachedIndicators()` |
| 176 | `internal double[]` | `GetOrCalculate(string cacheKey, Func<double[]> calculator)` |
| 223 | `public Dictionary<string, int>` | `GetCacheStats()` |
| 236 | `public void` | `ClearCache()` |
| 256 | `public void` | `Dispose()` |
| 277 | `public override string` | `ToString()` |

**Özellikler**

- 52 · `public IndicatorConfig Config`
- 55 · `public int BarCount`
- 60 · `public MovingAverageCalculator MA`
- 63 · `public TrendIndicators Trend`
- 66 · `public MomentumIndicators Momentum`
- 69 · `public VolatilityIndicators Volatility`
- 72 · `public VolumeIndicators VolumeInd`
- 75 · `public PriceActionIndicators PriceAction`
- 78 · `public SupportResistanceIndicators SupportResistance`
- 81 · `public PriceUtils Utils`

**Alanlar**

- 41 · `private readonly IndicatorConfig _config`
- 42 · `private readonly LogManager? _logManager`
- 43 · `private readonly TimeManager? _timeManager`
- 44 · `private readonly Dictionary<string, double[]> _cache`
- 45 · `private bool _disposed`

<a id="cs65"></a>
## IndicatorTest.cs

[src/AlgoTrade.Core/Trading/Indicators/IndicatorTest.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/IndicatorTest.cs) · 463 kaynak satırı

<a id="cs65-19"></a>
### IndicatorTest

`AlgoTrade.Core.Trading.Indicators` · `public class IndicatorTest` · [L19](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/IndicatorTest.cs#L19)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 23 | `public` | `IndicatorTest()` |
| 31 | `public void` | `RunAllTests(List<StockData> data)` |
| 61 | `private void` | `Test_BasicSetup(List<StockData> data)` |
| 98 | `private void` | `Test_MovingAverages_Basic(List<StockData> data)` |
| 155 | `private void` | `Test_MovingAverages_Advanced(List<StockData> data)` |
| 195 | `private void` | `Test_MovingAverages_Bulk(List<StockData> data)` |
| 243 | `private void` | `Test_PriceUtils(List<StockData> data)` |
| 297 | `private void` | `Test_CachePerformance(List<StockData> data)` |
| 347 | `private void` | `Test_MomentumIndicators(List<StockData> data)` |
| 376 | `private void` | `Test_TrendIndicators(List<StockData> data)` |
| 406 | `public void` | `ShowRealWorldExamples(List<StockData> data)` |

**Alanlar**

- 21 · `private readonly LogManager _logManager`

<a id="cs66"></a>
## MomentumIndicators.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/MomentumIndicators.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/MomentumIndicators.cs) · 701 kaynak satırı

<a id="cs66-11"></a>
### MomentumIndicators

`AlgoTrade.Core.Trading.Indicators.Momentum` · `public class MomentumIndicators` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/MomentumIndicators.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 16 | `public` | `MomentumIndicators(IndicatorManager manager, IndicatorConfig config)` |
| 27 | `public RSIResult` | `RSI(double[] source, int period = 14)` |
| 123 | `public MACDResult` | `MACD(double[] source, int fastPeriod = 12, int slowPeriod = 26, int signalPeriod = 9)` |
| 169 | `public StochasticResult` | `Stochastic(int kPeriod = 14, int dPeriod = 3)` |
| 227 | `public double[]` | `CCI(int period = 20)` |
| 295 | `public double[]` | `WilliamsR(int period = 14)` |
| 352 | `public double[]` | `ROC(double[] source, int period = 12)` |
| 405 | `public OTTOResult` | `OTTO(int fastPeriod = 10, int slowPeriod = 25, double correctionConstant = 2.0)` |
| 484 | `public StochasticOTTResult` | `StochasticOTT(int kPeriod = 14, int smoothKPeriod = 500, int smoothDPeriod = 200, int ottPeriod = 2, double ottPercent = 1.4)` |
| 599 | `public WaveTrendResult` | `WaveTrend( int channelLength = 10, int averageLength = 21, int signalLength = 4, double overboughtLevel1 = 60.0, double overboughtLevel2 = 53.0, double oversoldLevel1 = -60.0, double oversoldLevel2 = -53.0)` |
| 659 | `private static double[]` | `EmaWithLeadingNaN(double[] source, int period)` |
| 679 | `private static double[]` | `SmaWithLeadingNaN(double[] source, int period)` |

**Alanlar**

- 13 · `private readonly IndicatorManager _manager`
- 14 · `private readonly IndicatorConfig _config`

<a id="cs67"></a>
## MACDResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/MACDResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/MACDResult.cs) · 65 kaynak satırı

<a id="cs67-6"></a>
### MACDResult

`AlgoTrade.Core.Trading.Indicators.Momentum.Results` · `public class MACDResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/MACDResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 47 | `public` | `MACDResult(double[] macd, double[] signal, double[] histogram, int fastPeriod, int slowPeriod, int signalPeriod)` |
| 60 | `public` | `MACDResult()` |

**Özellikler**

- 9 · `public double[] MACD`
- 12 · `public double[] Signal`
- 15 · `public double[] Histogram`
- 18 · `public int FastPeriod`
- 21 · `public int SlowPeriod`
- 24 · `public int SignalPeriod`
- 27 · `public double CurrentMACD`
- 30 · `public double CurrentSignal`
- 33 · `public double CurrentHistogram`
- 36 · `public bool IsBullish`
- 39 · `public bool IsBearish`
- 42 · `public int Length`

<a id="cs68"></a>
## OTTOResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/OTTOResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/OTTOResult.cs) · 68 kaynak satırı

<a id="cs68-6"></a>
### OTTOResult

`AlgoTrade.Core.Trading.Indicators.Momentum.Results` · `public class OTTOResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/OTTOResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 47 | `public` | `OTTOResult(double[] otto, double[] fastVIDYA, double[] slowVIDYA, int[] buySignals, int[] sellSignals, int fastPeriod, int slowPeriod, double correctionConstant)` |
| 63 | `public` | `OTTOResult()` |

**Özellikler**

- 9 · `public double[] OTTO`
- 12 · `public double[] FastVIDYA`
- 15 · `public double[] SlowVIDYA`
- 18 · `public int[] BuySignals`
- 21 · `public int[] SellSignals`
- 24 · `public int FastPeriod`
- 27 · `public int SlowPeriod`
- 30 · `public double CorrectionConstant`
- 33 · `public double Current`
- 36 · `public double CurrentFast`
- 39 · `public double CurrentSlow`
- 42 · `public int Length`

<a id="cs69"></a>
## RSIResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/RSIResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/RSIResult.cs) · 65 kaynak satırı

<a id="cs69-8"></a>
### RSIResult

`AlgoTrade.Core.Trading.Indicators.Momentum.Results` · `public class RSIResult` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/RSIResult.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 40 | `public` | `RSIResult(double[] values, int period)` |
| 60 | `public` | `RSIResult()` |

**Özellikler**

- 11 · `public double[] Values`
- 14 · `public bool[] Overbought`
- 17 · `public bool[] Oversold`
- 20 · `public int Period`
- 23 · `public double Current`
- 26 · `public bool IsOverbought`
- 29 · `public bool IsOversold`
- 35 · `public int Length`

<a id="cs70"></a>
## StochasticOTTResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/StochasticOTTResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/StochasticOTTResult.cs) · 82 kaynak satırı

<a id="cs70-6"></a>
### StochasticOTTResult

`AlgoTrade.Core.Trading.Indicators.Momentum.Results` · `public class StochasticOTTResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/StochasticOTTResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 50 | `public` | `StochasticOTTResult(double[] k, double[] d, double[] ott, double[] support, int kPeriod, int smoothKPeriod, int smoothDPeriod, int ottPeriod, double ottPercent)` |
| 67 | `public` | `StochasticOTTResult()` |
| 74 | `public void` | `Deconstruct(out double[] k, out double[] d, out double[] ott)` |

**Özellikler**

- 9 · `public double[] K`
- 12 · `public double[] D`
- 15 · `public double[] OTT`
- 18 · `public double[] Support`
- 21 · `public int KPeriod`
- 24 · `public int SmoothKPeriod`
- 27 · `public int SmoothDPeriod`
- 30 · `public int OTTPeriod`
- 33 · `public double OTTPercent`
- 36 · `public double CurrentK`
- 39 · `public double CurrentD`
- 42 · `public double CurrentOTT`
- 45 · `public int Length`

<a id="cs71"></a>
## StochasticResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/StochasticResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/StochasticResult.cs) · 63 kaynak satırı

<a id="cs71-6"></a>
### StochasticResult

`AlgoTrade.Core.Trading.Indicators.Momentum.Results` · `public class StochasticResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/StochasticResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `StochasticResult(double[] k, double[] d, int kPeriod, int dPeriod)` |
| 49 | `public` | `StochasticResult()` |
| 56 | `public void` | `Deconstruct(out double[] k, out double[] d)` |

**Özellikler**

- 9 · `public double[] K`
- 12 · `public double[] D`
- 15 · `public int KPeriod`
- 18 · `public int DPeriod`
- 21 · `public double CurrentK`
- 24 · `public double CurrentD`
- 27 · `public bool IsOverbought`
- 30 · `public bool IsOversold`
- 33 · `public int Length`

<a id="cs72"></a>
## WaveTrendResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/WaveTrendResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/WaveTrendResult.cs) · 54 kaynak satırı

<a id="cs72-7"></a>
### WaveTrendResult

`AlgoTrade.Core.Trading.Indicators.Momentum.Results` · `public class WaveTrendResult` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Momentum/Results/WaveTrendResult.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 30 | `public` | `WaveTrendResult( double[] wt1, double[] wt2, double[] histogram, bool[] crossUp, bool[] crossDown, int channelLength, int averageLength, int signalLength, double overboughtLevel1, double overboughtLevel2, double oversoldLevel1, double oversoldLevel2)` |
| 51 | `public` | `WaveTrendResult()` |

**Özellikler**

- 9 · `public double[] WT1`
- 10 · `public double[] WT2`
- 11 · `public double[] Histogram`
- 12 · `public bool[] CrossUp`
- 13 · `public bool[] CrossDown`
- 15 · `public int ChannelLength`
- 16 · `public int AverageLength`
- 17 · `public int SignalLength`
- 18 · `public double OverboughtLevel1`
- 19 · `public double OverboughtLevel2`
- 20 · `public double OversoldLevel1`
- 21 · `public double OversoldLevel2`
- 23 · `public int Length`
- 24 · `public double CurrentWT1`
- 25 · `public double CurrentWT2`
- 26 · `public double CurrentHistogram`
- 27 · `public bool IsCrossUp`
- 28 · `public bool IsCrossDown`

<a id="cs73"></a>
## MovingAverageCalculator.Advanced.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Advanced.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Advanced.cs) · 284 kaynak satırı

<a id="cs73-8"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L8](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Advanced.cs#L8)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 15 | `public double[]` | `KAMA(double[] source, int period, int fastPeriod = 2, int slowPeriod = 30)` |
| 59 | `public double[]` | `VIDYA(double[] source, int period)` |
| 104 | `public double[]` | `ZLEMA(double[] source, int period)` |
| 132 | `public double[]` | `T3(double[] source, int period, double vFactor = 0.7)` |
| 166 | `public double[]` | `ALMA(double[] source, int period, double sigma = 6.0, double offset = 0.85)` |
| 216 | `public double[]` | `JMA(double[] source, int period, double phase = 0, double power = 2)` |
| 258 | `public double[][]` | `CalculateBulk(double[] source, Base.MAMethod method, int[] periods)` |
| 271 | `public double[][]` | `CalculateBulk(double[] source, Base.MAMethod[] methods, int period)` |

<a id="cs74"></a>
## MovingAverageCalculator.Advanced2.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Advanced2.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Advanced2.cs) · 236 kaynak satırı

<a id="cs74-9"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Advanced2.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public double[]` | `COVWMA(double[] source, int period)` |
| 97 | `public double[]` | `COVWEMA(double[] source, int period)` |
| 144 | `public double[]` | `FAMA(double[] source, int period)` |
| 189 | `public double[]` | `TIME_SERIES(double[] source, int period)` |

<a id="cs75"></a>
## MovingAverageCalculator.Compound.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Compound.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Compound.cs) · 159 kaynak satırı

<a id="cs75-10"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Compound.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public double[]` | `DSMA(double[] source, int period)` |
| 27 | `public double[]` | `DWMA(double[] source, int period)` |
| 36 | `public double[]` | `DVWMA(double[] source, int period)` |
| 46 | `public double[]` | `DHULL(double[] source, int period)` |
| 56 | `public double[]` | `DZLEMA(double[] source, int period)` |
| 66 | `public double[]` | `DSMMA(double[] source, int period)` |
| 75 | `public double[]` | `DSSMA(double[] source, int period)` |
| 88 | `public double[]` | `TSMA(double[] source, int period)` |
| 98 | `public double[]` | `TWMA(double[] source, int period)` |
| 108 | `public double[]` | `TVWMA(double[] source, int period)` |
| 119 | `public double[]` | `THULL(double[] source, int period)` |
| 130 | `public double[]` | `TZLEMA(double[] source, int period)` |
| 141 | `public double[]` | `TSMMA(double[] source, int period)` |
| 151 | `public double[]` | `TSSMA(double[] source, int period)` |

<a id="cs76"></a>
## MovingAverageCalculator.Exotic.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Exotic.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Exotic.cs) · 568 kaynak satırı

<a id="cs76-9"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Exotic.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public double[]` | `FRAMA(double[] source, int period)` |
| 92 | `public double[]` | `MAMA(double[] source, double fastLimit = 0.5, double slowLimit = 0.05)` |
| 135 | `public double[]` | `MCGINLEY(double[] source, int period)` |
| 170 | `public double[]` | `VAMA(double[] source, int period)` |
| 213 | `public double[]` | `ADEMA(double[] source, int period)` |
| 241 | `public double[]` | `EDMA(double[] source, int period)` |
| 275 | `public double[]` | `EDSMA(double[] source, int period)` |
| 310 | `public double[]` | `AHMA(double[] source, int period)` |
| 320 | `public double[]` | `EHMA(double[] source, int period)` |
| 345 | `public double[]` | `ALSMA(double[] source, int period)` |
| 402 | `public double[]` | `AARMA(double[] source, int period)` |
| 411 | `public double[]` | `MCMA(double[] source, int period)` |
| 420 | `public double[]` | `LEOMA(double[] source, int period)` |
| 442 | `public double[]` | `CMA(double[] source, int period)` |
| 473 | `public double[]` | `CORMA(double[] source, int period)` |
| 521 | `public double[]` | `AUTOL(double[] source, int period)` |
| 531 | `public double[]` | `XEMA(double[] source, int period)` |

<a id="cs77"></a>
## MovingAverageCalculator.Specialized.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Specialized.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Specialized.cs) · 377 kaynak satırı

<a id="cs77-9"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L9](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Specialized.cs#L9)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public double[]` | `SRWMA(double[] source, int period)` |
| 66 | `public double[]` | `SWMA(double[] source, int period)` |
| 114 | `public double[]` | `EVWMA(double[] source, int period)` |
| 167 | `public double[]` | `REGMA(double[] source, int period, double lambda = 0.1)` |
| 205 | `public double[]` | `REMA(double[] source, int period)` |
| 239 | `public double[]` | `REPMA(double[] source, int period)` |
| 278 | `public double[]` | `RSIMA(double[] source, int period, int rsiPeriod = 14)` |
| 338 | `public double[]` | `ETMA(double[] source, int period)` |
| 349 | `public double[]` | `TREMA(double[] source, int period)` |
| 360 | `public double[]` | `TRSMA(double[] source, int period)` |
| 369 | `public double[]` | `THMA(double[] source, int period)` |

<a id="cs78"></a>
## MovingAverageCalculator.Statistical.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Statistical.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Statistical.cs) · 146 kaynak satırı

<a id="cs78-10"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.Statistical.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 18 | `public double[]` | `MEDIAN(double[] source, int period)` |
| 65 | `public double[]` | `GMA(double[] source, int period)` |
| 115 | `public double[]` | `ZSMA(double[] source, int period)` |

<a id="cs79"></a>
## MovingAverageCalculator.cs

[src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.cs) · 474 kaynak satırı

<a id="cs79-11"></a>
### MovingAverageCalculator

`AlgoTrade.Core.Trading.Indicators.MovingAverages` · `public partial class MovingAverageCalculator` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/MovingAverages/MovingAverageCalculator.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 16 | `public` | `MovingAverageCalculator(IndicatorManager manager, IndicatorConfig config)` |
| 31 | `public double[]` | `Calculate(double[] source, MAMethod method, int period)` |
| 132 | `public double[]` | `SMA(double[] source, int period)` |
| 163 | `public double[]` | `EMA(double[] source, int period)` |
| 211 | `public double[]` | `WMA(double[] source, int period)` |
| 244 | `public double[]` | `HullMA(double[] source, int period)` |
| 275 | `public double[]` | `DEMA(double[] source, int period)` |
| 296 | `public double[]` | `TEMA(double[] source, int period)` |
| 317 | `public double[]` | `VWMA(double[] source, int period)` |
| 354 | `public double[]` | `LSMA(double[] source, int period)` |
| 400 | `public double[]` | `Triangular(double[] source, int period)` |
| 410 | `public double[]` | `Wilder(double[] source, int period)` |
| 446 | `public double[]` | `SMMA(double[] source, int period)` |
| 455 | `private static int` | `GetHashCode(double[] array)` |

**Alanlar**

- 13 · `private readonly IndicatorManager _manager`
- 14 · `private readonly IndicatorConfig _config`

<a id="cs80"></a>
## PriceActionIndicators.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/PriceActionIndicators.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/PriceActionIndicators.cs) · 408 kaynak satırı

<a id="cs80-11"></a>
### PriceActionIndicators

`AlgoTrade.Core.Trading.Indicators.PriceAction` · `public class PriceActionIndicators` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/PriceActionIndicators.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 16 | `public` | `PriceActionIndicators(IndicatorManager manager, IndicatorConfig config)` |
| 31 | `public HigherHighLowerLowResult` | `HigherHighLowerLow()` |
| 83 | `public SwingPointsResult` | `SwingPoints(int leftBars = 5, int rightBars = 5)` |
| 148 | `public ZigZagResult` | `ZigZag(double deviation = 5.0)` |
| 272 | `public FractalsResult` | `Fractals()` |
| 323 | `public HHVLLVResult` | `HHVLLV(double[] source, int period = 20)` |
| 343 | `public double[]` | `HHV(double[] source, int period = 20)` |
| 355 | `public double[]` | `LLV(double[] source, int period = 20)` |
| 372 | `public HeikinAshiResult` | `HeikinAshi()` |

**Alanlar**

- 13 · `private readonly IndicatorManager _manager`
- 14 · `private readonly IndicatorConfig _config`

<a id="cs81"></a>
## FractalsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/FractalsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/FractalsResult.cs) · 49 kaynak satırı

<a id="cs81-6"></a>
### FractalsResult

`AlgoTrade.Core.Trading.Indicators.PriceAction.Results` · `public class FractalsResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/FractalsResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 26 | `public` | `FractalsResult(bool[] fractalHighs, bool[] fractalLows)` |
| 35 | `public` | `FractalsResult()` |
| 42 | `public void` | `Deconstruct(out bool[] fractalHighs, out bool[] fractalLows)` |

**Özellikler**

- 9 · `public bool[] FractalHighs`
- 12 · `public bool[] FractalLows`
- 15 · `public bool CurrentFractalHigh`
- 18 · `public bool CurrentFractalLow`
- 21 · `public int Length`

<a id="cs82"></a>
## HHVLLVResult.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HHVLLVResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HHVLLVResult.cs) · 54 kaynak satırı

<a id="cs82-7"></a>
### HHVLLVResult

`AlgoTrade.Core.Trading.Indicators.PriceAction.Results` · `public class HHVLLVResult` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HHVLLVResult.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 30 | `public` | `HHVLLVResult(double[] hhv, double[] llv, int period)` |
| 40 | `public` | `HHVLLVResult()` |
| 47 | `public void` | `Deconstruct(out double[] hhv, out double[] llv)` |

**Özellikler**

- 10 · `public double[] HHV`
- 13 · `public double[] LLV`
- 16 · `public int Period`
- 19 · `public double CurrentHHV`
- 22 · `public double CurrentLLV`
- 25 · `public int Length`

<a id="cs83"></a>
## HeikinAshiResult.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HeikinAshiResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HeikinAshiResult.cs) · 65 kaynak satırı

<a id="cs83-6"></a>
### HeikinAshiResult

`AlgoTrade.Core.Trading.Indicators.PriceAction.Results` · `public class HeikinAshiResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HeikinAshiResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `HeikinAshiResult(double[] open, double[] high, double[] low, double[] close)` |
| 49 | `public` | `HeikinAshiResult()` |
| 56 | `public void` | `Deconstruct(out double[] open, out double[] high, out double[] low, out double[] close)` |

**Özellikler**

- 9 · `public double[] Open`
- 12 · `public double[] High`
- 15 · `public double[] Low`
- 18 · `public double[] Close`
- 21 · `public double CurrentOpen`
- 24 · `public double CurrentHigh`
- 27 · `public double CurrentLow`
- 30 · `public double CurrentClose`
- 33 · `public int Length`

<a id="cs84"></a>
## HigherHighLowerLowResult.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HigherHighLowerLowResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HigherHighLowerLowResult.cs) · 71 kaynak satırı

<a id="cs84-6"></a>
### HigherHighLowerLowResult

`AlgoTrade.Core.Trading.Indicators.PriceAction.Results` · `public class HigherHighLowerLowResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/HigherHighLowerLowResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 44 | `public` | `HigherHighLowerLowResult(bool[] higherHigh, bool[] lowerHigh, bool[] higherLow, bool[] lowerLow)` |
| 55 | `public` | `HigherHighLowerLowResult()` |
| 62 | `public void` | `Deconstruct(out bool[] higherHigh, out bool[] lowerHigh, out bool[] higherLow, out bool[] lowerLow)` |

**Özellikler**

- 9 · `public bool[] HigherHigh`
- 12 · `public bool[] LowerHigh`
- 15 · `public bool[] HigherLow`
- 18 · `public bool[] LowerLow`
- 21 · `public bool CurrentHigherHigh`
- 24 · `public bool CurrentLowerHigh`
- 27 · `public bool CurrentHigherLow`
- 30 · `public bool CurrentLowerLow`
- 33 · `public bool IsUptrend`
- 36 · `public bool IsDowntrend`
- 39 · `public int Length`

<a id="cs85"></a>
## SwingPointsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/SwingPointsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/SwingPointsResult.cs) · 57 kaynak satırı

<a id="cs85-6"></a>
### SwingPointsResult

`AlgoTrade.Core.Trading.Indicators.PriceAction.Results` · `public class SwingPointsResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/SwingPointsResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 32 | `public` | `SwingPointsResult(bool[] swingHighs, bool[] swingLows, int leftBars, int rightBars)` |
| 43 | `public` | `SwingPointsResult()` |
| 50 | `public void` | `Deconstruct(out bool[] swingHighs, out bool[] swingLows)` |

**Özellikler**

- 9 · `public bool[] SwingHighs`
- 12 · `public bool[] SwingLows`
- 15 · `public int LeftBars`
- 18 · `public int RightBars`
- 21 · `public bool CurrentSwingHigh`
- 24 · `public bool CurrentSwingLow`
- 27 · `public int Length`

<a id="cs86"></a>
## ZigZagResult.cs

[src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/ZigZagResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/ZigZagResult.cs) · 59 kaynak satırı

<a id="cs86-6"></a>
### ZigZagResult

`AlgoTrade.Core.Trading.Indicators.PriceAction.Results` · `public class ZigZagResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/PriceAction/Results/ZigZagResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 35 | `public` | `ZigZagResult(double[] zigzag, int[] pivots, double deviation)` |
| 45 | `public` | `ZigZagResult()` |
| 52 | `public void` | `Deconstruct(out double[] zigzag, out int[] pivots)` |

**Özellikler**

- 9 · `public double[] ZigZag`
- 12 · `public int[] Pivots`
- 15 · `public double Deviation`
- 18 · `public double CurrentZigZag`
- 21 · `public int CurrentPivot`
- 24 · `public bool IsCurrentPivotHigh`
- 27 · `public bool IsCurrentPivotLow`
- 30 · `public int Length`

<a id="cs87"></a>
## CPRPivotPointsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/CPRPivotPointsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/CPRPivotPointsResult.cs) · 118 kaynak satırı

<a id="cs87-7"></a>
### CPRPivotPointsResult

`AlgoTrade.Core.Trading.Indicators.SupportResistance.Results` · `public class CPRPivotPointsResult` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/CPRPivotPointsResult.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 75 | `public` | `CPRPivotPointsResult(double[] pivot, double[] tc, double[] bc, double[] r1, double[] r2, double[] r3, double[] s1, double[] s2, double[] s3, double[] cprWidth)` |
| 95 | `public` | `CPRPivotPointsResult()` |
| 102 | `public void` | `Deconstruct(out double[] pivot, out double[] tc, out double[] bc, out double[] r1, out double[] r2, out double[] r3, out double[] s1, out double[] s2, out double[] s3)` |

**Özellikler**

- 10 · `public double[] Pivot`
- 13 · `public double[] TC`
- 16 · `public double[] BC`
- 19 · `public double[] R1`
- 22 · `public double[] R2`
- 25 · `public double[] R3`
- 28 · `public double[] S1`
- 31 · `public double[] S2`
- 34 · `public double[] S3`
- 37 · `public double[] CPRWidth`
- 40 · `public double CurrentPivot`
- 43 · `public double CurrentTC`
- 46 · `public double CurrentBC`
- 49 · `public double CurrentR1`
- 52 · `public double CurrentR2`
- 55 · `public double CurrentR3`
- 58 · `public double CurrentS1`
- 61 · `public double CurrentS2`
- 64 · `public double CurrentS3`
- 67 · `public double CurrentCPRWidth`
- 70 · `public int Length`

<a id="cs88"></a>
## CamarillaPivotPointsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/CamarillaPivotPointsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/CamarillaPivotPointsResult.cs) · 108 kaynak satırı

<a id="cs88-7"></a>
### CamarillaPivotPointsResult

`AlgoTrade.Core.Trading.Indicators.SupportResistance.Results` · `public class CamarillaPivotPointsResult` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/CamarillaPivotPointsResult.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 69 | `public` | `CamarillaPivotPointsResult(double[] pivot, double[] r1, double[] r2, double[] r3, double[] r4, double[] s1, double[] s2, double[] s3, double[] s4)` |
| 86 | `public` | `CamarillaPivotPointsResult()` |
| 93 | `public void` | `Deconstruct(out double[] pivot, out double[] r1, out double[] r2, out double[] r3, out double[] r4, out double[] s1, out double[] s2, out double[] s3, out double[] s4)` |

**Özellikler**

- 10 · `public double[] Pivot`
- 13 · `public double[] R1`
- 16 · `public double[] R2`
- 19 · `public double[] R3`
- 22 · `public double[] R4`
- 25 · `public double[] S1`
- 28 · `public double[] S2`
- 31 · `public double[] S3`
- 34 · `public double[] S4`
- 37 · `public double CurrentPivot`
- 40 · `public double CurrentR1`
- 43 · `public double CurrentR2`
- 46 · `public double CurrentR3`
- 49 · `public double CurrentR4`
- 52 · `public double CurrentS1`
- 55 · `public double CurrentS2`
- 58 · `public double CurrentS3`
- 61 · `public double CurrentS4`
- 64 · `public int Length`

<a id="cs89"></a>
## ExtendedPivotPointsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/ExtendedPivotPointsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/ExtendedPivotPointsResult.cs) · 126 kaynak satırı

<a id="cs89-7"></a>
### ExtendedPivotPointsResult

`AlgoTrade.Core.Trading.Indicators.SupportResistance.Results` · `public class ExtendedPivotPointsResult` · [L7](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/ExtendedPivotPointsResult.cs#L7)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 81 | `public` | `ExtendedPivotPointsResult(double[] pivot, double[] r1, double[] r2, double[] r3, double[] r4, double[] r5, double[] s1, double[] s2, double[] s3, double[] s4, double[] s5)` |
| 101 | `public` | `ExtendedPivotPointsResult()` |
| 108 | `public void` | `Deconstruct(out double[] pivot, out double[] r1, out double[] r2, out double[] r3, out double[] r4, out double[] r5, out double[] s1, out double[] s2, out double[] s3, out double[] s4, out double[] s5)` |

**Özellikler**

- 10 · `public double[] Pivot`
- 13 · `public double[] R1`
- 16 · `public double[] R2`
- 19 · `public double[] R3`
- 22 · `public double[] R4`
- 25 · `public double[] R5`
- 28 · `public double[] S1`
- 31 · `public double[] S2`
- 34 · `public double[] S3`
- 37 · `public double[] S4`
- 40 · `public double[] S5`
- 43 · `public double CurrentPivot`
- 46 · `public double CurrentR1`
- 49 · `public double CurrentR2`
- 52 · `public double CurrentR3`
- 55 · `public double CurrentR4`
- 58 · `public double CurrentR5`
- 61 · `public double CurrentS1`
- 64 · `public double CurrentS2`
- 67 · `public double CurrentS3`
- 70 · `public double CurrentS4`
- 73 · `public double CurrentS5`
- 76 · `public int Length`

<a id="cs90"></a>
## FibonacciRetracementAutoResult.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/FibonacciRetracementAutoResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/FibonacciRetracementAutoResult.cs) · 95 kaynak satırı

<a id="cs90-6"></a>
### FibonacciRetracementAutoResult

`AlgoTrade.Core.Trading.Indicators.SupportResistance.Results` · `public class FibonacciRetracementAutoResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/FibonacciRetracementAutoResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 59 | `public` | `FibonacciRetracementAutoResult(double[] level_0, double[] level_236, double[] level_382, double[] level_50, double[] level_618, double[] level_786, double[] level_100, int period)` |
| 75 | `public` | `FibonacciRetracementAutoResult()` |
| 82 | `public void` | `Deconstruct(out double[] level_0, out double[] level_236, out double[] level_382, out double[] level_50, out double[] level_618, out double[] level_786, out double[] level_100)` |

**Özellikler**

- 9 · `public double[] Level_0`
- 12 · `public double[] Level_236`
- 15 · `public double[] Level_382`
- 18 · `public double[] Level_50`
- 21 · `public double[] Level_618`
- 24 · `public double[] Level_786`
- 27 · `public double[] Level_100`
- 30 · `public int Period`
- 33 · `public double CurrentLevel_0`
- 36 · `public double CurrentLevel_236`
- 39 · `public double CurrentLevel_382`
- 42 · `public double CurrentLevel_50`
- 45 · `public double CurrentLevel_618`
- 48 · `public double CurrentLevel_786`
- 51 · `public double CurrentLevel_100`
- 54 · `public int Length`

<a id="cs91"></a>
## FibonacciRetracementResult.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/FibonacciRetracementResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/FibonacciRetracementResult.cs) · 83 kaynak satırı

<a id="cs91-6"></a>
### FibonacciRetracementResult

`AlgoTrade.Core.Trading.Indicators.SupportResistance.Results` · `public class FibonacciRetracementResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/FibonacciRetracementResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 44 | `public` | `FibonacciRetracementResult(double level_0, double level_236, double level_382, double level_50, double level_618, double level_786, double level_100, double high, double low, bool isUptrend)` |
| 63 | `public` | `FibonacciRetracementResult()` |
| 70 | `public void` | `Deconstruct(out double level_0, out double level_236, out double level_382, out double level_50, out double level_618, out double level_786, out double level_100)` |

**Özellikler**

- 9 · `public double Level_0`
- 12 · `public double Level_236`
- 15 · `public double Level_382`
- 18 · `public double Level_50`
- 21 · `public double Level_618`
- 24 · `public double Level_786`
- 27 · `public double Level_100`
- 30 · `public bool IsUptrend`
- 33 · `public double High`
- 36 · `public double Low`
- 39 · `public double Range`

<a id="cs92"></a>
## PivotPointsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/PivotPointsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/PivotPointsResult.cs) · 91 kaynak satırı

<a id="cs92-6"></a>
### PivotPointsResult

`AlgoTrade.Core.Trading.Indicators.SupportResistance.Results` · `public class PivotPointsResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/Results/PivotPointsResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 56 | `public` | `PivotPointsResult(double[] pivot, double[] r1, double[] r2, double[] r3, double[] s1, double[] s2, double[] s3)` |
| 71 | `public` | `PivotPointsResult()` |
| 78 | `public void` | `Deconstruct(out double[] pivot, out double[] r1, out double[] r2, out double[] r3, out double[] s1, out double[] s2, out double[] s3)` |

**Özellikler**

- 9 · `public double[] Pivot`
- 12 · `public double[] R1`
- 15 · `public double[] R2`
- 18 · `public double[] R3`
- 21 · `public double[] S1`
- 24 · `public double[] S2`
- 27 · `public double[] S3`
- 30 · `public double CurrentPivot`
- 33 · `public double CurrentR1`
- 36 · `public double CurrentR2`
- 39 · `public double CurrentR3`
- 42 · `public double CurrentS1`
- 45 · `public double CurrentS2`
- 48 · `public double CurrentS3`
- 51 · `public int Length`

<a id="cs93"></a>
## SupportResistanceIndicators.cs

[src/AlgoTrade.Core/Trading/Indicators/SupportResistance/SupportResistanceIndicators.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/SupportResistanceIndicators.cs) · 846 kaynak satırı

<a id="cs93-12"></a>
### SupportResistanceIndicators

`AlgoTrade.Core.Trading.Indicators.SupportResistance` · `public class SupportResistanceIndicators` · [L12](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/SupportResistance/SupportResistanceIndicators.cs#L12)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 17 | `public` | `SupportResistanceIndicators(IndicatorManager manager, IndicatorConfig config)` |
| 33 | `public FibonacciRetracementResult` | `FibonacciRetracement(double high, double low, bool isUptrend = true)` |
| 80 | `public FibonacciRetracementAutoResult` | `FibonacciRetracementAuto(int period = 100)` |
| 176 | `public PivotPointsResult` | `ClassicPivotPoints(bool useDaily = true)` |
| 234 | `private void` | `CalculatePivotLevels(double high, double low, double close, out double pivot, out double r1, out double r2, out double r3, out double s1, out double s2, out double s3)` |
| 266 | `public PivotPointsResult` | `FibonacciPivotPoints(bool useDaily = true)` |
| 329 | `public PivotPointsResult` | `WoodiePivotPoints(bool useDaily = true)` |
| 390 | `public PivotPointsResult` | `DeMarkPivotPoints(bool useDaily = true)` |
| 453 | `public PivotPointsResult` | `FloorPivotPoints(bool useDaily = true)` |
| 473 | `public CamarillaPivotPointsResult` | `CamarillaPivotPoints(bool useDaily = true)` |
| 536 | `public CPRPivotPointsResult` | `CPRPivotPoints(bool useDaily = true)` |
| 601 | `public ExtendedPivotPointsResult` | `ClassicExtendedPivotPoints(bool useDaily = true)` |
| 673 | `public PivotPointsResult` | `FibonacciExtensionPivotPoints(bool useDaily = true)` |
| 727 | `public PivotPointsResult` | `TraditionalFloorPivotPoints(bool useDaily = true)` |
| 740 | `public PivotPointsResult` | `AlternativeClassicPivotPoints(bool useDaily = true)` |
| 804 | `public ExtendedPivotPointsResult` | `MidPivotPoints(bool useDaily = true)` |

**Alanlar**

- 14 · `private readonly IndicatorManager _manager`
- 15 · `private readonly IndicatorConfig _config`

<a id="cs94"></a>
## ADXResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/ADXResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/ADXResult.cs) · 73 kaynak satırı

<a id="cs94-6"></a>
### ADXResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class ADXResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/ADXResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 47 | `public` | `ADXResult(double[] adx, double[] plusDI, double[] minusDI, int period)` |
| 58 | `public` | `ADXResult()` |
| 65 | `public void` | `Deconstruct(out double[] adx, out double[] plusDI, out double[] minusDI)` |

**Özellikler**

- 9 · `public double[] ADX`
- 12 · `public double[] PlusDI`
- 15 · `public double[] MinusDI`
- 18 · `public int Period`
- 21 · `public double CurrentADX`
- 24 · `public double CurrentPlusDI`
- 27 · `public double CurrentMinusDI`
- 30 · `public bool IsStrongTrend`
- 33 · `public bool IsWeakTrend`
- 36 · `public bool IsUptrend`
- 39 · `public bool IsDowntrend`
- 42 · `public int Length`

<a id="cs95"></a>
## AlphaTrendResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/AlphaTrendResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/AlphaTrendResult.cs) · 45 kaynak satırı

<a id="cs95-6"></a>
### AlphaTrendResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class AlphaTrendResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/AlphaTrendResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 29 | `public` | `AlphaTrendResult(double[] alphaTrend, int atrPeriod, double coefficient, int momentumPeriod)` |
| 40 | `public` | `AlphaTrendResult()` |

**Özellikler**

- 9 · `public double[] AlphaTrend`
- 12 · `public int AtrPeriod`
- 15 · `public double Coefficient`
- 18 · `public int MomentumPeriod`
- 21 · `public double Current`
- 24 · `public int Length`

<a id="cs96"></a>
## AroonResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/AroonResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/AroonResult.cs) · 62 kaynak satırı

<a id="cs96-6"></a>
### AroonResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class AroonResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/AroonResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `AroonResult(double[] aroonUp, double[] aroonDown, int period)` |
| 48 | `public` | `AroonResult()` |
| 55 | `public void` | `Deconstruct(out double[] aroonUp, out double[] aroonDown)` |

**Özellikler**

- 9 · `public double[] AroonUp`
- 12 · `public double[] AroonDown`
- 15 · `public int Period`
- 18 · `public double CurrentAroonUp`
- 21 · `public double CurrentAroonDown`
- 24 · `public bool IsStrongUptrend`
- 27 · `public bool IsStrongDowntrend`
- 30 · `public bool IsConsolidating`
- 33 · `public int Length`

<a id="cs97"></a>
## HOTTLOTTResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/HOTTLOTTResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/HOTTLOTTResult.cs) · 65 kaynak satırı

<a id="cs97-6"></a>
### HOTTLOTTResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class HOTTLOTTResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/HOTTLOTTResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `HOTTLOTTResult(double[] hott, double[] lott, double[] hottMA, double[] lottMA, int period, double percent)` |
| 51 | `public` | `HOTTLOTTResult()` |
| 58 | `public void` | `Deconstruct(out double[] hott, out double[] lott)` |

**Özellikler**

- 9 · `public double[] HOTT`
- 12 · `public double[] LOTT`
- 15 · `public double[] HOTTMA`
- 18 · `public double[] LOTTMA`
- 21 · `public int Period`
- 24 · `public double Percent`
- 27 · `public double CurrentHOTT`
- 30 · `public double CurrentLOTT`
- 33 · `public int Length`

<a id="cs98"></a>
## IchimokuResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/IchimokuResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/IchimokuResult.cs) · 96 kaynak satırı

<a id="cs98-6"></a>
### IchimokuResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class IchimokuResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/IchimokuResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 62 | `public` | `IchimokuResult(double[] tenkan, double[] kijun, double[] senkouA, double[] senkouB, double[] chikou, int tenkanPeriod, int kijunPeriod, int senkouPeriod, int displacement)` |
| 79 | `public` | `IchimokuResult()` |
| 86 | `public void` | `Deconstruct(out double[] tenkan, out double[] kijun, out double[] senkouA, out double[] senkouB, out double[] chikou)` |

**Özellikler**

- 9 · `public double[] Tenkan`
- 12 · `public double[] Kijun`
- 15 · `public double[] SenkouA`
- 18 · `public double[] SenkouB`
- 21 · `public double[] Chikou`
- 24 · `public int TenkanPeriod`
- 27 · `public int KijunPeriod`
- 30 · `public int SenkouPeriod`
- 33 · `public int Displacement`
- 36 · `public double CurrentTenkan`
- 39 · `public double CurrentKijun`
- 42 · `public double CurrentSenkouA`
- 45 · `public double CurrentSenkouB`
- 48 · `public double CurrentChikou`
- 51 · `public bool IsBullishCloud`
- 54 · `public bool IsBearishCloud`
- 57 · `public int Length`

<a id="cs99"></a>
## MOSTResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/MOSTResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/MOSTResult.cs) · 57 kaynak satırı

<a id="cs99-6"></a>
### MOSTResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class MOSTResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/MOSTResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 32 | `public` | `MOSTResult(double[] most, double[] exmov, int period, double percent)` |
| 43 | `public` | `MOSTResult()` |
| 50 | `public void` | `Deconstruct(out double[] most, out double[] exmov)` |

**Özellikler**

- 9 · `public double[] MOST`
- 12 · `public double[] ExMov`
- 15 · `public int Period`
- 18 · `public double Percent`
- 21 · `public double CurrentMOST`
- 24 · `public double CurrentExMov`
- 27 · `public int Length`

<a id="cs100"></a>
## MavilimWResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/MavilimWResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/MavilimWResult.cs) · 57 kaynak satırı

<a id="cs100-6"></a>
### MavilimWResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class MavilimWResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/MavilimWResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 32 | `public` | `MavilimWResult(double[] mavilimW, double[] trendline, int param1, int param2)` |
| 43 | `public` | `MavilimWResult()` |
| 50 | `public void` | `Deconstruct(out double[] mavilimW, out double[] trendline)` |

**Özellikler**

- 9 · `public double[] MavilimW`
- 12 · `public double[] Trendline`
- 15 · `public int Param1`
- 18 · `public int Param2`
- 21 · `public double Current`
- 24 · `public double CurrentTrendline`
- 27 · `public int Length`

<a id="cs101"></a>
## OTTResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/OTTResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/OTTResult.cs) · 65 kaynak satırı

<a id="cs101-6"></a>
### OTTResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class OTTResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/OTTResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `OTTResult(double[] ott, double[] ma, double[] support, int period, double percent)` |
| 50 | `public` | `OTTResult()` |
| 57 | `public void` | `Deconstruct(out double[] ott, out double[] ma, out double[] support)` |

**Özellikler**

- 9 · `public double[] OTT`
- 12 · `public double[] MA`
- 15 · `public double[] Support`
- 18 · `public int Period`
- 21 · `public double Percent`
- 24 · `public double CurrentOTT`
- 27 · `public double CurrentMA`
- 30 · `public double CurrentSupport`
- 33 · `public int Length`

<a id="cs102"></a>
## PMaxResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/PMaxResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/PMaxResult.cs) · 65 kaynak satırı

<a id="cs102-6"></a>
### PMaxResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class PMaxResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/PMaxResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 47 | `public` | `PMaxResult(double[] pmax, double[] pmaxMA, int[] direction, int atrPeriod, double multiplier, int maPeriod)` |
| 60 | `public` | `PMaxResult()` |

**Özellikler**

- 9 · `public double[] PMax`
- 12 · `public double[] PMaxMA`
- 15 · `public int[] Direction`
- 18 · `public int AtrPeriod`
- 21 · `public double Multiplier`
- 24 · `public int MAPeriod`
- 27 · `public double Current`
- 30 · `public double CurrentMA`
- 33 · `public int CurrentDirection`
- 36 · `public bool IsBullish`
- 39 · `public bool IsBearish`
- 42 · `public int Length`

<a id="cs103"></a>
## PTTResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/PTTResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/PTTResult.cs) · 65 kaynak satırı

<a id="cs103-6"></a>
### PTTResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class PTTResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/PTTResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `PTTResult(double[] upper, double[] lower, int fasterPeriod, int period, int maPeriod, int slowerPeriod)` |
| 51 | `public` | `PTTResult()` |
| 58 | `public void` | `Deconstruct(out double[] upper, out double[] lower)` |

**Özellikler**

- 9 · `public double[] Upper`
- 12 · `public double[] Lower`
- 15 · `public int FasterPeriod`
- 18 · `public int Period`
- 21 · `public int MAPeriod`
- 24 · `public int SlowerPeriod`
- 27 · `public double CurrentUpper`
- 30 · `public double CurrentLower`
- 33 · `public int Length`

<a id="cs104"></a>
## ParabolicSARResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/ParabolicSARResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/ParabolicSARResult.cs) · 63 kaynak satırı

<a id="cs104-6"></a>
### ParabolicSARResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class ParabolicSARResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/ParabolicSARResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `ParabolicSARResult(double[] sar, bool[] trend, double step, double max)` |
| 49 | `public` | `ParabolicSARResult()` |
| 56 | `public void` | `Deconstruct(out double[] sar, out bool[] trend)` |

**Özellikler**

- 9 · `public double[] SAR`
- 12 · `public bool[] Trend`
- 15 · `public double Step`
- 18 · `public double Max`
- 21 · `public double CurrentSAR`
- 24 · `public bool CurrentTrend`
- 27 · `public bool IsUptrend`
- 30 · `public bool IsDowntrend`
- 33 · `public int Length`

<a id="cs105"></a>
## SuperTrendResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/SuperTrendResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/SuperTrendResult.cs) · 30 kaynak satırı

<a id="cs105-6"></a>
### SuperTrendResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class SuperTrendResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/SuperTrendResult.cs#L6)

**Özellikler**

- 9 · `public double[] SuperTrend`
- 12 · `public int[] Direction`
- 15 · `public double Current`
- 18 · `public int CurrentDirection`
- 21 · `public bool IsBullish`
- 24 · `public bool IsBearish`
- 27 · `public int Length`

<a id="cs106"></a>
## VortexResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/Results/VortexResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/VortexResult.cs) · 59 kaynak satırı

<a id="cs106-6"></a>
### VortexResult

`AlgoTrade.Core.Trading.Indicators.Trend.Results` · `public class VortexResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/Results/VortexResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 35 | `public` | `VortexResult(double[] viPlus, double[] viMinus, int period)` |
| 45 | `public` | `VortexResult()` |
| 52 | `public void` | `Deconstruct(out double[] viPlus, out double[] viMinus)` |

**Özellikler**

- 9 · `public double[] VIPlus`
- 12 · `public double[] VIMinus`
- 15 · `public int Period`
- 18 · `public double CurrentVIPlus`
- 21 · `public double CurrentVIMinus`
- 24 · `public bool IsUptrend`
- 27 · `public bool IsDowntrend`
- 30 · `public int Length`

<a id="cs107"></a>
## TrendIndicators.cs

[src/AlgoTrade.Core/Trading/Indicators/Trend/TrendIndicators.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/TrendIndicators.cs) · 1404 kaynak satırı

<a id="cs107-11"></a>
### TrendIndicators

`AlgoTrade.Core.Trading.Indicators.Trend` · `public class TrendIndicators` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Trend/TrendIndicators.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 16 | `public` | `TrendIndicators(IndicatorManager manager, IndicatorConfig config)` |
| 36 | `public SuperTrendResult` | `SuperTrend(int period = 10, double multiplier = 3.0)` |
| 139 | `private double[]` | `CalculateEMA(double[] source, int period)` |
| 172 | `public MOSTResult` | `MOSTLegacy(int period = 21, double percent = 1.0)` |
| 255 | `public MOSTResult` | `MOST(int period = 21, double percent = 1.0, MAMethod maMethod = MAMethod.EMA, PriceSource source = PriceSource.Close)` |
| 315 | `public double[]` | `ResolvePriceSource(PriceSource source)` |
| 353 | `public double[]` | `ADX(int period = 14)` |
| 364 | `public ADXResult` | `ADXWithDI(int period = 14)` |
| 493 | `public ParabolicSARResult` | `ParabolicSAR(double step = 0.02, double max = 0.2)` |
| 612 | `public AroonResult` | `Aroon(int period = 25)` |
| 690 | `public VortexResult` | `Vortex(int period = 14)` |
| 799 | `public IchimokuResult` | `Ichimoku(int tenkanPeriod = 9, int kijunPeriod = 26, int senkouPeriod = 52, int displacement = 26)` |
| 918 | `public AlphaTrendResult` | `AlphaTrend(int atrPeriod = 14, double coefficient = 1.0, int momentumPeriod = 14, bool useMFI = true)` |
| 1011 | `public OTTResult` | `OTT(int period = 2, double percent = 1.4, Base.MAMethod maMethod = Base.MAMethod.VIDYA, PriceSource source = PriceSource.Close)` |
| 1096 | `public PTTResult` | `PTT(int fasterPeriod = 5, int period = 5, int maPeriod = 2, int slowerPeriod = 10, double stdDev = 2.0)` |
| 1153 | `public HOTTLOTTResult` | `HOTTLOTT(int period = 2, double percent = 1.4, Base.MAMethod maMethod = Base.MAMethod.VIDYA)` |
| 1269 | `public PMaxResult` | `PMax(int atrPeriod = 10, double multiplier = 3.0, int maPeriod = 10, Base.MAMethod maMethod = Base.MAMethod.EMA)` |
| 1355 | `public MavilimWResult` | `MavilimW(int param1 = 3, int param2 = 5)` |

**Alanlar**

- 13 · `private readonly IndicatorManager _manager`
- 14 · `private readonly IndicatorConfig _config`

<a id="cs108"></a>
## PriceUtils.cs

[src/AlgoTrade.Core/Trading/Indicators/Utils/PriceUtils.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Utils/PriceUtils.cs) · 408 kaynak satırı

<a id="cs108-10"></a>
### PriceUtils

`AlgoTrade.Core.Trading.Indicators.Utils` · `public class PriceUtils` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Utils/PriceUtils.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 15 | `public` | `PriceUtils(bool enableLogging = false)` |
| 30 | `public double[]` | `HHV(double[] source, int period)` |
| 67 | `public double[]` | `LLV(double[] source, int period)` |
| 107 | `public double[]` | `HY(double[] source, double[] hhv)` |
| 135 | `public double[]` | `LY(double[] source, double[] llv)` |
| 161 | `public double[]` | `HHLL(double[] hhv, double[] llv)` |
| 184 | `public double[]` | `Sum(double[] source, int period)` |
| 221 | `public double[]` | `StdDev(double[] source, int period)` |
| 270 | `public double[]` | `Mean(double[] source, int period)` |
| 295 | `public double[]` | `Variance(double[] source, int period)` |
| 333 | `public double[]` | `TrueRange(double[] high, double[] low, double[] close)` |
| 363 | `public double[]` | `Diff(double[] source)` |
| 384 | `public double[]` | `PercentChange(double[] source)` |

**Alanlar**

- 12 · `private readonly LogManager? _logManager`
- 13 · `private readonly bool _enableLogging`

<a id="cs109"></a>
## BollingerBandsResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/BollingerBandsResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/BollingerBandsResult.cs) · 69 kaynak satırı

<a id="cs109-6"></a>
### BollingerBandsResult

`AlgoTrade.Core.Trading.Indicators.Volatility.Results` · `public class BollingerBandsResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/BollingerBandsResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 50 | `public` | `BollingerBandsResult(double[] upper, double[] middle, double[] lower, double[] bandwidth, double[] percentB, int period, double stdDevMultiplier)` |
| 64 | `public` | `BollingerBandsResult()` |

**Özellikler**

- 9 · `public double[] Upper`
- 12 · `public double[] Middle`
- 15 · `public double[] Lower`
- 18 · `public double[] Bandwidth`
- 21 · `public double[] PercentB`
- 24 · `public int Period`
- 27 · `public double StdDevMultiplier`
- 30 · `public double CurrentUpper`
- 33 · `public double CurrentMiddle`
- 36 · `public double CurrentLower`
- 39 · `public double CurrentBandwidth`
- 42 · `public double CurrentPercentB`
- 45 · `public int Length`

<a id="cs110"></a>
## DonchianChannelResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/DonchianChannelResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/DonchianChannelResult.cs) · 61 kaynak satırı

<a id="cs110-6"></a>
### DonchianChannelResult

`AlgoTrade.Core.Trading.Indicators.Volatility.Results` · `public class DonchianChannelResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/DonchianChannelResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 35 | `public` | `DonchianChannelResult(double[] upper, double[] middle, double[] lower, int period)` |
| 46 | `public` | `DonchianChannelResult()` |
| 53 | `public void` | `Deconstruct(out double[] upper, out double[] middle, out double[] lower)` |

**Özellikler**

- 9 · `public double[] Upper`
- 12 · `public double[] Middle`
- 15 · `public double[] Lower`
- 18 · `public int Period`
- 21 · `public double CurrentUpper`
- 24 · `public double CurrentMiddle`
- 27 · `public double CurrentLower`
- 30 · `public int Length`

<a id="cs111"></a>
## KeltnerChannelResult.cs

[src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/KeltnerChannelResult.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/KeltnerChannelResult.cs) · 65 kaynak satırı

<a id="cs111-6"></a>
### KeltnerChannelResult

`AlgoTrade.Core.Trading.Indicators.Volatility.Results` · `public class KeltnerChannelResult` · [L6](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/Results/KeltnerChannelResult.cs#L6)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 38 | `public` | `KeltnerChannelResult(double[] upper, double[] middle, double[] lower, int period, double multiplier)` |
| 50 | `public` | `KeltnerChannelResult()` |
| 57 | `public void` | `Deconstruct(out double[] upper, out double[] middle, out double[] lower)` |

**Özellikler**

- 9 · `public double[] Upper`
- 12 · `public double[] Middle`
- 15 · `public double[] Lower`
- 18 · `public int Period`
- 21 · `public double Multiplier`
- 24 · `public double CurrentUpper`
- 27 · `public double CurrentMiddle`
- 30 · `public double CurrentLower`
- 33 · `public int Length`

<a id="cs112"></a>
## VolatilityIndicators.cs

[src/AlgoTrade.Core/Trading/Indicators/Volatility/VolatilityIndicators.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/VolatilityIndicators.cs) · 190 kaynak satırı

<a id="cs112-11"></a>
### VolatilityIndicators

`AlgoTrade.Core.Trading.Indicators.Volatility` · `public class VolatilityIndicators` · [L11](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volatility/VolatilityIndicators.cs#L11)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 16 | `public` | `VolatilityIndicators(IndicatorManager manager, IndicatorConfig config)` |
| 28 | `public double[]` | `ATR(int period = 14)` |
| 55 | `public BollingerBandsResult` | `BollingerBands(double[] source, int period = 20, double stdDevMultiplier = 2.0)` |
| 110 | `public KeltnerChannelResult` | `KeltnerChannel(int period = 20, double multiplier = 2.0)` |
| 156 | `public DonchianChannelResult` | `DonchianChannel(int period = 20)` |

**Alanlar**

- 13 · `private readonly IndicatorManager _manager`
- 14 · `private readonly IndicatorConfig _config`

<a id="cs113"></a>
## VolumeIndicators.cs

[src/AlgoTrade.Core/Trading/Indicators/Volume/VolumeIndicators.cs](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volume/VolumeIndicators.cs) · 276 kaynak satırı

<a id="cs113-10"></a>
### VolumeIndicators

`AlgoTrade.Core.Trading.Indicators.Volume` · `public class VolumeIndicators` · [L10](../../../../AlgoTrade/src/AlgoTrade.Core/Trading/Indicators/Volume/VolumeIndicators.cs#L10)

| Satır | Erişim ve dönüş | Kurucu veya metot |
|---|---|---|
| 15 | `public` | `VolumeIndicators(IndicatorManager manager, IndicatorConfig config)` |
| 27 | `public double[]` | `OBV()` |
| 73 | `public double[]` | `VWAP()` |
| 120 | `public double[]` | `MFI(int period = 14)` |
| 202 | `public double[]` | `CMF(int period = 20)` |

**Alanlar**

- 12 · `private readonly IndicatorManager _manager`
- 13 · `private readonly IndicatorConfig _config`
