using System.Text.Json;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

// Raporlar tamamlanmış veriyi okur. Arşiv yüklenirken strateji nesnesi oluşturulmaz.
internal sealed record ReportRun(long Id, DateTime RunStart, DateTime RunEnd, DateTime ResetTime,
    LoadedStockData Data, TraderLists Lists, ReportSettings Reports, TradeParams TradeParams,
    TradeSignals LastSignal, IReadOnlyDictionary<TradeSignals, int> SignalCounts,
    IReadOnlyList<PerformanceRow> Rows, Statistics Statistics, Metrics Metrics,
    IReadOnlyDictionary<string, IReadOnlyList<double>> ReportIndicators)
{
    internal IReadOnlyList<TradeRecord> TradeHistory { get; } =
        Rows.Where(r => !r.IsOpen).Select(r => r.Trade).ToArray();
    internal bool IsOpen => Rows.Count > 0 && Rows[^1].IsOpen;
    internal int GetSignalCount(TradeSignals signal) => SignalCounts[signal];
    internal string MarketGroup => TradeParams.MarketGroup;
    internal string MarketType => TradeParams.MarketType;
    internal TradeUnit Unit => TradeParams.Unit;
    private double UnitCount => IsOpen ? Rows[^1].Trade.UnitCount : TradeParams.UnitCount;
    internal double ShareCount => Unit == TradeUnit.Share ? UnitCount : 0;
    internal double ContractCount => Unit == TradeUnit.Contract ? UnitCount : 0;
    internal double ContractMultiplier => TradeParams.ContractMultiplier;

    internal static ReportRun FromTrader(SingleTrader trader, LoadedStockData data, ReportSettings reports) =>
        new(trader.Id, trader.RunStart, trader.RunEnd, trader.ResetTime, data, trader.Lists, reports,
            trader.TradeParams, trader.LastSignal, Enum.GetValues<TradeSignals>().ToDictionary(x => x, trader.GetSignalCount),
            trader.Performances.Rows, trader.Statistics, trader.Metrics, trader.ReportIndicators);

    internal static ReportRun FromArchive(SavedRun run, ReportSettings reports, JsonSerializerOptions json)
    {
        var result = run.Results;
        if (!result.TryGetProperty("ResetTime", out var reset))
            throw new InvalidDataException("Bu eski STB yalnızca grafik için açılabilir.");
        var rows = result.GetProperty("Performances").GetProperty("Rows").Deserialize<PerformanceRow[]>(json)!;
        // Geçmişin ikinci bir kopyası tutulmaz. Özetler kapalı işlemlerden oluşturulur.
        var statistics = new Statistics(rows.Where(r => !r.IsOpen).Select(r => r.Trade));
        var metrics = result.GetProperty("Metrics").Deserialize<Metrics>(json)!;
        metrics.Trades = statistics.All;
        return new ReportRun(result.GetProperty("Id").GetInt64(), result.GetProperty("RunStart").GetDateTime(),
            result.GetProperty("RunEnd").GetDateTime(), reset.GetDateTime(), run.Data, run.Lists, reports,
            result.GetProperty("TradeParams").Deserialize<TradeParams>(json)!,
            result.GetProperty("LastSignal").Deserialize<TradeSignals>(json),
            result.GetProperty("SignalCounts").Deserialize<Dictionary<TradeSignals, int>>(json)!,
            rows, statistics, metrics, run.ReportIndicators);
    }
}
