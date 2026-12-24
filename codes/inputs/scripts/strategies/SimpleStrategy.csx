using AlgoTrade.Core.Trading.Traders;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Indicators.Base;

public sealed class SimpleStrategy : StrategyBase
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private double[] _fastMa = Array.Empty<double>();
    private double[] _slowMa = Array.Empty<double>();
    private int _firstSignalBarIndex;

    public string MaType => GetArgument("MaType", "EMA").Trim().ToUpperInvariant();
    public string FastMaType => GetArgument("FastMaType", MaType).Trim().ToUpperInvariant();
    public string SlowMaType => GetArgument("SlowMaType", MaType).Trim().ToUpperInvariant();
    public int FastPeriod => GetArgument("FastEmaPeriod", 20);
    public int SlowPeriod => GetArgument("SlowEmaPeriod", 50);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters()
    {
        string[] methods = { "EMA", "SMA", "WMA" };
        return new StrategyParameter[]
        {
            new("FastMaType", "Hızlı ortalama", FastMaType, Choices: methods, AverageIndex: 0),
            new("FastEmaPeriod", "Hızlı periyot", FastPeriod, 1, 10000, AverageIndex: 0),
            new("SlowMaType", "Yavaş ortalama", SlowMaType, Choices: methods, AverageIndex: 1),
            new("SlowEmaPeriod", "Yavaş periyot", SlowPeriod, 1, 10000, AverageIndex: 1),
            new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue)
        };
    }

    public override bool IsValidParameterCombination()
    {
        return FastMaType is "EMA" or "SMA" or "WMA" &&
               SlowMaType is "EMA" or "SMA" or "WMA" &&
               FastPeriod > 0 && FastPeriod < SlowPeriod && FirstSignalBarIndex >= 0;
    }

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

    public override void Reset()
    {
        _fastMa = Array.Empty<double>();
        _slowMa = Array.Empty<double>();
        _firstSignalBarIndex = 0;
        _logger.WriteDetail("SimpleStrategy | Reset");
    }

    //Aykut Boorkmark 093 - Kapanışlardan hızlı ve yavaş MA serilerini bir kez hesapla.
    public override void Init(IReadOnlyList<StockData> bars)
    {
        int fastPeriod = FastPeriod;
        int slowPeriod = SlowPeriod;
        _firstSignalBarIndex = FirstSignalBarIndex;
        static MAMethod Method(string type) => type switch
        {
            "EMA" => MAMethod.EMA,
            "SMA" => MAMethod.SIMPLE,
            "WMA" => MAMethod.WMA,
            _ => throw new ArgumentException($"Unknown MaType: {type}")
        };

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

        _fastMa = Indicators.MA.Calculate(Closes, Method(FastMaType), fastPeriod);
        _slowMa = Indicators.MA.Calculate(Closes, Method(SlowMaType), slowPeriod);
        _logger.WriteDetail($"SimpleStrategy | Init | Trader=#{Trader.Id} | Bars={bars.Count} | Fast={FastMaType}({fastPeriod}) | Slow={SlowMaType}({slowPeriod}) | FirstSignalBarIndex={_firstSignalBarIndex}");
    }

    // Strategy modunda filtreleri burada özelleştirebiliriz.
    public override bool AllowEntry(PositionType direction, DateTime executionTime) =>
        (!Trader.Signals.DayFilterEnabled || dayFilterModeIndex != 0 || TradeFilter.IsDayAllowed(executionTime)) &&
        (!Trader.Signals.TimeFilterEnabled || timeFilterModeIndex != 0 || TradeFilter.IsTimeAllowed(executionTime));

    public override bool ShouldCloseSession(DateTime barOpen, DateTime barClose) =>
        TradeFilter.IsSessionEnd(barOpen, barClose);

    //Aykut Boorkmark 103 - Önceki ve güncel barda MA kesişimini kontrol et.
    public override TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar)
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

        if (buyModeIndex == 0)
        {
            buyEnabled = true;
            buyEnabled = buyEnabled && barIndex > 0 && barIndex >= _firstSignalBarIndex;
            buyEnabled = buyEnabled && _fastMa[barIndex - 1] <= _slowMa[barIndex - 1] && _fastMa[barIndex] > _slowMa[barIndex];
        }
        else
        {

        }

        if (sellModeIndex == 0)
        {
            sellEnabled = true;
            sellEnabled = sellEnabled && barIndex > 0 && barIndex >= _firstSignalBarIndex;
            sellEnabled = sellEnabled && _fastMa[barIndex - 1] >= _slowMa[barIndex - 1] && _fastMa[barIndex] < _slowMa[barIndex];
        }
        else
        {

        }

        if (IsExitManagedByStrategy)
        {
            if (Position.IsOpen)
            {
                if (takeProfitModeIndex == 0)
                {
                    takeProfitExitEnabled = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams, checkTakeProfit: true, checkStopLoss: false).HasValue;
                }
                else
                {

                }
            }
        }

        if (IsExitManagedByStrategy)
        {
            if (Position.IsOpen)
            {
                if (stopLossModeIndex == 0)
                {
                    stopLossExitEnabled = TakeProfitStopLoss.Evaluate(Position.Type, CurrentBar, barIndex, TradeParams, checkTakeProfit: false, checkStopLoss: true).HasValue;
                }
                else
                {

                }
            }
        }

        if (IsExitManagedByStrategy)
        {
            if (flatModeIndex == 0)
            {
                // Fiyat iki ortalama arasına döndüğünde açık pozisyonu kapat.
                flatEnabled = Trader.Position.IsOpen;
                flatEnabled = flatEnabled && Trader.CurrentBar.Close > Math.Min(_fastMa[barIndex], _slowMa[barIndex]);
                flatEnabled = flatEnabled && Trader.CurrentBar.Close < Math.Max(_fastMa[barIndex], _slowMa[barIndex]);
            }
            else
            {

            }
        }

        if (IsFilterManagedByStrategy)
        {
            if (skipModeIndex == 0)
            {
                // MA kesişimini değerlendirecek kadar veri yoksa bu barı pas geç.
                skipEnabled = barIndex == 0 || barIndex < _firstSignalBarIndex;
                skipEnabled = skipEnabled || !double.IsFinite(_fastMa[barIndex - 1]) || !double.IsFinite(_slowMa[barIndex - 1]);
                skipEnabled = skipEnabled || !double.IsFinite(_fastMa[barIndex]) || !double.IsFinite(_slowMa[barIndex]);
            }
            else
            {

            }
        }

        // İşlem filtreleri
        if (IsFilterManagedByStrategy)
        {
            if (dayFilterModeIndex == 0)
            {
                dayFilterEnabled = !TradeFilter.IsDayAllowed(Trader.BarCloseTime);
            }
            else
            {

            }

            if (timeFilterModeIndex == 0)
            {
                timeFilterEnabled = !TradeFilter.IsTimeAllowed(Trader.BarCloseTime);
            }
            else
            {

            }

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

        var signals = Trader.Signals;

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

        // Filtreleri kalan sinyallere uygula.
        if (sessionEndFilterEnabled || dayFilterEnabled || timeFilterEnabled)
        {
            buyEnabled = false;
            sellEnabled = false;
            flatEnabled = signals.FlatEnabled;

            if (sessionEndFilterEnabled)
                Trader.ReportStrategyBlock(EntryBlockReason.EndOfSession);
            else if (dayFilterEnabled)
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

        //Aykut Boorkmark 104 - Sinyali öncelik sırasına göre SingleTrader.Run metoduna döndür.
        if (skipEnabled)
        {
            return TradeSignals.Skip;
        }
        else if (flatEnabled)
        {
            return TradeSignals.Flat;
        }
        else if (takeProfitExitEnabled)
        {
            return TradeSignals.TakeProfit;
        }
        else if (stopLossExitEnabled)
        {
            return TradeSignals.StopLoss;
        }
        else if (buyEnabled)
        {
            return TradeSignals.Buy;
        }
        else if (sellEnabled)
        {
            return TradeSignals.Sell;
        }

        return TradeSignals.None;
    }

    //Aykut Boorkmark 112 - MA dizilerinin referanslarını bırak.
    public override void Terminate()
    {
        _fastMa = Array.Empty<double>();
        _slowMa = Array.Empty<double>();
        _logger.WriteDetail("SimpleStrategy | Terminate");
    }
}

//Aykut Boorkmark 088 - Script yeni SimpleStrategy nesnesini döndürür.
return new SimpleStrategy();
