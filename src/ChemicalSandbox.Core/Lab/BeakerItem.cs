namespace ChemicalSandbox.Core.Lab;

/// <summary>A chemical in the beaker. Amount is in grams for solids and millilitres for liquids and solutions.</summary>
public sealed record BeakerItem(string ChemicalId, double Amount);
