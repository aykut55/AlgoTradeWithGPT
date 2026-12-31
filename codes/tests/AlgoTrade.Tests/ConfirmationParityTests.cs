using AlgoTrade.Core;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgoTrade.Tests;

public sealed partial class WorkflowTests
{
    [TestMethod, TestCategory("RealDataRegression")]
    [DataRow("ProfitOnly", "Percent")]
    [DataRow("LossOnly", "Percent")]
    [DataRow("Both", "Percent")]
    [DataRow("ProfitOnly", "Amount")]
    [DataRow("LossOnly", "Amount")]
    [DataRow("Both", "Amount")]
    public void ConfirmationMatchesReferenceThresholds(string trigger, string unit)
    {
        // refProje SingleTrader.ApplyEquityCurveFilter eşik denklemleri.
        // Aynı pozisyonun ilk teyit kararını karşılaştır, sonraki emirleri değil.
        bool percent = unit == "Percent";
        double profit = percent ? 0.75 : 3;
        double loss = percent ? 0.5 : 2;
        MovementThreshold Rule(double value) => new("Any", [new(unit, value)]);
        foreach (int direction in new[] { 1, -1 })
        foreach (double close in new[] { 198, 198.5, 199, 199.5, 200, 200.5, 201, 201.5, 202 })
        {
            const double entry = 200, quantity = 2;
            double points = direction == 1 ? close - entry : entry - close;
            double value = percent ? 100 * points / entry : points * quantity;
            string expected = "";
            if (trigger != "LossOnly" && value >= profit) expected = "ProfitConfirmationThreshold";
            if (trigger != "ProfitOnly" && value <= -loss) expected = "LossConfirmationThreshold";
            Assert.AreEqual(expected, AnalysisSettings.EvaluateMovement(trigger, Rule(loss), Rule(profit),
                points, entry, quantity), $"{direction} / {close}");
        }
    }

    [TestMethod, TestCategory("RealDataRegression")]
    [DataRow(true, false)]
    [DataRow(false, false)]
    [DataRow(true, true)]
    [DataRow(false, true)]
    public void ConfirmationUsesVirtualPositionAndSeparateExecution(bool buy, bool next)
    {
        var direction = buy ? PositionType.Long : PositionType.Short;
        var expected = buy ? TradeSignals.Buy : TradeSignals.Sell;
        var bars = Enumerable.Range(0, 6).Select(i =>
        {
            double price = i < 1 ? 100 : buy ? 99.25 : 100.75;
            return new StockData { DateTime = new DateTime(2026, 1, 5, 10, i, 0),
                Open = price, High = price, Low = price, Close = price };
        }).ToList();
        var account = new SingleTrader(new ReportSettings(new()));
        account.SetData(new LoadedStockData(bars, new Dictionary<string, string>
            { ["GrafikSembol"] = "IMKBH'TEST", ["GrafikPeriyot"] = "1" }));
        var trade = new TradeParams { ExecutionMode = next ? ExecutionMode.NextBarOpen : ExecutionMode.CurrentBarClose };
        trade.TakeProfit.Enabled = trade.StopLoss.Enabled = false;
        account.SetTradeParams(trade);
        var threshold = new MovementThreshold("Any", [new MovementRule("Percent", 0.75)]);
        var active = new EntryRules("LossOnly", threshold, threshold, 0);
        var other = active with { Trigger = "ProfitOnly" };
        var rules = new ConfirmedSettings(0, buy ? active : other, buy ? other : active);
        var strategy = new ConfirmationStrategy(account.Data.Bars, rules, i => i == 0 || i >= 4
            ? new(PositionType.Flat, -1, 0, 0, false) : new(direction, 1, 100, 1, false));
        account.SetStrategy(strategy);
        account.Init();
        var targets = new List<TradeSignals>();
        try
        {
            for (int i = 0; i < bars.Count; i++)
            {
                account.RunOneStep(i);
                targets.Add(strategy.Target);
            }
        }
        finally { account.Terminate(); }
        Assert.AreEqual(expected, targets[next ? 1 : 2]);
        Assert.AreEqual(1, targets.Count(signal => signal == expected));
        Assert.AreEqual(expected, account.Lists.AppliedCommandList[2]);
        Assert.AreEqual(1, account.TradeHistory.Count);
        Assert.AreEqual(2, account.TradeHistory[0].EntryBarIndex);
        Assert.AreEqual(next ? 5 : 4, account.TradeHistory[0].ExitBarIndex);
    }
}
