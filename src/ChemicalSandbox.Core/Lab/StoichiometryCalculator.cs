using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Lab;

/// <summary>Finds the limiting reactant and how much product forms (Feature 8).</summary>
public static class StoichiometryCalculator
{
    public static StoichiometryResult Calculate(Reaction reaction, IReadOnlyList<BeakerItem> items, ChemistryDatabase db)
    {
        var available = reaction.Reactants
            .Select(r =>
            {
                var chemical = db.Get(r.ChemicalId);
                var amount = items.Where(i => i.ChemicalId == r.ChemicalId).Sum(i => i.Amount);
                return (Reactant: r, Chemical: chemical, Amount: amount, Moles: chemical.ToMoles(amount));
            })
            .ToList();

        // The "extent" is how many times the equation can run: the smallest moles / coefficient.
        var extent = available.Min(a => a.Moles / a.Reactant.Coefficient);
        var limitingIndex = available.FindIndex(a => a.Moles / a.Reactant.Coefficient <= extent);

        var reactants = available
            .Select((a, index) => new ReactantUsage(
                a.Chemical,
                a.Reactant.Coefficient,
                a.Amount,
                a.Moles,
                Math.Min(a.Moles, a.Reactant.Coefficient * extent),
                index == limitingIndex))
            .ToList();

        var products = reaction.Products
            .Select(p => new ProductAmount(p, p.Coefficient * extent))
            .ToList();

        return new StoichiometryResult(reactants, products, extent);
    }
}
