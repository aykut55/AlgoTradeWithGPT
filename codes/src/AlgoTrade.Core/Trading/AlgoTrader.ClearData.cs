using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    public void ClearActiveData()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        LoadedData = LoadedStockData.Empty;
        _lastSingleSettings = null;
    }

    public void ClearData(string symbol, string period)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_symbols.TryGetValue(symbol, out var periods))
            return;

        if (!periods.Remove(StockPeriod.Normalize(period), out var data))
            return;

        ReleaseSeries(data);
        if (periods.Count == 0)
            RemoveSymbolNames(periods);
    }

    public void ClearData(string symbol)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_symbols.TryGetValue(symbol, out var periods))
            return;

        foreach (var data in periods.Values)
            ReleaseSeries(data);

        RemoveSymbolNames(periods);
    }

    //Aykut Boorkmark 034 - Aktif seri ve sembol kayıtlarını bırak.
    public void ClearAllData()
    {
        ClearActiveData();
        ClearIndicators();
        _symbols.Clear();

        if (_reader.IsValueCreated)
            ResetReader();
    }

    private void ReleaseSeries(LoadedStockData data)
    {
        ReleaseIndicators(data);
        if (ReferenceEquals(LoadedData, data))
            ClearActiveData();

        if (_reader.IsValueCreated && data.SharesBars(_reader.Value.GetData()))
            ResetReader();
    }

    private void ReleaseIndicators(LoadedStockData data)
    {
        lock (_lifecycleLock)
        {
            if (_indicators.Remove(data, out var manager))
                manager.Dispose();
        }
    }

    private void ClearIndicators()
    {
        lock (_lifecycleLock)
        {
            foreach (var manager in _indicators.Values)
                manager.Dispose();
            _indicators.Clear();
        }
    }

    private void ResetReader()
    {
        // Önce paylaşılan listeyi ayır. Clear başka bir tüketicinin barlarını silmesin.
        _reader.Value.DetachBars();
        _reader.Value.Clear();
    }

    private void RemoveSymbolNames(Dictionary<string, LoadedStockData> periods)
    {
        // Kısa ad ve piyasa önekli ad aynı periyot sözlüğünü gösterir.
        var names = _symbols.Where(pair => ReferenceEquals(pair.Value, periods))
                            .Select(pair => pair.Key)
                            .ToArray();

        foreach (var name in names)
            _symbols.Remove(name);
    }
}
