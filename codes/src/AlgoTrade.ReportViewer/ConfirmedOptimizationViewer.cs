namespace AlgoTrade.ReportViewer;

public sealed class ConfirmedOptimizationViewer(string home) : OptimizationViewer(home)
{
    protected override string DirectoryName => "confirmedOptimization";
    protected override string ConfigKey => "ConfirmedOptimizationConfig";
    protected override string ReplayFolder => "ConfirmedOptimization";
    protected override string Api => "/confirmed-opt";
    protected override string Page => "/confirmed-optimization";
}
