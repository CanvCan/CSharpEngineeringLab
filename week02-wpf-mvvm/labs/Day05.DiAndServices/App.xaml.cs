using System.Windows;
using Day05.DiAndServices.Services;
using Day05.DiAndServices.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Day05.DiAndServices;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // TODO 4:
        // - Register FlightCommandViewModel as Transient
        // - Register AlertLogViewModel as Transient

        var services = new ServiceCollection();

        services.AddSingleton<IUiDispatcher, WpfUiDispatcher>();
        services.AddSingleton<ISystemClockService, SystemClockService>();
        services.AddSingleton<ITelemetryStreamService, SimulatedTelemetryService>();
        services.AddTransient<CompositionRootViewModel>();
        services.AddTransient<TelemetryMonitorViewModel>();
        services.AddTransient<FlightCommandViewModel>();
        services.AddTransient<AlertLogViewModel>();
        services.AddTransient<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}