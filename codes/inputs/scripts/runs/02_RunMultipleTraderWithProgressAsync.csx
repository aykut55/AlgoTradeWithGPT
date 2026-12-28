// Menü 3 ve 6 ile aynı grubu ve aynı bar döngüsünü kullan.
bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
if (readData)
    Run.ReadData();
Token.ThrowIfCancellationRequested();
if (RunStop.Check())
    throw new OperationCanceledException("MultipleTrader data loading stopped.");
return Run.RunMultipleTrader();
