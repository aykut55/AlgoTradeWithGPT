// Args.Path, SingleTrader ikili girdi klasörüne göre bağıl STB yoludur.
string path = Args.TryGetProperty("Path", out var file) ? file.GetString() : "";
string action = Args.GetProperty("Action").GetString();
switch (action)
{
    case "Chart": Run.Chart(); break;
    case "LastChart": Run.LastChart(); break;
    case "ArchiveChart": Run.ArchiveChart(path); break;
    case "WriteReports": Run.WriteReports(path); break;
    case "ReportViewer": Run.ReportViewer(path); break;
    default: throw new ArgumentException($"Unknown archive action: {action}");
}
return new { Action = action, Path = path };
