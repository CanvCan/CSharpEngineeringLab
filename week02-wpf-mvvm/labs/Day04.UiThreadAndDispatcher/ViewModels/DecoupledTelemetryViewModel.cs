using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day04.UiThreadAndDispatcher.Models;
using Day04.UiThreadAndDispatcher.Services;

namespace Day04.UiThreadAndDispatcher.ViewModels;

// Notice: ZERO 'using System.Windows;' in this ViewModel!
// TODO 1: Make partial and inherit from ObservableObject
public partial class DecoupledTelemetryViewModel : ObservableObject
{
    private readonly IUiDispatcher _uiDispatcher;
    private CancellationTokenSource? _cts;

    public ObservableCollection<TelemetryLogEntry> TelemetryFeed { get; } = new();

    // TODO 2: Add observable properties:
    // - _activeStrategyName (string)
    // - _totalReceived (int)
    // - _isRunning (bool) with [NotifyCanExecuteChangedFor(nameof(StartCommand))] and [NotifyCanExecuteChangedFor(nameof(StopCommand))]

    [ObservableProperty] private string _activeStrategyName;

    [ObservableProperty] private int _totalReceived = 0;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    private bool _isRunning = false;

    public DecoupledTelemetryViewModel(IUiDispatcher uiDispatcher, string strategyName = "WpfUiDispatcher")
    {
        _uiDispatcher = uiDispatcher;
        _activeStrategyName = strategyName;
    }

    // TODO 3: Implement [RelayCommand(CanExecute = nameof(CanStart))] async Task StartAsync()
    // Run background Task.Run loop (every 300ms):
    // Build TelemetryLogEntry with Environment.CurrentManagedThreadId and ActiveStrategyName,
    // then call await _uiDispatcher.InvokeAsync(() => { ... }, UiDispatchPriority.Normal)
    // to insert into TelemetryFeed (keep max 25 items) and increment TotalReceived.

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        IsRunning = true;
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            await Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(300, token);

                    var entry = new TelemetryLogEntry
                    {
                        ThreadId = Environment.CurrentManagedThreadId,
                        Source = ActiveStrategyName,
                        Message = "Decoupled packet"
                    };

                    await _uiDispatcher.InvokeAsync(() =>
                    {
                        TelemetryFeed.Insert(0, entry);
                        if (TelemetryFeed.Count > 25)
                        {
                            TelemetryFeed.RemoveAt(TelemetryFeed.Count - 1);
                        }

                        TotalReceived++;
                    }, UiDispatchPriority.Normal);
                }
            }, token);
        }
        catch (OperationCanceledException)
        {
            // Stream stopped cleanly
        }
        finally
        {
            IsRunning = false;
        }
    }


    // TODO 4: Implement [RelayCommand(CanExecute = nameof(IsRunning))] Stop()

    [RelayCommand(CanExecute = nameof(IsRunning))]
    private void Stop()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    private bool CanStart() => !IsRunning;
}