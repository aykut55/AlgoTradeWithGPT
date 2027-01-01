using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

void CheckExampleStop()
{
    Token.ThrowIfCancellationRequested();
    if (RunStop.Check()) throw new OperationCanceledException();
}

// Yalnızca örneğin kendi motoru kullanılır. Menüdeki hesaplar ve son arşiv değişmez.
SingleTrader CalculateExample(AlgoTrader engine, IStrategy strategy)
{
    var data = engine.GetData();
    var profile = engine.Settings.ForSymbol(engine.SymbolName);
    var trader = new SingleTrader(profile.Reports) { ValidateTrader = profile.ValidateTrader };
    trader.SetData(data);
    trader.SetTradeParams(profile.TradeParams.Copy());
    trader.SetIndicators(engine.Indicators, engine.GetIndicators);
    trader.SetStrategy(strategy);
    engine.TraderManager.Add(trader);
    trader.Reset();
    try
    {
        trader.Init();
        var progress = new BarProgress(10, Log);
        for (int i = 0; i < data.Bars.Count; i++)
        {
            if ((i & 4095) == 0) CheckExampleStop();
            trader.Run(i, i == 0, i == data.Bars.Count - 1);
            progress.Report(i + 1, data.Bars.Count);
        }
    }
    finally { trader.Terminate(); }
    CheckExampleStop();
    return trader;
}
