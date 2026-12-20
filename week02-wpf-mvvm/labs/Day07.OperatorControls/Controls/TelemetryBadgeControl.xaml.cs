using System.Windows;
using System.Windows.Controls;

namespace Day07.OperatorControls.Controls;

public partial class TelemetryBadgeControl : UserControl
{
    public TelemetryBadgeControl()
    {
        InitializeComponent();
    }

    // TODO 2 (DependencyProperty Registration — Label):
    // Register LabelProperty (string, default string.Empty) on TelemetryBadgeControl.
    // Remember: CLR wrapper must only call GetValue/SetValue; never put business logic or side effects in the setter.
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(TelemetryBadgeControl),
            new PropertyMetadata(string.Empty));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    // TODO 3 (Remaining DependencyProperties — Value, Unit, IsWarning):
    // - ValueProperty (string, default "--")
    // - UnitProperty (string, default string.Empty)
    // - IsWarningProperty (bool, default false; optional PropertyChangedCallback if you also expose a read-only visual state DP)
    // Verify exact naming convention: <Name>Property + CLR property <Name> so XAML parser and binding engine resolve them.

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(TelemetryBadgeControl),
            new PropertyMetadata("--"));

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }


    public static readonly DependencyProperty UnitProperty =
        DependencyProperty.Register(nameof(Unit), typeof(string), typeof(TelemetryBadgeControl),
            new PropertyMetadata(string.Empty));

    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public static readonly DependencyProperty IsWarningProperty =
        DependencyProperty.Register(nameof(IsWarning), typeof(bool), typeof(TelemetryBadgeControl),
            new PropertyMetadata(false));

    public bool IsWarning
    {
        get => (bool)GetValue(IsWarningProperty);
        set => SetValue(IsWarningProperty, value);
    }
}