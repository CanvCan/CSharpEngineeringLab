using System.Windows;
using System.Windows.Controls;
using Day04.UiThreadAndDispatcher.Services;
using Day04.UiThreadAndDispatcher.ViewModels;

namespace Day04.UiThreadAndDispatcher.Views;

public partial class Ex02_UiDispatcherAbstraction : UserControl
{
    public Ex02_UiDispatcherAbstraction()
    {
        InitializeComponent();
        DataContext = new DecoupledTelemetryViewModel(new WpfUiDispatcher(), "WpfUiDispatcher");
    }

    private void OnSwitchToWpfDispatcher(object sender, RoutedEventArgs e)
    {
        if (DataContext is DecoupledTelemetryViewModel { ActiveStrategyName: "WpfUiDispatcher" })
            return;

        (DataContext as DecoupledTelemetryViewModel)?.StopCommand.Execute(null);
        DataContext = new DecoupledTelemetryViewModel(new WpfUiDispatcher(), "WpfUiDispatcher");
    }

    private void OnSwitchToSyncContext(object sender, RoutedEventArgs e)
    {
        if (DataContext is DecoupledTelemetryViewModel { ActiveStrategyName: "SyncContextUiDispatcher" })
            return;

        (DataContext as DecoupledTelemetryViewModel)?.StopCommand.Execute(null);
        DataContext = new DecoupledTelemetryViewModel(new SyncContextUiDispatcher(), "SyncContextUiDispatcher");
    }
}