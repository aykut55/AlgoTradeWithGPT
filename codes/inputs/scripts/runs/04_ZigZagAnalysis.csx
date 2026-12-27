using AlgoTrade.Core.Trading.Analysis;
using AlgoTrade.Core.Logging;

void WriteZigZag(string message)
{
    Log(message);
    LogManager.LogRaw(message, LogSinks.Log | LogSinks.Debug);
}

var settings = ZigZagAnalysis.Load(Run.Home);
var data = Run.ReadData();
ZigZagSummary summary = null;
if (!RunStop.Check())
{
    WriteZigZag($"[ZigZag] {data.Symbol} / {data.Period} | Bars={data.Bars} Profiles={settings.DeviationPercents.Length}");
    summary = ZigZagAnalysis.Export(Run.Engine, Run.Home, settings, WriteZigZag, Token, Run.ZigZagChart);
}
return summary;
