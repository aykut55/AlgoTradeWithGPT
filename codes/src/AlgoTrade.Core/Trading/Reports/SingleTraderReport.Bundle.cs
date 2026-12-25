using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Text;
using AlgoTrade.Core.Trading.Strategies;
using AlgoTrade.Core.Trading.Traders;

namespace AlgoTrade.Core.Trading.Reports;

internal sealed partial class SingleTraderReport
{
    private void SaveBundle()
    {
        var bars = Data.Bars;
        int count = bars.Count;
        var series = new Dictionary<string, IReadOnlyList<double>>
        {
            ["PnL"] = Lists.GrossUnrealizedProfitAmountList,
            ["PnL %"] = Lists.GrossUnrealizedProfitPercentList,
            ["Return"] = Lists.GrossReturnAmountList,
            ["Net Return"] = Lists.NetReturnAmountList,
            ["Return %"] = Lists.GrossReturnAmountPercentList,
            ["Net Return %"] = Lists.NetReturnAmountPercentList,
            ["Balance"] = Lists.GrossEquityAmountList,
            ["Commission"] = Lists.TotalCommissionAmountList,
            ["Net Balance"] = Lists.NetEquityAmountList
        };
        foreach (var (name, values) in Trader.ReportIndicators)
            series.Add(name, values);

        static double? Finite(double value) => double.IsFinite(value) ? value : null;
        var meta = JsonSerializer.Serialize(new
        {
            symbol = GrafikSembol, periyot = GrafikPeriyot,
            intraday = int.TryParse(GrafikPeriyot, out int minutes) && minutes < 1440,
            run_metrics = new
            {
                GetiriFiyat = Finite(GetiriFiyat),
                GetiriFiyatNet = Finite(GetiriFiyatNet),
                GetiriFiyatYuzde = Finite(GetiriFiyatYuzde),
                GetiriFiyatYuzdeNet = Finite(GetiriFiyatYuzdeNet),
                KomisyonFiyat = Finite(KomisyonFiyat),
                KomisyonBrutKarPayiYuzde = Finite(KomisyonBrutKarPayiYuzde),
                MinBakiyeFiyat = Finite(MinBakiyeFiyat),
                MaxBakiyeFiyat = Finite(MaxBakiyeFiyat),
                MinBakiyeFiyatNet = Finite(MinBakiyeFiyatNet),
                MaxBakiyeFiyatNet = Finite(MaxBakiyeFiyatNet),
                ProfitFactor = Finite(ProfitFactor),
                IslemSayisi,
                KarliIslemOrani = Finite(KarliIslemOrani),
                GetiriMaxDD = Finite(GetiriMaxDD),
                GetiriMaxDDNet = Finite(GetiriMaxDDNet),
                ProfitFactorNet = Finite(ProfitFactorNet),
                ScoreFiyatNet = Finite(ScoreFiyatNet),
                ScoreFiyat = Finite(ScoreFiyat),
                KazandiranIslemSayisi,
                KaybettirenIslemSayisi,
                NotrIslemSayisi
            }
        });

        using var stream = File.Create(FileName("Bundle.npz"));
        using var zip = new ZipArchive(stream, ZipArchiveMode.Create);
        string vector = $"({count},)";
        IEnumerable<StockData> Rows()
        {
            for (int i = 0; i < count && !RunStop.AtBoundary(i); i++)
                yield return bars[i];
        }

        void Vector(string key, Func<StockData, double> read)
        {
            using var writer = ArrayWriter(zip, key, "<f8", vector);
            foreach (var bar in Rows())
                writer.Write(read(bar));
        }

        Vector("open", b => b.Open);
        Vector("high", b => b.High);
        Vector("low", b => b.Low);
        Vector("close", b => b.Close);
        Vector("volume", b => b.Volume);
        using (var writer = ArrayWriter(zip, "size", "<i8", vector))
            foreach (var bar in Rows())
                writer.Write(bar.Size);

        using (var writer = ArrayWriter(zip, "timestamps", "<U27", vector))
        {
            Span<char> stamp = stackalloc char[27];
            foreach (var bar in Rows())
            {
                bar.DateTime.TryFormat(stamp, out _, "yyyy-MM-ddTHH:mm:ss.fffffff", Invariant);
                foreach (char c in stamp)
                    writer.Write((int)c);
            }
        }
        using (var writer = ArrayWriter(zip, "signal_steps", "<i8", vector))
            for (int i = 0; i < count && !RunStop.AtBoundary(i); i++)
                writer.Write((long)Lists.PositionsList[i]);

        using (var writer = ArrayWriter(zip, "signal_codes", "<i8", vector))
        {
            for (int i = 0; i < count && !RunStop.AtBoundary(i); i++)
            {
                long position = Lists.PositionsList[i];
                bool changed = i == 0 || position != Lists.PositionsList[i - 1];
                writer.Write(changed ? (position == 0 ? 2L : position) : 0L);
            }
        }

        using (var writer = ArrayWriter(zip, "meta_json", $"<U{meta.Length}", "()"))
            writer.Write(Encoding.UTF32.GetBytes(meta));

        int width = series.Keys.Max(name => name.Length);
        using (var writer = ArrayWriter(zip, "indicator_names", $"<U{width}", $"({series.Count},)"))
            foreach (var name in series.Keys)
            {
                var bytes = Encoding.UTF32.GetBytes(name);
                writer.Write(bytes);
                writer.Write(new byte[width * 4 - bytes.Length]);
            }

        using (var writer = ArrayWriter(zip, "indicator_values", "<f8", $"({series.Count}, {count})"))
            foreach (var values in series.Values)
                for (int i = 0; i < count && !RunStop.AtBoundary(i); i++)
                    writer.Write(values[i]);
    }

    private void SaveView()
    {
        var view = JsonNode.Parse(ViewTemplate)!.AsObject();
        var panels = view["panels"]!.AsArray();
        panels[0]!["series"]![0]!["name"] = GrafikSembol;
        if (Trader.ReportIndicators.Count > 0)
        {
            panels.Add(JsonSerializer.SerializeToNode(new
            {
                id = "strategyIndicators", name = "Strategy Indicators",
                caption = string.Join(", ", Trader.ReportIndicators.Keys), height = 260, ySyncId = 6,
                series = Trader.ReportIndicators.Keys.Select(name => new { source = "indicator", name, label = name }),
                yLabel = "Indicators"
            }));
        }
        File.WriteAllText(FileName("Bundle.view.json"),
            view.ToJsonString(new JsonSerializerOptions { WriteIndented = true }).ReplaceLineEndings("\r\n"));
    }

    // NumPy NPY 1.0 başlığı. Her ZIP girdisi, ardından satır sıralı küçük uçlu veriyi taşır.
    private static BinaryWriter ArrayWriter(ZipArchive zip, string key, string type, string shape)
    {
        var entry = zip.CreateEntry(key + ".npy", CompressionLevel.Fastest);
        var writer = new BinaryWriter(new BufferedStream(entry.Open(), 65536));
        string header = $"{{'descr': '{type}', 'fortran_order': False, 'shape': {shape}, }}";
        int length = ((10 + header.Length + 1 + 63) / 64) * 64 - 10;
        writer.Write((byte)0x93);
        writer.Write("NUMPY"u8);
        writer.Write((ushort)1);
        writer.Write((ushort)length);
        writer.Write(Encoding.ASCII.GetBytes(header.PadRight(length - 1) + "\n"));
        return writer;
    }

    private const string ViewTemplate = """
        {
          "panels": [
            {"id":"ohlc","name":"OHLC","caption":"OHLC","height":380,"ySyncId":0,"series":[{"source":"ohlc","name":"","dataId":0}]},
            {"id":"pctChange","name":"% Change","caption":"% Change","height":220,"ySyncId":7,"series":[{"source":"windowpercent","name":"Change %","label":"Change %","color":[255,255,0,255]}],"yLabel":"% Change"},
            {"id":"signals","name":"Signals","caption":"Signals (AL/SAT/FLAT)","height":200,"ySyncId":1,"series":[{"source":"signalsteps","name":"Signal Step","label":"Signals","color":[60,200,255,255]}],"yLabel":"Signals","yFixedRange":[-2,2]},
            {"id":"pnl","name":"PnL Price","caption":"PnL","height":220,"ySyncId":2,"series":[{"source":"indicator","name":"PnL","label":"PnL","color":[255,255,0,255]}],"yLabel":"PnL Price"},
            {"id":"pnlPct","name":"PnL Price %","caption":"PnL %","height":220,"ySyncId":3,"series":[{"source":"indicator","name":"PnL %","label":"PnL %","color":[255,255,0,255]}],"yLabel":"PnL Price %"},
            {"id":"netReturn","name":"Net Return","caption":"Net Return","height":220,"ySyncId":4,"series":[{"source":"indicator","name":"Net Return","label":"Net Return","color":[255,255,0,255]}],"yLabel":"Net Return"},
            {"id":"netReturnPct","name":"Net Return %","caption":"Net Return %","height":220,"ySyncId":5,"series":[{"source":"indicator","name":"Net Return %","label":"Net Return %","color":[255,255,0,255]}],"yLabel":"Net Return %"},
            {"id":"return","name":"Return","caption":"Return","height":220,"ySyncId":8,"series":[{"source":"indicator","name":"Return","label":"Return","color":[255,255,0,255]}],"yLabel":"Return"},
            {"id":"returnPct","name":"Return %","caption":"Return %","height":220,"ySyncId":9,"series":[{"source":"indicator","name":"Return %","label":"Return %","color":[255,255,0,255]}],"yLabel":"Return %"}
          ],
          "ohlcMetricGrid": {"panelId":"OHLC","inline":true,"cells":[{"row":1,"column":1,"label":"Brüt Getiri","metric":"GetiriFiyat","format":".2f","labelColor":[147,197,253,255],"valueColor":[255,255,255,255]},
            {"row":1,"column":2,"label":"Net Getiri","metric":"GetiriFiyatNet","format":".2f","labelColor":[147,197,253,255],"valueColor":[74,222,128,255],"negativeValueColor":[248,113,113,255]},
            {"row":1,"column":3,"label":"Brüt Getiri %","metric":"GetiriFiyatYuzde","format":".2f","labelColor":[147,197,253,255],"valueColor":[255,255,255,255]},
            {"row":1,"column":4,"label":"Net Getiri %","metric":"GetiriFiyatYuzdeNet","format":".2f","labelColor":[147,197,253,255],"valueColor":[74,222,128,255],"negativeValueColor":[248,113,113,255]},
            {"row":2,"column":1,"label":"Komisyon","metric":"KomisyonFiyat","format":".2f","labelColor":[147,197,253,255],"valueColor":[251,191,36,255]},
            {"row":2,"column":5,"label":"Komisyon / Brüt Kâr %","metric":"KomisyonBrutKarPayiYuzde","format":".2f","labelColor":[147,197,253,255],"valueColor":[251,191,36,255]},
            {"row":2,"column":2,"label":"Win Rate %","metric":"KarliIslemOrani","format":".2f","labelColor":[147,197,253,255]},
            {"row":2,"column":3,"label":"Profit Factor","metric":"ProfitFactor","format":".2f","labelColor":[147,197,253,255]},
            {"row":2,"column":4,"label":"Profit Factor Net","metric":"ProfitFactorNet","format":".2f","labelColor":[147,197,253,255]},
            {"row":3,"column":1,"label":"MaxDD (Brüt) %","metric":"GetiriMaxDD","format":".2f","labelColor":[147,197,253,255],"valueColor":[251,191,36,255]},
            {"row":3,"column":2,"label":"MaxDD (Net) %","metric":"GetiriMaxDDNet","format":".2f","labelColor":[147,197,253,255],"valueColor":[251,191,36,255]},
            {"row":3,"column":3,"label":"Score (Brüt)","metric":"ScoreFiyat","format":".2f","labelColor":[147,197,253,255]},
            {"row":3,"column":4,"label":"Score (Net)","metric":"ScoreFiyatNet","format":".2f","labelColor":[147,197,253,255]},
            {"row":4,"column":1,"label":"İşlem Sayısı","metric":"IslemSayisi","format":"d","labelColor":[147,197,253,255]},
            {"row":4,"column":2,"label":"Kazandıran İşlem","metric":"KazandiranIslemSayisi","format":"d","labelColor":[147,197,253,255],"valueColor":[74,222,128,255]},
            {"row":4,"column":3,"label":"Kaybettiren İşlem","metric":"KaybettirenIslemSayisi","format":"d","labelColor":[147,197,253,255],"valueColor":[248,113,113,255]},
            {"row":4,"column":4,"label":"Nötr İşlem","metric":"NotrIslemSayisi","format":"d","labelColor":[147,197,253,255]},
            {"row":5,"column":1,"label":"Min Balance (Brüt)","metric":"MinBakiyeFiyat","format":".2f","labelColor":[147,197,253,255]},
            {"row":5,"column":2,"label":"Max Balance (Brüt)","metric":"MaxBakiyeFiyat","format":".2f","labelColor":[147,197,253,255]},
            {"row":5,"column":3,"label":"Min Balance (Net)","metric":"MinBakiyeFiyatNet","format":".2f","labelColor":[147,197,253,255]},
            {"row":5,"column":4,"label":"Max Balance (Net)","metric":"MaxBakiyeFiyatNet","format":".2f","labelColor":[147,197,253,255]}]}
        }
        """;
}
