using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace ChemicalSandbox;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Chemical1Box.ItemsSource = ChemicalData.Chemicals;
        Chemical2Box.ItemsSource = ChemicalData.Chemicals;
        Chemical1Box.SelectedItem = ChemicalData.HydrochloricAcid;
        Chemical2Box.SelectedItem = ChemicalData.SodiumHydroxide;
    }

    private void Chemical1Box_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ShowChemical(Chemical1Box.SelectedItem as Chemical, Amount1Box, Unit1Label, Info1Text);
    }

    private void Chemical2Box_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ShowChemical(Chemical2Box.SelectedItem as Chemical, Amount2Box, Unit2Label, Info2Text);
    }

    // Fills in the unit, a default amount and the chemical's details.
    private void ShowChemical(Chemical chemical, TextBox amountBox, Label unitLabel, TextBlock infoText)
    {
        if (chemical == null)
        {
            infoText.Text = "";
            return;
        }

        unitLabel.Content = chemical.Unit;
        amountBox.Text = chemical.IsSolid ? "2" : "50";
        infoText.Text = chemical.GetInfo();
    }

    private void MixButton_Click(object sender, RoutedEventArgs e)
    {
        Chemical chemical1 = Chemical1Box.SelectedItem as Chemical;
        Chemical chemical2 = Chemical2Box.SelectedItem as Chemical;
        if (chemical1 == null || chemical2 == null)
        {
            MessageBox.Show("Please choose two chemicals from the lists.", "Chemical Sandbox");
            return;
        }

        if (!double.TryParse(Amount1Box.Text, out double amount1) || amount1 <= 0 ||
            !double.TryParse(Amount2Box.Text, out double amount2) || amount2 <= 0)
        {
            MessageBox.Show("Please enter amounts greater than zero.", "Chemical Sandbox");
            return;
        }

        MixResult result = Mixer.Mix(chemical1, amount1, chemical2, amount2);
        ResultBox.Text = result.Report;
        HistoryList.Items.Insert(0, result);
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        ResultBox.Text = "";
        HistoryList.SelectedItem = null;
    }

    // Clicking an old mix shows its report again.
    private void HistoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (HistoryList.SelectedItem is MixResult result)
            ResultBox.Text = result.Report;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (ResultBox.Text == "")
        {
            MessageBox.Show("Mix something first.", "Chemical Sandbox");
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "Text file (*.txt)|*.txt";
        dialog.FileName = "Chemical Sandbox result.txt";
        if (dialog.ShowDialog() == true)
        {
            File.WriteAllText(dialog.FileName, ResultBox.Text);
        }
    }
}
