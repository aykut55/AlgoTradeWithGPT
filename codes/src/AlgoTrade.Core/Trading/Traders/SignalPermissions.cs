namespace AlgoTrade.Core.Trading.Traders;

public sealed record SignalPermissions
{
    public bool BuyEnabled { get; set; } = true;
    public int BuyModeIndex { get; set; } = 0;

    public bool SellEnabled { get; set; } = true;
    public int SellModeIndex { get; set; } = 0;

    public bool TakeProfitEnabled { get; set; } = true;
    public int TakeProfitModeIndex { get; set; } = 0;

    public bool StopLossEnabled { get; set; } = true;
    public int StopLossModeIndex { get; set; } = 0;

    public bool FlatEnabled { get; set; } = true;
    public int FlatModeIndex { get; set; } = 0;

    public bool SkipEnabled { get; set; } = true;
    public int SkipModeIndex { get; set; } = 0;

    public bool DayFilterEnabled { get; set; } = true;
    public int DayFilterModeIndex { get; set; } = 0;

    public bool TimeFilterEnabled { get; set; } = true;
    public int TimeFilterModeIndex { get; set; } = 0;

    public bool SessionEndFilterEnabled { get; set; } = true;
    public int SessionEndFilterModeIndex { get; set; } = 0;

    public int LongFilterModeIndex { get; set; } = 0;

    public int ShortFilterModeIndex { get; set; } = 0;

    // Sıfır eski koşumların serileştirilmiş TradeParams içeriğini değiştirmez.
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int GeneralModeIndex { get; set; } = 0;
}
