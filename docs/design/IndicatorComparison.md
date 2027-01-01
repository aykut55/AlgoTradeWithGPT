# Gösterge karşılaştırması

1 Ocak 2027 · [Sürümler, kaynak revizyonları ve testler](ExternalIndicators.md) · [Yerleşik girişler ve çıktılar](IndicatorParameters.md)

**†** yalnızca kaynak taramasında bulundu. **‡** yalnızca paket taramasında bulundu. İşaretsiz harici adlar iki taramada da bulundu. **—** seçilen API içinde karşılık bulunamadı. Bu işaretler başka bir API ile hesaplamanın mümkün olup olmadığını belirlemez.

Tablo ad ve bilinen kısaltma eşleşmelerini gösterir. Formül, varsayılan periyot, başlangıç barı ve sonuç serileri farklı olabilir. Dört pakette yalnızca EMA ve SMA için son 64 bar ortak örnek üzerinde kontrol edildi. IndicatorManager değiştirilmedi.

| Sağlayıcı | Yerel katalog / paket | Kaynak | Tarama ölçütü |
|---|---:|---:|---|
| AlgoTrade | 132 | — | IndicatorRegistry.Catalog, grup ve ad |
| QuanTAlib | 50 | 436 | Calc sunan somut tipler ve lib altında klasörle eşleşen ana hesap dosyaları, feeds hariç |
| OoplesFinance | 775 | 831 | StockData döndüren Calculate… metotları, tabloda Calculate öneki atlandı |
| Stock Indicators | 85 | 85 | IReadOnlyList döndüren To… metotları, dört genel dönüştürücü ve To öneki hariç |
| TaLibStandard | 189 | 250 | TAMath sonuç metotları ve yalnız kaynakta taranan 61 Candle klasörü. Candles paketi kurulu değil |

Aşırı yüklemeler bir kez sayıldı. Araç fonksiyonları da dahildir. Sağlayıcıların sayım birimleri farklıdır. Örneğin iki ayrı grupta sunulan HHV tek satırda görünür. Kaynak taraması dosya ve imza tabanlıdır. Harici paketlerin tamamı IndicatorManager üzerinden çağrılamaz.

## Yerleşik hesaplar

| AlgoTrade | QuanTAlib | OoplesFinance | Stock Indicators | TaLibStandard |
|---|---|---|---|---|
| MA.AARMA | — | — | — | — |
| MA.ADEMA | — | — | — | — |
| MA.AHMA | — | — | — | — |
| MA.ALMA | Alma | ArnaudLegouxMovingAverage | Alma | Alma |
| MA.ALSMA | — | — | — | — |
| MA.AUTOL | — | — | — | — |
| MA.CMA | Cma † | — | — | — |
| MA.CORMA | — | — | — | — |
| MA.COVWEMA | — | — | — | — |
| MA.COVWMA | — | — | — | — |
| MA.DEMA | Dema | DoubleExponentialMovingAverage | Dema | Dema |
| MA.DHULL | — | — | — | — |
| MA.DSMA | Dsma | — | — | — |
| MA.DSMMA | — | — | — | — |
| MA.DSSMA | — | — | — | — |
| MA.DVWMA | — | — | — | — |
| MA.DWMA | Dwma | — | — | — |
| MA.DZLEMA | — | — | — | — |
| MA.EDMA | — | — | — | — |
| MA.EDSMA | — | — | — | — |
| MA.EHMA | — | — | — | — |
| MA.EMA | Ema | ExponentialMovingAverage | Ema | Ema |
| MA.ETMA | — | — | — | — |
| MA.EVWMA | Evwma † | — | — | — |
| MA.FAMA | — | — | — | — |
| MA.FRAMA | Frama | — | — | Frama |
| MA.GMA | Gma ‡ | — | — | — |
| MA.HullMA | Hma | HullMovingAverage | Hma | Hma |
| MA.JMA | Jma | JurikMovingAverage | — | — |
| MA.KAMA | Kama | KaufmanAdaptiveMovingAverage | Kama | Kama |
| MA.LEOMA | — | — | — | — |
| MA.LSMA | Lsma † | LeastSquaresMovingAverage | — | — |
| MA.MAMA | Mama | EhlersMotherOfAdaptiveMovingAverages | Mama | Mama |
| MA.MCGINLEY | Mgdi | McGinleyDynamicIndicator | — | Mcgd |
| MA.MCMA | — | — | — | — |
| MA.MEDIAN | Median | — | — | Median |
| MA.REGMA | — | — | — | — |
| MA.REMA | Rema | — | — | — |
| MA.REPMA | — | — | — | — |
| MA.RSIMA | — | — | — | — |
| MA.SMA | Sma | SimpleMovingAverage | Sma | Sma |
| MA.SMMA | Smma ‡ | — | Smma | — |
| MA.SRWMA | — | — | — | — |
| MA.SWMA | Swma † | — | — | — |
| MA.T3 | T3 | TillsonT3MovingAverage | T3 | T3 |
| MA.TEMA | Tema | TripleExponentialMovingAverage | Tema | Tema |
| MA.THMA | — | — | — | — |
| MA.THULL | — | — | — | — |
| MA.TIME_SERIES | — | — | — | — |
| MA.TREMA | — | — | — | — |
| MA.Triangular | Trima | TriangularMovingAverage | — | Trima |
| MA.TRSMA | — | — | — | — |
| MA.TSMA | — | — | — | — |
| MA.TSMMA | — | — | — | — |
| MA.TSSMA | — | — | — | — |
| MA.TVWMA | — | — | — | — |
| MA.TWMA | — | — | — | — |
| MA.TZLEMA | — | — | — | — |
| MA.VAMA | Vama † | — | — | — |
| MA.VIDYA | Vidya | VariableIndexDynamicAverage | — | Vidya |
| MA.VWMA | Vwma † | VolumeWeightedMovingAverage | Vwma | Vwma |
| MA.Wilder | Rma | WellesWilderMovingAverage | — | Rma |
| MA.WMA | Wma | WeightedMovingAverage | Wma | Wma |
| MA.XEMA | — | — | — | — |
| MA.ZLEMA | Zlema | ZeroLagExponentialMovingAverage | — | Zlema |
| MA.ZSMA | — | — | — | — |
| Momentum.CCI | Cci † | CommodityChannelIndex | Cci | Cci |
| Momentum.MACD | Macd † | MovingAverageConvergenceDivergence | Macd | Macd |
| Momentum.OTTO | — | — | — | — |
| Momentum.ROC | Roc † | RateOfChange | Roc | Roc |
| Momentum.RSI | Rsi † | RelativeStrengthIndex | Rsi | Rsi |
| Momentum.Stochastic | Stoch † | StochasticOscillator | Stoch | Stoch |
| Momentum.StochasticOTT | — | — | — | — |
| Momentum.WaveTrend | — | — | — | WaveTrend |
| Momentum.WilliamsR | Willr † | WilliamsR | WilliamsR | WillR |
| PriceAction.Fractals | Fractals † | WilliamsFractals | Fractal | Fractal |
| PriceAction.HeikinAshi | Ha † | — | HeikinAshi | Ha |
| PriceAction.HHV, Utils.HHV | Highest † | — | — | — |
| PriceAction.HHVLLV | — | — | — | — |
| PriceAction.HigherHighLowerLow | — | — | — | — |
| PriceAction.LLV, Utils.LLV | Lowest † | — | — | — |
| PriceAction.SwingPoints | — | — | — | — |
| PriceAction.ZigZag | — | ZigZag † | ZigZag | ZigZag |
| SupportResistance.AlternativeClassicPivotPoints | — | — | — | — |
| SupportResistance.CamarillaPivotPoints | Pivotcam † | CamarillaPivotPoints | — | — |
| SupportResistance.ClassicExtendedPivotPoints | — | — | — | — |
| SupportResistance.ClassicPivotPoints | — | — | — | — |
| SupportResistance.CPRPivotPoints | — | — | — | — |
| SupportResistance.DeMarkPivotPoints | Pivotdem † | DemarkPivotPoints | — | — |
| SupportResistance.FibonacciExtensionPivotPoints | — | — | — | — |
| SupportResistance.FibonacciPivotPoints | Pivotfib † | FibonacciPivotPoints | — | — |
| SupportResistance.FibonacciRetracement | — | — | — | — |
| SupportResistance.FibonacciRetracementAuto | — | — | — | — |
| SupportResistance.FloorPivotPoints | — | FloorPivotPoints | — | — |
| SupportResistance.MidPivotPoints | — | — | — | — |
| SupportResistance.TraditionalFloorPivotPoints | — | — | — | — |
| SupportResistance.WoodiePivotPoints | Pivotwood † | WoodiePivotPoints | — | — |
| Trend.ADX | Adx † | AverageDirectionalIndex | Adx | Adx |
| Trend.ADXWithDI | — | — | — | — |
| Trend.AlphaTrend | — | — | — | — |
| Trend.Aroon | Aroon † | — | Aroon | Aroon |
| Trend.HOTTLOTT | — | — | — | — |
| Trend.Ichimoku | Ichimoku † | IchimokuCloud | Ichimoku | Ichimoku |
| Trend.MavilimW | — | — | — | — |
| Trend.MOST | — | — | — | — |
| Trend.MOSTLegacy | — | — | — | — |
| Trend.OTT | — | OptimizedTrendTracker | — | — |
| Trend.ParabolicSAR | Sar † | ParabolicSAR | ParabolicSar | Sar |
| Trend.PMax | — | — | — | — |
| Trend.PTT | — | — | — | — |
| Trend.SuperTrend | Super † | SuperTrend | SuperTrend | Supertrend |
| Trend.Vortex | Vortex † | VortexIndicator | Vortex | Vortex |
| Utils.Diff | — | — | — | — |
| Utils.HHLL | — | — | — | — |
| Utils.HY | — | — | — | — |
| Utils.LY | — | — | — | — |
| Utils.Mean | — | — | — | — |
| Utils.PercentChange | — | — | — | — |
| Utils.StdDev | StdDev †, Stddev ‡ | StandardDevation | StdDev | StdDev |
| Utils.Sum | Sum † | — | — | Sum |
| Utils.TrueRange | Tr † | TrueRange † | Tr | TrueRange |
| Utils.Variance | Variance | Variance † | — | Variance |
| Volatility.ATR | Atr | AverageTrueRange | Atr | Atr |
| Volatility.BollingerBands | Bbands † | BollingerBands | BollingerBands | BollingerBands |
| Volatility.DonchianChannel | — | DonchianChannels | Donchian | Donchian |
| Volatility.KeltnerChannel | Kc † | KeltnerChannels | Keltner | Kc |
| VolumeInd.CMF | Cmf † | ChaikinMoneyFlow | Cmf | Cmf |
| VolumeInd.MFI | Mfi † | MoneyFlowIndex | Mfi | Mfi |
| VolumeInd.OBV | Obv † | OnBalanceVolume | Obv | Obv |
| VolumeInd.VWAP | Vwap † | VolumeWeightedAveragePrice | Vwap | Vwap |

## Harici katalogda kalan adlar

| AlgoTrade | QuanTAlib | OoplesFinance | Stock Indicators | TaLibStandard |
|---|---|---|---|---|
| — | — | 1LCLeastSquaresMovingAverage | — | — |
| — | — | 3HMA | — | — |
| — | — | 4MovingAverageConvergenceDivergence | — | — |
| — | — | 4PercentagePriceOscillator | — | — |
| — | Aberr † | — | — | — |
| — | — | AbsoluteStrengthIndex | — | — |
| — | — | AbsoluteStrengthMTFIndicator | — | — |
| — | Ac † | — | — | Ac |
| — | AccBands † | — | — | AccBands |
| — | Accel † | — | — | — |
| — | — | AcceleratorOscillator | — | — |
| — | — | AccumulativeSwingIndex | — | — |
| — | Acf † | — | — | — |
| — | — | — | — | Acos |
| — | Acp † | — | — | — |
| — | Ad † | — | — | Ad |
| — | — | AdaptiveAutonomousRecursiveMovingAverage | — | — |
| — | — | AdaptiveAutonomousRecursiveTrailingStop | — | — |
| — | — | AdaptiveErgodicCandlestickOscillator | — | — |
| — | — | AdaptiveExponentialMovingAverage | — | — |
| — | — | AdaptiveLeastSquares | — | — |
| — | — | AdaptiveMovingAverage | — | — |
| — | — | AdaptivePriceZoneIndicator | — | — |
| — | — | AdaptiveRelativeStrengthIndex | — | — |
| — | — | AdaptiveStochastic | — | — |
| — | — | AdaptiveTrailingStop | — | — |
| — | Add † | — | — | Add |
| — | Adf † | — | — | — |
| — | — | AccumulationDistributionLine | Adl | — |
| — | Adr † | — | — | Adr |
| — | Adxr † | — | — | Adxr |
| — | Adxvma † | — | — | — |
| — | Afirma | — | — | — |
| — | Agc † | — | — | — |
| — | Ahrens † | — | — | — |
| — | — | AhrensMovingAverage | — | — |
| — | ALaguerre † | — | — | — |
| — | Alligator † | — | Alligator | Alligator |
| — | — | AlligatorIndex | — | — |
| — | — | AlphaDecreasingExponentialMovingAverage | — | — |
| — | Amat † | — | — | — |
| — | Amfm † | — | — | — |
| — | — | AnchoredMomentum | — | — |
| — | Aobv † | — | — | — |
| — | apchannel † | — | — | — |
| — | — | ApirineSlowRelativeStrengthIndex | — | — |
| — | Apo † | AbsolutePriceOscillator | — | Apo |
| — | Apz † | — | — | — |
| — | — | AroonDown † | — | — |
| — | AroonOsc † | AroonOscillator | — | AroonOsc |
| — | — | AroonUp † | — | — |
| — | Asi † | — | — | Asi |
| — | — | — | — | Asin |
| — | — | AsymmetricalRelativeStrengthIndex | — | — |
| — | — | — | — | Atan |
| — | AtrBands † | — | — | — |
| — | — | AtrChannelWidth † | — | — |
| — | — | AtrFilteredExponentialMovingAverage | — | — |
| — | Atrn † | — | — | — |
| — | Atrstop † | — | AtrStop | — |
| — | — | AutoDispersionBands | — | — |
| — | — | AutoFilter | — | — |
| — | — | AutoLine | — | — |
| — | — | AutoLineWithDrift | — | — |
| — | — | AutonomousRecursiveMovingAverage | — | — |
| — | — | AverageAbsoluteErrorNormalization | — | — |
| — | — | AverageDayRange † | — | — |
| — | — | AverageMoneyFlowOscillator | — | — |
| — | — | AveragePrice | — | — |
| — | — | AverageTrueRangeChannel | — | — |
| — | — | AverageTrueRangeTrailingStops | — | — |
| — | — | — | — | AvgDev |
| — | Avgprice † | — | — | AvgPrice |
| — | Ao † | AwesomeOscillator | Awesome | Ao |
| — | — | BalanceOfPower | — | — |
| — | — | — | BarPart | — |
| — | BaxterKing † | — | — | — |
| — | — | BayesianOscillator | — | — |
| — | Bbb † | — | — | — |
| — | Bbi † | — | — | — |
| — | Bbs † | — | — | — |
| — | Bbw † | — | — | Bbw |
| — | Bbwn † | — | — | — |
| — | Bbwp † | — | — | — |
| — | — | BearPowerIndicator | — | — |
| — | — | BelkhayateTiming | — | — |
| — | Bessel † | — | — | — |
| — | Beta † | — | Beta | Beta |
| — | Betadist † | — | — | — |
| — | — | BetterVolumeIndicator | — | — |
| — | Bias † | — | — | — |
| — | Bilateral † | — | — | — |
| — | — | BilateralStochasticOscillator | — | — |
| — | Binomdist † | — | — | — |
| — | Blma † | — | — | — |
| — | — | BollingerBandsAvgTrueRange | — | — |
| — | — | BollingerBandsFibonacciRatios | — | — |
| — | — | BollingerBandsPercentB | — | — |
| — | — | BollingerBandsWidth | — | — |
| — | — | BollingerBandsWithAtrPct | — | — |
| — | Bop † | — | Bop | Bop |
| — | Bpf † | — | — | — |
| — | Brar † | — | — | — |
| — | — | BreakoutRelativeStrengthIndex | — | — |
| — | — | BryantAdaptiveMovingAverage | — | — |
| — | — | BuffAverage | — | — |
| — | — | BullPowerIndicator | — | — |
| — | Butter2 † | — | — | — |
| — | Butter3 † | — | — | — |
| — | Bwma † | — | — | — |
| — | BwMfi † | — | — | — |
| — | — | CalmarRatio | — | — |
| — | — | — | — | Candle2Crows † |
| — | — | — | — | Candle3BlackCrows † |
| — | — | — | — | Candle3Inside † |
| — | — | — | — | Candle3LineStrike † |
| — | — | — | — | Candle3Outside † |
| — | — | — | — | Candle3StarsInSouth † |
| — | — | — | — | Candle3WhiteSoldiers † |
| — | — | — | — | CandleAbandonedBaby † |
| — | — | — | — | CandleAdvanceBlock † |
| — | — | — | — | CandleBeltHold † |
| — | — | — | — | CandleBreakaway † |
| — | — | — | — | CandleClosingMarubozu † |
| — | — | — | — | CandleConcealBabySwallow † |
| — | — | — | — | CandleCounterAttack † |
| — | — | — | — | CandleDarkCloudCover † |
| — | — | — | — | CandleDoji † |
| — | — | — | — | CandleDojiStar † |
| — | — | — | — | CandleDragonflyDoji † |
| — | — | — | — | CandleEngulfing † |
| — | — | — | — | CandleEveningDojiStar † |
| — | — | — | — | CandleEveningStar † |
| — | — | — | — | CandleGapSideSideWhite † |
| — | — | — | — | CandleGravestoneDoji † |
| — | — | — | — | CandleHammer † |
| — | — | — | — | CandleHangingMan † |
| — | — | — | — | CandleHarami † |
| — | — | — | — | CandleHaramiCross † |
| — | — | — | — | CandleHighWave † |
| — | — | — | — | CandleHikkake † |
| — | — | — | — | CandleHikkakeMod † |
| — | — | — | — | CandleHomingPigeon † |
| — | — | — | — | CandleIdentical3Crows † |
| — | — | — | — | CandleInNeck † |
| — | — | — | — | CandleInvertedHammer † |
| — | — | — | — | CandleKicking † |
| — | — | — | — | CandleKickingByLength † |
| — | — | — | — | CandleLadderBottom † |
| — | — | — | — | CandleLongLeggedDoji † |
| — | — | — | — | CandleLongLine † |
| — | — | — | — | CandleMarubozu † |
| — | — | — | — | CandleMatchingLow † |
| — | — | — | — | CandleMatHold † |
| — | — | — | — | CandleMorningDojiStar † |
| — | — | — | — | CandleMorningStar † |
| — | — | — | — | CandleOnNeck † |
| — | — | — | — | CandlePiercing † |
| — | — | — | — | CandleRickshawMan † |
| — | — | — | — | CandleRiseFall3Methods † |
| — | — | — | — | CandleSeparatingLines † |
| — | — | — | — | CandleShootingStar † |
| — | — | — | — | CandleShortLine † |
| — | — | — | — | CandleSpinningTop † |
| — | — | — | — | CandleStalledPattern † |
| — | — | — | — | CandleStickSandwich † |
| — | — | — | — | CandleTakuri † |
| — | — | — | — | CandleTasukiGap † |
| — | — | — | — | CandleThrusting † |
| — | — | — | — | CandleTristar † |
| — | — | — | — | CandleUnique3River † |
| — | — | — | — | CandleUpsideGap2Crows † |
| — | — | — | — | CandleXSideGap3Methods † |
| — | Ccor † | — | — | — |
| — | — | CCTStochRSI | — | — |
| — | Ccv † | — | — | — |
| — | Ccyc † | — | — | — |
| — | — | — | — | Ce |
| — | — | — | — | Ceil |
| — | — | CenterOfLinearity | — | — |
| — | Cfb † | — | — | — |
| — | Cfitz † | — | — | — |
| — | Cfo † | — | — | — |
| — | Cg † | — | — | Cg |
| — | Adosc † | — | ChaikinOsc | AdOsc |
| — | — | ChaikinOscillator | — | — |
| — | — | ChaikinVolatility | — | — |
| — | — | ChandeCompositeMomentumIndex | — | — |
| — | — | ChandeForecastOscillator | — | — |
| — | — | ChandeIntradayMomentumIndex | — | — |
| — | — | ChandeKrollRSquaredIndex | — | — |
| — | Chandelier † | — | Chandelier | — |
| — | — | ChandelierExit | — | — |
| — | — | ChandeMomentumOscillatorAbsolute | — | — |
| — | — | ChandeMomentumOscillatorAbsoluteAverage | — | — |
| — | — | ChandeMomentumOscillatorAverage | — | — |
| — | — | ChandeMomentumOscillatorAverageDisparityIndex | — | — |
| — | — | ChandeMomentumOscillatorFilter | — | — |
| — | — | ChandeQuickStick | — | — |
| — | — | ChandeTrendScore | — | — |
| — | — | ChandeVolatilityIndexDynamicAverageIndicator | — | — |
| — | Change † | — | — | — |
| — | — | ChartmillValueIndicator | — | — |
| — | Cheby1 † | — | — | — |
| — | Cheby2 † | — | — | — |
| — | Chop † | — | Chop | Chop |
| — | — | ChoppinessIndex | — | — |
| — | — | — | — | ChopTr |
| — | — | ChopZone | — | — |
| — | — | — | — | Cksp |
| — | Ckstop † | — | — | — |
| — | — | ClosedFormDistanceVolatility | — | — |
| — | — | CloseToCloseVolatility † | — | — |
| — | Cmo † | ChandeMomentumOscillator | Cmo | Cmo |
| — | — | — | — | Cmou |
| — | — | CoefficientOfVariation † | — | — |
| — | Cointegration † | — | — | — |
| — | — | CommoditySelectionIndex | — | — |
| — | — | ComparePriceMomentumOscillator | — | — |
| — | — | CompoundRatioMovingAverage | — | — |
| — | — | ConditionalAccumulator | — | — |
| — | — | ConfluenceIndicator | — | — |
| — | — | ConnorsRelativeStrengthIndex | — | — |
| — | — | ConstanceBrownCompositeIndex | — | — |
| — | — | ContractHighLow | — | — |
| — | Conv † | — | — | — |
| — | Convexity † | — | — | — |
| — | Convolution ‡ | — | — | — |
| — | Coppock † | CoppockCurve | — | Coppock |
| — | Coral † | — | — | — |
| — | — | CoralTrendIndicator | — | — |
| — | — | CorrectedMovingAverage | — | — |
| — | Correl † | — | Correlation | Correl |
| — | — | — | — | Cos |
| — | — | — | — | Cosh |
| — | Covariance † | — | — | — |
| — | — | — | — | Cpr |
| — | Crma † | — | — | — |
| — | Crsi † | — | ConnorsRsi | Crsi |
| — | Cti † | — | — | Cti |
| — | — | CubedWeightedMovingAverage | — | — |
| — | — | — | — | CumSum |
| — | — | CumulativeSum † | — | — |
| — | — | CumulativeVolumeIndex † | — | — |
| — | Curvature ‡ | — | — | — |
| — | Cv † | — | — | — |
| — | Cvi † | — | — | Cvi |
| — | Cwt † | — | — | — |
| — | — | DailyAveragePriceDelta | — | — |
| — | — | DampedSineWaveWeightedFilter | — | — |
| — | — | DampingIndex | — | — |
| — | Dc † | — | — | — |
| — | Decay † | — | — | — |
| — | Decaychannel † | — | — | — |
| — | — | DecisionPointBreadthSwenlinTradingOscillator | — | — |
| — | — | DecisionPointPriceMomentumOscillator | — | — |
| — | Deco † | — | — | — |
| — | Decycler † | — | — | — |
| — | — | DeltaMovingAverage | — | — |
| — | Dem † | — | — | — |
| — | — | Dema2Lines | — | — |
| — | — | DemandIndex † | — | — |
| — | — | DemandOscillator | — | — |
| — | — | Demarker | — | — |
| — | — | DemarkPressureRatioV1 | — | — |
| — | — | DemarkPressureRatioV2 | — | — |
| — | — | DemarkRangeExpansionIndex | — | — |
| — | — | DemarkReversalPoints | — | — |
| — | — | DemarkSetupIndicator | — | — |
| — | — | DEnvelope | — | — |
| — | — | DerivativeOscillator | — | — |
| — | — | DetrendedSyntheticPrice | — | — |
| — | — | DidiIndex | — | — |
| — | — | DiNapoliMovingAverageConvergenceDivergence | — | — |
| — | — | DiNapoliPercentagePriceOscillator | — | — |
| — | — | DiNapoliPreferredStochasticOscillator | — | — |
| — | — | DirectionalTrendIndex | — | — |
| — | — | DisparityIndex | — | — |
| — | — | DistanceWeightedMovingAverage | — | — |
| — | Div † | — | — | Div |
| — | Dmh † | — | — | — |
| — | — | DMIStochastic | — | — |
| — | Dmx † | — | — | — |
| — | — | — | Doji | — |
| — | — | DominantCycleTunedRelativeStrengthIndex | — | — |
| — | — | DonchianChannelWidth | — | — |
| — | Dosc † | — | — | Dosc |
| — | — | DoubleExponentialSmoothing | — | — |
| — | — | DoubleSmoothedMomenta | — | — |
| — | — | DoubleSmoothedRelativeStrengthIndex | — | — |
| — | — | DoubleSmoothedStochastic | — | — |
| — | — | DoubleStochasticOscillator | — | — |
| — | — | DownsideDeviation † | — | — |
| — | Dpo † | DetrendedPriceOscillator | Dpo | Dpo |
| — | — | DrunkardWalk | — | — |
| — | Dso † | — | — | — |
| — | Dsp † | — | — | — |
| — | Dstoch † | — | — | — |
| — | — | DTOscillator | — | — |
| — | Dwt † | — | — | — |
| — | Dx † | — | — | Dx |
| — | Dymi † | — | — | — |
| — | — | — | Dynamic | — |
| — | — | DynamicallyAdjustableFilter | — | — |
| — | — | DynamicallyAdjustableMovingAverage | — | — |
| — | — | DynamicMomentumIndex | — | — |
| — | — | DynamicMomentumOscillator | — | — |
| — | — | DynamicPivotPoints | — | — |
| — | — | DynamicSupportAndResistance | — | — |
| — | — | EarningSupportResistanceLevels | — | — |
| — | — | EaseOfMovement | — | — |
| — | Ebsw † | — | — | — |
| — | Edcf † | — | — | — |
| — | Edecay † | — | — | — |
| — | — | EdgePreservingFilter | — | — |
| — | Eeo † | — | — | — |
| — | — | EfficientAutoLine | — | — |
| — | — | EfficientPrice | — | — |
| — | — | EfficientTrendStepChannel | — | — |
| — | Efi † | ForceIndex | ForceIndex | Efi |
| — | — | Ehlers2PoleButterworthFilterV1 | — | — |
| — | — | Ehlers2PoleButterworthFilterV2 | — | — |
| — | — | Ehlers2PoleSuperSmootherFilterV1 | — | — |
| — | — | Ehlers2PoleSuperSmootherFilterV2 | — | — |
| — | — | Ehlers3PoleButterworthFilterV1 | — | — |
| — | — | Ehlers3PoleButterworthFilterV2 | — | — |
| — | — | Ehlers3PoleSuperSmootherFilter | — | — |
| — | — | EhlersAdaptiveBandPassFilter | — | — |
| — | — | EhlersAdaptiveCenterOfGravityOscillator | — | — |
| — | — | EhlersAdaptiveCommodityChannelIndexV1 | — | — |
| — | — | EhlersAdaptiveCommodityChannelIndexV2 | — | — |
| — | — | EhlersAdaptiveCyberCycle | — | — |
| — | — | EhlersAdaptiveLaguerreFilter | — | — |
| — | — | EhlersAdaptiveRelativeStrengthIndexV1 | — | — |
| — | — | EhlersAdaptiveRelativeStrengthIndexV2 | — | — |
| — | — | EhlersAdaptiveRsiFisherTransformV1 | — | — |
| — | — | EhlersAdaptiveRsiFisherTransformV2 | — | — |
| — | — | EhlersAdaptiveStochasticIndicatorV1 | — | — |
| — | — | EhlersAdaptiveStochasticIndicatorV2 | — | — |
| — | — | EhlersAdaptiveStochasticInverseFisherTransform | — | — |
| — | — | EhlersAllPassPhaseShifter | — | — |
| — | — | EhlersAlternateSignalToNoiseRatio | — | — |
| — | — | EhlersAMDetector | — | — |
| — | — | EhlersAnticipateIndicator | — | — |
| — | — | EhlersAutoCorrelationIndicator | — | — |
| — | — | EhlersAutoCorrelationPeriodogram | — | — |
| — | — | EhlersAutoCorrelationReversals | — | — |
| — | — | EhlersAverageErrorFilter | — | — |
| — | — | EhlersBandPassFilterV1 | — | — |
| — | — | EhlersBandPassFilterV2 | — | — |
| — | — | EhlersBetterExponentialMovingAverage | — | — |
| — | — | EhlersCenterofGravityOscillator | — | — |
| — | — | EhlersChebyshevLowPassFilter | — | — |
| — | — | EhlersClassicHilbertTransformer | — | — |
| — | — | EhlersCombFilterSpectralEstimate | — | — |
| — | — | EhlersCommodityChannelIndexInverseFisherTransform | — | — |
| — | — | EhlersConvolutionIndicator | — | — |
| — | — | EhlersCorrelationAngleIndicator | — | — |
| — | — | EhlersCorrelationCycleIndicator | — | — |
| — | — | EhlersCorrelationTrendIndicator | — | — |
| — | — | EhlersCyberCycle | — | — |
| — | — | EhlersCycleAmplitude | — | — |
| — | — | EhlersCycleBandPassFilter | — | — |
| — | — | EhlersDecycler | — | — |
| — | — | EhlersDecyclerOscillatorV1 | — | — |
| — | — | EhlersDecyclerOscillatorV2 | — | — |
| — | — | EhlersDetrendedLeadingIndicator | — | — |
| — | — | EhlersDeviationScaledMovingAverage | — | — |
| — | — | EhlersDeviationScaledSuperSmoother | — | — |
| — | — | EhlersDiscreteFourierTransform | — | — |
| — | — | EhlersDiscreteFourierTransformSpectralEstimate | — | — |
| — | — | EhlersDistanceCoefficientFilter | — | — |
| — | — | EhlersDominantCycleTunedBypassFilter | — | — |
| — | — | EhlersDualDifferentiatorDominantCycle | — | — |
| — | — | EhlersEarlyOnsetTrendIndicator | — | — |
| — | — | EhlersEmpiricalModeDecomposition | — | — |
| — | — | EhlersEnhancedSignalToNoiseRatio | — | — |
| — | — | EhlersEvenBetterSineWaveIndicator | — | — |
| — | — | EhlersFilter | — | — |
| — | — | EhlersFiniteImpulseResponseFilter | — | — |
| — | — | EhlersFisherizedDeviationScaledOscillator | — | — |
| — | — | EhlersFisherTransform | — | — |
| — | — | EhlersFMDemodulatorIndicator | — | — |
| — | — | EhlersFourierSeriesAnalysis | — | — |
| — | — | EhlersFractalAdaptiveMovingAverage | — | — |
| — | — | EhlersGaussianFilter | — | — |
| — | — | EhlersHammingMovingAverage | — | — |
| — | — | EhlersHammingWindowIndicator | — | — |
| — | — | EhlersHannMovingAverage | — | — |
| — | — | EhlersHannWindowIndicator | — | — |
| — | — | EhlersHighPassFilterV1 | — | — |
| — | — | EhlersHighPassFilterV2 | — | — |
| — | — | EhlersHilbertOscillator | — | — |
| — | — | EhlersHilbertTransformer | — | — |
| — | — | EhlersHilbertTransformerIndicator | — | — |
| — | — | EhlersHilbertTransformIndicator | — | — |
| — | — | EhlersHomodyneDominantCycle | — | — |
| — | — | EhlersHpLpRoofingFilter | — | — |
| — | — | EhlersHurstCoefficient | — | — |
| — | — | EhlersImpulseReaction | — | — |
| — | — | EhlersImpulseResponse | — | — |
| — | — | EhlersInfiniteImpulseResponseFilter | — | — |
| — | — | EhlersInstantaneousPhaseIndicator | — | — |
| — | — | EhlersInstantaneousTrendlineV1 | — | — |
| — | — | EhlersInstantaneousTrendlineV2 | — | — |
| — | — | EhlersInverseFisherTransform | — | — |
| — | — | EhlersKaufmanAdaptiveMovingAverage | — | — |
| — | — | EhlersLaguerreFilter | — | — |
| — | — | EhlersLaguerreRelativeStrengthIndex | — | — |
| — | — | EhlersLaguerreRelativeStrengthIndexWithSelfAdjustingAlpha | — | — |
| — | — | EhlersLeadingIndicator | — | — |
| — | — | EhlersMarketStateIndicator | — | — |
| — | — | EhlersMedianAverageAdaptiveFilter | — | — |
| — | — | EhlersMesaPredictIndicatorV1 | — | — |
| — | — | EhlersMesaPredictIndicatorV2 | — | — |
| — | — | EhlersModifiedOptimumEllipticFilter | — | — |
| — | — | EhlersModifiedRelativeStrengthIndex | — | — |
| — | — | EhlersModifiedStochasticIndicator | — | — |
| — | — | EhlersMovingAverageDifferenceIndicator | — | — |
| — | — | EhlersNoiseEliminationTechnology | — | — |
| — | — | EhlersOptimumEllipticFilter | — | — |
| — | — | EhlersPhaseAccumulationDominantCycle | — | — |
| — | — | EhlersPhaseCalculation | — | — |
| — | — | EhlersRecursiveMedianFilter | — | — |
| — | — | EhlersRecursiveMedianOscillator | — | — |
| — | — | EhlersReflexIndicator | — | — |
| — | — | EhlersRelativeStrengthIndexInverseFisherTransform | — | — |
| — | — | EhlersRelativeVigorIndex | — | — |
| — | — | EhlersRestoringPullIndicator | — | — |
| — | — | EhlersReverseExponentialMovingAverageIndicatorV1 | — | — |
| — | — | EhlersReverseExponentialMovingAverageIndicatorV2 | — | — |
| — | — | EhlersRocketRelativeStrengthIndex | — | — |
| — | — | EhlersRoofingFilterIndicator | — | — |
| — | — | EhlersRoofingFilterV1 | — | — |
| — | — | EhlersRoofingFilterV2 | — | — |
| — | — | EhlersSignalToNoiseRatioV1 | — | — |
| — | — | EhlersSignalToNoiseRatioV2 | — | — |
| — | — | EhlersSimpleClipIndicator | — | — |
| — | — | EhlersSimpleCycleIndicator | — | — |
| — | — | EhlersSimpleDecycler | — | — |
| — | — | EhlersSimpleDerivIndicator | — | — |
| — | — | EhlersSimpleWindowIndicator | — | — |
| — | — | EhlersSineWaveIndicatorV1 | — | — |
| — | — | EhlersSineWaveIndicatorV2 | — | — |
| — | — | EhlersSmoothedAdaptiveMomentum | — | — |
| — | — | EhlersSnakeUniversalTradingFilter | — | — |
| — | — | EhlersSpearmanRankIndicator | — | — |
| — | — | EhlersSpectrumDerivedFilterBank | — | — |
| — | — | EhlersSquelchIndicator | — | — |
| — | — | EhlersStochastic | — | — |
| — | — | EhlersStochasticCenterOfGravityOscillator | — | — |
| — | — | EhlersStochasticCyberCycle | — | — |
| — | — | EhlersSuperPassbandFilter | — | — |
| — | — | EhlersSuperSmootherFilter | — | — |
| — | — | EhlersSwissArmyKnifeIndicator | — | — |
| — | — | EhlersTrendExtraction | — | — |
| — | — | EhlersTrendflexIndicator | — | — |
| — | — | EhlersTriangleMovingAverage | — | — |
| — | — | EhlersTriangleWindowIndicator | — | — |
| — | — | EhlersTripleDelayLineDetrender | — | — |
| — | — | EhlersTruncatedBandPassFilter | — | — |
| — | — | EhlersUniversalOscillator | — | — |
| — | — | EhlersUniversalTradingFilter | — | — |
| — | — | EhlersVariableIndexDynamicAverage | — | — |
| — | — | EhlersVossPredictiveFilter | — | — |
| — | — | EhlersZeroCrossingsDominantCycle | — | — |
| — | — | EhlersZeroLagExponentialMovingAverage | — | — |
| — | — | EhlersZeroMeanRoofingFilter | — | — |
| — | — | ElasticVolumeWeightedMovingAverageV1 | — | — |
| — | — | ElasticVolumeWeightedMovingAverageV2 | — | — |
| — | — | ElderImpulseSystem † | — | — |
| — | — | ElderMarketThermometer | — | — |
| — | — | — | ElderRay | — |
| — | — | ElderRayIndex | — | — |
| — | — | ElderSafeZoneStops | — | — |
| — | — | ElliottWaveOscillator | — | — |
| — | Elliptic † | — | — | — |
| — | — | EmaWaveIndicator | — | — |
| — | — | — | — | Emv |
| — | — | EndPointMovingAverage | — | — |
| — | — | EnhancedIndex | — | — |
| — | — | EnhancedWilliamsR | — | — |
| — | Entropy | — | — | — |
| — | Eom † | — | — | — |
| — | Epma ‡ | — | Epma | — |
| — | — | EquityMovingAverage | — | — |
| — | Er † | — | — | Er |
| — | — | ErgodicCandlestickOscillator | — | — |
| — | — | ErgodicCommoditySelectionIndex | — | — |
| — | — | ErgodicMeanDeviationIndicator | — | — |
| — | — | ErgodicMovingAverageConvergenceDivergence | — | — |
| — | — | ErgodicPercentagePriceOscillator | — | — |
| — | — | ErgodicTrueStrengthIndexV1 | — | — |
| — | — | ErgodicTrueStrengthIndexV2 | — | — |
| — | Eri † | — | — | Eri |
| — | Etherm † | — | — | — |
| — | Ewma † | — | — | — |
| — | — | — | — | Exp |
| — | Expdist † | — | — | — |
| — | Exptrans † | — | — | — |
| — | — | ExtendedRecursiveBands | — | — |
| — | — | FallingRisingFilter | — | — |
| — | — | FareySequenceWeightedMovingAverage | — | — |
| — | — | FastandSlowKurtosisOscillator | — | — |
| — | — | FastandSlowRelativeStrengthIndexOscillator | — | — |
| — | — | FastandSlowStochasticOscillator | — | — |
| — | — | FastSlowDegreeOscillator | — | — |
| — | — | FastZScore | — | — |
| — | Fcb † | — | Fcb | — |
| — | Fdist † | — | — | — |
| — | — | FearAndGreedIndicator | — | — |
| — | Fft † | — | — | — |
| — | Fi † | — | — | — |
| — | — | FibonacciRetrace | — | — |
| — | — | FibonacciWeightedMovingAverage | — | — |
| — | — | FiniteVolumeElements | — | — |
| — | — | FireflyOscillator | — | — |
| — | Fisher † | — | FisherTransform | Fisher |
| — | Fisher04 † | — | — | — |
| — | — | FisherLeastSquaresMovingAverage | — | — |
| — | — | FisherTransformStochasticOscillator | — | — |
| — | — | FlaggingBands | — | — |
| — | — | — | — | Floor |
| — | — | FoldedRelativeStrengthIndex | — | — |
| — | — | ForecastOscillator | — | — |
| — | — | — | — | Fosc |
| — | — | FractalChaosBands | — | — |
| — | — | FractalChaosOscillator | — | — |
| — | — | FreedomOfMovement | — | — |
| — | Fsi † | — | — | — |
| — | — | FullTypicalPrice | — | — |
| — | — | FunctionToCandles | — | — |
| — | Fwma | — | — | — |
| — | — | FXSniperIndicator | — | — |
| — | — | GainLossMovingAverage | — | — |
| — | Gammadist † | — | — | — |
| — | — | GannHiLoActivator | — | — |
| — | — | GannSwingOscillator | — | — |
| — | — | GannTrendOscillator | — | — |
| — | — | GarmanKlassVolatility | — | — |
| — | Gator † | — | Gator | Gator |
| — | — | GatorOscillator | — | — |
| — | Gauss † | — | — | — |
| — | — | GChannels | — | — |
| — | Gdema † | — | — | — |
| — | — | GeneralFilterEstimator | — | — |
| — | — | GeneralizedDoubleExponentialMovingAverage | — | — |
| — | Geomean † | — | — | — |
| — | — | GeometricMeanMovingAverage † | — | — |
| — | — | GeometricMovingAverage † | — | — |
| — | Ghla † | — | — | — |
| — | Gkv † | — | — | — |
| — | — | GopalakrishnanRangeIndex | — | — |
| — | — | GOscillator | — | — |
| — | — | GrandTrendForecasting | — | — |
| — | Granger † | — | — | — |
| — | — | GroverLlorensActivator | — | — |
| — | — | GroverLlorensCycleOscillator | — | — |
| — | — | GuppyCountBackLine | — | — |
| — | — | GuppyDistanceIndicator | — | — |
| — | — | GuppyMultipleMovingAverage | — | — |
| — | Gwma † | — | — | — |
| — | — | HalfTrend | — | — |
| — | Hamma † | — | — | — |
| — | — | HampelFilter | — | — |
| — | Hanma † | — | — | — |
| — | Hann † | — | — | — |
| — | Harmean † | — | — | — |
| — | — | HarmonicMeanMovingAverage † | — | — |
| — | — | HawkeyeVolumeIndicator | — | — |
| — | Hema † | — | — | — |
| — | Hend † | — | — | — |
| — | — | HendersonWeightedMovingAverage | — | — |
| — | — | HerrickPayoffIndex | — | — |
| — | Hhlls † | — | — | — |
| — | — | HighestHigh † | — | — |
| — | — | HighLowBands | — | — |
| — | — | HighLowIndex | — | — |
| — | — | HighLowMovingAverage | — | — |
| — | — | HirashimaSugitaRS | — | — |
| — | Historical ‡ | — | — | — |
| — | — | HistoricalVolatility | — | — |
| — | — | HistoricalVolatilityPercentile | — | — |
| — | Hlv † | — | — | — |
| — | Holt † | — | — | — |
| — | — | HoltExponentialMovingAverage | — | — |
| — | Homod † | — | — | — |
| — | Hp † | — | — | — |
| — | Hpf † | — | — | — |
| — | HtDcperiod † | — | — | HtDcPeriod |
| — | HtDcphase † | — | — | HtDcPhase |
| — | Htit ‡ | — | — | — |
| — | HtPhana † | — | — | — |
| — | HtPhasor † | — | — | HtPhasor |
| — | HtSine † | — | — | HtSine |
| — | HtTrendline † | — | HtTrendline | HtTrendline |
| — | HtTrendmode † | — | — | HtTrendMode |
| — | Huber † | — | — | — |
| — | — | HullEstimate | — | — |
| — | Hurst † | — | Hurst | — |
| — | — | HurstBands | — | — |
| — | — | HurstCycleChannel | — | — |
| — | Hv † | — | — | — |
| — | Hwc † | — | — | — |
| — | Hwma | — | — | — |
| — | — | HybridConvolutionFilter | — | — |
| — | — | — | — | Ibs |
| — | — | IchimokuChikouSpan † | — | — |
| — | Ifft † | — | — | — |
| — | Iii † | — | — | — |
| — | — | IIRLeastSquaresEstimate | — | — |
| — | Ilrs † | — | — | — |
| — | Imi † | — | — | Imi |
| — | Impulse † | — | — | — |
| — | — | ImpulseMovingAverageConvergenceDivergence | — | — |
| — | — | ImpulsePercentagePriceOscillator | — | — |
| — | Inertia † | — | — | — |
| — | — | InertiaIndicator | — | — |
| — | — | InformationRatio | — | — |
| — | — | InsyncIndex | — | — |
| — | — | InternalBarStrengthIndicator | — | — |
| — | — | InterquartileRangeBands | — | — |
| — | — | InverseDistanceWeightedMovingAverage | — | — |
| — | — | InverseFisherFastZScore | — | — |
| — | — | InverseFisherZScore | — | — |
| — | Iqr † | — | — | — |
| — | — | JapaneseCorrelationCoefficient | — | — |
| — | Jb † | — | — | — |
| — | Jbands † | — | — | — |
| — | Jerk † | — | — | — |
| — | — | JmaRsxClone | — | — |
| — | — | JrcFractalDimension | — | — |
| — | — | JsaMovingAverage | — | — |
| — | Jvolty † | — | — | — |
| — | Jvoltyn † | — | — | — |
| — | Kaiser † | — | — | — |
| — | Kalman † | — | — | — |
| — | — | KalmanSmoother | — | — |
| — | — | KarobeinOscillator | — | — |
| — | — | KaseConvergenceDivergence | — | — |
| — | — | KaseDevStopV1 | — | — |
| — | — | KaseDevStopV2 | — | — |
| — | — | KaseIndicator | — | — |
| — | — | KasePeakOscillatorV1 | — | — |
| — | — | KasePeakOscillatorV2 | — | — |
| — | — | KaseSerialDependencyIndex | — | — |
| — | — | KaufmanAdaptiveBands | — | — |
| — | — | KaufmanAdaptiveCorrelationOscillator | — | — |
| — | — | KaufmanAdaptiveLeastSquaresMovingAverage | — | — |
| — | — | KaufmanBinaryWave | — | — |
| — | — | KaufmanStressIndicator | — | — |
| — | Kdj † | — | — | Kdj |
| — | — | KeltnerChannelWidth † | — | — |
| — | Kendall † | — | — | — |
| — | — | KendallRankCorrelationCoefficient | — | — |
| — | — | KirshenbaumBands | — | — |
| — | — | KlingerVolumeOscillator | — | — |
| — | — | KnowSureThing | — | — |
| — | Kri † | — | — | — |
| — | Kst † | — | — | Kst |
| — | — | — | — | KstExt |
| — | Kurtosis | — | — | Kurtosis |
| — | — | KurtosisIndicator | — | — |
| — | Kvo † | — | Kvo | Kvo |
| — | — | KwanIndicator | — | — |
| — | Lag † | — | — | — |
| — | Laguerre † | — | — | — |
| — | Lanczos † | — | — | — |
| — | — | LBRPaintBars | — | — |
| — | Lema † | — | — | — |
| — | — | LeoMovingAverage | — | — |
| — | — | LightLeastSquaresMovingAverage | — | — |
| — | — | LindaRaschke3_10Oscillator | — | — |
| — | — | LinearChannels | — | — |
| — | — | LinearExtrapolation | — | — |
| — | — | LinearQuadraticConvergenceDivergenceOscillator | — | — |
| — | — | — | — | LinearReg |
| — | — | — | — | LinearRegAngle |
| — | — | — | — | LinearRegIntercept |
| — | — | LinearRegression | — | — |
| — | — | LinearRegressionLine | — | — |
| — | — | — | — | LinearRegSlope |
| — | — | LinearTrailingStop | — | — |
| — | Lineartrans † | — | — | — |
| — | — | LinearWeightedMovingAverage | — | — |
| — | LinReg † | — | — | — |
| — | — | LiquidRelativeStrengthIndex | — | — |
| — | Lms † | — | — | — |
| — | — | — | — | Ln |
| — | Loess † | — | — | — |
| — | — | — | — | Log10 |
| — | LogCosh † | — | — | — |
| — | — | LogisticCorrelation | — | — |
| — | Lognormdist † | — | — | — |
| — | — | LogReturns † | — | — |
| — | Logtrans † | — | — | — |
| — | — | LowestLow † | — | — |
| — | Lpf † | — | — | — |
| — | Lrsi † | — | — | — |
| — | Ltma | — | — | — |
| — | Lunar † | — | — | — |
| — | Maaf ‡ | — | — | — |
| — | Maape † | — | — | — |
| — | — | — | — | MacdExt |
| — | — | — | — | MacdFix |
| — | — | — | — | Macdv |
| — | — | MacZIndicator | — | — |
| — | — | MacZVwapIndicator | — | — |
| — | Madh † | — | — | — |
| — | Mae † | — | — | — |
| — | Maenv † | — | — | MaEnv |
| — | — | — | MaEnvelopes | — |
| — | Mapd † | — | — | — |
| — | Mape † | — | — | — |
| — | — | MarketDirectionIndicator | — | — |
| — | — | MarketFacilitationIndex | — | — |
| — | Marketfi † | — | — | MarketFi |
| — | — | MarketMeannessIndex | — | — |
| — | — | MartinRatio | — | — |
| — | — | — | Marubozu | — |
| — | Mase † | — | — | — |
| — | Massi † | — | — | Massi |
| — | — | MassIndex | — | — |
| — | — | MassThrustIndicator | — | — |
| — | — | MassThrustOscillator | — | — |
| — | Mavp † | — | — | MovingAverageVariablePeriod |
| — | Max ‡ | — | — | Max |
| — | Maxindex † | — | — | MaxIndex |
| — | — | MayerMultiple | — | — |
| — | — | McClellanBreadthProxy † | — | — |
| — | — | McClellanOscillator | — | — |
| — | — | McNichollMovingAverage | — | — |
| — | Mcnma † | — | — | — |
| — | Mdae † | — | — | — |
| — | Mdape † | — | — | — |
| — | Me † | — | — | — |
| — | — | MeanAbsoluteDeviationBands | — | — |
| — | — | MeanAbsoluteErrorBands | — | — |
| — | MeanDev † | — | — | — |
| — | — | MedianPrice | — | — |
| — | — | MedianValue † | — | — |
| — | Medprice † | — | — | MedPrice |
| — | Midbody † | — | — | — |
| — | — | MiddleHighLowMovingAverage | — | — |
| — | Midpoint † | Midpoint | — | MidPoint |
| — | — | MidpointOscillator | — | — |
| — | Midprice † | Midprice | — | MidPrice |
| — | Min ‡ | — | — | Min |
| — | Minindex † | — | — | MinIndex |
| — | — | — | — | MinMax |
| — | — | — | — | MinMaxIndex |
| — | MinusDi † | — | — | MinusDI |
| — | MinusDm † | — | — | MinusDM |
| — | — | MirroredMovingAverageConvergenceDivergence | — | — |
| — | — | MirroredPercentagePriceOscillator | — | — |
| — | Mma | — | — | — |
| — | Mmchannel † | — | — | — |
| — | — | MobilityOscillator | — | — |
| — | Mode | — | — | — |
| — | Modf † | — | — | — |
| — | — | ModifiedGannHiloActivator | — | — |
| — | — | ModifiedPriceVolumeTrend | — | — |
| — | — | ModularFilter | — | — |
| — | Mom † | — | — | Mom |
| — | — | MomentaRelativeStrengthIndex | — | — |
| — | — | MomentumOscillator | — | — |
| — | — | MorphedSineWave | — | — |
| — | — | MotionSmoothnessIndex | — | — |
| — | — | MotionToAttractionChannels | — | — |
| — | — | MotionToAttractionTrailingStop | — | — |
| — | — | MoveTracker | — | — |
| — | — | — | — | MovingAverage |
| — | — | MovingAverageAdaptiveFilter | — | — |
| — | — | MovingAverageAdaptiveQ | — | — |
| — | — | MovingAverageBands | — | — |
| — | — | MovingAverageBandWidth | — | — |
| — | — | MovingAverageChannel | — | — |
| — | — | MovingAverageConvergenceDivergenceLeader | — | — |
| — | — | MovingAverageDisplacedEnvelope | — | — |
| — | — | MovingAverageEnvelope | — | — |
| — | — | MovingAverageSupportResistance | — | — |
| — | — | MovingAverageV3 | — | — |
| — | Mpe † | — | — | — |
| — | Mrae † | — | — | — |
| — | Mse † | — | — | — |
| — | Msle † | — | — | — |
| — | Mstoch † | — | — | — |
| — | Mul † | — | — | — |
| — | — | — | — | Mult |
| — | — | MultiDepthZeroLagExponentialMovingAverage | — | — |
| — | — | MultiLevelIndicator | — | — |
| — | — | MultiVoteOnBalanceVolume | — | — |
| — | — | NarrowBandpassFilter | — | — |
| — | — | NarrowSidewaysChannel | — | — |
| — | Natr † | — | — | Natr |
| — | — | NaturalDirectionalCombo | — | — |
| — | — | NaturalDirectionalIndex | — | — |
| — | — | NaturalMarketCombo | — | — |
| — | — | NaturalMarketMirror | — | — |
| — | — | NaturalMarketRiver | — | — |
| — | — | NaturalMarketSlope | — | — |
| — | — | NaturalMovingAverage | — | — |
| — | — | NaturalStochasticIndicator | — | — |
| — | — | NegativeVolumeDisparityIndicator | — | — |
| — | — | NegativeVolumeIndex | — | — |
| — | Net † | — | — | — |
| — | — | NetVolume † | — | — |
| — | — | NickRypockTrailingReverse | — | — |
| — | Nlma † | — | — | — |
| — | Nma † | — | — | — |
| — | Normalize † | — | — | — |
| — | — | NormalizedAverageTrueRange † | — | — |
| — | — | NormalizedMacd † | — | — |
| — | — | NormalizedRelativeVigorIndex | — | — |
| — | — | NormalizedVolume † | — | — |
| — | Normdist † | — | — | — |
| — | Notch † | — | — | — |
| — | — | NthOrderDifferencingOscillator | — | — |
| — | Nvi † | — | — | Nvi |
| — | Nw † | — | — | — |
| — | Nyqma † | — | — | — |
| — | Obvm † | — | — | — |
| — | — | OceanIndicator | — | — |
| — | — | OCHistogram | — | — |
| — | — | OmegaRatio | — | — |
| — | — | OnBalanceVolumeDisparityIndicator | — | — |
| — | — | OnBalanceVolumeModified | — | — |
| — | — | OnBalanceVolumeReflex | — | — |
| — | OneEuro † | — | — | — |
| — | — | OptimalWeightedMovingAverage | — | — |
| — | — | OscarIndicator | — | — |
| — | — | OscOscillator | — | — |
| — | — | OvershootReductionMovingAverage | — | — |
| — | Pacf † | — | — | — |
| — | — | ParabolicWeightedMovingAverage | — | — |
| — | — | ParametricCorrectiveLinearMovingAverage | — | — |
| — | — | ParametricKalmanFilter | — | — |
| — | — | ParkinsonVolatility † | — | — |
| — | Parzen † | — | — | — |
| — | Pc † | — | — | — |
| — | — | PeakValleyEstimation | — | — |
| — | — | PentupleExponentialMovingAverage | — | — |
| — | — | PercentagePriceOscillatorLeader | — | — |
| — | — | PercentageTrailingStops | — | — |
| — | — | PercentageTrend | — | — |
| — | — | — | — | PercentB |
| — | — | PercentChangeOscillator | — | — |
| — | Percentile | — | — | Percentile |
| — | — | PercentRank † | — | PercentRank |
| — | — | PerformanceIndex | — | — |
| — | — | PeriodicChannel | — | — |
| — | Pfe † | — | — | — |
| — | Pgo † | — | — | — |
| — | — | PhaseChangeIndex | — | — |
| — | Pivot † | — | — | — |
| — | — | PivotDetectorOscillator | — | — |
| — | Pivotext † | — | — | — |
| — | — | PivotPointAverage | — | — |
| — | — | — | PivotPoints | — |
| — | — | — | Pivots | — |
| — | PlusDi † | — | — | PlusDI |
| — | PlusDm † | — | — | PlusDM |
| — | Pma † | — | — | — |
| — | Pmo † | — | Pmo | — |
| — | Poissondist † | — | — | — |
| — | — | PolarizedFractalEfficiency | — | — |
| — | Polyfit † | — | — | — |
| — | — | PolynomialLeastSquaresMovingAverage | — | — |
| — | — | PositiveVolumeIndex | — | — |
| — | — | PoweredKaufmanAdaptiveMovingAverage | — | — |
| — | Ppo † | PercentagePriceOscillator | — | Ppo |
| — | — | PpoMovingAverage † | — | — |
| — | — | PremierStochasticOscillator | — | — |
| — | — | PrettyGoodOscillator | — | — |
| — | — | PriceChannel | — | — |
| — | — | PriceCurveChannel | — | — |
| — | — | PriceCycleOscillator | — | — |
| — | — | PriceHeadleyAccelerationBands | — | — |
| — | — | PriceLineChannel | — | — |
| — | — | PriceMomentum † | — | — |
| — | — | PriceMomentumOscillator | — | — |
| — | — | PriceVolumeOscillator | — | — |
| — | — | PriceVolumeRank | — | — |
| — | — | PriceVolumeTrend | — | — |
| — | — | PriceZoneOscillator | — | — |
| — | — | PrimeNumberBands | — | — |
| — | — | PrimeNumberOscillator | — | — |
| — | — | PringSpecialK | — | — |
| — | — | ProjectedSupportAndResistance | — | — |
| — | — | ProjectionBands | — | — |
| — | — | ProjectionBandwidth | — | — |
| — | — | ProjectionOscillator | — | — |
| — | — | — | Prs | — |
| — | PseudoHuber † | — | — | — |
| — | — | PseudoPolynomialChannel | — | — |
| — | Psl † | — | — | — |
| — | — | — | — | Pso |
| — | — | — | — | Psy |
| — | — | PsychologicalLine | — | — |
| — | Pta † | — | — | — |
| — | Pvd † | — | — | — |
| — | Pvi † | — | — | Pvi |
| — | Pvo † | PercentageVolumeOscillator | Pvo | Pvo |
| — | Pvr † | — | — | — |
| — | Pvt † | — | — | Pvt |
| — | Pwma † | — | — | — |
| — | Qema | — | — | — |
| — | — | QmaSmaDifference | — | — |
| — | Qqe † | — | — | — |
| — | Qrma † | — | — | — |
| — | Qstick † | — | — | QStick |
| — | — | QuadraticLeastSquaresMovingAverage | — | — |
| — | — | QuadraticMovingAverage | — | — |
| — | — | QuadraticRegression | — | — |
| — | — | QuadrupleExponentialMovingAverage | — | — |
| — | Quantile † | — | — | — |
| — | QuantileLoss † | — | — | — |
| — | — | QuantitativeQualitativeEstimation | — | — |
| — | — | QuasiWhiteNoise | — | — |
| — | — | QuickMovingAverage | — | — |
| — | — | R2AdaptiveRegression | — | — |
| — | Rae † | — | — | — |
| — | — | RahulMohindarOscillator | — | — |
| — | Rain † | — | — | — |
| — | — | RainbowOscillator | — | — |
| — | — | RandomWalkIndex | — | — |
| — | — | Range † | — | — |
| — | — | RangeActionVerificationIndex | — | — |
| — | — | RangeBands | — | — |
| — | — | RangeIdentifier | — | — |
| — | — | RapidRelativeStrengthIndex | — | — |
| — | — | RateOfChangeBands | — | — |
| — | — | RatioOCHLAverager | — | — |
| — | Ravi † | — | — | — |
| — | Realized ‡ | — | — | — |
| — | — | ReallySimpleIndicator | — | — |
| — | — | RecursiveDifferenciator | — | — |
| — | — | RecursiveMovingTrendAverage | — | — |
| — | — | RecursiveRelativeStrengthIndex | — | — |
| — | — | RecursiveStochastic | — | — |
| — | Reflex † | — | — | — |
| — | Regchannel † | — | — | — |
| — | — | RegressionOscillator | — | — |
| — | — | RegularizedExponentialMovingAverage | — | — |
| — | — | RelativeDifferenceOfSquaresOscillator | — | — |
| — | — | RelativeMomentumIndex | — | — |
| — | — | RelativeNormalizedVolatility | — | — |
| — | — | RelativeSpreadStrength | — | — |
| — | — | RelativeStrength3DIndicator | — | — |
| — | — | RelativeVigorIndex | — | — |
| — | — | RelativeVolatilityIndexHigh † | — | — |
| — | — | RelativeVolatilityIndexLow † | — | — |
| — | — | RelativeVolatilityIndexV1 | — | — |
| — | — | RelativeVolatilityIndexV2 | — | — |
| — | — | RelativeVolumeIndicator | — | — |
| — | Relu † | — | — | — |
| — | — | — | Renko | — |
| — | — | — | RenkoAtr | — |
| — | — | Repulse | — | — |
| — | — | RepulsionMovingAverage | — | — |
| — | — | RetentionAccelerationFilter | — | — |
| — | — | RetrospectiveCandlestickChart | — | — |
| — | — | ReversalPoints | — | — |
| — | ReverseEma † | — | — | — |
| — | — | ReverseEngineeringRelativeStrengthIndex | — | — |
| — | — | ReverseMovingAverageConvergenceDivergence | — | — |
| — | — | RexOscillator | — | — |
| — | Rgma † | — | — | — |
| — | — | RightSidedRickerMovingAverage | — | — |
| — | RingBuffer † | — | — | — |
| — | Rls † | — | — | — |
| — | Rmed † | — | — | — |
| — | Rmse † | — | — | — |
| — | Rmsle † | — | — | — |
| — | — | RobustWeightingOscillator | — | — |
| — | Rocp † | — | — | RocP |
| — | Rocr † | — | — | RocR |
| — | — | — | — | RocR100 |
| — | — | — | RocWb | — |
| — | — | — | — | RogersSatchell |
| — | — | RogersSatchellVolatility † | — | — |
| — | — | RollingMax † | — | — |
| — | — | RollingMin † | — | — |
| — | — | — | RollingPivots | — |
| — | Roofing † | — | — | — |
| — | — | RootMovingAverageSquaredErrorBands | — | — |
| — | Rrsi † | — | — | — |
| — | Rs † | — | — | — |
| — | Rse † | — | — | — |
| — | Rsih † | — | — | — |
| — | — | RSINGIndicator | — | — |
| — | — | RSMKIndicator | — | — |
| — | Rsquared † | RSquared † | — | — |
| — | Rsv † | — | — | — |
| — | Rsx † | — | — | — |
| — | — | RunningEquity | — | — |
| — | Rv † | — | — | — |
| — | Rvgi † | — | — | — |
| — | Rvi | — | — | Rvi |
| — | — | — | — | Rvir |
| — | — | — | — | Rvol |
| — | Rwma † | — | — | — |
| — | Sak † | — | — | — |
| — | Sam † | — | — | — |
| — | Sarext † | — | — | SarExt |
| — | — | ScalpersChannel | — | — |
| — | — | SchaffTrendCycle | — | — |
| — | — | SchaffTrendCycleShk | — | — |
| — | Sdchannel † | — | — | — |
| — | — | SectorRotationModel | — | — |
| — | — | SelfAdjustingRelativeStrengthIndex | — | — |
| — | — | SelfWeightedMovingAverage | — | — |
| — | — | SellGravitationIndex | — | — |
| — | — | SentimentZoneOscillator | — | — |
| — | — | SequentiallyFilteredMovingAverage | — | — |
| — | — | SettingLessTrendStepFiltering | — | — |
| — | Sgf † | — | — | — |
| — | Sgma † | — | — | — |
| — | — | ShapeshiftingMovingAverage | — | — |
| — | — | — | — | Sharpe |
| — | — | SharpeRatio | — | — |
| — | — | SharpModifiedMovingAverage | — | — |
| — | — | ShinoharaIntensityRatio | — | — |
| — | — | — | — | Si |
| — | — | SigmaSpikes | — | — |
| — | Sigmoid † | — | — | — |
| — | — | SimpleCycle | — | — |
| — | — | SimpleLines | — | — |
| — | — | SimplePriceZone † | — | — |
| — | — | SimpleReturns † | — | — |
| — | — | SimplifiedLeastSquaresMovingAverage | — | — |
| — | — | SimplifiedWeightedMovingAverage | — | — |
| — | — | — | — | Sin |
| — | Sinema | — | — | — |
| — | — | SineWeightedMovingAverage | — | — |
| — | — | — | — | Sinh |
| — | Skew | — | — | Skew |
| — | — | Skewness † | — | — |
| — | Slope | — | Slope | — |
| — | — | SlowSmoothedMovingAverage | — | — |
| — | — | — | SmaAnalysis | — |
| — | Smape † | — | — | — |
| — | — | SmartEnvelope | — | — |
| — | Smi † | — | Smi | Smi |
| — | — | SMIErgodicIndicator | — | — |
| — | — | SmoothedDeltaRatioOscillator | — | — |
| — | — | SmoothedRateOfChange | — | — |
| — | — | SmoothedVolatilityBands | — | — |
| — | — | SmoothedWilliamsAccumulationDistribution | — | — |
| — | — | SmoothedWilliamsR † | — | — |
| — | Solar † | — | — | — |
| — | — | — | — | Sortino |
| — | — | SortinoRatio | — | — |
| — | Sp15 † | — | — | — |
| — | Spbf † | — | — | — |
| — | Spearman † | — | — | — |
| — | — | SpearmanIndicator | — | — |
| — | — | Spencer15PointMovingAverage | — | — |
| — | — | Spencer21PointMovingAverage | — | — |
| — | — | — | — | Sqrt |
| — | Sqrttrans † | — | — | — |
| — | — | SquareRootWeightedMovingAverage | — | — |
| — | Squeeze † | — | — | — |
| — | — | SqueezeMomentumIndicator | — | — |
| — | SqueezePro † | — | — | — |
| — | — | — | — | SqzMom |
| — | Srsi † | — | — | — |
| — | — | — | — | Ssf |
| — | Ssf2 † | — | — | — |
| — | Ssf3 † | — | — | — |
| — | Ssfdsp † | — | — | — |
| — | — | StandardDeviationChannel | — | — |
| — | — | StandardDeviationVolatility | — | — |
| — | — | StandardError † | — | — |
| — | — | StandardErrorOfTheMean † | — | — |
| — | — | StandardPivotPoints | — | — |
| — | — | — | StarcBands | — |
| — | Starchannel † | — | — | — |
| — | — | StationaryExtrapolatedLevels | — | — |
| — | — | StationaryExtrapolatedLevelsOscillator | — | — |
| — | — | StatisticalVolatility | — | — |
| — | Stbands † | — | — | — |
| — | Stc † | — | Stc | Stc |
| — | — | — | StdDevChannels | — |
| — | Stderr † | — | — | — |
| — | — | StiffnessIndicator | — | — |
| — | Stmacd † | — | — | — |
| — | — | StochasticConnorsRelativeStrengthIndex | — | — |
| — | — | StochasticCustomOscillator | — | — |
| — | — | StochasticFastOscillator | — | — |
| — | — | StochasticMomentumIndex | — | — |
| — | — | StochasticMovingAverageConvergenceDivergenceOscillator | — | — |
| — | — | StochasticRegular | — | — |
| — | Stochf † | — | — | StochF |
| — | Stochrsi † | StochasticRelativeStrengthIndex | StochRsi | StochRsi |
| — | — | StollerAverageRangeChannels | — | — |
| — | — | StrengthOfMovement | — | — |
| — | Sub † | — | — | Sub |
| — | — | SuperTrendFilter | — | — |
| — | — | SupportAndResistanceOscillator | — | — |
| — | — | SupportResistance | — | — |
| — | — | SurfaceRoughnessEstimator | — | — |
| — | — | Svama | — | — |
| — | — | — | — | Swak2Php |
| — | — | — | — | SwakBp |
| — | — | — | — | SwakButter |
| — | — | — | — | SwakGauss |
| — | — | — | — | SwakHp |
| — | — | SwamiStochastics | — | — |
| — | — | SwingIndex † | — | — |
| — | Swings † | — | — | — |
| — | — | SymmetricallyWeightedMovingAverage | — | — |
| — | — | — | — | Tan |
| — | — | — | — | Tanh |
| — | Tbf † | — | — | — |
| — | Td_seq † | — | — | — |
| — | Tdist † | — | — | — |
| — | — | TechnicalRank | — | — |
| — | — | TechnicalRatings | — | — |
| — | — | TFSMboIndicator | — | — |
| — | — | TFSMboPercentagePriceOscillator | — | — |
| — | — | TFSTetherLineIndicator | — | — |
| — | — | TFSVolumeOscillator | — | — |
| — | Theil † | — | — | — |
| — | TheilU † | — | — | — |
| — | — | TheRangeIndicator | — | — |
| — | — | TickLineMomentumOscillator | — | — |
| — | — | TillsonIE2 | — | — |
| — | — | TimeAndMoneyChannel | — | — |
| — | — | TimePriceIndicator | — | — |
| — | — | TimeSeriesForecast | — | — |
| — | — | TironeLevels | — | — |
| — | — | TopsAndBottomsFinder | — | — |
| — | — | TotalPowerIndicator | — | — |
| — | — | TraderPressureIndex | — | — |
| — | — | TradersDynamicIndex | — | — |
| — | — | TradeVolumeIndex | — | — |
| — | — | TradingMadeMoreSimplerOscillator | — | — |
| — | Trama † | — | — | — |
| — | — | TrendAnalysisIndex | — | — |
| — | — | TrendAnalysisIndicator | — | — |
| — | — | TrendContinuationFactor | — | — |
| — | — | TrendDetectionIndex | — | — |
| — | — | TrendDirectionForceIndex | — | — |
| — | — | Trender | — | — |
| — | — | TrendExhaustionIndicator | — | — |
| — | Trendflex † | — | — | — |
| — | — | TrendForceHistogram | — | — |
| — | — | TrendImpulseFilter | — | — |
| — | — | TrendIntensityIndex | — | — |
| — | — | TrendPersistenceRate | — | — |
| — | — | TrendStep | — | — |
| — | — | TrendTraderBands | — | — |
| — | — | TrendTriggerFactor | — | — |
| — | — | TreynorRatio | — | — |
| — | — | TrigonometricOscillator | — | — |
| — | Trim † | — | — | — |
| — | — | Trimean | — | — |
| — | Trix † | Trix | Trix | Trix |
| — | — | TrueRangeAdjustedExponentialMovingAverage † | — | — |
| — | Tsf † | — | — | Tsf |
| — | Tsi † | TrueStrengthIndex | Tsi | Tsi |
| — | — | TStepLeastSquaresMovingAverage | — | — |
| — | TtmLrc † | — | — | — |
| — | TtmScalper † | — | — | — |
| — | — | TTMScalperIndicator | — | — |
| — | TtmSqueeze † | — | — | — |
| — | TtmTrend † | — | — | — |
| — | TtmWave † | — | — | — |
| — | Tukey_w † | — | — | — |
| — | TukeyBiweight † | — | — | — |
| — | — | TurboScaler | — | — |
| — | — | TurboStochasticsFast | — | — |
| — | — | TurboStochasticsSlow | — | — |
| — | — | TurboTrigger | — | — |
| — | Tvi † | — | — | — |
| — | Twap † | — | — | — |
| — | — | TwiggsMoneyFlow | — | — |
| — | — | TypicalPrice | — | — |
| — | — | TypicalPriceVolatility † | — | — |
| — | Typprice † | — | — | TypPrice |
| — | Ubands † | — | — | — |
| — | — | UberTrendIndicator | — | — |
| — | Uchannel † | — | — | — |
| — | — | UhlMaCrossoverSystem | — | — |
| — | Ui † | UlcerIndex | UlcerIndex | Ulcer |
| — | — | — | — | UlcerRoll |
| — | — | UltimateMomentumIndicator | — | — |
| — | — | UltimateMovingAverage | — | — |
| — | — | UltimateMovingAverageBands | — | — |
| — | — | UltimateTraderOscillator | — | — |
| — | — | UltimateVolatilityIndicator | — | — |
| — | Ultosc † | UltimateOscillator | Ultimate | UltOsc |
| — | — | UniChannel | — | — |
| — | Uo † | — | — | — |
| — | — | UpsideDownsideVolume | — | — |
| — | — | UpsidePotentialRatio | — | — |
| — | Usf † | — | — | — |
| — | Usi † | — | — | — |
| — | — | UtBotAlerts | — | — |
| — | Va † | — | — | — |
| — | — | ValueChartIndicator | — | — |
| — | — | VanillaABCDPattern | — | — |
| — | — | VaradiOscillator | — | — |
| — | — | VariableAdaptiveMovingAverage | — | — |
| — | — | VariableLengthMovingAverage | — | — |
| — | — | VariableMovingAverage | — | — |
| — | — | VariableMovingAverageBands | — | — |
| — | Vel † | — | — | — |
| — | — | VerticalHorizontalFilter | — | — |
| — | — | VerticalHorizontalMovingAverage | — | — |
| — | — | VervoortHeikenAshiCandlestickOscillator | — | — |
| — | — | VervoortHeikenAshiLongTermCandlestickOscillator | — | — |
| — | — | VervoortModifiedBollingerBandIndicator | — | — |
| — | — | VervoortSmoothedOscillator | — | — |
| — | — | VervoortVolatilityBands | — | — |
| — | Vf † | — | — | — |
| — | Vhf † | — | — | Vhf |
| — | — | VixTradingSystem | — | — |
| — | Vo † | — | — | — |
| — | — | VolatilityBasedMomentum | — | — |
| — | — | VolatilityIndexDynamicAverageIndicator † | — | — |
| — | — | VolatilityMovingAverage | — | — |
| — | — | VolatilityQualityIndex | — | — |
| — | — | VolatilityRatio | — | — |
| — | — | VolatilityStop † | VolatilityStop | — |
| — | — | VolatilitySwitchIndicator | — | — |
| — | — | VolatilityWaveMovingAverage | — | — |
| — | — | VolumeAccumulationOscillator | — | — |
| — | — | VolumeAccumulationPercent | — | — |
| — | — | VolumeAdaptiveBands | — | — |
| — | — | VolumeAdjustedMovingAverage | — | — |
| — | — | VolumeFlowIndicator | — | — |
| — | — | VolumeMomentum † | — | — |
| — | — | VolumeMomentumOscillator † | — | — |
| — | — | VolumeOscillator † | — | — |
| — | — | VolumePositiveNegativeIndicator | — | — |
| — | — | VolumePriceConfirmationIndicator | — | — |
| — | — | VolumeRateOfChange † | — | — |
| — | — | VolumeWeightedRelativeStrengthIndex | — | — |
| — | — | VolumeZoneOscillator † | — | — |
| — | — | VortexBands | — | — |
| — | Voss † | — | — | — |
| — | — | VostroIndicator | — | — |
| — | Vov † | — | — | — |
| — | Vr † | — | — | — |
| — | Vroc † | — | — | — |
| — | Vstop † | — | — | — |
| — | Vwad † | — | — | — |
| — | Vwapbands † | — | — | — |
| — | Vwapsd † | — | — | — |
| — | Vwmacd † | — | — | — |
| — | Wad † | — | — | Wad |
| — | — | WaddahAttarExplosion | — | — |
| — | — | WamiOscillator | — | — |
| — | Wavelet † | — | — | — |
| — | — | WaveTrendOscillator | — | — |
| — | Wavg † | — | — | — |
| — | Wclprice † | — | — | WclPrice |
| — | Weibulldist † | — | — | — |
| — | — | WeightedClose | — | — |
| — | — | WellesWilderSummation | — | — |
| — | — | WellesWilderVolatilitySystem | — | — |
| — | — | WellRoundedMovingAverage | — | — |
| — | Wiener † | — | — | — |
| — | — | WilliamsAccumulationDistribution | — | — |
| — | — | WilsonRelativePriceChannel | — | — |
| — | — | WindowedVolumeWeightedMovingAverage | — | — |
| — | Wins † | — | — | — |
| — | Wmape † | — | — | — |
| — | — | WoodieCommodityChannelIndex | — | — |
| — | Wrmse † | — | — | — |
| — | — | YangZhangVolatility † | — | — |
| — | Yzv † | — | — | — |
| — | Yzvama † | — | — | — |
| — | — | ZDistanceFromVwapIndicator | — | — |
| — | — | ZeroLagSmoothedCycle | — | — |
| — | — | ZeroLagTripleExponentialMovingAverage | — | — |
| — | — | ZeroLowLagMovingAverage | — | — |
| — | Zldema † | — | — | — |
| — | Zltema † | — | — | — |
| — | Zscore | ZScore | — | — |
| — | Ztest † | — | — | — |
| — | — | ZweigMarketBreadthIndicator | — | — |
