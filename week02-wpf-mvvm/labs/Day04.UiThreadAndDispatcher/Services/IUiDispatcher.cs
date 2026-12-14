using System;
using System.Threading.Tasks;

namespace Day04.UiThreadAndDispatcher.Services;

public enum UiDispatchPriority
{
    Normal,
    Background
}

public interface IUiDispatcher
{
    bool CheckAccess();
    Task InvokeAsync(Action action, UiDispatchPriority priority = UiDispatchPriority.Normal);
}
