using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    internal MultipleTrader ConfigureScannerGroup(MultipleTraderProfile profile, Func<IConsensusStrategy> consensus)
    {
        var group = new MultipleTrader();
        ConfigureRun(_ => TraderManager.ConfigureGroup(group, () => group.Configure(this, profile, consensus)));
        return group;
    }
}
