using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Day07.OperatorControls.Controls;

public partial class AlertFeedControl : UserControl
{
    public AlertFeedControl()
    {
        InitializeComponent();
    }

    // TODO 7 (Feed DependencyProperties):
    // Register DependencyProperties for:
    // - UnreadCount (int, default 0)
    // - Alerts (IEnumerable?, default null)
    // - ClearCommand (ICommand?, default null)
    // Ensure collection updates (ObservableCollection) continue to notify ListBox via ItemsSource binding.

    public static readonly DependencyProperty UnreadCountProperty =
        DependencyProperty.Register(nameof(UnreadCount), typeof(int), typeof(AlertFeedControl),
            new PropertyMetadata(0));

    public int UnreadCount
    {
        get => (int)GetValue(UnreadCountProperty);
        set => SetValue(UnreadCountProperty, value);
    }

    public static readonly DependencyProperty AlertsProperty =
        DependencyProperty.Register(nameof(Alerts), typeof(IEnumerable), typeof(AlertFeedControl),
            new PropertyMetadata(null));

    public IEnumerable Alerts
    {
        get => (IEnumerable)GetValue(AlertsProperty);
        set => SetValue(AlertsProperty, value);
    }

    public static readonly DependencyProperty ClearCommandProperty =
        DependencyProperty.Register(nameof(ClearCommand), typeof(ICommand), typeof(AlertFeedControl),
            new PropertyMetadata(null));

    public ICommand ClearCommand
    {
        get => (ICommand)GetValue(ClearCommandProperty);
        set => SetValue(ClearCommandProperty, value);
    }
}