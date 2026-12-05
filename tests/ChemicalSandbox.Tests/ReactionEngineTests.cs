using ChemicalSandbox.Core.Lab;

namespace ChemicalSandbox.Tests;

public class ReactionEngineTests
{
    [Fact]
    public void EmptyBeaker() => Assert.Equal(ResultKind.Empty, TestData.Mix().Kind);

    [Fact]
    public void FindsReactionInAnyOrder()
    {
        var a = TestData.Mix(("magnesium", 1), ("hydrochloric-acid", 50));
        var b = TestData.Mix(("hydrochloric-acid", 50), ("magnesium", 1));
        Assert.Equal(ResultKind.Reaction, a.Kind);
        Assert.Equal("magnesium-hcl", a.Reaction!.Id);
        Assert.Equal(a.Reaction.Id, b.Reaction!.Id);
    }

    [Fact]
    public void WaterIsIgnoredAsAReactant()
    {
        var result = TestData.Mix(("water", 100), ("silver-nitrate", 20), ("sodium-chloride", 20));
        Assert.Equal("silver-chloride", result.Reaction!.Id);
    }

    [Fact]
    public void OneSubstanceHasNothingToReactWith() =>
        Assert.Equal(ResultKind.NothingToReact, TestData.Mix(("water", 50), ("copper", 2)).Kind);

    [Fact]
    public void VerifiedNoReaction()
    {
        var result = TestData.Mix(("copper", 2), ("hydrochloric-acid", 50));
        Assert.Equal(ResultKind.NoReaction, result.Kind);
        Assert.Single(result.NoReactionNotes);
    }

    [Fact]
    public void UnknownCombinationIsNotIncluded() =>
        Assert.Equal(ResultKind.NotIncluded, TestData.Mix(("iron-chloride", 20), ("potassium-iodide", 20)).Kind);

    [Fact]
    public void NoReactionNeedsEveryPairChecked() =>
        // Cu + HCl is checked, but Cu + KI and HCl + KI are not.
        Assert.Equal(ResultKind.NotIncluded, TestData.Mix(("copper", 2), ("hydrochloric-acid", 50), ("potassium-iodide", 10)).Kind);

    [Fact]
    public void PeroxideNeedsACatalyst()
    {
        var without = TestData.Mix(("hydrogen-peroxide", 50));
        Assert.Equal(ResultKind.ConditionsNotMet, without.Kind);
        Assert.Contains("catalyst", without.Hint);

        var withKi = TestData.Mix(("hydrogen-peroxide", 50), ("potassium-iodide", 5));
        Assert.Equal("peroxide-decomposition", withKi.Reaction!.Id);

        var withMnO2 = TestData.Mix(("hydrogen-peroxide", 50), ("manganese-dioxide", 1));
        Assert.Equal("peroxide-decomposition", withMnO2.Reaction!.Id);
    }

    [Fact]
    public void CatalystIsNotUsedUp()
    {
        var result = TestData.Mix(("hydrogen-peroxide", 50), ("manganese-dioxide", 1));
        Assert.DoesNotContain(result.Stoichiometry!.Reactants, r => r.Chemical.Id == "manganese-dioxide");
    }

    [Fact]
    public void BakingSodaNeedsHeat()
    {
        Assert.Equal(ResultKind.ConditionsNotMet, TestData.Mix(false, ("sodium-bicarbonate", 2)).Kind);
        Assert.Equal("baking-soda-heat", TestData.Mix(true, ("sodium-bicarbonate", 2)).Reaction!.Id);
    }

    [Fact]
    public void TwoReactantReactionWinsOverDecomposition()
    {
        var result = TestData.Mix(true, ("sodium-bicarbonate", 2), ("acetic-acid", 50));
        Assert.Equal("baking-soda-vinegar", result.Reaction!.Id);
    }

    [Fact]
    public void FindsLimitingReactantAndYield()
    {
        // 50 mL of 1.0 M HCl = 0.050 mol. 0.243 g Mg = 0.0100 mol, which needs only 0.020 mol HCl.
        var result = TestData.Mix(("magnesium", 0.24305), ("hydrochloric-acid", 50));
        var s = result.Stoichiometry!;
        Assert.Equal("magnesium", s.Limiting!.Chemical.Id);
        Assert.Equal(0.010, s.Extent, 4);

        var hcl = s.Reactants.Single(r => r.Chemical.Id == "hydrochloric-acid");
        Assert.Equal(0.050, hcl.MolesAvailable, 4);
        Assert.Equal(0.020, hcl.MolesUsed, 4);
        Assert.Equal(0.030, hcl.MolesRemaining, 4);

        var hydrogen = s.Products.Single(p => p.Product.Formula == "H2");
        Assert.Equal(0.010, hydrogen.Moles, 4);
        Assert.Equal(0.0202, hydrogen.Grams, 3);
    }

    [Fact]
    public void EqualNeutralizationIsNeutral()
    {
        var result = TestData.Mix(("hydrochloric-acid", 50), ("sodium-hydroxide", 50));
        Assert.Equal(7, result.Ph!.Value, 1);
    }

    [Fact]
    public void ExcessBaseGivesBasicPh()
    {
        // 0.040 mol vinegar acid + 0.050 mol NaOH leaves 0.010 mol OH⁻ in 0.1 L, so pOH 1 and pH 13.
        var result = TestData.Mix(("acetic-acid", 50), ("sodium-hydroxide", 50));
        Assert.Equal(13, result.Ph!.Value, 1);
    }

    [Fact]
    public void AcidAloneIsAcidic()
    {
        var result = TestData.Mix(("hydrochloric-acid", 10), ("water", 90));
        Assert.Equal(1, result.Ph!.Value, 1);
    }

    [Fact]
    public void SolidsOnlyHaveNoPh() => Assert.Null(TestData.Mix(("copper", 2), ("iron", 2)).Ph);
}
