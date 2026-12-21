namespace AlgoTrade.Core.Logging.Sinks;

public sealed class DebugSink(string directory) : FileSink(directory, "debug.log")
{
    public override string Name => "Debug";
    public override LogSinks SinkType => LogSinks.Debug;
}
