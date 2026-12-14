using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day04.UiThreadAndDispatcher.Models;

namespace Day04.UiThreadAndDispatcher.ViewModels;

// TODO 1: Make this class 'partial' and inherit from ObservableObject
public partial class DispatcherLabViewModel : ObservableObject
{
    private CancellationTokenSource? _streamCts;

    public ObservableCollection<TelemetryLogEntry> Logs { get; } = new();

    // TODO 2: Define observable properties:
    // - _packetCount (int, default 0)
    // - _lastErrorMessage (string, default "NONE")
    // - _lastMarshalLatencyMs (double, default 0.0)
    // - _useSynchronousInvoke (bool, default false) -> toggles Dispatcher.Invoke vs Dispatcher.InvokeAsync
    // - _useBackgroundPriority (bool, default false) -> toggles DispatcherPriority.Normal vs DispatcherPriority.Background
    // - _isStreaming (bool, default false) -> add [NotifyCanExecuteChangedFor(nameof(StartSafeStreamCommand))] and [NotifyCanExecuteChangedFor(nameof(StopStreamCommand))]

    [ObservableProperty] private int _packetCount = 0;

    [ObservableProperty] private string _lastErrorMessage = "NONE";

    [ObservableProperty] private double _lastMarshalLatencyMs = 0.0;

    [ObservableProperty] private bool _useSynchronousInvoke = false;

    [ObservableProperty] private bool _useBackgroundPriority = false;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartSafeStreamCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopStreamCommand))]
    private bool _isStreaming = false;


    public int UiThreadId { get; } = Environment.CurrentManagedThreadId;

    // TODO 3: Implement [RelayCommand] UnsafeBackgroundAdd()
    // Run Task.Run(() => { ... }) that tries to call Logs.Add(new TelemetryLogEntry { ... })
    // directly from the background thread WITHOUT Dispatcher.
    // Wrap Logs.Add in try/catch (Exception ex) and set LastErrorMessage = $"{ex.GetType().Name}: {ex.Message}"

    [RelayCommand]
    private void UnsafeBackgroundAdd()
    {
        Task.Run(() =>
        {
            try
            {
                Logs.Insert(0, new TelemetryLogEntry
                {
                    ThreadId = Environment
                        .CurrentManagedThreadId, // Capture the worker thread ID (not UiThreadId) to verify the packet originated off the UI thread.
                    Source = "BackgroundThread",
                    Message = "Direct add attempt without Dispatcher..."
                });

                if (Logs.Count > 20)
                {
                    Logs.RemoveAt(Logs.Count - 1);
                }
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"{ex.GetType().Name}: {ex.Message}";
            }
        });
    }

    // TODO 4: Implement [RelayCommand(CanExecute = nameof(CanStart))] async Task StartSafeStreamAsync()
    // - Set IsStreaming = true, LastErrorMessage = "NONE"
    // - Create _streamCts = new CancellationTokenSource()
    // - Run a background loop inside Task.Run(async () => { ... }, _streamCts.Token):
    //   Every 200ms:
    //   1. Capture background ThreadId and build a TelemetryLogEntry
    //   2. Pick priority: UseBackgroundPriority ? DispatcherPriority.Background : DispatcherPriority.Normal
    //   3. Start a Stopwatch to measure how long the background thread waits:
    //      - If UseSynchronousInvoke == true:
    //          Call Application.Current.Dispatcher.Invoke(() => { Logs.Add(entry); PacketCount++; }, priority);
    //      - Else:
    //          Call await Application.Current.Dispatcher.InvokeAsync(() => { Logs.Add(entry); PacketCount++; }, priority);
    //   4. Stop Stopwatch and update LastMarshalLatencyMs = sw.Elapsed.TotalMilliseconds
    // - Catch OperationCanceledException cleanly, and in finally set IsStreaming = false.

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartSafeStreamAsync()
    {
        IsStreaming = true;
        LastErrorMessage = "NONE";

        _streamCts = new CancellationTokenSource();
        var token = _streamCts.Token;

        // Capture a local copy of the token to prevent NullReferenceException or ObjectDisposedException
        // if StopStream() disposes and nulls _streamCts while the background loop is running.

        try
        {
            await Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(200, token);

                    var entry = new TelemetryLogEntry
                    {
                        ThreadId = Environment.CurrentManagedThreadId,
                        Source = "TelemetryStream",
                        Message = "Safe background packet"
                    };

                    var priority = UseBackgroundPriority
                        ? DispatcherPriority.Background
                        : DispatcherPriority.Normal;

                    var sw = Stopwatch.StartNew();

                    if (UseSynchronousInvoke)
                    {
                        // Synchronous Invoke blocks the background thread until the UI thread finishes processing the delegate.
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Logs.Insert(0, entry);
                            if (Logs.Count > 20)
                            {
                                Logs.RemoveAt(Logs.Count - 1);
                            }

                            PacketCount++;
                        }, priority, token);
                    }
                    else
                    {
                        // Fire-and-forget InvokeAsync (without await) posts to the UI queue and lets the background loop continue immediately.
                        _ = Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            Logs.Insert(0, entry);
                            if (Logs.Count > 20)
                            {
                                Logs.RemoveAt(Logs.Count - 1);
                            }

                            PacketCount++;
                        }, priority);
                    }

                    sw.Stop();
                    LastMarshalLatencyMs = sw.Elapsed.TotalMilliseconds;
                }
            }, token);
        }
        catch (OperationCanceledException)
        {
            // Stream stopped cleanly
        }
        finally
        {
            IsStreaming = false;
        }
    }


    // TODO 5: Implement [RelayCommand(CanExecute = nameof(IsStreaming))] StopStream()
    // Cancel and dispose _streamCts.

    [RelayCommand(CanExecute = nameof(IsStreaming))]
    private void StopStream()
    {
        _streamCts?.Cancel();
        _streamCts?.Dispose();
        _streamCts = null;
    }


    // TODO 6: Implement [RelayCommand] SimulateUiLoad()
    // Simulate a heavy 1500ms UI thread stall (Thread.Sleep(1500)) ON THE UI THREAD
    // so you can observe how Synchronous Invoke blocks the background thread for ~1500ms
    // while Background priority defers until UI load finishes!

    [RelayCommand]
    private void SimulateUiLoad()
    {
        // Deliberately blocks the UI thread for 1500ms to simulate heavy UI work
        Thread.Sleep(1500);
    }

    private bool CanStart() => !IsStreaming;
}