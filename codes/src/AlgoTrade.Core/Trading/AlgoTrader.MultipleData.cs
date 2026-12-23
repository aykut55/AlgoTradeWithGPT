using AlgoTrade.Core.Data;

namespace AlgoTrade.Core.Trading;

public partial class AlgoTrader
{
    public void SelectDefaultPeriod(ReadMultipleDataSettings settings)
    {
        if (settings.DefaultSymbol.Length > 0 && settings.DefaultPeriod.Length > 0)
        {
            var data = GetData(settings.DefaultSymbol, settings.DefaultPeriod);
            SetData(data);
        }
    }

    public (int Loaded, int Skipped, int Failed) LoadMultipleData(IReadOnlyList<FileInfo> files)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var settings = Settings.ReadData.ReadMultipleData;
        var previousSettings = _lastSingleSettings;
        var previousData = GetData();
        SetData(LoadedStockData.Empty);

        int loaded = 0, skipped = 0, failed = 0;
        foreach (var file in files)
        {
            var current = settings.ForFile(file.FullName);
            try
            {
                LoadedStockData data;
                if (previousSettings != null && current == previousSettings)
                    data = previousData;
                else
                    data = ReadSeries(current);

                if (data.Bars.Count == 0)
                {
                    skipped++;
                    continue;
                }

                if (!MatchesFile(data.Metadata, file))
                    throw new InvalidDataException($"CSV symbol or period does not match {file.FullName}.");

                SetData(data);
                loaded++;
                _logger.WriteLine($"{SymbolName} | {SymbolPeriod} | {Bars.Count} bars");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                _logger.WriteError($"Could not read {file.FullName}", ex);
                failed++;
            }
        }

        if (settings.DefaultPeriod != "" && HasData(settings.DefaultSymbol, settings.DefaultPeriod))
            SelectDefaultPeriod(settings);

        _logger.WriteLine($"CSV files: {loaded} loaded, {skipped} skipped, {failed} failed.");
        return (loaded, skipped, failed);
    }

    public (int Loaded, int Skipped, int Failed) LoadAllSymbols()
    {
        ScanInputFiles(Settings.DataDirectories["CsvFilesDir"]);
        int loaded = 0, skipped = 0, failed = 0;
        SetData(LoadedStockData.Empty);

        foreach (var file in InputFiles)
        {
            if (!file.Extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
                continue;

            try
            {
                SetData(LoadedStockData.Empty);
                var data = ReadSeries(Settings.ReadData.ReadMultipleData.ForFile(file.FullName));
                if (data.Bars.Count == 0)
                {
                    skipped++;
                    continue;
                }

                SetData(data);
                loaded++;
                _logger.WriteLine($"{SymbolName} | {SymbolPeriod} | {Bars.Count} bars");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                _logger.WriteError($"Could not read {file.FullName}", ex);
                failed++;
            }
        }

        _logger.WriteLine($"CSV files: {loaded} loaded, {skipped} skipped, {failed} failed.");
        return (loaded, skipped, failed);
    }

    private LoadedStockData ReadSeries(ReadDataSettings settings)
    {
        var reader = _reader.Value;
        ReadStockData(reader, settings);
        if (!reader.IsDataReady || string.IsNullOrWhiteSpace(reader.GetMetaData().GetValueOrDefault("GrafikSembol")))
            return LoadedStockData.Empty;

        return ShareData(reader);
    }

    public static bool MatchesFile(IReadOnlyDictionary<string, string> metadata, FileInfo file)
    {
        var symbol = metadata.GetValueOrDefault("GrafikSembol", "");
        var period = metadata.GetValueOrDefault("GrafikPeriyot", "");
        var folder = file.Directory!.Name;
        var expectedSymbol = Path.GetFileNameWithoutExtension(file.Name);
        var shortName = symbol[(symbol.IndexOf('\'') + 1)..];
        return shortName.Equals(expectedSymbol, StringComparison.OrdinalIgnoreCase) &&
            StockPeriod.Normalize(period) == StockPeriod.Normalize(folder);
    }
}
