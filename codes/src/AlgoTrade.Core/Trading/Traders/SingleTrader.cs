using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Logging;

namespace AlgoTrade.Core.Trading.Traders;

public class SingleTrader : Trader
{
    private readonly LogManager _logger = LogManager.GetInstance();

    private readonly int[] _signalCounts = new int[Enum.GetValues<TradeSignals>().Length];

    public TradeSignals LastSignal { get; private set; }
    public int GetSignalCount(TradeSignals signal) => _signalCounts[(int)signal];

    public int CurrentBarIndex { get; private set; } = -1;
    public StockData CurrentBar { get; private set; }
    public int ProcessedBarCount { get; private set; }

    public SingleTrader() : this(GetNextId())
    {
    }

    //Aykut Boorkmark 073 - Kimliği temel Trader kurucusuna ilet.
    public SingleTrader(long id) : base(id)
    {
    }

    public override void Reset()
    {
        Array.Clear(_signalCounts);
        LastSignal = TradeSignals.None;
        CurrentBarIndex = -1;
        CurrentBar = default;
        ProcessedBarCount = 0;
        Strategy.Reset();
        _logger.WriteLine($"SingleTrader #{Id} | Reset");
    }

    //Aykut Boorkmark 091 - Yapılandırılan SingleTrader nesnesini başlat.
    public override void Init()
    {
        //Aykut Boorkmark 092 - Barları stratejiye bir kez bağla.
        Strategy.Init(Data.Bars);

        var symbol = Data.Metadata.GetValueOrDefault("GrafikSembol", "N/A");
        var period = Data.Metadata.GetValueOrDefault("GrafikPeriyot", "N/A");
        _logger.WriteLine($"SingleTrader #{Id} | Init | Strategy={Strategy.GetType().Name} | Symbol={symbol} | Period={period} | Bars={Data.Bars.Count}");
    }

    //Aykut Boorkmark 101 - Aktif barı ve indeksi güncelle.
    public override void Run(int barIndex)
    {
        CurrentBar = Data.Bars[barIndex];
        CurrentBarIndex = barIndex;
        //Aykut Boorkmark 102 - Aynı indeksle stratejiyi bir kez çalıştır.
        LastSignal = Strategy.Run(barIndex);
        //Aykut Boorkmark 105 - Sinyali say. Sonraki trader'a, grup bitince sonraki bara geç.
        _signalCounts[(int)LastSignal]++;
        ProcessedBarCount++;

        // Milyonlarca log satırı üretmemek için yalnızca ilk ve son barı yaz.
        if (barIndex == 0 || barIndex == Data.Bars.Count - 1)
        {
            _logger.WriteLine($"SingleTrader #{Id} | Run({barIndex}) | {CurrentBar.DateTime:yyyy.MM.dd HH:mm:ss} | Close={CurrentBar.Close} | Signal={LastSignal}");
        }
    }

    //Aykut Boorkmark 111 - Önce stratejiyi sonlandır.
    public override void Terminate()
    {
        Strategy.Terminate();

        //Aykut Boorkmark 113 - Trader sinyal sayılarını ve işlenen bar sayısını yaz.
        var counts = Enum.GetValues<TradeSignals>().Select(signal => $"{signal}={GetSignalCount(signal)}");
        _logger.WriteLine($"SingleTrader #{Id} | Signals | {string.Join(" | ", counts)}");
        _logger.WriteLine($"SingleTrader #{Id} | Terminate | Processed={ProcessedBarCount}/{Data.Bars.Count}");
    }
}
