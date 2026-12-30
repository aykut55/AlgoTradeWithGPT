namespace AlgoTrade.ReportViewer;

public sealed class ConfirmedMultipleOptimizationViewer(string home) : ConfirmedOptimizationViewer(home)
{
    protected override string DirectoryName => "confirmedMultipleOptimization";
    protected override string ConfigKey => "ConfirmedMultipleOptimizationConfig";
    protected override string ReplayFolder => "ConfirmedMultipleOptimization";
    protected override string Api => "/confirmed-multiple-opt";
    protected override string Page => "/confirmed-multiple-optimization";
}
