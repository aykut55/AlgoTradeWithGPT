using AlgoTrade.Core;
using Microsoft.AspNetCore.Http;
using System.Runtime.InteropServices;

namespace AlgoTrade.LightweightCharts;

internal static class ChartFrame
{
    // 15'in sütun sırası ve ölçekleri korunur. Her istekte tek bir sabit boyutlu tampon kullanılır.
    //Aykut Boorkmark 130 - Bar sütunlarını HTTP yanıtına yaz.
    public static async Task WriteAsync(HttpContext context, IReadOnlyList<StockData> bars, int precision)
    {
        if (!BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException();

        var response = context.Response;
        response.ContentType = "application/octet-stream";
        response.Headers["X-Columns"] = "10";
        response.Headers["X-Precision"] = precision.ToString();
        response.ContentLength = 10L * bars.Count * sizeof(double);

        var buffer = new byte[65536];
        for (int column = 0; column < 10; column++)
        {
            double ema = bars[0].Close, gain = 0, loss = 0;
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
                    case 6:
                    case 7:
                        ema += (bar.Close - ema) * 2 / (column == 6 ? 21 : 51);
                        value = ema * 10000;
                        break;
                    case 8:
                        double delta = i == 0 ? 0 : bar.Close - bars[i - 1].Close;
                        double alpha = i == 1 ? 1 : 1.0 / 14;
                        gain += alpha * (Math.Max(delta, 0) - gain);
                        loss += alpha * (Math.Max(-delta, 0) - loss);
                        value = i < 14 ? -100 : gain + loss == 0 ? 5000 : 10000 * gain / (gain + loss);
                        break;
                    default: value = bar.Volume; break;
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
