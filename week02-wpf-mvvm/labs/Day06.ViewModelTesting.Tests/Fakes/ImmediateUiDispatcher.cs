using Day05.DiAndServices.Services;

namespace Day06.ViewModelTesting.Tests.Fakes;

public sealed class ImmediateUiDispatcher : IUiDispatcher
{
    public int InvokeCount { get; private set; }

    // TODO 1:
    // - Implement Task InvokeAsync(Action action):
    //   * Increment InvokeCount
    //   * Execute action() synchronously right away (no WPF Dispatcher needed!)
    //   * Return Task.CompletedTask
    public Task InvokeAsync(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        InvokeCount++;
        action();
        return Task.CompletedTask;
    }


    bool IUiDispatcher.CheckAccess()
    {
        return true;
    }

    Task IUiDispatcher.InvokeAsync(Action action, UiDispatchPriority priority)
    {
        return InvokeAsync(action);
    }
}