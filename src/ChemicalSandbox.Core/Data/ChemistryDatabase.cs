using System.Text.Json;
using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.Core.Data;

/// <summary>
/// The chemical catalog and the predefined reactions, loaded from chemicals.json and reactions.json.
/// Everything is checked on load, so a typo in the data shows up straight away.
/// </summary>
public sealed class ChemistryDatabase
{
    private readonly Dictionary<string, Chemical> _byId;

    public ChemistryDatabase(IEnumerable<Chemical> chemicals, IEnumerable<Reaction> reactions, IEnumerable<NoReactionRule> noReactions)
    {
        Chemicals = chemicals.ToList();
        Reactions = reactions.ToList();
        NoReactions = noReactions.ToList();
        _byId = Chemicals.GroupBy(c => c.Id).ToDictionary(g => g.Key, g => g.First());

        var problems = Validate();
        if (problems.Count > 0)
            throw new InvalidDataException("The chemistry data has problems:\n- " + string.Join("\n- ", problems));
    }

    public IReadOnlyList<Chemical> Chemicals { get; }
    public IReadOnlyList<Reaction> Reactions { get; }
    public IReadOnlyList<NoReactionRule> NoReactions { get; }

    public Chemical? Find(string id) => _byId.GetValueOrDefault(id);

    public Chemical Get(string id) =>
        Find(id) ?? throw new KeyNotFoundException($"No chemical with id '{id}'.");

    /// <summary>Loads the Data folder next to the program.</summary>
    public static ChemistryDatabase LoadDefault() => Load(Path.Combine(AppContext.BaseDirectory, "Data"));

    public static ChemistryDatabase Load(string dataDirectory)
    {
        var chemicals = Read<ChemicalsFile>(Path.Combine(dataDirectory, "chemicals.json")).Chemicals;
        var reactions = Read<ReactionsFile>(Path.Combine(dataDirectory, "reactions.json"));
        return new ChemistryDatabase(chemicals, reactions.Reactions, reactions.NoReactions);
    }

    private static T Read<T>(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Data file not found: {path}", path);
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonDefaults.Options)
                ?? throw new InvalidDataException($"{Path.GetFileName(path)} is empty.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{Path.GetFileName(path)} is not valid: {ex.Message}", ex);
        }
    }

    private List<string> Validate()
    {
        var problems = new List<string>();

        foreach (var duplicate in Chemicals.GroupBy(c => c.Id).Where(g => g.Count() > 1))
            problems.Add($"Chemical id '{duplicate.Key}' is used more than once.");

        foreach (var c in Chemicals)
        {
            if (string.IsNullOrWhiteSpace(c.Id) || string.IsNullOrWhiteSpace(c.Name))
                problems.Add($"A chemical is missing its id or name ({c.Formula}).");
            CheckFormula(c.Formula, $"chemical '{c.Id}'", problems);
            CheckColor(c.Color, $"chemical '{c.Id}'", problems);
            if (c.State == ChemicalState.Aqueous && c.Concentration is not > 0)
                problems.Add($"Solution '{c.Id}' needs a concentration greater than zero.");
            foreach (var code in c.Hazards.Where(h => !GhsHazards.IsKnown(h)))
                problems.Add($"Chemical '{c.Id}' has an unknown hazard code '{code}'.");
        }

        foreach (var duplicate in Reactions.GroupBy(r => r.Id).Where(g => g.Count() > 1))
            problems.Add($"Reaction id '{duplicate.Key}' is used more than once.");

        foreach (var r in Reactions)
        {
            var where = $"reaction '{r.Id}'";
            var problemsBefore = problems.Count;
            if (r.Reactants.Count == 0 || r.Products.Count == 0)
                problems.Add($"The {where} needs at least one reactant and one product.");

            var missing = r.Reactants.Select(x => x.ChemicalId)
                .Concat(r.Conditions.CatalystIds)
                .Where(id => Find(id) is null)
                .ToList();
            foreach (var id in missing)
                problems.Add($"The {where} uses unknown chemical '{id}'.");

            if (r.Reactants.Any(x => Find(x.ChemicalId)?.IsSolvent == true))
                problems.Add($"The {where} uses a solvent as a reactant.");

            if (r.Reactants.Any(x => x.Coefficient < 1) || r.Products.Any(x => x.Coefficient < 1))
                problems.Add($"The {where} has a coefficient below 1.");

            foreach (var p in r.Products)
            {
                CheckFormula(p.Formula, where, problems);
                if (p.Color is not null)
                    CheckColor(p.Color, where, problems);
            }
            if (r.SolutionColorAfter is not null)
                CheckColor(r.SolutionColorAfter, where, problems);

            if (problems.Count == problemsBefore)
            {
                var imbalance = EquationBuilder.Imbalance(r, this);
                if (imbalance.Count > 0)
                    problems.Add($"The {where} is not balanced ({string.Join(", ", imbalance.Select(i => $"{i.Key} {i.Value:+0;-0}"))}).");
            }
        }

        foreach (var rule in NoReactions)
        {
            if (rule.ChemicalIds.Count != 2)
                problems.Add("Each no-reaction rule must name exactly two chemicals.");
            foreach (var id in rule.ChemicalIds.Where(id => Find(id) is null))
                problems.Add($"A no-reaction rule uses unknown chemical '{id}'.");
        }

        return problems;
    }

    private static void CheckFormula(string formula, string where, List<string> problems)
    {
        try
        {
            FormulaParser.CountAtoms(formula);
        }
        catch (FormatException ex)
        {
            problems.Add($"Bad formula in {where}: {ex.Message}");
        }
    }

    private static void CheckColor(string color, string where, List<string> problems)
    {
        try
        {
            ColorMixer.Parse(color);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            problems.Add($"Bad colour '{color}' in {where}.");
        }
    }

    private sealed class ChemicalsFile
    {
        public List<Chemical> Chemicals { get; init; } = [];
    }

    private sealed class ReactionsFile
    {
        public List<Reaction> Reactions { get; init; } = [];
        public List<NoReactionRule> NoReactions { get; init; } = [];
    }
}
