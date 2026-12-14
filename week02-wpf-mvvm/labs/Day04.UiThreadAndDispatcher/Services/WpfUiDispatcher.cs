using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Day04.UiThreadAndDispatcher.Services;

// TODO 1: Implement IUiDispatcher using System.Windows.Threading.Dispatcher
public class WpfUiDispatcher : IUiDispatcher
{
    private readonly Dispatcher _dispatcher;

    public WpfUiDispatcher(Dispatcher? dispatcher = null)
    {
        _dispatcher = dispatcher ?? Application.Current.Dispatcher;
    }

    // TODO 2: Implement CheckAccess() delegating to _dispatcher.CheckAccess()

    public bool CheckAccess()
    {
        return _dispatcher.CheckAccess();
    }

    // TODO 3: Implement InvokeAsync(Action action, UiDispatchPriority priority)
    // - If _dispatcher.CheckAccess() is true, execute action() directly and return Task.CompletedTask
    // - Otherwise map UiDispatchPriority to DispatcherPriority (Background vs Normal)
    //   and return _dispatcher.InvokeAsync(action, wpfPriority).Task

    public Task InvokeAsync(Action action, UiDispatchPriority priority = UiDispatchPriority.Normal)
    {
        if (_dispatcher.CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        var wpfPriority = priority == UiDispatchPriority.Background
            ? DispatcherPriority.Background
            : DispatcherPriority.Normal;

        return _dispatcher.InvokeAsync(action, wpfPriority).Task;
    }
}