using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Strategies;

public enum ReplayMode { RawSignals, FinalSignals }

public sealed class ReplaySignalStrategy : StrategyBase
{
    private readonly TradeSignals[] _input = [];
    private readonly bool _memory;
    private readonly ReplayMode _mode;
    private TradeSignals[] _signals = [];
    internal bool Final { get; private set; }

    public ReplaySignalStrategy() { }

    public ReplaySignalStrategy(IReadOnlyList<TradeSignals> signals, ReplayMode mode = ReplayMode.RawSignals)
    {
        ArgumentNullException.ThrowIfNull(signals);
        _memory = true;
        _input = signals.ToArray();
        _mode = mode;
    }

    protected override void OnReset()
    {
        _signals = [];
        Final = false;
    }

    protected override void OnInit(IReadOnlyList<StockData> bars)
    {
        OnReset();
        ReplayMode mode = _memory ? _mode : ReadEnum("SignalMode", ReplayMode.RawSignals);
        if (!Enum.IsDefined(mode))
            throw new InvalidDataException("Geçersiz Replay modu.");
        Final = mode == ReplayMode.FinalSignals;
        if (_memory)
        {
            if (_input.Length != bars.Count || _input.Any(s => !Enum.IsDefined(s)))
                throw new InvalidDataException("Sinyal sayısı veya TradeSignals değeri geçersiz.");
            _signals = _input;
        }
        else
        {
            var data = Trader.Data;
            string symbol = AppSettings.SymbolKey(data.Metadata.GetValueOrDefault("GrafikSembol", ""));
            string period = StockPeriod.Normalize(data.Metadata.GetValueOrDefault("GrafikPeriyot", ""));
            string path = ResolveFile(GetArgument("SignalFile", ""), symbol, period);
            string column = GetArgument("SignalColumn", "Signal");
            if (Path.GetExtension(path).Equals(".stb", StringComparison.OrdinalIgnoreCase))
                _signals = SignalReader.ReadArchive(path, bars, symbol, period, column, mode);
            else
                _signals = SignalReader.Read(path, bars, symbol, period, column, GetArgument("RecordMode", "Sparse"));
        }
    }

    internal static string ResolveFile(string file, string symbol, string period)
    {
        if (!Path.IsPathFullyQualified(file) || symbol.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            period.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || symbol == ".." || period == "..")
            throw new InvalidDataException("Geçersiz sinyal dosyası, sembol veya periyot.");
        return file.Replace("{Symbol}", symbol).Replace("{Period}", period);
    }

    protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
    {
        TradeSignals value = _signals[barIndex];
        Trader.CaptureRawStrategySignal(value);
        TradeSignals result = value;
        if (!Final)
        {
            result = ResolveSignals(barIndex, value == TradeSignals.Buy, value == TradeSignals.Sell,
                value == TradeSignals.Flat, value == TradeSignals.Skip);
            if (result == TradeSignals.None && Position.IsOpen && IsExitManagedByStrategy &&
                ((value == TradeSignals.TakeProfit && Trader.Signals.TakeProfitEnabled) ||
                 (value == TradeSignals.StopLoss && Trader.Signals.StopLossEnabled)))
                result = value;
        }
        return result;
    }

    protected override void OnTerminate() => _signals = [];
}
