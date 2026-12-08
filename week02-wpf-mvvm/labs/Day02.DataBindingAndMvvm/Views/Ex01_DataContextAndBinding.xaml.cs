using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Day02.DataBindingAndMvvm.ViewModels;

namespace Day02.DataBindingAndMvvm.Views;

public partial class Ex01_DataContextAndBinding : UserControl
{
    // TODO 1: Create a private readonly field _drone of type PlainDroneModel

    private readonly PlainDroneModel _drone = new PlainDroneModel();

    public Ex01_DataContextAndBinding()
    {
        InitializeComponent();

        // TODO 2: Assign _drone to this UserControl's DataContext
        this.DataContext = _drone;
    }

    private void OnSimulateClimbClick(object sender, RoutedEventArgs e)
    {
        // TODO 3: Increase _drone.Altitude by 15.0
        _drone.Altitude += 15.0;
    }

    private void OnInspectClick(object sender, RoutedEventArgs e)
    {
        // TODO 4: Show a MessageBox displaying _drone.Callsign and _drone.Altitude
        MessageBox.Show($"Callsign: {_drone.Callsign} | Altitude: {_drone.Altitude}");
    }
}