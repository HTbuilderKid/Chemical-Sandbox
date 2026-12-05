using System.Globalization;
using System.Windows.Media;
using ChemicalSandbox.Core.Persistence;

namespace ChemicalSandbox.App.ViewModels;

/// <summary>One row in the History tab.</summary>
public sealed class HistoryItemViewModel(ExperimentRecord record)
{
    public ExperimentRecord Record => record;
    public string Title => record.Name;
    public string Time => record.CreatedAt.LocalDateTime.ToString("MMM d, HH:mm", CultureInfo.CurrentCulture);
    public string? Summary => record.Summary;
    public string KindText => Ui.KindLabel(record.ResultKind);
    public Brush KindBrush => Ui.Brush(Ui.Status(record.ResultKind).Color);
}
