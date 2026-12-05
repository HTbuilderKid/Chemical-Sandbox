using ChemicalSandbox.Core.Lab;
using ChemicalSandbox.Core.Persistence;

namespace ChemicalSandbox.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "chemsandbox-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void SavesAndOpensExperimentFile()
    {
        var path = Path.Combine(_folder, "test" + ExperimentFile.Extension);
        var record = new ExperimentRecord
        {
            Name = "Golden rain",
            Items = [new() { ChemicalId = "lead-nitrate", Amount = 20 }, new() { ChemicalId = "potassium-iodide", Amount = 10 }],
            HeatOn = true,
            IndicatorOn = true,
            ResultKind = ResultKind.Reaction,
            ReactionId = "golden-rain",
            Notes = "Bright yellow",
        };

        ExperimentFile.Save(path, record);
        var loaded = ExperimentFile.Load(path);

        Assert.Equal(record.Id, loaded.Id);
        Assert.Equal("Golden rain", loaded.Name);
        Assert.Equal(2, loaded.Items.Count);
        Assert.Equal(20, loaded.Items[0].Amount);
        Assert.True(loaded.HeatOn);
        Assert.True(loaded.IndicatorOn);
        Assert.Equal(ResultKind.Reaction, loaded.ResultKind);
        Assert.Equal("Bright yellow", loaded.Notes);
        Assert.Contains("\"resultKind\": \"reaction\"", File.ReadAllText(path));
    }

    [Fact]
    public void RejectsInvalidFile()
    {
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, "bad.chemlab");
        File.WriteAllText(path, "not json");
        Assert.Throws<InvalidDataException>(() => ExperimentFile.Load(path));

        File.WriteAllText(path, "{ \"formatVersion\": 99, \"experiment\": { \"name\": \"x\" } }");
        Assert.Throws<InvalidDataException>(() => ExperimentFile.Load(path));
    }

    [Fact]
    public void HistoryKeepsNewestFirstAndPersists()
    {
        var path = Path.Combine(_folder, "history.json");
        var store = new HistoryStore(path);
        store.Add(new ExperimentRecord { Name = "First", CreatedAt = DateTimeOffset.Now.AddMinutes(-1) });
        store.Add(new ExperimentRecord { Name = "Second" });

        var reopened = new HistoryStore(path);
        reopened.Load();
        Assert.Equal(["Second", "First"], reopened.Records.Select(r => r.Name));

        Assert.True(reopened.Remove(reopened.Records[0].Id));
        reopened.Clear();
        var empty = new HistoryStore(path);
        empty.Load();
        Assert.Empty(empty.Records);
    }

    [Fact]
    public void DamagedHistoryIsBackedUp()
    {
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, "history.json");
        File.WriteAllText(path, "{ broken");
        var store = new HistoryStore(path);
        store.Load();
        Assert.Empty(store.Records);
        Assert.True(File.Exists(path + ".bak"));
    }

    [Fact]
    public void HistoryIsCapped()
    {
        var store = new HistoryStore(Path.Combine(_folder, "history.json"));
        for (var i = 0; i < HistoryStore.MaxRecords + 5; i++)
            store.Add(new ExperimentRecord { Name = i.ToString() });
        Assert.Equal(HistoryStore.MaxRecords, store.Records.Count);
    }
}
