using AlgoTrade.Core.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AlgoTrade.Core.Logging;

internal readonly record struct ColorSpan(int Start, int Length, ConsoleColor Color);

// Metin ve renk ayrı taşınır. Dosya hedeflerine ve CSX geri çağrılarına kontrol kodu eklenmez.
public static class ConsoleOutput
{
    private static volatile ConsoleColorSettings palette = new();
    public static ConsoleColorSettings Colors => palette;
    public static void Configure(ConsoleColorSettings settings) => palette = settings;

    private sealed record FormattedLine(string Text, IReadOnlyList<ColorSpan> Spans);
    [ThreadStatic] private static FormattedLine? formatted;

    // Menü ve CSX aynı eşzamanlı Action<string> zincirinden geçebilir.
    internal static void TableLine(Action<string> write, string text, IReadOnlyList<ColorSpan> spans)
    {
        var previous = formatted;
        formatted = new(text, spans);
        try
        {
            if (write == Console.WriteLine) WriteLine(text);
            else write(text);
        }
        finally { formatted = previous; }
    }

    internal static ConsoleColor? Compare(double? value, double threshold = 0) =>
        value > threshold ? palette.Positive : value < threshold ? palette.Negative : null;

    private static readonly Regex Tokens = new(
        @"(?<path>(?:[A-Za-z]:\\|https?://)[^|\r\n·]+)" +
        @"|(?<![\w])(?<signal>AL|SAT|FLAT|Buy|Sell|Long|Short)(?![\w])" +
        @"|\b(?:Net(?:\s*(?:Profit|Return|Getiri|Fark|PnL))?|Gross\s*(?:Profit|Return|PnL)|(?:Open|Closed|Realized|Unrealized|Total)\s*(?:Profit|PnL|Return)|Delta\s*(?:PnL|Return)|Return|Getiri|PnL|KarZarar|(?<pf>Profit\s*Factor|PFNet|PF))\s*%?\s*(?:[:=]\s*|\s+)(?<number>[+-]?\d+(?:[.,]\d+)*%?)",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    internal static ColorSpan[] Whole(string text, ConsoleColor? color) =>
        color.HasValue && text.Length > 0 ? [new(0, text.Length, color.Value)] : [];

    internal static IReadOnlyList<ColorSpan> Classify(string text, LogLevel level = LogLevel.Info,
        ConsoleColor? explicitColor = null)
    {
        var theme = palette;
        string line = text.TrimStart();
        bool Has(string word) => line.Contains(word, StringComparison.OrdinalIgnoreCase);
        ConsoleColor? color = explicitColor;
        if (level is LogLevel.Error or LogLevel.Fatal || Has("failed") || Has(" Error |") || Has("[Error]") || Has("hata:"))
            color = theme.Error;
        else if (level == LogLevel.Warning || Has("uyarı") || Has("skipped") || Has("atlandı") || Has("not found") ||
            Has("bulunamadı") || Has("geçersiz") || Has("invalid selection") || Has("cancelled") || Has("durduruldu"))
            color = theme.Warning;
        else if (line.StartsWith("Progress:") || Has("% |") || Has("[Progress]"))
            color = theme.Progress;
        else if (line.StartsWith('╠') || line.StartsWith('╔') || line.StartsWith('╚') || line.StartsWith("===") ||
            line.StartsWith("---") || line.StartsWith("Creating ") || line.StartsWith("Calculating ") ||
            line.StartsWith("Running ") || line.EndsWith("...") || Has("AlgoTrade — Main Menu") ||
            line is "Sütun açıklamaları" or "Available scripts:")
            color = theme.Header;
        else if (Has("completed") || Has("passed") || Has("başarılı") || Has("yazıldı"))
            color = theme.Success;

        IReadOnlyList<ColorSpan> result;
        if (color.HasValue) result = Whole(text, color);
        else
        {
            var spans = new List<ColorSpan>();
            foreach (Match match in Tokens.Matches(text))
            {
                Group part = match.Groups["number"];
                ConsoleColor? tint;
                if (part.Success)
                {
                    var raw = part.Value.TrimEnd('%');
                    // Özetler yerel binlik ayraçları, tarayıcı ise noktalı ondalık kullanır.
                    var culture = raw.Contains('.') && !raw.Contains(',') && raw.Count(ch => ch == '.') == 1
                        ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture;
                    tint = double.TryParse(raw, NumberStyles.Number, culture, out double number)
                        ? Compare(number, match.Groups["pf"].Success ? 1 : 0) : null;
                }
                else
                {
                    part = match;
                    tint = match.Groups["path"].Success ? theme.Path : part.Value.ToUpperInvariant() switch
                    {
                        "BUY" or "AL" or "LONG" => theme.Buy,
                        "SELL" or "SAT" or "SHORT" => theme.Sell,
                        _ => theme.Flat
                    };
                }
                if (tint.HasValue) spans.Add(new(part.Index, part.Length, tint.Value));
            }
            result = spans;
        }
        return result;
    }

    internal static IReadOnlyList<ColorSpan> Resolve(string text, LogLevel level = LogLevel.Info, ConsoleColor? color = null) =>
        !palette.Enabled ? [] : formatted is { } current && ReferenceEquals(current.Text, text)
            ? current.Spans : Classify(text, level, color);

    public static void WriteLine() => Console.WriteLine();
    public static void WriteLine(string text) => Print(text, true);
    public static void Error(string text) => Print(text, true, LogLevel.Error, error: true);

    internal static void Print(string text, bool newline, LogLevel level = LogLevel.Info,
        ConsoleColor? color = null, bool error = false)
    {
        lock (ConsoleLogger.OutputLock)
        {
            var writer = error ? Console.Error : Console.Out;
            bool enabled = palette.Enabled && !Console.IsOutputRedirected && (!error || !Console.IsErrorRedirected);
            var spans = enabled ? Resolve(text, level, color) : [];
            if (spans.Count == 0)
            {
                if (newline) writer.WriteLine(text);
                else writer.Write(text);
            }
            else
            {
                var original = Console.ForegroundColor;
                try
                {
                    int offset = 0;
                    foreach (var span in spans)
                    {
                        if (span.Start > offset) writer.Write(text.AsSpan(offset, span.Start - offset));
                        Console.ForegroundColor = span.Color;
                        writer.Write(text.AsSpan(span.Start, span.Length));
                        Console.ForegroundColor = original;
                        offset = span.Start + span.Length;
                    }
                    if (offset < text.Length) writer.Write(text.AsSpan(offset));
                    if (newline) writer.WriteLine();
                }
                finally { Console.ForegroundColor = original; }
            }
        }
    }
}
