using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AlgoTrade.Core.DataProvider
{
    /// <summary>
    /// Base class for market data access
    /// Provides common methods to extract price, volume, and time data from StockData
    /// </summary>
    public class MarketDataProvider
    {
        /// <summary>
        /// Market data (OHLCV)
        /// </summary>
        protected List<StockData> _data = new();
        protected virtual IReadOnlyList<StockData> SourceBars => _data;

        /// <summary>
        /// Market data (OHLCV) - readonly property
        /// </summary>
        public List<StockData> Data => SourceBars as List<StockData> ?? SourceBars.ToList();

        /// <summary>
        /// Is the provider initialized with data?
        /// </summary>
        public virtual bool IsInitialized => SourceBars.Count > 0;
        public virtual bool IsDataRead => IsInitialized;
        public virtual bool IsDataReady => IsInitialized;

        #region Price Data Extraction

        /// <summary>
        /// Extract close prices from data
        /// </summary>
        public virtual double[] GetClosePrices()
        {
            ValidateInitialized();
            return SourceBars.Select(d => d.Close).ToArray();
        }

        /// <summary>
        /// Extract open prices from data
        /// </summary>
        public virtual double[] GetOpenPrices()
        {
            ValidateInitialized();
            return SourceBars.Select(d => d.Open).ToArray();
        }

        /// <summary>
        /// Extract high prices from data
        /// </summary>
        public virtual double[] GetHighPrices()
        {
            ValidateInitialized();
            return SourceBars.Select(d => d.High).ToArray();
        }

        /// <summary>
        /// Extract low prices from data
        /// </summary>
        public virtual double[] GetLowPrices()
        {
            ValidateInitialized();
            return SourceBars.Select(d => d.Low).ToArray();
        }

        /// <summary>
        /// Extract volume from data
        /// </summary>
        public virtual long[] GetVolume()
        {
            ValidateInitialized();
            return SourceBars.Select(d => (long)d.Volume).ToArray();
        }

        /// <summary>
        /// Extract lot sizes from data
        /// </summary>
        public virtual long[] GetLotSizes()
        {
            ValidateInitialized();
            return SourceBars.Select(d => (long)d.Size).ToArray();
        }

        #endregion

        #region Time Data Extraction

        /// <summary>
        /// Extract DateTime values from data
        /// </summary>
        public virtual DateTime[] GetDateTimes()
        {
            ValidateInitialized();
            return SourceBars.Select(d => d.DateTime).ToArray();
        }

        /// <summary>
        /// Extract dates (DateOnly) from data
        /// </summary>
        public virtual DateOnly[] GetDates()
        {
            ValidateInitialized();
            return SourceBars.Select(d => DateOnly.FromDateTime(d.DateTime)).ToArray();
        }

        /// <summary>
        /// Extract times (TimeOnly) from data
        /// </summary>
        public virtual TimeOnly[] GetTimes()
        {
            ValidateInitialized();
            return SourceBars.Select(d => TimeOnly.FromDateTime(d.DateTime)).ToArray();
        }

        /// <summary>
        /// Extract EpochTime values from data
        /// </summary>
        public virtual long[] GetEpochTimes()
        {
            ValidateInitialized();
            return SourceBars.Select(d => d.EpochTime).ToArray();
        }

        #endregion

        #region Validation

        /// <summary>
        /// Validate that the provider is initialized
        /// </summary>
        protected virtual void ValidateInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException($"{GetType().Name} not initialized. Data is null or empty.");
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Get all data
        /// </summary>
        public virtual List<StockData> GetData() => Data;

        /// <summary>
        /// Get data by index range (inclusive)
        /// </summary>
        public virtual List<StockData> GetData(int start, int end)
        {
            if (start < 0) start = 0;
            if (end >= SourceBars.Count) end = SourceBars.Count - 1;
            if (start > end) return new List<StockData>();
            return SourceBars.Skip(start).Take(end - start + 1).ToList();
        }

        /// <summary>
        /// Get data count
        /// </summary>
        public virtual int GetDataCount() => SourceBars.Count;

        /// <summary>
        /// Get last bar index (0-based index of the last bar)
        /// Returns -1 if no data available
        /// </summary>
        public virtual int GetLastBarIndex()
        {
            int count = GetDataCount();
            return count > 0 ? count - 1 : -1;
        }

        /// <summary>
        /// Get last bar index property
        /// Returns -1 if no data available
        /// </summary>
        public virtual int LastBarIndex => GetLastBarIndex();

        /// <summary>
        /// Get data range (first and last DateTime)
        /// </summary>
        public virtual (DateTime Start, DateTime End) GetDataRange()
        {
            ValidateInitialized();
            return (SourceBars.First().DateTime, SourceBars.Last().DateTime);
        }

        public virtual StringBuilder GetDataInfo()
        {
            ValidateInitialized();
            var sb = new StringBuilder();
            sb.AppendLine($"Total Bars : {SourceBars.Count}");
            sb.AppendLine($"Start Date : {SourceBars[0].DateTime:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"End Date   : {SourceBars[SourceBars.Count - 1].DateTime:yyyy-MM-dd HH:mm:ss}");
            return sb;
        }

        #endregion
    }
}
