// Açık sekmeden görünür aralığı al, aynı sekmede son N barı göster.
var before = await GetSelectionAsync();
int total = before.GetProperty("count").GetInt32();
int count = Args.TryGetProperty("bars", out var n) ? n.GetInt32() : 100;
if (count < 1) throw new ArgumentOutOfRangeException("bars");
var after = await SetVisibleRangeAsync(Math.Max(0, total - count), total - 1);
return new { before, after };
