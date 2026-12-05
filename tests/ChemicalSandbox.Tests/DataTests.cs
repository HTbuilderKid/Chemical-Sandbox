using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Tests;

/// <summary>Checks the scientific data itself: every equation must balance and every reference must exist.</summary>
public class DataTests
{
    public static TheoryData<string> ReactionIds()
    {
        var data = new TheoryData<string>();
        foreach (var r in TestData.Db.Reactions)
            data.Add(r.Id);
        return data;
    }

    [Fact]
    public void DataLoadsWithoutProblems()
    {
        Assert.InRange(TestData.Db.Chemicals.Count, 15, 40);
        Assert.InRange(TestData.Db.Reactions.Count, 15, 25);
    }

    [Theory]
    [MemberData(nameof(ReactionIds))]
    public void EveryReactionIsBalanced(string id)
    {
        var reaction = TestData.Db.Reactions.Single(r => r.Id == id);
        Assert.Empty(EquationBuilder.Imbalance(reaction, TestData.Db));
    }

    [Theory]
    [MemberData(nameof(ReactionIds))]
    public void EveryReactionHasTeachingText(string id)
    {
        var reaction = TestData.Db.Reactions.Single(r => r.Id == id);
        Assert.False(string.IsNullOrWhiteSpace(reaction.Explanation));
        Assert.False(string.IsNullOrWhiteSpace(reaction.Observation));
        Assert.NotEmpty(reaction.Effects);
    }

    [Fact]
    public void BuildsEquationText()
    {
        var reaction = TestData.Db.Reactions.Single(r => r.Id == "magnesium-hcl");
        Assert.Equal("Mg(s) + 2HCl(aq) → MgCl₂(aq) + H₂(g)", EquationBuilder.Build(reaction, TestData.Db));
    }

    [Fact]
    public void RejectsUnbalancedReaction()
    {
        var chemicals = TestData.Db.Chemicals;
        var bad = new Reaction
        {
            Id = "bad",
            Name = "Bad",
            Reactants = [new() { ChemicalId = "magnesium" }, new() { ChemicalId = "hydrochloric-acid" }],
            Products = [new() { Formula = "MgCl2", State = ChemicalState.Aqueous }, new() { Formula = "H2", State = ChemicalState.Gas }],
            Effects = [ReactionEffect.Bubbles],
        };
        var ex = Assert.Throws<InvalidDataException>(() => new ChemistryDatabase(chemicals, [bad], []));
        Assert.Contains("not balanced", ex.Message);
    }

    [Fact]
    public void RejectsUnknownChemicalInReaction()
    {
        var bad = new Reaction
        {
            Id = "bad",
            Reactants = [new() { ChemicalId = "unobtainium" }],
            Products = [new() { Formula = "H2", State = ChemicalState.Gas }],
        };
        Assert.Throws<InvalidDataException>(() => new ChemistryDatabase(TestData.Db.Chemicals, [bad], []));
    }

    [Theory]
    [InlineData("copper", "copper-sulfate")]   // by name, partial
    [InlineData("CuSO4", "copper-sulfate")]    // by plain formula
    [InlineData("CuSO₄", "copper-sulfate")]    // by display formula
    [InlineData("vinegar", "acetic-acid")]     // by common name
    public void SearchFindsChemicals(string query, string expectedId) =>
        Assert.Contains(CatalogSearch.Search(TestData.Db.Chemicals, query), c => c.Id == expectedId);

    [Fact]
    public void SearchListsExactFormulaFirst() =>
        Assert.Equal("copper", CatalogSearch.Search(TestData.Db.Chemicals, "Cu")[0].Id);

    [Fact]
    public void SearchFiltersByState()
    {
        var solids = CatalogSearch.Search(TestData.Db.Chemicals, "", ChemicalState.Solid);
        Assert.NotEmpty(solids);
        Assert.All(solids, c => Assert.Equal(ChemicalState.Solid, c.State));
    }
}
