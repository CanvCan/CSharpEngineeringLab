using CommunityToolkit.Mvvm.ComponentModel;

namespace Day03.CollectionsAndConverters.Models;

// TODO 1: Make this class 'partial' and inherit from ObservableObject
public partial class DroneItem : ObservableObject
{
    // TODO 2: Define observable properties:
    // - _callsign (string, default "UAV-01")
    // - _role (string, default "RECON")
    // - _altitude (double, default 150.0)
    // - _batteryPercent (double, default 100.0)
    // - _isArmed (bool, default false)
    [ObservableProperty] private string _callsign = "UAV-01";

    [ObservableProperty] private string _role = "RECON";

    [ObservableProperty] private double _altitude = 250.0;

    [ObservableProperty] private double _batteryPercent = 100.0;

    [ObservableProperty] private bool _isArmed = false;
}