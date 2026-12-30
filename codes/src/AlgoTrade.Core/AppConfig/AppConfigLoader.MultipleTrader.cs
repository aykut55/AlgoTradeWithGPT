using System.Text.Json;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Configuration;

internal sealed record AccountProfile(TradeParams Parameters, ReportSettings Reports);
internal sealed record ChildProfile(string Id, string Name, AccountProfile Account,
    string StrategyId, string Version, string VersionName, string File, JsonElement Arguments);
internal enum ReEntryMode { Immediate, WaitConsensusChange, WaitOppositeSignal }
internal sealed record ReEntrySettings(
    ReEntryMode AfterStopLoss = ReEntryMode.WaitConsensusChange,
    ReEntryMode AfterTakeProfit = ReEntryMode.WaitConsensusChange,
    ReEntryMode AfterSessionEnd = ReEntryMode.Immediate);

internal sealed record MultipleTraderProfile(int Id, string Name, int Workers, string ConsensusFile,
    JsonElement ConsensusArgs, ReEntrySettings ReEntry, AccountProfile Main, IReadOnlyList<ChildProfile> Children);

public static partial class AppConfigLoader
{
    private sealed record GroupExecution(bool ParallelEnabled, int MaxDegreeOfParallelism);
    private sealed record GroupDefinition(int Id, string Name, GroupExecution Execution,
        JsonElement Consensus, JsonElement Main, JsonElement[] Children)
    {
        public ReEntrySettings ReEntry { get; init; } = new();
    }

    internal static MultipleTraderProfile ReadMultipleTrader(AppSettings app, string symbol, Dictionary<string, byte[]>? snapshot = null,
        IReadOnlyList<ChildProfile>? scanChildren = null)
    {
        if (!app.ConfigLinks.TryGetValue("MultipleTraderConfig", out var link))
            throw new InvalidDataException("AppSettings.MultipleTraderConfig is required for MultipleTrader.");

        var files = snapshot ?? new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var selection = new ProfileFile(files, link, app.ConfigPath, "MultipleTrader", cacheByPath: true);
        var changes = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        var config = selection.Selected;
        if (selection.Args.ValueKind == JsonValueKind.Object)
        {
            foreach (var field in selection.Args.EnumerateObject())
            {
                if (field.Name == "ChildrenById")
                {
                    foreach (var child in field.Value.EnumerateObject())
                    {
                        if (child.Value.TryGetProperty("Id", out _) || !changes.TryAdd(child.Name, child.Value))
                            throw new InvalidDataException($"Invalid child override: {child.Name}");
                    }
                }
                else if (field.Name is "Execution" or "Consensus" or "ReEntry" or "Main")
                {
                    var layer = new Dictionary<string, JsonElement> { [field.Name] = field.Value };
                    config = Overlay(config, JsonSerializer.SerializeToElement(layer), recursive: true);
                }
                else
                    throw new InvalidDataException($"Invalid MultipleTrader override: {field.Name}");
            }
        }
        var group = config.Deserialize<GroupDefinition>(TradeOptions)
            ?? throw new InvalidDataException("Missing MultipleTrader profile.");
        if (group.Execution == null || group.Execution.MaxDegreeOfParallelism < 1 || group.Children == null)
            throw new InvalidDataException($"Invalid execution settings or children for group {group.Id}.");

        if (group.ReEntry == null || !Enum.IsDefined(group.ReEntry.AfterStopLoss) ||
            !Enum.IsDefined(group.ReEntry.AfterTakeProfit) || !Enum.IsDefined(group.ReEntry.AfterSessionEnd))
            throw new InvalidDataException("Invalid MultipleTrader.ReEntry settings.");

        string key = AppSettings.SymbolKey(symbol);
        string marketId = app.ForSymbol(symbol).MarketId;
        var market = new ProfileFile(files, app.ConfigLinks["MarketConfig"], app.ConfigPath, "Markets", cacheByPath: true);
        var empty = JsonSerializer.SerializeToElement(new { });

        ProfileFile Select(JsonElement account, string section, string collection)
        {
            var profile = account.GetProperty(section);
            string file = Required(app.ConfigLinks[section], "File");
            var local = Overlay(profile, JsonSerializer.SerializeToElement(new { File = file }));
            return new ProfileFile(files, local, app.ConfigPath, collection, cacheByPath: true);
        }

        AccountProfile Account(JsonElement account, JsonElement args, bool main)
        {
            var trade = Select(account, "TradeParamsConfig", "TradeParams");
            var defaults = ReadTradeParams(trade, out var overrides);
            var parameters = overrides.GetValueOrDefault(key, defaults).Copy();
            if (trade.Args.ValueKind != JsonValueKind.Object || !trade.Args.TryGetProperty("ExecutionMode", out _))
                parameters.ExecutionMode = main ? ExecutionMode.NextBarOpen : ExecutionMode.CurrentBarClose;
            if (main)
            {
                if (parameters.ExitManagementMode != ManagementMode.Central ||
                    parameters.FilterManagementMode != ManagementMode.Central || !parameters.Signals.FlatEnabled)
                    throw new InvalidDataException("Main requires Central exit and filter management and FlatEnabled.");
            }
            ApplyAccountSettings(parameters, market, marketId, key, args);
            return new AccountProfile(parameters, ReadReports(Select(account, "ReportConfig", "Reports")));
        }

        var children = new List<ChildProfile>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (scanChildren != null)
        {
            // Tarayıcı kendi strateji listesini ve [5] ile aynı hesap ayarlarını getirir.
            changes.Clear();
            children.AddRange(scanChildren);
        }
        foreach (var item in scanChildren == null ? group.Children : Array.Empty<JsonElement>())
        {
            string id = Required(item, "Id");
            if (id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || id.EndsWith('.') || id != id.Trim() ||
                Path.IsPathRooted(id) || id.Contains('/') || id.Contains('\\'))
                throw new InvalidDataException($"Invalid child directory Id: {id}");
            if (!ids.Add(id))
                throw new InvalidDataException($"Duplicate child Id: {id}");
            var child = changes.Remove(id, out var layer) ? Overlay(item, layer, recursive: true) : item;
            if (!child.GetProperty("Enabled").GetBoolean())
                continue;

            var strategy = Select(child, "StrategyConfig", "Strategies");
            var args = strategy.ResolveStrategyArgs();
            string path = Path.GetFullPath(Required(strategy.Selected, "File"), Path.GetDirectoryName(strategy.FileName)!);
            if (!path.EndsWith(".csx", StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
                throw new InvalidDataException($"Child {id}: invalid strategy file {path}");
            children.Add(new ChildProfile(id, Required(child, "Name"), Account(child, args, false),
                Required(strategy.Selected, "Id"), strategy.Version, strategy.VersionName, path, args));
        }
        if (changes.Count > 0)
            throw new InvalidDataException($"Unknown child Id: {changes.Keys.First()}");
        if (children.Count == 0)
            throw new InvalidDataException($"MultipleTrader {group.Id} requires an enabled child.");

        string script = Path.GetFullPath(Required(group.Consensus, "File"), Path.GetDirectoryName(selection.FileName)!);
        if (!script.EndsWith(".csx", StringComparison.OrdinalIgnoreCase) || !File.Exists(script))
            throw new InvalidDataException($"Invalid consensus file: {script}");
        var consensusArgs = group.Consensus.TryGetProperty("Args", out var options) ? options : empty;
        if (consensusArgs.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Consensus.Args must be an object.");
        int workers = group.Execution.ParallelEnabled ? Math.Min(children.Count, group.Execution.MaxDegreeOfParallelism) : 1;
        return new MultipleTraderProfile(group.Id, Required(config, "Name"), workers, script, consensusArgs,
            group.ReEntry, Account(group.Main, empty, true), children.AsReadOnly());
    }
}
