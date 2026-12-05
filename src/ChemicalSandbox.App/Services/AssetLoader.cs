using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ChemicalSandbox.App.Services;

/// <summary>
/// Loads optional images from the Assets folder. If a file is missing, it returns null and the
/// interface shows a placeholder instead. To replace a placeholder, add the image file with the
/// expected name and rebuild (see Assets/README.md).
/// </summary>
public static class AssetLoader
{
    private static readonly Dictionary<string, ImageSource?> Cache = new(StringComparer.OrdinalIgnoreCase);

    /// <param name="relativePath">Path inside the project, e.g. "Assets/logo.png".</param>
    public static ImageSource? TryLoad(string relativePath)
    {
        if (Cache.TryGetValue(relativePath, out var cached))
            return cached;

        ImageSource? image = null;
        try
        {
            var uri = new Uri($"pack://application:,,,/{relativePath.TrimStart('/')}", UriKind.Absolute);
            if (Application.GetResourceStream(uri) is not null)
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = uri;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                image = bitmap;
            }
        }
        catch (IOException)
        {
            // Not found: use the placeholder.
        }
        catch (InvalidOperationException)
        {
            // No running application (for example in the XAML designer).
        }

        Cache[relativePath] = image;
        return image;
    }
}
