using Day05.DiAndServices.Models;
using Day05.DiAndServices.ViewModels;
using Day06.ViewModelTesting.Tests.Fakes;
using System.ComponentModel;

namespace Day06.ViewModelTesting.Tests;

public sealed class Ex01_TelemetryMonitorViewModelTests
{
    private static TelemetrySample CreateSample(int seq, double alt = 120.5, double spd = 18.2, double bat = 95.0) =>
        new()
        {
            Sequence = seq,
            AltitudeMeters = alt,
            GroundSpeedMs = spd,
            BatteryPercent = bat,
            Timestamp = "12:00:00.000"
        };

    [Fact]
    public void StartAndStopCommands_ShouldUpdateStreamStateAndCallService()
    {
        // TODO 4:
        // Arrange: FakeTelemetryStreamService, ImmediateUiDispatcher, TelemetryMonitorViewModel
        // Act & Assert:
        // - Execute StartStreamCommand -> assert service.IsStreaming is true, StartCallCount == 1, vm.StreamState == "STREAMING (10 Hz)"
        // - Execute StopStreamCommand  -> assert service.IsStreaming is false, StopCallCount == 1, vm.StreamState == "STOPPED"

        var service = new FakeTelemetryStreamService();
        var dispatcher = new ImmediateUiDispatcher();
        var vm = new TelemetryMonitorViewModel(service, dispatcher);

        vm.StartStreamCommand.Execute(null);
        Assert.True(service.IsStreaming);
        Assert.Equal(1, service.StartCallCount);
        Assert.Equal("STREAMING (10 Hz)", vm.StreamState);

        vm.StopStreamCommand.Execute(null);
        Assert.False(service.IsStreaming);
        Assert.Equal(1, service.StopCallCount);
        Assert.Equal("STOPPED", vm.StreamState);
    }

    [Fact]
    public void TelemetryReceived_ShouldMarshalThroughDispatcherAndUpdateLiveReadout()
    {
        // TODO 5:
        // Arrange: create fakes and ViewModel
        // Act: service.Emit(CreateSample(1, alt: 135.4, spd: 21.0, bat: 88.5))
        // Assert:
        // - dispatcher.InvokeCount == 1
        // - vm.RecentSamples.Count == 1 and vm.RecentSamples[0].Sequence == 1
        // - vm.LiveReadout contains "135.4" (or matches exact formatted string)

        var service = new FakeTelemetryStreamService();
        var dispatcher = new ImmediateUiDispatcher();
        var vm = new TelemetryMonitorViewModel(service, dispatcher);

        service.Emit(CreateSample(1, alt: 135.4, spd: 21.0, bat: 88.5));

        Assert.Equal(1, dispatcher.InvokeCount);
        Assert.Equal(1, vm.RecentSamples.Count);
        Assert.Equal(1, vm.RecentSamples[0].Sequence);

        // Expect '.' regardless of host OS locale because LiveReadout formats with InvariantCulture.
        Assert.Contains("135.4", vm.LiveReadout);
    }

    [Fact]
    public void TelemetryReceived_ShouldCapRecentSamplesAt20_WithNewestAtIndex0()
    {
        // TODO 6:
        // Arrange: create fakes and ViewModel
        // Act: emit 25 samples (Sequence 1..25) in a loop
        // Assert:
        // - vm.RecentSamples.Count == 20
        // - vm.RecentSamples[0].Sequence == 25 (newest)
        // - vm.RecentSamples[^1].Sequence == 6 (oldest kept)

        var service = new FakeTelemetryStreamService();
        var dispatcher = new ImmediateUiDispatcher();
        var vm = new TelemetryMonitorViewModel(service, dispatcher);

        for (int i = 1; i < 26; i++)
        {
            service.Emit(CreateSample(i, alt: 135.4, spd: 21.0, bat: 88.5));
        }

        Assert.Equal(20, vm.RecentSamples.Count);
        Assert.Equal(25, vm.RecentSamples[0].Sequence);
        Assert.Equal(6, vm.RecentSamples[^1].Sequence);

        Assert.Equal(25, dispatcher.InvokeCount);
    }

    [Fact]
    public void TelemetryReceived_ShouldRaisePropertyChangedForLiveReadout()
    {
        // TODO 7:
        // Arrange: subscribe to vm.PropertyChanged and record changed property names in a List<string>
        // Act: emit 1 sample
        // Assert: recorded list contains nameof(TelemetryMonitorViewModel.LiveReadout)

        var service = new FakeTelemetryStreamService();
        var dispatcher = new ImmediateUiDispatcher();
        var vm = new TelemetryMonitorViewModel(service, dispatcher);

        var changedProperties = new List<string>();

        // Subscribe to PropertyChanged so we can assert which properties were notified.
        vm.PropertyChanged += OnPropertyChanged;

        // Local handler: ignore sender, record non-null changed property names.
        void OnPropertyChanged(object? sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName is not null)
                changedProperties.Add(args.PropertyName);
        }

        service.Emit(CreateSample(1, alt: 135.4, spd: 21.0, bat: 88.5));

        Assert.Contains(nameof(TelemetryMonitorViewModel.LiveReadout), changedProperties);
    }

    [Fact]
    public void Dispose_ShouldUnsubscribeFromTelemetry_WithoutDisposingSingletonService()
    {
        // TODO 8:
        // Arrange: create fakes and ViewModel
        // Act:
        // - vm.Dispose()
        // - service.Emit(CreateSample(99))
        // Assert:
        // - vm.RecentSamples is empty (unsubscribed!)
        // - service.IsDisposed is false (ViewModel does NOT own the Singleton service!)

        var service = new FakeTelemetryStreamService();
        var dispatcher = new ImmediateUiDispatcher();
        var vm = new TelemetryMonitorViewModel(service, dispatcher);

        vm.Dispose();
        service.Emit(CreateSample(99));

        Assert.Empty(vm.RecentSamples);
        Assert.False(service.IsDisposed);
    }
}