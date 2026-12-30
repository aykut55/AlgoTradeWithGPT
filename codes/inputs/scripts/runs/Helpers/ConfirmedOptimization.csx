// Teyitli menü koşumlarıyla aynı aday numaralarını, kayıt kimliğini ve bar döngüsünü kullan.
OptimizationSummary RunConfirmedOptimization(bool multiple)
{
    var config = Run.LoadConfig(new { });
    bool readData = !Args.TryGetProperty("ReadData", out var read) || read.GetBoolean();
    string startMode = Args.TryGetProperty("StartMode", out var mode) ? mode.GetString() : "";
    if (startMode is not ("" or "Auto" or "New" or "Continue"))
        throw new InvalidOperationException("ScriptConfig.Args.StartMode için Auto, New veya Continue seçin.");

    using var engine = new AlgoTrader(config);
    if (!readData)
    {
        if (!Run.Engine.IsDataReady)
            throw new InvalidOperationException("Önce [1] ile veri okuyun veya ReadData=true kullanın.");
        Run.Engine.ShareDataWith(engine);
    }

    return Run.WithEngine(engine, session =>
    {
        if (readData)
            Log($"Data: {session.ReadData()}");
        Token.ThrowIfCancellationRequested();
        if (RunStop.Check()) throw new OperationCanceledException();

        var result = session.OptimizeConfirmed(multiple, startMode);
        Log($"Last={result.Last} | Completed={result.Completed} | Skipped={result.Skipped} | Errors={result.Errors}");
        return result;
    });
}
