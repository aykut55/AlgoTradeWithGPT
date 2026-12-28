public sealed class MajorityConsensus : IConsensusStrategy
{
    private bool useRaw;

    public void Init(JsonElement args, int childCount)
    {
        useRaw = args.GetProperty("Source").GetString() switch
        {
            "Position" => false,
            "RawStrategySignal" => true,
            _ => throw new InvalidDataException("Consensus.Source must be Position or RawStrategySignal.")
        };
    }

    public ConsensusDecision EvaluateConsensusSignal(ConsensusContext context)
    {
        var (buy, sell, flat) = context.CountVotes(useRaw);
        int votes = buy + sell + flat;
        var target = votes == 0 ? TradeSignals.None :
            buy * 2 > votes ? TradeSignals.Buy : sell * 2 > votes ? TradeSignals.Sell : TradeSignals.Flat;
        return new ConsensusDecision(target, votes == 0 ? "NoSignal" : "MajorityConsensus");
    }
}

return new MajorityConsensus();
