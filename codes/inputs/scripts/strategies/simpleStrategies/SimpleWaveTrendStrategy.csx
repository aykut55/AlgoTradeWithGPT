using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleWaveTrendStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple WaveTrend Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int channelLength;
    private int averageLength;
    private int signalLength;
    private double overboughtLevel1;
    private double overboughtLevel2;
    private double oversoldLevel1;
    private double oversoldLevel2;
    private double histogramThreshold;
    private int firstSignalBarIndex;
    private double[] wt1 = Array.Empty<double>();
    private double[] wt2 = Array.Empty<double>();
    private double[] histogram = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        wt1 = Array.Empty<double>();
        wt2 = Array.Empty<double>();
        histogram = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        channelLength = ChannelLength;
        averageLength = AverageLength;
        signalLength = SignalLength;
        overboughtLevel1 = OverboughtLevel1;
        overboughtLevel2 = OverboughtLevel2;
        oversoldLevel1 = OversoldLevel1;
        oversoldLevel2 = OversoldLevel2;
        histogramThreshold = HistogramThreshold;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = 1;

        var result = Indicators.Momentum.WaveTrend(
            channelLength, averageLength, signalLength,
            overboughtLevel1, overboughtLevel2, oversoldLevel1, oversoldLevel2);
        wt1 = result.WT1;
        wt2 = result.WT2;
        histogram = result.Histogram;
        if (wt1.Length != barCount || wt2.Length != barCount || histogram.Length != barCount)
            throw new InvalidOperationException(
                $"WaveTrend seri uzunlukları uyuşmuyor (barCount={barCount}): WT1={wt1.Length}, WT2={wt2.Length}, Histogram={histogram.Length}");
        CheckSeries(barCount,
            (nameof(wt1), wt1),
            (nameof(wt2), wt2),
            (nameof(histogram), histogram));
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
        double currentWT1 = wt1[barIndex];
        double currentWT2 = wt2[barIndex];
        TradeSignals result = TradeSignals.None;
        if (!(double.IsNaN(currentWT1) || double.IsNaN(currentWT2) || double.IsNaN(wt1[barIndex - 1]) || double.IsNaN(wt2[barIndex - 1])))
        {

            if (signals.BuyEnabled && buyModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (buyModeIndex == 0)
                    buy = CrossAbove(barIndex, wt1, wt2);
                else if (buyModeIndex == 1)
                    buy = CrossAbove(barIndex, wt1, wt2) && currentWT2 <= oversoldLevel2;
                else if (buyModeIndex == 2)
                    buy = CrossAbove(barIndex, wt1, 0.0);
                else if (buyModeIndex == 3 && barIndex >= 2)
                    buy = wt1[barIndex - 1] - wt1[barIndex - 2] <= 0.0 && currentWT1 - wt1[barIndex - 1] > 0.0;
                else if (buyModeIndex == 4)
                    buy = (wt1[barIndex] > wt2[barIndex]);
                else if (buyModeIndex == 5)
                    buy = histogram[barIndex] > histogramThreshold;
            }

            if (signals.SellEnabled && sellModeIndex >= 0 && barIndex >= firstSignalBarIndex)
            {
                if (sellModeIndex == 0)
                    sell = CrossBelow(barIndex, wt1, wt2);
                else if (sellModeIndex == 1)
                    sell = CrossBelow(barIndex, wt1, wt2) && currentWT2 >= overboughtLevel2;
                else if (sellModeIndex == 2)
                    sell = CrossBelow(barIndex, wt1, 0.0);
                else if (sellModeIndex == 3 && barIndex >= 2)
                    sell = wt1[barIndex - 1] - wt1[barIndex - 2] >= 0.0 && currentWT1 - wt1[barIndex - 1] < 0.0;
                else if (sellModeIndex == 4)
                    sell = (wt1[barIndex] < wt2[barIndex]);
                else if (sellModeIndex == 5)
                    sell = histogram[barIndex] < -histogramThreshold;
            }
            result = ResolveSignals(barIndex, buy, sell);
        }
        return result;
    }

    #endregion

    #region Parameters

    public int ChannelLength => GetArgument("ChannelLength", 10);
    public int AverageLength => GetArgument("AverageLength", 21);
    public int SignalLength => GetArgument("SignalLength", 4);
    public double OverboughtLevel1 => GetArgument("OverboughtLevel1", 60.0);
    public double OverboughtLevel2 => GetArgument("OverboughtLevel2", 53.0);
    public double OversoldLevel1 => GetArgument("OversoldLevel1", -60.0);
    public double OversoldLevel2 => GetArgument("OversoldLevel2", -53.0);
    public double HistogramThreshold => GetArgument("HistogramThreshold", 5.0);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("ChannelLength", "Kanal uzunluğu", ChannelLength, 1, 1000000),
        new("AverageLength", "Ortalama uzunluğu", AverageLength, 1, 1000000),
        new("SignalLength", "Sinyal uzunluğu", SignalLength, 1, 1000000),
        new("OverboughtLevel1", "Aşırı alım seviyesi 1", OverboughtLevel1),
        new("OverboughtLevel2", "Aşırı alım seviyesi 2", OverboughtLevel2),
        new("OversoldLevel1", "Aşırı satım seviyesi 1", OversoldLevel1),
        new("OversoldLevel2", "Aşırı satım seviyesi 2", OversoldLevel2),
        new("HistogramThreshold", "Histogram eşiği", HistogramThreshold),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        ChannelLength >= 1 && ChannelLength <= 1000000 &&
        AverageLength >= 1 && AverageLength <= 1000000 &&
        SignalLength >= 1 && SignalLength <= 1000000 &&
        double.IsFinite(OverboughtLevel1) &&
        double.IsFinite(OverboughtLevel2) &&
        double.IsFinite(OversoldLevel1) &&
        double.IsFinite(OversoldLevel2) &&
        double.IsFinite(HistogramThreshold) && HistogramThreshold > 0 &&
        FirstSignalBarIndex >= 0 && FirstSignalBarIndex <= int.MaxValue &&
        OverboughtLevel1 > OverboughtLevel2 && OversoldLevel1 < OversoldLevel2;

    #endregion

    #region Indicators & Plots

    public double[] GetWT1() => wt1;

    public double[] GetWT2() => wt2;

    public double[] GetHistogram() => histogram;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var result = new Dictionary<string, double[]>();
        if (wt1.Length > 0) result["WaveTrend_WT1"] = wt1;
        if (wt2.Length > 0) result["WaveTrend_WT2"] = wt2;
        if (histogram.Length > 0) result["WaveTrend_Histogram"] = histogram;
        if (barCount > 0)
        {
            result["WaveTrend_Zero"] = CreateLevelSeries(0.0);
            result["WaveTrend_OB1"] = CreateLevelSeries(overboughtLevel1);
            result["WaveTrend_OB2"] = CreateLevelSeries(overboughtLevel2);
            result["WaveTrend_OS1"] = CreateLevelSeries(oversoldLevel1);
            result["WaveTrend_OS2"] = CreateLevelSeries(oversoldLevel2);
        }
        return result;
    }
    private double[] CreateLevelSeries(double level)
    {
        var values = new double[barCount];
        Array.Fill(values, level);
        return values;
    }

    #endregion
}

return new SimpleWaveTrendStrategy();
