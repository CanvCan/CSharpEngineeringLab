using System.Windows;
using Day05.DiAndServices.ViewModels;

namespace Day05.DiAndServices;

public partial class MainWindow : Window
{
    // TODO 3:
    // - Add FlightCommandViewModel and AlertLogViewModel to constructor parameters
    // - Assign Ex03View.CommandPanel.DataContext = commandVm;
    // - Assign Ex03View.AlertPanel.DataContext = alertVm;

    public MainWindow(
        CompositionRootViewModel ex01ViewModel,
        TelemetryMonitorViewModel ex02ViewModel,
        FlightCommandViewModel commandVm,
        AlertLogViewModel alertVm)
    {
        InitializeComponent();
        Ex01View.DataContext = ex01ViewModel;
        Ex02View.DataContext = ex02ViewModel;
        Ex03View.CommandPanel.DataContext = commandVm;
        Ex03View.AlertPanel.DataContext = alertVm;
    }
}