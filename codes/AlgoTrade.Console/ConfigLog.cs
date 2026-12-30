using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Traders;
using System.Text.Json;
using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

internal static class ConfigLog
{
    internal static void Write(AppSettings app)
    {
        var logger = LogManager.GetInstance();
        foreach (string line in Lines(app))
            logger.WriteLine(line);
    }

    internal static IEnumerable<string> Lines(AppSettings app)
    {
        var read = app.ReadData;
        var single = read.ReadSingleData;
        var multiple = read.ReadMultipleData;
        var filter = read.ReadMode switch
        {
            ReadMode.SingleData => single.SingleData,
            ReadMode.SingleSymbolSinglePeriod => single.SingleSymbolSinglePeriod.ForFile(""),
            _ => multiple.ForFile("")
        };

        yield return "";
        yield return Row("Run Mode", app.RunMode, 0);
        yield return Row("Single Traders", app.SingleTraderCount);
        yield return Row("Read Mode", read.ReadMode);
        IReadOnlyList<string> symbols;
        if (read.ReadMode == ReadMode.SingleData)
        {
            symbols = [Path.GetFileNameWithoutExtension(filter.StockDataFile)];
            yield return Row("Stock Data File", filter.StockDataFile);
        }
        else if (read.ReadMode == ReadMode.SingleSymbolSinglePeriod)
        {
            symbols = [single.SingleSymbolSinglePeriod.Symbol];
            yield return Row("Symbol", symbols[0]);
            yield return Row("Period", single.SingleSymbolSinglePeriod.Period);
        }
        else
        {
            symbols = multiple.Symbols;
            yield return Row("Symbols", string.Join(", ", symbols));
            yield return Row(multiple.Periods.Count == 1 ? "Period" : "Periods", string.Join(", ", multiple.Periods));
            if (symbols.Count > 1)
                yield return Row("Default Symbol", multiple.DefaultSymbol);
            if (multiple.Periods.Count > 1 && multiple.DefaultPeriod.Length > 0)
                yield return Row("Default Period", multiple.DefaultPeriod);
            if (read.ReadMode is ReadMode.SingleSymbolMultiPeriod or ReadMode.MultiSymbolMultiPeriod)
                yield return Row("Run Periods", multiple.UseDefaultPeriod ? multiple.DefaultPeriod : "All");
        }
        yield return Row("Filter Mode", filter.Mode);
        if (filter.Mode is FilterMode.FirstN or FilterMode.LastN or FilterMode.IndexRange)
            yield return Row("N1", filter.N1);
        if (filter.Mode == FilterMode.IndexRange)
            yield return Row("N2", filter.N2);
        if (filter.Mode is FilterMode.FirstPercent or FilterMode.LastPercent or FilterMode.PercentRange)
            yield return Row("P1", $"{filter.P1}%");
        if (filter.Mode == FilterMode.PercentRange)
            yield return Row("P2", $"{filter.P2}%");
        if (filter.Dt1 is DateTime start)
            yield return Row("Dt1", $"{start:yyyy.MM.dd HH:mm:ss}");
        if (filter.Dt2 is DateTime end)
            yield return Row("Dt2", $"{end:yyyy.MM.dd HH:mm:ss}");

        foreach (var (name, link) in app.ConfigLinks)
        {
            yield return "";
            yield return Row(name, link.GetProperty("File"), 0);
            if (link.TryGetProperty("Id", out var id))
                yield return Row("Id", id);
            if (name == "ReportConfig")
            {
                yield return Row("Active Files", app.Reports.EnabledCount);
                yield return Row("Save Binary", app.Reports.SaveBinary);
                yield return Row("Load Binary", app.Reports.LoadBinary);
            }
            if (link.TryGetProperty("Args", out var args))
                foreach (var line in Arguments(args))
                    yield return line;
        }

        foreach (string symbol in symbols.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var profile = app.ForSymbol(symbol);
            var p = profile.CreateTradeParams(symbol);
            var f = p.TradeFilter;
            var chart = profile.ChartSettings;
            var options = chart.Charts.LightweightCharts;

            yield return "";
            yield return Row("Resolved Symbol", symbol, 0);
            yield return Row("Market Id", profile.MarketId);
            yield return Row("Market Group", p.MarketGroup);
            yield return Row("Market Type", p.MarketType);
            if (profile.OverrideGroup.Length > 0)
                yield return Row("Settings", profile.OverrideGroup);
            yield return Row("Currency", p.Currency);
            yield return Row("Unit", p.Unit);
            if (p.PositionSizing.Mode == SizingMode.Fixed)
            {
                yield return Row($"{p.Unit} Count", p.UnitCount);
                yield return Row("Quantity", p.Quantity);
            }
            yield return Row("Multiplier", p.ContractMultiplier);
            yield return Row($"Fee/{p.Unit}", p.CommissionMultiplier);
            if (p.Unit == TradeUnit.Lot)
            {
                yield return Row("Lot Step", p.LotStep);
                yield return Row("Fee Rate", p.CommissionRate);
            }
            yield return Row("Sizing", p.PositionSizing.Mode);
            if (p.PositionSizing.Mode != SizingMode.Fixed)
                yield return Row("Capital %", p.PositionSizing.Percent);

            yield return "";
            yield return Row("Execution Mode", p.ExecutionMode, 0);
            yield return Row("Initial Capital", p.InitialCapital);
            yield return Row("Long", p.EnableLong);
            yield return Row("Short", p.EnableShort);
            var disabled = JsonSerializer.SerializeToElement(p.Signals).EnumerateObject()
                .Where(item => item.Value.ValueKind == JsonValueKind.False)
                .Select(item => item.Name).ToArray();
            yield return Row("Disabled flags", disabled.Length == 0 ? "None" : string.Join(", ", disabled));
            yield return Row("Pyramiding", p.PyramidingEnabled);
            yield return Row("Slippage Enabled", p.SlippageEnabled);
            yield return Row("Slippage Mode", p.SlippageMode);
            yield return Row("Slippage", p.Slippage);

            yield return "";
            yield return Row("Exit Management", p.ExitManagementMode, 0);
            yield return Row("Exit Trigger", p.ExitTrigger);
            yield return Row("Stop Loss", $"{p.StopLoss.Enabled} ({p.StopLoss.Value} {p.StopLoss.Mode} {p.StopLoss.Basis})");
            yield return Row("Take Profit", $"{p.TakeProfit.Enabled} ({p.TakeProfit.Value} {p.TakeProfit.Mode} {p.TakeProfit.Basis})");
            yield return Row("Trailing Stop", p.TrailingStop.Enabled);
            if (p.TrailingStop.Enabled)
            {
                yield return Row("Trailing Mode", $"{p.TrailingStop.Mode} {p.TrailingStop.Basis}");
                yield return Row("Activation", p.TrailingStop.Activation);
                yield return Row("Distance", p.TrailingStop.Distance);
            }
            yield return Row("Stepped Exit", p.SteppedExit.Enabled);
            if (p.SteppedExit.Enabled)
            {
                yield return Row("Stepped Mode", $"{p.SteppedExit.Mode} {p.SteppedExit.Basis}");
                yield return Row("Start", p.SteppedExit.Start);
                yield return Row("Step", p.SteppedExit.Step);
                yield return Row("End", p.SteppedExit.End);
            }

            yield return "";
            yield return Row("Filter Management", p.FilterManagementMode, 0);
            if (p.FilterManagementMode == ManagementMode.Central)
            {
                yield return Row("Filter Days", f.FilterDays);
                if (f.FilterDays)
                    yield return Row("Days", string.Join(", ", f.Days));
                yield return Row("Filter Time", f.FilterTime);
                if (f.FilterTime)
                {
                    yield return Row("Start", $"{f.Start:HH:mm:ss}");
                    yield return Row("End", $"{f.End:HH:mm:ss}");
                    yield return Row("Include Start", f.IncludeStart);
                    yield return Row("Include End", f.IncludeEnd);
                }
                yield return Row("Close At End", f.CloseAtSessionEnd);
                if (f.CloseAtSessionEnd)
                    yield return Row("Session End", $"{f.SessionEnd:HH:mm:ss}");
            }

            yield return "";
            yield return Row("Strategy", profile.StrategyId, 0);
            if (profile.StrategyVersion.Length > 0)
                yield return Row("Strategy Version", $"{profile.StrategyVersion} {profile.StrategyVersionName}".TrimEnd());
            yield return Row("File", Path.GetFileName(profile.StrategyFile));
            foreach (var line in Arguments(profile.StrategyArgs))
                yield return line;

            yield return "";
            yield return Row("Chart", profile.ChartId, 0);
            yield return Row("Provider", chart.Provider);
            yield return Row("Enabled", chart.Enabled);
            yield return Row("Open Browser", options.OpenBrowser);
            yield return Row("Show Watermark", options.ShowWatermark);
            yield return Row("View Range", options.ViewRange.Mode);
            yield return Row("Pan Step", options.PanStep.Mode);
            if (options.PanStep.Mode == "UserDefined")
                yield return Row("Pan Bars", options.PanStep.UserDefined);
                yield return Row("Strategy Mode", options.StrategyExecution.Mode);
        }
        yield return "";
    }

    private static IEnumerable<string> Arguments(JsonElement args, int indent = 4)
    {
        if (args.ValueKind == JsonValueKind.Object && args.EnumerateObject().Any())
        {
            if (indent == 4)
                yield return "    Args";
            foreach (var field in args.EnumerateObject())
            {
                if (field.Value.ValueKind == JsonValueKind.Object)
                {
                    yield return new string(' ', indent + 4) + field.Name;
                    foreach (var child in Arguments(field.Value, indent + 4))
                        yield return child;
                }
                else
                    yield return Row(field.Name == "FirstSignalBarIndex" ? "First Signal Bar" : field.Name, field.Value, indent + 4);
            }
        }
    }

    private static string Row(string name, object value, int indent = 8)
    {
        string label = new string(' ', indent) + name;
        return FormattableString.Invariant($"{label,-24} : {value}");
    }
}
