using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Chemistry;

/// <summary>Builds display equations and checks that they balance (Feature 7).</summary>
public static class EquationBuilder
{
    /// <summary>e.g. "Mg(s) + 2HCl(aq) → MgCl₂(aq) + H₂(g)".</summary>
    public static string Build(Reaction reaction, ChemistryDatabase db)
    {
        var left = reaction.Reactants.Select(r =>
        {
            var chemical = db.Get(r.ChemicalId);
            return FormulaFormatter.Term(r.Coefficient, chemical.Formula, chemical.State);
        });
        var right = reaction.Products.Select(p => FormulaFormatter.Term(p.Coefficient, p.Formula, p.State));
        return string.Join(" + ", left) + " → " + string.Join(" + ", right);
    }

    /// <summary>Text for the conditions above the arrow, e.g. "heat" or "catalyst: KI or MnO₂". Null if none.</summary>
    public static string? DescribeConditions(Reaction reaction, ChemistryDatabase db)
    {
        var parts = new List<string>();
        if (reaction.Conditions.RequiresHeat)
            parts.Add("heat");
        if (reaction.Conditions.CatalystIds.Count > 0)
        {
            var names = reaction.Conditions.CatalystIds.Select(id => FormulaFormatter.ToDisplay(db.Get(id).Formula));
            parts.Add("catalyst: " + string.Join(" or ", names));
        }
        return parts.Count == 0 ? null : string.Join(", ", parts);
    }

    /// <summary>Atoms on the reactant side minus atoms on the product side. Empty when balanced.</summary>
    public static Dictionary<string, int> Imbalance(Reaction reaction, ChemistryDatabase db)
    {
        var totals = new Dictionary<string, int>();
        foreach (var r in reaction.Reactants)
            AddAtoms(totals, db.Get(r.ChemicalId).Formula, r.Coefficient);
        foreach (var p in reaction.Products)
            AddAtoms(totals, p.Formula, -p.Coefficient);
        return totals.Where(t => t.Value != 0).ToDictionary(t => t.Key, t => t.Value);
    }

    public static bool IsBalanced(Reaction reaction, ChemistryDatabase db) => Imbalance(reaction, db).Count == 0;

    private static void AddAtoms(Dictionary<string, int> totals, string formula, int multiplier)
    {
        foreach (var (element, count) in FormulaParser.CountAtoms(formula))
            totals[element] = totals.GetValueOrDefault(element) + count * multiplier;
    }
}
