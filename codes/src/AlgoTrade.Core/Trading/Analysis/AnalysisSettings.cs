using System.Text.Json.Serialization;

namespace AlgoTrade.Core.Trading.Analysis;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MovementRule(string Unit, double Value)
{
    public bool Reached(double points, double entry, double quantity) => Unit switch
    {
        "Percent" => points * 100 / entry >= Value,
        "Amount" => points * quantity >= Value,
        "Points" => points >= Value,
        _ => throw new InvalidDataException(Unit)
    };
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MovementThreshold(string Match, MovementRule[] Rules)
{
    internal void Validate()
    {
        if (Match is not ("Any" or "All") || Rules is not { Length: > 0 } ||
            Rules.Any(r => r.Unit is not ("Percent" or "Amount" or "Points") || !(r.Value > 0 && double.IsFinite(r.Value))))
            throw new InvalidDataException("Eşik için Any/All ve pozitif Percent, Points veya Amount gerekli.");
    }

    public bool Reached(double points, double entry, double quantity)
    {
        bool all = Match == "All";
        bool result = all;
        foreach (var rule in Rules)
        {
            result = rule.Reached(points, entry, quantity);
            if (result != all) break;
        }
        return result;
    }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AnalysisSettings
{
    public int Id { get; init; }
    public string ArchiveFile { get; init; } = "";
    public string DefaultBasis { get; init; } = "Gross";
    public string Trigger { get; init; } = "Both";
    public MovementThreshold LossConfirmationThreshold { get; init; } = new("Any", [new("Percent", 2)]);
    public MovementThreshold ProfitConfirmationThreshold { get; init; } = new("Any", [new("Percent", 1)]);
    public int MaxWaitBars { get; init; } = 12;
    public int MaxWaitMinutes { get; init; }
    public bool CancelOnSessionEnd { get; init; } = true;
    public required Dictionary<string, string[]> Logs { get; init; }

    public void Validate(bool confirmation)
    {
        if (DefaultBasis is not ("Gross" or "Net") || Path.GetFileName(ArchiveFile) != ArchiveFile ||
            (ArchiveFile.Length > 0 && !ArchiveFile.EndsWith(".stb", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("DefaultBasis veya ArchiveFile geçersiz.");
        string[] keys = confirmation ? ["Comparison", "Decisions"] : ["Trades", "LossEpisodes", "Bars"];
        if (Logs.Keys.Except(keys).Any() || Logs.Values.SelectMany(x => x).Any(f => f is not ("Csv" or "Txt")))
            throw new InvalidDataException("Logs ayarlarını kontrol edin.");
        if (confirmation)
        {
            if (MaxWaitBars < 0 || MaxWaitMinutes < 0 || Trigger is not ("Both" or "LossOnly" or "ProfitOnly"))
                throw new InvalidDataException("MaxWaitBars, MaxWaitMinutes veya Trigger geçersiz.");
            LossConfirmationThreshold.Validate();
            ProfitConfirmationThreshold.Validate();
        }
    }

    // Girdi yön işaretini içerir. Pozitif hareket her iki yönde de kârdır.
    public string Evaluate(double points, double entry, double quantity)
    {
        return EvaluateMovement(Trigger, LossConfirmationThreshold, ProfitConfirmationThreshold, points, entry, quantity);
    }

    internal static string EvaluateMovement(string trigger, MovementThreshold adverse, MovementThreshold favorable,
        double points, double entry, double quantity)
    {
        string hit = "";
        if (trigger != "ProfitOnly" && adverse.Reached(-points, entry, quantity))
            hit = nameof(LossConfirmationThreshold);
        else if (trigger != "LossOnly" && favorable.Reached(points, entry, quantity))
            hit = nameof(ProfitConfirmationThreshold);
        return hit;
    }
}
