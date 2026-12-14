using System.Windows.Controls;
using Day04.UiThreadAndDispatcher.Services;
using Day04.UiThreadAndDispatcher.ViewModels;

namespace Day04.UiThreadAndDispatcher.Views;

public partial class Ex03_DispatcherBatching : UserControl
{
    public Ex03_DispatcherBatching()
    {
        InitializeComponent();
        // TODO 5: Set DataContext to ThrottledTelemetryViewModel with WpfUiDispatcher
        DataContext = new ThrottledTelemetryViewModel(new WpfUiDispatcher());
    }
}