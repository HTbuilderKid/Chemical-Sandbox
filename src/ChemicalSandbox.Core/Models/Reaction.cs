namespace ChemicalSandbox.Core.Models;

/// <summary>Visual effects the beaker can play. A reaction can use several.</summary>
public enum ReactionEffect
{
    /// <summary>Gas bubbles rise through the liquid.</summary>
    Bubbles,
    /// <summary>Solid particles form and settle at the bottom.</summary>
    Precipitate,
    /// <summary>The liquid changes colour.</summary>
    ColorChange,
    /// <summary>Foam rises out of the beaker.</summary>
    Foam,
    /// <summary>The solid in the beaker shrinks as it is used up.</summary>
    DissolveSolid,
    /// <summary>A new metal coats the solid in the beaker.</summary>
    Deposit,
}

/// <summary>A reactant: a catalog chemical and its coefficient in the balanced equation.</summary>
public sealed class ReactionReactant
{
    public string ChemicalId { get; init; } = "";
    public int Coefficient { get; init; } = 1;
}

/// <summary>A product. Products do not need to be in the catalog.</summary>
public sealed class ReactionProduct
{
    public string Formula { get; init; } = "";
    public string Name { get; init; } = "";
    public ChemicalState State { get; init; }
    public int Coefficient { get; init; } = 1;
    /// <summary>Colour of a solid product (precipitate or deposit) as #RRGGBB.</summary>
    public string? Color { get; init; }

    public double MolarMass => Chemistry.FormulaParser.MolarMass(Formula);
}

/// <summary>Conditions that must hold for the reaction to happen (Feature 10).</summary>
public sealed class ReactionConditions
{
    public bool RequiresHeat { get; init; }

    /// <summary>The reaction needs any one of these chemicals present. They are not used up.</summary>
    public List<string> CatalystIds { get; init; } = [];

    /// <summary>Shown when the conditions are not met.</summary>
    public string? Hint { get; init; }
}

/// <summary>A predefined, verified reaction.</summary>
public sealed class Reaction
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";

    /// <summary>e.g. "Neutralization", "Precipitation", "Single displacement".</summary>
    public string Type { get; init; } = "";

    public List<ReactionReactant> Reactants { get; init; } = [];
    public List<ReactionProduct> Products { get; init; } = [];
    public ReactionConditions Conditions { get; init; } = new();
    public List<ReactionEffect> Effects { get; init; } = [];

    /// <summary>Colour of the liquid once the reaction is complete. Null keeps the current colour.</summary>
    public string? SolutionColorAfter { get; init; }

    /// <summary>What you would see.</summary>
    public string Observation { get; init; } = "";

    /// <summary>Plain-language explanation of the chemistry (Feature 13).</summary>
    public string Explanation { get; init; } = "";

    /// <summary>A real-world connection.</summary>
    public string? FunFact { get; init; }
}

/// <summary>A combination that has been checked and does not react (Feature 9).</summary>
public sealed class NoReactionRule
{
    public List<string> ChemicalIds { get; init; } = [];
    public string Explanation { get; init; } = "";
}
