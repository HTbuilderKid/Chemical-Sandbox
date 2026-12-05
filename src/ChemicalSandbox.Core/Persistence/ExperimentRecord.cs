using ChemicalSandbox.Core.Lab;

namespace ChemicalSandbox.Core.Persistence;

public sealed class SavedItem
{
    public string ChemicalId { get; init; } = "";
    public double Amount { get; init; }
}

/// <summary>One experiment, as stored in history and in .chemlab files.</summary>
public sealed class ExperimentRecord
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.Now;
    public List<SavedItem> Items { get; init; } = [];
    public bool HeatOn { get; init; }
    public bool IndicatorOn { get; set; }

    /// <summary>What happened when the experiment was mixed. Null if it was never mixed.</summary>
    public ResultKind? ResultKind { get; init; }

    public string? ReactionId { get; init; }

    /// <summary>The equation, or a short description of the result.</summary>
    public string? Summary { get; init; }

    public string? Notes { get; set; }
}
