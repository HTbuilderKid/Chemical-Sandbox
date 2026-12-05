namespace ChemicalSandbox.Core.Lab;

/// <summary>What the beaker should look like. Colours are #RRGGBB; the interface turns them into brushes.</summary>
public sealed record BeakerAppearance
{
    public double VolumeMl { get; init; }

    /// <summary>How full the beaker is, from 0 to 1.</summary>
    public double FillFraction { get; init; }

    /// <summary>Colour of the liquid. Null when there is no liquid.</summary>
    public string? LiquidColor { get; init; }

    /// <summary>Colour of the solid lying at the bottom. Null when there is no solid.</summary>
    public string? SolidColor { get; init; }

    /// <summary>How much of the original solid is left, from 0 to 1 (1 before mixing).</summary>
    public double SolidRemaining { get; init; } = 1;

    /// <summary>Colour of the precipitate layer after a precipitation reaction.</summary>
    public string? PrecipitateColor { get; init; }

    /// <summary>Colour of a metal coating formed in a displacement reaction.</summary>
    public string? DepositColor { get; init; }

    /// <summary>Estimated pH. Null when there is no liquid.</summary>
    public double? Ph { get; init; }
}
