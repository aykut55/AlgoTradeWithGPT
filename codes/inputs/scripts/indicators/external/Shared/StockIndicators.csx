(double[] Ema, double[] Sma) RunStockIndicators(double[] close, DateTime[] dates)
{
    FacioQuo.Stock.Indicators.IReusable[] series = close.Select((value, i) =>
        (FacioQuo.Stock.Indicators.IReusable)new FacioQuo.Stock.Indicators.TimeValue(dates[i], value)).ToArray();
    var ema = FacioQuo.Stock.Indicators.Ema.ToEma(series, Period);
    var sma = FacioQuo.Stock.Indicators.Sma.ToSma(series, Period);
    return (ema.Select(x => x.Ema ?? double.NaN).ToArray(), sma.Select(x => x.Sma ?? double.NaN).ToArray());
}
