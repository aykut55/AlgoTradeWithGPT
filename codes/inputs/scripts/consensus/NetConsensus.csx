public sealed class NetConsensus : IConsensusStrategy
{
    private bool useRaw;
    private int threshold;

    public void Init(JsonElement args, int childCount)
    {
        useRaw = args.GetProperty("Source").GetString() switch
        {
            "Position" => false,
            "RawStrategySignal" => true,
            _ => throw new InvalidDataException("Consensus.Source must be Position or RawStrategySignal.")
        };
        threshold = args.GetProperty("MinNetCount").GetInt32();
        if (threshold < 1 || threshold > childCount)
            throw new InvalidDataException("MinNetCount must be between 1 and the enabled child count.");
    }

    public ConsensusDecision EvaluateConsensusSignal(ConsensusContext context)
    {
        var (buy, sell, flat) = context.CountVotes(useRaw);
        int votes = buy + sell + flat;
        int net = buy - sell;
        var target = votes == 0 ? TradeSignals.None :
            net >= threshold ? TradeSignals.Buy : net <= -threshold ? TradeSignals.Sell : TradeSignals.Flat;
        return new ConsensusDecision(target, votes == 0 ? "NoSignal" : "NetConsensus");
    }
}

return new NetConsensus();
