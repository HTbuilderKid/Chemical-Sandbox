using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Lab;

namespace ChemicalSandbox.Tests;

/// <summary>Loads the real data files once for all tests.</summary>
internal static class TestData
{
    public static readonly ChemistryDatabase Db = ChemistryDatabase.LoadDefault();

    public static LabSession NewSession() => new(new ReactionEngine(Db));

    public static ReactionResult Mix(params (string Id, double Amount)[] items) => Mix(false, items);

    public static ReactionResult Mix(bool heat, params (string Id, double Amount)[] items)
    {
        var engine = new ReactionEngine(Db);
        return engine.Evaluate(items.Select(i => new BeakerItem(i.Id, i.Amount)).ToList(), heat);
    }
}
