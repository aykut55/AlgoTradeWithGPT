using System.Collections.ObjectModel;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

public sealed class TradeRecord
{
    public int TradeId { get; }
    public PositionType Direction { get; }
    public TradeSignals EntrySignal { get; }
    public TradeUnit Unit { get; }
    public double UnitCount { get; }
    public double ContractCount => Unit == TradeUnit.Contract ? UnitCount : 0;
    public double ShareCount => Unit == TradeUnit.Share ? UnitCount : 0;
    public double LotCount => Unit == TradeUnit.Lot ? UnitCount : 0;
    public double ContractMultiplier { get; }
    public double Quantity => UnitCount * ContractMultiplier;
    public int EntryBarIndex { get; }
    public DateTime EntryTime { get; }
    public double EntryPrice { get; }

    public bool IsOpen => ExitBarIndex == -1;
    public int BarsInPosition { get; private set; }
    public double HighestPrice { get; private set; }
    public double LowestPrice { get; private set; }
    public int HighestPriceBarIndex { get; private set; }
    public int LowestPriceBarIndex { get; private set; }

    public double MfePercent => ProfitPercent(Direction == PositionType.Long ? HighestPrice : LowestPrice);
    public double MaePercent => ProfitPercent(Direction == PositionType.Long ? LowestPrice : HighestPrice);

    public int ExitBarIndex { get; private set; } = -1;
    public DateTime ExitTime { get; private set; }
    public double ExitPrice { get; private set; }
    public TradeSignals ExitSignal { get; private set; }
    public ExitDecision? AutomaticExit { get; internal set; }
    public string Transition { get; private set; } = string.Empty;
    public bool AtSessionClose { get; internal set; }
    public string ExitReason => AutomaticExit is { } exit ? exit.Kind.ToString() : ExitSignal switch
    {
        TradeSignals.Flat when AtSessionClose => "EndOfSession",
        TradeSignals.Buy or TradeSignals.Sell => "ReverseSignal",
        _ => ExitSignal.ToString()
    };

    // İşlem yüzdeleri giriş fiyatına göredir. Açık kâr/zarar TraderLists üzerinden izlenir.
    public double GrossProfitPoints => IsOpen ? 0 : (ExitPrice - EntryPrice) * (int)Direction;
    public double NetProfitPoints => GrossProfitPoints - CommissionPoints;
    public double GrossProfitPercent => Position.CalculatePercent(GrossProfitPoints, EntryPrice);
    public double NetProfitPercent => Position.CalculatePercent(NetProfitPoints, EntryPrice);
    public double RealizedProfitPercent => GrossProfitPercent;
    public double EntryCommissionPoints => EntryCommission / Quantity;
    public double ExitCommissionPoints => ExitCommission / Quantity;
    public double CommissionPoints => EntryCommissionPoints + ExitCommissionPoints;
    public double GrossProfit { get; private set; }
    public double EntryCommission { get; }
    public double ExitCommission { get; private set; }
    public double Commission => EntryCommission + ExitCommission;
    public double NetProfit => GrossProfit - Commission;

    internal TradeRecord(int id, Position position, DateTime time)
    {
        TradeId = id;
        Direction = position.Type;
        EntrySignal = Direction == PositionType.Long ? TradeSignals.Buy : TradeSignals.Sell;
        Unit = position.Unit;
        UnitCount = position.UnitCount;
        ContractMultiplier = position.ContractMultiplier;
        EntryBarIndex = position.EntryBarIndex;
        EntryTime = time;
        EntryPrice = position.EntryPrice;
        EntryCommission = position.EntryCommission;
        HighestPrice = LowestPrice = EntryPrice;
        HighestPriceBarIndex = LowestPriceBarIndex = EntryBarIndex;
    }

    private double ProfitPercent(double price)
    {
        return Position.CalculatePercent((price - EntryPrice) * (int)Direction, EntryPrice);
    }

    internal void Update(int barIndex, double high, double low)
    {
        BarsInPosition = barIndex - EntryBarIndex;
        if (high > HighestPrice)
        {
            HighestPrice = high;
            HighestPriceBarIndex = barIndex;
        }

        if (low < LowestPrice)
        {
            LowestPrice = low;
            LowestPriceBarIndex = barIndex;
        }
    }

    internal void Close(int index, DateTime time, double price, TradeSignals signal, double profit, double commission)
    {
        Update(index, price, price);
        ExitBarIndex = index;
        ExitTime = time;
        ExitPrice = price;
        ExitSignal = signal;
        GrossProfit = profit;
        ExitCommission = commission;
    }

    internal void SetTransition(PositionType nextPosition)
    {
        if (Direction == PositionType.Long)
            Transition = nextPosition == PositionType.Short ? "Al-Sat" : "Al-Flat";
        else
            Transition = nextPosition == PositionType.Long ? "Sat-Al" : "Sat-Flat";
    }
}

public sealed class TradeHistory : ReadOnlyCollection<TradeRecord>
{
#nullable disable
    public TradeRecord OpenTrade { get; private set; }

    public double ClosedNetProfit { get; private set; }

    internal TradeHistory() : base(new List<TradeRecord>())
    {
    }

    internal void Open(Position position, DateTime time)
    {
        OpenTrade = new TradeRecord(Count + 1, position, time);
    }

    internal void Close(int index, DateTime time, double price, TradeSignals signal, double profit, double commission)
    {
        OpenTrade.Close(index, time, price, signal, profit, commission);
        ClosedNetProfit += OpenTrade.NetProfit;
        Items.Add(OpenTrade);
        OpenTrade = null;
    }

    internal void Reset()
    {
        OpenTrade = null;
        ClosedNetProfit = 0;
        Items.Clear();
    }
#nullable restore
}
