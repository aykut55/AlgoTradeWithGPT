using System;

namespace AlgoTrade.Core.Logging.Sinks
{
    /// <summary>
    /// Visual Studio Output dahil bağlı Trace dinleyicilerine yazar.
    /// </summary>
    public sealed class TraceSink : ILogSink
    {
        private readonly object _gate = new();
        private bool _isDisposed;

        public string Name => "Trace";
        public LogSinks SinkType => LogSinks.Trace;
        public bool IsEnabled
        {
            get { lock (_gate) return field; }
            set { lock (_gate) field = value; }
        } = true;

        public bool ShowTimestamp
        {
            get { lock (_gate) return field; }
            set { lock (_gate) field = value; }
        } = true;
        public bool ShowLevel
        {
            get { lock (_gate) return field; }
            set { lock (_gate) field = value; }
        } = true;
        public bool ShowSource
        {
            get { lock (_gate) return field; }
            set { lock (_gate) field = value; }
        } = true;

        public void Write(LogEntry entry)
        {
            lock (_gate)
            {
                if (_isDisposed || !IsEnabled)
                    return;

                try
                {
                    var message = entry.IsRaw ? entry.Message : entry.ToString(ShowTimestamp, ShowLevel, ShowSource);
                    if (entry.AppendNewLine)
                        System.Diagnostics.Trace.WriteLine(message);
                    else
                        System.Diagnostics.Trace.Write(message);
                }
                catch
                {
                    // Debug yazma hatası - sessizce yut
                }
            }
        }

        public void Clear()
        {
            // Debug output temizlenemez
        }

        public void Flush()
        {
            lock (_gate) System.Diagnostics.Trace.Flush();
        }

        public void Dispose()
        {
            lock (_gate) _isDisposed = true;
        }
    }
}
