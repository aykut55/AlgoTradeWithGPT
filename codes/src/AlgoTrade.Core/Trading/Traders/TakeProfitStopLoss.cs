using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

public enum ExitMode { Percent, Points, Amount, Price }
public enum ProfitBasis { Gross, Net }
public enum ExitTriggerMode { Close, HighLow }
public enum ExitKind { StopLoss, TakeProfit, TrailingStop, SteppedExit }

public sealed record TrailingStopRule
{
    public bool Enabled { get; set; }
    public ExitMode Mode { get; set; }
    public ProfitBasis Basis { get; set; }
    public double Activation { get; set; }
    public double Distance { get; set; }

    internal void Validate()
    {
        if (!Enum.IsDefined(Mode) || Mode == ExitMode.Price || !Enum.IsDefined(Basis) ||
            !double.IsFinite(Activation) || Activation < 0 || !double.IsFinite(Distance) ||
            Distance < 0 || (Enabled && Distance == 0))
            throw new InvalidDataException("TrailingStop requires Percent, Points or Amount, Activation >= 0 and Distance > 0.");
    }
}

public sealed record SteppedExitRule
{
    public bool Enabled { get; set; }
    public ExitMode Mode { get; set; }
    public ProfitBasis Basis { get; set; }
    public double Start { get; set; }
    public double Step { get; set; }
    public double End { get; set; }

    internal void Validate()
    {
        if (!Enum.IsDefined(Mode) || Mode == ExitMode.Price || !Enum.IsDefined(Basis) ||
            !double.IsFinite(Start) || !double.IsFinite(Step) || !double.IsFinite(End) ||
            Start < 0 || Step < 0 || End < Start || (Enabled && (Start == 0 || Step == 0)))
            throw new InvalidDataException("SteppedExit requires Percent, Points or Amount, Start > 0, Step > 0 and End >= Start.");
    }
}

public sealed record ExitRule
{
    public bool Enabled { get; set; }
    public ExitMode Mode { get; set; }
    public ProfitBasis Basis { get; set; }
    public double Value { get; set; }

    internal void Validate(string name)
    {
        if (!Enum.IsDefined(Mode) || !Enum.IsDefined(Basis) ||
            !double.IsFinite(Value) || Value < 0 || (Enabled && Value == 0))
            throw new InvalidDataException($"Invalid {name} rule. Enabled rules require a positive value.");
        if (Mode == ExitMode.Price && Basis == ProfitBasis.Net)
            throw new InvalidDataException($"{name}: Price is an absolute market level. Use Gross.");
    }
}

public readonly record struct ExitDecision(TradeSignals Signal, double Level, double ReferencePrice,
    ExitMode Mode, ProfitBasis Basis, double Value, ExitTriggerMode Trigger, int SignalBar, ExitKind Kind);

// Sabit seviyeler yalnızca girişte hesaplanır. Gerçekleşme ve komisyon SingleTrader'da kalır.
public sealed class TakeProfitStopLoss
{
    public double? StopLossLevel { get; private set; }
    public double? TakeProfitLevel { get; private set; }
    public double? TrailingStopLevel { get; private set; }
    public double? SteppedExitLevel { get; private set; }
    private double _stepValue;
    private ExitDecision? _takeProfitDecision;
    private ExitDecision? _stopLossDecision;

    internal ExitDecision? GetDecision(TradeSignals signal) => signal switch
    {
        TradeSignals.TakeProfit => _takeProfitDecision,
        TradeSignals.StopLoss => _stopLossDecision,
        _ => null
    };

    // CSX'in kapanışta ürettiği karar da standart gerçekleşme ve raporlama yolunu izler.
    internal bool RecordCloseDecision(TradeSignals signal, Position position, int barIndex, double close,
        ExitMode mode, double threshold, bool hit)
    {
        ExitDecision? decision = null;
        if (hit)
        {
            double level = position.EntryPrice + (int)position.Type * threshold * Unit(position, mode);
            var kind = signal == TradeSignals.TakeProfit ? ExitKind.TakeProfit : ExitKind.StopLoss;
            decision = new(signal, level, close, mode, ProfitBasis.Gross, Math.Abs(threshold),
                ExitTriggerMode.Close, barIndex, kind);
        }
        if (signal == TradeSignals.TakeProfit)
            _takeProfitDecision = decision;
        else
            _stopLossDecision = decision;
        return hit;
    }

    internal void Reset()
    {
        StopLossLevel = null;
        TakeProfitLevel = null;
        TrailingStopLevel = null;
        SteppedExitLevel = null;
        _takeProfitDecision = null;
        _stopLossDecision = null;
        _stepValue = 0;
    }

    internal void Open(Position position, TradeParams settings)
    {
        Reset();
        if (settings.TrailingStop.Enabled && settings.TrailingStop.Activation == 0)
            Advance(position, position.EntryPrice, settings);
        StopLossLevel = Level(position, settings.StopLoss, -1, settings);
        TakeProfitLevel = Level(position, settings.TakeProfit, 1, settings);
    }

    private static double? Level(Position position, ExitRule rule, int sign, TradeParams settings)
    {
        double? level = null;
        if (rule.Enabled)
        {
            int side = (int)position.Type;
            if (rule.Mode == ExitMode.Price)
            {
                // Mutlak seviye yalnızca girişin doğru tarafında geçerlidir.
                if ((rule.Value - position.EntryPrice) * side * sign > 0)
                    level = rule.Value;
            }
            else
            {
                double points = rule.Value * Unit(position, rule.Mode);
                level = TargetPrice(position, settings, rule.Basis, sign * points);
            }
        }
        return level;
    }

    private static double Unit(Position position, ExitMode mode) => mode switch
    {
        ExitMode.Percent => Math.Abs(position.EntryPrice) / 100,
        ExitMode.Amount => 1 / position.Quantity,
        ExitMode.Points => 1,
        _ => throw new InvalidOperationException("Unknown exit mode.")
    };

    private static double Fees(Position position, TradeParams settings, ProfitBasis basis, double price) =>
        basis == ProfitBasis.Net
            ? (position.EntryCommission + settings.CalculateCommission(position.UnitCount, price)) / position.Quantity : 0;

    // Net hedefte çıkış komisyonu hedef fiyatın kendisine bağlıdır.
    private static double TargetPrice(Position position, TradeParams settings, ProfitBasis basis, double points)
    {
        int side = (int)position.Type;
        double price = position.EntryPrice + side * (points + Fees(position, settings, basis, 0));
        if (basis == ProfitBasis.Net && settings.CommissionRate != 0)
            price /= 1 - side * Math.Sign(price) * settings.CommissionRate;
        return price;
    }

    // Önce mevcut seviyeleri sınarız. Bu barın iyileştirdiği seviyeler sonraki barda kullanılır.
    internal void Advance(Position position, double bestPrice, TradeParams settings)
    {
        int side = (int)position.Type;
        double points = side * (bestPrice - position.EntryPrice);
        var trail = settings.TrailingStop;
        if (trail.Enabled)
        {
            double fees = Fees(position, settings, trail.Basis, bestPrice);
            double unit = Unit(position, trail.Mode);
            if (trail.Activation == 0 || points - fees >= trail.Activation * unit)
            {
                // Yüzdesel mesafe izlenen zirve/dip fiyatına, aktivasyon girişe göredir.
                double distance = trail.Mode == ExitMode.Percent
                    ? Math.Abs(bestPrice - side * fees) * trail.Distance / 100 : trail.Distance * unit;
                double level = trail.Basis == ProfitBasis.Net && settings.CommissionRate != 0
                    ? TargetPrice(position, settings, trail.Basis, points - fees - distance)
                    : bestPrice - side * distance;
                if (!TrailingStopLevel.HasValue || side * (level - TrailingStopLevel.Value) > 0)
                    TrailingStopLevel = level;
            }
        }

        var steps = settings.SteppedExit;
        if (steps.Enabled)
        {
            double fees = Fees(position, settings, steps.Basis, bestPrice);
            double unit = Unit(position, steps.Mode);
            double profit = unit > 0 ? (points - fees) / unit : 0;
            if (profit >= steps.Start)
            {
                // Fiyat birden çok basamak atlasa bile tek hesap yeterlidir.
                double count = Math.Floor((Math.Min(profit, steps.End) - steps.Start) / steps.Step + 1e-10);
                double value = Math.Min(steps.End, steps.Start + count * steps.Step);
                if (value > _stepValue)
                {
                    _stepValue = value;
                    SteppedExitLevel = TargetPrice(position, settings, steps.Basis, value * unit);
                }
            }
        }
    }

    public ExitDecision? Evaluate(PositionType direction, in StockData bar, int index, TradeParams settings,
        bool checkTakeProfit = true, bool checkStopLoss = true)
    {
        bool longSide = direction == PositionType.Long;
        bool intrabar = settings.ExitTrigger == ExitTriggerMode.HighLow;
        double first = intrabar ? bar.Open : bar.Close;
        double? stop = checkStopLoss ? StopLossLevel : null;
        ExitKind kind = ExitKind.StopLoss;
        // Geri dönüşte ilk karşılaşılacak koruma seviyesi önceliklidir.
        if (checkStopLoss)
            Tighten(TrailingStopLevel, ExitKind.TrailingStop);
        if (checkTakeProfit)
            Tighten(SteppedExitLevel, ExitKind.SteppedExit);

        bool Stop(double price) => longSide ? price <= stop : price >= stop;
        bool Target(double price) => checkTakeProfit && (longSide ? price >= TakeProfitLevel : price <= TakeProfitLevel);
        ExitDecision? decision = null;
        if (Stop(first))
            decision = Create(kind, first);
        else if (Target(first))
            decision = Create(ExitKind.TakeProfit, first);
        else if (intrabar && Stop(longSide ? bar.Low : bar.High))
            decision = Create(kind, stop.GetValueOrDefault());
        else if (intrabar && Target(longSide ? bar.High : bar.Low))
            decision = Create(ExitKind.TakeProfit, TakeProfitLevel.GetValueOrDefault());

        // Strateji aynı barda iki çıkışı ayrı ayrı kontrol edebilir.
        if (checkTakeProfit)
            _takeProfitDecision = decision is { Signal: TradeSignals.TakeProfit } ? decision : null;
        if (checkStopLoss)
            _stopLossDecision = decision is { Signal: TradeSignals.StopLoss } ? decision : null;
        return decision;

        void Tighten(double? candidate, ExitKind source)
        {
            if (candidate.HasValue && (!stop.HasValue || (longSide ? candidate > stop : candidate < stop)))
            {
                stop = candidate;
                kind = source;
            }
        }

        ExitDecision Create(ExitKind source, double reference)
        {
            var (mode, basis, value) = source switch
            {
                ExitKind.TrailingStop => (settings.TrailingStop.Mode, settings.TrailingStop.Basis, settings.TrailingStop.Distance),
                ExitKind.SteppedExit => (settings.SteppedExit.Mode, settings.SteppedExit.Basis, _stepValue),
                ExitKind.TakeProfit => (settings.TakeProfit.Mode, settings.TakeProfit.Basis, settings.TakeProfit.Value),
                _ => (settings.StopLoss.Mode, settings.StopLoss.Basis, settings.StopLoss.Value)
            };
            double level = (source == ExitKind.TakeProfit ? TakeProfitLevel : stop).GetValueOrDefault();
            var signal = source is ExitKind.TakeProfit or ExitKind.SteppedExit ? TradeSignals.TakeProfit : TradeSignals.StopLoss;
            return new(signal, level, reference, mode, basis, value, settings.ExitTrigger, index, source);
        }
    }
}
