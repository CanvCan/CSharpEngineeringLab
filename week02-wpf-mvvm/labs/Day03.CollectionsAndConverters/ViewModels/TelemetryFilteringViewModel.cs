using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day03.CollectionsAndConverters.Models;

namespace Day03.CollectionsAndConverters.ViewModels;

// TODO 1: Make this class 'partial' and inherit from ObservableObject
public partial class TelemetryFilteringViewModel : ObservableObject
{
    public ObservableCollection<DroneItem> AllDrones { get; } = new()
    {
        new DroneItem { Callsign = "UAV-01", Role = "RECON", Altitude = 320, BatteryPercent = 85, IsArmed = false },
        new DroneItem { Callsign = "UAV-02", Role = "STRIKE", Altitude = 450, BatteryPercent = 18, IsArmed = true },
        new DroneItem { Callsign = "UAV-03", Role = "RELAY", Altitude = 600, BatteryPercent = 62, IsArmed = false },
        new DroneItem { Callsign = "UAV-04", Role = "STRIKE", Altitude = 290, BatteryPercent = 41, IsArmed = true },
        new DroneItem { Callsign = "UAV-05", Role = "RECON", Altitude = 510, BatteryPercent = 94, IsArmed = false }
    };

    // TODO 2: Expose an ICollectionView property named 'FilteredDronesView' (get;)

    public ICollectionView FilteredDronesView { get; }


    // TODO 3: Define observable filter properties:
    // - _searchText (string, default string.Empty)
    // - _selectedRole (string, default "ALL")
    // - _onlyArmed (bool, default false)
    // - _sortByLowestBattery (bool, default false)
    // Note: Implement partial void On<PropertyName>Changed(...) hooks for each of these 4 properties
    // to call RefreshView() (and update SortDescriptions when _sortByLowestBattery changes).

    [ObservableProperty] private string _searchText = string.Empty;

    [ObservableProperty] private string _selectedRole = "ALL";

    [ObservableProperty] private bool _onlyArmed = false;

    [ObservableProperty] private bool _sortByLowestBattery = false;

    partial void OnSearchTextChanged(string value) => RefreshView();

    partial void OnSelectedRoleChanged(string value) => RefreshView();

    partial void OnOnlyArmedChanged(bool value) => RefreshView();

    partial void OnSortByLowestBatteryChanged(bool value)
    {
        FilteredDronesView.SortDescriptions.Clear();

        if (value)
        {
            FilteredDronesView.SortDescriptions.Add(
                new SortDescription(nameof(DroneItem.BatteryPercent), ListSortDirection.Ascending));
        }

        RefreshView();
    }


    public string[] AvailableRoles { get; } = new[] { "ALL", "RECON", "STRIKE", "RELAY" };

    public TelemetryFilteringViewModel()
    {
        // TODO 4: Initialize FilteredDronesView using CollectionViewSource.GetDefaultView(AllDrones)
        // and assign FilteredDronesView.Filter = FilterDrone;

        FilteredDronesView = CollectionViewSource.GetDefaultView(AllDrones);
        FilteredDronesView.Filter = FilterDrone;
    }

    private bool FilterDrone(object obj)
    {
        // TODO 5: Cast obj to DroneItem (return false if not DroneItem):
        // 1. If OnlyArmed is true and !drone.IsArmed -> return false
        // 2. If SelectedRole != "ALL" and !drone.Role.Equals(SelectedRole, StringComparison.OrdinalIgnoreCase) -> return false
        // 3. If !string.IsNullOrWhiteSpace(SearchText) and !drone.Callsign.Contains(SearchText, StringComparison.OrdinalIgnoreCase) -> return false
        // 4. Otherwise return true

        if (obj is not DroneItem drone)
            return false;

        if (OnlyArmed && !drone.IsArmed)
            return false;

        if (SelectedRole != "ALL" && !drone.Role.Equals(SelectedRole, StringComparison.OrdinalIgnoreCase))
            return false;

        if (!string.IsNullOrWhiteSpace(SearchText) &&
            !drone.Callsign.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    }

    // TODO 6: Add [RelayCommand] ClearFilters() that resets SearchText = string.Empty, SelectedRole = "ALL", OnlyArmed = false

    private void RefreshView()
    {
        FilteredDronesView?.Refresh();
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = string.Empty;
        SelectedRole = "ALL";
        OnlyArmed = false;
        SortByLowestBattery = false;
    }
}