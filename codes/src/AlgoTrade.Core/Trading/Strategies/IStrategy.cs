namespace AlgoTrade.Core.Trading.Strategies;

public interface IStrategy
{
    void Reset();
    void Init(IReadOnlyList<StockData> bars);
    TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar);
    void Terminate();
}

internal sealed class EmptyStrategy : IStrategy
{
    public static EmptyStrategy Instance { get; } = new();

    public void Reset() { }
    public void Init(IReadOnlyList<StockData> bars) { }
    public TradeSignals Run(int barIndex, bool isFirstBar, bool isLastBar) => TradeSignals.None;
    public void Terminate() { }
}
