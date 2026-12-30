// Ortak örnek yalnızca çağrının parametrelerini kullanır.
Token.ThrowIfCancellationRequested();
var values = Args.GetProperty("values").EnumerateArray().Select(value => value.GetDouble()).ToArray();
return new { count = values.Length, sum = values.Sum() };
