namespace AlgoTrade.Core.Logging.Sinks;

public sealed class ErrorSink(string directory) : FileSink(directory, "error.log")
{
    public override string Name => "Error";
    public override LogSinks SinkType => LogSinks.Error;

    public override void Write(LogEntry entry)
    {
        if (entry.Level is LogLevel.Error or LogLevel.Fatal)
        {
            base.Write(entry);
            Flush();
        }
    }
}
