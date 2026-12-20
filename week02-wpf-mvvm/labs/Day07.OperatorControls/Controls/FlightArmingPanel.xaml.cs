using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Day07.OperatorControls.Controls;

public partial class FlightArmingPanel : UserControl
{
    public FlightArmingPanel()
    {
        InitializeComponent();
    }

    // TODO 5 (Command & State DependencyProperties):
    // Register DependencyProperties for:
    // - ArmCommand (ICommand?, default null)
    // - DisarmCommand (ICommand?, default null)
    // - RtlCommand (ICommand?, default null)
    // - IsArmed (bool, default false)
    // Note: Do NOT subscribe to WeakReferenceMessenger or call telemetry services here; keep the control reusable.

    public static readonly DependencyProperty ArmCommandProperty =
        DependencyProperty.Register(nameof(ArmCommand), typeof(ICommand), typeof(FlightArmingPanel),
            new PropertyMetadata(null));

    public ICommand ArmCommand
    {
        get => (ICommand)GetValue(ArmCommandProperty);
        set => SetValue(ArmCommandProperty, value);
    }

    public static readonly DependencyProperty DisarmCommandProperty =
        DependencyProperty.Register(nameof(DisarmCommand), typeof(ICommand), typeof(FlightArmingPanel),
            new PropertyMetadata(null));

    public ICommand DisarmCommand
    {
        get => (ICommand)GetValue(DisarmCommandProperty);
        set => SetValue(DisarmCommandProperty, value);
    }

    public static readonly DependencyProperty RtlCommandProperty =
        DependencyProperty.Register(nameof(RtlCommand), typeof(ICommand), typeof(FlightArmingPanel),
            new PropertyMetadata(null));

    public ICommand RtlCommand
    {
        get => (ICommand)GetValue(RtlCommandProperty);
        set => SetValue(RtlCommandProperty, value);
    }

    public static readonly DependencyProperty IsArmedProperty =
        DependencyProperty.Register(nameof(IsArmed), typeof(bool), typeof(FlightArmingPanel),
            new PropertyMetadata(false));

    public bool IsArmed
    {
        get => (bool)GetValue(IsArmedProperty);
        set => SetValue(IsArmedProperty, value);
    }
}