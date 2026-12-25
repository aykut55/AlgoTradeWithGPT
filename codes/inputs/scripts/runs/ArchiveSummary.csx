// Chart ve ReportViewer için. ScriptConfig.ArchiveFile üzerinden seçilir.
var bars = Archive.Data.Bars;
var symbol = Archive.Data.Metadata["GrafikSembol"];
var period = Archive.Data.Metadata["GrafikPeriyot"];
var last = Archive.Lists.LastBarIndex;
Token.ThrowIfCancellationRequested();
return $"{symbol} | {period} | {Archive.Lists.StrategyName}\n" +
       $"{bars.Count:N0} bar | {bars[0].DateTime:yyyy-MM-dd HH:mm} – {bars[^1].DateTime:yyyy-MM-dd HH:mm}\n" +
       $"Net getiri: {Archive.Lists.NetReturnAmountList[last]:N2} | Komisyon: {Archive.Lists.TotalCommissionAmountList[last]:N2}";
