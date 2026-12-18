using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day05.DiAndServices.Models;
using Day05.DiAndServices.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace Day05.DiAndServices.ViewModels;

public partial class TelemetryMonitorViewModel : ObservableObject, IDisposable
{
    private readonly ITelemetryStreamService _telemetryService;
    private readonly IUiDispatcher _dispatcher;

    public ObservableCollection<TelemetrySample> RecentSamples { get; } = new();

    [ObservableProperty] private string _streamState = "STOPPED";

    [ObservableProperty] private string _liveReadout = "Altitude: -- m | Speed: -- m/s | Battery: -- %";

    // TODO 2:
    // - Inject ITelemetryStreamService and IUiDispatcher in constructor
    // - Subscribe to _telemetryService.TelemetryReceived += OnTelemetryReceived
    // - Implement [RelayCommand] void StartStream() -> call _telemetryService.Start() and update StreamState = "STREAMING (10 Hz)"
    // - Implement [RelayCommand] void StopStream() -> call _telemetryService.Stop() and update StreamState = "STOPPED"
    // - Implement OnTelemetryReceived(TelemetrySample sample):
    //   * Remember: this fires on a background thread! Use _dispatcher.InvokeAsync(...)
    //   * Inside UI callback: update LiveReadout, insert sample at index 0 of RecentSamples, keep max 25 items
    // - Implement Dispose(): unsubscribe (_telemetryService.TelemetryReceived -= OnTelemetryReceived)

    public TelemetryMonitorViewModel(ITelemetryStreamService telemetryStreamService, IUiDispatcher wpfUiDispatcher)
    {
        _telemetryService = telemetryStreamService;
        _dispatcher = wpfUiDispatcher;
        _telemetryService.TelemetryReceived += OnTelemetryReceived;
    }

    [RelayCommand]
    public void StartStream()
    {
        _telemetryService.Start();
        StreamState = "STREAMING (10 Hz)";
    }

    [RelayCommand]
    public void StopStream()
    {
        _telemetryService.Stop();
        StreamState = "STOPPED";
    }

    public void OnTelemetryReceived(TelemetrySample sample)
    {
        _ = _dispatcher.InvokeAsync(() =>
        {
            // Use InvariantCulture so numeric formatting always uses '.' instead of OS locale separators (e.g. ',' in tr-TR),
            // ensuring consistent telemetry readouts across machines and deterministic unit tests.
            LiveReadout = FormattableString.Invariant(
                $"ALT: {sample.AltitudeMeters:F1} m  |  SPD: {sample.GroundSpeedMs:F1} m/s  |  BAT: {sample.BatteryPercent:F1}%");

            RecentSamples.Insert(0, sample);
            if (RecentSamples.Count > 20)
            {
                RecentSamples.RemoveAt(RecentSamples.Count - 1);
            }
        });
    }

    public void Dispose()
    {
        _telemetryService.TelemetryReceived -= OnTelemetryReceived;
    }
}