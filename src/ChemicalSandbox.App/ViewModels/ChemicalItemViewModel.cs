using System.Windows.Media;
using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.App.ViewModels;

public sealed record HazardViewModel(string Code, string Name)
{
    /// <summary>Short label for the placeholder diamond, e.g. "05".</summary>
    public string ShortCode => Code.Replace("GHS", "");
}

/// <summary>A chemical as shown in the catalog list and details panel.</summary>
public sealed class ChemicalItemViewModel(Chemical chemical)
{
    public Chemical Chemical => chemical;
    public string Id => chemical.Id;
    public string Name => chemical.Name;
    public string Formula => FormulaFormatter.ToDisplay(chemical.Formula);
    public string Subtitle => chemical.CommonName is { } common ? $"{chemical.Name} · {common}" : chemical.Name;
    public string StateSymbol => FormulaFormatter.StateSymbol(chemical.State);
    public string Category => chemical.Category;
    public string Description => chemical.Description;
    public string Unit => chemical.Unit;
    public double DefaultAmount => chemical.DefaultAmount;
    public Brush Swatch => Ui.Brush(chemical.Color);

    public string Details
    {
        get
        {
            var state = FormulaFormatter.StateName(chemical.State);
            if (chemical.Concentration is { } c)
                state += $" · {c:0.0#} mol/L";
            return $"{state} · {chemical.MolarMass:0.00} g/mol";
        }
    }

    public IReadOnlyList<HazardViewModel> Hazards { get; } =
        chemical.Hazards.Select(code => new HazardViewModel(code, GhsHazards.Describe(code))).ToList();
}
