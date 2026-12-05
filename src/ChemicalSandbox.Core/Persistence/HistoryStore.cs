using System.Text.Json;

namespace ChemicalSandbox.Core.Persistence;

/// <summary>
/// The automatic log of mixed experiments (Feature 14), kept in a JSON file
/// (by default %LOCALAPPDATA%\ChemicalSandbox\history.json). Newest first.
/// </summary>
public sealed class HistoryStore(string filePath)
{
    public const int MaxRecords = 100;

    private readonly List<ExperimentRecord> _records = [];

    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChemicalSandbox", "history.json");

    public string FilePath => filePath;
    public IReadOnlyList<ExperimentRecord> Records => _records;

    /// <summary>Reads the history file. A damaged file is renamed to .bak and history starts empty.</summary>
    public void Load()
    {
        _records.Clear();
        if (!File.Exists(filePath))
            return;
        try
        {
            var records = JsonSerializer.Deserialize<List<ExperimentRecord>>(File.ReadAllText(filePath), JsonDefaults.Options);
            if (records is not null)
                _records.AddRange(records.OrderByDescending(r => r.CreatedAt).Take(MaxRecords));
        }
        catch (JsonException)
        {
            File.Move(filePath, filePath + ".bak", overwrite: true);
        }
    }

    public void Add(ExperimentRecord record)
    {
        _records.Insert(0, record);
        if (_records.Count > MaxRecords)
            _records.RemoveRange(MaxRecords, _records.Count - MaxRecords);
        Save();
    }

    public bool Remove(string id)
    {
        var removed = _records.RemoveAll(r => r.Id == id) > 0;
        if (removed)
            Save();
        return removed;
    }

    public void Clear()
    {
        _records.Clear();
        Save();
    }

    private void Save() => AtomicFile.WriteAllText(filePath, JsonSerializer.Serialize(_records, JsonDefaults.Options));
}
