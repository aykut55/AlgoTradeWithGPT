using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace AlgoTrade.Core.Logging.Sinks
{
    /// <summary>
    /// File sink - Dosyaya batch yazma ile log yazar
    /// </summary>
    public class FileSink : ILogSink
    {
        private readonly string _filePath;
        private readonly List<LogEntry> _writeQueue = new();
        private readonly System.Threading.Timer _flushTimer;
        private readonly object _fileLock = new object();
        private bool _isDisposed;

        public virtual string Name => "File";
        public virtual LogSinks SinkType => LogSinks.File;
        public bool IsEnabled
        {
            get { lock (_fileLock) return field; }
            set { lock (_fileLock) field = value; }
        } = true;

        public bool ShowTimestamp
        {
            get { lock (_fileLock) return field; }
            set { lock (_fileLock) field = value; }
        } = true;
        public bool ShowLevel
        {
            get { lock (_fileLock) return field; }
            set { lock (_fileLock) field = value; }
        } = true;
        public bool ShowSource
        {
            get { lock (_fileLock) return field; }
            set { lock (_fileLock) field = value; }
        } = true;

        /// <summary>
        /// Flush intervali (ms) - Default 1000ms
        /// </summary>
        private int _flushIntervalMs = 1000;
        public int FlushIntervalMs
        {
            get { lock (_fileLock) return _flushIntervalMs; }
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
                lock (_fileLock)
                {
                    ObjectDisposedException.ThrowIf(_isDisposed, this);
                    _flushTimer.Change(value, value);
                    _flushIntervalMs = value;
                }
            }
        }

        public FileSink(string filePath, bool appendMode = false)
        {
            _filePath = filePath;

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!appendMode && File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _flushTimer = new System.Threading.Timer(_ => Flush(), null, FlushIntervalMs, FlushIntervalMs);
        }

        public FileSink(string fileDirectory, string fileName, bool appendMode = false)
            : this(Path.Combine(fileDirectory, fileName), appendMode)
        {
        }

        public virtual void Write(LogEntry entry)
        {
            lock (_fileLock)
            {
                if (_isDisposed || !IsEnabled)
                    return;

                _writeQueue.Add(entry);
                if (_writeQueue.Count == 100)
                    FlushPending();
            }
        }

        public void Flush()
        {
            lock (_fileLock)
            {
                if (!_isDisposed)
                    FlushPending();
            }
        }

        // Called only while holding _fileLock.
        private void FlushPending()
        {
            if (_writeQueue.Count == 0)
                return;

            try
            {
                using (var fs = new FileStream(_filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                using (var writer = new StreamWriter(fs, System.Text.Encoding.UTF8))
                {
                    foreach (var entry in _writeQueue)
                    {
                        var message = entry.IsRaw ? entry.Message : entry.ToString(ShowTimestamp, ShowLevel, ShowSource);
                        if (entry.AppendNewLine)
                            writer.WriteLine(message);
                        else
                            writer.Write(message);
                    }
                }
                _writeQueue.Clear();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine($"FileSink error: {ex.Message}");
            }
        }

        public void Clear()
        {
            lock (_fileLock)
            {
                try
                {
                    _writeQueue.Clear();
                    if (File.Exists(_filePath))
                    {
                        File.Delete(_filePath);
                    }
                }
                catch { }
            }
        }

        public void Dispose()
        {
            lock (_fileLock)
            {
                if (_isDisposed)
                    return;

                _flushTimer.Dispose();
                FlushPending();
                _isDisposed = true;
            }
        }
    }
}
