using AlgoTrade.Core.Trading.Strategies;
using System.Runtime.InteropServices;

namespace AlgoTrade.Core.Trading.Traders;

public sealed partial class TraderLists
{
    // Her bar son pozisyon değişikliğine indeksle bağlanır.
    private struct Bar
    {
        public double BeforeProfitPoints;
        public int BeforeStateIndex;
        public bool CanOpen;
        public double ProfitPoints;
        public int StateIndex;
        public int Wins;
        public int Losses;
        public int Skips;
        public sbyte Signal;
        public byte StrategyCommand;
        public byte AppliedCommand;
        public EntryBlockReason EntryBlock;
        public bool SessionEnded;
        private byte _command;
        private byte _exit;

        public TradeSignals Command { get => (TradeSignals)_command; set => _command = (byte)value; }
        public TradeSignals Exit { get => (TradeSignals)_exit; set => _exit = (byte)value; }
    }

    private struct Execution
    {
        public int BarIndex;
        public PositionType Direction;
        public double Price;
        public double? StopLossLevel;
        public double? TakeProfitLevel;
        public TradeUnit Unit;
        public double UnitCount;
        public double Quantity;
        public int Buys;
        public int Sells;
        public int Flats;
        public int Legs;
        public double Volume;
        public double Commission;
        public double TotalCommission;
        public double RealizedPoints;
        public double RealizedContractPoints;
        public double EntryCommission;
        public double EntryCommissionPoints;
        public double CommissionPoints;
        public double TotalCommissionPoints;
        public double ClosedCommission => TotalCommission - EntryCommission;
        public double ClosedCommissionPoints => TotalCommissionPoints - EntryCommissionPoints;
        public double RealizedAmount;
        public OrderStatus Status;
    }

    private readonly List<Bar> _bars = new();
    private readonly List<(double? Trail, double? Step)> _dynamicLevels = new();
    private readonly List<Execution> _executions = new();
    private double _capital;

    internal void Reset(int dataCount, double initialCapital)
    {
        StrategyName = string.Empty;
        StrategyParameters = [];
        PlotSeries = [];
        PlotIndicators = new Dictionary<string, double[]>();
        DataCount = dataCount;
        _bars.Clear();
        _dynamicLevels.Clear();
        FirstBarIndex = -1;
        BarCount = 0;
        _executions.Clear();
        _capital = initialCapital;
        ResetFinalLists();
    }

    internal void Init(int barCount, double initialCapital)
    {
        Reset(barCount, initialCapital);
        _bars.EnsureCapacity(barCount);
    }

    internal void OnFirstBar(SingleTrader trader)
    {
        if (_executions.Count != 0)
            throw new InvalidOperationException("Initialize the first bar once per run.");

        FirstBarIndex = trader.CurrentBarIndex;
        _executions.Add(new Execution { BarIndex = -1, Direction = PositionType.Flat });
    }

    internal void UpdateBeforeStrategy(SingleTrader trader)
    {
        int i = trader.CurrentBarIndex - FirstBarIndex;
        if (IsFinalized || _executions.Count == 0 || i != BarCount || _bars.Count != i)
            throw new InvalidOperationException($"Cannot start bar {trader.CurrentBarIndex}. Expected bar {FirstBarIndex + BarCount} after initialization.");

        var bar = i == 0 ? new Bar() : _bars[i - 1];
        bar.Exit = TradeSignals.None;
        bar.CanOpen = trader.CanOpen;
        bar.SessionEnded = trader.SessionEnded;

        // Açılışta gerçekleşen işlem bu barın strateji öncesi durumuna dahildir.
        UpdateExecution(trader, ref bar);
        bar.BeforeStateIndex = bar.StateIndex;
        bar.BeforeProfitPoints = trader.Position.UnrealizedProfitPoints;

        if (trader.TradeParams.TrailingStop.Enabled || trader.TradeParams.SteppedExit.Enabled)
        {
            var levels = trader.TakeProfitStopLoss;
            _dynamicLevels.Add((levels.TrailingStopLevel, levels.SteppedExitLevel));
        }
        _bars.Add(bar);
    }

    internal void UpdateAfterStrategy(SingleTrader trader)
    {
        int i = trader.CurrentBarIndex - FirstBarIndex;
        if (i != BarCount || _bars.Count != i + 1)
            throw new InvalidOperationException($"Start bar {trader.CurrentBarIndex} before completing it.");

        ref var bar = ref CollectionsMarshal.AsSpan(_bars)[i];
        var command = trader.LastSignal;
        bar.StrategyCommand = (byte)trader.StrategySignal;
        bar.AppliedCommand = (byte)trader.AppliedCommand;
        bar.EntryBlock = trader.EntryBlock;
        bar.Command = command;
        bar.Signal = command switch
        {
            TradeSignals.Buy => 1,
            TradeSignals.Sell => -1,
            TradeSignals.Flat or TradeSignals.TakeProfit or TradeSignals.StopLoss => 0,
            _ => bar.Signal
        };

        if (command == TradeSignals.Skip)
            bar.Skips++;

        // Kaymalı girişte gerçekleşme fiyatı kapanıştan farklı olabilir.
        UpdateExecution(trader, ref bar);
        bar.ProfitPoints = trader.Position.UnrealizedProfitPoints;
        if (bar.ProfitPoints > 0)
            bar.Wins++;
        else if (bar.ProfitPoints < 0)
            bar.Losses++;

        BarCount++;
    }

    private void UpdateExecution(SingleTrader trader, ref Bar bar)
    {
        var previous = _executions[^1].Direction;
        if (trader.Position.Type != previous)
        {
            // Yön değişiminde kapanan ve açılan kontratların ücretleri aynı bara yazılır.
            double exitCommission = 0;
            if (previous != PositionType.Flat)
            {
                var closedTrade = trader.TradeHistory[^1];
                bar.Exit = closedTrade.ExitSignal;
                exitCommission = closedTrade.ExitCommission;
            }

            RecordExecution(trader, exitCommission);
            bar.StateIndex = _executions.Count - 1;
        }
    }

    // Dışarıda veri indeksi, ortak kayıtlarda yalnızca işlenen aralığın sırası kullanılır.
    private ref readonly Bar BarAt(int barIndex) => ref CollectionsMarshal.AsSpan(_bars)[barIndex - FirstBarIndex];
    private ref readonly Execution BeforeState(int i) => ref CollectionsMarshal.AsSpan(_executions)[BarAt(i).BeforeStateIndex];

    private void RecordExecution(SingleTrader trader, double exitCommission)
    {
        int index = trader.CurrentBarIndex;
        var position = trader.Position;
        var state = _executions[^1];
        bool sameBar = state.BarIndex == index;
        double priorFee = sameBar ? state.Commission : 0;
        double priorPoints = sameBar ? state.CommissionPoints : 0;
        state.StopLossLevel = trader.TakeProfitStopLoss.StopLossLevel;
        state.TakeProfitLevel = trader.TakeProfitStopLoss.TakeProfitLevel;
        var previous = state.Direction;
        double price = position.IsOpen ? position.EntryPrice : position.ExitPrice;

        state.BarIndex = index;
        state.Status = (previous, position.Type) switch
        {
            (PositionType.Flat, PositionType.Long) => OrderStatus.OpenLong,
            (PositionType.Short, PositionType.Long) => OrderStatus.ShortToLong,
            (PositionType.Flat, PositionType.Short) => OrderStatus.OpenShort,
            (PositionType.Long, PositionType.Short) => OrderStatus.LongToShort,
            (PositionType.Long, PositionType.Flat) => OrderStatus.CloseLong,
            (PositionType.Short, PositionType.Flat) => OrderStatus.CloseShort,
            _ => throw new InvalidOperationException("Invalid position transition.")
        };

        if (position.Type == PositionType.Long)
            state.Buys++;
        else if (position.Type == PositionType.Short)
            state.Sells++;
        else
            state.Flats++;

        // Ters yönde işlemde eski miktar kapatılır ve yeni miktar açılır.
        double volume = state.UnitCount + position.UnitCount;
        int legs = previous != PositionType.Flat && position.IsOpen ? 2 : 1;
        state.Legs += legs;
        state.Volume += volume;

        // Kapanış eski miktarla, yeni giriş kendi miktarıyla puana çevrilir.
        double exitPoints = previous == PositionType.Flat ? 0 : exitCommission / state.Quantity;
        state.EntryCommission = position.IsOpen ? position.EntryCommission : 0;
        state.EntryCommissionPoints = position.IsOpen ? position.EntryCommission / position.Quantity : 0;
        state.Commission = exitCommission + state.EntryCommission;
        state.CommissionPoints = exitPoints + state.EntryCommissionPoints;
        state.TotalCommission += state.Commission;
        state.TotalCommissionPoints += state.CommissionPoints;
        // Açılış emri ve bar içi çıkış aynı barda gerçekleşebilir.
        state.Commission += priorFee;
        state.CommissionPoints += priorPoints;

        state.Direction = position.Type;
        state.Unit = position.Unit;
        state.UnitCount = position.UnitCount;
        state.Quantity = position.Quantity;
        state.Price = price;
        state.RealizedContractPoints = position.RealizedProfitContractPoints;
        state.RealizedPoints = position.RealizedProfitPoints;
        state.RealizedAmount = position.RealizedProfit;
        _executions.Add(state);
    }

    private ref readonly Execution State(int i) => ref CollectionsMarshal.AsSpan(_executions)[BarAt(i).StateIndex];
    private bool Changed(int i) => State(i).BarIndex == i;
    private static double Percent(double value, double basis) => basis == 0 ? 0 : 100 * value / basis;

    private OrderStatus Status(int i)
    {
        var state = State(i);
        var status = OrderStatus.None;

        if (state.BarIndex == i)
            status = state.Status;
        else if (BarAt(i).Command == TradeSignals.Skip)
        {
            status = state.Direction switch
            {
                PositionType.Long => OrderStatus.SkipLong,
                PositionType.Short => OrderStatus.SkipShort,
                _ => OrderStatus.SkipFlat
            };
        }

        return status;
    }
}
