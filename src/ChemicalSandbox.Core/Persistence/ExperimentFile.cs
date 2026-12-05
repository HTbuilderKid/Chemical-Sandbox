using System.Text.Json;

namespace ChemicalSandbox.Core.Persistence;

/// <summary>Saves and opens experiment files (*.chemlab), which are plain JSON (Feature 15).</summary>
public static class ExperimentFile
{
    public const string Extension = ".chemlab";
    public const int CurrentVersion = 1;

    public static void Save(string path, ExperimentRecord experiment)
    {
        var file = new FileContents { FormatVersion = CurrentVersion, Experiment = experiment };
        AtomicFile.WriteAllText(path, JsonSerializer.Serialize(file, JsonDefaults.Options));
    }

    public static ExperimentRecord Load(string path)
    {
        FileContents? file;
        try
        {
            file = JsonSerializer.Deserialize<FileContents>(File.ReadAllText(path), JsonDefaults.Options);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("This is not a valid Chemical Sandbox experiment file.", ex);
        }

        if (file?.Experiment is null)
            throw new InvalidDataException("This is not a valid Chemical Sandbox experiment file.");
        if (file.FormatVersion > CurrentVersion)
            throw new InvalidDataException("This file was saved by a newer version of Chemical Sandbox.");
        return file.Experiment;
    }

    private sealed class FileContents
    {
        public int FormatVersion { get; init; }
        public ExperimentRecord? Experiment { get; init; }
    }
}

internal static class AtomicFile
{
    /// <summary>Writes to a temporary file first, so a crash never leaves a half-written file.</summary>
    public static void WriteAllText(string path, string contents)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        var temp = path + ".tmp";
        File.WriteAllText(temp, contents);
        File.Move(temp, path, overwrite: true);
    }
}
