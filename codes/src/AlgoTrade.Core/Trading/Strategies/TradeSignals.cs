namespace AlgoTrade.Core.Trading.Strategies;

public enum TradeSignals
{
    None        = 0,
    Buy         = 1,
    Sell        = 2,
    Flat        = 3,    // Close all positions
    TakeProfit  = 4,    // Take Profit
    StopLoss    = 5,    // Stop Loss
    Skip        = 6,    // Skip
}
