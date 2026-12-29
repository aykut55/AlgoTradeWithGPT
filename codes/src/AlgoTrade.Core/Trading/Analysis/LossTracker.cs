namespace AlgoTrade.Core.Trading.Analysis;

internal sealed class LossTracker
{
    public int Count { get; private set; }
    public int Longest { get; private set; }
    public int Streak { get; private set; }
    public int Episodes { get; private set; }
    public int? FirstLoss { get; private set; }
    public int? FirstRecovery { get; private set; }
    public double Worst { get; private set; }
    public int? WorstBar { get; private set; }
    private int start;
    private double low;
    private int lowBar;

    public void Observe(int i, double pnl, Action<int, int, int?, double, int> emit)
    {
        if (pnl < 0)
        {
            if (Streak == 0)
            {
                Episodes++;
                FirstLoss ??= i;
                start = i;
                low = 0;
            }
            if (pnl < low)
            {
                low = pnl;
                lowBar = i;
            }
            if (pnl < Worst)
            {
                Worst = pnl;
                WorstBar = i;
            }
            Count++;
            Streak++;
            Longest = Math.Max(Longest, Streak);
        }
        else
            Finish(i, emit);
    }

    public void Finish(int? recovery, Action<int, int, int?, double, int> emit)
    {
        if (Streak > 0)
        {
            FirstRecovery ??= recovery;
            emit(start, Streak, recovery, low, lowBar);
            Streak = 0;
        }
    }
}
