namespace AlgoTrade.Core.Trading.Reports;

// Satırı tek çağrıda StreamWriter'a ver. Sütun genişliği asgaridir, uzun değerler kırpılmaz.
internal sealed class ReportLine
{
    private char[] buffer = new char[4096];

    public void Write(TextWriter writer, string[] row, int[]? widths = null, bool endBar = false)
    {
        int pos = 0;
        for (int i = 0; i < row.Length; i++)
        {
            string value = row[i];
            int width = widths == null ? 0 : widths[i];
            int length = Math.Max(value.Length, Math.Abs(width));
            int needed = pos + length + 3;
            if (needed > buffer.Length)
                Array.Resize(ref buffer, Math.Max(needed, buffer.Length * 2));
            if (i != 0)
            {
                if (widths == null) buffer[pos++] = ';';
                else
                {
                    buffer[pos++] = ' ';
                    buffer[pos++] = '|';
                    buffer[pos++] = ' ';
                }
            }
            int pad = length - value.Length;
            if (pad > 0)
                buffer.AsSpan(width < 0 ? pos + value.Length : pos, pad).Fill(' ');
            value.AsSpan().CopyTo(buffer.AsSpan(width < 0 ? pos : pos + pad));
            pos += length;
        }
        writer.Write(buffer, 0, pos);
        writer.WriteLine(endBar ? " |" : "");
    }
}
