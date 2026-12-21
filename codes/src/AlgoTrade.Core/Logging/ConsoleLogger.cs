using System;
using System.Collections.Generic;

namespace AlgoTrade.Core.Logging
{
    /// <summary>
    /// Console'a düz metin yazmak için wrapper.
    /// LogManager'ın formatlı log sistemi yerine, doğrudan Console.Write/WriteLine kullanır.
    /// ShowTimestamp/ShowLevel/ShowSource ile opsiyonel prefix eklenebilir.
    /// İleride ConsoleManager yazıldığında, bu sınıf ConsoleManager üzerinden yazacak.
    /// </summary>
    public class ConsoleLogger
    {
        public bool IsEnabled
        {
            get { lock (OutputLock) return field; }
            set { lock (OutputLock) field = value; }
        } = true;
        public bool ShowTimestamp
        {
            get { lock (OutputLock) return field; }
            set { lock (OutputLock) field = value; }
        } = false;
        public bool ShowLevel
        {
            get { lock (OutputLock) return field; }
            set { lock (OutputLock) field = value; }
        } = false;
        public bool ShowSource
        {
            get { lock (OutputLock) return field; }
            set { lock (OutputLock) field = value; }
        } = false;
        public string Source
        {
            get { lock (OutputLock) return field; }
            set { lock (OutputLock) field = value; }
        } = "App";

        internal static readonly object OutputLock = new();

        public void Write(string message) => Print(message, false, null);
        public void WriteLine(string message) => Print(message, true, null);
        public void Write(string message, ConsoleColor color) => Print(message, false, color);
        public void WriteLine(string message, ConsoleColor color) => Print(message, true, color);

        public void WriteLine()
        {
            lock (OutputLock)
                if (IsEnabled) Console.WriteLine();
        }

        private void Print(string message, bool newline, ConsoleColor? color)
        {
            lock (OutputLock)
            {
                if (!IsEnabled) return;
                var original = Console.ForegroundColor;
                try
                {
                    if (color.HasValue) Console.ForegroundColor = color.Value;
                    if (newline) Console.WriteLine(BuildMessage(message));
                    else Console.Write(BuildMessage(message));
                }
                finally
                {
                    if (color.HasValue) Console.ForegroundColor = original;
                }
            }
        }

        public void Clear()
        {
            lock (OutputLock) Console.Clear();
        }

        private string BuildMessage(string message)
        {
            if (!ShowTimestamp && !ShowLevel && !ShowSource)
                return message;

            var parts = new List<string>();
            if (ShowTimestamp) parts.Add($"[{DateTime.Now:HH:mm:ss.fff}]");
            if (ShowLevel) parts.Add("[Info]");
            if (ShowSource) parts.Add($"[{Source}]");
            parts.Add(message);
            return string.Join(" ", parts);
        }
    }
}
