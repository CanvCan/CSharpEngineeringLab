namespace Day05.DiAndServices.Services;

public enum UiDispatchPriority
{
    Background,
    Normal,
    High
}

public interface IUiDispatcher
{
    bool CheckAccess();
    Task InvokeAsync(Action action, UiDispatchPriority priority = UiDispatchPriority.Normal);
}
