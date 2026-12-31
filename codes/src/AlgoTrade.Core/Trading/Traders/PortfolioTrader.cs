using AlgoTrade.Core.Configuration;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Traders;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PortfolioSettings(int Id, string Name, double InitialCapital,
    int MaxOpenPositions, double MaxDrawdownPercent, PortfolioAccount[] Accounts);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PortfolioAccount(string Key, string File, double AllocationPercent,
    string Strategy = "", string Version = "v1", [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] JsonElement Args = default,
    int? MultipleTraderId = null, string SizeMode = "Allocation", int? TradeParamsId = null);

public readonly record struct PortfolioPoint(DateTime Time, double Equity, double Realized,
    double Unrealized, double Used, double Available, double DrawdownPercent, int OpenPositions);

public sealed record AccountResult(string Key, string Symbol, string Period, string Strategy,
    double AllocationPercent, int Bars, int Closed, int Wins, int Blocked, double Commission,
    double Net, string Position, double Units, double EntryPrice, double LastPrice, double Used);

public sealed record PortfolioResult(PortfolioSettings Settings, PortfolioPoint Final,
    double ReturnPercent, double MaxDrawdownPercent, double MaxUsed, int MaxOpen, bool EntryHalted,
    int Closed, double WinPercent, double Commission, AccountResult[] Accounts);

public sealed class PortfolioTrader(string home) : IDisposable
{
    private sealed class Leg(PortfolioAccount spec, AlgoTrader engine, SingleTrader account, Trader runner, int minutes)
    {
        public readonly PortfolioAccount Spec = spec;
        public readonly AlgoTrader Engine = engine;
        public readonly SingleTrader Account = account;
        public readonly Trader Runner = runner;
        public readonly int Minutes = minutes;
        public int Index, Blocked;
        public double Mark;
        public DateTime Opened;
        public Position Position => Account.Position;
        public double Used => Position.IsOpen ? Position.EntryPrice * Position.Quantity : 0;
        public double Realized => Account.TradeHistory.ClosedNetProfit - (Position.IsOpen ? Position.EntryCommission : 0);
        public double Floating => Position.IsOpen ? (Mark - Position.EntryPrice) * Position.Quantity * (int)Position.Type : 0;
        public AccountResult Result()
        {
            var history = Account.TradeHistory;
            return new(Spec.Key, Engine.SymbolName, Engine.SymbolPeriod,
                Spec.MultipleTraderId.HasValue ? $"MultipleTrader #{Spec.MultipleTraderId}" : Spec.Strategy,
                Spec.AllocationPercent, Index, history.Count, history.Count(x => x.NetProfit > 0), Blocked,
                history.Sum(x => x.Commission) + (Position.IsOpen ? Position.EntryCommission : 0),
                Realized + Floating, Position.Type.ToString(), Position.IsOpen ? Position.UnitCount : 0,
                Position.IsOpen ? Position.EntryPrice : 0, Mark, Used);
        }
    }

    private readonly List<Leg> legs = [];
    // Aynı anda önce kapanışlar, sonra açılışlar. Eşitlikte profil sırası belirleyicidir.
    private readonly PriorityQueue<int, (DateTime Time, int Phase, int Order)> events = new();
    private double peak, maxDrawdown, maxUsed;
    private int maxOpen;
    private bool halted, ready;
    private long total, done;
    public PortfolioSettings Settings { get; private set; } = null!;
    public PortfolioPoint Current { get; private set; }
    public event Action<PortfolioPoint> Point = delegate { };
    public event Action<string, DateTime, DateTime, TradeRecord> Closed = delegate { };

    public void Reset()
    {
        foreach (var leg in legs) leg.Engine.Dispose();
        Settings = null!;
        legs.Clear();
        events.Clear();
        peak = maxDrawdown = maxUsed = 0;
        maxOpen = 0;
        done = total = 0;
        halted = ready = false;
        Current = default;
    }

    public void Init(CancellationToken token = default)
    {
        Reset();
        string path = Path.Combine(home, "inputs/configs/appConfig/AppConfig.json");
        Settings = AppConfigLoader.ReadPortfolio(path);
        if (Settings.InitialCapital <= 0 || Settings.MaxOpenPositions < 0 ||
            Settings.MaxDrawdownPercent is < 0 or > 100 || Settings.Accounts is not { Length: > 0 })
            throw new InvalidDataException("Portföy sermayesi, risk sınırları veya hesap listesi geçersiz.");
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var root = JsonNode.Parse(File.ReadAllText(path))!;
        string csv = AppConfigLoader.Load(path).AppSettings.DataDirectories["CsvFilesDir"];
        peak = Settings.InitialCapital;
        try
        {
            foreach (var spec in Settings.Accounts)
            {
                token.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(spec.Key) || !keys.Add(spec.Key) ||
                    spec.Key.Any(c => !char.IsLetterOrDigit(c) && c != '_' && c != '-') ||
                    spec.AllocationPercent is <= 0 or > 100 || spec.SizeMode is not ("Fixed" or "Allocation") ||
                    spec.MultipleTraderId.HasValue != string.IsNullOrWhiteSpace(spec.Strategy) ||
                    string.IsNullOrWhiteSpace(spec.File) || Path.IsPathRooted(spec.File) ||
                    !spec.File.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Portföy hesabı geçersiz: {spec.Key}");
                string file = Path.GetFullPath(Path.Combine(csv, spec.File));
                if (Path.GetRelativePath(csv, file).StartsWith("..") || !File.Exists(file))
                    throw new FileNotFoundException($"Portföy verisi bulunamadı: {spec.Key} {file}");
                var config = root.DeepClone();
                var app = config["AppSettings"]!;
                app["ReadData"]!["ReadMode"] = "SingleData";
                app["ReadData"]!["ReadSingleData"]!["SingleData"]!["StockDataFile"] = file;
                if (spec.MultipleTraderId is int group)
                {
                    if (spec.TradeParamsId.HasValue || spec.Args.ValueKind != JsonValueKind.Undefined)
                        throw new InvalidDataException("MultipleTrader ayarlarını grup profilinden seçin.");
                    app["MultipleTraderConfig"]!["Id"] = group;
                    app["MultipleTraderConfig"]!["Args"] = new JsonObject();
                }
                else
                {
                    var strategy = app["StrategyConfig"]!;
                    strategy["Id"] = spec.Strategy;
                    strategy["Version"] = spec.Version;
                    strategy["Args"] = spec.Args.ValueKind == JsonValueKind.Undefined ? new JsonObject() : JsonNode.Parse(spec.Args.GetRawText());
                    if (spec.TradeParamsId is int tradeId)
                    {
                        app["TradeParamsConfig"]!["Id"] = tradeId;
                        app["TradeParamsConfig"]!["Args"] = new JsonObject();
                    }
                }
                var engine = new AlgoTrader(AppConfigLoader.LoadBytes(path, default, JsonSerializer.SerializeToUtf8Bytes(config)));
                try
                {
                    engine.LoadData();
                    if (!engine.IsDataReady) throw new InvalidDataException($"{spec.Key} için bar yok.");
                    int minutes = engine.SymbolPeriod == "G" ? 1440 : int.TryParse(engine.SymbolPeriod, out int n) ? n : 0;
                    if (minutes is <= 0 or > 1440) throw new InvalidDataException("Dakika veya G periyodu gerekli.");
                    Trader runner;
                    SingleTrader account;
                    if (spec.MultipleTraderId.HasValue)
                    {
                        var multiple = engine.ConfigureMultipleTrader();
                        runner = multiple;
                        account = multiple.MainTrader;
                    }
                    else
                    {
                        engine.ConfigureSingleTraders(1);
                        account = engine.TraderManager.GetSingleTrader(0);
                        runner = account;
                    }
                    var p = account.TradeParams;
                    if (p.Currency != "TRY" || account.Unit is not (TradeUnit.Share or TradeUnit.Contract) ||
                        (spec.SizeMode == "Fixed" && p.PositionSizing.Mode != SizingMode.Fixed) ||
                        (p.SlippageEnabled && p.SlippageMode == SlippageMode.HighLow && p.ExecutionMode == ExecutionMode.NextBarOpen))
                        throw new InvalidDataException($"{spec.Key}: TRY hisse/kontrat gerekli. Fixed için sabit miktar seçilmeli. Açılışta HighLow kayması desteklenmez.");
                    var leg = new Leg(spec, engine, account, runner, minutes);
                    account.PortfolioSize = (price, count) => Size(leg, price, count);
                    engine.Init();
                    total += engine.Bars.Count;
                    events.Enqueue(legs.Count, (engine.Bars[0].DateTime, 1, legs.Count));
                    legs.Add(leg);
                }
                catch { engine.Dispose(); throw; }
            }
            ready = true;
        }
        catch { Reset(); throw; }
    }

    private PortfolioPoint Balance(DateTime time)
    {
        double realized = 0, floating = 0, used = 0;
        int count = 0;
        foreach (var leg in legs)
        {
            realized += leg.Realized;
            floating += leg.Floating;
            used += leg.Used;
            if (leg.Position.IsOpen) count++;
        }
        double equity = Settings.InitialCapital + realized + floating;
        return new(time, equity, realized, floating, used, equity - used,
            Math.Max(0, (peak - equity) / peak * 100), count);
    }

    private double Size(Leg leg, double price, double fixedUnits)
    {
        var balance = Balance(Current.Time);
        CheckRisk(balance);
        double budget = Math.Min(balance.Available, balance.Equity * leg.Spec.AllocationPercent / 100);
        var p = leg.Account.TradeParams;
        double units = 0;
        if (!halted && price > 0 && budget > 0 &&
            (Settings.MaxOpenPositions == 0 || balance.OpenPositions < Settings.MaxOpenPositions))
        {
            double fee = p.CalculateCommission(0, price);
            double cost = price * p.ContractMultiplier + p.CalculateCommission(1, price) - fee;
            double capacity = Math.Floor((budget - fee) / cost);
            if (leg.Spec.SizeMode == "Allocation") units = capacity;
            else if (fixedUnits <= capacity) units = fixedUnits;
        }
        if (units <= 0 || !double.IsFinite(units))
        {
            units = 0;
            leg.Blocked++;
        }
        return units;
    }

    private void CheckRisk(PortfolioPoint point)
    {
        if (Settings.MaxDrawdownPercent > 0 && point.DrawdownPercent >= Settings.MaxDrawdownPercent)
            halted = true;
    }

    public bool RunOneStep()
    {
        if (!ready) throw new InvalidOperationException("Önce Init çağrılmalı.");
        bool advanced = events.TryPeek(out _, out var first);
        if (advanced)
        {
            int phase = -1;
            while (events.TryPeek(out int index, out var next) && next.Time == first.Time)
            {
                // Aynı andaki tüm bilinen fiyatlar, ilk emrin bütçesinden önce hesaba katılır.
                if (phase != next.Phase)
                {
                    phase = next.Phase;
                    foreach (var item in events.UnorderedItems)
                    {
                        if (item.Priority.Time != first.Time || item.Priority.Phase != phase) continue;
                        var other = legs[item.Element];
                        var priceBar = other.Engine.Bars[other.Index];
                        other.Mark = phase == 1 ? priceBar.Open : priceBar.Close;
                    }
                    CheckRisk(Balance(first.Time));
                }
                events.Dequeue();
                var leg = legs[index];
                var bars = leg.Engine.Bars;
                int closed = leg.Account.TradeHistory.Count;
                bool wasOpen = leg.Position.IsOpen;
                if (next.Phase == 1)
                {
                    leg.Account.OpenPortfolioBar(leg.Index);
                    events.Enqueue(index, (next.Time.AddMinutes(leg.Minutes), 0, index));
                }
                else
                {
                    leg.Runner.Run(leg.Index, leg.Index == 0, leg.Index == bars.Count - 1);
                    done++;
                    leg.Index++;
                    if (leg.Index < bars.Count)
                    {
                        DateTime open = bars[leg.Index].DateTime;
                        if (open < next.Time) throw new InvalidDataException($"{leg.Spec.Key}: çakışan bar {open:O}");
                        events.Enqueue(index, (open, 1, index));
                    }
                }
                var history = leg.Account.TradeHistory;
                for (int i = closed; i < history.Count; i++)
                    Closed(leg.Spec.Key, leg.Opened, next.Time, history[i]);
                if (leg.Position.IsOpen && (!wasOpen || history.Count > closed)) leg.Opened = next.Time;
            }
            var point = Balance(first.Time);
            peak = Math.Max(peak, point.Equity);
            maxUsed = Math.Max(maxUsed, point.Used);
            maxOpen = Math.Max(maxOpen, point.OpenPositions);
            maxDrawdown = Math.Max(maxDrawdown, point.DrawdownPercent);
            CheckRisk(point);
            Current = point;
            Point(point);
        }
        return advanced;
    }

    public PortfolioResult Terminate()
    {
        if (!ready || done != total) throw new InvalidOperationException("Portföy koşumu tamamlanmadı.");
        ready = false;
        foreach (var leg in legs) leg.Engine.Terminate();
        var accounts = legs.Select(x => x.Result()).ToArray();
        int trades = accounts.Sum(x => x.Closed);
        return new(Settings, Current, 100 * (Current.Equity / Settings.InitialCapital - 1),
            maxDrawdown, maxUsed, maxOpen, halted, trades, trades == 0 ? 0 : 100.0 * accounts.Sum(x => x.Wins) / trades,
            accounts.Sum(x => x.Commission), accounts);
    }

    public PortfolioResult Run(Action<string> log, CancellationToken token)
    {
        Init(token);
        int threshold = 5;
        foreach (var leg in legs) log($"[Portföy] {leg.Spec.Key} · {leg.Engine.SymbolName} / {leg.Engine.SymbolPeriod} · {leg.Engine.Bars.Count} bar");
        while (events.Count > 0)
        {
            token.ThrowIfCancellationRequested();
            RunOneStep();
            if (done * 100 >= total * threshold)
            {
                log(FormattableString.Invariant($"[Portföy] {done}/{total} · %{done * 100.0 / total:F1} · {Current.Time:yyyy-MM-dd HH:mm} · Özkaynak {Current.Equity:F2}"));
                threshold = (int)(done * 100 / total / 5 + 1) * 5;
            }
        }
        return Terminate();
    }

    public void Dispose() => Reset();
}
