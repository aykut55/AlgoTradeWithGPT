using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleMavilimWStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple MavilimW Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int param1;
    private int param2;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] mavilimW = Array.Empty<double>();
    private double[] trendline = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        mavilimW = Array.Empty<double>();
        trendline = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        param1 = Param1;
        param2 = Param2;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = 100;

        var mavilimWResult = Indicators.Trend.MavilimW(param1, param2);
        mavilimW  = mavilimWResult.MavilimW;
        trendline = mavilimWResult.Trendline;
        CheckSeries(barCount,
            (nameof(mavilimW), mavilimW),
            (nameof(trendline), trendline));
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
        double currentPrice = Closes[barIndex];
        double currentMavilim = mavilimW[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentMavilim)))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                {
                    // 0: Fiyat-MavilimW kırılımı
                    buy = CrossAbove(barIndex, Closes, mavilimW);
                }
                else if (buyModeIndex == 1)
                {
                    // 1: MavilimW-Trendline kesişimi
                    buy = CrossAbove(barIndex, mavilimW, trendline);
                }
                else if (buyModeIndex == 2)
                {
                    // 2: MavilimW eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = mavilimW[barIndex]     - mavilimW[barIndex - 1];
                        double slopePrev = mavilimW[barIndex - 1] - mavilimW[barIndex - 2];
                        if (slopePrev <= 0.0 && slopeNow > 0.0) buy = true;
                    }
                }
                else if (buyModeIndex == 3)
                {
                    // 3: MavilimW konumu
                    buy = Closes[barIndex] > mavilimW[barIndex];
                }
                else if (buyModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentMavilim != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentMavilim) / currentMavilim;
                        if (distanceRatio > bandThreshold) buy = true;
                    }
                }
                else if (buyModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barLow = CurrentBar.Low;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!buy && CrossAbove(m, Closes, mavilimW)
                            && barLow <= currentMavilim
                            && currentPrice > currentMavilim)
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
                        bool stayedAbove = CrossAbove(crossBar, Closes, mavilimW);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedAbove &= Closes[m] > mavilimW[m];
                        }
                        if (stayedAbove) buy = true;
                    }
                }
                else if (buyModeIndex == 7)
                {
                    // 7: Fiyat eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool priceRising = Closes[barIndex] > Closes[barIndex - slopeLookback];
                        if ((Closes[barIndex] > mavilimW[barIndex]) && priceRising) buy = true;
                    }
                }
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                {
                    // 0: Fiyat-MavilimW kırılımı
                    sell = CrossBelow(barIndex, Closes, mavilimW);
                }
                else if (sellModeIndex == 1)
                {
                    // 1: MavilimW-Trendline kesişimi
                    sell = CrossBelow(barIndex, mavilimW, trendline);
                }
                else if (sellModeIndex == 2)
                {
                    // 2: MavilimW eğim dönüşü
                    if (barIndex >= 2)
                    {
                        double slopeNow  = mavilimW[barIndex]     - mavilimW[barIndex - 1];
                        double slopePrev = mavilimW[barIndex - 1] - mavilimW[barIndex - 2];
                        if (slopePrev >= 0.0 && slopeNow < 0.0) sell = true;
                    }
                }
                else if (sellModeIndex == 3)
                {
                    // 3: MavilimW konumu
                    sell = Closes[barIndex] < mavilimW[barIndex];
                }
                else if (sellModeIndex == 4)
                {
                    // 4: Bant ve uzaklık filtresi
                    if (currentMavilim != 0.0)
                    {
                        double distanceRatio = (currentPrice - currentMavilim) / currentMavilim;
                        if (distanceRatio < -bandThreshold) sell = true;
                    }
                }
                else if (sellModeIndex == 5)
                {
                    // 5: Kırılım ve yeniden sınama
                    double barHigh = CurrentBar.High;
                    for (int m = barIndex - retestLookback; m < barIndex; m++)
                    {
                        if (m < 1) continue;
                        if (!sell && CrossBelow(m, Closes, mavilimW)
                            && barHigh >= currentMavilim
                            && currentPrice < currentMavilim)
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
                        bool stayedBelow = CrossBelow(crossBar, Closes, mavilimW);
                        for (int m = crossBar + 1; m <= barIndex; m++)
                        {
                            stayedBelow &= Closes[m] < mavilimW[m];
                        }
                        if (stayedBelow) sell = true;
                    }
                }
                else if (sellModeIndex == 7)
                {
                    // 7: Fiyat eğimi + konumu combo
                    if (barIndex >= slopeLookback)
                    {
                        bool priceFalling = Closes[barIndex] < Closes[barIndex - slopeLookback];
                        if ((Closes[barIndex] < mavilimW[barIndex]) && priceFalling) sell = true;
                    }
                }
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int Param1 => GetArgument("Param1", 3);
    public int Param2 => GetArgument("Param2", 5);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Param1", "Param1", Param1, 1, 1000000),
        new("Param2", "Param2", Param2, 1, 1000000),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Param1 >= 1 && Param1 <= 1000000 &&
        Param2 >= 1 && Param2 <= 1000000 &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetMavilimW() => mavilimW;

    public double[] GetTrendline() => trendline;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (mavilimW.Length > 0) indicators["MavilimW"] = mavilimW;
        if (trendline.Length > 0) indicators["Trendline"] = trendline;
        return indicators;
    }

    #endregion
}

return new SimpleMavilimWStrategy();
