using AlgoTrade.Core.Trading.Reports;
using AlgoTrade.Core.Trading.Traders;
using static AlgoTrade.Core.Trading.Optimization.OptimizationStatisticsColumns;

namespace AlgoTrade.Core.Trading.Optimization;

// Profil bir kez çözülür. Aynı hesaplama grubunu kullanan alanlar birlikte hazırlanır.
internal sealed class OptimizationStatistics
{
    internal string[] Fields { get; }
    internal bool Full { get; }
    internal bool Extended { get; }
    internal bool Executions { get; }
    internal bool TradingDays { get; }
    internal bool TradeLoss { get; }
    internal bool Daily { get; }
    internal bool Drawdown { get; }
    internal bool Extremes { get; }
    internal bool ProfitFactors { get; }
    private readonly HashSet<string> _keys;
    private readonly Dictionary<string, Func<SingleTrader, string>> _direct = new();

    internal OptimizationStatistics(string[] fields)
    {
        Full = fields is ["*"] || fields.SequenceEqual(Primary.Concat(Additional));
        Fields = Full ? Primary : fields;
        _keys = new();
        foreach (string name in Fields)
        {
            if (name == "Milliseconds")
                throw new InvalidDataException("ExecTime(ms) is already included in optimization logs.");
            if (Primary.Contains(name) || (Additional.Contains(name) && name is not ("ClosedTrades" or "GrossMaxDrawdownPercent")))
                _keys.Add(Key(name));
            else
                _direct.Add(name, OptimizationConsole.StatisticsReader(name));
        }

        Extended = Full || _keys.Any(Additional.Contains);
        bool Needs(params string[] prefixes) => Extended ||
            _keys.Any(key => prefixes.Any(prefix => key.StartsWith(prefix, StringComparison.Ordinal)));
        Executions = Needs("SonYon", "PrevYon");
        TradingDays = Needs("ToplamIslemGunu", "IslemYapilanGun", "IslemsizGun", "EnUzunIslemsiz",
            "GirisSayisi", "OrtIslemGunu");
        TradeLoss = Needs("IslemIci");
        Daily = Needs("EnKotuGun", "IslemGunuBasina", "KarliGunOrani", "EnUzunDD");
        Drawdown = Needs("GetiriMax", "Score");
        Extremes = Needs("MinBakiye", "MaxBakiye", "MaxKar", "MaxZarar");
        ProfitFactors = Needs("ProfitFactor");
    }

    internal bool Includes(string key) => Full || _keys.Contains(key);

    internal IReadOnlyDictionary<string, string> Calculate(SingleTrader trader)
    {
        if (!trader.OptEnabled || !trader.AnalysisCompleted)
            throw new InvalidOperationException("Optimization requires a completed trader analysis.");
        Dictionary<string, string> values;
        if (_keys.Count > 0)
        {
            var run = ReportRun.FromTrader(trader, trader.Data, trader.Reports);
            values = new SingleTraderReport(run, "").CalculateSelected(this);
        }
        else
            values = new(_direct.Count);

        foreach (var (name, read) in _direct)
            values[name] = read(trader);
        return values;
    }
}
