using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.ReportViewer;

internal static class ReturnCurves
{
    private sealed class Range(double initial)
    {
        private double minimum = initial, maximum = initial;
        private int lowIndex = -1, highIndex = -1;

        public void Update(double value, int index)
        {
            if (value < minimum)
            {
                minimum = value;
                lowIndex = index;
            }
            if (value > maximum)
            {
                maximum = value;
                highIndex = index;
            }
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(minimum);
            writer.Write(maximum);
            writer.Write((double)lowIndex);
            writer.Write((double)highIndex);
        }
    }

    // Arşiv bir kez açılır. İki hesap aynı salt okunur barları kullanır.
    internal sealed record Details(Task<byte[]> Curves, Task<System.Text.Json.JsonElement> Risk, Task<Core.Data.LoadedStockData> Prices);

    public static Details Start(string path)
    {
        var archive = Task.Run(() => SingleTraderBinary.LoadBinary(path));
        return new Details(Task.Run(async () => Build(await archive)),
                Task.Run(async () => (await archive).GetRiskSummary()),
                Task.Run(async () => (await archive).Data));
    }

    private static byte[] Build(SavedRun saved)
    {
        var lists = saved.Lists;
        // MaxDD, dört serinin sınırları ve dip/zirve indeksleri, açık pozisyon K/Z uçları ve işlem sayaçları.
        const int headerSize = 4 + 4 * 4 + 4 + 8;
        // Sonra başlangıç sermayesi ve bar başına zaman, dört strateji getirisi ve al ve tut yüzdesi gelir.
        double firstOpen = saved.Data.Bars[lists.FirstBarIndex].Open;
        double grossDrawdown = 0, troughIndex = -1;
        double netPeak = lists.InitialCapital, netDrawdown = 0, netLoss = 0, grossLoss = 0;
        var netBalance = new Range(lists.InitialCapital);
        var grossBalance = new Range(lists.InitialCapital);
        var netEquity = new Range(lists.InitialCapital);
        var grossEquity = new Range(lists.InitialCapital);
        int takeProfit = 0, stopLoss = 0;
        double netWin = 0, netWorst = 0, grossWin = 0, grossWorst = 0;
        byte[] bytes = new byte[checked((headerSize + 1 + 6 * lists.BarCount) * sizeof(double))];
        using var writer = new BinaryWriter(new MemoryStream(bytes));
        writer.BaseStream.Position = headerSize * sizeof(double);
        writer.Write(lists.InitialCapital);
        for (int i = lists.FirstBarIndex; i <= lists.LastBarIndex; i++)
        {
            int index = i - lists.FirstBarIndex;
            double capital = lists.InitialCapital;
            double grossReturn = lists.GrossReturnAmountList[i];
            double netReturn = grossReturn - lists.TotalCommissionAmountList[i];
            double equity = capital + netReturn;
            if (lists.TakeProfitList[i])
                takeProfit++;
            if (lists.StopLossList[i])
                stopLoss++;
            netBalance.Update(lists.NetBalanceAmountList[i], index);
            grossBalance.Update(lists.GrossBalanceAmountList[i], index);
            netEquity.Update(equity, index);
            grossEquity.Update(capital + grossReturn, index);
            double netOpen = lists.NetUnrealizedProfitAmountList[i];
            double grossOpen = lists.GrossUnrealizedProfitAmountList[i];
            netWin = Math.Max(netWin, netOpen);
            netWorst = Math.Min(netWorst, netOpen);
            grossWin = Math.Max(grossWin, grossOpen);
            grossWorst = Math.Min(grossWorst, grossOpen);

            // Kayıp tutarı en yüksek yüzdesel düşüşün barına aittir.
            netPeak = Math.Max(netPeak, equity);
            double netDrop = netPeak > 0 ? 100 * (netPeak - equity) / netPeak : 0;
            if (netDrop > netDrawdown)
            {
                netDrawdown = netDrop;
                netLoss = netPeak - equity;
            }
            double drop = lists.GrossDrawdownPercentList[i];
            if (drop > grossDrawdown)
            {
                grossDrawdown = drop;
                grossLoss = lists.GrossDrawdownAmountList[i];
                troughIndex = i - lists.FirstBarIndex;
            }
            var bar = saved.Data.Bars[i];
            var time = bar.DateTime;
            writer.Write((double)((time.Ticks - DateTime.UnixEpoch.Ticks) / TimeSpan.TicksPerSecond));
            writer.Write(capital == 0 ? 0 : 100 * netReturn / capital);
            writer.Write(netReturn);
            writer.Write(capital == 0 ? 0 : 100 * grossReturn / capital);
            writer.Write(grossReturn);
            writer.Write(firstOpen > 0 ? 100 * (bar.Close - firstOpen) / firstOpen : double.NaN);
        }
        writer.BaseStream.Position = 0;
        writer.Write(grossDrawdown);
        writer.Write(troughIndex);
        writer.Write(netLoss);
        writer.Write(grossLoss);
        netEquity.Write(writer);
        grossEquity.Write(writer);
        netBalance.Write(writer);
        grossBalance.Write(writer);
        writer.Write(netWin);
        writer.Write(grossWin);
        writer.Write(netWorst);
        writer.Write(grossWorst);
        int last = lists.LastBarIndex;
        writer.Write((double)lists.TradeCountList[last]);
        writer.Write((double)lists.BuyCountList[last]);
        writer.Write((double)lists.SellCountList[last]);
        writer.Write((double)lists.FlatCountList[last]);
        writer.Write((double)lists.SkipCountList[last]);
        writer.Write((double)takeProfit);
        writer.Write((double)stopLoss);
        writer.Write((double)lists.CommissionTradeCountList[last]);
        return bytes;
    }
}
