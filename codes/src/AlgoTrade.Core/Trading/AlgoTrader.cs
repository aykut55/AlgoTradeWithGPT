using AlgoTrade.Core.Timer;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Configuration;
using AlgoTrade.Core.Logging;
using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader : IDisposable
{
    private readonly TimeManager _timer = TimeManager.GetInstance();
    private readonly LogManager _logger = LogManager.GetInstance();
    private readonly Dictionary<string, Dictionary<string, LoadedStockData>> _symbols = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _lifecycleLock = new();
    private int _barCount;
    private enum RunState { Idle, Configuring, Configured, Resetting, Initializing, Ready, Running, Finished, Terminating }
    private RunState _state;
    private bool _disposed;
#nullable disable
    private readonly AppConfig _appConfig;
    private ReadDataSettings _lastSingleSettings = null;
#nullable restore

    public AppSettings Settings
    {
        get
        {
            if (_appConfig == null)
                throw new InvalidOperationException("Create AlgoTrader with AppConfig before loading data.");

            return _appConfig.AppSettings;
        }
    }

    //Aykut Boorkmark 014 - Her AlgoTrader için strateji ve trader yöneticilerini oluştur.
    public StrategyManager StrategyManager { get; } = new();
    public TraderManager TraderManager { get; } = new();
    public DataDirectoryScanner Data { get; } = new();
    public LoadedStockData LoadedData { get; private set; } = LoadedStockData.Empty;
    public bool IsDataReady => Bars.Count > 0;
    public IReadOnlyList<StockData> Bars => LoadedData.Bars;
    public IReadOnlyDictionary<string, string> Metadata => LoadedData.Metadata;
    public string SymbolName => Metadata.GetValueOrDefault("GrafikSembol", "N/A");
    public string SymbolPeriod => Metadata.GetValueOrDefault("GrafikPeriyot", "N/A");
    public IReadOnlyList<FileInfo> InputFiles => Data.FilesByDirectory.GetValueOrDefault("CsvFilesDir") ?? [];
    public IReadOnlyList<FileInfo> ConfigFiles => Data.FilesByDirectory.GetValueOrDefault("ConfigDir") ?? [];

    //Aykut Boorkmark 015 - Parametresiz kurucu önce çalışır.
    public AlgoTrader()
    {
        _logger.WriteLine("AlgoTrader created.");
    }

    public AlgoTrader(AppConfig appConfig) : this()
    {
        ArgumentNullException.ThrowIfNull(appConfig);
        //Aykut Boorkmark 016 - Ayarları sakla ve Main metoduna dön.
        _appConfig = appConfig;
    }

    public void Configure()
    {
        Configure((data, createStrategy) => { });
    }

    //Aykut Boorkmark 077 - Aktif seriyi al.
    public void Configure(Action<LoadedStockData, Func<IStrategy>> configureTraders)
    {
        ArgumentNullException.ThrowIfNull(configureTraders);
        var data = GetData();
        //Aykut Boorkmark 078 - Önceki koşumun bittiğini doğrula.
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_state != RunState.Idle)
                throw new InvalidOperationException("Terminate the previous run before calling Configure().");
            if (data.Bars.Count == 0)
                throw new InvalidOperationException("Read data before initializing traders.");

            //Aykut Boorkmark 079 - Yapılandırmayı başlat.
            _state = RunState.Configuring;
        }

        try
        {
            _logger.WriteLine($"[AlgoTrader] Configure | Symbol={SymbolName} | Period={SymbolPeriod} | Bars={data.Bars.Count}");
            string scriptPath = "";
            System.Text.Json.JsonElement args = default;
            if (_appConfig != null)
            {
                var profile = Settings.ForSymbol(SymbolName);
                scriptPath = profile.StrategyFile;
                args = profile.StrategyArgs;
                _logger.WriteLine($"[Profiles] Symbol={SymbolName} | Market={profile.MarketId} | Strategy={profile.StrategyId} | Chart={profile.ChartId}");
            }
            //Aykut Boorkmark 080 - Seçili script için strateji üretim fonksiyonunu al.
            var createStrategy = StrategyManager.Load(scriptPath, args);
            //Aykut Boorkmark 085 - Veriyi ve strateji üretim fonksiyonunu aktar.
            var defaults = _appConfig == null ? new TradeParams() : Settings.CreateTradeParams(SymbolName);
            TraderManager.Configure(data, defaults, createStrategy, configureTraders);
            lock (_lifecycleLock)
            {
                _barCount = data.Bars.Count;
                _state = RunState.Configured;
            }
        }
        catch
        {
            lock (_lifecycleLock)
                _state = RunState.Idle;
            throw;
        }
    }

    public void Reset()
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_state != RunState.Configured)
                throw new InvalidOperationException("Call Reset() after Configure() and before Init().");

            _state = RunState.Resetting;
        }

        try
        {
            TraderManager.Reset();
        }
        finally
        {
            lock (_lifecycleLock)
                _state = RunState.Configured;
        }
    }

    public void Init()
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_state != RunState.Configured)
                throw new InvalidOperationException("Call Configure() before Init().");

            _state = RunState.Initializing;
        }

        try
        {
            TraderManager.Init();
            //Aykut Boorkmark 094 - Tüm trader'lar hazır. Program.RunTraders metoduna dön.
            lock (_lifecycleLock)
                _state = RunState.Ready;
        }
        catch
        {
            lock (_lifecycleLock)
                _state = RunState.Finished;

            Terminate();
            throw;
        }
    }

    //Aykut Boorkmark 096 - AlgoTrader.Run içinde koşum durumunu kontrol et.
    public void Run(CancellationToken cancellationToken = default)
    {
        Run(0, _barCount - 1, cancellationToken);
    }

    public void Run(int startBarIndex, int endBarIndex, CancellationToken cancellationToken = default)
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_state != RunState.Ready)
                throw new InvalidOperationException("Call Init() before each run.");

            ArgumentOutOfRangeException.ThrowIfNegative(startBarIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(startBarIndex, _barCount);
            ArgumentOutOfRangeException.ThrowIfLessThan(endBarIndex, startBarIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(endBarIndex, _barCount);

            _state = RunState.Running;
        }

        string timerId = $"AlgoTrader.Run.{Guid.NewGuid():N}";
        string result = "Failed";
        int totalBars = endBarIndex - startBarIndex + 1;
        int processed = 0;
        try
        {
            _logger.WriteLine($"[AlgoTrader] Run started | {DateTime.Now:yyyy.MM.dd HH:mm:ss.fff}");
            _timer.StartTimer(timerId);

            _logger.WriteLine($"[AlgoTrader] Bar scanning started | Bars={totalBars} | First={startBarIndex} | Last={endBarIndex}");
            //Aykut Boorkmark 097 - Her bar için aynı akışı tekrarla.
            for (int i = startBarIndex; i <= endBarIndex; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                //Aykut Boorkmark 098 - İlk ve son barı belirleyip yöneticiye ilet.
                bool isFirstBar = i == startBarIndex;
                bool isLastBar = i == endBarIndex;
                TraderManager.Run(i, isFirstBar, isLastBar);
                processed++;
            }

            _logger.WriteLine($"[AlgoTrader] Bar scanning completed | Bars={processed}");
            result = "Completed";
        }
        catch (OperationCanceledException)
        {
            result = "Cancelled";
            throw;
        }
        finally
        {
            lock (_lifecycleLock)
                _state = RunState.Finished;

            _timer.StopTimer(timerId);
            long elapsedMs = _timer.GetElapsedTime(timerId);
            _timer.RemoveTimer(timerId);
            _logger.WriteLine($"[AlgoTrader] Run {result} | Bars={processed}/{totalBars} | Elapsed={elapsedMs} ms");
        }
    }

    //Aykut Boorkmark 107 - AlgoTrader kapanış durumunu kontrol eder.
    public void Terminate()
    {
        lock (_lifecycleLock)
        {
            if (_state == RunState.Idle)
                return;
            if (_state is not (RunState.Configured or RunState.Ready or RunState.Finished))
                throw new InvalidOperationException("Wait for Configure, Init or Run to finish before terminating.");

            _state = RunState.Terminating;
        }

        try
        {
            //Aykut Boorkmark 108 - Yönetici üzerinden trader grubunu sonlandır.
            TraderManager.Terminate();
            _logger.WriteLine("[AlgoTrader] Terminate completed.");
        }
        finally
        {
            lock (_lifecycleLock)
                _state = RunState.Idle;
        }
    }

    //Aykut Boorkmark 064 - Aktif seri ile sembol ve periyot dizinini güncelle.
    public void SetData(LoadedStockData data)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(data);
        _lastSingleSettings = null;
        LoadedData = data;
        if (data.Bars.Count == 0)
        {
            _symbols.Clear();
            return;
        }

        if (!data.Metadata.TryGetValue("GrafikSembol", out var symbol) ||
            !data.Metadata.TryGetValue("GrafikPeriyot", out var period))
            return;

        var shortName = symbol[(symbol.IndexOf('\'') + 1)..];
        if (!_symbols.TryGetValue(shortName, out var periods))
        {
            periods = new Dictionary<string, LoadedStockData>(StringComparer.OrdinalIgnoreCase);
            _symbols.Add(shortName, periods);
        }

        _symbols[symbol] = periods;
        periods[StockPeriod.Normalize(period)] = data;
    }

    public LoadedStockData GetData() => LoadedData;

    public bool HasData(string symbol, params string[] periods)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return _symbols.TryGetValue(symbol, out var loaded) &&
            periods.All(period => loaded.ContainsKey(StockPeriod.Normalize(period)));
    }

    public LoadedStockData GetData(string symbol, string period)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_symbols.TryGetValue(symbol, out var loaded) &&
            loaded.TryGetValue(StockPeriod.Normalize(period), out var data))
            return data;

        throw new KeyNotFoundException($"No loaded data for {symbol} / {period}.");
    }

    //Aykut Boorkmark 135 - Trader yöneticisini ve okuyucuyu kapat.
    public void Dispose()
    {
        if (_disposed)
            return;

        Terminate();
        _disposed = true;
        TraderManager.Dispose();
        if (_reader.IsValueCreated)
        {
            _reader.Value.DetachBars();
            _reader.Value.Dispose();
        }
        _lastSingleSettings = null;
        _symbols.Clear();
        LoadedData = LoadedStockData.Empty;
        _logger.WriteLine("AlgoTrader disposed.");
    }
}
