using System.Globalization;

namespace ChemicalSandbox.Core.Chemistry;

/// <summary>Mixes #RRGGBB colours so the beaker can show what is inside it.</summary>
public static class ColorMixer
{
    public static (byte R, byte G, byte B) Parse(string hex)
    {
        var h = hex.TrimStart('#');
        if (h.Length == 8)
            h = h[2..]; // ignore alpha
        if (h.Length != 6)
            throw new FormatException($"'{hex}' is not a #RRGGBB colour.");
        return (Byte(h, 0), Byte(h, 2), Byte(h, 4));

        static byte Byte(string s, int i) => byte.Parse(s.AsSpan(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    }

    public static string ToHex(double r, double g, double b) =>
        $"#{Clamp(r):X2}{Clamp(g):X2}{Clamp(b):X2}";

    /// <summary>Blend from <paramref name="from"/> towards <paramref name="to"/> by t (0–1).</summary>
    public static string Blend(string from, string to, double t)
    {
        var a = Parse(from);
        var b = Parse(to);
        return ToHex(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t);
    }

    /// <summary>Average of several colours, each with a weight (volume or mass).</summary>
    public static string? Mix(IEnumerable<(string Color, double Weight)> parts)
    {
        double r = 0, g = 0, b = 0, total = 0;
        foreach (var (color, weight) in parts)
        {
            if (weight <= 0)
                continue;
            var c = Parse(color);
            r += c.R * weight;
            g += c.G * weight;
            b += c.B * weight;
            total += weight;
        }
        return total <= 0 ? null : ToHex(r / total, g / total, b / total);
    }

    private static byte Clamp(double v) => (byte)Math.Clamp(Math.Round(v), 0, 255);
}
