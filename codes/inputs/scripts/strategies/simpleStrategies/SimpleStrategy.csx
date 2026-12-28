using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;

public sealed class SimpleStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple Strategy";

    public override string Version => "1.0.0";

    public override string VersionDate => "2026.12.24 22:39:30";

    #endregion

    #region Fields

    private readonly LogManager _logger = LogManager.GetInstance();

    private double[] _source = Array.Empty<double>();

    private double[] _fastMa = Array.Empty<double>();

    private double[] _slowMa = Array.Empty<double>();

    private int _firstSignalBarIndex;

    private int _firstReadyBar;

    private double _bandThreshold;
    private int _retestLookback;
    private int _confirmBars;
    private int _slopeLookback;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        _source = Array.Empty<double>();
        _fastMa = Array.Empty<double>();
        _slowMa = Array.Empty<double>();
        _firstSignalBarIndex = _firstReadyBar = 0;
        _bandThreshold = 0;
        _retestLookback = _confirmBars = _slopeLookback = 0;
        _logger.WriteDetail("SimpleStrategy | Reset");
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        _source = Array.Empty<double>();

        _fastMa = Array.Empty<double>();

        _slowMa = Array.Empty<double>();

        int fastPeriod = FastPeriod;

        int slowPeriod = SlowPeriod;

        _firstSignalBarIndex = FirstSignalBarIndex;

        _firstReadyBar = Math.Max(fastPeriod, slowPeriod);

        _bandThreshold = BandThreshold;
        _retestLookback = RetestLookback;
        _confirmBars = ConfirmBars;
        _slopeLookback = SlopeLookback;

        static MAMethod Method(string type) => type switch
        {
            "EMA" => MAMethod.EMA,
            "SMA" => MAMethod.SIMPLE,
            "WMA" => MAMethod.WMA,
            _ => throw new ArgumentException($"Unknown MaType: {type}")
        };

        /*
        startTime            = TimeOnly.ParseExact("10:05:00", "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        stopTime             = TimeOnly.ParseExact("16:45:00", "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        triggerTime          = TimeOnly.ParseExact("14:07:00", "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        startDay             = default;
        stopDay              = default;
        isTimeEnabled        = false;
        isDayEnabled         = false;
        isTriggerTimeEnabled = false;
        */

        // Hızlı prototip: tüm koşum için istediğin satırın başındaki // işaretini kaldır.
        // Trader.Signals değişiklikleri Reset ve Init sonrasında da ayarlar yeniden yüklenene kadar korunur.
        // Trader.Signals.BuyEnabled = true;
        // Trader.Signals.SellEnabled = false;
        // Trader.Signals.TakeProfitEnabled = false;
        // Trader.Signals.StopLossEnabled = true;
        // Trader.Signals.FlatEnabled = false;
        // Trader.Signals.SkipEnabled = false;
        // Trader.Signals.BuyModeIndex = 0;
        // Trader.Signals.SellModeIndex = -1;

        // Filtre örnekleri (Strategy): denemek istediğin bloğu yorumdan çıkar.
        // Gün: yalnızca pazartesi ve cuma işlem yap.
        // TradeFilter.Days = new[] { DayOfWeek.Monday, DayOfWeek.Friday };
        // TradeFilter.FilterDays = true;
        // Trader.Signals.DayFilterModeIndex = 0;
        // Trader.Signals.DayFilterEnabled = true;

        // Saat: 10:00 dahil, 17:30 hariç. Kapatmak için FilterTime = false yap.
        // TradeFilter.Start = new TimeOnly(10, 0);
        // TradeFilter.End = new TimeOnly(17, 30);
        // TradeFilter.IncludeStart = true;
        // TradeFilter.IncludeEnd = false;
        // TradeFilter.FilterTime = true;
        // Trader.Signals.TimeFilterModeIndex = 0;
        // Trader.Signals.TimeFilterEnabled = true;

        // Seans: zorunlu kapanışı CloseAtSessionEnd yönetir.
        // TradeFilter.SessionEnd = new TimeOnly(18, 0);
        // TradeFilter.CloseAtSessionEnd = true;
        // Trader.Signals.SessionEndFilterModeIndex = 0;
        // Trader.Signals.SessionEndFilterEnabled = true;

        // Yön: Long girişine izin ver, Short girişini engelle.
        // TradeParams.EnableLong = true;
        // TradeParams.EnableShort = false;

        // Alternatif: gün filtresinin sonucunu yok say, saat filtresini hesaplama.
        // Trader.Signals.DayFilterEnabled = false;
        // Trader.Signals.TimeFilterModeIndex = -1;

        int barCount = bars.Count;
        PriceSource priceSource = Source;
        double[] source = Indicators.Trend.ResolvePriceSource(priceSource);
        try
        {
            double[] fastMA = Indicators.MA.Calculate(source, Method(FastMaType), fastPeriod);
            double[] slowMA = Indicators.MA.Calculate(source, Method(SlowMaType), slowPeriod);
            bool allSeriesLengthsMatch = fastMA.Length == barCount &&
                                         slowMA.Length == barCount &&
                                         source.Length == barCount;
            if (!allSeriesLengthsMatch)
            {
                throw new InvalidOperationException(
                    $"Seri uzunlukları uyuşmuyor (barCount={barCount}): " +
                    $"fastMA={fastMA.Length}, slowMA={slowMA.Length}, source={source.Length}");
            }

            _source = source;
            _fastMa = fastMA;
            _slowMa = slowMA;
        }
        catch (NotImplementedException)
        {
            _logger.WriteWarning($"SimpleStrategy | MA hesaplaması uygulanmamış | Fast={FastMaType} | Slow={SlowMaType}");
            throw;
        }
        _logger.WriteDetail($"SimpleStrategy | Init | Trader=#{Trader.Id} | Bars={bars.Count} | Source={priceSource} | Fast={FastMaType}({fastPeriod}) | Slow={SlowMaType}({slowPeriod}) | FirstSignalBarIndex={_firstSignalBarIndex}");
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        // StrategyBase.Run bu noktadan önce ResolveRunContext(barIndex) çağırır.
        TradeSignals signal = TradeSignals.None;
        if (barIndex >= _firstReadyBar)
        {
            signal = EvaluateSignals(barIndex);
        }
        return signal;
    }

    protected override void OnTerminate()
    {
        _source = Array.Empty<double>();
        _fastMa = Array.Empty<double>();
        _slowMa = Array.Empty<double>();
        _logger.WriteDetail("SimpleStrategy | Terminate");
    }

    #endregion

    #region Filters

    // Gün, saat ve seans kuralları StrategyBase'ten gelir. Özel kurallar burada override edilebilir.

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        // Bu barın sinyal adayları. İzinler ve öncelik sırası aşağıda uygulanır.
        bool buyEnabled              = false;       // true ise Al koşulu sağlandı.
        bool sellEnabled             = false;       // true ise Sat koşulu sağlandı.
        bool takeProfitExitEnabled   = false;       // true ise kâr al seviyesi tetiklendi.
        bool stopLossExitEnabled     = false;       // true ise zarar kes seviyesi tetiklendi.
        bool flatEnabled             = false;       // true ise açık pozisyonu kapatma koşulu sağlandı.
        bool skipEnabled             = false;       // true ise strateji bu barı pas geçmek istiyor.

        // JSON'daki Signals.*FilterEnabled filtreye izin verir. Buradaki true ise engel oluştuğunu gösterir.
        bool dayFilterEnabled        = false;       // true ise işlem günü izin verilen günlerin dışında.
        bool timeFilterEnabled       = false;       // true ise bar kapanışı işlem saatlerinin dışında.
        bool sessionEndFilterEnabled = false;       // true ise seans sonuna ulaşıldı, yeni giriş engellenir.
        bool longBlocked             = false;       // true ise Al sinyali var ama Long açmak yasak.
        bool shortBlocked            = false;       // true ise Sat sinyali var ama Short açmak yasak.
        // ************************************************************************************************************************

        var signals = Trader.Signals;
        double currentPrice  = _source[barIndex];
        double prevPrice     = _source[barIndex - 1];
        double currentFastMA = _fastMa[barIndex];
        double prevFastMA    = _fastMa[barIndex - 1];
        double currentSlowMA = _slowMa[barIndex];
        double prevSlowMA    = _slowMa[barIndex - 1];

        // currentTime, currentDate, isWithinTimeWindow, isWithinDayWindow ve isTriggerTime hazır.
             if (isOneMinute)       { }
        else if (isFiveMinute)      { }
        else if (isOneHour)         { }
        else if (isFourHour)        { }
        else if (isOneDay)          { }

        if (isFirstOfDay)           { }
        if (isLastOfDay)            { }
        if (isFirstOfWeek)          { }
        if (isFirstOfMonth)         { }

             if (isSonYonA)         { }
        else if (isSonYonS)         { }
        else if (isSonYonF)         { }
        // ************************************************************************************************************************

        if (signals.BuyEnabled && barIndex >= _firstSignalBarIndex)
        {
            if (buyModeIndex == 0)
            {
                // 0: Hızlı ortalama yavaş ortalamayı yukarı keser.
                buyEnabled = prevFastMA <= prevSlowMA && currentFastMA > currentSlowMA;
            }
            else if (buyModeIndex == 1)
            {
                // 1: Fiyat hızlı ortalamayı yukarı keser.
                buyEnabled = prevPrice <= prevFastMA && currentPrice > currentFastMA;
            }
            else if (buyModeIndex == 2)
            {
                // 2: Yavaş ortalamanın eğimi yukarı döner.
                buyEnabled = barIndex >= 2 && prevSlowMA <= _slowMa[barIndex - 2] && currentSlowMA > prevSlowMA;
            }
            else if (buyModeIndex == 3)
            {
                // 3: Hızlı ortalama yavaş ortalamanın üstünde kalır.
                buyEnabled = currentFastMA > currentSlowMA;
            }
            else if (buyModeIndex == 4)
            {
                // 4: Ortalamalar arasındaki yönlü uzaklık eşiği aşar.
                buyEnabled = currentSlowMA != 0 && (currentFastMA - currentSlowMA) / currentSlowMA > _bandThreshold;
            }
            else if (buyModeIndex == 5)
            {
                // 5: Önceki barlardaki kesişimden sonra yavaş ortalama tekrar sınanır.
                if (CurrentBar.Low <= currentSlowMA && currentPrice > currentSlowMA)
                {
                    for (int k = Math.Max(1, barIndex - _retestLookback); k < barIndex && !buyEnabled; k++)
                        buyEnabled = _fastMa[k - 1] <= _slowMa[k - 1] && _fastMa[k] > _slowMa[k];
                }
            }
            else if (buyModeIndex == 6)
            {
                // 6: Kesişimden sonra onay süresince yön korunur.
                int crossBar = barIndex - _confirmBars;
                buyEnabled = crossBar >= 1 && _fastMa[crossBar - 1] <= _slowMa[crossBar - 1] &&
                              _fastMa[crossBar] > _slowMa[crossBar];
                for (int k = crossBar + 1; buyEnabled && k <= barIndex; k++)
                    buyEnabled = _fastMa[k] > _slowMa[k];
            }
            else if (buyModeIndex == 7)
            {
                // 7: Hızlı ortalamanın konumu ve eğimi aynı yöndedir.
                buyEnabled = barIndex >= _slopeLookback && currentFastMA > currentSlowMA && currentFastMA > _fastMa[barIndex - _slopeLookback];
            }
        }

        if (signals.SellEnabled && barIndex >= _firstSignalBarIndex)
        {
            if (sellModeIndex == 0)
            {
                // 0: Hızlı ortalama yavaş ortalamayı aşağı keser.
                sellEnabled = prevFastMA >= prevSlowMA && currentFastMA < currentSlowMA;
            }
            else if (sellModeIndex == 1)
            {
                // 1: Fiyat hızlı ortalamayı aşağı keser.
                sellEnabled = prevPrice >= prevFastMA && currentPrice < currentFastMA;
            }
            else if (sellModeIndex == 2)
            {
                // 2: Yavaş ortalamanın eğimi aşağı döner.
                sellEnabled = barIndex >= 2 && prevSlowMA >= _slowMa[barIndex - 2] && currentSlowMA < prevSlowMA;
            }
            else if (sellModeIndex == 3)
            {
                // 3: Hızlı ortalama yavaş ortalamanın altında kalır.
                sellEnabled = currentFastMA < currentSlowMA;
            }
            else if (sellModeIndex == 4)
            {
                // 4: Ortalamalar arasındaki yönlü uzaklık eşiği aşar.
                sellEnabled = currentSlowMA != 0 && (currentFastMA - currentSlowMA) / currentSlowMA < -_bandThreshold;
            }
            else if (sellModeIndex == 5)
            {
                // 5: Önceki barlardaki kesişimden sonra yavaş ortalama tekrar sınanır.
                if (CurrentBar.High >= currentSlowMA && currentPrice < currentSlowMA)
                {
                    for (int k = Math.Max(1, barIndex - _retestLookback); k < barIndex && !sellEnabled; k++)
                        sellEnabled = _fastMa[k - 1] >= _slowMa[k - 1] && _fastMa[k] < _slowMa[k];
                }
            }
            else if (sellModeIndex == 6)
            {
                // 6: Kesişimden sonra onay süresince yön korunur.
                int crossBar = barIndex - _confirmBars;
                sellEnabled = crossBar >= 1 && _fastMa[crossBar - 1] >= _slowMa[crossBar - 1] &&
                              _fastMa[crossBar] < _slowMa[crossBar];
                for (int k = crossBar + 1; sellEnabled && k <= barIndex; k++)
                    sellEnabled = _fastMa[k] < _slowMa[k];
            }
            else if (sellModeIndex == 7)
            {
                // 7: Hızlı ortalamanın konumu ve eğimi aynı yöndedir.
                sellEnabled = barIndex >= _slopeLookback && currentFastMA < currentSlowMA && currentFastMA < _fastMa[barIndex - _slopeLookback];
            }
        }

        if (IsExitManagedByStrategy)
        {
            if (Position.IsOpen)
            {
                if (takeProfitModeIndex == 0)
                {
                    // 0: TradeParams ile yapılandırılan çıkış
                    takeProfitExitEnabled = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams, checkTakeProfit: true, checkStopLoss: false).HasValue;
                }
                else if (takeProfitModeIndex == 1)
                {
                    // 1: Tutar, kademeli
                    takeProfitExitEnabled = TakeProfitAmountSteps(TP.AmountStepStart, TP.AmountStepEnd, TP.AmountStepMultiplier);
                }
                else if (takeProfitModeIndex == 2)
                {
                    // 2: Yüzde, kademeli
                    takeProfitExitEnabled = TakeProfitPercentSteps(TP.PercentStepStart, TP.PercentStepEnd, TP.PercentStepMultiplier);
                }
                else if (takeProfitModeIndex == 3)
                {
                    // 3: Tutar, tek seviye kesişimi
                    takeProfitExitEnabled = TakeProfitAmountCross(TP.AmountCross);
                }
                else if (takeProfitModeIndex == 4)
                {
                    // 4: Giriş fiyatına göre yüzde, tek seviye
                    takeProfitExitEnabled = TakeProfitPricePercent(TP.PricePercent);
                }
                else if (takeProfitModeIndex == 5)
                {
                    // 5: Anlık pozisyon kâr/zararı, tutar
                    takeProfitExitEnabled = TakeProfitByPnlAmount(TP.PnlAmount);
                }
                else if (takeProfitModeIndex == 6)
                {
                    // 6: Anlık pozisyon kâr/zararı, yüzde
                    takeProfitExitEnabled = TakeProfitByPnlPercent(TP.PnlPercent);
                }
            }
        }

        if (IsExitManagedByStrategy)
        {
            if (Position.IsOpen)
            {
                if (stopLossModeIndex == 0)
                {
                    // 0: TradeParams ile yapılandırılan çıkış
                    stopLossExitEnabled = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams, checkTakeProfit: false, checkStopLoss: true).HasValue;
                }
                else if (stopLossModeIndex == 1)
                {
                    // 1: Tutar, kademeli
                    stopLossExitEnabled = StopLossAmountSteps(SL.AmountStepStart, SL.AmountStepEnd, SL.AmountStepMultiplier);
                }
                else if (stopLossModeIndex == 2)
                {
                    // 2: Yüzde, kademeli
                    stopLossExitEnabled = StopLossPercentSteps(SL.PercentStepStart, SL.PercentStepEnd, SL.PercentStepMultiplier);
                }
                else if (stopLossModeIndex == 3)
                {
                    // 3: Tutar, tek seviye kesişimi
                    stopLossExitEnabled = StopLossAmountCross(SL.AmountCross);
                }
                else if (stopLossModeIndex == 4)
                {
                    // 4: Giriş fiyatına göre yüzde, tek seviye
                    stopLossExitEnabled = StopLossPricePercent(SL.PricePercent);
                }
                else if (stopLossModeIndex == 5)
                {
                    // 5: Anlık pozisyon kâr/zararı, tutar
                    stopLossExitEnabled = StopLossByPnlAmount(SL.PnlAmount);
                }
                else if (stopLossModeIndex == 6)
                {
                    // 6: Anlık pozisyon kâr/zararı, yüzde
                    stopLossExitEnabled = StopLossByPnlPercent(SL.PnlPercent);
                }
            }
        }

        if (IsExitManagedByStrategy)
        {
            if (flatModeIndex == 0)
            {
                // Fiyat iki ortalama arasına döndüğünde açık pozisyonu kapat.
                flatEnabled = Trader.Position.IsOpen;
                flatEnabled = flatEnabled && Trader.CurrentBar.Close > Math.Min(currentFastMA, currentSlowMA);
                flatEnabled = flatEnabled && Trader.CurrentBar.Close < Math.Max(currentFastMA, currentSlowMA);
            }
            else
            {

            }
        }

        CaptureRawStrategySignal(buyEnabled, sellEnabled, flatEnabled);

        if (IsFilterManagedByStrategy)
        {
            if (skipModeIndex == 0)
            {
                // MA kesişimini değerlendirecek kadar veri yoksa bu barı pas geç.
                skipEnabled = barIndex == 0 || barIndex < _firstSignalBarIndex;
                skipEnabled = skipEnabled || !double.IsFinite(prevFastMA) || !double.IsFinite(prevSlowMA);
                skipEnabled = skipEnabled || !double.IsFinite(currentFastMA) || !double.IsFinite(currentSlowMA);
            }
            else
            {

            }
        }
        // ************************************************************************************************************************

        // İşlem filtreleri
        if (IsFilterManagedByStrategy)
        {
            dayFilterEnabled = !IsTradingDay(Trader.BarCloseTime);
            timeFilterEnabled = !IsTradingTime(Trader.BarCloseTime);

            if (sessionEndFilterModeIndex == 0)
            {
                sessionEndFilterEnabled = Trader.SessionEnded;
            }
            else
            {

            }

            if (longFilterModeIndex == 0)
            {
                longBlocked = buyEnabled && !TradeParams.EnableLong;
            }
            else
            {

            }

            if (shortFilterModeIndex == 0)
            {
                shortBlocked = sellEnabled && !TradeParams.EnableShort;
            }
            else
            {

            }
        }
        // ************************************************************************************************************************

        // Dışarıdan kapatılan sinyalleri öncelik sırasından çıkar.
        if (!signals.BuyEnabled)              buyEnabled              = false;
        if (!signals.SellEnabled)             sellEnabled             = false;
        if (!signals.TakeProfitEnabled)       takeProfitExitEnabled   = false;
        if (!signals.StopLossEnabled)         stopLossExitEnabled     = false;
        if (!signals.FlatEnabled)             flatEnabled             = false;
        if (!signals.SkipEnabled)             skipEnabled             = false;

        // Dışarıdan kapatılan filtreleri bu bar için devre dışı bırak.
        if (!signals.DayFilterEnabled)        dayFilterEnabled        = false;
        if (!signals.TimeFilterEnabled)       timeFilterEnabled       = false;
        if (!signals.SessionEndFilterEnabled) sessionEndFilterEnabled = false;
        // ************************************************************************************************************************

        // Hızlı prototip: yalnızca bu barın sinyal ve filtre sonuçlarını değiştir.
        // Aşağıdaki filtreler ve emir anındaki kontroller geçerlidir.

        // Sinyal örnekleri
        // if (barIndex < 1000)
        // {
        //     buyEnabled = false;
        //     sellEnabled = false;
        // }

        // if (Trader.CurrentBar.Close < 1000)
        // {
        //     sellEnabled = false;
        //     takeProfitExitEnabled = false;
        // }

        // Filtre örnekleri
        // if (barIndex == 1000)
        //     timeFilterEnabled = false;

        // if (barIndex == 1500)
        //     timeFilterEnabled = true;
        // ************************************************************************************************************************

        // Filtreleri kalan sinyallere uygula.
        bool outsideDay = !isWithinDayWindow;
        bool outsideTime = !isWithinTimeWindow;
        if (sessionEndFilterEnabled || dayFilterEnabled || timeFilterEnabled || outsideDay || outsideTime)
        {
            buyEnabled = false;
            sellEnabled = false;
            flatEnabled = signals.FlatEnabled;

            if (sessionEndFilterEnabled)
                Trader.ReportStrategyBlock(EntryBlockReason.EndOfSession);
            else if (dayFilterEnabled || outsideDay)
                Trader.ReportStrategyBlock(EntryBlockReason.Day);
            else
                Trader.ReportStrategyBlock(EntryBlockReason.Time);
        }
        else if (buyEnabled && longBlocked)
        {
            buyEnabled = false;
            flatEnabled |= signals.FlatEnabled && Position.Type == PositionType.Short;
            Trader.ReportStrategyBlock(EntryBlockReason.LongDisabled);
        }
        else if (sellEnabled && shortBlocked)
        {
            sellEnabled = false;
            flatEnabled |= signals.FlatEnabled && Position.Type == PositionType.Long;
            Trader.ReportStrategyBlock(EntryBlockReason.ShortDisabled);
        }
        // ************************************************************************************************************************

        TradeSignals result = TradeSignals.None;
        if (skipEnabled)
        {
            result = TradeSignals.Skip;
        }
        else if (flatEnabled)
        {
            result = TradeSignals.Flat;
        }
        else if (takeProfitExitEnabled)
        {
            result = TradeSignals.TakeProfit;
        }
        else if (stopLossExitEnabled)
        {
            result = TradeSignals.StopLoss;
        }
        else if (buyEnabled)
        {
            result = TradeSignals.Buy;
        }
        else if (sellEnabled)
        {
            result = TradeSignals.Sell;
        }

        return result;
        // ************************************************************************************************************************
    }

    #endregion

    #region Parameters

    public string MaType => GetArgument("MaType", "EMA").Trim().ToUpperInvariant();

    public string FastMaType => GetArgument("FastMaType", MaType).Trim().ToUpperInvariant();

    public string SlowMaType => GetArgument("SlowMaType", MaType).Trim().ToUpperInvariant();

    public int FastPeriod => GetArgument("FastEmaPeriod", 20);

    public int SlowPeriod => GetArgument("SlowEmaPeriod", 50);

    public PriceSource Source => Enum.Parse<PriceSource>(GetArgument("PriceSource", "Close"), ignoreCase: true);

    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);

    public override IReadOnlyList<StrategyParameter> GetParameters()
    {
        string[] methods = { "EMA", "SMA", "WMA" };
        var fields = new List<StrategyParameter>
        {
            new("FastMaType", "Hızlı ortalama", FastMaType, Choices: methods, AverageIndex: 0),
            new("FastEmaPeriod", "Hızlı periyot", FastPeriod, 1, 10000, AverageIndex: 0),
            new("SlowMaType", "Yavaş ortalama", SlowMaType, Choices: methods, AverageIndex: 1),
            new("SlowEmaPeriod", "Yavaş periyot", SlowPeriod, 1, 10000, AverageIndex: 1),
            new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
            new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue)
        };
        bool Uses(int mode) => HasTrader && ((Trader.Signals.BuyEnabled && buyModeIndex == mode) ||
                               (Trader.Signals.SellEnabled && sellModeIndex == mode));
        if (Uses(4)) fields.Add(new("BandThreshold", "Bant oranı", BandThreshold, 0));
        if (Uses(5)) fields.Add(new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, int.MaxValue));
        if (Uses(6)) fields.Add(new("ConfirmBars", "Onay barı", ConfirmBars, 1, int.MaxValue));
        if (Uses(7)) fields.Add(new("SlopeLookback", "Eğim barı", SlopeLookback, 1, int.MaxValue));
        fields.AddRange(base.GetParameters());
        return fields;
    }

    public override bool IsValidParameterCombination()
    {
        return base.IsValidParameterCombination() &&
               double.IsFinite(BandThreshold) && BandThreshold >= 0 &&
               RetestLookback > 0 && ConfirmBars > 0 && SlopeLookback > 0 &&
               Enum.TryParse<PriceSource>(GetArgument("PriceSource", "Close"), true, out var source) &&
               Enum.IsDefined(source) &&
               FastMaType is "EMA" or "SMA" or "WMA" &&
               SlowMaType is "EMA" or "SMA" or "WMA" &&
               FastPeriod > 0 && FastPeriod < SlowPeriod && FirstSignalBarIndex >= 0;
    }

    #endregion

    #region Indicators & Plots

    public double[] GetFastMA() => _fastMa;

    public double[] GetSlowMA() => _slowMa;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (_fastMa.Length > 0)
            indicators[$"{FastMaType}({FastPeriod})"] = GetFastMA();
        if (_slowMa.Length > 0)
            indicators[$"{SlowMaType}({SlowPeriod})"] = GetSlowMA();

        return indicators;
    }

    #endregion
}

return new SimpleStrategy();
