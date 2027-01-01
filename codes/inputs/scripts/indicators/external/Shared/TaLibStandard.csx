(double[] Ema, double[] Sma) RunTaLibStandard(double[] close, DateTime[] dates)
{
    var ema = TechnicalAnalysis.Functions.TAMath.Ema(close, Period);
    var sma = TechnicalAnalysis.Functions.TAMath.Sma(close, Period);
    double[] Align(double[] values, int first, int length)
    {
        if (first != Period - 1 || length != close.Length - first)
            throw new InvalidOperationException("TA-Lib sonuç aralığı hatalı.");
        return Enumerable.Repeat(double.NaN, first).Concat(values.Take(length)).ToArray();
    }
    return (Align(ema.Real, ema.BegIdx, ema.NBElement), Align(sma.Real, sma.BegIdx, sma.NBElement));
}
