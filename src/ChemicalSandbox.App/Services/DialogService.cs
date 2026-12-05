using System.Windows;
using ChemicalSandbox.Core.Persistence;
using Microsoft.Win32;

namespace ChemicalSandbox.App.Services;

/// <summary>Dialogs used by the view model, kept behind an interface so the view model has no window code.</summary>
public interface IDialogService
{
    string? AskOpenPath();
    string? AskSavePath(string suggestedName);
    bool Confirm(string title, string message);
    void ShowError(string title, string message);
}

public sealed class DialogService : IDialogService
{
    private const string Filter = "Chemical Sandbox experiment (*.chemlab)|*.chemlab|All files (*.*)|*.*";

    public string? AskOpenPath()
    {
        var dialog = new OpenFileDialog { Filter = Filter, Title = "Open experiment" };
        return dialog.ShowDialog(Owner) == true ? dialog.FileName : null;
    }

    public string? AskSavePath(string suggestedName)
    {
        var dialog = new SaveFileDialog
        {
            Filter = Filter,
            Title = "Save experiment",
            DefaultExt = ExperimentFile.Extension,
            FileName = MakeSafeFileName(suggestedName),
        };
        return dialog.ShowDialog(Owner) == true ? dialog.FileName : null;
    }

    public bool Confirm(string title, string message) =>
        Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    public void ShowError(string title, string message) =>
        Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);

    private static MessageBoxResult Show(string message, string title, MessageBoxButton buttons, MessageBoxImage icon) =>
        Owner is { } owner
            ? MessageBox.Show(owner, message, title, buttons, icon)
            : MessageBox.Show(message, title, buttons, icon);

    private static Window? Owner => Application.Current?.MainWindow;

    private static string MakeSafeFileName(string name)
    {
        var invalid = System.IO.Path.GetInvalidFileNameChars();
        var safe = new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
        return safe.Length == 0 ? "Experiment" : safe;
    }
}
