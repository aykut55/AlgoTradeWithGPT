using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleMFIStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple MFI Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double oversold;
    private double overbought;
    private double midline;
    private double bandThreshold;
    private int retestLookback;
    private double retestBand;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] mfi = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        mfi = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        oversold = Oversold;
        overbought = Overbought;
        midline = Midline;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        retestBand = RetestBand;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period + 1;

        mfi = Indicators.VolumeInd.MFI(period);
        CheckSeries(barCount,
            (nameof(mfi), mfi));
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        TradeSignals result = TradeSignals.None;
        if (barIndex >= firstReadyBar)
            result = EvaluateSignals(barIndex);
        return result;
    }

    protected override void OnTerminate() => OnReset();

    #endregion

    #region Filters

    // Gün, saat ve seans filtreleri StrategyBase üzerinden uygulanır.

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        var signals = Trader.Signals;
        bool buy = false, sell = false;
        double currentMFI = mfi[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentMFI)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Oversold/overbought kesişimi
                    buy = CrossAbove(barIndex, mfi, oversold);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    buy = CrossAbove(barIndex, mfi, midline);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: MFI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = mfi[barIndex]     - mfi[barIndex - 1];
                        double slopePrev = mfi[barIndex - 1] - mfi[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: MFI konumu
                    buy = mfi[barIndex] > midline;
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double distance = currentMFI - midline;
                    if (distance > bandThreshold) buy = true;
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, mfi, oversold)
                            && currentMFI <= oversold + retestBand
                            && currentMFI > oversold)
                        {
                            buy = true;
                        }
                    }
                }
                else if (buyModeIndex == 6)
                {
                    // 6: Kesişim sonrası onay
                    if (barIndex >= confirmBars + 1)
                    {
                        int crossBar = barIndex - confirmBars;
                        bool stayedAbove = CrossAbove(crossBar, mfi, oversold);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= mfi[m] > oversold;
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: MFI eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool mfiRising = mfi[barIndex] > mfi[barIndex - slopeLookback];
                        if ((mfi[barIndex] > midline) && mfiRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Oversold/overbought kesişimi
                    sell = CrossBelow(barIndex, mfi, overbought);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: Orta hat kesişimi
                    sell = CrossBelow(barIndex, mfi, midline);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: MFI eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = mfi[barIndex]     - mfi[barIndex - 1];
                        double slopePrev = mfi[barIndex - 1] - mfi[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: MFI konumu
                    sell = mfi[barIndex] < midline;
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    double distance = currentMFI - midline;
                    if (distance < -bandThreshold) sell = true;
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, mfi, overbought)
                            && currentMFI >= overbought - retestBand
                            && currentMFI < overbought)
                        {
                            sell = true;
                        }
                    }
                }
                else if (sellModeIndex == 6)
                {
                    // 6: Kesişim sonrası onay
                    if (barIndex >= confirmBars + 1)
                    {
                        int crossBar = barIndex - confirmBars;
                        bool stayedBelow = CrossBelow(crossBar, mfi, overbought);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= mfi[m] < overbought;
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: MFI eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool mfiFalling = mfi[barIndex] < mfi[barIndex - slopeLookback];
                        if ((mfi[barIndex] < midline) && mfiFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 14);
    public double Oversold => GetArgument("Oversold", 20.0);
    public double Overbought => GetArgument("Overbought", 80.0);
    public double Midline => GetArgument("Midline", 50.0);
    public double BandThreshold => GetArgument("BandThreshold", 30.0);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public double RetestBand => GetArgument("RetestBand", 2.0);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("Oversold", "Aşırı satım", Oversold),
        new("Overbought", "Aşırı alım", Overbought),
        new("Midline", "Orta çizgi", Midline),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("RetestBand", "Yeniden sınama bandı", RetestBand),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Period >= 1 && Period <= 1000000 &&
        double.IsFinite(Oversold) &&
        double.IsFinite(Overbought) &&
        double.IsFinite(Midline) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        double.IsFinite(RetestBand) && RetestBand > 0 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        Oversold < Overbought;

    #endregion

    #region Indicators & Plots

    public double[] GetMFI() => mfi;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (mfi.Length > 0) indicators["MFI"] = mfi;
        return indicators;
    }

    #endregion
}

return new SimpleMFIStrategy();
