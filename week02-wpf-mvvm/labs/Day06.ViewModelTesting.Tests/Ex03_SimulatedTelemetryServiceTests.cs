using Day05.DiAndServices.Models;
using Day05.DiAndServices.Services;

namespace Day06.ViewModelTesting.Tests;

public sealed class Ex03_SimulatedTelemetryServiceTests
{
    [Fact]
    public async Task Start_ShouldSetIsStreamingAndEmitSamples()
    {
        // TODO 13:
        // Arrange: using var service = new SimulatedTelemetryService();
        //          Create a TaskCompletionSource<TelemetrySample> to await the first emitted sample (avoid flaky Thread.Sleep!)
        // Act: service.Start() and await tcs.Task.WaitAsync(TimeSpan.FromSeconds(2))
        // Assert:
        // - service.IsStreaming is true
        // - receivedSample.Sequence == 1
        // - receivedSample.BatteryPercent is between 0 and 100

        using var service = new SimulatedTelemetryService();
        var tcs = new TaskCompletionSource<TelemetrySample>(TaskCreationOptions.RunContinuationsAsynchronously);

        service.TelemetryReceived += OnTelemetryReceived;

        void OnTelemetryReceived(TelemetrySample sample)
        {
            tcs.TrySetResult(sample);
        }

        service.Start();
        var receivedSample = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.True(service.IsStreaming);
        Assert.Equal(1, receivedSample.Sequence);
        Assert.InRange(receivedSample.BatteryPercent, 0, 100);
    }

    [Fact]
    public void Start_WhenAlreadyStreaming_ShouldBeIdempotent()
    {
        // TODO 14:
        // Arrange: using var service = new SimulatedTelemetryService();
        // Act: call service.Start() twice in a row
        // Assert: service.IsStreaming is true and no exception is thrown

        using var service = new SimulatedTelemetryService();

        service.Start();
        service.Start();

        Assert.True(service.IsStreaming);
    }

    [Fact]
    public void StopAndDispose_ShouldSetIsStreamingFalseCleanly()
    {
        // TODO 15:
        // Arrange: var service = new SimulatedTelemetryService();
        // Act: service.Start(), service.Stop(), service.Dispose()
        // Assert: service.IsStreaming is false (calling Stop/Dispose again should also not throw)

        using var service = new SimulatedTelemetryService();

        service.Start();
        service.Stop();
        service.Dispose();
        service.Stop(); // Calling Stop() again after Dispose() should not throw.

        Assert.False(service.IsStreaming);
        // 'using' automatically calls service.Dispose() once more at the end of the scope.
    }
}