using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class SimpleMostStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Simple MOST Strategy";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int period;
    private double percent;
    private MAMethod mostMaMethod;
    private PriceSource priceSource;
    private double bandThreshold;
    private int retestLookback;
    private int confirmBars;
    private int slopeLookback;
    private int firstSignalBarIndex;
    private double[] source = Array.Empty<double>();
    private double[] most = Array.Empty<double>();
    private double[] exmov = Array.Empty<double>();
    private int barCount;
    private int firstReadyBar;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        most = Array.Empty<double>();
        exmov = Array.Empty<double>();
        barCount = firstReadyBar = 0;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        InitSignalWindow();
        barCount = bars.Count;
        period = Period;
        percent = Percent;
        mostMaMethod = MostMaMethod;
        priceSource = Source;
        bandThreshold = BandThreshold;
        retestLookback = RetestLookback;
        confirmBars = ConfirmBars;
        slopeLookback = SlopeLookback;
        firstSignalBarIndex = FirstSignalBarIndex;
        firstReadyBar = period;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        (most, exmov) = Indicators.Trend.MOST(period, percent, mostMaMethod, priceSource);
        CheckSeries(barCount,
            (nameof(source), source),
            (nameof(most), most),
            (nameof(exmov), exmov));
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
        if (barIndex >= firstSignalBarIndex)
        {
            buy = signals.BuyEnabled && EntryConditions.Line(barIndex, true, buyModeIndex, true,
                CurrentBar.Low, CurrentBar.High, source, exmov, most, bandThreshold, retestLookback, confirmBars, slopeLookback);
            sell = signals.SellEnabled && EntryConditions.Line(barIndex, false, sellModeIndex, true,
                CurrentBar.Low, CurrentBar.High, source, exmov, most, bandThreshold, retestLookback, confirmBars, slopeLookback);
        }
        return ResolveSignals(barIndex, buy, sell);
    }

    #endregion

    #region Parameters

    public int Period => GetArgument("Period", 21);
    public double Percent => GetArgument("Percent", 1.0);
    public MAMethod MostMaMethod => ReadEnum("MostMaMethod", MAMethod.EMA);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double BandThreshold => GetArgument("BandThreshold", 0.01);
    public int RetestLookback => GetArgument("RetestLookback", 10);
    public int ConfirmBars => GetArgument("ConfirmBars", 3);
    public int SlopeLookback => GetArgument("SlopeLookback", 3);
    public int FirstSignalBarIndex => GetArgument("FirstSignalBarIndex", 0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Period", "Periyot", Period, 1, 1000000),
        new("Percent", "Yüzde", Percent),
        new("MostMaMethod", "Most ortalama türü", MostMaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("BandThreshold", "Bant eşiği", BandThreshold),
        new("RetestLookback", "Yeniden sınama barı", RetestLookback, 1, 1000000),
        new("ConfirmBars", "Onay barı", ConfirmBars, 1, 1000000),
        new("SlopeLookback", "Eğim barı", SlopeLookback, 1, 1000000),
        new("FirstSignalBarIndex", "İlk sinyal barı", FirstSignalBarIndex, 0, int.MaxValue),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Period >= 1 && Period <= 1000000 &&
        double.IsFinite(Percent) && Percent > 0 &&
        Enum.IsDefined(MostMaMethod) &&
        Enum.IsDefined(Source) &&
        double.IsFinite(BandThreshold) && BandThreshold > 0 &&
        RetestLookback >= 1 && RetestLookback <= 1000000 &&
        ConfirmBars >= 1 && ConfirmBars <= 1000000 &&
        SlopeLookback >= 1 && SlopeLookback <= 1000000 &&
        FirstSignalBarIndex >= 0;

    #endregion

    #region Indicators & Plots

    public double[] GetMOST() => most;

    public double[] GetEXMOV() => exmov;

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var indicators = new Dictionary<string, double[]>();
        if (most.Length > 0)
            indicators["MOST"] = most;
        if (exmov.Length > 0)
            indicators["EXMOV"] = exmov;
        return indicators;
    }

    #endregion
}

return new SimpleMostStrategy();
