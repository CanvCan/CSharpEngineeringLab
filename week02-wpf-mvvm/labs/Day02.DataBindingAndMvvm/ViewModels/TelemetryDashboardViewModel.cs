using System;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Day02.DataBindingAndMvvm.ViewModels;

// TODO 1: Make this class 'partial' and inherit from ObservableObject
public partial class TelemetryDashboardViewModel : ObservableObject
{
    private readonly DispatcherTimer _timer;
    private readonly Random _random = new();

    // TODO 2: Define observable properties:
    // - _callsign = "UAV-DELTA"
    // - _altitude = 250.0
    // - _groundSpeed = 18.5
    // - _batteryPercent = 100.0  (Add [NotifyPropertyChangedFor(nameof(BatteryStatus))])
    // - _flightMode = "MISSION"
    // - _isStreaming = false     (Add [NotifyCanExecuteChangedFor(nameof(StartTelemetryCommand))]
    //                             and [NotifyCanExecuteChangedFor(nameof(StopTelemetryCommand))])

    [ObservableProperty] private string _callsign = "UAV-DELTA";

    [ObservableProperty] private double _altitude = 250.0;

    [ObservableProperty] private double _groundSpeed = 18.5;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BatteryStatus))]
    [NotifyCanExecuteChangedFor(nameof(StartTelemetryCommand))]
    [NotifyCanExecuteChangedFor(nameof(RechargeBatteryCommand))]
    private double _batteryPercent = 100.0;

    [ObservableProperty] private string _flightMode = "MISSION";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartTelemetryCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopTelemetryCommand))]
    [NotifyCanExecuteChangedFor(nameof(RechargeBatteryCommand))]
    private bool _isStreaming = false;

    // TODO 3: Add an ObservableCollection<string> property named 'TelemetryLogs' initialized to new()

    public ObservableCollection<string> TelemetryLogs { get; } = new();


    // TODO 4: Add a computed read-only property 'BatteryStatus' (string):
    // Returns "CRITICAL" if BatteryPercent < 20, "LOW" if BatteryPercent < 45, otherwise "NOMINAL"

    public string BatteryStatus
    {
        get
        {
            if (BatteryPercent < 20)
            {
                return "CRITICAL";
            }
            else if (BatteryPercent < 45)
            {
                return "LOW";
            }
            else
            {
                return "NOMINAL";
            }
        }
    }


    public TelemetryDashboardViewModel()
    {
        // TODO 5: Initialize _timer with Interval = TimeSpan.FromMilliseconds(800)
        // Subscribe _timer.Tick to OnTelemetryTick

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(800)
        };
        _timer.Tick += OnTelemetryTick;
    }

    private void OnTelemetryTick(object? sender, EventArgs e)
    {
        // TODO 6: Simulate live flight data on each tick:
        // - Vary Altitude randomly by -4.0 to +5.0 meters (clamped >= 0)
        // - Vary GroundSpeed randomly between 14.0 and 24.0 m/s
        // - Decrease BatteryPercent by 1.5 (if <= 0, clamp to 0, stop timer, set IsStreaming = false, log "BATTERY DEPLETED")
        // - Insert a formatted log entry at index 0 of TelemetryLogs:
        //   $"[{DateTime.Now:HH:mm:ss}] ALT: {Altitude:F1}m | SPD: {GroundSpeed:F1}m/s | BAT: {BatteryPercent:F0}%"
        // - Keep TelemetryLogs capped at max 20 items (remove last if Count > 20)

        // 1. Vary Altitude randomly between -4.0 and +5.0 meters (clamped at 0)
        double altitudeDelta = (_random.NextDouble() * 9.0) - 4.0;
        if (Altitude + altitudeDelta < 0)
        {
            Altitude = 0;
        }
        else
        {
            Altitude += altitudeDelta;
        }

        // 2. Vary GroundSpeed randomly between 14.0 and 24.0 m/s
        GroundSpeed = 14.0 + (_random.NextDouble() * 10.0);

        // 3. Decrease BatteryPercent by 1.5; if <= 0, clamp to 0, stop timer, and log depletion
        if (BatteryPercent - 1.5 <= 0)
        {
            BatteryPercent = 0;
            _timer.Stop();
            IsStreaming = false;
            TelemetryLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] BATTERY DEPLETED");
            return;
        }
        else
        {
            BatteryPercent -= 1.5;
        }

        // 4. Insert the formatted telemetry entry at the top of TelemetryLogs (index 0)
        TelemetryLogs.Insert(0,
            $"[{DateTime.Now:HH:mm:ss}] ALT: {Altitude:F1}m | SPD: {GroundSpeed:F1}m/s | BAT: {BatteryPercent:F0}%");

        // 5. Keep TelemetryLogs capped at a maximum of 20 items (remove the oldest entry at the end)
        while (TelemetryLogs.Count > 20)
        {
            TelemetryLogs.RemoveAt(TelemetryLogs.Count - 1);
        }
    }

    // TODO 7: Implement [RelayCommand] methods with CanExecute guards:
    // - StartTelemetry() [CanExecute = nameof(CanStart)] -> starts _timer, sets IsStreaming = true, logs "TELEMETRY STREAM STARTED"
    // - StopTelemetry()  [CanExecute = nameof(CanStop)]  -> stops _timer, sets IsStreaming = false, logs "TELEMETRY STREAM PAUSED"
    // - TriggerRtl()     -> sets FlightMode = "RTL", logs "RTL COMMAND ENGAGED"
    // - ClearLogs()      -> clears TelemetryLogs
    // (Helpers: private bool CanStart() => !IsStreaming; and private bool CanStop() => IsStreaming;)

    [RelayCommand(CanExecute = nameof(CanStart))]
    private void StartTelemetry()
    {
        _timer.Start();
        IsStreaming = true;
        TelemetryLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] TELEMETRY STREAM STARTED");
    }

    private bool CanStart()
    {
        if (IsStreaming == false && BatteryPercent > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void StopTelemetry()
    {
        _timer.Stop();
        IsStreaming = false;
        TelemetryLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] TELEMETRY STREAM PAUSED");
    }

    private bool CanStop()
    {
        if (IsStreaming == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    [RelayCommand]
    private void TriggerRtl()
    {
        FlightMode = "RTL";
        TelemetryLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] RTL COMMAND ENGAGED");
    }

    [RelayCommand]
    private void ClearLogs()
    {
        TelemetryLogs.Clear();
    }


    [RelayCommand(CanExecute = nameof(CanRecharge))]
    private void RechargeBattery()
    {
        BatteryPercent = 100.0;
        TelemetryLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] BATTERY RECHARGED TO 100%");
    }

    private bool CanRecharge()
    {
        if (!IsStreaming && BatteryPercent < 100.0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}