// Position üzerinden ilk çocuk, tam uzlaşma veya ağırlıklı oy.
public sealed class CustomConsensus : IConsensusStrategy
{
    private string mode = "";
    private int[] weights = Array.Empty<int>();

    public void Init(JsonElement args, int childCount)
    {
        if (childCount < 1) throw new InvalidDataException("Etkin hesap yok.");
        mode = args.GetProperty("Mode").GetString() ?? "";
        if (mode is not ("First" or "All" or "Weighted"))
            throw new InvalidDataException("Mode: First, All veya Weighted.");
        if (mode == "Weighted")
        {
            var list = args.GetProperty("Weights");
            if (list.GetArrayLength() != childCount)
                throw new InvalidDataException("Her etkin hesap için bir ağırlık gerekli.");
            weights = new int[childCount];
            for (int i = 0; i < childCount; i++)
            {
                weights[i] = list[i].GetInt32();
                if (weights[i] < 1) throw new InvalidDataException("Ağırlıklar pozitif olmalı.");
            }
        }
    }

    public ConsensusDecision EvaluateConsensusSignal(ConsensusContext context)
    {
        long score = (int)context.Children[0].Position;
        if (mode == "Weighted")
        {
            score = 0;
            for (int i = 0; i < context.Children.Count; i++)
                score += (long)weights[i] * (int)context.Children[i].Position;
        }
        else if (mode == "All")
        {
            for (int i = 1; i < context.Children.Count; i++)
                if ((int)context.Children[i].Position != score) score = 0;
        }
        var target = score > 0 ? TradeSignals.Buy : score < 0 ? TradeSignals.Sell : TradeSignals.Flat;
        return new ConsensusDecision(target, mode);
    }
}

return new CustomConsensus();
