using AlgoTrade.Core.Trading.Analysis;
using System.Text;

namespace AlgoTrade.LightweightCharts;

internal sealed record ZigZagQualityRequest(double[] Profiles, ZigZagQualitySettings Quality);

// Grafik taşıma biçimi ZZB arşivinden bağımsızdır. Bir profil başlığı ve ardından sadece eşleşen olaylar.
internal static class ZigZagQualityFeed
{
    internal static MemoryStream Create(ZigZagChartData source, ZigZagQualityRequest request, CancellationToken token)
    {
        if (request.Profiles == null || request.Profiles.Length != source.Events.Length || request.Quality == null)
            throw new ArgumentException("Tüm profil eşikleri ve kalite ayarları gereklidir.");
        request.Quality.Validate(source.Events.Length);
        var chart = source.WithProfiles(request.Profiles, token);
        var quality = new ZigZagQuality(chart, request.Quality, token);
        var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer, Encoding.UTF8, leaveOpen: true);
        writer.Write("ZZQ1"u8);
        writer.Write(chart.Events.Length);
        for (int k = 0; k < chart.Events.Length; k++)
        {
            int[] points = chart.Events[k];
            writer.Write(points.Length / 2);
            long position = buffer.Position;
            writer.Write(0);
            int accepted = 0;
            for (int j = 0; j < points.Length; j += 2)
            {
                if ((j & 4095) == 0) token.ThrowIfCancellationRequested();
                var metrics = quality.Measure(points, j, request.Profiles[k]);
                if (request.Quality.Accepts(metrics))
                {
                    accepted++;
                    writer.Write(points[j]);
                    writer.Write(points[j + 1]);
                    writer.Write(metrics.Consensus);
                    writer.Write((float)metrics.WeightedConsensusPct);
                    writer.Write((float)(metrics.PriceChangePct ?? double.NaN));
                    writer.Write(metrics.BarDistance ?? -1);
                    writer.Write((float)(metrics.Strength ?? double.NaN));
                    writer.Write((float)(metrics.MfePct ?? double.NaN));
                    writer.Write((float)(metrics.MaePct ?? double.NaN));
                }
            }
            buffer.Position = position;
            writer.Write(accepted);
            buffer.Position = buffer.Length;
        }
        buffer.Position = 0;
        return buffer;
    }
}
