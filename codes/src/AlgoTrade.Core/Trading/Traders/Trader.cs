using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading.Traders;

public class Trader
{
    private static readonly Lock IdLock = new();
    private static readonly Lock StrategyLock = new();
    private static long _lastId;

    public long Id { get; }
    public IStrategy Strategy { get; private set; } = EmptyStrategy.Instance;
    public LoadedStockData Data { get; private set; } = LoadedStockData.Empty;

    private IndicatorManager _indicators = null!;
    private Func<string, string, IndicatorManager> _resolveIndicators = null!;
    public IndicatorManager Indicators => _indicators
        ?? throw new InvalidOperationException("SetIndicators must be called before using indicators.");

    internal bool HasIndicators => _indicators != null;

    public void SetIndicators(IndicatorManager indicators, Func<string, string, IndicatorManager>? resolve = null)
    {
        ArgumentNullException.ThrowIfNull(indicators);
        _indicators = indicators;
        _resolveIndicators = resolve!;
    }

    public IndicatorManager GetIndicators(string symbol, string period)
    {
        if (_resolveIndicators == null)
            throw new InvalidOperationException("No indicator resolver is attached.");
        return _resolveIndicators(symbol, period);
    }

    public TradeParams TradeParams { get; private set; } = new();

    public void SetData(LoadedStockData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (!ReferenceEquals(Data, data))
        {
            _indicators = null!;
            _resolveIndicators = null!;
        }
        Data = data;
    }

    public void SetTradeParams(TradeParams tradeParams)
    {
        ArgumentNullException.ThrowIfNull(tradeParams);
        tradeParams.Validate();
        TradeParams = tradeParams;
    }

    public void SetStrategy(IStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        lock (StrategyLock)
        {
            if (!ReferenceEquals(Strategy, strategy))
            {
                // Yeni strateji başka bir trader'a bağlıysa mevcut bağlantı korunur.
                if (strategy is StrategyBase next)
                    next.Attach(this);

                if (Strategy is StrategyBase previous)
                    previous.Detach();

                Strategy = strategy;
            }
        }
    }

    internal virtual void ReleaseRunData()
    {
        SetData(LoadedStockData.Empty);
        SetStrategy(EmptyStrategy.Instance);
    }

    //Aykut Boorkmark 070 - Ortak sayacı artır ve kimliği döndür.
    public static long GetNextId()
    {
        lock (IdLock)
            return checked(++_lastId);
    }

    public Trader() : this(GetNextId())
    {
    }

    //Aykut Boorkmark 074 - Kimliği doğrula ve sakla.
    protected Trader(long id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        Id = id;

        lock (IdLock)
            _lastId = Math.Max(_lastId, id);
    }

    public virtual void Reset()
    {
    }

    public virtual void Init()
    {
    }

    public virtual void Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
    }

    public virtual void Terminate()
    {
    }
}
