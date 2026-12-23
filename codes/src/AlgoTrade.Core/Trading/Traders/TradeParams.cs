namespace AlgoTrade.Core.Trading.Traders;

public enum ManagementMode { Strategy, Central }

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

public enum TradeUnit { Contract, Share, Lot }

public enum SizingMode { Fixed, InitialCapitalPercent, EquityPercent }

public sealed record PositionSizing
{
    public SizingMode Mode { get; set; } = SizingMode.Fixed;
    public double Percent { get; set; } = 100;

    // Yeni giriş anında önceki pozisyon tamamen kapanmıştır. Bütçe giriş ücretini de kapsar.
    internal double Resolve(TradeParams settings, double price, double realizedNet)
    {
        double count = settings.UnitCount;
        if (Mode != SizingMode.Fixed)
        {
            double equity = settings.InitialCapital + (Mode == SizingMode.EquityPercent ? realizedNet : 0);
            double budget = equity * (Percent / 100) - (settings.CommissionPerOrder ?? 0);
            double notional = Math.Abs(price) * settings.ContractMultiplier;
            double cost = notional * (1 + settings.CommissionRate) +
                (settings.CommissionPerOrder.HasValue ? 0 : settings.CommissionMultiplier);
            double step = settings.Unit == TradeUnit.Lot ? settings.LotStep : 1;
            double steps = budget / (cost * step);
            count = notional > 0 && double.IsFinite(steps) && steps >= 1
                ? Math.Floor(steps) * step : 0;
        }
        return count;
    }
}

public sealed class TradeParams
{
    public string MarketGroup { get; set; } = "";
    public string MarketType { get; set; } = "Default";
    public string Currency { get; set; } = "";
    public double InitialCapital { get; set; } = 100000;
    public double ContractCount { get; set; } = 1;
    public double ContractMultiplier { get; set; } = 1;
    public PositionSizing PositionSizing { get; set; } = new();
    public double LotStep { get; set; } = 0.01;
    public double LotCount { get; set; } = 0.01;
    public double ShareCount { get; set; } = 1000;
    public double CommissionMultiplier { get; set; }
    public double? CommissionPerOrder { get; set; }
    public double CalculateCommission(double units, double price) =>
        (CommissionPerOrder ?? units * CommissionMultiplier) +
        Math.Abs(price) * units * ContractMultiplier * CommissionRate;
    public bool PyramidingEnabled { get; set; }
    public TradeUnit Unit => (MarketType ?? "").Trim().ToUpperInvariant() switch
    {
        "BIST" or "BISTSTOCK" or "BISTHISSE" or "BISTENDEX" or "BISTENDEKS" or
            "BISTMETAL" or "BISTPARITE" or "VARANTENDEX" or "VARANTHISSE" or "VARANTMETAL" or "VARANTPARITE" => TradeUnit.Share,
        "FX" or "FOREX" or "FXENDEX" or "FXHISSE" or "FXPARITE" or
            "FXMETAL" or "FXCRYPTO" or "CRYPTO" => TradeUnit.Lot,
        "DEFAULT" or "OPSIYONENDEX" or "OPSIYONHISSE" or "OPSIYONMETAL" or "OPSIYONPARITE" or "VIOP" or "VIOPENDEX" or
            "VIOPHISSE" or "VIOPMETAL" or "VIOPPARITE" => TradeUnit.Contract,
        _ => throw new InvalidDataException($"Unknown MarketType '{MarketType}'.")
    };

    public double UnitCount => Unit switch
    {
        TradeUnit.Share => ShareCount,
        TradeUnit.Lot => LotCount,
        _ => ContractCount
    };
    public double Quantity => UnitCount * ContractMultiplier;

    public bool EnableLong { get; set; } = true;
    public bool EnableShort { get; set; } = true;
    public ManagementMode ExitManagementMode { get; set; } = ManagementMode.Strategy;
    public ManagementMode FilterManagementMode { get; set; } = ManagementMode.Strategy;
    public SignalPermissions Signals { get; set; } = new();
    public TradeFilter TradeFilter { get; set; } = new();

    public ExitRule StopLoss { get; set; } = new() { Enabled = true, Value = 2 };
    public ExitRule TakeProfit { get; set; } = new() { Enabled = true, Value = 5 };
    public TrailingStopRule TrailingStop { get; set; } = new();
    public SteppedExitRule SteppedExit { get; set; } = new();
    public ExitTriggerMode ExitTrigger { get; set; } = ExitTriggerMode.Close;

    public double CommissionRate { get; set; }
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

        MarketGroup = source.MarketGroup;
        MarketType = source.MarketType;
        Currency = source.Currency;
        InitialCapital = source.InitialCapital;
        ContractCount = source.ContractCount;
        ContractMultiplier = source.ContractMultiplier;
        PositionSizing = source.PositionSizing with { };
        LotStep = source.LotStep;
        LotCount = source.LotCount;
        ShareCount = source.ShareCount;
        CommissionMultiplier = source.CommissionMultiplier;
        CommissionPerOrder = source.CommissionPerOrder;
        PyramidingEnabled = source.PyramidingEnabled;

        EnableLong = source.EnableLong;
        EnableShort = source.EnableShort;
        Signals = source.Signals with { };
        ExitManagementMode = source.ExitManagementMode;
        FilterManagementMode = source.FilterManagementMode;
        TradeFilter = source.TradeFilter with { Days = [.. source.TradeFilter.Days] };
        StopLoss = source.StopLoss with { };
        TakeProfit = source.TakeProfit with { };
        TrailingStop = source.TrailingStop with { };
        SteppedExit = source.SteppedExit with { };
        ExitTrigger = source.ExitTrigger;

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
        MarketGroup = "Viop";
        MarketType = "ViopEndex";
        ContractCount = contractCount;
        ContractMultiplier = contractMultiplier;
        return this;
    }

    public TradeParams SetCommissionParams(double commissionMultiplier = 20)
    {
        CommissionRate = 0;
        CommissionPerOrder = null;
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
        return new TradeParams().ApplyFrom(this);
    }

    internal void ValidateSize()
    {
        double count = UnitCount;
        if (!double.IsFinite(count) || count <= 0)
            throw new InvalidDataException($"TradeParams.{Unit}Count must be positive for {MarketType}.");
        if (Unit != TradeUnit.Lot && count != Math.Truncate(count))
            throw new InvalidDataException($"TradeParams.{Unit}Count must be a whole number for {MarketType}.");
    }

    public void Validate()
    {
        if (!double.IsFinite(InitialCapital) || InitialCapital <= 0)
            throw new InvalidDataException("TradeParams.InitialCapital must be positive.");
        if (string.IsNullOrWhiteSpace(MarketType))
            throw new InvalidDataException("TradeParams.MarketType is required.");
        if (PositionSizing == null || !Enum.IsDefined(PositionSizing.Mode) ||
            !double.IsFinite(PositionSizing.Percent) || PositionSizing.Percent is <= 0 or > 100)
            throw new InvalidDataException("PositionSizing requires a valid Mode and Percent in (0, 100].");
        if (Unit == TradeUnit.Lot)
        {
            double steps = LotCount / LotStep;
            if (!double.IsFinite(LotStep) || LotStep <= 0 || !double.IsFinite(steps) ||
                steps < 1 || Math.Abs(steps - Math.Round(steps)) > 1e-8)
                throw new InvalidDataException("LotCount must be a positive multiple of LotStep.");
        }
        ValidateSize();
        if (!double.IsFinite(ContractMultiplier) || ContractMultiplier <= 0)
            throw new InvalidDataException("TradeParams.ContractMultiplier must be positive.");
        if (CommissionPerOrder is double fee && (!double.IsFinite(fee) || fee < 0))
            throw new InvalidDataException("TradeParams.CommissionPerOrder must be finite and non-negative.");
        if (!double.IsFinite(CommissionMultiplier) || CommissionMultiplier < 0)
            throw new InvalidDataException("TradeParams.CommissionMultiplier cannot be negative.");
        if (!double.IsFinite(Quantity) || Quantity <= 0)
            throw new InvalidDataException("TradeParams.Quantity must be positive.");

        if (StopLoss == null || TakeProfit == null || TrailingStop == null || SteppedExit == null ||
            !Enum.IsDefined(ExitTrigger))
            throw new InvalidDataException("Invalid TradeParams exit settings.");
        if (TradeFilter == null)
            throw new InvalidDataException("TradeParams.TradeFilter must be an object.");
        TradeFilter.Validate();
        StopLoss.Validate(nameof(StopLoss));
        TakeProfit.Validate(nameof(TakeProfit));
        TrailingStop.Validate();
        SteppedExit.Validate();

        if (!double.IsFinite(CommissionRate) || CommissionRate < 0 || CommissionRate >= 1)
            throw new InvalidDataException("TradeParams.CommissionRate must be in [0, 1).");
        if (!double.IsFinite(Slippage) || Slippage < 0)
            throw new InvalidDataException("TradeParams.Slippage cannot be negative.");
        if (!Enum.IsDefined(SlippageMode))
            throw new InvalidDataException("TradeParams.SlippageMode must be None, Fixed, Percentage or HighLow.");
        if (!Enum.IsDefined(ExitManagementMode) || !Enum.IsDefined(FilterManagementMode))
            throw new InvalidDataException("ExitManagementMode and FilterManagementMode must be Strategy or Central.");
        if (!Enum.IsDefined(ExecutionMode))
            throw new InvalidDataException("TradeParams.ExecutionMode must be CurrentBarClose or NextBarOpen.");
    }
}
