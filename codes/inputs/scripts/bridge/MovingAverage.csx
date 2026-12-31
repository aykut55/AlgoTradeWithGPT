// Görünür son 500 bar için 20 dönemlik basit hareketli ortalama.
var selection = await GetSelectionAsync();
int last = selection.GetProperty("last").GetInt32();
int first = Math.Max(selection.GetProperty("first").GetInt32(), last - 499);
int start = Math.Max(0, first - 19);
if (last - start < 19) throw new InvalidOperationException("En az 20 bar gerekli.");
var closes = await GetClosesAsync(start, last - start + 1);
var average = new double[closes.Length - 19];
double sum = 0;
for (int i = 0; i < closes.Length; i++)
{
    sum += closes[i];
    if (i >= 20) sum -= closes[i - 20];
    if (i >= 19) average[i - 19] = sum / 20;
}
await SetOverlayAsync("CSX SMA 20", start + 19, average, last, "SMA 20");
return new { first = start + 19, last, value = average[average.Length - 1] };
