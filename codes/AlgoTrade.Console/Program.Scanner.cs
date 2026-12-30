using AlgoTrade.Core.Trading.Scanning;

internal sealed partial class Program
{
    private void OpenScannerViewer() => LaunchViewer("", true, "/strategy-scanner");

    private void RunStrategyScanner(string selection)
    {
        string mode = selection switch { "14a" => "New", "14b" => "Continue", _ => "Auto" };
        StrategyScanner.Run(rootDirectory, mode, ConsoleOutput.WriteLine, token);
    }
}
