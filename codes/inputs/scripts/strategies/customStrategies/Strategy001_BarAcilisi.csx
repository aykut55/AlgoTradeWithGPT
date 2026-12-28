using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class Strategy001_BarAcilisi : StrategyBase
{
    #region Identity

    public override string Name => "Strategy001 (Bar Acilisi)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int adxPeriod;
    private double adxThreshold;
    private int nthBar;
    private double[] adx = Array.Empty<double>();
    private double[] opening = Array.Empty<double>();
    private int dayStart;
    private double dayOpen;
    private double triggerOpen;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        adx = Array.Empty<double>();
        opening = Array.Empty<double>();
        dayStart = 0;
        dayOpen = triggerOpen = double.NaN;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        OnReset();
        adxPeriod = AdxPeriod;
        adxThreshold = AdxThreshold;
        nthBar = NthBar;
        triggerTime = TriggerTime;
        isTriggerTimeEnabled = IsTriggerTimeEnabled;
        startTime = StartTime;
        stopTime = StopTime;
        isTimeEnabled = IsTimeEnabled;

        adx = Indicators.Trend.ADX(adxPeriod);
        opening = new double[bars.Count];
        Array.Fill(opening, double.NaN);
        CheckSeries(bars.Count,
            (nameof(adx), adx),
            (nameof(opening), opening));
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        return EvaluateSignals(barIndex);
    }

    protected override void OnTerminate() => OnReset();

    #endregion

    #region Filters

    // İşlem günü ve saat kontrolleri StrategyBase üzerinden uygulanır.

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        if (isFirstOfDay || double.IsNaN(dayOpen))
        {
            dayStart = barIndex;
            dayOpen = CurrentBar.Open;
            triggerOpen = double.NaN;
        }
        if (isTriggerTime)
            triggerOpen = CurrentBar.Open;
        opening[barIndex] = dayOpen;

        bool buy = false, sell = false;
        if (barIndex > 0)
        {
            bool nth = barIndex - dayStart + 1 == nthBar;
            double close = CurrentBar.Close;
            // Referansın 4 numaralı yöntemi ayrılmıştır. ADX giriş filtresi uygulanmaz.
            buy = buyModeIndex switch
            {
                0 => close > dayOpen,
                1 => CrossAbove(barIndex, Closes, dayOpen),
                2 => nth && CrossAbove(barIndex, Closes, dayOpen),
                3 => CrossAbove(barIndex, Closes, triggerOpen),
                5 => CurrentBar.High > dayOpen,
                6 => isFirstOfDay && dayOpen > Closes[barIndex - 1],
                7 => close > dayOpen,
                _ => false
            };
            sell = sellModeIndex switch
            {
                0 => close < dayOpen,
                1 => CrossBelow(barIndex, Closes, dayOpen),
                2 => nth && CrossBelow(barIndex, Closes, dayOpen),
                3 => CrossBelow(barIndex, Closes, triggerOpen),
                5 => CurrentBar.Low < dayOpen,
                6 => isFirstOfDay && dayOpen < Closes[barIndex - 1],
                7 => close < dayOpen,
                _ => false
            };
        }
        CaptureRawStrategySignal(buy, sell);
        if (!isWithinTimeWindow)
        {
            if (buyModeIndex == 7) buy = false;
            if (sellModeIndex == 7) sell = false;
        }
        return barIndex == 0 ? TradeSignals.None : ResolveSignals(barIndex, buy, sell);
    }

    #endregion

    #region Parameters

    public int AdxPeriod => GetArgument("AdxPeriod", 14);
    public double AdxThreshold => GetArgument("AdxThreshold", 25.0);
    public int NthBar => GetArgument("NthBar", 3);
    public TimeOnly TriggerTime => GetArgument("TriggerTime", new TimeOnly(10, 0));
    public bool IsTriggerTimeEnabled => GetArgument("IsTriggerTimeEnabled", false);
    public TimeOnly StartTime => GetArgument("StartTime", new TimeOnly(10, 5));
    public TimeOnly StopTime => GetArgument("StopTime", new TimeOnly(16, 45));
    public bool IsTimeEnabled => GetArgument("IsTimeEnabled", false);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("AdxPeriod", "ADX periyodu", AdxPeriod, 1, 1000000),
        new("AdxThreshold", "ADX eşiği", AdxThreshold, 0),
        new("NthBar", "Günün kaçıncı barı", NthBar, 1, 1000000),
        new("IsTriggerTimeEnabled", "Tetik saatini kullan", IsTriggerTimeEnabled),
        new("IsTimeEnabled", "Saat aralığını uygula", IsTimeEnabled),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        AdxPeriod is >= 1 and <= 1000000 &&
        double.IsFinite(AdxThreshold) && AdxThreshold >= 0 &&
        NthBar is >= 1 and <= 1000000;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var plots = new Dictionary<string, double[]>();
        if (opening.Length > 0) plots["Gün açılışı"] = opening;
        return plots;
    }

    #endregion
}

return new Strategy001_BarAcilisi();
