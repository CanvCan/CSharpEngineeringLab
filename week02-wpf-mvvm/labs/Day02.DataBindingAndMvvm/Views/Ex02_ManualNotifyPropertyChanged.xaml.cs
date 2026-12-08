using System.Windows;
using System.Windows.Controls;
using Day02.DataBindingAndMvvm.ViewModels;

namespace Day02.DataBindingAndMvvm.Views;

public partial class Ex02_ManualNotifyPropertyChanged : UserControl
{
    // TODO 1: Create a private readonly field _viewModel of type ManualDroneViewModel

    private readonly ManualDroneViewModel _viewModel = new ManualDroneViewModel();

    public Ex02_ManualNotifyPropertyChanged()
    {
        InitializeComponent();

        // TODO 2: Set DataContext to _viewModel
        this.DataContext = _viewModel;
    }

    private void OnClimbClick(object sender, RoutedEventArgs e)
    {
        // TODO 3: Increase _viewModel.Altitude by 25.0
        _viewModel.Altitude += 25.0;
    }

    private void OnDescendClick(object sender, RoutedEventArgs e)
    {
        // TODO 4: Decrease _viewModel.Altitude by 25.0 (prevent going below 0)
        if (_viewModel.Altitude - 25.0 < 0)
        {
            _viewModel.Altitude = 0;
        }
        else
        {
            _viewModel.Altitude -= 25.0;
        }
    }

    private void OnSwitchRtlClick(object sender, RoutedEventArgs e)
    {
        // TODO 5: Toggle _viewModel.FlightMode between "GUIDED" and "RTL"
        if (_viewModel.FlightMode == "GUIDED")
        {
            _viewModel.FlightMode = "RTL";
        }
        else
        {
            _viewModel.FlightMode = "GUIDED";
        }
    }
}