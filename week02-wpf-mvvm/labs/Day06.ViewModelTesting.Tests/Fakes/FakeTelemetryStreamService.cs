using Day05.DiAndServices.Models;
using Day05.DiAndServices.Services;

namespace Day06.ViewModelTesting.Tests.Fakes;

public sealed class FakeTelemetryStreamService : ITelemetryStreamService
{
    public bool IsStreaming { get; private set; }
    public int StartCallCount { get; private set; }
    public int StopCallCount { get; private set; }
    public bool IsDisposed { get; private set; }

    public event Action<TelemetrySample>? TelemetryReceived;

    // TODO 2:
    // - Start(): set IsStreaming = true, increment StartCallCount
    // - Stop(): set IsStreaming = false, increment StopCallCount
    // - Emit(TelemetrySample sample): invoke TelemetryReceived?.Invoke(sample)
    // - Dispose(): set IsDisposed = true and IsStreaming = false

    public void Start()
    {
        IsStreaming = true;
        StartCallCount++;
    }

    public void Stop()
    {
        IsStreaming = false;
        StopCallCount++;
    }

    public void Emit(TelemetrySample sample)
    {
        TelemetryReceived?.Invoke(sample);
    }

    public void Dispose()
    {
        IsDisposed = true;
        IsStreaming = false;
    }
}