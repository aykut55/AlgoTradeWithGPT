using AlgoTrade.Core.Trading.Scanning;

internal sealed partial class Program
{
    private void OpenPortfolioViewer() => LaunchViewer("", true, "/portfolio");

    private void OpenQueryScannerViewer() => LaunchViewer("", true, "/query-scanner");

    private void OpenScannerViewer() => LaunchViewer("", true, "/strategy-scanner");

    private void RunQueryScanner(string selection)
    {
        string mode = selection switch { "17a" => "New", "17b" => "Continue", _ => "Auto" };
        QueryScanner.Run(rootDirectory, mode, ConsoleOutput.WriteLine, token);
    }

    private void RunStrategyScanner(string selection)
    {
        string mode = selection switch { "14a" => "New", "14b" => "Continue", _ => "Auto" };
        StrategyScanner.Run(rootDirectory, mode, ConsoleOutput.WriteLine, token);
    }
}
