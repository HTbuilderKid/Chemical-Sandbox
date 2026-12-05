namespace ChemicalSandbox.Core.Chemistry;

/// <summary>Standard atomic masses (g/mol) of the elements used by the sandbox.</summary>
public static class PeriodicTable
{
    private static readonly Dictionary<string, double> Masses = new()
    {
        ["H"] = 1.008,
        ["C"] = 12.011,
        ["N"] = 14.007,
        ["O"] = 15.999,
        ["Na"] = 22.990,
        ["Mg"] = 24.305,
        ["S"] = 32.06,
        ["Cl"] = 35.45,
        ["K"] = 39.098,
        ["Ca"] = 40.078,
        ["Mn"] = 54.938,
        ["Fe"] = 55.845,
        ["Cu"] = 63.546,
        ["Zn"] = 65.38,
        ["Ag"] = 107.868,
        ["I"] = 126.904,
        ["Ba"] = 137.327,
        ["Pb"] = 207.2,
    };

    public static bool IsKnown(string symbol) => Masses.ContainsKey(symbol);

    public static double AtomicMass(string symbol) =>
        Masses.TryGetValue(symbol, out var mass)
            ? mass
            : throw new ArgumentException($"Element '{symbol}' is not in the sandbox's periodic table.", nameof(symbol));
}
