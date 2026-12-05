namespace ChemicalSandbox.Core.Chemistry;

/// <summary>Names of the GHS hazard pictograms used in the catalog.</summary>
public static class GhsHazards
{
    private static readonly Dictionary<string, string> Names = new()
    {
        ["GHS01"] = "Explosive",
        ["GHS02"] = "Flammable",
        ["GHS03"] = "Oxidiser",
        ["GHS04"] = "Compressed gas",
        ["GHS05"] = "Corrosive",
        ["GHS06"] = "Acutely toxic",
        ["GHS07"] = "Harmful / irritant",
        ["GHS08"] = "Serious health hazard",
        ["GHS09"] = "Hazardous to the environment",
    };

    public static bool IsKnown(string code) => Names.ContainsKey(code);

    public static string Describe(string code) => Names.GetValueOrDefault(code, code);
}
