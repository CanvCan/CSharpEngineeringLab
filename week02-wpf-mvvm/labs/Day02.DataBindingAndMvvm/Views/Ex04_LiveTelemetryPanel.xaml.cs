using System.Windows.Controls;
using Day02.DataBindingAndMvvm.ViewModels;

namespace Day02.DataBindingAndMvvm.Views;

public partial class Ex04_LiveTelemetryPanel : UserControl
{
    public Ex04_LiveTelemetryPanel()
    {
        InitializeComponent();

        // TODO 1: Assign a new TelemetryDashboardViewModel instance to DataContext
        DataContext = new TelemetryDashboardViewModel();
    }
}