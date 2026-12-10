using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day03.CollectionsAndConverters.Models;

namespace Day03.CollectionsAndConverters.ViewModels;

// TODO 1: Make this class 'partial' and inherit from ObservableObject
public partial class FleetOverviewViewModel : ObservableObject
{
    private int _nextDroneNumber = 4;

    // TODO 2: Define an ObservableCollection<DroneItem> named 'Drones'
    // Initialize it with 3 sample UAVs (e.g., UAV-01 RECON, UAV-02 STRIKE, UAV-03 RELAY)

    public ObservableCollection<DroneItem> Drones { get; } = new()
    {
        new DroneItem { Callsign = "UAV-01", Role = "RECON" },
        new DroneItem { Callsign = "UAV-02", Role = "STRIKE" },
        new DroneItem { Callsign = "UAV-03", Role = "RELAY" }
    };


    // TODO 3: Define an observable property '_selectedDrone' (DroneItem?)
    // Add [NotifyCanExecuteChangedFor(nameof(RemoveSelectedCommand))]
    // and [NotifyCanExecuteChangedFor(nameof(ToggleSelectedArmCommand))]

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleSelectedArmCommand))]
    private DroneItem? _selectedDrone;


    public FleetOverviewViewModel()
    {
        // TODO 4: Set SelectedDrone to Drones.FirstOrDefault()
        SelectedDrone = Drones.FirstOrDefault();
    }

    // TODO 5: Implement [RelayCommand] methods:
    // - AddDrone() -> creates a new DroneItem with $"UAV-{_nextDroneNumber++:D2}", adds to Drones, sets SelectedDrone to it
    // - RemoveSelected() [CanExecute = nameof(HasSelection)] -> removes SelectedDrone from Drones, sets SelectedDrone = Drones.FirstOrDefault()
    // - ToggleSelectedArm() [CanExecute = nameof(HasSelection)] -> flips SelectedDrone.IsArmed (if SelectedDrone is not null)
    // - SimulateDrain() -> decreases BatteryPercent by 10 (clamped at 0) for ALL drones in Drones (proves row-level INotifyPropertyChanged)
    // Helper: private bool HasSelection() => SelectedDrone is not null;

    [RelayCommand]
    private void AddDrone()
    {
        DroneItem drone = new DroneItem { Callsign = $"UAV-{_nextDroneNumber++:D2}" };
        Drones.Add(drone);
        SelectedDrone = drone;
    }

    // Defensive null-check is required because the C# compiler cannot
    // see null-safety from the CanExecute attribute, and the method
    // could be invoked directly outside the UI command pipeline.

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void RemoveSelected()
    {
        if (SelectedDrone is not null)
        {
            Drones.Remove(SelectedDrone);
            SelectedDrone = Drones.FirstOrDefault();
        }
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void ToggleSelectedArm()
    {
        if (SelectedDrone is not null)
        {
            SelectedDrone.IsArmed = !SelectedDrone.IsArmed;
        }
    }

    [RelayCommand]
    private void SimulateDrain()
    {
        foreach (var drone in Drones)
        {
            if (drone.BatteryPercent - 10 < 0)
            {
                drone.BatteryPercent = 0;
            }
            else
            {
                drone.BatteryPercent -= 10;
            }
        }
    }

    private bool HasSelection()
    {
        return SelectedDrone != null;
    }
}