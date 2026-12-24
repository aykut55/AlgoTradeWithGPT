namespace AlgoTrade.Core.Trading.Traders;

public sealed class Metrics
{
    public TradeSummary Trades { get; internal set; } = new();
    [System.Text.Json.Serialization.JsonInclude] public double InitialCapital { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double FinalCapital { get; private init; }
    public double NetProfit => FinalCapital - InitialCapital;
    public double TotalReturnPercent => InitialCapital > 0 ? 100 * NetProfit / InitialCapital : 0;
    [System.Text.Json.Serialization.JsonInclude] public double TotalCommission { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double TotalSlippage { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double? BuyAndHoldReturnPercent { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double MarketExposurePercent { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double MaximumDrawdown { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double MaximumDrawdownPercent { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public DateTime? PeakTime { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public DateTime? TroughTime { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public DateTime? RecoveredAt { get; private init; }
    public TimeSpan? RecoveryTime => RecoveredAt - TroughTime;
    public TimeSpan? UnderwaterDuration => RecoveredAt - PeakTime;
    [System.Text.Json.Serialization.JsonInclude] public double UlcerIndex { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double? CagrPercent { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double? SharpeRatio { get; private init; }
    [System.Text.Json.Serialization.JsonInclude] public double? SortinoRatio { get; private init; }
    public double? CalmarRatio => MaximumDrawdownPercent > 0 ? CagrPercent / MaximumDrawdownPercent : null;
    public double? RecoveryFactor => MaximumDrawdown > 0 ? NetProfit / MaximumDrawdown : null;
    public double? Sqn => Trades.Net.Sqn;

    [System.Text.Json.Serialization.JsonConstructor]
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
        foreach (var row in trader.Performances.Rows)
        {
            var trade = row.Trade;
            double cost = trade.EntryPrice - Reference(trade.EntryBarIndex);
            if (!trade.IsOpen)
            {
                double reference = trade.AutomaticExit is { Trigger: ExitTriggerMode.HighLow } exit
                    ? exit.ReferencePrice : trade.AtSessionClose ? bars[trade.ExitBarIndex].Close : Reference(trade.ExitBarIndex);
                cost += reference - trade.ExitPrice;
            }
            TotalSlippage += cost * (int)trade.Direction * trade.Quantity;
        }

        double peak = InitialCapital, sumSquares = 0;
        DateTime peakTime = bars[first].DateTime;
        int exposed = 0;
        for (int i = first; i <= last; i++)
        {
            // Açılışta işlem bu barı, kapanışta işlem sonraki barı etkiler.
            if (atOpen ? lists.BeforeStrategyPositionsList[i] != 0 : i > first && lists.PositionsList[i - 1] != 0)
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
        var daily = new RunningMoments();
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
}
