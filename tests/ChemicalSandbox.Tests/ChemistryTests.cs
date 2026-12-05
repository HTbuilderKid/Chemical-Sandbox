using ChemicalSandbox.Core.Chemistry;

namespace ChemicalSandbox.Tests;

public class ChemistryTests
{
    [Theory]
    [InlineData("H2O", "H", 2, "O", 1)]
    [InlineData("Pb(NO3)2", "N", 2, "O", 6)]
    [InlineData("Ca(CH3COO)2", "C", 4, "H", 6)]
    [InlineData("Fe(OH)3", "O", 3, "H", 3)]
    public void CountsAtoms(string formula, string e1, int n1, string e2, int n2)
    {
        var atoms = FormulaParser.CountAtoms(formula);
        Assert.Equal(n1, atoms[e1]);
        Assert.Equal(n2, atoms[e2]);
    }

    [Theory]
    [InlineData("H2O", 18.015)]
    [InlineData("NaCl", 58.44)]
    [InlineData("CuSO4", 159.6)]
    [InlineData("NaHCO3", 84.0)]
    public void CalculatesMolarMass(string formula, double expected) =>
        Assert.Equal(expected, FormulaParser.MolarMass(formula), 1);

    [Theory]
    [InlineData("Xy2")]
    [InlineData("Ca(OH")]
    [InlineData("Ca)2")]
    [InlineData("")]
    public void RejectsBadFormulas(string formula) =>
        Assert.ThrowsAny<FormatException>(() => FormulaParser.CountAtoms(formula));

    [Theory]
    [InlineData("CuSO4", "CuSO₄")]
    [InlineData("Pb(NO3)2", "Pb(NO₃)₂")]
    [InlineData("2HCl", "2HCl")]
    [InlineData("Na2CO3", "Na₂CO₃")]
    public void FormatsSubscripts(string plain, string display)
    {
        Assert.Equal(display, FormulaFormatter.ToDisplay(plain));
        Assert.Equal(plain, FormulaFormatter.ToPlain(display));
    }

    [Theory]
    [InlineData(1.0, 0)]      // 1 mol of acid in 1 L
    [InlineData(0.001, 3)]
    [InlineData(0, 7)]        // neutral
    [InlineData(-0.01, 12)]   // 0.01 mol of base in 1 L
    [InlineData(10, 0)]       // clamped to the scale
    public void PhFromNetAcid(double netAcidMoles, double expectedPh) =>
        Assert.Equal(expectedPh, PhScale.FromNetAcid(netAcidMoles, 1), 2);

    [Fact]
    public void IndicatorColorsCoverTheWholeScale()
    {
        Assert.Equal(15, PhScale.IndicatorColors.Count);
        Assert.Equal("#EE1C25", PhScale.ColorFor(0));
        Assert.Equal("#462C83", PhScale.ColorFor(14));
        Assert.Equal("#462C83", PhScale.ColorFor(20));
    }

    [Fact]
    public void MixesColorsByWeight()
    {
        Assert.Equal("#808080", ColorMixer.Mix([("#000000", 1), ("#FFFFFF", 1)]));
        Assert.Equal("#FF0000", ColorMixer.Mix([("#FF0000", 1), ("#00FF00", 0)]));
        Assert.Null(ColorMixer.Mix([]));
    }
}
