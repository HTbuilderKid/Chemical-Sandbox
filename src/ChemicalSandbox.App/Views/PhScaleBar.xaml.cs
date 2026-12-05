using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using ChemicalSandbox.App.ViewModels;
using ChemicalSandbox.Core.Chemistry;

namespace ChemicalSandbox.App.Views;

/// <summary>A universal-indicator colour bar with a marker at the current pH.</summary>
public partial class PhScaleBar : UserControl
{
    public static readonly DependencyProperty PhProperty = DependencyProperty.Register(
        nameof(Ph), typeof(double), typeof(PhScaleBar),
        new PropertyMetadata(double.NaN, (d, _) => ((PhScaleBar)d).UpdateMarker(animate: true)));

    public PhScaleBar()
    {
        InitializeComponent();
        var gradient = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
        for (var i = 0; i < PhScale.IndicatorColors.Count; i++)
            gradient.GradientStops.Add(new GradientStop(Ui.ToColor(PhScale.IndicatorColors[i]), i / 14.0));
        gradient.Freeze();
        Bar.Background = gradient;
        SizeChanged += (_, _) => UpdateMarker(animate: false);
    }

    /// <summary>The pH to mark, or NaN to hide the marker.</summary>
    public double Ph
    {
        get => (double)GetValue(PhProperty);
        set => SetValue(PhProperty, value);
    }

    private void UpdateMarker(bool animate)
    {
        if (double.IsNaN(Ph) || ActualWidth <= 0)
        {
            Marker.Visibility = Visibility.Collapsed;
            return;
        }
        // Slide only when the marker is already showing; otherwise jump straight to the position.
        var wasVisible = Marker.Visibility == Visibility.Visible && !double.IsNaN(Canvas.GetLeft(Marker));
        Marker.Visibility = Visibility.Visible;
        var x = Math.Clamp(Ph, 0, 14) / 14 * ActualWidth - 7;
        if (animate && wasVisible)
        {
            Marker.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(x, TimeSpan.FromSeconds(0.6)) { EasingFunction = new CubicEase() });
        }
        else
        {
            Marker.BeginAnimation(Canvas.LeftProperty, null);
            Canvas.SetLeft(Marker, x);
        }
    }
}
