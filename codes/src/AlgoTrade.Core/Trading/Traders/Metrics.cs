namespace AlgoTrade.Core.Trading.Traders;

public sealed class Metrics
{
    public TradeSummary Trades { get; } = new();
    public double InitialCapital { get; }
    public double FinalCapital { get; }
    public double NetProfit => FinalCapital - InitialCapital;
    public double TotalReturnPercent => InitialCapital > 0 ? 100 * NetProfit / InitialCapital : 0;
    public double TotalCommission { get; }
    public double TotalSlippage { get; }
    public double? BuyAndHoldReturnPercent { get; }
    public double MarketExposurePercent { get; }
    public double MaximumDrawdown { get; }
    public double MaximumDrawdownPercent { get; }
    public DateTime? PeakTime { get; }
    public DateTime? TroughTime { get; }
    public DateTime? RecoveredAt { get; }
    public TimeSpan? RecoveryTime => RecoveredAt - TroughTime;
    public TimeSpan? UnderwaterDuration => RecoveredAt - PeakTime;
    public double UlcerIndex { get; }
    public double? CagrPercent { get; }
    public double? SharpeRatio { get; }
    public double? SortinoRatio { get; }
    public double? CalmarRatio => MaximumDrawdownPercent > 0 ? CagrPercent / MaximumDrawdownPercent : null;
    public double? RecoveryFactor => MaximumDrawdown > 0 ? NetProfit / MaximumDrawdown : null;
    public double? Sqn { get; }

    internal Metrics() { }

    internal Metrics(SingleTrader trader)
    {
        Trades = trader.Statistics.All;
        var lists = trader.Lists;
        var bars = trader.Data.Bars;
        int first = lists.FirstBarIndex, last = lists.LastBarIndex;
        InitialCapital = trader.TradeParams.InitialCapital;
        FinalCapital = lists.NetEquityAmountList[last];
        TotalCommission = lists.TotalCommissionAmountList[last];
        double startPrice = bars[first].Open;
        if (startPrice > 0)
            BuyAndHoldReturnPercent = 100 * (bars[last].Close - startPrice) / startPrice;

        // Kayma gerçekleşme fiyatına zaten dahildir. Ters işlemde iki bacağı ayrı say.
        bool atOpen = trader.TradeParams.ExecutionMode == ExecutionMode.NextBarOpen;
        double Reference(int i) => atOpen ? bars[i].Open : bars[i].Close;
        var outcomes = new Moments();
        foreach (var row in trader.Performances.Rows)
        {
            var trade = row.Trade;
            double cost = trade.EntryPrice - Reference(trade.EntryBarIndex);
            if (!trade.IsOpen)
            {
                cost += Reference(trade.ExitBarIndex) - trade.ExitPrice;
                outcomes.Add(trade.NetProfit);
            }
            TotalSlippage += cost * (int)trade.Direction * trade.Quantity;
        }
        if (outcomes.Deviation > 0)
            Sqn = Math.Sqrt(outcomes.Count) * outcomes.Mean / outcomes.Deviation;

        double peak = InitialCapital, sumSquares = 0;
        DateTime peakTime = bars[first].DateTime;
        int exposed = 0;
        for (int i = first; i <= last; i++)
        {
            // Açılışta işlem bu barı, kapanışta işlem sonraki barı etkiler.
            if (atOpen ? lists.PositionsList[i] != 0 : i > first && lists.PositionsList[i - 1] != 0)
                exposed++;

            double equity = lists.NetEquityAmountList[i];
            DateTime time = bars[i].DateTime;
            if (equity >= peak)
            {
                if (TroughTime.HasValue && !RecoveredAt.HasValue)
                    RecoveredAt = time;
                peak = equity;
                peakTime = time;
            }
            double drop = peak - equity;
            double percent = 100 * drop / peak;
            sumSquares += percent * percent;
            MaximumDrawdown = Math.Max(MaximumDrawdown, drop);
            if (percent > MaximumDrawdownPercent)
            {
                MaximumDrawdownPercent = percent;
                PeakTime = peakTime;
                TroughTime = time;
                RecoveredAt = null;
            }
        }
        UlcerIndex = Math.Sqrt(sumSquares / lists.BarCount);
        MarketExposurePercent = 100.0 * exposed / lists.BarCount;

        double days = (bars[last].DateTime - bars[first].DateTime).TotalDays;
        if (days > 0 && FinalCapital >= 0)
        {
            double annual = 100 * (Math.Pow(FinalCapital / InitialCapital, 365.2425 / days) - 1);
            if (double.IsFinite(annual))
                CagrPercent = annual;
        }

        // Günlük net getiriler, yıllık 252 işlem günü ve sıfır hedef getiri.
        var daily = new Moments();
        double downsideSquares = 0;
        foreach (var period in trader.Performances.Daily)
        {
            if (period.ReturnPercent is double value)
            {
                daily.Add(value);
                if (value < 0)
                    downsideSquares += value * value;
            }
        }
        if (daily.Count == trader.Performances.Daily.Count && daily.Count >= 2)
        {
            if (daily.Deviation > 0)
                SharpeRatio = Math.Sqrt(252) * daily.Mean / daily.Deviation;
            if (downsideSquares > 0)
                SortinoRatio = Math.Sqrt(252) * daily.Mean / Math.Sqrt(downsideSquares / daily.Count);
        }
    }

    private struct Moments
    {
        private double _sum;
        public int Count { get; private set; }
        public double Mean { get; private set; }
        public readonly double Deviation => Count > 1 ? Math.Sqrt(_sum / (Count - 1)) : 0;

        public void Add(double value)
        {
            Count++;
            double delta = value - Mean;
            Mean += delta / Count;
            _sum += delta * (value - Mean);
        }
    }
}
