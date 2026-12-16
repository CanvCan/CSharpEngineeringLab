using System.Windows;
using System.Windows.Threading;

namespace Day05.DiAndServices.Services;

public sealed class WpfUiDispatcher : IUiDispatcher
{
    private readonly Dispatcher _dispatcher;

    public WpfUiDispatcher()
    {
        _dispatcher = Application.Current?.Dispatcher
            ?? throw new InvalidOperationException("WPF Application Dispatcher is not available.");
    }

    public bool CheckAccess() => _dispatcher.CheckAccess();

    public Task InvokeAsync(Action action, UiDispatchPriority priority = UiDispatchPriority.Normal)
    {
        var wpfPriority = priority switch
        {
            UiDispatchPriority.Background => DispatcherPriority.Background,
            UiDispatchPriority.High => DispatcherPriority.Send,
            _ => DispatcherPriority.Normal
        };

        return _dispatcher.InvokeAsync(action, wpfPriority).Task;
    }
}
