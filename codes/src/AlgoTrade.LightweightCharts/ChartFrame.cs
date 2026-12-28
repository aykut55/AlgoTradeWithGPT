using AlgoTrade.Core;
using AlgoTrade.Core.Trading.Traders;
using Microsoft.AspNetCore.Http;
using System.Runtime.InteropServices;

namespace AlgoTrade.LightweightCharts;

public sealed record ChildSignal(string Id, string Name, sbyte[] Values, sbyte[] Positions)
{
    public static ChildSignal[] FromGroup(MultipleTrader group) =>
        group.Results.Select((result, i) =>
            new ChildSignal(result.Id, result.Name, group.Children[i].SignalsList.ToArray(), group.Children[i].Lists.PositionsList.ToArray())).ToArray();
}

internal static class ChartFrame
{
    // Her istekte tek bir sabit boyutlu tampon kullanılır.
    //Aykut Boorkmark 130 - Bar sütunlarını HTTP yanıtına yaz.
#nullable disable
    public static async Task WriteAsync(HttpContext context, IReadOnlyList<StockData> bars, int precision, TraderLists lists, bool analysisOnly = false,
        IReadOnlyList<ChildSignal> childSignals = null)
#nullable restore
    {
        if (!BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException();

        var response = context.Response;
        response.ContentType = "application/octet-stream";
        var indicators = lists == null ? Array.Empty<double[]>() :
            lists.PlotIndicators.Values.Concat(lists.PlotSeries.Select(plot => plot.Values)).ToArray();
        const int barColumns = 7;
        childSignals ??= [];
        if (childSignals.Any(child => child.Values.Length != bars.Count || child.Positions.Length != bars.Count || lists == null))
            throw new InvalidDataException("Child sinyalleri ana grafikle eşleşmiyor.");

        int childStart = 11 + indicators.Length;
        int columns = barColumns + (lists == null ? 0 : childStart + 2 * childSignals.Count);
        int firstColumn = analysisOnly ? barColumns : 0;
        response.Headers["X-Columns"] = (columns - firstColumn).ToString();
        if (lists != null)
            response.Headers["X-Initial-Capital"] = lists.InitialCapital.ToString(System.Globalization.CultureInfo.InvariantCulture);
        response.Headers["X-Precision"] = precision.ToString();
        response.ContentLength = (long)(columns - firstColumn) * bars.Count * sizeof(double);

        var buffer = new byte[65536];
        for (int column = firstColumn; column < columns; column++)
        {
            int offset = 0;
            for (int i = 0; i < bars.Count; i++)
            {
                var bar = bars[i];
                double value;
                switch (column)
                {
                    case 0:
                        // Borsa saatini yerel saat dilimine dönüştürmeden aktar.
                        value = (bar.DateTime.Ticks - DateTime.UnixEpoch.Ticks) / (double)TimeSpan.TicksPerMinute;
                        break;
                    case 1: value = bar.Open * 100; break;
                    case 2: value = bar.High * 100; break;
                    case 3: value = bar.Low * 100; break;
                    case 4: value = bar.Close * 100; break;
                    case 5: value = bar.Size; break;
                    case 6: value = bar.Volume; break;
                    default:
                        if (lists == null)
                            throw new InvalidOperationException("Missing trader results.");

                        value = (column - barColumns) switch
                        {
                            0 => lists.PositionsList[i],
                            1 => lists.SignalsList[i],
                            2 => lists.GrossUnrealizedProfitAmountList[i],
                            3 => lists.GrossUnrealizedProfitPercentList[i],
                            4 => lists.NetReturnAmountList[i],
                            5 => lists.NetReturnAmountPercentList[i],
                            6 => lists.GrossReturnAmountList[i],
                            7 => lists.GrossReturnAmountPercentList[i],
                            8 => lists.TotalCommissionAmountList[i],
                            9 => lists.GrossRealizedProfitAmountList[i],
                            10 => lists.GrossRealizedProfitPercentList[i],
                            int index when index >= childStart + childSignals.Count =>
                                childSignals[index - childStart - childSignals.Count].Positions[i],
                            int index when index >= childStart => childSignals[index - childStart].Values[i],
                            _ => indicators[column - barColumns - 11][i]
                        };
                        break;
                }

                MemoryMarshal.Write(buffer.AsSpan(offset), in value);
                offset += sizeof(double);
                if (offset == buffer.Length || i == bars.Count - 1)
                {
                    await response.Body.WriteAsync(buffer.AsMemory(0, offset), context.RequestAborted);
                    offset = 0;
                }
            }
        }
    }
}
