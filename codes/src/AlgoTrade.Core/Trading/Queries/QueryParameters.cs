using AlgoTrade.Core.Trading.Indicators.Base;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Queries;

public record QueryParameters
{
    public int BuyModeIndex { get; init; }
    public int SellModeIndex { get; init; }
    public bool BuyEnabled { get; init; } = true;
    public bool SellEnabled { get; init; } = true;
    public int FirstSignalBarIndex { get; init; }
    public TradeFilter Filter { get; init; } = new();

    public bool Valid(int maxMode)
    {
        ArgumentNullException.ThrowIfNull(Filter);
        Filter.Validate();
        return FirstSignalBarIndex >= 0 && BuyModeIndex >= -1 && BuyModeIndex <= maxMode
            && SellModeIndex >= -1 && SellModeIndex <= maxMode;
    }
}

public record LineParameters : QueryParameters
{
    public PriceSource PriceSource { get; init; } = PriceSource.Close;
    public double BandThreshold { get; init; } = 0.01;
    public int RetestLookback { get; init; } = 10;
    public int ConfirmBars { get; init; } = 3;
    public int SlopeLookback { get; init; } = 3;
    public bool ValidLine() => Valid(7) && double.IsFinite(BandThreshold) && BandThreshold >= 0
        && RetestLookback > 0 && ConfirmBars > 0 && SlopeLookback > 0;
}

public sealed record SimpleQueryParameters : LineParameters
{
    public string MaType { get; init; } = "EMA";
    public string FastMaType { get; init; } = "";
    public string SlowMaType { get; init; } = "";
    public int FastEmaPeriod { get; init; } = 20;
    public int SlowEmaPeriod { get; init; } = 50;
    public MAMethod Method(string name) => (string.IsNullOrEmpty(name) ? MaType : name).Trim().ToUpperInvariant() switch
    {
        "EMA" => MAMethod.EMA,
        "SMA" => MAMethod.SIMPLE,
        "WMA" => MAMethod.WMA,
        _ => throw new ArgumentException("EMA, SMA veya WMA seçilmeli.")
    };
}

public sealed record MostQueryParameters : LineParameters
{
    public int Period { get; init; } = 21;
    public double Percent { get; init; } = 1;
    public MAMethod MostMaMethod { get; init; } = MAMethod.EMA;
}

public sealed record TrendQueryParameters : QueryParameters
{
    public int Period { get; init; } = 10;
    public double Multiplier { get; init; } = 3;
}
