using ChemicalSandbox.Core.Lab;
using ChemicalSandbox.Core.Persistence;

namespace ChemicalSandbox.Tests;

public class LabSessionTests
{
    [Fact]
    public void AddingTheSameChemicalTwiceMergesIt()
    {
        var lab = TestData.NewSession();
        lab.Add("hydrochloric-acid", 20);
        lab.Add("hydrochloric-acid", 30);
        Assert.Single(lab.Items);
        Assert.Equal(50, lab.TotalVolumeMl);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(double.NaN)]
    public void RejectsBadAmounts(double amount) =>
        Assert.False(TestData.NewSession().Add("water", amount).Success);

    [Fact]
    public void BeakerCannotOverflow()
    {
        var lab = TestData.NewSession();
        Assert.True(lab.Add("water", 200).Success);
        var result = lab.Add("water", 60);
        Assert.False(result.Success);
        Assert.Contains("50", result.Message);
    }

    [Fact]
    public void LimitsSolids() =>
        Assert.False(TestData.NewSession().Add("copper", LabSession.MaxSolidGrams + 1).Success);

    [Fact]
    public void LimitsNumberOfSubstances()
    {
        var lab = TestData.NewSession();
        var ids = TestData.Db.Chemicals.Where(c => !c.IsMeasuredByMass).Take(LabSession.MaxSubstances + 1).Select(c => c.Id).ToList();
        foreach (var id in ids.Take(LabSession.MaxSubstances))
            Assert.True(lab.Add(id, 10).Success);
        Assert.False(lab.Add(ids[^1], 10).Success);
    }

    [Fact]
    public void BeakerIsLockedAfterAReaction()
    {
        var lab = TestData.NewSession();
        lab.Add("silver-nitrate", 50);
        lab.Add("sodium-chloride", 10);
        lab.Mix();
        Assert.True(lab.HasReacted);
        Assert.False(lab.Add("water", 10).Success);
        Assert.False(lab.Remove("silver-nitrate").Success);

        lab.Clear();
        Assert.False(lab.HasReacted);
        Assert.True(lab.Add("water", 10).Success);
    }

    [Fact]
    public void ChangingContentsClearsANonReactionResult()
    {
        var lab = TestData.NewSession();
        lab.Add("copper", 2);
        lab.Add("hydrochloric-acid", 50);
        lab.Mix();
        Assert.Equal(ResultKind.NoReaction, lab.LastResult!.Kind);
        lab.Add("water", 10);
        Assert.Null(lab.LastResult);
    }

    [Fact]
    public void AppearanceShowsPrecipitateAndColour()
    {
        var lab = TestData.NewSession();
        lab.Add("copper-sulfate", 50);
        var before = lab.GetAppearance();
        Assert.Equal("#2F7FD8", before.LiquidColor);
        Assert.Equal(0.2, before.FillFraction, 3);

        lab.Add("sodium-hydroxide", 100);
        lab.Mix();
        var after = lab.GetAppearance();
        Assert.Equal("#4FA3E0", after.PrecipitateColor);
        Assert.Equal("#D6EAF5", after.LiquidColor);
    }

    [Fact]
    public void SolidShrinksWhenUsedUp()
    {
        var lab = TestData.NewSession();
        lab.Add("magnesium", 0.1);
        lab.Add("hydrochloric-acid", 100);
        lab.Mix();
        Assert.Equal(0, lab.GetAppearance().SolidRemaining, 3);
    }

    [Fact]
    public void RecordRoundTrip()
    {
        var lab = TestData.NewSession();
        lab.SetHeat(true);
        lab.Add("sodium-bicarbonate", 3);
        lab.Mix();
        var record = lab.CreateRecord();
        Assert.Equal(ResultKind.Reaction, record.ResultKind);
        Assert.Equal("baking-soda-heat", record.ReactionId);
        Assert.Equal("NaHCO₃", record.Name);

        var other = TestData.NewSession();
        Assert.True(other.Load(record).Success);
        Assert.True(other.HeatOn);
        Assert.Equal(3, other.Items.Single().Amount);
        Assert.Null(other.LastResult);
    }

    [Fact]
    public void LoadSkipsUnknownChemicals()
    {
        var lab = TestData.NewSession();
        var record = new ExperimentRecord { Name = "Old", Items = [new() { ChemicalId = "unobtainium", Amount = 1 }, new() { ChemicalId = "water", Amount = 10 }] };
        var result = lab.Load(record);
        Assert.Contains("1 item", result.Message);
        Assert.Single(lab.Items);
    }
}

public class AppearanceTests
{
    [Fact]
    public void PhWhilePouringAccountsForNeutralization()
    {
        // 50 mL of 0.8 M vinegar is 0.040 mol; 20 mL of 1 M NaOH neutralizes only half of it, so it stays acidic.
        var lab = TestData.NewSession();
        lab.Add("acetic-acid", 50);
        lab.Add("sodium-hydroxide", 20);
        Assert.InRange(lab.GetAppearance().Ph!.Value, 2, 6.5);
    }

    [Fact]
    public void DisplacedMetalTintsTheSolid()
    {
        var lab = TestData.NewSession();
        lab.Add("iron", 2);
        lab.Add("copper-sulfate", 50);
        lab.Mix();
        var a = lab.GetAppearance();
        Assert.Equal("#B5562F", a.DepositColor);
        Assert.NotEqual("#5B5E63", a.SolidColor);
    }
}
