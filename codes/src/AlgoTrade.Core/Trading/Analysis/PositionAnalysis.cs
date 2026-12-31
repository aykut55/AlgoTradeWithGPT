using System.Text;
using System.Text.Json;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Analysis;

public static class PositionAnalysis
{
    private sealed class Totals
    {
        public int Closed { get; private set; }
        public int Open { get; private set; }
        public int FirstLoss { get; private set; }
        public int EverLoss { get; private set; }
        public int NetFirstLoss { get; private set; }
        public int NetEverLoss { get; private set; }
        public int Filled { get; private set; }
        public int AdverseFills { get; private set; }
        public int FavorableFills { get; private set; }
        public int OriginalLossBarsOnFills { get; private set; }
        public int ScenarioLossBars { get; private set; }
        public double OriginalNetOnFills { get; private set; }
        public int SkippedWinners { get; private set; }
        public int SkippedLosers { get; private set; }
        public double OriginalNet { get; private set; }
        public double ScenarioNet { get; private set; }
        public double Difference => ScenarioNet - OriginalNet;

        public void Add(TradeRecord trade, int first, LossTracker gross, LossTracker net, double? alternative,
            string trigger, int delayedLosses)
        {
            if (trade.IsOpen)
                Open++;
            else
            {
                Closed++;
                if (gross.FirstLoss == first) FirstLoss++;
                if (gross.Count > 0) EverLoss++;
                if (net.FirstLoss == first) NetFirstLoss++;
                if (net.Count > 0) NetEverLoss++;
                OriginalNet += trade.NetProfit;
                ScenarioNet += alternative ?? 0;
                if (alternative.HasValue)
                {
                    Filled++;
                    if (trigger == nameof(AnalysisSettings.LossConfirmationThreshold)) AdverseFills++;
                    if (trigger == nameof(AnalysisSettings.ProfitConfirmationThreshold)) FavorableFills++;
                    OriginalLossBarsOnFills += gross.Count;
                    ScenarioLossBars += delayedLosses;
                    OriginalNetOnFills += trade.NetProfit;
                }
                else if (trade.NetProfit > 0) SkippedWinners++;
                else if (trade.NetProfit < 0) SkippedLosers++;
            }
        }
    }

    public static string Run(string archive, string root, AnalysisSettings settings, bool confirmation,
        CancellationToken token = default)
    {
        settings.Validate(confirmation);
        var source = SingleTraderBinary.LoadBinary(archive);
        var parameters = source.Results.GetProperty("TradeParams").Deserialize<TradeParams>(SingleTraderBinary.Json)!;
        var rows = source.Results.GetProperty("Performances").GetProperty("Rows");
        var bars = source.Data.Bars;
        int.TryParse(source.Data.Metadata.GetValueOrDefault("GrafikPeriyot"), out int minutes);
        if (minutes is < 1 or >= 1440) minutes = 0;
        int? Duration(int count) => minutes > 0 ? count * minutes : null;
        bool atOpen = parameters.ExecutionMode == ExecutionMode.NextBarOpen;
        using var output = new RunOutput(root, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}");
        Directory.CreateDirectory(output.Pending);
        string FileName(string name) => Path.Combine(output.Pending, name);
        var totals = new Dictionary<string, Totals> { ["All"] = new(), ["Long"] = new(), ["Short"] = new() };
        using var template = new StreamReader(typeof(PositionAnalysis).Assembly.GetManifestResourceStream("PositionChart.html")!);
        string[] html = template.ReadToEnd().Split("__DATA__");
        using (var chart = new StreamWriter(FileName("Chart.html"), false, new UTF8Encoding(false), 65536))
        using (var trades = new AnalysisLog(output.Pending, settings, "Trades",
            "TradeId Side EntryBar EntryTime EntryPrice Quantity ExitBar ExitTime ExitPrice Reason Bars Gross Net MAE MAEPercent MFE MFEPercent" +
            " GrossLossBars GrossMinutes GrossLongest GrossEpisodes GrossFirstLoss GrossRecovery GrossWorst GrossWorstPercent GrossWorstBar" +
            " NetLossBars NetMinutes NetLongest NetEpisodes NetFirstLoss NetRecovery NetWorst NetWorstPercent NetWorstBar"))
        using (var episodes = new AnalysisLog(output.Pending, settings, "LossEpisodes",
            "TradeId Side Basis StartBar StartTime LastLossBar LastLossTime Bars Minutes RecoveryBar RecoveryTime Worst WorstPercent WorstBar"))
        using (var detail = new AnalysisLog(output.Pending, settings, confirmation ? "Decisions" : "Bars",
            "TradeId Side Bar Time Open High Low Close Age Points Gross Net GrossPercent NetPercent GrossStreak NetStreak" +
            (confirmation ? " State Trigger FillPrice ScenarioGross ScenarioNet" : "")))
        using (var comparison = new AnalysisLog(output.Pending, settings, "Comparison",
            "TradeId Side EntryBar EntryTime EntryPrice WaitBars Trigger HitBar HitTime State FillBar FillTime FillPrice ExitBar ExitPrice OriginalNet ScenarioNet Difference ScenarioWorst ScenarioLossBars"))
        {
            chart.Write(html[0]);
            chart.Write('[');
            bool comma = false;
            foreach (var row in rows.EnumerateArray())
            {
                token.ThrowIfCancellationRequested();
                var tr = row.GetProperty("Trade").Deserialize<TradeRecord>(SingleTraderBinary.Json)!;
                int first = tr.EntryBarIndex + (atOpen ? 0 : 1);
                bool excludeExit = tr.AutomaticExit is { Trigger: ExitTriggerMode.HighLow } || (atOpen && !tr.AtSessionClose);
                int last = tr.IsOpen ? source.Lists.LastBarIndex : tr.ExitBarIndex - (excludeExit ? 1 : 0);
                double value = tr.Quantity * tr.EntryPrice;
                if (value <= 0 || first < 0 || last >= bars.Count)
                    throw new InvalidDataException($"Geçersiz işlem #{tr.TradeId}");
                double Percent(double amount) => amount * 100 / value;
                int sign = (int)tr.Direction;
                string side = tr.Direction.ToString();
                var gross = new LossTracker();
                var net = new LossTracker();
                var entry = new VirtualEntry(settings, parameters, minutes);
                double delayedWorst = 0;
                int delayedLosses = 0;
                var candles = new List<object[]>(Math.Max(0, last - first + 1));
                Action<int, int, int?, double, int> Episode(string basis) =>
                    (start, length, recovery, worst, low) => episodes.Write(tr.TradeId, side, basis, start,
                        bars[start].DateTime, start + length - 1, bars[start + length - 1].DateTime, length,
                        Duration(length), recovery, recovery.HasValue ? bars[recovery.Value].DateTime : null, worst, Percent(worst), low);
                var grossEpisode = Episode("Gross");
                var netEpisode = Episode("Net");
                for (int i = first; i <= last; i++)
                {
                    if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
                    if (i % 256 == 0) token.ThrowIfCancellationRequested();
                    var b = bars[i];
                    double points = sign * (b.Close - tr.EntryPrice);
                    double g = points * tr.Quantity, n = g - tr.EntryCommission;
                    gross.Observe(i, g, grossEpisode);
                    net.Observe(i, n, netEpisode);
                    object[] fields = [tr.TradeId, side, i, b.DateTime, b.Open, b.High, b.Low, b.Close, i - first + 1,
                        points, g, n, Percent(g), Percent(n), gross.Streak, net.Streak];
                    if (confirmation)
                    {
                        if (entry.State is "Waiting" or "Pending") entry.Observe(i, bars, tr, points);
                        double? delayed = sign * (b.Close - entry.Price) * tr.Quantity;
                        if (delayed < 0)
                        {
                            delayedLosses++;
                            delayedWorst = Math.Min(delayedWorst, delayed.Value);
                        }
                        detail.Write([.. fields, entry.State, entry.Trigger, entry.Price, delayed, delayed - entry.Fee]);
                    }
                    else
                        detail.Write(fields);
                    candles.Add(new object[] { b.DateTime, b.Open, b.High, b.Low, b.Close });
                }
                gross.Finish(null, grossEpisode);
                net.Finish(null, netEpisode);
                // Bar içi çıkışta kapanış ölçülmez. Önceki teyit açılışta yine de uygulanır.
                if (confirmation && entry.State == "Pending" && tr.AutomaticExit is { Trigger: ExitTriggerMode.HighLow })
                    entry.Observe(tr.ExitBarIndex, bars, tr, 0);
                entry.End(tr.IsOpen);
                double? realized = tr.IsOpen ? null : tr.NetProfit;
                double? scenario = realized;
                int? exit = tr.IsOpen ? null : tr.ExitBarIndex;
                double? xp = tr.IsOpen ? null : tr.ExitPrice;
                if (confirmation)
                {
                    scenario = tr.IsOpen ? null : entry.Price.HasValue
                        ? sign * (tr.ExitPrice - entry.Price) * tr.Quantity - entry.Fee - tr.ExitCommission : null;
                    double? booked = tr.IsOpen ? null : scenario ?? 0;
                    comparison.Write(tr.TradeId, side, tr.EntryBarIndex, tr.EntryTime, tr.EntryPrice, entry.WaitBars,
                        entry.Trigger, entry.Hit, entry.Hit.HasValue ? bars[entry.Hit.Value].DateTime : null,
                        entry.State, entry.Fill, entry.Fill.HasValue ? bars[entry.Fill.Value].DateTime : null,
                        entry.Price, exit, xp, realized, booked, booked - realized, entry.Fill.HasValue ? delayedWorst : null,
                        entry.Fill.HasValue ? delayedLosses : null);
                }
                else
                {
                    double mae = Math.Min(0, tr.MaePercent), mfe = Math.Max(0, tr.MfePercent);
                    trades.Write(tr.TradeId, side, tr.EntryBarIndex, tr.EntryTime, tr.EntryPrice, tr.Quantity,
                        exit, tr.IsOpen ? null : tr.ExitTime, xp, tr.IsOpen ? "Open" : tr.ExitReason, candles.Count,
                        tr.IsOpen ? null : tr.GrossProfit, realized, mae * value / 100, mae, mfe * value / 100, mfe,
                        gross.Count, Duration(gross.Count), gross.Longest, gross.Episodes, gross.FirstLoss,
                        gross.FirstRecovery, gross.Worst, Percent(gross.Worst), gross.WorstBar,
                        net.Count, Duration(net.Count), net.Longest, net.Episodes, net.FirstLoss,
                        net.FirstRecovery, net.Worst, Percent(net.Worst), net.WorstBar);
                }
                totals[side].Add(tr, first, gross, net, scenario, entry.Trigger, delayedLosses);
                totals["All"].Add(tr, first, gross, net, scenario, entry.Trigger, delayedLosses);
                if (comma) chart.Write(',');
                comma = true;
                chart.Write(JsonSerializer.Serialize(new
                {
                    id = tr.TradeId, side, a = first, ep = tr.EntryPrice, xp, start = tr.EntryTime,
                    qty = tr.Quantity, fee = tr.EntryCommission, net = realized, scenario = tr.IsOpen ? (double?)null : scenario ?? 0, bars = candles,
                    hit = entry.Hit, fill = entry.Fill, price = entry.Price, cost = entry.Fee,
                    state = entry.State, trigger = entry.Trigger, mae = tr.MaePercent, mfe = tr.MfePercent,
                    delayedWorst, delayedLosses
                }));
            }
            chart.Write("], meta=");
            var summary = new
            {
                output.RunId, Archive = Path.GetFileName(archive), Strategy = source.Results.GetProperty("StrategyId"),
                parameters.Currency, settings.Trigger, settings.MaxWaitBars, settings.MaxWaitMinutes,
                settings.LossConfirmationThreshold, settings.ProfitConfirmationThreshold, settings.CancelOnSessionEnd, Minutes = minutes, Confirmation = confirmation, settings.DefaultBasis, Totals = totals
            };
            string json = JsonSerializer.Serialize(summary);
            chart.Write(json);
            chart.Write(html[1]);
            File.WriteAllText(FileName("Summary.json"), json + "\r\n");
            File.WriteAllText(FileName("Config.json"), JsonSerializer.Serialize(settings) + "\r\n");
        }
        token.ThrowIfCancellationRequested();
        output.Publish();
        return output.Current;
    }
}
