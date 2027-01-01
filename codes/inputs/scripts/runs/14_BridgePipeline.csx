#load "Helpers/ExampleTrader.csx"
using System.IO;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

// AppSettings.ScriptConfig.Args veya CSharpBridge isteğinin args nesnesi.
bool Step(string name, bool fallback) => Args.TryGetProperty(name, out var v) ? v.GetBoolean() : fallback;
int Period(string name, int fallback) => Args.TryGetProperty(name, out var v) ? v.GetInt32() : fallback;
bool read = Step("ReadData", true);
bool signal = Step("Signal", true);
bool filter = Step("Filter", signal);
bool calculate = Step("Calculate", signal);
bool plot = Step("Plot", false);
bool write = Step("WriteToDisk", false);
bool bundle = Step("CreateBundle", false);
int fast = Period("Fast", 10), slow = Period("Slow", 20), trend = Period("Trend", 50);
if ((!signal && (filter || calculate)) || (!calculate && (plot || bundle)))
    throw new ArgumentException("Filter ve Calculate için Signal, Plot ve CreateBundle için Calculate gerekli.");
if (signal && (fast < 1 || slow <= fast || (filter && trend < 1)))
    throw new ArgumentException("0 < Fast < Slow ve Trend > 0 olmalı.");
using (var worker = new AlgoTrader(Run.LoadConfig(new { })))
{
    if (!read) Run.Engine.ShareDataWith(worker);
    return Run.WithEngine(worker, Pipeline);
}

object Pipeline(IWorkflowSession session)
{
    Log(read ? "[1/7] Read Data" : "[1/7] Bellekteki veri");
    if (read) session.ReadData();
    CheckExampleStop();
    var engine = session.Engine;
    var profile = engine.Settings.ForSymbol(engine.SymbolName);
    if (plot && profile.ChartSettings.Enabled == 0)
        throw new InvalidOperationException("Plot için ChartConfig.Enabled açık olmalı.");
    int count = engine.GetData().Bars.Count;
    if (signal && count <= Math.Max(slow, filter ? trend : 0))
        throw new ArgumentException("Seçilen periyotlar için bar sayısı yetersiz.");
    var raw = signal ? new TradeSignals[count] : Array.Empty<TradeSignals>();
    int generated = 0;
    Log(signal ? "[2/7] Signal | EMA kesişimi" : "[2/7] Signal kapalı");
    if (signal)
    {
        var close = engine.Indicators.Closes;
        var a = engine.Indicators.MA.EMA(close, fast);
        var b = engine.Indicators.MA.EMA(close, slow);
        for (int i = slow; i < count; i++)
        {
            if ((i & 4095) == 0) CheckExampleStop();
            if (a[i] > b[i] && a[i-1] <= b[i-1]) raw[i] = TradeSignals.Buy;
            if (a[i] < b[i] && a[i-1] >= b[i-1]) raw[i] = TradeSignals.Sell;
            if (raw[i] != TradeSignals.None) generated++;
        }
    }
    Log(filter ? "[3/7] Filter | SMA yön filtresi" : "[3/7] Filter kapalı");
    var decisions = raw;
    if (filter)
    {
        decisions = (TradeSignals[])raw.Clone();
        var close = engine.Indicators.Closes;
        var average = engine.Indicators.MA.SMA(close, trend);
        for (int i = 0; i < count; i++)
        {
            if ((i & 4095) == 0) CheckExampleStop();
            if (i < trend - 1 || (raw[i] == TradeSignals.Buy && close[i] <= average[i]) ||
                (raw[i] == TradeSignals.Sell && close[i] >= average[i]))
                decisions[i] = TradeSignals.None;
        }
    }
    int accepted = decisions.Count(x => x != TradeSignals.None);
    Log($"Sinyal {generated} | Kabul {accepted} | Bar {count}");
    Log(calculate ? "[4/7] Calculate | SingleTrader" : "[4/7] Calculate kapalı");
    SingleTrader trader = null;
    if (calculate)
        trader = CalculateExample(engine, new ReplaySignalStrategy(decisions, ReplayMode.RawSignals));
    Log(plot ? "[5/7] Plot" : "[5/7] Plot kapalı");
    if (plot) session.Chart(trader);
    CheckExampleStop();
    string folder = write || bundle ? Path.Combine(session.Home, "outputs", "bridge", "pipeline", Guid.NewGuid().ToString("N")) : "";
    if (folder.Length > 0) Directory.CreateDirectory(folder);
    Log(write ? "[6/7] Write To Disk | " + folder : "[6/7] Write To Disk kapalı");
    if (write && signal)
    {
        using var csv = new StreamWriter(Path.Combine(folder, "signals.csv"));
        csv.WriteLine("Bar;DateTime;Raw;Signal");
        for (int i = 0; i < count; i++)
        {
            if ((i & 4095) == 0) CheckExampleStop();
            if (raw[i] != TradeSignals.None)
                csv.WriteLine($"{i};{engine.GetData().Bars[i].DateTime:yyyy-MM-dd HH:mm:ss};{raw[i]};{decisions[i]}");
        }
    }
    CheckExampleStop();
    Log(bundle ? "[7/7] Create Bundle | " + folder : "[7/7] Create Bundle kapalı");
    if (bundle) new SingleTraderBinary(trader, profile, false).SaveGroupAccount(Path.Combine(folder, "Run.stb"));
    CheckExampleStop();
    var result = new { engine.SymbolName, engine.SymbolPeriod, Bars = count, Fast = fast, Slow = slow, Trend = trend,
        Filter = filter, Generated = generated, Accepted = accepted, Calculated = calculate,
        ClosedTrades = trader != null ? trader.TradeHistory.Count : (int?)null,
        NetProfit = trader != null ? trader.Metrics.NetProfit : (double?)null, Folder = folder };
    if (trader != null)
        Log($"İşlem {trader.TradeHistory.Count} | Net {trader.Metrics.NetProfit:F2}");
    if (write) File.WriteAllText(Path.Combine(folder, "summary.json"), JsonSerializer.Serialize(result) + "\r\n");
    return result;
}
