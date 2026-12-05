using System.Globalization;
using System.Windows.Media;
using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Lab;

namespace ChemicalSandbox.App.ViewModels;

/// <summary>Small helpers for turning Core data into display values.</summary>
internal static class Ui
{
    private static readonly Dictionary<string, SolidColorBrush> Brushes = new(StringComparer.OrdinalIgnoreCase);

    public static Color ToColor(string hex)
    {
        var (r, g, b) = ColorMixer.Parse(hex);
        return Color.FromRgb(r, g, b);
    }

    public static SolidColorBrush Brush(string hex)
    {
        if (!Brushes.TryGetValue(hex, out var brush))
        {
            brush = new SolidColorBrush(ToColor(hex));
            brush.Freeze();
            Brushes[hex] = brush;
        }
        return brush;
    }

    /// <summary>A number to 3 significant figures, e.g. 0.0102 or 1.20.</summary>
    public static string Sig(double value, int digits = 3)
    {
        if (value == 0 || double.IsNaN(value) || double.IsInfinity(value))
            return "0";
        var decimals = Math.Clamp(digits - 1 - (int)Math.Floor(Math.Log10(Math.Abs(value))), 0, 8);
        return Math.Round(value, decimals).ToString("F" + decimals, CultureInfo.CurrentCulture);
    }

    public static string Amount(double amount, string unit) =>
        amount.ToString("0.##", CultureInfo.CurrentCulture) + " " + unit;

    /// <summary>Colour and Segoe Fluent Icons glyph for each result.</summary>
    public static (string Color, string Glyph) Status(ResultKind? kind) => kind switch
    {
        ResultKind.Reaction => ("#2E9E44", ""),          // check mark
        ResultKind.NoReaction => ("#6B7785", ""),        // cross
        ResultKind.NotIncluded => ("#D08A00", ""),       // warning
        ResultKind.ConditionsNotMet => ("#2D7FF9", ""),  // info
        ResultKind.NothingToReact => ("#6B7785", ""),
        _ => ("#2D7FF9", ""),
    };

    public static string KindLabel(ResultKind? kind) => kind switch
    {
        ResultKind.Reaction => "Reaction",
        ResultKind.NoReaction => "No reaction",
        ResultKind.NotIncluded => "Not included",
        ResultKind.ConditionsNotMet => "Conditions not met",
        ResultKind.NothingToReact => "Nothing to react",
        ResultKind.Empty => "Empty",
        _ => "Not mixed",
    };
}
