using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Data;

/// <summary>Search and filtering for the chemical catalog (Feature 12).</summary>
public static class CatalogSearch
{
    /// <summary>
    /// Finds chemicals whose name, common name, formula or category contains the query.
    /// Case is ignored, and "CuSO4" matches "CuSO₄". An exact formula match is listed first.
    /// </summary>
    public static IReadOnlyList<Chemical> Search(IEnumerable<Chemical> chemicals, string? query, ChemicalState? state = null)
    {
        var q = FormulaFormatter.ToPlain(query ?? "").Trim();
        var filtered = chemicals.Where(c => state is null || c.State == state);
        if (q.Length == 0)
            return filtered.ToList();

        return filtered
            .Where(c => Contains(c.Name, q) || Contains(c.CommonName, q) || Contains(c.Formula, q) || Contains(c.Category, q))
            .OrderByDescending(c => string.Equals(c.Formula, q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static bool Contains(string? text, string query) =>
        text is not null && text.Contains(query, StringComparison.OrdinalIgnoreCase);
}
