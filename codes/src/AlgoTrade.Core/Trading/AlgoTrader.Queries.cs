using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Queries;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    public MultipleTrader ConfigureMultipleQueries() => ConfigureMultipleQueries(AppConfigLoader.LoadQueryGroup(Settings));

    public MultipleTrader ConfigureMultipleTraderWithQueries(System.Text.Json.JsonElement accounts = default)
    {
        var queries = AppConfigLoader.LoadQueryGroup(Settings);
        var trader = ConfigureMultipleTrader();
        trader.ObserveQueries(this, queries, accounts);
        return trader;
    }

    internal MultipleTrader ConfigureMultipleQueries(QueryGroup queries)
    {
        var group = new MultipleTrader();
        ConfigureRun(_ => TraderManager.ConfigureGroup(group, () => group.ConfigureQueries(this, queries)));
        return group;
    }

    public SingleTrader ConfigureQuery(TraderRunMode mode = TraderRunMode.QueryOnly)
    {
        if (TraderManager.Count > 1 || TraderManager.GetTraders().Any(t => t is not SingleTrader))
            throw new InvalidOperationException("Tek sorgu koşumu için tek hesap gerekli.");
        var query = AppConfigLoader.LoadQuery(Settings);
        if (mode is not (TraderRunMode.QueryOnly or TraderRunMode.StrategyAndQuery))
            throw new ArgumentException("QueryOnly veya StrategyAndQuery seçilmeli.");
        if (mode == TraderRunMode.StrategyAndQuery)
        {
            ConfigureSingleTraders(1);
            TraderManager.GetSingleTrader(0).SetQuery(query, mode);
        }
        else
        {
            ConfigureRun(data =>
            {
                if (TraderManager.Count == 0) TraderManager.CreateSingleTrader();
                var trader = TraderManager.GetSingleTrader(0);
                trader.SetQuery(query);
                trader.SetData(data);
                trader.SetIndicators(IndicatorsFor(data), GetIndicators);
                TraderManager.Configure(this, true, data, new TradeParams(), () => EmptyStrategy.Instance,
                    (_, _) => { }, IndicatorsFor, GetIndicators, ReportSettings.Default, false);
            });
        }
        return TraderManager.GetSingleTrader(0);
    }
}
