(double[] Ema, double[] Sma) RunOoplesFinance(double[] close, DateTime[] dates)
{
    // Her hesap kendi StockData örneğini kullanır. Böylece ikinci gösterge ilkine zincirlenmez.
    OoplesFinance.StockIndicators.Models.StockData Data() =>
        new(close, close, close, close, Enumerable.Repeat(1000d, close.Length), dates);
    var ema = OoplesFinance.StockIndicators.Calculations.CalculateExponentialMovingAverage(Data(), Period);
    var sma = OoplesFinance.StockIndicators.Calculations.CalculateSimpleMovingAverage(Data(), Period);
    return (ema.CustomValuesList.ToArray(), sma.CustomValuesList.ToArray());
}
