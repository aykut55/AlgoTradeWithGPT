(double[] Ema, double[] Sma) RunQuanTAlib(double[] close, DateTime[] dates)
{
    var ema = new QuanTAlib.Ema(Period);
    var sma = new QuanTAlib.Sma(Period);
    var e = new double[close.Length];
    var s = new double[close.Length];
    for (int i = 0; i < close.Length; i++)
    {
        var tick = new QuanTAlib.TValue(dates[i], close[i]);
        e[i] = ema.Calc(tick).Value;
        s[i] = sma.Calc(tick).Value;
    }
    return (e, s);
}
