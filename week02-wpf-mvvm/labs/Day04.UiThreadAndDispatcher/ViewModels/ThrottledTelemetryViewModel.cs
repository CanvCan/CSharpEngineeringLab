using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day04.UiThreadAndDispatcher.Models;
using Day04.UiThreadAndDispatcher.Services;

namespace Day04.UiThreadAndDispatcher.ViewModels;

// Notice: Still ZERO 'using System.Windows;'!
public partial class ThrottledTelemetryViewModel : ObservableObject
{
    private readonly IUiDispatcher _uiDispatcher;
    private readonly ConcurrentQueue<TelemetryLogEntry> _buffer = new();
    private CancellationTokenSource? _cts;

    public ObservableCollection<TelemetryLogEntry> TelemetryFeed { get; } = new();

    // TODO 1: Add observable properties:
    // - _producedCount (int)     -> Total packets produced in the background
    // - _uiFlushCount (int)      -> Total InvokeAsync (flush) calls dispatched to the UI thread
    // - _pendingInBuffer (int)   -> Current number of packets waiting in the buffer
    // - _isRunning (bool) with [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    //   and [NotifyCanExecuteChangedFor(nameof(StopCommand))]

    [ObservableProperty] private int _producedCount = 0;

    [ObservableProperty] private int _uiFlushCount = 0;

    [ObservableProperty] private int _pendingInBuffer = 0;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    private bool _isRunning = false;


    public ThrottledTelemetryViewModel(IUiDispatcher uiDispatcher)
    {
        _uiDispatcher = uiDispatcher;
    }

    // TODO 2: Implement [RelayCommand(CanExecute = nameof(CanStart))] async Task StartAsync()
    // - Set IsRunning = true, create _cts and token.
    // - Start TWO background loops concurrently using Task.WhenAll(producerTask, consumerTask):
    //   1) producerTask (Task.Run):
    //      Every 10ms (await Task.Delay(10, token)), create a TelemetryLogEntry
    //      (ThreadId = Environment.CurrentManagedThreadId, Source = "Sensor-100Hz", Message = "High-freq packet")
    //      and enqueue it into _buffer.
    //   2) consumerTask (Task.Run):
    //      Every 150ms (await Task.Delay(150, token)), drain all currently queued items from _buffer
    //      into a local List<TelemetryLogEntry> batch.
    //      If batch.Count > 0, call:
    //      await _uiDispatcher.InvokeAsync(() => { ... }, UiDispatchPriority.Background)
    //      Inside the Action:
    //      - Increment UiFlushCount
    //      - Add batch.Count to ProducedCount
    //      - Update PendingInBuffer = _buffer.Count
    //      - Insert items into TelemetryFeed (keep max 30 items)
    // - Catch OperationCanceledException cleanly and reset IsRunning = false in finally.


    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        IsRunning = true;
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            var producerTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(10, token);

                    var entry = new TelemetryLogEntry
                    {
                        ThreadId = Environment.CurrentManagedThreadId,
                        Source = "Sensor-100Hz",
                        Message = "High-freq packet"
                    };

                    _buffer.Enqueue(entry);
                }
            }, token);

            var consumerTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(150, token);

                    var batch = new List<TelemetryLogEntry>();
                    while (_buffer.TryDequeue(out var item))
                    {
                        batch.Add(item);
                    }

                    if (batch.Count > 0)
                    {
                        await _uiDispatcher.InvokeAsync(() =>
                        {
                            UiFlushCount++;
                            ProducedCount += batch.Count;
                            PendingInBuffer = _buffer.Count;

                            foreach (var entry in batch)
                            {
                                TelemetryFeed.Insert(0, entry);
                                if (TelemetryFeed.Count > 20)
                                {
                                    TelemetryFeed.RemoveAt(TelemetryFeed.Count - 1);
                                }
                            }
                        }, UiDispatchPriority.Background);
                    }
                }
            }, token);

            await Task.WhenAll(producerTask, consumerTask);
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


    // TODO 3: Implement [RelayCommand(CanExecute = nameof(IsRunning))] void Stop()
    // - Cancel and dispose _cts, set _cts = null.


    [RelayCommand(CanExecute = nameof(IsRunning))]
    private void Stop()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }


    // TODO 4: Implement private bool CanStart() => !IsRunning;
    private bool CanStart() => !IsRunning;
}