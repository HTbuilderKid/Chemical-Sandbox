namespace ChemicalSandbox.Core.Chemistry;

/// <summary>
/// Reads formulas such as "Ca(CH3COO)2" into element counts. Used to calculate molar masses
/// and to check that every equation is balanced.
/// </summary>
public static class FormulaParser
{
    public static Dictionary<string, int> CountAtoms(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
            throw new FormatException("Formula is empty.");

        var stack = new Stack<Dictionary<string, int>>();
        stack.Push([]);
        var i = 0;

        while (i < formula.Length)
        {
            var c = formula[i];
            if (c == '(')
            {
                stack.Push([]);
                i++;
            }
            else if (c == ')')
            {
                if (stack.Count == 1)
                    throw new FormatException($"Unmatched ')' in '{formula}'.");
                i++;
                var multiplier = ReadNumber(formula, ref i);
                var group = stack.Pop();
                foreach (var (element, count) in group)
                    Add(stack.Peek(), element, count * multiplier);
            }
            else if (char.IsUpper(c))
            {
                var start = i++;
                while (i < formula.Length && char.IsLower(formula[i]))
                    i++;
                var symbol = formula[start..i];
                if (!PeriodicTable.IsKnown(symbol))
                    throw new FormatException($"Unknown element '{symbol}' in '{formula}'.");
                Add(stack.Peek(), symbol, ReadNumber(formula, ref i));
            }
            else
            {
                throw new FormatException($"Unexpected character '{c}' in '{formula}'.");
            }
        }

        if (stack.Count != 1)
            throw new FormatException($"Unmatched '(' in '{formula}'.");
        return stack.Pop();
    }

    public static double MolarMass(string formula) =>
        CountAtoms(formula).Sum(pair => PeriodicTable.AtomicMass(pair.Key) * pair.Value);

    private static int ReadNumber(string text, ref int i)
    {
        var start = i;
        while (i < text.Length && char.IsDigit(text[i]))
            i++;
        return i == start ? 1 : int.Parse(text[start..i]);
    }

    private static void Add(Dictionary<string, int> counts, string element, int count) =>
        counts[element] = counts.GetValueOrDefault(element) + count;
}
