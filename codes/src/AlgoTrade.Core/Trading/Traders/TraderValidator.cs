using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

public sealed class TraderValidator
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private readonly SingleTrader _trader;
    private readonly HashSet<string> _failed = new();

    private TraderValidator(SingleTrader trader)
    {
        _trader = trader;
    }

    // Her koşum bağımsızdır. Barlar serbest bırakılmadan önce çağrılır.
    public static bool Validate(SingleTrader trader)
    {
        ArgumentNullException.ThrowIfNull(trader);
        if (!trader.Lists.IsFinalized || trader.Data.Bars.Count != trader.Lists.DataCount)
            throw new InvalidOperationException("Validate after FinalizeLists and before releasing the bars.");

        var validator = new TraderValidator(trader);
        validator.CheckBars();
        validator.CheckHistory();
        validator.LogSummary();
        return validator._failed.Count == 0;
    }

    private void CheckBars()
    {
        var lists = _trader.Lists;
        var history = _trader.TradeHistory;
        var bars = _trader.Data.Bars;
        double capital = _trader.TradeParams.InitialCapital;
        double realized = 0;
        double realizedPoints = 0;
        double closedFees = 0;
        double closedFeePoints = 0;
        double totalCommissionPoints = 0;
        double totalCommission = 0;
        int closed = 0;

        // İşlem geçmişini tek yönde ilerlet. Ters işlemde önce kapanış, sonra giriş yapılır.
        for (int i = lists.FirstBarIndex; i <= lists.LastBarIndex; i++)
        {
            double commission = 0;
            double commissionPoints = 0;
            while (closed < history.Count && history[closed].ExitBarIndex == i)
            {
                var trade = history[closed++];
                if (trade.EntryBarIndex == i)
                {
                    commission += trade.EntryCommission;
                    commissionPoints += trade.EntryCommission / trade.Quantity;
                }
                double points = (trade.ExitPrice - trade.EntryPrice) * (int)trade.Direction;
                realized += points * trade.Quantity;
                realizedPoints += points;
                closedFees += trade.Commission;
                closedFeePoints += trade.Commission / trade.Quantity;
                commissionPoints += trade.ExitCommission / trade.Quantity;
                commission += trade.ExitCommission;
            }

            var current = closed < history.Count ? history[closed] : history.OpenTrade;
            double pnl = 0;
            double pnlPoints = 0;
            double entryPrice = 0;
            double entryFee = 0;
            double entryFeePoints = 0;
            var direction = PositionType.Flat;
            if (current != null && current.EntryBarIndex <= i)
            {
                entryPrice = current.EntryPrice;
                entryFee = current.EntryCommission;
                entryFeePoints = entryFee / current.Quantity;
                if (current.EntryBarIndex == i)
                {
                    commissionPoints += entryFeePoints;
                    commission += entryFee;
                }

                direction = current.Direction;
                pnlPoints = (bars[i].Close - entryPrice) * (int)direction;
                pnl = pnlPoints * current.Quantity;
            }

            totalCommission += commission;
            totalCommissionPoints += commissionPoints;
            double netRealized = realized - closedFees;
            double netPnl = pnl - entryFee;
            double netRealizedPoints = realizedPoints - closedFeePoints;
            double netPnlPoints = pnlPoints - entryFeePoints;
            double gross = realized + pnl;
            double net = gross - totalCommission;
            Check(i, "Position", (int)direction, lists.PositionsList[i]);
            if (lists.SessionEndedList[i])
                Check(i, "SessionFlat", 0, lists.PositionsList[i]);

            Check(i, "CommissionPoints", commissionPoints, lists.CommissionPointsList[i]);
            Check(i, "TotalCommissionPoints", totalCommissionPoints, lists.TotalCommissionPointsList[i]);
            Check(i, "GrossRealizedPoints", realizedPoints, lists.GrossRealizedProfitPointsList[i]);
            Check(i, "NetRealizedPoints", netRealizedPoints, lists.NetRealizedProfitPointsList[i]);
            Check(i, "GrossPnLPoints", pnlPoints, lists.GrossUnrealizedProfitPointsList[i]);
            Check(i, "NetPnLPoints", netPnlPoints, lists.NetUnrealizedProfitPointsList[i]);
            double grossPointsReturn = realizedPoints + pnlPoints;
            double netPointsReturn = netRealizedPoints + netPnlPoints;
            Check(i, "GrossReturnPoints", grossPointsReturn, lists.GrossReturnPointsList[i]);
            Check(i, "NetReturnPoints", netPointsReturn, lists.NetReturnPointsList[i]);
            Check(i, "GrossBalancePoints", capital + grossPointsReturn, lists.GrossBalancePointsList[i]);
            Check(i, "NetBalancePoints", capital + netPointsReturn, lists.NetBalancePointsList[i]);
            Check(i, "GrossReturnPointsPercent", Percent(grossPointsReturn, capital), lists.GrossReturnPointsPercentList[i]);
            Check(i, "NetReturnPointsPercent", Percent(netPointsReturn, capital), lists.NetReturnPointsPercentList[i]);
            Check(i, "TrailingStop", lists.TrailingStopLevelList[i] ?? 0, lists.TrailingStopList[i]);

            Check(i, "NetRealizedPnL", netRealized, lists.NetRealizedProfitAmountList[i]);
            Check(i, "NetPnL", netPnl, lists.NetUnrealizedProfitAmountList[i]);
            Check(i, "NetComponents", netRealized + netPnl, lists.NetReturnAmountList[i]);
            Check(i, "Commission", commission, lists.CommissionAmountList[i]);
            Check(i, "TotalCommission", totalCommission, lists.TotalCommissionAmountList[i]);
            Check(i, "RealizedPnL", realized, lists.GrossRealizedProfitAmountList[i]);
            Check(i, "PnL", pnl, lists.GrossUnrealizedProfitAmountList[i]);
            Check(i, "GrossReturn", gross, lists.GrossReturnAmountList[i]);
            Check(i, "NetReturn", net, lists.NetReturnAmountList[i]);
            Check(i, "GrossBalance", capital + realized, lists.GrossBalanceAmountList[i]);
            Check(i, "NetBalance", capital + realized - totalCommission, lists.NetBalanceAmountList[i]);
            Check(i, "GrossEquity", capital + gross, lists.GrossEquityAmountList[i]);
            Check(i, "NetEquity", capital + net, lists.NetEquityAmountList[i]);

            Check(i, "GrossPnL%", Percent(pnlPoints, entryPrice), lists.GrossUnrealizedProfitPercentList[i]);
            Check(i, "NetPnL%", Percent(netPnlPoints, entryPrice), lists.NetUnrealizedProfitPercentList[i]);
            Check(i, "GrossRealized%", Percent(realized, capital), lists.GrossRealizedProfitPercentList[i]);
            Check(i, "NetRealized%", Percent(netRealized, capital), lists.NetRealizedProfitPercentList[i]);
            Check(i, "Commission%", Percent(commission, capital), lists.CommissionPercentList[i]);
            Check(i, "TotalCommission%", Percent(totalCommission, capital), lists.TotalCommissionPercentList[i]);
            Check(i, "GrossReturn%", Percent(gross, capital), lists.GrossReturnAmountPercentList[i]);
            Check(i, "NetReturn%", Percent(net, capital), lists.NetReturnAmountPercentList[i]);
            Check(i, "GrossBalance%", Percent(realized, capital), lists.GrossBalancePercentList[i]);
            Check(i, "NetBalance%", Percent(realized - totalCommission, capital), lists.NetBalancePercentList[i]);
            Check(i, "GrossEquity%", Percent(gross, capital), lists.GrossEquityPercentList[i]);
            Check(i, "NetEquity%", Percent(net, capital), lists.NetEquityPercentList[i]);
        }

        Check(lists.LastBarIndex, "ClosedTrades", history.Count, closed);
    }

    private static double Percent(double value, double basis)
    {
        return basis == 0 ? 0 : value / basis * 100;
    }

    private void CheckHistory()
    {
        var history = _trader.TradeHistory;
        var lists = _trader.Lists;
        int last = lists.LastBarIndex;
        double gross = 0;
        double realizedNet = 0;
        double commission = 0;

        foreach (var trade in history)
        {
            CheckTrade(trade, realizedNet);
            realizedNet += trade.NetProfit;
            gross += trade.GrossProfit;
            commission += trade.Commission;
        }

        if (history.OpenTrade != null)
        {
            CheckTrade(history.OpenTrade, realizedNet);
            commission += history.OpenTrade.EntryCommission;
        }

        Check(last, "History.GrossProfit", gross, lists.GrossRealizedProfitAmountList[last]);
        Check(last, "History.Commission", commission, lists.TotalCommissionAmountList[last]);
        Check(last, "Position.RealizedProfit", gross, _trader.Position.RealizedProfit);
        Check(last, "Position.UnrealizedProfit", _trader.Position.UnrealizedProfit, lists.GrossUnrealizedProfitAmountList[last]);
    }

    private void CheckTrade(TradeRecord trade, double realizedNet)
    {
        var lists = _trader.Lists;
        int entry = trade.EntryBarIndex;
        int end = trade.IsOpen ? lists.LastBarIndex : trade.ExitBarIndex;
        var settings = _trader.TradeParams;
        double Fee(double price) => (settings.CommissionPerOrder ?? trade.UnitCount * settings.CommissionMultiplier)
            + Math.Abs(price) * trade.Quantity * settings.CommissionRate;
        double fee = Fee(trade.EntryPrice);
        if (settings.ExecutionMode == ExecutionMode.NextBarOpen)
        {
            var command = trade.Direction == PositionType.Long ? TradeSignals.Buy : TradeSignals.Sell;
            Check(entry, "PriorEntrySignal", (int)command, entry > lists.FirstBarIndex
                ? (int)lists.EffectiveCommandList[entry - 1] : -1);
        }
        Check(entry, "Unit", (int)_trader.Unit, (int)trade.Unit);
        if (settings.PositionSizing.Mode == SizingMode.Fixed)
            Check(entry, "UnitCount", settings.UnitCount, trade.UnitCount);
        else
        {
            double capital = settings.InitialCapital +
                (settings.PositionSizing.Mode == SizingMode.EquityPercent ? realizedNet : 0);
            double budget = capital * settings.PositionSizing.Percent / 100;
            double step = trade.Unit == TradeUnit.Lot ? settings.LotStep : 1;
            double used = Math.Abs(trade.EntryPrice) * trade.Quantity + fee;
            double extra = Math.Abs(trade.EntryPrice) * trade.ContractMultiplier * step * (1 + settings.CommissionRate)
                + (settings.CommissionPerOrder.HasValue ? 0 : step * settings.CommissionMultiplier);
            Check(entry, "SizingStep", Math.Round(trade.UnitCount / step), trade.UnitCount / step);
            Check(entry, "SizingBudget", 1, used <= budget + 1e-8 && used + extra >= budget - 1e-8 ? 1 : 0);
        }
        Check(entry, "ContractMultiplier", _trader.TradeParams.ContractMultiplier, trade.ContractMultiplier);
        Check(entry, "EntryPrice", ExpectedPrice(entry, trade.Direction == PositionType.Long), trade.EntryPrice);
        if (trade.ExitBarIndex != entry)
            Check(entry, "EntryExecution", trade.EntryPrice, lists.ExecutionPriceList[entry]);
        Check(entry, "EntryCommission", fee, trade.EntryCommission);
        Check(entry, "EntryAllowed", 1, lists.IsTradeEnabledList[entry] && lists.EntryBlockReasonList[entry] == EntryBlockReason.None ? 1 : 0);
        Check(end, "BarsInPosition", end - entry, trade.BarsInPosition);

        if (!trade.IsOpen)
        {
            double profit = (trade.ExitPrice - trade.EntryPrice) * (int)trade.Direction * trade.Quantity;
            double? reference = trade.AtSessionClose ? _trader.Data.Bars[end].Close : null;
            if (trade.AtSessionClose)
                Check(end, "SessionClose", 1, lists.SessionEndedList[end] ? 1 : 0);
            if (trade.AutomaticExit is { } exit)
            {
                int i = exit.SignalBar;
                int delay = settings.ExecutionMode == ExecutionMode.NextBarOpen &&
                    exit.Trigger == ExitTriggerMode.Close && !trade.AtSessionClose ? 1 : 0;
                Check(end, "ExitSignalBar", i + delay, end);
                bool stop = exit.Kind != ExitKind.TakeProfit;
                var bar = _trader.Data.Bars[i];
                double? level = exit.Kind switch
                {
                    ExitKind.TrailingStop => lists.TrailingStopLevelList[i],
                    ExitKind.SteppedExit => lists.SteppedExitLevelList[i],
                    ExitKind.TakeProfit => lists.TakeProfitLevelList[i],
                    _ => lists.StopLossLevelList[i]
                };
                Check(i, "ExitLevel", exit.Level, level ?? double.PositiveInfinity);
                Check(i, "ExitSignal", (int)exit.Signal, (int)lists.EffectiveCommandList[i]);
                bool upward = (trade.Direction == PositionType.Long) != stop;
                if (exit.Trigger == ExitTriggerMode.HighLow)
                {
                    reference = upward ? Math.Max(bar.Open, exit.Level) : Math.Min(bar.Open, exit.Level);
                    Check(i, "ExitReference", reference.Value, exit.ReferencePrice);
                    Check(i, "ExitTouched", 1, (upward ? bar.High >= exit.Level : bar.Low <= exit.Level) ? 1 : 0);
                }
                else
                    Check(i, "ExitClose", 1, (upward ? bar.Close >= exit.Level : bar.Close <= exit.Level) ? 1 : 0);
            }
            Check(end, "ExitPrice", ExpectedPrice(end, trade.Direction == PositionType.Short, reference), trade.ExitPrice);
            if (trade.TradeId >= _trader.TradeHistory.Count || _trader.TradeHistory[trade.TradeId].ExitBarIndex != end)
                Check(end, "ExitExecution", trade.ExitPrice, lists.ExecutionPriceList[end]);
            double exitFee = Fee(trade.ExitPrice);
            Check(end, "ExitCommission", exitFee, trade.ExitCommission);
            Check(end, "GrossProfit", profit, trade.GrossProfit);
            Check(end, "NetProfit", profit - (fee + exitFee), trade.NetProfit);
            double grossPoints = profit / trade.Quantity;
            double netPoints = (profit - (fee + exitFee)) / trade.Quantity;
            Check(end, "Trade.GrossPoints", grossPoints, trade.GrossProfitPoints);
            Check(end, "Trade.NetPoints", netPoints, trade.NetProfitPoints);
            Check(end, "Trade.Gross%", Percent(grossPoints, trade.EntryPrice), trade.GrossProfitPercent);
            Check(end, "Trade.Net%", Percent(netPoints, trade.EntryPrice), trade.NetProfitPercent);
        }

        CheckExtremes(trade, end);
    }

    // İşlem kaydını kaynak bar ve kayma ayarlarıyla bağımsız olarak karşılaştır.
    private double ExpectedPrice(int index, bool isBuy, double? triggerPrice = null)
    {
        var bar = _trader.Data.Bars[index];
        var settings = _trader.TradeParams;
        double reference = triggerPrice ?? (settings.ExecutionMode == ExecutionMode.NextBarOpen ? bar.Open : bar.Close);
        double sign = isBuy ? 1 : -1;
        var mode = settings.SlippageEnabled ? settings.SlippageMode : SlippageMode.None;
        return mode switch
        {
            SlippageMode.HighLow => isBuy ? bar.High : bar.Low,
            SlippageMode.Fixed => reference + sign * settings.Slippage,
            SlippageMode.Percentage => reference + sign * Math.Abs(reference) * settings.Slippage / 100,
            _ => reference
        };
    }

    private void CheckExtremes(TradeRecord trade, int end)
    {
        var bars = _trader.Data.Bars;
        bool atClose = _trader.TradeParams.ExecutionMode == ExecutionMode.CurrentBarClose;
        int entry = trade.EntryBarIndex;
        double high = trade.EntryPrice;
        double low = trade.EntryPrice;

        // Kapanışta giriş yapılan barın yalnızca kapanışı, açılışta çıkılan barın yalnızca işlem fiyatı geçerlidir.
        if (atClose)
        {
            high = Math.Max(high, bars[entry].Close);
            low = Math.Min(low, bars[entry].Close);
        }

        int firstFull = atClose ? entry + 1 : entry;
        int lastFull = !atClose && !trade.IsOpen && !trade.AtSessionClose ? end - 1 : end;
        if (trade.AutomaticExit is { Trigger: ExitTriggerMode.HighLow } exit)
        {
            lastFull = end - 1;
            high = Math.Max(high, Math.Max(bars[end].Open, exit.ReferencePrice));
            low = Math.Min(low, Math.Min(bars[end].Open, exit.ReferencePrice));
        }
        for (int i = firstFull; i <= lastFull; i++)
        {
            high = Math.Max(high, bars[i].High);
            low = Math.Min(low, bars[i].Low);
        }
        if (!trade.IsOpen)
        {
            high = Math.Max(high, trade.ExitPrice);
            low = Math.Min(low, trade.ExitPrice);
        }

        double up = trade.EntryPrice == 0 ? 0 : 100 * (high - trade.EntryPrice) / trade.EntryPrice;
        double down = trade.EntryPrice == 0 ? 0 : 100 * (low - trade.EntryPrice) / trade.EntryPrice;
        bool isLong = trade.Direction == PositionType.Long;
        Check(end, "HighestPrice", high, trade.HighestPrice);
        Check(end, "LowestPrice", low, trade.LowestPrice);
        Check(end, "MFE", isLong ? up : -down, trade.MfePercent);
        Check(end, "MAE", isLong ? down : -up, trade.MaePercent);
    }

    private void Check(int index, string name, double expected, double actual)
    {
        double tolerance = 1e-8 + 1e-12 * Math.Abs(expected);
        if (!double.IsFinite(expected) || !double.IsFinite(actual) || Math.Abs(expected - actual) > tolerance)
        {
            // Aynı hata sonraki barlarda sürerse ilk hatalı barı göstermek yeterli.
            if (_failed.Add(name))
                _logger.WriteError($"[FAIL] SingleTrader #{_trader.Id} | BarIndex={index} | {name} | Expected={expected:R} | Actual={actual:R}");
        }
    }

    private void LogSummary()
    {
        var lists = _trader.Lists;
        _logger.WriteDetail($"TraderValidator | SingleTrader #{_trader.Id} | Bars={lists.FirstBarIndex}..{lists.LastBarIndex} | Closed={_trader.TradeHistory.Count} | Open={_trader.Position.IsOpen}");
        if (_failed.Count == 0)
        {
            _logger.WriteDetail("[OK] Gross/net PnL, realized PnL, returns and commissions in points, amounts and percentages");
            _logger.WriteDetail("[OK] GrossReturn, NetReturn, GrossBalance, NetBalance, GrossEquity, NetEquity");
            _logger.WriteDetail("[OK] TradeHistory gross profit and commission totals");
            if (_trader.TradeHistory.Count > 0)
                _logger.WriteDetail("[OK] Closed trades, prices, duration, MFE, MAE, gross and net profit");
            else
                _logger.WriteDetail("[SKIP] No closed trades to validate.");
        }
        else
            _logger.WriteError($"[FAIL] SingleTrader #{_trader.Id} | Checks failed: {string.Join(", ", _failed)}");
    }
}
