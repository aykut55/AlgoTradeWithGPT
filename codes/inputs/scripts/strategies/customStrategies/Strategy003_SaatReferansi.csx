using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class Strategy003_SaatReferansi : StrategyBase
{
    #region Identity

    public override string Name => "Strategy003 (Saat Referansi)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private PriceSource priceSource;
    private double takeProfitTL;
    private TimeOnly referansSaat;
    private TimeOnly pencereBaslangic;
    private TimeOnly pencereBitis;
    private double[] source = Array.Empty<double>();
    private double[] referansSeries = Array.Empty<double>();
    private double referencePrice;

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        referansSeries = Array.Empty<double>();
        referencePrice = double.NaN;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        OnReset();
        priceSource = Source;
        takeProfitTL = TakeProfitTL;
        referansSaat = ReferansSaat;
        pencereBaslangic = PencereBaslangic;
        pencereBitis = PencereBitis;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        referansSeries = new double[bars.Count];
        Array.Fill(referansSeries, double.NaN);
        CheckSeries(bars.Count,
            (nameof(source), source),
            (nameof(referansSeries), referansSeries));
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        return EvaluateSignals(barIndex);
    }

    protected override void OnTerminate() => OnReset();

    #endregion

    #region Filters

    private bool OutsideWindow() =>
        currentTime < pencereBaslangic || currentTime >= pencereBitis;

    #endregion

    #region Signal Logic

    private TradeSignals EvaluateSignals(int barIndex)
    {
        if (isFirstOfDay)
            referencePrice = double.NaN;
        if (currentTime == referansSaat && double.IsNaN(referencePrice))
            referencePrice = source[barIndex];

        // Referans saatine ait bar yoksa o gün giriş üretilmez.
        referansSeries[barIndex] = referencePrice;
        bool buy = source[barIndex] > referencePrice;
        bool sell = source[barIndex] < referencePrice;
        CaptureRawStrategySignal(buy, sell);
        bool flat = OutsideWindow();
        return ResolveSignals(barIndex, !flat && buy, !flat && sell, flat, netTarget: takeProfitTL);
    }

    #endregion

    #region Parameters

    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public double TakeProfitTL => GetArgument("TakeProfitTL", 2000.0);
    public TimeOnly ReferansSaat => GetArgument("ReferansSaat", new TimeOnly(10, 0));
    public TimeOnly PencereBaslangic => GetArgument("PencereBaslangic", new TimeOnly(10, 0));
    public TimeOnly PencereBitis => GetArgument("PencereBitis", new TimeOnly(18, 0));

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("TakeProfitTL", "Net kâr hedefi (TL)", TakeProfitTL, 0),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        PencereBaslangic < PencereBitis &&
        Enum.IsDefined(Source) &&
        double.IsFinite(TakeProfitTL) && TakeProfitTL >= 0;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var plots = new Dictionary<string, double[]>();
        if (referansSeries.Length > 0) plots["Günün referansı"] = referansSeries;
        return plots;
    }

    #endregion
}

return new Strategy003_SaatReferansi();
