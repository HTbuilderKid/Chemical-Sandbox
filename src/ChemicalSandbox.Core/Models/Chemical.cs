namespace ChemicalSandbox.Core.Models;

/// <summary>Physical state of a substance, shown as (s), (l), (g) or (aq).</summary>
public enum ChemicalState
{
    Solid,
    Liquid,
    Gas,
    Aqueous,
}

/// <summary>One substance in the chemical catalog (Feature 11).</summary>
public sealed class Chemical
{
    /// <summary>Unique key used by reactions and saved files, e.g. "HCl".</summary>
    public string Id { get; init; } = "";

    public string Name { get; init; } = "";

    /// <summary>Plain formula with normal digits, e.g. "CuSO4". Shown with subscripts by <see cref="Chemistry.FormulaFormatter"/>.</summary>
    public string Formula { get; init; } = "";

    /// <summary>Everyday name, e.g. "Baking soda". Optional.</summary>
    public string? CommonName { get; init; }

    public ChemicalState State { get; init; }

    /// <summary>Concentration in mol/L for solutions. Every solution in the sandbox has a fixed concentration.</summary>
    public double? Concentration { get; init; }

    /// <summary>Typical pH of the substance as supplied. Null for solids and neutral substances.</summary>
    public double? Ph { get; init; }

    /// <summary>Display colour as #RRGGBB.</summary>
    public string Color { get; init; } = "#D6EAF5";

    /// <summary>Catalog grouping, e.g. "Acid", "Metal", "Salt solution".</summary>
    public string Category { get; init; } = "";

    public string Description { get; init; } = "";

    /// <summary>GHS hazard pictogram codes, e.g. "GHS05".</summary>
    public List<string> Hazards { get; init; } = [];

    /// <summary>True for water: it dilutes but is never treated as a reactant.</summary>
    public bool IsSolvent { get; init; }

    /// <summary>Solids are measured in grams; liquids and solutions in millilitres.</summary>
    public bool IsMeasuredByMass => State == ChemicalState.Solid;

    public string Unit => IsMeasuredByMass ? "g" : "mL";

    public double DefaultAmount => IsMeasuredByMass ? 2 : 50;

    /// <summary>Molar mass in g/mol, calculated from the formula.</summary>
    public double MolarMass => Chemistry.FormulaParser.MolarMass(Formula);

    /// <summary>Converts an amount in this chemical's unit (g or mL) to moles.</summary>
    public double ToMoles(double amount) => State switch
    {
        ChemicalState.Solid => amount / MolarMass,
        ChemicalState.Aqueous => amount / 1000.0 * (Concentration ?? 0),
        // Pure liquids: assume density of 1 g/mL (only water is used as a pure liquid).
        _ => amount / MolarMass,
    };

    public override string ToString() => $"{Name} ({Formula})";
}
