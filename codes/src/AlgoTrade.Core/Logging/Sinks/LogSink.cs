namespace AlgoTrade.Core.Logging.Sinks;

public sealed class LogSink(string directory) : FileSink(directory, "app.log")
{
    public override string Name => "Log";
    public override LogSinks SinkType => LogSinks.Log;
}
