using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Day07.OperatorControls.ViewModels;

public partial class OperatorConsoleViewModel(TimeProvider timeProvider) : ObservableObject
{
    // TODO 8 (Observable Telemetry & Operator State):
    // Add [ObservableProperty] fields for:
    // - AltitudeText (string, e.g. "0.0")
    // - SpeedText (string, e.g. "0.0")
    // - BatteryText (string, e.g. "100.0")
    // - IsBatteryWarning (bool)
    // - IsArmed (bool)
    // - UnreadCount (int)
    // Use CultureInfo.InvariantCulture / FormattableString.Invariant when formatting numeric telemetry strings
    // so tr-TR locale separators do not leak into readouts or future unit tests.

    private readonly TimeProvider _timeProvider = timeProvider;

    public OperatorConsoleViewModel()
        : this(TimeProvider.System)
    {
    }

    [ObservableProperty] private string _altitudeText = FormatTelemetry(0.0);

    [ObservableProperty] private string _speedText = FormatTelemetry(0.0);

    [ObservableProperty] private string _batteryText = FormatTelemetry(100.0);

    [ObservableProperty] private bool _isBatteryWarning;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ArmCommand))]
    [NotifyCanExecuteChangedFor(nameof(DisarmCommand))]
    private bool _isArmed;

    [ObservableProperty] private int _unreadCount;

    public ObservableCollection<string> Alerts { get; } = [];

    private static string FormatTelemetry(double value) =>
        value.ToString("0.0", CultureInfo.InvariantCulture);


    // TODO 9 (Commands, Guard Conditions & Newest-First Alert Ordering):
    // - Arm(): set IsArmed = true, prepend timestamped WARNING alert to Alerts (index 0), increment UnreadCount.
    // - Disarm(): set IsArmed = false, prepend INFO/WARNING alert to Alerts, increment UnreadCount.
    // - Rtl(): prepend CRITICAL alert to Alerts (index 0), increment UnreadCount.
    // - ClearAlerts(): clear Alerts and reset UnreadCount = 0.
    // - Optional: add CanExecute guards (e.g., CanArm => !IsArmed, CanDisarm => IsArmed) and NotifyCanExecuteChangedFor.

    [RelayCommand(CanExecute = nameof(CanArm))]
    private void Arm()
    {
        IsArmed = true;
        PrependAlert("WARNING", "Vehicle ARMED.");
    }

    [RelayCommand(CanExecute = nameof(CanDisarm))]
    private void Disarm()
    {
        IsArmed = false;
        PrependAlert("INFO", "Vehicle DISARMED.");
    }

    [RelayCommand]
    private void Rtl()
    {
        PrependAlert("CRITICAL", "Return-To-Launch (RTL) initiated.");
    }

    [RelayCommand(CanExecute = nameof(CanClearAlerts))]
    private void ClearAlerts()
    {
        Alerts.Clear();
        UnreadCount = 0;
        ClearAlertsCommand.NotifyCanExecuteChanged();
    }

    private bool CanArm() => !IsArmed;
    private bool CanDisarm() => IsArmed;
    private bool CanClearAlerts() => Alerts.Count != 0;

    private void PrependAlert(string level, string message)
    {
        var localNow = _timeProvider.GetLocalNow().DateTime;
        var timestamp = localNow.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        Alerts.Insert(0, $"[{timestamp}] {level}: {message}");
        UnreadCount++;
        ClearAlertsCommand.NotifyCanExecuteChanged();
    }
}