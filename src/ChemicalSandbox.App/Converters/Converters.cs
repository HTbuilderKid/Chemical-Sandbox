using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ChemicalSandbox.App.Services;

namespace ChemicalSandbox.App.Converters;

/// <summary>true → Visible, false → Collapsed. Pass "Invert" as the parameter to reverse it.</summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var flag = value is true;
        if (parameter is "Invert")
            flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Non-empty value → Visible. Pass "Invert" to show something only when the value is empty.</summary>
public sealed class HasValueToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        var hasValue = value switch
        {
            null => false,
            string s => !string.IsNullOrWhiteSpace(s),
            System.Collections.ICollection c => c.Count > 0,
            int n => n != 0,
            _ => true,
        };
        if (parameter is "Invert")
            hasValue = !hasValue;
        return hasValue ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>
/// Loads an optional image. The parameter is a path, with {0} replaced by the bound value,
/// e.g. "Assets/Hazards/{0}.png". Returns null if the file is not there.
/// </summary>
public sealed class OptionalAssetConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter is not string pattern)
            return null;
        return AssetLoader.TryLoad(string.Format(CultureInfo.InvariantCulture, pattern, value));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
