using System.Text.Json;
using AlgoTrade.Core.Trading.Strategies;

namespace AlgoTrade.Core.Trading.Traders;

public sealed partial class TraderLists
{
    // Türetilmiş listeler aynı bar ve gerçekleşme kayıtlarına bakar. Her birini tekrar yazma.
    private static readonly JsonSerializerOptions ExecutionJson = new()
    {
        IncludeFields = true,
        IgnoreReadOnlyProperties = true,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    internal void WriteExecutions(Stream stream) => JsonSerializer.Serialize(stream, _executions, ExecutionJson);

    internal void ReadExecutions(Stream stream)
    {
        var states = JsonSerializer.Deserialize<List<Execution>>(stream, ExecutionJson);
        if (states == null || states.Count == 0 || states.Count > DataCount + 1 || states[0].BarIndex != -1)
            throw new InvalidDataException("Geçersiz işlem kayıtları.");
        _executions.AddRange(states);
    }

    internal void WriteBars(BinaryWriter output, BarProgress? progress = null)
    {
        output.Write(FirstBarIndex);
        output.Write(BarCount);
        output.Write(_dynamicLevels.Count);
        int processed = 0;
        foreach (var b in _bars)
        {
            if (RunStop.AtBoundary(processed++)) break;
            output.Write(b.BeforeProfitPoints);
            output.Write(b.BeforeStateIndex);
            output.Write(b.CanOpen);
            output.Write(b.ProfitPoints);
            output.Write(b.StateIndex);
            output.Write(b.Wins);
            output.Write(b.Losses);
            output.Write(b.Skips);
            output.Write(b.Signal);
            output.Write(b.StrategyCommand);
            output.Write(b.AppliedCommand);
            output.Write((byte)b.EntryBlock);
            output.Write(b.SessionEnded);
            output.Write((byte)b.Command);
            output.Write((byte)b.Exit);
            if (progress != null) progress.Report(processed, BarCount);
        }
        processed = 0;
        foreach (var (trail, step) in _dynamicLevels)
        {
            if (RunStop.AtBoundary(processed++)) break;
            output.Write(trail.HasValue);
            if (trail.HasValue) output.Write(trail.Value);
            output.Write(step.HasValue);
            if (step.HasValue) output.Write(step.Value);
        }
    }

    internal void ReadBars(BinaryReader input)
    {
        FirstBarIndex = input.ReadInt32();
        BarCount = input.ReadInt32();
        int levels = input.ReadInt32();
        if (FirstBarIndex < 0 || BarCount < 1 || BarCount > DataCount - FirstBarIndex ||
            (levels != 0 && levels != BarCount))
            throw new InvalidDataException("Geçersiz bar aralığı.");
        for (int i = 0; i < BarCount; i++)
        {
            var bar = new Bar
            {
                BeforeProfitPoints = input.ReadDouble(), BeforeStateIndex = input.ReadInt32(),
                CanOpen = input.ReadBoolean(), ProfitPoints = input.ReadDouble(), StateIndex = input.ReadInt32(),
                Wins = input.ReadInt32(), Losses = input.ReadInt32(), Skips = input.ReadInt32(),
                Signal = input.ReadSByte(), StrategyCommand = input.ReadByte(), AppliedCommand = input.ReadByte(),
                EntryBlock = (EntryBlockReason)input.ReadByte(), SessionEnded = input.ReadBoolean(),
                Command = (TradeSignals)input.ReadByte(), Exit = (TradeSignals)input.ReadByte()
            };
            if ((uint)bar.BeforeStateIndex >= _executions.Count || (uint)bar.StateIndex >= _executions.Count)
                throw new InvalidDataException("Geçersiz işlem indeksi.");
            _bars.Add(bar);
        }
        for (int i = 0; i < levels; i++)
        {
            double? trail = input.ReadBoolean() ? input.ReadDouble() : null;
            double? step = input.ReadBoolean() ? input.ReadDouble() : null;
            _dynamicLevels.Add((trail, step));
        }
        FinalizeLists();
    }
}