namespace AlgoTrade.Core.Trading.Traders;

public enum ExecutionMode
{
    CurrentBarClose = 0,
    NextBarOpen = 1
}

public enum SlippageMode
{
    None = 0,
    Fixed = 1,
    Percentage = 2,
    HighLow = 3
}

public sealed class TradeParams
{
    public string MarketType { get; set; } = "Default";
    public double InitialCapital { get; set; } = 100000;
    public double ContractCount { get; set; } = 1;
    public double ContractMultiplier { get; set; } = 1;
    public double LotCount { get; set; } = 0.01;
    public double ShareCount { get; set; } = 1000;
    public double CommissionMultiplier { get; set; }
    public bool PyramidingEnabled { get; set; }
    public double Quantity => ContractCount * ContractMultiplier;

    public bool EnableLong { get; set; } = true;
    public bool EnableShort { get; set; } = true;

    public bool EnableStopLoss { get; set; } = true;
    public double StopLossPercent { get; set; } = 2;
    public bool EnableTakeProfit { get; set; } = true;
    public double TakeProfitPercent { get; set; } = 5;

    public double CommissionRate { get; set; } = 0.001;
    public bool SlippageEnabled { get; set; }
    public SlippageMode SlippageMode { get; set; } = SlippageMode.HighLow;
    public double Slippage { get; set; }
    public ExecutionMode ExecutionMode { get; set; } = ExecutionMode.NextBarOpen;

    public TradeParams Reset()
    {
        return ApplyFrom(new TradeParams());
    }

    public TradeParams ApplyFrom(TradeParams source)
    {
        ArgumentNullException.ThrowIfNull(source);

        MarketType = source.MarketType;
        InitialCapital = source.InitialCapital;
        ContractCount = source.ContractCount;
        ContractMultiplier = source.ContractMultiplier;
        LotCount = source.LotCount;
        ShareCount = source.ShareCount;
        CommissionMultiplier = source.CommissionMultiplier;
        PyramidingEnabled = source.PyramidingEnabled;

        EnableLong = source.EnableLong;
        EnableShort = source.EnableShort;
        EnableStopLoss = source.EnableStopLoss;
        StopLossPercent = source.StopLossPercent;
        EnableTakeProfit = source.EnableTakeProfit;
        TakeProfitPercent = source.TakeProfitPercent;

        CommissionRate = source.CommissionRate;
        SlippageEnabled = source.SlippageEnabled;
        SlippageMode = source.SlippageMode;
        Slippage = source.Slippage;
        ExecutionMode = source.ExecutionMode;
        return this;
    }

    public TradeParams SetBalanceParams(double initialCapital = 100000)
    {
        InitialCapital = initialCapital;
        return this;
    }

    public TradeParams SetContractParamsViopEndex(double contractCount = 1, double contractMultiplier = 10)
    {
        MarketType = "ViopEndex";
        ContractCount = contractCount;
        ContractMultiplier = contractMultiplier;
        return this;
    }

    public TradeParams SetCommissionParams(double commissionMultiplier = 20)
    {
        CommissionMultiplier = commissionMultiplier;
        return this;
    }

    public TradeParams SetSlippageParams(double slippage = 0, bool enabled = true, SlippageMode mode = SlippageMode.HighLow)
    {
        SlippageEnabled = enabled;
        SlippageMode = mode;
        Slippage = slippage;
        return this;
    }

    public TradeParams Copy()
    {
        return (TradeParams)MemberwiseClone();
    }

    public void Validate()
    {
        if (!double.IsFinite(InitialCapital) || InitialCapital <= 0)
            throw new InvalidDataException("TradeParams.InitialCapital must be positive.");
        if (!double.IsFinite(ContractCount) || ContractCount <= 0)
            throw new InvalidDataException("TradeParams.ContractCount must be positive.");
        if (!double.IsFinite(ContractMultiplier) || ContractMultiplier <= 0)
            throw new InvalidDataException("TradeParams.ContractMultiplier must be positive.");
        if (!double.IsFinite(CommissionMultiplier) || CommissionMultiplier < 0)
            throw new InvalidDataException("TradeParams.CommissionMultiplier cannot be negative.");
        if (!double.IsFinite(Quantity) || Quantity <= 0)
            throw new InvalidDataException("TradeParams.Quantity must be positive.");

        if (!double.IsFinite(StopLossPercent) || StopLossPercent < 0 || (EnableStopLoss && StopLossPercent == 0))
            throw new InvalidDataException("TradeParams.StopLossPercent cannot be negative and must be positive when enabled.");
        if (!double.IsFinite(TakeProfitPercent) || TakeProfitPercent < 0 || (EnableTakeProfit && TakeProfitPercent == 0))
            throw new InvalidDataException("TradeParams.TakeProfitPercent cannot be negative and must be positive when enabled.");

        if (!double.IsFinite(CommissionRate) || CommissionRate < 0 || CommissionRate > 1)
            throw new InvalidDataException("TradeParams.CommissionRate must be between 0 and 1.");
        if (!double.IsFinite(Slippage) || Slippage < 0)
            throw new InvalidDataException("TradeParams.Slippage cannot be negative.");
        if (!Enum.IsDefined(SlippageMode))
            throw new InvalidDataException("TradeParams.SlippageMode must be None, Fixed, Percentage or HighLow.");
        if (!Enum.IsDefined(ExecutionMode))
            throw new InvalidDataException("TradeParams.ExecutionMode must be CurrentBarClose or NextBarOpen.");
    }
}
