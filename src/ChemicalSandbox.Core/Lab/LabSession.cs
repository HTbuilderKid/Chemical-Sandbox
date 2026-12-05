using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Models;
using ChemicalSandbox.Core.Persistence;

namespace ChemicalSandbox.Core.Lab;

/// <summary>Result of an action such as adding a chemical.</summary>
public sealed record OperationResult(bool Success, string Message)
{
    public static OperationResult Ok(string message) => new(true, message);
    public static OperationResult Fail(string message) => new(false, message);
}

/// <summary>
/// The current experiment: what is in the beaker, the hot plate and the last result.
/// The interface calls this class and redraws from it; all rules live here so they can be tested.
/// </summary>
public sealed class LabSession(ReactionEngine engine)
{
    public const double MaxVolumeMl = 250;
    public const double MaxSolidGrams = 50;
    public const int MaxSubstances = 6;

    private readonly List<BeakerItem> _items = [];

    public ChemistryDatabase Database => engine.Database;
    public IReadOnlyList<BeakerItem> Items => _items;
    public bool HeatOn { get; private set; }
    public ReactionResult? LastResult { get; private set; }

    /// <summary>After a reaction the contents have changed, so the beaker must be reset before adding more.</summary>
    public bool HasReacted => LastResult?.Kind == ResultKind.Reaction;

    public double TotalVolumeMl => _items.Where(i => !Database.Get(i.ChemicalId).IsMeasuredByMass).Sum(i => i.Amount);
    public double TotalSolidGrams => _items.Where(i => Database.Get(i.ChemicalId).IsMeasuredByMass).Sum(i => i.Amount);

    public OperationResult Add(string chemicalId, double amount)
    {
        if (HasReacted)
            return OperationResult.Fail("The reaction is finished. Reset the beaker to start a new experiment.");
        if (Database.Find(chemicalId) is not { } chemical)
            return OperationResult.Fail($"Unknown chemical '{chemicalId}'.");
        if (double.IsNaN(amount) || amount <= 0)
            return OperationResult.Fail("Enter an amount greater than zero.");

        var existing = _items.FindIndex(i => i.ChemicalId == chemicalId);
        if (existing < 0 && _items.Count >= MaxSubstances)
            return OperationResult.Fail($"The beaker can hold up to {MaxSubstances} different substances.");

        if (chemical.IsMeasuredByMass)
        {
            var space = MaxSolidGrams - TotalSolidGrams;
            if (amount > space + 1e-9)
                return OperationResult.Fail($"Up to {MaxSolidGrams:0} g of solids fit in the beaker. Only {Math.Max(0, space):0.##} g more can be added.");
        }
        else
        {
            var space = MaxVolumeMl - TotalVolumeMl;
            if (amount > space + 1e-9)
                return OperationResult.Fail($"The beaker holds {MaxVolumeMl:0} mL. Only {Math.Max(0, space):0.##} mL more can be added.");
        }

        if (existing >= 0)
            _items[existing] = _items[existing] with { Amount = _items[existing].Amount + amount };
        else
            _items.Add(new BeakerItem(chemicalId, amount));

        LastResult = null;
        return OperationResult.Ok($"Added {amount:0.##} {chemical.Unit} of {chemical.Name}.");
    }

    public OperationResult Remove(string chemicalId)
    {
        if (HasReacted)
            return OperationResult.Fail("The reaction is finished. Reset the beaker to start a new experiment.");
        var removed = _items.RemoveAll(i => i.ChemicalId == chemicalId);
        if (removed == 0)
            return OperationResult.Fail("That chemical is not in the beaker.");
        LastResult = null;
        return OperationResult.Ok($"Removed {Database.Get(chemicalId).Name}.");
    }

    public void SetHeat(bool on)
    {
        HeatOn = on;
        if (!HasReacted)
            LastResult = null;
    }

    public ReactionResult Mix()
    {
        LastResult = engine.Evaluate(_items, HeatOn);
        return LastResult;
    }

    /// <summary>Empties the beaker and clears the result. The hot plate stays as it is.</summary>
    public void Clear()
    {
        _items.Clear();
        LastResult = null;
    }

    public BeakerAppearance GetAppearance()
    {
        var liquids = _items.Select(i => (Item: i, Chemical: Database.Get(i.ChemicalId))).Where(x => !x.Chemical.IsMeasuredByMass).ToList();
        var solids = _items.Select(i => (Item: i, Chemical: Database.Get(i.ChemicalId))).Where(x => x.Chemical.IsMeasuredByMass).ToList();

        var volume = liquids.Sum(x => x.Item.Amount);
        var liquidColor = ColorMixer.Mix(liquids.Select(x => (x.Chemical.Color, x.Item.Amount)));
        var solidColor = ColorMixer.Mix(solids.Select(x => (x.Chemical.Color, x.Item.Amount)));
        var appearance = new BeakerAppearance
        {
            VolumeMl = volume,
            FillFraction = Math.Clamp(volume / MaxVolumeMl, 0, 1),
            LiquidColor = liquidColor,
            SolidColor = solidColor,
            // Uses the reaction that would happen, so the indicator is right while pouring (like a titration).
            Ph = (LastResult ?? engine.Evaluate(_items, HeatOn)).Ph,
        };

        if (LastResult is not { Kind: ResultKind.Reaction, Reaction: { } reaction, Stoichiometry: { } stoich })
            return appearance;

        var effects = reaction.Effects;
        var solidProducts = stoich.Products.Where(p => p.Product.State == ChemicalState.Solid && p.Moles > 0).ToList();
        var productColor = ColorMixer.Mix(solidProducts.Select(p => (p.Product.Color ?? "#FFFFFF", p.Grams)));

        // How much solid reactant is left, by mass.
        var solidStart = solids.Sum(x => x.Item.Amount);
        var solidLeft = solids.Sum(x =>
        {
            var usage = stoich.Reactants.FirstOrDefault(r => r.Chemical.Id == x.Chemical.Id);
            return x.Item.Amount * (usage?.FractionRemaining ?? 1);
        });

        return appearance with
        {
            LiquidColor = volume > 0 ? reaction.SolutionColorAfter ?? liquidColor : null,
            SolidRemaining = effects.Contains(ReactionEffect.DissolveSolid) && solidStart > 0 ? solidLeft / solidStart : 1,
            PrecipitateColor = effects.Contains(ReactionEffect.Precipitate) ? productColor : null,
            DepositColor = effects.Contains(ReactionEffect.Deposit) ? productColor : null,
            SolidColor = (solidColor, productColor) switch
            {
                // Metal coated with the metal that was displaced, e.g. iron turning copper-coloured.
                ({ } solid, { } deposit) when effects.Contains(ReactionEffect.Deposit) => ColorMixer.Blend(solid, deposit, 0.75),
                // A solid formed with no liquid (e.g. heating baking soda) replaces the original powder.
                (_, { } product) when volume <= 0 => product,
                _ => solidColor,
            },
            Ph = LastResult.Ph,
        };
    }

    /// <summary>A snapshot of the experiment for history and saved files (Features 14 and 15).</summary>
    public ExperimentRecord CreateRecord(string? name = null)
    {
        var result = LastResult;
        return new ExperimentRecord
        {
            Name = name ?? DescribeContents(),
            Items = _items.Select(i => new SavedItem { ChemicalId = i.ChemicalId, Amount = i.Amount }).ToList(),
            HeatOn = HeatOn,
            ResultKind = result?.Kind,
            ReactionId = result?.Reaction?.Id,
            Summary = result is null ? null : result.Equation ?? result.Title,
        };
    }

    /// <summary>Replaces the beaker contents with a saved experiment. Unknown chemicals are skipped.</summary>
    public OperationResult Load(ExperimentRecord record)
    {
        _items.Clear();
        LastResult = null;
        HeatOn = record.HeatOn;
        var skipped = 0;
        foreach (var item in record.Items)
        {
            if (!Add(item.ChemicalId, item.Amount).Success)
                skipped++;
        }
        return skipped == 0
            ? OperationResult.Ok($"Loaded \"{record.Name}\".")
            : OperationResult.Ok($"Loaded \"{record.Name}\", but {skipped} item(s) could not be added.");
    }

    /// <summary>e.g. "Mg + HCl".</summary>
    public string DescribeContents() =>
        _items.Count == 0
            ? "Empty beaker"
            : string.Join(" + ", _items.Select(i => FormulaFormatter.ToDisplay(Database.Get(i.ChemicalId).Formula)));
}
