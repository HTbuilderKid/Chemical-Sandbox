using System.IO;
using System.Windows;
using System.Windows.Threading;
using ChemicalSandbox.App.Services;
using ChemicalSandbox.App.ViewModels;
using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Lab;
using ChemicalSandbox.Core.Persistence;

namespace ChemicalSandbox.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Built-in Fluent look (Windows 11 style), following the system light/dark setting.
        ThemeMode = ThemeMode.System;
        DispatcherUnhandledException += OnUnhandledException;

        ChemistryDatabase database;
        try
        {
            database = ChemistryDatabase.LoadDefault();
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException)
        {
            MessageBox.Show(ex.Message, "Chemical Sandbox could not load its data", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        var history = new HistoryStore(HistoryStore.DefaultPath);
        try
        {
            history.Load();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // History is optional: start with an empty list.
        }

        var viewModel = new MainViewModel(new LabSession(new ReactionEngine(database)), history, new DialogService());
        MainWindow = new MainWindow(viewModel);
        MainWindow.Show();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show(e.Exception.Message, "Something went wrong", MessageBoxButton.OK, MessageBoxImage.Warning);
        e.Handled = true;
    }
}
