using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Trading.Indicators;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading.Traders;

public sealed class TraderManager : IDisposable
{
    private readonly LogManager _logger = LogManager.GetInstance();
    private readonly Lock _lock = new();
    private readonly List<Trader> _traders = new();
    private Trader[] _activeTraders = [];
    private int _startedCount;
    private bool _running;
    private bool _disposed;

    public int Count
    {
        get
        {
            lock (_lock)
                return _traders.Count;
        }
    }

    public SingleTrader CreateSingleTrader() => CreateSingleTrader(Trader.GetNextId());

    //Aykut Boorkmark 072 - SingleTrader oluştur ve kaydet.
    public SingleTrader CreateSingleTrader(long id)
    {
        var trader = new SingleTrader(id);
        if (!Add(trader))
            throw new InvalidOperationException($"Trader ID {id} is already registered.");

        return trader;
    }

    public MultipleTrader CreateMultipleTrader()
    {
        var trader = new MultipleTrader();
        if (!Add(trader))
            throw new InvalidOperationException($"Trader ID {trader.Id} is already registered.");

        return trader;
    }

    public SingleTrader GetSingleTrader(int idx)
    {
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            IEnumerable<Trader> traders = _running ? _activeTraders : _traders;
            return traders.OfType<SingleTrader>().ElementAt(idx);
        }
    }

    //Aykut Boorkmark 086 - Bu koşuma katılacak trader grubunu belirle.
    internal void Configure(AlgoTrader engine, bool singlesOnly, LoadedStockData data, TradeParams defaults, Func<IStrategy> createStrategy,
        Action<LoadedStockData, Func<IStrategy>> configureTraders,
        Func<LoadedStockData, IndicatorManager> indicatorsFor, Func<string, string, IndicatorManager> resolve,
        ReportSettings reports, bool validateTrader)
    {
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_running)
                throw new InvalidOperationException("Traders are already running.");

            // Koşum boyunca aynı trader grubunu kullan.
            _activeTraders = singlesOnly ? _traders.OfType<SingleTrader>().ToArray() : _traders.ToArray();
            _running = true;
        }

        try
        {
            configureTraders(data, createStrategy);
            foreach (var trader in _activeTraders)
            {
                if (trader is MultipleTrader group)
                {
                    group.Configure(engine);
                    continue;
                }
                if (trader is SingleTrader single)
                {
                    single.Reports = reports;
                    single.ValidateTrader = validateTrader;
                }

                if (trader.Strategy == EmptyStrategy.Instance && trader.Data == LoadedStockData.Empty)
                {
                    trader.SetData(data);
                    trader.SetTradeParams(defaults.Copy());
                    trader.SetIndicators(indicatorsFor(data), resolve);
                    trader.SetStrategy(createStrategy());
                }
                else if (!trader.HasIndicators && trader.Data.Bars.Count > 0)
                {
                    trader.SetIndicators(indicatorsFor(trader.Data), resolve);
                }

                _logger.WriteDetail($"[TraderManager] Configure | Trader=#{trader.Id} | Strategy={trader.Strategy.GetType().Name} | Bars={trader.Data.Bars.Count} | Group={trader.TradeParams.MarketGroup} | Market={trader.TradeParams.MarketType} | Unit={trader.TradeParams.Unit} | UnitCount={trader.TradeParams.UnitCount} | Multiplier={trader.TradeParams.ContractMultiplier} | Quantity={trader.TradeParams.Quantity} | ExecutionMode={trader.TradeParams.ExecutionMode}");
            }
        }
        catch
        {
            Terminate();
            throw;
        }
    }

    // Önceki menü koşumlarının kayıtlarını gruba dahil etme.
    internal void ConfigureGroup(MultipleTrader group, AlgoTrader engine)
    {
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_running)
                throw new InvalidOperationException("Traders are already running.");
            _activeTraders = [group];
            _running = true;
        }

        try
        {
            group.Configure(engine);
        }
        catch
        {
            Terminate();
            throw;
        }
    }

    internal void Reset()
    {
        _logger.WriteDetail($"[TraderManager] Reset | Traders={_activeTraders.Length}");
        foreach (var trader in _activeTraders)
            trader.Reset();
    }

    internal void Init()
    {
        _logger.WriteDetail($"[TraderManager] Init | Traders={_activeTraders.Length}");
        foreach (var trader in _activeTraders)
        {
            _startedCount++;
            //Aykut Boorkmark 090 - Tüm atamalar tamamlandı. Sıradaki trader için Init çağır.
            trader.Init();
        }
    }

    //Aykut Boorkmark 099 - Aynı indeks için kayıtlı trader grubunu dolaş.
    internal void Run(int barIndex, bool isFirstBar, bool isLastBar)
    {
        foreach (var trader in _activeTraders)
        {
            try
            {
                //Aykut Boorkmark 100 - Sıradaki trader'a bar indeksini ve ilk/son bar bilgisini ver.
                trader.Run(barIndex, isFirstBar, isLastBar);
            }
            catch (Exception ex)
            {
                _logger.WriteError($"{trader.GetType().Name} #{trader.Id} | Strategy={trader.Strategy.GetType().Name} | Run({barIndex}) | {ex.Message}");
                throw;
            }
        }
    }

    //Aykut Boorkmark 109 - Başlatılan trader'ları sırayla kapat.
    internal void Terminate()
    {
        List<Exception> errors = [];
        for (int i = 0; i < _startedCount; i++)
        {
            var trader = _activeTraders[i];
            try
            {
                //Aykut Boorkmark 110 - İlgili trader'ın Terminate metodunu çağır.
                trader.Terminate();
            }
            catch (Exception ex)
            {
                _logger.WriteError($"{trader.GetType().Name} #{trader.Id} | Terminate | {ex.Message}");
                errors.Add(ex);
            }
        }

        //Aykut Boorkmark 114 - Init tamamlanmasa da tüm grubun veri ve strateji bağlantılarını bırak.
        foreach (var trader in _activeTraders)
            trader.ReleaseRunData();

        lock (_lock)
        {
            _activeTraders = [];
            _startedCount = 0;
            _running = false;
        }

        if (errors.Count > 0)
            throw new AggregateException("Trader termination failed.", errors);
    }

    //Aykut Boorkmark 075 - Trader nesnesini yönetici listesine ekle.
    public bool Add(Trader trader)
    {
        ArgumentNullException.ThrowIfNull(trader);

        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_traders.Any(existing => existing.Id == trader.Id))
                return false;

            _traders.Add(trader);
            return true;
        }
    }

    public bool Remove(Trader trader)
    {
        ArgumentNullException.ThrowIfNull(trader);

        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _traders.Remove(trader);
        }
    }

    public IReadOnlyList<Trader> GetTraders()
    {
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _traders.ToArray();
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            _traders.Clear();
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed)
                return;

            _disposed = true;
            _traders.Clear();
        }
    }
}
