using AlgoTrade.Core.Data;
using Reader = AlgoTrade.Core.StockDataReader.StockDataReader;
using FilterMode = AlgoTrade.Core.StockDataReader.StockDataReader.FilterMode;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    //Aykut Boorkmark 045 - Okuyucuyu ve dosya yolunu hazırla.
    private void ReadStockData(Reader reader, ReadDataSettings settings, bool addHeadTailInfo = false)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (reader is TraderDataReader internalReader)
            internalReader.DetachBars();

        var filePath = settings.StockDataFile;
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Stock data file does not exist.", filePath);

        _logger.WriteLine();
        _logger.WriteLine($"Reading Meta Data from   : {filePath}");

        reader.ReStartTimer();
        //Aykut Boorkmark 046 - Önce CSV üst bilgisini oku.
        reader.ReadMetaData(filePath);
        reader.StopTimer();
        PrintElapsed(reader.GetElapsedTimeMsec());

        if (!reader.IsMetaDataRead)
            return;

        _logger.WriteLine();
        _logger.WriteLine($"Loading data from        : {filePath}");

        reader.ReStartTimer();
        var dt1 = settings.Mode == FilterMode.BeforeDateTime ? settings.Dt2 ?? settings.Dt1 : settings.Dt1;
        //Aykut Boorkmark 050 - Seçilen filtre ile barları oku.
        reader.ReadDataFast(filePath, settings.Mode, settings.N1, settings.N2, dt1, settings.Dt2, settings.P1, settings.P2, RunStop.Check);
        reader.StopTimer();
        PrintElapsed(reader.GetElapsedTimeMsec());

        _logger.WriteLine();
        _logger.WriteLine($"{"\tData count".PadRight(17)} : {reader.GetDataCount()}");
        _logger.WriteLine();

        if (addHeadTailInfo && reader.IsDataReady)
        {
            _logger.WriteLine(reader.Head());
            _logger.WriteLine();
            _logger.WriteLine(reader.Tail());
        }
    }

    //Aykut Boorkmark 062 - Bar listesini ve üst bilgiyi LoadedStockData içinde birleştir.
    private static LoadedStockData ShareData(StockDataReader.StockDataReader reader) =>
        new(reader.GetData(), reader.GetMetaData());

    private void PrintElapsed(long milliseconds)
    {
        _logger.Write("is completed in ");
        _logger.Write($"{milliseconds}", AlgoTrade.Core.Logging.ConsoleOutput.Colors.Success);
        _logger.WriteLine(" ms.");
    }
}
