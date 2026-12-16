using Day05.DiAndServices.Models;
using System.Globalization;

namespace Day05.DiAndServices.Services;

public interface ITelemetryStreamService : IDisposable
{
    bool IsStreaming { get; }
    event Action<TelemetrySample>? TelemetryReceived;
    void Start();
    void Stop();
}

// TODO 1: Implement SimulatedTelemetryService : ITelemetryStreamService
// - Track _cts (CancellationTokenSource?), _workerTask (Task?), _sequence (int), and IsStreaming (bool).
// - Start(): If already streaming, return. Create CancellationTokenSource, set IsStreaming = true,
//   and launch Task.Run(() => StreamLoopAsync(_cts.Token)).
// - StreamLoopAsync(CancellationToken token):
//   * Loop while !token.IsCancellationRequested:
//     - Increment _sequence
//     - Create a TelemetrySample (Altitude: ~120m + sin wave, Speed: ~18 m/s, Battery: slowly decreasing from 100%, Timestamp: HH:mm:ss.fff)
//     - Invoke TelemetryReceived?.Invoke(sample)
//     - await Task.Delay(100, token) (10 Hz stream; catch OperationCanceledException cleanly)
// - Stop(): Cancel _cts, set IsStreaming = false.
// - Dispose(): Call Stop() and dispose _cts.

public sealed class SimulatedTelemetryService : ITelemetryStreamService
{
    private CancellationTokenSource? _cts;
    private Task? _workerTask;
    private int _sequence;

    public bool IsStreaming { get; private set; }
    public event Action<TelemetrySample>? TelemetryReceived;

    public void Start()
    {
        if (IsStreaming)
            return;

        _cts = new CancellationTokenSource();
        IsStreaming = true;
        _workerTask = Task.Run(() => StreamLoopAsync(_cts.Token));
    }

    private async Task StreamLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                _sequence++;

                var sample = new TelemetrySample
                {
                    Sequence = _sequence,
                    AltitudeMeters = Math.Round(120.0 + Math.Sin(_sequence * 0.2) * 15.0, 2),
                    GroundSpeedMs = Math.Round(18.0 + Math.Cos(_sequence * 0.1) * 2.0, 2),
                    BatteryPercent = Math.Max(0.0, Math.Round(100.0 - (_sequence * 0.05), 1)),
                    Timestamp = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.CurrentCulture)
                };

                TelemetryReceived?.Invoke(sample);

                await Task.Delay(100, token);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when Stop() cancels the token
        }
    }

    public void Stop()
    {
        if (!IsStreaming)
            return;

        _cts?.Cancel();
        IsStreaming = false;
    }

    public void Dispose()
    {
        Stop();
        _cts?.Dispose();
        _cts = null;
    }
}