using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ChemicalSandbox.App.ViewModels;

namespace ChemicalSandbox.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;

        // Animations are view-only, so the view model asks for them through events.
        viewModel.ReactionStarted += (_, animation) => Beaker.PlayReaction(animation);
        viewModel.BeakerCleared += (_, _) => Beaker.ClearReaction();
    }

    private void OnCatalogDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (IsOnItem(e) && CatalogList.SelectedItem is ChemicalItemViewModel chemical)
            _viewModel.AddDefaultCommand.Execute(chemical);
    }

    private void OnHistoryDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (IsOnItem(e) && _viewModel.RestoreHistoryCommand.CanExecute(null))
            _viewModel.RestoreHistoryCommand.Execute(null);
    }

    /// <summary>Ignore double-clicks on the scroll bar or empty space.</summary>
    private static bool IsOnItem(MouseButtonEventArgs e)
    {
        var current = e.OriginalSource as DependencyObject;
        while (current is not null and not ListBoxItem)
            current = current is Visual or Visual3D ? VisualTreeHelper.GetParent(current) : LogicalTreeHelper.GetParent(current);
        return current is ListBoxItem;
    }

    /// <summary>Cycles the theme: follow Windows → light → dark.</summary>
    private void OnThemeButtonClick(object sender, RoutedEventArgs e)
    {
        var app = Application.Current;
        (app.ThemeMode, ThemeButton.ToolTip) = app.ThemeMode == ThemeMode.System
            ? (ThemeMode.Light, "Theme: light")
            : app.ThemeMode == ThemeMode.Light
                ? (ThemeMode.Dark, "Theme: dark")
                : (ThemeMode.System, "Theme: follows Windows");
    }
}
