using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows.Media;
using ChemicalSandbox.App.Services;
using ChemicalSandbox.Core.Chemistry;
using ChemicalSandbox.Core.Data;
using ChemicalSandbox.Core.Lab;
using ChemicalSandbox.Core.Models;
using ChemicalSandbox.Core.Persistence;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChemicalSandbox.App.ViewModels;

public sealed record StateFilterOption(string Label, ChemicalState? State);

/// <summary>Effects to play when a reaction happens. The beaker view turns these into animations.</summary>
public sealed record BeakerAnimation(IReadOnlyList<ReactionEffect> Effects, string? GasLabel);

/// <summary>
/// The main screen. It forwards actions to <see cref="LabSession"/> (where the rules live) and
/// then refreshes what is shown.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly LabSession _lab;
    private readonly HistoryStore _history;
    private readonly IDialogService _dialogs;
    private readonly List<ChemicalItemViewModel> _allChemicals;

    public MainViewModel(LabSession lab, HistoryStore history, IDialogService dialogs)
    {
        _lab = lab;
        _history = history;
        _dialogs = dialogs;
        _allChemicals = lab.Database.Chemicals.Select(c => new ChemicalItemViewModel(c)).ToList();

        StateFilters =
        [
            new("All states", null),
            new("Solids", ChemicalState.Solid),
            new("Solutions", ChemicalState.Aqueous),
            new("Liquids", ChemicalState.Liquid),
        ];
        _selectedStateFilter = StateFilters[0];
        _result = new ResultViewModel();

        foreach (var record in history.Records)
            History.Add(new HistoryItemViewModel(record));

        ApplyFilter();
        SelectedChemical = FilteredChemicals.FirstOrDefault();
        RefreshBeaker();
        StatusMessage = $"{lab.Database.Chemicals.Count} chemicals and {lab.Database.Reactions.Count} verified reactions loaded.";
    }

    /// <summary>Raised after Mix when a reaction happens, so the view can play animations.</summary>
    public event EventHandler<BeakerAnimation>? ReactionStarted;

    /// <summary>Raised when the beaker is emptied, so the view can stop animations.</summary>
    public event EventHandler? BeakerCleared;

    // ---------------- Catalog (Features 11 and 12) ----------------

    public IReadOnlyList<StateFilterOption> StateFilters { get; }
    public ObservableCollection<ChemicalItemViewModel> FilteredChemicals { get; } = [];
    public string CatalogSummary => $"{FilteredChemicals.Count} of {_allChemicals.Count}";

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private StateFilterOption _selectedStateFilter;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSelectedCommand))]
    private ChemicalItemViewModel? _selectedChemical;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSelectedCommand))]
    private string _amountText = "";

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    partial void OnSelectedStateFilterChanged(StateFilterOption value) => ApplyFilter();

    partial void OnSelectedChemicalChanged(ChemicalItemViewModel? value)
    {
        if (value is not null)
            AmountText = value.DefaultAmount.ToString(CultureInfo.CurrentCulture);
    }

    private void ApplyFilter()
    {
        var selected = SelectedChemical;
        var matches = CatalogSearch.Search(_allChemicals.Select(c => c.Chemical), SearchText, SelectedStateFilter?.State)
            .Select(c => _allChemicals.First(vm => vm.Id == c.Id))
            .ToList();

        FilteredChemicals.Clear();
        foreach (var item in matches)
            FilteredChemicals.Add(item);
        OnPropertyChanged(nameof(CatalogSummary));

        if (selected is not null && matches.Contains(selected))
            SelectedChemical = selected;
        else if (matches.Count > 0 && !string.IsNullOrWhiteSpace(SearchText))
            SelectedChemical = matches[0];
    }

    [RelayCommand]
    private void ClearSearch() => SearchText = "";

    // ---------------- Beaker (Features 4 and 5) ----------------

    public ObservableCollection<BeakerItemViewModel> BeakerItems { get; } = [];

    [ObservableProperty]
    private bool _isHeatOn;

    [ObservableProperty]
    private bool _isIndicatorOn;

    [ObservableProperty]
    private double _fillFraction;

    [ObservableProperty]
    private Color _liquidColor = Colors.LightBlue;

    [ObservableProperty]
    private bool _hasSolid;

    [ObservableProperty]
    private Color _solidColor = Colors.White;

    [ObservableProperty]
    private double _solidScale = 1;

    [ObservableProperty]
    private bool _hasPrecipitate;

    [ObservableProperty]
    private Color _precipitateColor = Colors.White;

    [ObservableProperty]
    private string _volumeText = "";

    [ObservableProperty]
    private double _phValue = double.NaN;

    [ObservableProperty]
    private string _phText = "";

    public bool CanEditBeaker => !_lab.HasReacted;
    public bool IsBeakerEmpty => _lab.Items.Count == 0;
    public string BeakerLockedMessage => "Reaction complete. Press Reset to start a new experiment.";

    partial void OnIsHeatOnChanged(bool value)
    {
        _lab.SetHeat(value);
        if (!_lab.HasReacted)
            Result = new ResultViewModel();
        Status(value ? "Hot plate on." : "Hot plate off.");
        RefreshBeaker();
    }

    partial void OnIsIndicatorOnChanged(bool value) => RefreshBeaker();

    private bool CanAddSelected() => SelectedChemical is not null && !_lab.HasReacted && TryParseAmount(AmountText, out _);

    [RelayCommand(CanExecute = nameof(CanAddSelected))]
    private void AddSelected()
    {
        if (SelectedChemical is null || !TryParseAmount(AmountText, out var amount))
            return;
        AddToBeaker(SelectedChemical, amount);
    }

    /// <summary>Double-clicking a chemical adds its default amount.</summary>
    [RelayCommand]
    private void AddDefault(ChemicalItemViewModel? chemical)
    {
        if (chemical is not null)
            AddToBeaker(chemical, chemical.DefaultAmount);
    }

    private void AddToBeaker(ChemicalItemViewModel chemical, double amount)
    {
        var outcome = _lab.Add(chemical.Id, amount);
        Status(outcome.Message, !outcome.Success);
        if (outcome.Success)
        {
            Result = new ResultViewModel();
            RefreshBeaker();
        }
    }

    [RelayCommand]
    private void RemoveItem(BeakerItemViewModel? item)
    {
        if (item is null)
            return;
        var outcome = _lab.Remove(item.ChemicalId);
        Status(outcome.Message, !outcome.Success);
        if (outcome.Success)
        {
            Result = new ResultViewModel();
            RefreshBeaker();
        }
    }

    private bool CanMix() => _lab.Items.Count > 0 && !_lab.HasReacted;

    [RelayCommand(CanExecute = nameof(CanMix))]
    private void Mix()
    {
        var result = _lab.Mix();
        Result = new ResultViewModel(result);
        SelectedTabIndex = 0;
        RefreshBeaker();

        var record = _lab.CreateRecord();
        record.IndicatorOn = IsIndicatorOn;
        TryRun("Could not save history", () =>
        {
            _history.Add(record);
            History.Insert(0, new HistoryItemViewModel(record));
            if (History.Count > HistoryStore.MaxRecords)
                History.RemoveAt(History.Count - 1);
        });

        if (result is { Kind: ResultKind.Reaction, Reaction: { } reaction, Stoichiometry: { } s })
        {
            var gases = s.Products.Where(p => p.Product.State == ChemicalState.Gas)
                .Select(p => FormulaFormatter.ToDisplay(p.Product.Formula));
            var gasLabel = string.Join(" + ", gases);
            ReactionStarted?.Invoke(this, new BeakerAnimation(reaction.Effects, gasLabel.Length > 0 ? gasLabel + " ↑" : null));
        }

        Status(result.Title, result.Kind is ResultKind.NotIncluded);
    }

    [RelayCommand]
    private void Reset()
    {
        _lab.Clear();
        Result = new ResultViewModel();
        BeakerCleared?.Invoke(this, EventArgs.Empty);
        RefreshBeaker();
        Status("The beaker is empty and clean.");
    }

    // ---------------- Results ----------------

    [ObservableProperty]
    private ResultViewModel _result;

    [ObservableProperty]
    private int _selectedTabIndex;

    // ---------------- History and files (Features 14 and 15) ----------------

    public ObservableCollection<HistoryItemViewModel> History { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RestoreHistoryCommand), nameof(DeleteHistoryCommand))]
    private HistoryItemViewModel? _selectedHistoryItem;

    [ObservableProperty]
    private string? _currentFileName;

    private bool HasSelectedHistory() => SelectedHistoryItem is not null;

    [RelayCommand(CanExecute = nameof(HasSelectedHistory))]
    private void RestoreHistory()
    {
        if (SelectedHistoryItem is { } item)
            LoadExperiment(item.Record, null);
    }

    [RelayCommand(CanExecute = nameof(HasSelectedHistory))]
    private void DeleteHistory()
    {
        if (SelectedHistoryItem is not { } item)
            return;
        TryRun("Could not update history", () =>
        {
            _history.Remove(item.Record.Id);
            History.Remove(item);
        });
    }

    [RelayCommand]
    private void ClearHistory()
    {
        if (History.Count == 0 || !_dialogs.Confirm("Clear history", "Delete all past experiments from the history?"))
            return;
        TryRun("Could not clear history", () =>
        {
            _history.Clear();
            History.Clear();
        });
    }

    [RelayCommand]
    private void NewExperiment()
    {
        Reset();
        IsHeatOn = false;
        IsIndicatorOn = false;
        CurrentFileName = null;
        Status("New experiment started.");
    }

    [RelayCommand]
    private void Save()
    {
        if (_lab.Items.Count == 0)
        {
            Status("Add something to the beaker before saving.", true);
            return;
        }
        var path = _dialogs.AskSavePath(_lab.DescribeContents());
        if (path is null)
            return;

        var record = _lab.CreateRecord(Path.GetFileNameWithoutExtension(path));
        record.IndicatorOn = IsIndicatorOn;
        TryRun("Could not save the experiment", () =>
        {
            ExperimentFile.Save(path, record);
            CurrentFileName = Path.GetFileName(path);
            Status($"Saved {CurrentFileName}.");
        });
    }

    [RelayCommand]
    private void Open()
    {
        var path = _dialogs.AskOpenPath();
        if (path is null)
            return;
        TryRun("Could not open the experiment", () => LoadExperiment(ExperimentFile.Load(path), Path.GetFileName(path)));
    }

    private void LoadExperiment(ExperimentRecord record, string? fileName)
    {
        BeakerCleared?.Invoke(this, EventArgs.Empty);
        var outcome = _lab.Load(record);

        IsHeatOn = _lab.HeatOn;
        IsIndicatorOn = record.IndicatorOn;

        Result = new ResultViewModel();
        CurrentFileName = fileName;
        RefreshBeaker();
        Status(outcome.Message + " Press Mix to run it again.");
    }

    // ---------------- Status bar ----------------

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private bool _statusIsError;

    private void Status(string message, bool isError = false)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }

    // ---------------- Helpers ----------------

    /// <summary>Redraws the beaker and its contents list from the lab session.</summary>
    private void RefreshBeaker()
    {
        BeakerItems.Clear();
        foreach (var item in _lab.Items)
            BeakerItems.Add(new BeakerItemViewModel(item, _lab.Database.Get(item.ChemicalId)));

        var a = _lab.GetAppearance();
        FillFraction = a.FillFraction;
        var liquid = IsIndicatorOn && a.Ph is { } indicatorPh ? PhScale.ColorFor(indicatorPh) : a.LiquidColor;
        LiquidColor = Ui.ToColor(liquid ?? "#D6EAF5");
        HasSolid = a.SolidColor is not null;
        SolidColor = Ui.ToColor(a.SolidColor ?? "#FFFFFF");
        SolidScale = Math.Sqrt(Math.Clamp(a.SolidRemaining, 0, 1));
        HasPrecipitate = a.PrecipitateColor is not null;
        PrecipitateColor = Ui.ToColor(a.PrecipitateColor ?? "#FFFFFF");
        VolumeText = $"{a.VolumeMl.ToString("0.#", CultureInfo.CurrentCulture)} / {LabSession.MaxVolumeMl:0} mL";

        PhValue = a.Ph ?? double.NaN;
        PhText = a.Ph is { } ph ? $"pH {ph.ToString("0.0", CultureInfo.CurrentCulture)} · {PhScale.Describe(ph)}" : "No liquid in the beaker";

        OnPropertyChanged(nameof(CanEditBeaker));
        OnPropertyChanged(nameof(IsBeakerEmpty));
        MixCommand.NotifyCanExecuteChanged();
        AddSelectedCommand.NotifyCanExecuteChanged();
    }

    private static bool TryParseAmount(string text, out double amount) =>
        (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out amount)
            || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out amount))
        && amount > 0 && double.IsFinite(amount);

    private void TryRun(string title, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Status(title + ".", true);
            _dialogs.ShowError(title, ex.Message);
        }
    }
}
