using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Day02.DataBindingAndMvvm.ViewModels;

// TODO 1: Make this class 'partial' and inherit from ObservableObject
public partial class ToolkitDroneViewModel : ObservableObject
{
    // TODO 2: Define observable fields using [ObservableProperty]:
    // - _callsign = "UAV-CHARLIE"
    // - _altitude = 200.0  (Also add [NotifyPropertyChangedFor(nameof(FlightPhase))] so FlightPhase updates automatically)
    // - _flightMode = "AUTO"

    [ObservableProperty] private string _callsign = "UAV-CHARLIE";


    [ObservableProperty] [NotifyPropertyChangedFor(nameof(FlightPhase))]
    private double _altitude = 200.0;

    [ObservableProperty] private string _flightMode = "AUTO";


    // TODO 3: Add a computed read-only property 'FlightPhase' (string):
    // Returns "GROUNDED" if Altitude <= 0, "LOW ALTITUDE" if Altitude < 100, otherwise "CRUISING"

    // Computed read-only property: no 'set' block and doesn't store data in memory;
    // recalculates dynamically on each read.

    // Note: Since it has no setter, Altitude's setter (or [NotifyPropertyChangedFor]) must notify
    // the UI when Altitude changes.

    public string FlightPhase
    {
        get
        {
            if (Altitude <= 0)
            {
                return "GROUNDED";
            }
            else if (Altitude < 100)
            {
                return "LOW ALTITUDE";
            }
            else
            {
                return "CRUISING";
            }
        }
    }

    // TODO 4: Implement [RelayCommand] methods (no Click handlers in code-behind anymore!):
    // - Climb()     -> increases Altitude by 30.0
    // - Descend()   -> decreases Altitude by 30.0 (clamped at 0)
    // - ToggleRtl() -> toggles FlightMode between "AUTO" and "RTL"

    // Always modify the generated 'Altitude' property rather than the backing '_altitude' field;
    // mutating '_altitude' directly bypasses the setter and
    // won't trigger PropertyChanged (or update FlightPhase).

    [RelayCommand]
    private void Climb()
    {
        Altitude += 30.0;
    }

    [RelayCommand]
    private void Descend()
    {
        if (Altitude - 30.0 < 0)
        {
            Altitude = 0;
        }
        else
        {
            Altitude -= 30.0;
        }
    }

    [RelayCommand]
    private void ToggleRtl()
    {
        FlightMode = FlightMode == "AUTO" ? "RTL" : "AUTO";
    }
}