namespace AlgoTrade.Core.Trading.Traders;

public sealed class Position
{
    public PositionType Type { get; private set; } = PositionType.Flat;
    public bool IsOpen => Type != PositionType.Flat;
    public double ContractCount { get; private set; }
    public double ContractMultiplier { get; private set; } = 1;
    public double Quantity => ContractCount * ContractMultiplier;

    public double EntryPrice { get; private set; }
    public double ExitPrice { get; private set; }
    public int EntryBarIndex { get; private set; } = -1;
    public int ExitBarIndex { get; private set; } = -1;

    public double EntryCommission { get; private set; }
    public double ExitCommission { get; private set; }
    public double RealizedProfitPoints { get; private set; }
    public double RealizedProfitContractPoints { get; private set; }
    public double RealizedProfit { get; private set; }
    public double UnrealizedProfitPoints { get; private set; }
    public double UnrealizedProfitContractPoints => CalculateContractPoints(UnrealizedProfitPoints, ContractCount);
    public double UnrealizedProfit => CalculateAmount(UnrealizedProfitPoints, Quantity);
    public double UnrealizedProfitPercent => CalculatePercent(UnrealizedProfitPoints, EntryPrice);

    internal static double CalculateContractPoints(double points, double contractCount)
    {
        return points * contractCount;
    }

    internal static double CalculateAmount(double points, double quantity)
    {
        return points * quantity;
    }

    internal static double CalculatePercent(double points, double entryPrice)
    {
        return entryPrice == 0 ? 0 : 100 * points / entryPrice;
    }

    internal void Reset()
    {
        Type = PositionType.Flat;
        ContractCount = 0;
        ContractMultiplier = 1;
        EntryPrice = 0;
        ExitPrice = 0;
        EntryBarIndex = -1;
        ExitBarIndex = -1;
        EntryCommission = 0;
        ExitCommission = 0;
        RealizedProfitPoints = 0;
        RealizedProfitContractPoints = 0;
        RealizedProfit = 0;
        UnrealizedProfitPoints = 0;
    }

    internal void Open(PositionType type, TradeParams parameters, double price, int barIndex)
    {
        if (IsOpen)
            throw new InvalidOperationException("Close the current position before opening another one.");
        if (type is not (PositionType.Long or PositionType.Short))
            throw new ArgumentOutOfRangeException(nameof(type));
        if (!double.IsFinite(parameters.Quantity) || parameters.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(parameters));
        if (!double.IsFinite(price))
            throw new ArgumentOutOfRangeException(nameof(price));
        ArgumentOutOfRangeException.ThrowIfNegative(barIndex);

        Type = type;
        ContractCount = parameters.ContractCount;
        ContractMultiplier = parameters.ContractMultiplier;
        EntryCommission = ContractCount * parameters.CommissionMultiplier;
        ExitCommission = 0;
        EntryPrice = price;
        EntryBarIndex = barIndex;
        ExitPrice = 0;
        ExitBarIndex = -1;
        UnrealizedProfitPoints = 0;
    }

    internal void UpdatePrice(double price)
    {
        if (!IsOpen)
            throw new InvalidOperationException("There is no open position.");
        if (!double.IsFinite(price))
            throw new ArgumentOutOfRangeException(nameof(price));

        UnrealizedProfitPoints = (price - EntryPrice) * (int)Type;
    }

    internal double Close(double price, int barIndex, double commissionMultiplier)
    {
        if (barIndex < EntryBarIndex)
            throw new ArgumentOutOfRangeException(nameof(barIndex));

        UpdatePrice(price);
        ExitPrice = price;
        ExitBarIndex = barIndex;
        ExitCommission = ContractCount * commissionMultiplier;
        double grossProfit = UnrealizedProfit;
        RealizedProfitPoints += UnrealizedProfitPoints;
        RealizedProfitContractPoints += UnrealizedProfitContractPoints;
        RealizedProfit += grossProfit;
        UnrealizedProfitPoints = 0;
        ContractCount = 0;
        ContractMultiplier = 1;
        Type = PositionType.Flat;
        return grossProfit;
    }
}
