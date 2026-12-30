using AlgoTrade.Core.Data;
using AlgoTrade.Core.Trading.Strategies;
using System.Globalization;
using System.Text;

namespace AlgoTrade.Core.Trading.Traders;

// Her bar için dört bayt. OHLC zamanlarını zaten tutulan seriden oku.
internal sealed class SignalWriter(LoadedStockData data, bool full)
{
    private readonly record struct Row(byte Raw, byte Strategy, byte Last, byte Applied);
    private readonly Row[] rows = new Row[data.Bars.Count];

    public void Capture(SingleTrader trader)
    {
        rows[trader.CurrentBarIndex] = new Row((byte)trader.RawStrategySignal, (byte)trader.StrategySignal,
            (byte)trader.LastSignal, (byte)trader.AppliedCommand);
    }

    public void Save(string directory)
    {
        string symbol = data.Metadata.GetValueOrDefault("GrafikSembol", "");
        string period = data.Metadata.GetValueOrDefault("GrafikPeriyot", "");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "Signals.csv");
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var writer = new StreamWriter(temp, false, new UTF8Encoding(false), 65536) { NewLine = "\r\n" })
            {
                writer.WriteLine("Date;Time;Symbol;Period;RawStrategySignal;StrategySignal;LastSignal;AppliedCommand");
                for (int i = 0; i < rows.Length; i++)
                {
                    if (RunStop.AtBoundary(i)) throw new OperationCanceledException();
                    var row = rows[i];
                    if (full || row != default)
                    {
                        string time = data.Bars[i].DateTime.ToString("yyyy.MM.dd;HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture);
                        writer.WriteLine($"{time};{symbol};{period};{(TradeSignals)row.Raw};{(TradeSignals)row.Strategy};{(TradeSignals)row.Last};{(TradeSignals)row.Applied}");
                    }
                }
            }
            File.Move(temp, path, true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
