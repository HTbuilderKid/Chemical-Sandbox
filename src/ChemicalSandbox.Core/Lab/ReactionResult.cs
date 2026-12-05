using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Lab;

/// <summary>The possible outcomes of mixing (Feature 9).</summary>
public enum ResultKind
{
    /// <summary>The beaker is empty.</summary>
    Empty,
    /// <summary>Only one substance (plus water) is present and it does not react on its own.</summary>
    NothingToReact,
    /// <summary>A supported reaction happened.</summary>
    Reaction,
    /// <summary>A supported reaction exists for these chemicals, but its conditions (heat, catalyst) are missing.</summary>
    ConditionsNotMet,
    /// <summary>Every pair has been checked and does not react.</summary>
    NoReaction,
    /// <summary>The combination is not in the sandbox's data. This is not the same as "no reaction".</summary>
    NotIncluded,
}

/// <summary>How much of one reactant was available and used (Feature 8).</summary>
public sealed record ReactantUsage(
    Chemical Chemical,
    int Coefficient,
    double Amount,
    double MolesAvailable,
    double MolesUsed,
    bool IsLimiting)
{
    public double MolesRemaining => Math.Max(0, MolesAvailable - MolesUsed);

    /// <summary>Fraction of this reactant left over, from 0 to 1.</summary>
    public double FractionRemaining => MolesAvailable <= 0 ? 0 : MolesRemaining / MolesAvailable;
}

/// <summary>How much of one product forms.</summary>
public sealed record ProductAmount(ReactionProduct Product, double Moles)
{
    public double Grams => Moles * Product.MolarMass;
}

public sealed record StoichiometryResult(
    IReadOnlyList<ReactantUsage> Reactants,
    IReadOnlyList<ProductAmount> Products,
    double Extent)
{
    public ReactantUsage? Limiting => Reactants.FirstOrDefault(r => r.IsLimiting);
}

/// <summary>Everything the interface needs to show after mixing.</summary>
public sealed record ReactionResult
{
    public required ResultKind Kind { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public string? Hint { get; init; }
    public Reaction? Reaction { get; init; }

    /// <summary>Balanced equation with subscripts and state symbols.</summary>
    public string? Equation { get; init; }

    /// <summary>Conditions written over the arrow, e.g. "heat".</summary>
    public string? EquationConditions { get; init; }

    public StoichiometryResult? Stoichiometry { get; init; }
    public IReadOnlyList<NoReactionRule> NoReactionNotes { get; init; } = [];

    /// <summary>Estimated pH once mixing (and any reaction) is complete. Null if there is no liquid.</summary>
    public double? Ph { get; init; }
}
