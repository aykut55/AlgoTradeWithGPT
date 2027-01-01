using AlgoTrade.Core.StockDataReader;
using AlgoTrade.Core.Trading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgoTrade.Tests;

[TestClass]
public sealed class CsvMetadataTests
{
    [TestMethod]
    [DataRow("10080", "H", "Başlangıç Tarihi")]
    [DataRow("43200", "A", "Başlangıç Tarihi")]
    [DataRow("525600", "Y", "Başlangıç Tarihi")]
    [DataRow("H", "H", "Başlangiç Tarihi")]
    [DataRow("A", "A", "Başlangiç Tarihi")]
    [DataRow("01", "01", "Baslangic_Tarihi")]
    public void CalendarHeadersMatchTheirFolder(string raw, string folder, string key)
    {
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var file = new FileInfo(Path.Combine(temp.CreateSubdirectory(folder).FullName, "TEST.csv"));
            const string start = "2005.02.09 00:00:00";
            File.WriteAllLines(file.FullName, ["# GrafikSembol : VIP'TEST", $"# GrafikPeriyot : {raw}",
                $"# {key} : {start}", "# Data"], System.Text.Encoding.UTF8);
            using var reader = new StockDataReader();
            var meta = reader.ReadMetaData(file.FullName);
            Assert.AreEqual(start, meta["Baslangic_Tarihi"]);
            Assert.AreEqual(folder, meta["GrafikPeriyot"]);
            Assert.IsTrue(AlgoTrader.MatchesFile(meta, file));
            Assert.IsFalse(AlgoTrader.MatchesFile(meta, new FileInfo(Path.Combine(temp.FullName, "G", "TEST.csv"))));
            Assert.IsFalse(AlgoTrader.MatchesFile(meta, new FileInfo(Path.Combine(file.DirectoryName!, "OTHER.csv"))));
        }
        finally
        {
            temp.Delete(true);
        }
    }
}
