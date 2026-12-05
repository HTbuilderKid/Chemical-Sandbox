using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Lab;

/// <summary>Decides what happens when the beaker is mixed (Features 6, 7, 9 and 10).</summary>
public sealed class ReactionEngine(ChemistryDatabase db)
{
    public ChemistryDatabase Database => db;

    public ReactionResult Evaluate(IReadOnlyList<BeakerItem> items, bool heatOn)
    {
        var present = items.Where(i => i.Amount > 0).Select(i => i.ChemicalId).Distinct().ToList();
        if (present.Count == 0)
        {
            return new ReactionResult
            {
                Kind = ResultKind.Empty,
                Title = "The beaker is empty",
                Message = "Add chemicals from the catalog, then press Mix.",
            };
        }

        var reactive = present.Where(id => !db.Get(id).IsSolvent).ToHashSet();
        var phBefore = EstimatePh(items, null);

        // Reactions whose reactants are all in the beaker. Reactions with more reactants are checked first,
        // so "A + B" wins over a reaction of A on its own.
        var candidates = db.Reactions
            .Where(r => r.Reactants.All(x => reactive.Contains(x.ChemicalId)))
            .OrderByDescending(r => r.Reactants.Count)
            .ToList();

        var reaction = candidates.FirstOrDefault(r => ConditionsMet(r, reactive, heatOn));
        if (reaction is not null)
            return ReactionHappened(reaction, items);

        if (candidates.Count > 0)
        {
            var blocked = candidates[0];
            return new ReactionResult
            {
                Kind = ResultKind.ConditionsNotMet,
                Title = "Nothing happens yet",
                Message = $"{blocked.Name} needs the right conditions.",
                Hint = blocked.Conditions.Hint ?? DefaultHint(blocked),
                Ph = phBefore,
            };
        }

        if (reactive.Count <= 1)
        {
            var message = reactive.Count == 0
                ? "There is only water in the beaker."
                : $"{db.Get(reactive.First()).Name} has nothing to react with.";
            return new ReactionResult
            {
                Kind = ResultKind.NothingToReact,
                Title = "Nothing to react with",
                Message = message,
                Hint = "Add a second substance. Water only dilutes; it is not counted as a reactant.",
                Ph = phBefore,
            };
        }

        var ids = reactive.ToList();
        var notes = new List<NoReactionRule>();
        var allChecked = true;
        for (var i = 0; i < ids.Count && allChecked; i++)
        {
            for (var j = i + 1; j < ids.Count; j++)
            {
                var rule = FindNoReactionRule(ids[i], ids[j]);
                if (rule is null)
                {
                    allChecked = false;
                    break;
                }
                notes.Add(rule);
            }
        }

        if (allChecked)
        {
            return new ReactionResult
            {
                Kind = ResultKind.NoReaction,
                Title = "No reaction",
                Message = "These substances do not react with each other. They simply mix.",
                NoReactionNotes = notes,
                Ph = phBefore,
            };
        }

        return new ReactionResult
        {
            Kind = ResultKind.NotIncluded,
            Title = "Not included in this simulation",
            Message = "Chemical Sandbox has no verified data for this combination.",
            Hint = "This does not mean nothing would happen in a real lab. Only checked reactions are simulated.",
            Ph = phBefore,
        };
    }

    /// <summary>
    /// Simplified pH: each solution adds its acid (or base) to the total, scaled by how much of it is left
    /// after the reaction. Products are treated as neutral.
    /// </summary>
    public double? EstimatePh(IReadOnlyList<BeakerItem> items, StoichiometryResult? stoichiometry)
    {
        double volumeLitres = 0, netAcidMoles = 0;
        foreach (var item in items)
        {
            var chemical = db.Get(item.ChemicalId);
            if (chemical.IsMeasuredByMass)
                continue;
            var litres = item.Amount / 1000.0;
            volumeLitres += litres;
            if (chemical.Ph is not { } ph)
                continue;
            var remaining = stoichiometry?.Reactants.FirstOrDefault(r => r.Chemical.Id == chemical.Id)?.FractionRemaining ?? 1;
            netAcidMoles += PhScale.NetAcidity(ph) * litres * remaining;
        }
        return volumeLitres <= 0 ? null : PhScale.FromNetAcid(netAcidMoles, volumeLitres);
    }

    private ReactionResult ReactionHappened(Reaction reaction, IReadOnlyList<BeakerItem> items)
    {
        var stoichiometry = StoichiometryCalculator.Calculate(reaction, items, db);
        return new ReactionResult
        {
            Kind = ResultKind.Reaction,
            Title = reaction.Name,
            Message = reaction.Observation,
            Reaction = reaction,
            Equation = EquationBuilder.Build(reaction, db),
            EquationConditions = EquationBuilder.DescribeConditions(reaction, db),
            Stoichiometry = stoichiometry,
            Ph = EstimatePh(items, stoichiometry),
        };
    }

    private static bool ConditionsMet(Reaction reaction, HashSet<string> present, bool heatOn)
    {
        var c = reaction.Conditions;
        if (c.RequiresHeat && !heatOn)
            return false;
        return c.CatalystIds.Count == 0 || c.CatalystIds.Any(present.Contains);
    }

    private string DefaultHint(Reaction reaction)
    {
        var parts = new List<string>();
        if (reaction.Conditions.RequiresHeat)
            parts.Add("turn on the hot plate");
        if (reaction.Conditions.CatalystIds.Count > 0)
            parts.Add("add a catalyst (" + string.Join(" or ", reaction.Conditions.CatalystIds.Select(id => db.Get(id).Name)) + ")");
        return "Try to " + string.Join(" and ", parts) + ".";
    }

    private NoReactionRule? FindNoReactionRule(string a, string b) =>
        db.NoReactions.FirstOrDefault(r => r.ChemicalIds.Contains(a) && r.ChemicalIds.Contains(b));
}
