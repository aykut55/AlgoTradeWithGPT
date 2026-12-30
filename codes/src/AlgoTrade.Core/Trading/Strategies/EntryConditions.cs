namespace AlgoTrade.Core.Trading.Strategies;

// İşlem yönü, filtre, pozisyon ve çıkış kararı içermez. Sadece ilgili bardaki ham koşuldur.
public static class EntryConditions
{
    public static bool TrendTurn(double previous, double current, bool buy) =>
        buy ? previous < 0 && current > 0 : previous > 0 && current < 0;

    // Simple: ana seri hızlı MA, referans yavaş MA. MOST: ana seri fiyat, referans MOST.
    public static bool Line(int i, bool buy, int mode, bool most, double low, double high,
        ReadOnlySpan<double> price, ReadOnlySpan<double> average, ReadOnlySpan<double> line,
        double band, int retest, int confirm, int slope)
    {
        static bool Beyond(double a, double b, bool up) => up ? a > b : a < b;
        static bool Cross(int k, ReadOnlySpan<double> a, ReadOnlySpan<double> b, bool up) =>
            k >= 1 && (up ? a[k - 1] <= b[k - 1] : a[k - 1] >= b[k - 1]) && Beyond(a[k], b[k], up);

        var main = most ? price : average;
        bool match = false;
        switch (mode)
        {
            case 0:
                match = Cross(i, main, line, buy);
                break;
            case 1:
                match = most ? Cross(i, average, line, buy) : Cross(i, price, average, buy);
                break;
            case 2:
                match = i >= 2 && (buy ? line[i - 1] <= line[i - 2] : line[i - 1] >= line[i - 2])
                    && Beyond(line[i], line[i - 1], buy);
                break;
            case 3:
                match = Beyond(main[i], line[i], buy);
                break;
            case 4:
                match = line[i] != 0 && Beyond((main[i] - line[i]) / line[i], buy ? band : -band, buy);
                break;
            case 5:
                if ((buy ? low <= line[i] : high >= line[i]) && Beyond(price[i], line[i], buy))
                    for (int k = Math.Max(1, i - retest); k < i && !match; k++)
                        match = Cross(k, main, line, buy);
                break;
            case 6:
                int start = i - confirm;
                match = Cross(start, main, line, buy);
                for (int k = start + 1; match && k <= i; k++)
                    match = Beyond(main[k], line[k], buy);
                break;
            case 7:
                match = i >= slope && Beyond(main[i], line[i], buy) && Beyond(average[i], average[i - slope], buy);
                break;
        }
        return match;
    }
}
