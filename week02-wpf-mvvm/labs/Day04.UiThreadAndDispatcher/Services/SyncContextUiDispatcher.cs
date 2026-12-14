using System;
using System.Threading;
using System.Threading.Tasks;

namespace Day04.UiThreadAndDispatcher.Services;

// TODO 1: Implement IUiDispatcher using pure .NET SynchronizationContext (NO System.Windows dependency!)
public class SyncContextUiDispatcher : IUiDispatcher
{
    private readonly SynchronizationContext _syncContext;
    private readonly int _uiThreadId;

    public SyncContextUiDispatcher()
    {
        _syncContext = SynchronizationContext.Current
                       ?? throw new InvalidOperationException(
                           "Must be constructed on a thread with an active SynchronizationContext (UI Thread).");
        _uiThreadId = Environment.CurrentManagedThreadId;
    }

    // TODO 2: Implement CheckAccess() comparing Environment.CurrentManagedThreadId == _uiThreadId

    public bool CheckAccess()
    {
        return Environment.CurrentManagedThreadId == _uiThreadId;
    }


    // TODO 3: Implement InvokeAsync(Action action, UiDispatchPriority priority)
    // - If CheckAccess() is true, run action() and return Task.CompletedTask
    // - Otherwise create a TaskCompletionSource, call _syncContext.Post(_ => { ... }, null)
    //   that runs action() and calls tcs.SetResult() (or SetException on catch), and return tcs.Task

    public Task InvokeAsync(Action action, UiDispatchPriority priority = UiDispatchPriority.Normal)
    {
        if (CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        var tcs = new TaskCompletionSource();

        _syncContext.Post(_ =>
        {
            try
            {
                action();
                tcs.SetResult();
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        }, null);

        return tcs.Task;
    }
}