using AlgoTrade.Core;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static AlgoTrade.Core.Trading.Strategies.TradeSignals;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class SingleTraderTests
{
    [TestMethod]
    [DataRow(Buy, Sell)]
    [DataRow(Sell, Buy)]
    public void MultipleTraderReEntryRequiresFreshConsensus(TradeSignals same, TradeSignals opposite)
    {
        var gate = new ReEntryGate();
        var position = new Position();
        position.Open(same == Buy ? PositionType.Long : PositionType.Short, new TradeParams(), 100, 0, 1);
        var settings = new ReEntrySettings();
        void Exit(TradeSignals exit, ReEntrySettings policy, TradeSignals consensus)
        {
            var trade = new TradeRecord(1, position, DateTime.UnixEpoch) { AtSessionClose = exit == Flat };
            trade.Close(1, DateTime.UnixEpoch.AddMinutes(5), 99, exit, -1, 0);
            gate.OnClosed(trade, policy, consensus);
        }
        foreach (var exit in new[] { StopLoss, TakeProfit })
        {
            Exit(exit, settings, same);
            Assert.AreEqual(None, gate.Apply(same));
            Assert.AreEqual(None, gate.Apply(None));
            Assert.AreEqual(None, gate.Apply(same));
            Assert.AreEqual(Flat, gate.Apply(Flat));
            Assert.AreEqual(same, gate.Apply(same));
            Exit(exit, settings, same);
            Assert.AreEqual(opposite, gate.Apply(opposite));
            Exit(exit, settings, Flat);
            Assert.AreEqual(same, gate.Apply(same));
        }
        Exit(Flat, settings, same);
        Assert.AreEqual(same, gate.Apply(same));
        Exit(Flat, settings with { AfterSessionEnd = ReEntryMode.WaitOppositeSignal }, same);
        Assert.AreEqual(Flat, gate.Apply(Flat));
        Assert.AreEqual(None, gate.Apply(same));
        Assert.AreEqual(opposite, gate.Apply(opposite));
        Assert.AreEqual(same, gate.Apply(same));
        Exit(StopLoss, settings with { AfterStopLoss = ReEntryMode.Immediate }, same);
        Assert.AreEqual(same, gate.Apply(same));
        Exit(TakeProfit, settings, same);
        gate.Reset();
        Assert.AreEqual(same, gate.Apply(same));
    }

    private sealed class Orders(params TradeSignals[] signals) : StrategyBase
    {
        public bool Valid { get; set; } = true;
        public override bool IsValidParameterCombination() => Valid;
        protected override void OnReset() { }
        protected override void OnInit(IReadOnlyList<StockData> bars) { }
        protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar) =>
            barIndex < signals.Length ? signals[barIndex] : None;
        protected override void OnTerminate() { }
    }

    private static StockData Bar(double open, double close, double? high = null, double? low = null) =>
        new() { Open = open, Close = close, High = high ?? Math.Max(open, close), Low = low ?? Math.Min(open, close) };

    private static SingleTrader Create(TradeParams settings, StrategyBase strategy, params StockData[] bars)
    {
        for (int i = 0; i < bars.Length; i++)
            bars[i].DateTime = new DateTime(2026, 1, 5, 10, 0, 0).AddMinutes(i);

        var trader = new SingleTrader();
        trader.SetData(new LoadedStockData([.. bars], new Dictionary<string, string> { ["GrafikPeriyot"] = "1" }));
        trader.SetTradeParams(settings);
        trader.SetStrategy(strategy);
        return trader;
    }

    private static void Run(SingleTrader trader)
    {
        trader.Init();
        int count = trader.Data.Bars.Count;
        for (int i = 0; i < count; i++)
            trader.Run(i, i == 0, i == count - 1);
        trader.Terminate();
        Assert.IsTrue(trader.AnalysisCompleted);
        Assert.IsTrue(TraderValidator.Validate(trader));
    }

    private sealed class FilteredOrders(params TradeSignals[] signals) : StrategyBase
    {
        protected override void OnReset() { }
        protected override void OnInit(IReadOnlyList<StockData> bars) { }
        protected override void OnTerminate() { }

        protected override TradeSignals OnStep(int barIndex, bool isFirstBar, bool isLastBar)
        {
            var signal = signals[barIndex];
            return signal == Skip ? Skip : ResolveSignals(barIndex, signal == Buy, signal == Sell, signal == Flat);
        }
    }

    [TestMethod]
    [DataRow(106d, TakeProfit)]
    [DataRow(97d, StopLoss)]
    public void RawSellSurvivesAutomaticExit(double price, TradeSignals exit)
    {
        var trader = Create(new TradeParams { ExecutionMode = ExecutionMode.CurrentBarClose },
            new FilteredOrders(Buy, Sell), Bar(100, 100), Bar(100, price));
        Run(trader);
        Assert.AreEqual(Sell, trader.RawStrategySignal);
        Assert.AreEqual(exit, trader.StrategySignal);
        Assert.AreEqual(exit, trader.AppliedCommand);
        Assert.IsFalse(trader.Position.IsOpen);
    }

    [TestMethod]
    public void RawDirectionPrecedesTimeFilterAndClearsBetweenBarsAndRuns()
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.CurrentBarClose,
            TradeFilter = new() { FilterTime = true, Start = new TimeOnly(11, 0), End = new TimeOnly(12, 0) }
        };
        var trader = Create(settings, new FilteredOrders(Buy, Skip, Flat),
            Bar(100, 100), Bar(100, 100), Bar(100, 100));
        trader.Init();
        trader.Run(0, true, false);
        Assert.AreEqual(Buy, trader.RawStrategySignal);
        Assert.AreEqual(Flat, trader.StrategySignal);
        Assert.IsFalse(trader.Position.IsOpen);
        trader.Run(1, false, false);
        Assert.AreEqual(None, trader.RawStrategySignal);
        trader.Run(2, false, true);
        Assert.AreEqual(Flat, trader.RawStrategySignal);
        trader.Terminate();
        trader.Init();
        Assert.AreEqual(None, trader.RawStrategySignal);
        trader.Run(0, true, false);
        trader.Reset();
        Assert.AreEqual(None, trader.RawStrategySignal);
    }

    [TestMethod]
    public void CustomTimeWindowPreservesDirectionBeforeForcedFlat()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "inputs/scripts/strategies/customStrategies/Strategy003_SaatReferansi.csx");
        var args = System.Text.Json.JsonSerializer.SerializeToElement(new { PencereBaslangic = "11:00:00" });
        var strategy = (StrategyBase)new StrategyManager().Load(path, args)();
        var trader = Create(new TradeParams { ExecutionMode = ExecutionMode.CurrentBarClose },
            strategy, Bar(100, 100), Bar(100, 105));
        using var indicators = new IndicatorManager(trader.Data.Bars.ToList());
        trader.SetIndicators(indicators);
        Run(trader);

        Assert.AreEqual(Buy, trader.RawStrategySignal);
        Assert.AreEqual(Flat, trader.StrategySignal);
        Assert.IsFalse(trader.Position.IsOpen);
    }

    [TestMethod]
    public void InvalidInitAfterCompletedRunCannotReusePreviousResults()
    {
        var settings = new TradeParams { ExecutionMode = ExecutionMode.CurrentBarClose, CommissionPerOrder = 1 };
        var strategy = new Orders(Buy, Sell);
        var trader = Create(settings, strategy, Bar(100, 100), Bar(100, 110));
        var data = trader.Data;
        long id = trader.Id;
        Run(trader);
        Assert.AreEqual(1, trader.TradeHistory.Count);
        Assert.AreEqual(PositionType.Short, trader.Position.Type);

        strategy.Valid = false;
        Assert.ThrowsExactly<ArgumentException>(() => trader.Init());
        Assert.IsFalse(trader.Lists.IsFinalized);
        Assert.AreEqual(0, trader.Lists.BarCount);
        Assert.AreEqual(0, trader.TradeHistory.Count);
        Assert.IsNull(trader.TradeHistory.OpenTrade);
        Assert.IsFalse(trader.Position.IsOpen);
        Assert.IsFalse(strategy.IsInitialized);
        Assert.AreEqual(0, trader.GetSignalCount(Buy));
        trader.Terminate();
        Assert.IsFalse(trader.AnalysisCompleted);

        strategy.Valid = true;
        Run(trader);
        Assert.AreEqual(id, trader.Id);
        Assert.AreSame(data, trader.Data);
        Assert.AreSame(settings, trader.TradeParams);
        Assert.AreSame(strategy, trader.Strategy);
        Assert.AreEqual(1, trader.TradeHistory[0].TradeId);
        Assert.AreEqual(8d, trader.TradeHistory.ClosedNetProfit);
        Assert.AreEqual(3d, trader.Lists.TotalCommissionAmountList[1]);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void RestartDropsPendingReversal(bool reset)
    {
        var settings = new TradeParams { ExecutionMode = ExecutionMode.NextBarOpen };
        var trader = Create(settings, new Orders(Buy, Sell), Bar(90, 95), Bar(100, 101), Bar(102, 104));
        trader.Init();
        trader.Run(0, true, false);
        trader.Run(1, false, false);
        Assert.AreEqual(PositionType.Long, trader.Position.Type);
        Assert.AreEqual(Sell, trader.LastSignal);
        if (reset)
        {
            trader.Reset();
            Assert.IsFalse(trader.Position.IsOpen);
            Assert.IsNull(trader.TradeHistory.OpenTrade);
            Assert.IsNull(trader.TakeProfitStopLoss.StopLossLevel);
            Assert.AreEqual(0, trader.Lists.BarCount);
        }

        Run(trader);
        Assert.AreEqual(1, trader.TradeHistory.Count);
        Assert.AreEqual(1, trader.TradeHistory[0].EntryBarIndex);
        Assert.AreEqual(100d, trader.TradeHistory[0].EntryPrice);
        Assert.AreEqual(102d, trader.TradeHistory[0].ExitPrice);
        Assert.AreEqual(PositionType.Short, trader.Position.Type);
        Assert.AreEqual(2, trader.TradeHistory.OpenTrade.TradeId);
    }

    [TestMethod]
    public void ReversalChargesBothLegsAndRepeatedBuyDoesNotAddSize()
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.CurrentBarClose, ContractCount = 2, ContractMultiplier = 10,
            CommissionMultiplier = 3, CommissionRate = 0.001
        };
        var trader = Create(settings, new Orders(Buy, Buy, Sell, Flat),
            Bar(99, 100), Bar(100, 105), Bar(105, 110), Bar(110, 105));
        Run(trader);

        Assert.AreEqual(2, trader.TradeHistory.Count);
        var first = trader.TradeHistory[0];
        var second = trader.TradeHistory[1];
        Assert.AreEqual(PositionType.Long, first.Direction);
        Assert.AreEqual(PositionType.Short, second.Direction);
        Assert.AreEqual(2, first.ExitBarIndex);
        Assert.AreEqual(first.ExitBarIndex, second.EntryBarIndex);
        Assert.AreEqual(20d, first.Quantity);
        Assert.AreEqual(200d, first.GrossProfit);
        Assert.AreEqual(100d, second.GrossProfit);
        Assert.AreEqual(0d, trader.Lists.CommissionAmountList[1]);
        Assert.AreEqual(16.4, trader.Lists.CommissionAmountList[2], 1e-9);
        Assert.AreEqual(32.5, trader.Lists.TotalCommissionAmountList[3], 1e-9);
        Assert.AreEqual(267.5, trader.TradeHistory.ClosedNetProfit, 1e-9);
        Assert.AreEqual(PositionType.Flat, trader.Position.Type);
    }

    [TestMethod]
    [DataRow(Buy, 101d, 109d)]
    [DataRow(Sell, 99d, 111d)]
    public void SlippageIsIncludedOnceAndLastBarHasNoNextOpen(TradeSignals entry, double fill, double exit)
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.NextBarOpen, SlippageEnabled = true,
            SlippageMode = SlippageMode.Fixed, Slippage = 1, CommissionPerOrder = 2
        };
        var trader = Create(settings, new Orders(entry, Flat, Buy),
            Bar(90, 95), Bar(100, 105), Bar(110, 115));
        Run(trader);

        Assert.AreEqual(1, trader.TradeHistory.Count);
        Assert.AreEqual(fill, trader.TradeHistory[0].EntryPrice);
        Assert.AreEqual(exit, trader.TradeHistory[0].ExitPrice);
        Assert.AreEqual(entry == Buy ? 4d : -16d, trader.TradeHistory.ClosedNetProfit);
        Assert.IsFalse(trader.Position.IsOpen);
        Assert.AreEqual(Buy, trader.LastSignal);
    }

    [TestMethod]
    [DataRow(Buy, 100d, 108d, 94d, StopLoss, 95d)]
    [DataRow(Sell, 100d, 106d, 92d, StopLoss, 105d)]
    [DataRow(Buy, 92d, 101d, 90d, StopLoss, 92d)]
    [DataRow(Sell, 109d, 111d, 99d, StopLoss, 109d)]
    [DataRow(Buy, 100d, 108d, 96d, TakeProfit, 107d)]
    [DataRow(Sell, 100d, 104d, 92d, TakeProfit, 93d)]
    public void CentralIntrabarExitRespectsGapAndStopPriority(TradeSignals entry, double open,
        double high, double low, TradeSignals reason, double price)
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.CurrentBarClose, ExitManagementMode = ManagementMode.Central,
            ExitTrigger = ExitTriggerMode.HighLow, StopLoss = new() { Enabled = true, Mode = ExitMode.Points, Value = 5 },
            TakeProfit = new() { Enabled = true, Mode = ExitMode.Points, Value = 7 }
        };
        var trader = Create(settings, new Orders(entry), Bar(100, 100, 120, 80), Bar(open, 100, high, low));
        Run(trader);

        Assert.AreEqual(1, trader.TradeHistory.Count);
        var trade = trader.TradeHistory[0];
        Assert.AreEqual(1, trade.ExitBarIndex);
        Assert.AreEqual(reason, trade.ExitSignal);
        Assert.AreEqual(price, trade.ExitPrice);
        Assert.IsFalse(trader.Position.IsOpen);
    }

    [TestMethod]
    public void NextOpenEntryAndIntrabarStopChargeTwoFeesOnSameBar()
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.NextBarOpen, ExitManagementMode = ManagementMode.Central,
            ExitTrigger = ExitTriggerMode.HighLow, CommissionPerOrder = 2,
            StopLoss = new() { Enabled = true, Mode = ExitMode.Points, Value = 5 }
        };
        var trader = Create(settings, new Orders(Buy), Bar(98, 99), Bar(100, 101, 102, 94));
        Run(trader);

        var trade = trader.TradeHistory[0];
        Assert.AreEqual(1, trade.EntryBarIndex);
        Assert.AreEqual(1, trade.ExitBarIndex);
        Assert.AreEqual(StopLoss, trade.ExitSignal);
        Assert.AreEqual(4d, trader.Lists.CommissionAmountList[1]);
        Assert.AreEqual(-9d, trade.NetProfit);
    }

    [TestMethod]
    public void MultipleTraderStopOverridesBuyAndDoesNotReopenOnExitBar()
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.NextBarOpen, ExitManagementMode = ManagementMode.Central,
            FilterManagementMode = ManagementMode.Central, ExitTrigger = ExitTriggerMode.Close,
            StopLoss = new() { Enabled = true, Mode = ExitMode.Points, Value = 5 }
        };
        var trader = Create(settings, new Orders(), Bar(100, 100), Bar(100, 94), Bar(93, 94), Bar(95, 95));
        trader.Init();
        trader.RunOneStep(0, true, false, Buy);
        trader.RunOneStep(1, false, false, Buy);
        Assert.AreEqual(StopLoss, trader.LastSignal);
        trader.RunOneStep(2, false, false, Buy);
        Assert.AreEqual(StopLoss, trader.AppliedCommand);
        Assert.AreEqual(None, trader.LastSignal);
        trader.RunOneStep(3, false, true, None);
        trader.Terminate();
        Assert.IsFalse(trader.Position.IsOpen);
        Assert.AreEqual(1, trader.TradeHistory.Count);
        Assert.AreEqual(93d, trader.TradeHistory[0].ExitPrice);
        Assert.IsTrue(TraderValidator.Validate(trader));
    }

    [TestMethod]
    public void DisabledShortClosesLongWithoutReopening()
    {
        var settings = new TradeParams { ExecutionMode = ExecutionMode.CurrentBarClose, EnableShort = false };
        var trader = Create(settings, new Orders(Buy, Sell), Bar(100, 100), Bar(100, 110));
        Run(trader);

        Assert.AreEqual(Sell, trader.StrategySignal);
        Assert.AreEqual(Flat, trader.AppliedCommand);
        Assert.AreEqual(EntryBlockReason.ShortDisabled, trader.EntryBlock);
        Assert.AreEqual(1, trader.TradeHistory.Count);
        Assert.AreEqual(PositionType.Flat, trader.Position.Type);
    }

    [TestMethod]
    [DataRow(Buy, 110d, 107d)]
    [DataRow(Sell, 90d, 93d)]
    public void TrailingStopUsesPreviousBarExtreme(TradeSignals entry, double best, double stop)
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.CurrentBarClose, ExitManagementMode = ManagementMode.Central,
            ExitTrigger = ExitTriggerMode.HighLow, StopLoss = new(), TakeProfit = new(),
            TrailingStop = new() { Enabled = true, Mode = ExitMode.Points, Activation = 5, Distance = 3 }
        };
        var trader = Create(settings, new Orders(entry), Bar(100, 100), Bar(100, best), Bar(best, 100));
        Run(trader);

        var trade = trader.TradeHistory[0];
        Assert.AreEqual(2, trade.ExitBarIndex);
        Assert.AreEqual(ExitKind.TrailingStop, trade.AutomaticExit.GetValueOrDefault().Kind);
        Assert.AreEqual(stop, trade.ExitPrice);
        Assert.AreEqual(7d, trade.GrossProfit);
    }

    [TestMethod]
    public void UnaffordableEntryDoesNotChargeCommission()
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.CurrentBarClose, InitialCapital = 100, CommissionPerOrder = 1,
            PositionSizing = new() { Mode = SizingMode.InitialCapitalPercent, Percent = 100 }
        };
        var trader = Create(settings, new Orders(None, Buy), Bar(90, 95), Bar(95, 100));
        Run(trader);

        Assert.AreEqual(EntryBlockReason.InsufficientBudget, trader.EntryBlock);
        Assert.AreEqual(Skip, trader.AppliedCommand);
        Assert.AreEqual(0d, trader.Lists.TotalCommissionAmountList[1]);
        Assert.IsFalse(trader.Position.IsOpen);
        Assert.AreEqual(0, trader.TradeHistory.Count);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void RestartDropsPendingCloseStop(bool reset)
    {
        var settings = new TradeParams
        {
            ExecutionMode = ExecutionMode.NextBarOpen, ExitManagementMode = ManagementMode.Central,
            ExitTrigger = ExitTriggerMode.Close, StopLoss = new() { Enabled = true, Mode = ExitMode.Points, Value = 5 }
        };
        var trader = Create(settings, new Orders(Buy), Bar(100, 100), Bar(100, 94), Bar(92, 91));
        trader.Init();
        trader.Run(0, true, false);
        trader.Run(1, false, false);
        Assert.AreEqual(StopLoss, trader.LastSignal);
        Assert.IsTrue(trader.Position.IsOpen);

        if (reset)
            trader.Reset();
        trader.Init();
        trader.Run(0, true, false);
        Assert.AreEqual(None, trader.AppliedCommand);
        Assert.AreEqual(0, trader.GetSignalCount(StopLoss));
        trader.Run(1, false, false);
        trader.Run(2, false, true);
        trader.Terminate();

        Assert.IsTrue(TraderValidator.Validate(trader));
        var trade = trader.TradeHistory[0];
        Assert.AreEqual(StopLoss, trade.ExitSignal);
        Assert.AreEqual(1, trade.AutomaticExit.GetValueOrDefault().SignalBar);
        Assert.AreEqual(2, trade.ExitBarIndex);
        Assert.AreEqual(92d, trade.ExitPrice);
    }
}
