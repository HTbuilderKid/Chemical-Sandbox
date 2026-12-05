using System.Text;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Chemistry;

/// <summary>Turns plain formulas into display text, e.g. "CuSO4" into "CuSO₄".</summary>
public static class FormulaFormatter
{
    private const string Subscripts = "₀₁₂₃₄₅₆₇₈₉";

    /// <summary>Makes digits that follow an element or ')' into subscripts. Leading coefficients stay normal.</summary>
    public static string ToDisplay(string formula)
    {
        var sb = new StringBuilder(formula.Length);
        for (var i = 0; i < formula.Length; i++)
        {
            var c = formula[i];
            var previous = i > 0 ? sb[^1] : ' ';
            var isSubscript = char.IsDigit(c)
                && (char.IsLetter(previous) || previous == ')' || Subscripts.Contains(previous));
            sb.Append(isSubscript ? Subscripts[c - '0'] : c);
        }
        return sb.ToString();
    }

    /// <summary>Turns display text back into plain text, so a search for "CuSO4" also matches "CuSO₄".</summary>
    public static string ToPlain(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            var index = Subscripts.IndexOf(c);
            sb.Append(index >= 0 ? (char)('0' + index) : c);
        }
        return sb.ToString();
    }

    public static string StateSymbol(ChemicalState state) => state switch
    {
        ChemicalState.Solid => "(s)",
        ChemicalState.Liquid => "(l)",
        ChemicalState.Gas => "(g)",
        ChemicalState.Aqueous => "(aq)",
        _ => "",
    };

    public static string StateName(ChemicalState state) => state switch
    {
        ChemicalState.Solid => "Solid",
        ChemicalState.Liquid => "Liquid",
        ChemicalState.Gas => "Gas",
        ChemicalState.Aqueous => "Solution",
        _ => "",
    };

    /// <summary>One side of an equation term, e.g. "2HCl(aq)".</summary>
    public static string Term(int coefficient, string formula, ChemicalState state) =>
        (coefficient == 1 ? "" : coefficient.ToString()) + ToDisplay(formula) + StateSymbol(state);
}
