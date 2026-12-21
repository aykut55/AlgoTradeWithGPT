using System.Collections.ObjectModel;
using AlgoTrade.Core.Logging;

namespace AlgoTrade.Core.Data;

public sealed class DataDirectoryScanner
{
    public IReadOnlyDictionary<string, IReadOnlyList<FileInfo>> FilesByDirectory { get; private set; }
        = ReadOnlyDictionary<string, IReadOnlyList<FileInfo>>.Empty;

    public void ScanDirectories(IReadOnlyDictionary<string, string> paths)
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint,
            IgnoreInaccessible = false
        };
        var results = new Dictionary<string, IReadOnlyList<FileInfo>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, path) in paths)
        {
            var directory = new DirectoryInfo(path);
            var files = directory.EnumerateFiles("*", options)
                .OrderBy(file => file.FullName, StringComparer.OrdinalIgnoreCase)
                .ToList()
                .AsReadOnly();
            results.Add(key, files);
            LogManager.GetInstance().WriteLine($"{key} files: {files.Count} ({directory.FullName})");
        }

        FilesByDirectory = results.AsReadOnly();
    }
}
