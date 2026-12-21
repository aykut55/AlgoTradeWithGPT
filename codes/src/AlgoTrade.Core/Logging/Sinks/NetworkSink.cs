using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace AlgoTrade.Core.Logging.Sinks
{
    /// <summary>
    /// Network sink - UDP ile log gönderir
    /// </summary>
    public class NetworkSink : ILogSink
    {
        private readonly UdpClient _udpClient;
        private readonly IPEndPoint _remoteEndPoint;
        private readonly Queue<LogEntry> _sendQueue = new();
        private readonly object _gate = new();
        private bool _scheduled;
        private bool _isDisposed;

        public string Name => "Network";
        public LogSinks SinkType => LogSinks.Network;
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

        /// <summary>
        /// Log format (short, medium, default, long, json)
        /// </summary>
        public string LogFormat
        {
            get { lock (_gate) return field; }
            set { lock (_gate) field = value; }
        } = "json";

        public NetworkSink(string remoteHost, int remotePort)
        {
            _udpClient = new UdpClient();
            _remoteEndPoint = new IPEndPoint(IPAddress.Parse(remoteHost), remotePort);
        }

        public void Write(LogEntry entry)
        {
            lock (_gate)
            {
                if (_isDisposed || !IsEnabled) return;
                _sendQueue.Enqueue(entry);
                if (_scheduled) return;
                _scheduled = true;
                Task.Run(() =>
                {
                    lock (_gate)
                    {
                        try { SendPendingLogs(); }
                        finally { _scheduled = false; }
                    }
                });
            }
        }

        private void SendPendingLogs()
        {
            while (_sendQueue.TryDequeue(out var entry))
            {
                try
                {
                    var logText = entry.ToString(LogFormat);
                    var bytes = Encoding.UTF8.GetBytes(logText);
                    _udpClient.Send(bytes, bytes.Length, _remoteEndPoint);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"NetworkSink error: {ex.Message}");
                }
            }
        }

        public void Flush()
        {
            lock (_gate) SendPendingLogs();
        }

        public void Clear()
        {
            lock (_gate) _sendQueue.Clear();
        }

        public void Dispose()
        {
            lock (_gate)
            {
                if (_isDisposed) return;
                _isDisposed = true;
                SendPendingLogs();
                _udpClient.Dispose();
            }
        }
    }
}
