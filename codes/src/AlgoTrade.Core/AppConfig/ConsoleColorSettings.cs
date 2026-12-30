namespace AlgoTrade.Core.Configuration;

public enum TableColorMode { Cell, Row, None }

public sealed record ConsoleColorSettings
{
    public bool Enabled { get; init; } = true;
    public TableColorMode TableColorMode { get; init; } = TableColorMode.Cell;
    public ConsoleColor Positive { get; init; } = ConsoleColor.Green;
    public ConsoleColor Negative { get; init; } = ConsoleColor.Red;
    public ConsoleColor Buy { get; init; } = ConsoleColor.Green;
    public ConsoleColor Sell { get; init; } = ConsoleColor.Red;
    public ConsoleColor Flat { get; init; } = ConsoleColor.DarkYellow;
    public ConsoleColor Success { get; init; } = ConsoleColor.Green;
    public ConsoleColor Error { get; init; } = ConsoleColor.Red;
    public ConsoleColor Warning { get; init; } = ConsoleColor.Yellow;
    public ConsoleColor Progress { get; init; } = ConsoleColor.Blue;
    public ConsoleColor Header { get; init; } = ConsoleColor.Cyan;
    public ConsoleColor Path { get; init; } = ConsoleColor.Magenta;
}
