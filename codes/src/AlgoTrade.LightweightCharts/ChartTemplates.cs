using AlgoTrade.Core.Trading.Reports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using static AlgoTrade.LightweightCharts.LightweightChartsPlotter;

namespace AlgoTrade.LightweightCharts;

internal class SingleTraderChartTemplate
{
    public virtual string Html() => Resource("Chart.html");
    public virtual string Script() => Resource("chart.js");
    public virtual void Map(WebApplication server) { }
}

internal sealed class MultipleTraderChartTemplate(MultipleTraderReport report) : SingleTraderChartTemplate
{
    public override string Html() => base.Html()
        .Replace("</head>", """<link rel="stylesheet" href="/multipleTrader.css"></head>""")
        .Replace("<div id=\"quickView\"", Resource("MultipleTraderMenu.html") + "<div id=\"quickView\"")
        .Replace("<script src=\"/chart.js\">", Resource("MultipleTraderTable.html") + "<script src=\"/chart.js\">");

    public override string Script()
    {
        // Bağlantı yalnızca türetilmiş şablonda, grafik kapsamı kapanmadan kurulur.
        string script = base.Script();
        int end = script.LastIndexOf("})();", StringComparison.Ordinal);
        if (end < 0)
            throw new InvalidDataException("Grafik başlangıç işlevi bulunamadı.");
        return script.Insert(end, Resource("multipleTrader.js") + "\r\n");
    }

    internal object Page(int bar)
    {
        const int pageSize = 101;
        int start = Math.Clamp(bar - pageSize / 2, report.First, Math.Max(report.First, report.Last - pageSize + 1));
        int count = Math.Min(pageSize, report.Last - start + 1);
        return new
        {
            first = report.First, last = report.Last, start, columns = report.Columns,
            accounts = report.Names, source = report.Source,
            rows = Enumerable.Range(start, count).Select(report.Row).ToArray()
        };
    }

    public override void Map(WebApplication server)
    {
        string style = Resource("multipleTrader.css");
        server.MapGet("/multipleTrader.css", () => Results.Content(style, "text/css; charset=utf-8"));
        server.MapGet("/multipleTrader/bars", (int bar) => Results.Json(Page(bar)));
    }
}
