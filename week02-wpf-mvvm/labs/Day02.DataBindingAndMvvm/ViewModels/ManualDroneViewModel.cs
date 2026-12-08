using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Day02.DataBindingAndMvvm.ViewModels;

// TODO 1: Implement the INotifyPropertyChanged interface on this class
public class ManualDroneViewModel : INotifyPropertyChanged
{
    // TODO 2: Declare the PropertyChanged event required by INotifyPropertyChanged
    public event PropertyChangedEventHandler? PropertyChanged;

    // TODO 3: Create private backing fields with initial values:
    // - _callsign = "UAV-BRAVO"
    // - _altitude = 150.0
    // - _flightMode = "GUIDED"

    private string _callsign = "UAV-BRAVO";
    private double _altitude = 150.0;
    private string _flightMode = "GUIDED";


    // TODO 4: Implement full properties (Callsign, Altitude, FlightMode).
    // In each setter:
    // 1. Check if the backing field already equals 'value' (if so, return early)
    // 2. Assign 'value' to the backing field
    // 3. Call OnPropertyChanged()

    // Passing 'Altitude' directly would evaluate its getter and pass the value (e.g., 150.0).
    // nameof(Altitude) resolves to the string "Altitude" at compile-time, ensuring typo and refactoring safety.

    public string Callsign
    {
        get => _callsign;
        set
        {
            if (_callsign == value) return;

            _callsign = value;

            OnPropertyChanged(nameof(Callsign));
        }
    }

    public double Altitude
    {
        get => _altitude;
        set
        {
            if (_altitude.Equals(value)) return;

            _altitude = value;

            OnPropertyChanged(nameof(Altitude));
        }
    }

    public string FlightMode
    {
        get => _flightMode;
        set
        {
            if (_flightMode == value) return;

            _flightMode = value;

            OnPropertyChanged(nameof(FlightMode));
        }
    }

    // TODO 5: Write a protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) helper
    // that invokes PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    // Notifies the UI that a property value has changed.
    // [CallerMemberName] automatically injects the calling property's name when no argument is passed.
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        // ?. is the null-conditional operator: invokes the event only if there are active subscribers (not null).
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}