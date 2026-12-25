using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;
using System;
using System.Collections.Generic;

public sealed class Strategy004_MAStrategy : StrategyBase
{
    #region Identity

    public override string Name => "Strategy004 (4 EMA Dizilim)";
    public override string Version => "1.0.0";
    public override string VersionDate => "2026.12.25 07:23:59";

    #endregion

    #region Fields

    private int ma1Period;
    private int ma2Period;
    private int ma3Period;
    private int ma4Period;
    private MAMethod maMethod;
    private PriceSource priceSource;
    private int confirmBars;
    private double minCloseMa1Pct;
    private double minSpreadPct;
    private double[] source = Array.Empty<double>();
    private double[] ma1 = Array.Empty<double>();
    private double[] ma2 = Array.Empty<double>();
    private double[] ma3 = Array.Empty<double>();
    private double[] ma4 = Array.Empty<double>();

    #endregion

    #region Lifecycle

    protected override void OnReset()
    {
        source = Array.Empty<double>();
        ma1 = Array.Empty<double>();
        ma2 = Array.Empty<double>();
        ma3 = Array.Empty<double>();
        ma4 = Array.Empty<double>();
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        OnReset();
        ma1Period = Ma1Period;
        ma2Period = Ma2Period;
        ma3Period = Ma3Period;
        ma4Period = Ma4Period;
        maMethod = MaMethod;
        priceSource = Source;
        confirmBars = ConfirmBars;
        minCloseMa1Pct = MinCloseMa1Pct;
        minSpreadPct = MinSpreadPct;

        source = Indicators.Trend.ResolvePriceSource(priceSource);
        ma1 = Indicators.MA.Calculate(source, maMethod, ma1Period);
        ma2 = Indicators.MA.Calculate(source, maMethod, ma2Period);
        ma3 = Indicators.MA.Calculate(source, maMethod, ma3Period);
        ma4 = Indicators.MA.Calculate(source, maMethod, ma4Period);
        CheckSeries(bars.Count,
            (nameof(source), source),
            (nameof(ma1), ma1),
            (nameof(ma2), ma2),
            (nameof(ma3), ma3),
            (nameof(ma4), ma4));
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
        int dir = AlignmentAt(barIndex);
        if (confirmBars > barIndex + 1)
            dir = 0;
        for (int offset = 1; dir != 0 && offset < confirmBars; offset++)
        {
            if (AlignmentAt(barIndex - offset) != dir)
                dir = 0;
        }
        if (dir != 0 && minCloseMa1Pct > 0 &&
            Math.Abs(source[barIndex] - ma1[barIndex]) / ma1[barIndex] * 100 < minCloseMa1Pct)
            dir = 0;
        if (dir != 0 && minSpreadPct > 0 &&
            Math.Abs(ma1[barIndex] - ma4[barIndex]) / ma4[barIndex] * 100 < minSpreadPct)
            dir = 0;
        return ResolveSignals(barIndex, dir > 0, dir < 0);
    }

    private int AlignmentAt(int i)
    {
        int direction = 0;
        if (source[i] > ma1[i] && ma1[i] > ma2[i] && ma2[i] > ma3[i] && ma3[i] > ma4[i])
            direction = 1;
        else if (source[i] < ma1[i] && ma1[i] < ma2[i] && ma2[i] < ma3[i] && ma3[i] < ma4[i])
            direction = -1;
        return direction;
    }

    #endregion

    #region Parameters

    public int Ma1Period => GetArgument("Ma1Period", 21);
    public int Ma2Period => GetArgument("Ma2Period", 50);
    public int Ma3Period => GetArgument("Ma3Period", 100);
    public int Ma4Period => GetArgument("Ma4Period", 200);
    public MAMethod MaMethod => ReadEnum("MaMethod", MAMethod.EMA);
    public PriceSource Source => ReadEnum("PriceSource", PriceSource.Close);
    public int ConfirmBars => GetArgument("ConfirmBars", 0);
    public double MinCloseMa1Pct => GetArgument("MinCloseMa1Pct", 0.0);
    public double MinSpreadPct => GetArgument("MinSpreadPct", 0.0);

    public override IReadOnlyList<StrategyParameter> GetParameters() =>
    [
        new("Ma1Period", "Ma1Period", Ma1Period, 1, 1000000),
        new("Ma2Period", "Ma2Period", Ma2Period, 1, 1000000),
        new("Ma3Period", "Ma3Period", Ma3Period, 1, 1000000),
        new("Ma4Period", "Ma4Period", Ma4Period, 1, 1000000),
        new("MaMethod", "Ortalama türü", MaMethod.ToString(), Choices: Enum.GetNames<MAMethod>()),
        new("PriceSource", "Fiyat kaynağı", Source.ToString(), Choices: Enum.GetNames<PriceSource>()),
        new("ConfirmBars", "Onay barı", ConfirmBars, 0, 1000000),
        new("MinCloseMa1Pct", "En az fiyat / MA1 farkı (%)", MinCloseMa1Pct, 0),
        new("MinSpreadPct", "En az MA1 / MA4 farkı (%)", MinSpreadPct, 0),
        .. base.GetParameters()
    ];

    public override bool IsValidParameterCombination() =>
        base.IsValidParameterCombination() &&
        Ma1Period is >= 1 and <= 1000000 &&
        Ma2Period is >= 1 and <= 1000000 &&
        Ma3Period is >= 1 and <= 1000000 &&
        Ma4Period is >= 1 and <= 1000000 &&
        Enum.IsDefined(MaMethod) &&
        Enum.IsDefined(Source) &&
        ConfirmBars is >= 0 and <= 1000000 &&
        double.IsFinite(MinCloseMa1Pct) && MinCloseMa1Pct >= 0 &&
        double.IsFinite(MinSpreadPct) && MinSpreadPct >= 0;

    #endregion

    #region Indicators & Plots

    public override Dictionary<string, double[]> GetPlotIndicators()
    {
        var plots = new Dictionary<string, double[]>();
        if (ma1.Length > 0) plots[$"MA1 ({ma1Period})"] = ma1;
        if (ma2.Length > 0) plots[$"MA2 ({ma2Period})"] = ma2;
        if (ma3.Length > 0) plots[$"MA3 ({ma3Period})"] = ma3;
        if (ma4.Length > 0) plots[$"MA4 ({ma4Period})"] = ma4;
        return plots;
    }

    #endregion
}

return new Strategy004_MAStrategy();
