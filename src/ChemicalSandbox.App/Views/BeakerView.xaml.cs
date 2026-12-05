using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ChemicalSandbox.App.ViewModels;
using ChemicalSandbox.Core.Lab;
using ChemicalSandbox.Core.Models;

namespace ChemicalSandbox.App.Views;

/// <summary>
/// Draws the beaker and plays reaction animations (Features 2 and 3).
/// Lasting state (level, colours, solid, precipitate, heat) comes from bindings;
/// short effects (bubbles, foam, falling particles) are started by <see cref="PlayReaction"/>.
/// </summary>
public partial class BeakerView : UserControl
{
    private const double Bottom = 330;
    private const double InteriorLeft = 56;
    private const double InteriorWidth = 188;
    private const double PixelsPerMl = 1;
    private const double PrecipitateLayerHeight = 16;

    private readonly SolidColorBrush _liquidBrush = new(Color.FromRgb(0xD6, 0xEA, 0xF5));
    private readonly SolidColorBrush _surfaceBrush = new(Color.FromRgb(0xE8, 0xF3, 0xFA));
    private readonly SolidColorBrush _solidBrush = new(Colors.White);
    private readonly SolidColorBrush _precipitateBrush = new(Colors.White);
    private readonly SolidColorBrush _bubbleFill = new(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF));
    private readonly SolidColorBrush _bubbleStroke = new(Color.FromArgb(0xCC, 0xFF, 0xFF, 0xFF));
    private readonly DispatcherTimer _bubbleTimer = new() { Interval = TimeSpan.FromMilliseconds(45) };
    private readonly Random _random = new();
    private DateTime _bubblesUntil;
    private int _bubblesPerTick;
    private bool _bubblesFromSolid;

    public BeakerView()
    {
        InitializeComponent();
        LiquidRect.Fill = _liquidBrush;
        Surface.Fill = _surfaceBrush;
        SolidPile.Fill = _solidBrush;
        PrecipitateRect.Fill = _precipitateBrush;
        _bubbleFill.Freeze();
        _bubbleStroke.Freeze();
        _bubbleTimer.Tick += (_, _) => SpawnBubbles();
        DrawMarks();
        Loaded += (_, _) => ApplyWithoutAnimation();
        Unloaded += (_, _) => _bubbleTimer.Stop();
    }

    // ---------------- Bindable properties ----------------

    public static readonly DependencyProperty FillFractionProperty = Register(nameof(FillFraction), 0.0, (v, _) => v.AnimateLevel());
    public static readonly DependencyProperty LiquidColorProperty = Register(nameof(LiquidColor), Color.FromRgb(0xD6, 0xEA, 0xF5), (v, _) => v.AnimateLiquidColor());
    public static readonly DependencyProperty HasSolidProperty = Register(nameof(HasSolid), false, (v, _) => v.UpdateSolidVisibility());
    public static readonly DependencyProperty SolidColorProperty = Register(nameof(SolidColor), Colors.White, (v, _) => v.AnimateBrush(v._solidBrush, v.SolidColor, 2.5));
    public static readonly DependencyProperty SolidScaleProperty = Register(nameof(SolidScale), 1.0, (v, e) => v.AnimateSolidScale((double)e.OldValue));
    public static readonly DependencyProperty HasPrecipitateProperty = Register(nameof(HasPrecipitate), false, (v, _) => v.AnimatePrecipitateLayer());
    public static readonly DependencyProperty PrecipitateColorProperty = Register(nameof(PrecipitateColor), Colors.White, (v, _) => v._precipitateBrush.Color = v.PrecipitateColor);
    public static readonly DependencyProperty IsHeatingProperty = Register(nameof(IsHeating), false, (v, _) => v.UpdateHeat());

    public double FillFraction { get => (double)GetValue(FillFractionProperty); set => SetValue(FillFractionProperty, value); }
    public Color LiquidColor { get => (Color)GetValue(LiquidColorProperty); set => SetValue(LiquidColorProperty, value); }
    public bool HasSolid { get => (bool)GetValue(HasSolidProperty); set => SetValue(HasSolidProperty, value); }
    public Color SolidColor { get => (Color)GetValue(SolidColorProperty); set => SetValue(SolidColorProperty, value); }
    public double SolidScale { get => (double)GetValue(SolidScaleProperty); set => SetValue(SolidScaleProperty, value); }
    public bool HasPrecipitate { get => (bool)GetValue(HasPrecipitateProperty); set => SetValue(HasPrecipitateProperty, value); }
    public Color PrecipitateColor { get => (Color)GetValue(PrecipitateColorProperty); set => SetValue(PrecipitateColorProperty, value); }
    public bool IsHeating { get => (bool)GetValue(IsHeatingProperty); set => SetValue(IsHeatingProperty, value); }

    // Animated internal values (in canvas pixels).
    private static readonly DependencyProperty LevelProperty = Register("Level", 0.0, (v, _) => v.LayoutContents());
    private static readonly DependencyProperty PrecipitateHeightProperty = Register("PrecipitateHeight", 0.0, (v, _) => v.LayoutContents());
    private static readonly DependencyProperty FoamHeightProperty = Register("FoamHeight", 0.0, (v, _) => v.LayoutContents());

    private double Level => (double)GetValue(LevelProperty);
    private double SurfaceY => Bottom - Level;

    private static DependencyProperty Register<T>(string name, T defaultValue, Action<BeakerView, DependencyPropertyChangedEventArgs> changed) =>
        DependencyProperty.Register(name, typeof(T), typeof(BeakerView),
            new PropertyMetadata(defaultValue, (d, e) => changed((BeakerView)d, e)));

    // ---------------- Reaction effects ----------------

    /// <summary>Plays the short effects for a reaction that has just happened.</summary>
    public void PlayReaction(BeakerAnimation animation)
    {
        var effects = animation.Effects;
        if (effects.Contains(ReactionEffect.Bubbles) || effects.Contains(ReactionEffect.Foam))
        {
            var fromSolid = HasSolid && (effects.Contains(ReactionEffect.DissolveSolid) || Level < 6);
            StartBubbles(TimeSpan.FromSeconds(effects.Contains(ReactionEffect.Foam) ? 5 : 4), fromSolid, effects.Contains(ReactionEffect.Foam) ? 3 : 2);
        }
        if (effects.Contains(ReactionEffect.Foam))
            PlayFoam();
        if (effects.Contains(ReactionEffect.Precipitate))
            SpawnPrecipitateParticles(70);
        if (effects.Contains(ReactionEffect.Deposit))
            SpawnDepositSparkles(24);
        if (animation.GasLabel is { } gas)
            ShowGasLabel(gas);
    }

    /// <summary>Stops all effects, for example when the beaker is reset.</summary>
    public void ClearReaction()
    {
        _bubbleTimer.Stop();
        BubbleLayer.Children.Clear();
        ParticleLayer.Children.Clear();
        BeginAnimation(FoamHeightProperty, null);
        SetValue(FoamHeightProperty, 0.0);
        GasLabel.BeginAnimation(OpacityProperty, null);
        GasLabel.Opacity = 0;
    }

    private void StartBubbles(TimeSpan duration, bool fromSolid, int perTick)
    {
        _bubblesUntil = DateTime.Now + duration;
        _bubblesFromSolid = fromSolid;
        _bubblesPerTick = perTick;
        _bubbleTimer.Start();
    }

    private void SpawnBubbles()
    {
        if (DateTime.Now > _bubblesUntil)
        {
            _bubbleTimer.Stop();
            return;
        }
        for (var i = 0; i < _bubblesPerTick; i++)
            SpawnBubble();
    }

    private void SpawnBubble()
    {
        var hasLiquid = Level > 6;
        var size = hasLiquid ? 3 + _random.NextDouble() * 7 : 8 + _random.NextDouble() * 12;
        var x = _bubblesFromSolid
            ? 150 + (_random.NextDouble() - 0.5) * 100 * Math.Max(SolidPileScale.ScaleX, 0.3) - size / 2
            : InteriorLeft + 10 + _random.NextDouble() * (InteriorWidth - 20 - size);
        var startY = Bottom - size - (_bubblesFromSolid ? 8 + _random.NextDouble() * 14 : 2);
        var endY = hasLiquid ? SurfaceY - size / 2 : 30;
        if (endY >= startY)
            return;

        var bubble = new Ellipse
        {
            Width = size,
            Height = size,
            Fill = _bubbleFill,
            Stroke = hasLiquid ? _bubbleStroke : null,
            StrokeThickness = 1,
            IsHitTestVisible = false,
        };
        Canvas.SetLeft(bubble, x);
        Canvas.SetTop(bubble, startY);
        BubbleLayer.Children.Add(bubble);

        var seconds = Math.Max(0.5, (startY - endY) / 120) * (0.8 + _random.NextDouble() * 0.4);
        var duration = TimeSpan.FromSeconds(seconds);
        var rise = new DoubleAnimation(startY, endY, duration) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } };
        rise.Completed += (_, _) => BubbleLayer.Children.Remove(bubble);
        var wobble = new DoubleAnimation(x, x + (_random.NextDouble() - 0.5) * 14, duration);
        var fade = new DoubleAnimation(hasLiquid ? 1 : 0.7, 0, TimeSpan.FromSeconds(Math.Min(0.3, seconds)))
        {
            BeginTime = duration - TimeSpan.FromSeconds(Math.Min(0.3, seconds)),
        };

        bubble.BeginAnimation(Canvas.TopProperty, rise);
        bubble.BeginAnimation(Canvas.LeftProperty, wobble);
        bubble.BeginAnimation(OpacityProperty, fade);
    }

    private void SpawnPrecipitateParticles(int count)
    {
        if (Level < 6)
            return;
        for (var i = 0; i < count; i++)
        {
            var size = 2 + _random.NextDouble() * 3.5;
            var x = InteriorLeft + 6 + _random.NextDouble() * (InteriorWidth - 12);
            var startY = SurfaceY + 4 + _random.NextDouble() * Math.Max(1, Level - 30);
            var endY = Bottom - 4 - _random.NextDouble() * 10;
            var particle = new Ellipse { Width = size, Height = size, Fill = _precipitateBrush, Opacity = 0, IsHitTestVisible = false };
            Canvas.SetLeft(particle, x);
            Canvas.SetTop(particle, startY);
            ParticleLayer.Children.Add(particle);

            var delay = TimeSpan.FromSeconds(_random.NextDouble() * 1.2);
            var duration = TimeSpan.FromSeconds(1.5 + _random.NextDouble() * 1.5);
            var fall = new DoubleAnimation(startY, endY, duration) { BeginTime = delay, EasingFunction = new SineEase() };
            fall.Completed += (_, _) => ParticleLayer.Children.Remove(particle);
            var appear = new DoubleAnimationUsingKeyFrames { BeginTime = delay };
            appear.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.2))));
            appear.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(duration - TimeSpan.FromSeconds(0.3))));
            appear.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(duration)));

            particle.BeginAnimation(Canvas.TopProperty, fall);
            particle.BeginAnimation(OpacityProperty, appear);
        }
    }

    /// <summary>Small specks of the new metal appearing around the solid.</summary>
    private void SpawnDepositSparkles(int count)
    {
        if (!HasSolid)
            return;
        var brush = new SolidColorBrush(SolidColor);
        for (var i = 0; i < count; i++)
        {
            var size = 2 + _random.NextDouble() * 3;
            var speck = new Ellipse { Width = size, Height = size, Fill = brush, Opacity = 0, IsHitTestVisible = false };
            Canvas.SetLeft(speck, 150 + (_random.NextDouble() - 0.5) * 110);
            Canvas.SetTop(speck, Bottom - 8 - _random.NextDouble() * 22);
            ParticleLayer.Children.Add(speck);
            var flash = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.6))
            {
                BeginTime = TimeSpan.FromSeconds(_random.NextDouble() * 2.5),
                AutoReverse = true,
            };
            flash.Completed += (_, _) => ParticleLayer.Children.Remove(speck);
            speck.BeginAnimation(OpacityProperty, flash);
        }
    }

    private void PlayFoam()
    {
        var peak = Math.Max(60, SurfaceY - 6);
        var foam = new DoubleAnimationUsingKeyFrames();
        foam.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        foam.KeyFrames.Add(new EasingDoubleKeyFrame(peak, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.8)), new CubicEase { EasingMode = EasingMode.EaseOut }));
        foam.KeyFrames.Add(new LinearDoubleKeyFrame(peak * 0.9, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(4.5))));
        foam.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(8)), new QuadraticEase()));
        BeginAnimation(FoamHeightProperty, foam);
    }

    private void ShowGasLabel(string text)
    {
        GasLabel.Text = text;
        var rise = new DoubleAnimation(70, 8, TimeSpan.FromSeconds(3.5)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
        var fade = new DoubleAnimationUsingKeyFrames();
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.6))));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2.6))));
        fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(3.5))));
        GasLabel.BeginAnimation(Canvas.TopProperty, rise);
        GasLabel.BeginAnimation(OpacityProperty, fade);
    }

    // ---------------- Lasting state ----------------

    private void ApplyWithoutAnimation()
    {
        BeginAnimation(LevelProperty, null);
        SetValue(LevelProperty, FillFraction * LabSession.MaxVolumeMl * PixelsPerMl);
        SetLiquidBrushes(LiquidColor, animate: false);
        _solidBrush.Color = SolidColor;
        _precipitateBrush.Color = PrecipitateColor;
        SolidPileScale.ScaleX = SolidPileScale.ScaleY = SolidScale;
        SetValue(PrecipitateHeightProperty, HasPrecipitate ? PrecipitateLayerHeight : 0.0);
        UpdateSolidVisibility();
        UpdateHeat();
        LayoutContents();
    }

    private void AnimateLevel()
    {
        var target = FillFraction * LabSession.MaxVolumeMl * PixelsPerMl;
        BeginAnimation(LevelProperty, new DoubleAnimation(target, TimeSpan.FromSeconds(0.7))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
    }

    private void AnimateLiquidColor() => SetLiquidBrushes(LiquidColor, animate: true);

    private void SetLiquidBrushes(Color color, bool animate)
    {
        var surface = Blend(color, Colors.White, 0.35);
        if (!animate)
        {
            _liquidBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            _surfaceBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            _liquidBrush.Color = color;
            _surfaceBrush.Color = surface;
            return;
        }
        AnimateBrush(_liquidBrush, color, 1.8);
        AnimateBrush(_surfaceBrush, surface, 1.8);
    }

    private void AnimateBrush(SolidColorBrush brush, Color to, double seconds) =>
        brush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(to, TimeSpan.FromSeconds(seconds)));

    private void UpdateSolidVisibility() => SolidPile.Visibility = HasSolid ? Visibility.Visible : Visibility.Collapsed;

    private void AnimateSolidScale(double oldValue)
    {
        // Shrinking (used up in a reaction) is slow; growing back (new solid added) is quick.
        var seconds = SolidScale < oldValue ? 3.5 : 0.25;
        var animation = new DoubleAnimation(SolidScale, TimeSpan.FromSeconds(seconds)) { EasingFunction = new QuadraticEase() };
        SolidPileScale.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
        SolidPileScale.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
    }

    private void AnimatePrecipitateLayer()
    {
        if (HasPrecipitate)
        {
            BeginAnimation(PrecipitateHeightProperty, new DoubleAnimation(0, PrecipitateLayerHeight, TimeSpan.FromSeconds(2.5))
            {
                BeginTime = TimeSpan.FromSeconds(0.8),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
            });
        }
        else
        {
            BeginAnimation(PrecipitateHeightProperty, null);
            SetValue(PrecipitateHeightProperty, 0.0);
        }
    }

    private void UpdateHeat()
    {
        if (IsHeating)
        {
            var pulse = new DoubleAnimation(0.55, 0.95, TimeSpan.FromSeconds(0.9))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
            };
            PlateGlow.BeginAnimation(OpacityProperty, pulse);
            HeatGlow.BeginAnimation(OpacityProperty, pulse);
            PowerLight.Fill = Brushes.OrangeRed;
        }
        else
        {
            PlateGlow.BeginAnimation(OpacityProperty, null);
            HeatGlow.BeginAnimation(OpacityProperty, null);
            PlateGlow.Opacity = 0;
            HeatGlow.Opacity = 0;
            PowerLight.Fill = new SolidColorBrush(Color.FromRgb(0x5A, 0x60, 0x68));
        }
    }

    /// <summary>Positions the liquid, surface, precipitate and foam for the current animated values.</summary>
    private void LayoutContents()
    {
        var level = Level;
        LiquidRect.Height = Math.Max(0, level);
        Canvas.SetTop(LiquidRect, Bottom - level);
        LiquidRect.Visibility = level > 0.5 ? Visibility.Visible : Visibility.Collapsed;

        Canvas.SetTop(Surface, Bottom - level - Surface.Height / 2);
        Surface.Visibility = level > 4 ? Visibility.Visible : Visibility.Collapsed;

        var precipitate = (double)GetValue(PrecipitateHeightProperty);
        PrecipitateRect.Height = precipitate;
        Canvas.SetTop(PrecipitateRect, Bottom - precipitate);

        var foam = (double)GetValue(FoamHeightProperty);
        Foam.Height = foam;
        Canvas.SetTop(Foam, Bottom - level - foam + 6);
        Foam.Visibility = foam > 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void DrawMarks()
    {
        var stroke = new SolidColorBrush(Color.FromArgb(0xB0, 0x8F, 0xA6, 0xB8));
        stroke.Freeze();
        for (var ml = 25; ml <= 250; ml += 25)
        {
            var y = Bottom - ml * PixelsPerMl;
            var major = ml % 50 == 0;
            Marks.Children.Add(new Line { X1 = 226, X2 = major ? 244 : 236, Y1 = y, Y2 = y, Stroke = stroke, StrokeThickness = major ? 1.6 : 1 });
            if (!major)
                continue;
            var label = new TextBlock { Text = ml.ToString(), FontSize = 10, Foreground = stroke };
            Canvas.SetLeft(label, 204);
            Canvas.SetTop(label, y - 7);
            Marks.Children.Add(label);
        }
        var unit = new TextBlock { Text = "mL", FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = stroke };
        Canvas.SetLeft(unit, 222);
        Canvas.SetTop(unit, 52);
        Marks.Children.Add(unit);
    }

    private static Color Blend(Color a, Color b, double t) => Color.FromRgb(
        (byte)(a.R + (b.R - a.R) * t),
        (byte)(a.G + (b.G - a.G) * t),
        (byte)(a.B + (b.B - a.B) * t));
}
