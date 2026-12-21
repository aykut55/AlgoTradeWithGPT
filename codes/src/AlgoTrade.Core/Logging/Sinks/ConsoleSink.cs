using System;

namespace AlgoTrade.Core.Logging.Sinks
{
    /// <summary>
    /// Console sink - Console.WriteLine ile yazar, renkli çıktı destekli
    /// </summary>
    public class ConsoleSink : ILogSink
    {
        private bool _isDisposed;

        public string Name => "Console";
        public LogSinks SinkType => LogSinks.Console;
        public bool IsEnabled
        {
            get { lock (ConsoleLogger.OutputLock) return field; }
            set { lock (ConsoleLogger.OutputLock) field = value; }
        } = true;

        public bool ShowTimestamp
        {
            get { lock (ConsoleLogger.OutputLock) return field; }
            set { lock (ConsoleLogger.OutputLock) field = value; }
        } = true;
        public bool ShowLevel
        {
            get { lock (ConsoleLogger.OutputLock) return field; }
            set { lock (ConsoleLogger.OutputLock) field = value; }
        } = true;
        public bool ShowSource
        {
            get { lock (ConsoleLogger.OutputLock) return field; }
            set { lock (ConsoleLogger.OutputLock) field = value; }
        } = true;

        public void Write(LogEntry entry)
        {
            lock (ConsoleLogger.OutputLock)
            {
                if (_isDisposed || !IsEnabled) return;
                try
                {
                    var message = entry.IsRaw ? entry.Message : entry.ToString(ShowTimestamp, ShowLevel, ShowSource);
                    var original = Console.ForegroundColor;
                    try
                    {
                        Console.ForegroundColor = entry.Color ?? GetColor(entry.Level);
                        if (entry.AppendNewLine)
                            Console.WriteLine(message);
                        else
                            Console.Write(message);
                    }
                    finally
                    {
                        Console.ForegroundColor = original;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ConsoleSink error: {ex.Message}");
                }
            }
        }

        private static ConsoleColor GetColor(LogLevel level)
        {
            return level switch
            {
                LogLevel.Trace => ConsoleColor.Gray,
                LogLevel.Debug => ConsoleColor.DarkGray,
                LogLevel.Info => ConsoleColor.Gray,
                LogLevel.Warning => ConsoleColor.Yellow,
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Fatal => ConsoleColor.DarkRed,
                _ => ConsoleColor.White
            };
        }

        public void Clear()
        {
            lock (ConsoleLogger.OutputLock)
            {
                try
                {
                    Console.Clear();
                }
                catch { }
            }
        }

        public void Flush()
        {
            // Console otomatik flush eder
        }

        public void Dispose()
        {
            lock (ConsoleLogger.OutputLock) _isDisposed = true;
        }
    }
}
