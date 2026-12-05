using System.Windows.Media;
using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Lab;

namespace ChemicalSandbox.App.ViewModels;

public sealed record ReactantRowViewModel(string Formula, string Name, string Amount, string Available, string Used, string Left, bool IsLimiting);

public sealed record ProductRowViewModel(string Formula, string Name, string State, string Moles, string Mass, Brush? Swatch);

/// <summary>Everything in the Results tab. Built fresh from each <see cref="ReactionResult"/>.</summary>
public sealed class ResultViewModel
{
    /// <summary>The "ready" state shown before anything is mixed.</summary>
    public ResultViewModel()
    {
        Title = "Ready to experiment";
        Message = "Pick chemicals from the catalog, add them to the beaker, then press Mix.";
        Hint = "Tip: double-click a chemical to add its default amount.";
        (StatusColor, StatusGlyph) = Ui.Status(null);
    }

    public ResultViewModel(ReactionResult result)
    {
        Kind = result.Kind;
        Title = result.Title;
        Message = result.Message;
        Hint = result.Hint;
        Equation = result.Equation;
        EquationConditions = result.EquationConditions;
        (StatusColor, StatusGlyph) = Ui.Status(result.Kind);

        if (result.Reaction is { } reaction)
        {
            ReactionType = reaction.Type;
            Explanation = reaction.Explanation;
            FunFact = reaction.FunFact;
        }

        NoReactionNotes = result.NoReactionNotes.Select(n => n.Explanation).ToList();

        if (result.Stoichiometry is { } s)
        {
            Reactants = s.Reactants.Select(r => new ReactantRowViewModel(
                FormulaFormatter.ToDisplay(r.Chemical.Formula),
                r.Chemical.Name,
                Ui.Amount(r.Amount, r.Chemical.Unit),
                Ui.Sig(r.MolesAvailable),
                Ui.Sig(r.MolesUsed),
                Ui.Sig(r.MolesRemaining),
                r.IsLimiting)).ToList();

            Products = s.Products.Select(p => new ProductRowViewModel(
                FormulaFormatter.ToDisplay(p.Product.Formula),
                p.Product.Name,
                FormulaFormatter.StateName(p.Product.State).ToLowerInvariant(),
                Ui.Sig(p.Moles),
                $"{Ui.Sig(p.Grams)} g",
                p.Product.Color is { } c ? Ui.Brush(c) : null)).ToList();

            if (s.Limiting is { } limiting)
            {
                var formula = FormulaFormatter.ToDisplay(limiting.Chemical.Formula);
                var leftovers = s.Reactants.Where(r => !r.IsLimiting && r.MolesRemaining > 1e-9)
                    .Select(r => $"{Ui.Sig(r.MolesRemaining)} mol of {FormulaFormatter.ToDisplay(r.Chemical.Formula)}")
                    .ToList();
                LimitingText = $"{formula} is the limiting reactant: it runs out first and decides how much product forms."
                    + (leftovers.Count > 0 ? $" Left over: {string.Join(", ", leftovers)}." : " Nothing is left over.");
            }
        }
    }

    public ResultKind? Kind { get; }
    public string Title { get; }
    public string Message { get; }
    public string? Hint { get; }
    public string StatusColor { get; }
    public string StatusGlyph { get; }
    public Brush StatusBrush => Ui.Brush(StatusColor);

    /// <summary>The status colour at low opacity, for the banner background.</summary>
    public Brush StatusBackground
    {
        get
        {
            var color = Ui.ToColor(StatusColor);
            color.A = 0x26;
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }

    public string? ReactionType { get; }
    public string? Equation { get; }
    public string? EquationConditions { get; }
    public string? Explanation { get; }
    public string? FunFact { get; }
    public string? LimitingText { get; }
    public IReadOnlyList<ReactantRowViewModel> Reactants { get; } = [];
    public IReadOnlyList<ProductRowViewModel> Products { get; } = [];
    public IReadOnlyList<string> NoReactionNotes { get; } = [];

    public bool HasAmounts => Products.Count > 0;
}
