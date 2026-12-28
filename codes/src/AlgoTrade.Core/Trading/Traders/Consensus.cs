using System.Text.Json;
using AlgoTrade.Core.Trading.Strategies;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace AlgoTrade.Core.Trading.Traders;

public readonly record struct ConsensusDecision(TradeSignals Target, string Reason);

// Stratejiye yalnızca tamamlanan barlar açılır. Eğriler her adımda kopyalanmaz.
public sealed class ChildResult
{
    private readonly SingleTrader _trader;
    private TraderLists Lists => _trader.Lists;
    public string Id { get; }
    public string Name { get; }
    public int FirstBarIndex => Lists.FirstBarIndex;
    public int BarIndex => Lists.LastBarIndex;
    public TradeSignals RawStrategySignal => _trader.RawStrategySignal;
    public TradeSignals StrategySignal => _trader.StrategySignal;
    public TradeSignals LastSignal => _trader.LastSignal;
    public TradeSignals AppliedCommand => _trader.AppliedCommand;
    public EntryBlockReason EntryBlock => _trader.EntryBlock;
    public PositionType Position => _trader.Position.Type;
    public double GrossOpenProfit => Lists.GrossUnrealizedProfitAmountList[BarIndex];
    public double NetOpenProfit => Lists.NetUnrealizedProfitAmountList[BarIndex];
    public double GrossClosedProfit => Lists.GrossRealizedProfitAmountList[BarIndex];
    public double NetClosedProfit => Lists.NetRealizedProfitAmountList[BarIndex];

    internal ChildResult(string id, string name, SingleTrader trader)
    {
        Id = id;
        Name = name;
        _trader = trader;
    }

    public double GrossReturn(int index) => Read(Lists.GrossReturnAmountList, index);
    public double NetReturn(int index) => Read(Lists.NetReturnAmountList, index);
    public double GrossReturnPercent(int index) => Read(Lists.GrossReturnAmountPercentList, index);
    public double NetReturnPercent(int index) => Read(Lists.NetReturnAmountPercentList, index);

    private double Read(IReadOnlyList<double> curve, int index)
    {
        if (index < FirstBarIndex || index > BarIndex || index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        return curve[index];
    }
}

public readonly record struct ConsensusContext(int BarIndex, IReadOnlyList<ChildResult> Children)
{
    public (int Buy, int Sell, int Flat) CountVotes(bool useRaw)
    {
        int buy = 0, sell = 0, flat = 0;
        for (int i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            var signal = useRaw ? child.RawStrategySignal : child.Position switch
            {
                PositionType.Long => TradeSignals.Buy,
                PositionType.Short => TradeSignals.Sell,
                _ => TradeSignals.Flat
            };
            if (signal == TradeSignals.Buy) buy++;
            else if (signal == TradeSignals.Sell) sell++;
            else if (signal == TradeSignals.Flat) flat++;
        }
        return (buy, sell, flat);
    }
}

public interface IConsensusStrategy
{
    void Init(JsonElement args, int childCount);
    ConsensusDecision EvaluateConsensusSignal(ConsensusContext context);
    void Terminate() { }
}

internal static class ConsensusLoader
{
    internal static Func<IConsensusStrategy> Compile(string file)
    {
        var options = ScriptOptions.Default.WithFilePath(file)
            .AddReferences(typeof(IConsensusStrategy).Assembly, typeof(JsonElement).Assembly)
            .AddImports("System", "System.IO", "System.Text.Json", "AlgoTrade.Core.Trading.Traders",
                "AlgoTrade.Core.Trading.Strategies");
        var create = CSharpScript.Create<IConsensusStrategy>(File.ReadAllText(file), options).CreateDelegate();
        return () => create().GetAwaiter().GetResult()
            ?? throw new InvalidDataException($"Consensus script returned null: {file}");
    }
}
