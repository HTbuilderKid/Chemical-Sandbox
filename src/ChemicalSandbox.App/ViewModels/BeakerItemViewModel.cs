using System.Windows.Media;
using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Lab;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.App.ViewModels;

/// <summary>A chip in the "In the beaker" list.</summary>
public sealed class BeakerItemViewModel(BeakerItem item, Chemical chemical)
{
    public string ChemicalId => item.ChemicalId;
    public string Formula => FormulaFormatter.ToDisplay(chemical.Formula);
    public string Name => chemical.Name;
    public string AmountText => Ui.Amount(item.Amount, chemical.Unit);
    public string MolesText => $"{Ui.Sig(chemical.ToMoles(item.Amount))} mol";
    public Brush Swatch => Ui.Brush(chemical.Color);
    public string ToolTip => $"{chemical.Name}: {AmountText} = {MolesText}";
}
