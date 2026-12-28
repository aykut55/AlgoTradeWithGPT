using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class Strategy002_MaDamar : StrategyBase
{
    #region Identity

    public override string Name => "Strategy002 (MA Damar)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int fastPeriod;
    private int midPeriod;
    private int slowPeriod;
    private MAMethod maMethod;
    private PriceSource priceSource;
    private int slopeLookback;
    private int signalModeIndex;
    private int firstEntryModeIndex;
    private double takeProfitTL;
    private int triggerPeriod;
    private bool gunSonuKapat;
    private bool islemPenceresi;
    private TimeOnly pencereBaslangic;
    private TimeOnly pencereBitis;
    private double[] source = Array.Empty<double>();
    private double[] fastMA = Array.Empty<double>();
    private double[] midMA = Array.Empty<double>();
    private double[] slowMA = Array.Empty<double>();
    private double[] triggerMA = Array.Empty<double>();
    private int warmup;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        fastMA = Array.Empty<double>();
        midMA = Array.Empty<double>();
        slowMA = Array.Empty<double>();
        triggerMA = Array.Empty<double>();
        warmup = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        OnReset();
        fastPeriod = FastPeriod;
        midPeriod = MidPeriod;
        slowPeriod = SlowPeriod;
        maMethod = MaMethod;
        priceSource = Source;
        slopeLookback = SlopeLookback;
        signalModeIndex = SignalModeIndex;
        firstEntryModeIndex = FirstEntryModeIndex;
        takeProfitTL = TakeProfitTL;
        triggerPeriod = TriggerPeriod;
        gunSonuKapat = GunSonuKapat;
        islemPenceresi = IslemPenceresi;
        pencereBaslangic = PencereBaslangic;
        pencereBitis = PencereBitis;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        fastMA = Indicators.MA.Calculate(source, maMethod, fastPeriod);
        midMA = Indicators.MA.Calculate(source, maMethod, midPeriod);
        slowMA = Indicators.MA.Calculate(source, maMethod, slowPeriod);
        triggerMA = Indicators.MA.Calculate(source, maMethod, triggerPeriod);
        warmup = Math.Max(Math.Max(fastPeriod, midPeriod), Math.Max(slowPeriod, triggerPeriod)) + slopeLookback;
        CheckSeries(bars.Count,
            (nameof(source), source),
            (nameof(fastMA), fastMA),
            (nameof(midMA), midMA),
            (nameof(slowMA), slowMA),
            (nameof(triggerMA), triggerMA));
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        TradeSignals result = TradeSignals.None;
        if (barIndex >= warmup)
            result = EvaluateSignals(barIndex);
        return result;
    }

    protected override void OnTerminate() => OnReset();

    #endregion

    #region Filters

    // Bitiş saati hariçtir. Gün sonu kapanışı ayrıca seçilebilir.
    private bool OutsideWindow() => islemPenceresi &&
        (currentTime < pencereBaslangic || currentTime >= pencereBitis);

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        int buyMode = signalModeIndex >= 0 ? signalModeIndex : buyModeIndex;
        int sellMode = signalModeIndex >= 0 ? signalModeIndex : sellModeIndex;
        bool buy = DirectionFor(buyMode, barIndex) > 0;
        bool sell = DirectionFor(sellMode, barIndex) < 0;

        if (isSonYonF && firstEntryModeIndex == 1)
        {
            buy &= !isFirstOfDay && DirectionFor(buyMode, barIndex - 1) <= 0;
            sell &= !isFirstOfDay && DirectionFor(sellMode, barIndex - 1) >= 0;
        }
        else if (isSonYonF && firstEntryModeIndex == 2)
        {
            buy &= !isFirstOfDay && CrossAbove(barIndex, source, triggerMA);
            sell &= !isFirstOfDay && CrossBelow(barIndex, source, triggerMA);
        }

        CaptureRawStrategySignal(buy && !sell, sell && !buy);
        bool flat = OutsideWindow() || (gunSonuKapat && isLastOfDay);
        if (flat || (buy && sell))
            buy = sell = false;
        return ResolveSignals(barIndex, buy, sell, flat, netTarget: takeProfitTL);
    }

    private int DirectionFor(int mode, int i)
    {
        double price = source[i], fast = fastMA[i], mid = midMA[i], slow = slowMA[i];
        int direction = 0;
        if (double.IsFinite(price) && double.IsFinite(fast) && double.IsFinite(slow))
        {
            direction = mode switch
            {
                0 => Sign(price - fast),
                1 => Sign(price - slow),
                2 => Sign(fast - slow),
                3 => Sign(fast - fastMA[i - slopeLookback]),
                4 => Sign(slow - slowMA[i - slopeLookback]),
                5 when fast > mid && mid > slow => 1,
                5 when fast < mid && mid < slow => -1,
                _ => 0
            };
        }
        return direction;
    }

    private static int Sign(double value) => value > 0 ? 1 : value < 0 ? -1 : 0;

    #endregion

    #region Parameters

    public int FastPeriod => GetArgument("FastPeriod", 10);
    public int MidPeriod => GetArgument("MidPeriod", 20);
    public int SlowPeriod => GetArgument("SlowPeriod", 40);
    public MAMethod MaMethod => ReadEnum("MaMethod", MAMethod.EMA);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public int SlopeLookback => GetArgument("SlopeLookback", 1);
    public int SignalModeIndex => GetArgument("SignalModeIndex", 2);
    public int FirstEntryModeIndex => GetArgument("FirstEntryModeIndex", 0);
    public double TakeProfitTL => GetArgument("TakeProfitTL", 0.0);
    public int TriggerPeriod => GetArgument("TriggerPeriod", 5);
    public bool GunSonuKapat => GetArgument("GunSonuKapat", false);
    public bool IslemPenceresi => GetArgument("IslemPenceresi", false);
    public TimeOnly PencereBaslangic => GetArgument("PencereBaslangic", new TimeOnly(10, 0));
    public TimeOnly PencereBitis => GetArgument("PencereBitis", new TimeOnly(18, 0));

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("FastPeriod", "Hızlı periyot", FastPeriod, 1, 1000000),
        new("MidPeriod", "Orta periyot", MidPeriod, 1, 1000000),
        new("SlowPeriod", "Yavaş periyot", SlowPeriod, 1, 1000000),
        new("MaMethod", "Ortalama türü", MaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("SignalModeIndex", "Sinyal yöntemi", SignalModeIndex, -1, 5),
        new("FirstEntryModeIndex", "İlk giriş yöntemi", FirstEntryModeIndex, 0, 2),
        new("TakeProfitTL", "Net kâr hedefi (TL)", TakeProfitTL, 0),
        new("TriggerPeriod", "Tetik periyodu", TriggerPeriod, 1, 1000000),
        new("GunSonuKapat", "Gün sonunda kapat", GunSonuKapat),
        new("IslemPenceresi", "İşlem saatlerini uygula", IslemPenceresi),
        .. base.GetParameters()
    ];

    private bool ValidAverages()
    {
        int buyMode = SignalModeIndex >= 0 || !HasTrader ? SignalModeIndex : buyModeIndex;
        int sellMode = SignalModeIndex >= 0 || !HasTrader ? SignalModeIndex : sellModeIndex;
        bool stack = buyMode == 5 || sellMode == 5;
        bool pair = stack || buyMode == 2 || sellMode == 2;
        return (!pair || FastPeriod < SlowPeriod) && (!stack || (FastPeriod < MidPeriod && MidPeriod < SlowPeriod));
    }

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        ValidAverages() &&
        (!IslemPenceresi || PencereBaslangic < PencereBitis) &&
        FastPeriod is >= 1 and <= 1000000 &&
        MidPeriod is >= 1 and <= 1000000 &&
        SlowPeriod is >= 1 and <= 1000000 &&
        Enum.IsDefined(MaMethod) &&
        Enum.IsDefined(Source) &&
        SlopeLookback is >= 1 and <= 1000000 &&
        SignalModeIndex is >= -1 and <= 5 &&
        FirstEntryModeIndex is >= 0 and <= 2 &&
        double.IsFinite(TakeProfitTL) && TakeProfitTL >= 0 &&
        TriggerPeriod is >= 1 and <= 1000000;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var plots = new Dictionary<string, double[]>();
        if (fastMA.Length > 0) plots[$"Fast MA ({fastPeriod})"] = fastMA;
        if (midMA.Length > 0 && (signalModeIndex == 5 ||
            (signalModeIndex < 0 && (buyModeIndex == 5 || sellModeIndex == 5))))
            plots[$"Mid MA ({midPeriod})"] = midMA;
        if (slowMA.Length > 0) plots[$"Slow MA ({slowPeriod})"] = slowMA;
        return plots;
    }

    #endregion
}

return new Strategy002_MaDamar();
