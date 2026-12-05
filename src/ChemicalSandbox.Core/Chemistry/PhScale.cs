namespace ChemicalSandbox.Core.Chemistry;

/// <summary>Simplified pH model and universal-indicator colours.</summary>
public static class PhScale
{
    /// <summary>Universal indicator colours for pH 0 to 14.</summary>
    public static readonly IReadOnlyList<string> IndicatorColors =
    [
        "#EE1C25", "#F26724", "#F8C611", "#F5ED1C", "#B5D333",
        "#84C341", "#4DB848", "#33A94B", "#22B46B", "#0AB8B6",
        "#4690CD", "#3853A4", "#5A51A2", "#63459D", "#462C83",
    ];

    /// <summary>Indicator colour for any pH, blended between whole numbers.</summary>
    public static string ColorFor(double ph)
    {
        ph = Math.Clamp(ph, 0, 14);
        var low = (int)Math.Floor(ph);
        if (low >= 14)
            return IndicatorColors[14];
        return ColorMixer.Blend(IndicatorColors[low], IndicatorColors[low + 1], ph - low);
    }

    public static string Describe(double ph) => ph switch
    {
        < 3 => "Strongly acidic",
        < 6.5 => "Acidic",
        <= 7.5 => "Neutral",
        <= 11 => "Basic (alkaline)",
        _ => "Strongly basic (alkaline)",
    };

    /// <summary>
    /// Net acidity of a solution in mol/L: positive for acids ([H⁺]), negative for bases (−[OH⁻]).
    /// Mixing then becomes simple addition of moles.
    /// </summary>
    public static double NetAcidity(double ph) => Math.Pow(10, -ph) - Math.Pow(10, ph - 14);

    /// <summary>
    /// pH from the net acid moles in a total volume. Includes water's own ions, so tiny amounts
    /// of acid or base give values close to 7.
    /// </summary>
    public static double FromNetAcid(double netMoles, double volumeLitres)
    {
        if (volumeLitres <= 0)
            return 7;
        var c = netMoles / volumeLitres;
        var hydrogen = (c + Math.Sqrt(c * c + 4e-14)) / 2;
        return Math.Clamp(-Math.Log10(hydrogen), 0, 14);
    }
}
