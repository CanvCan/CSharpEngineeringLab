using CommunityToolkit.Mvvm.Messaging;
using Day05.DiAndServices.ViewModels;
using Day06.ViewModelTesting.Tests.Fakes;

namespace Day06.ViewModelTesting.Tests;

// Note: WeakReferenceMessenger.Default is static/shared.
// Resetting it in constructor & Dispose keeps tests isolated from each other.
public sealed class Ex02_DecoupledMessagingTests : IDisposable
{
    public Ex02_DecoupledMessagingTests()
    {
        WeakReferenceMessenger.Default.Reset();
    }

    public void Dispose()
    {
        WeakReferenceMessenger.Default.Reset();
    }

    [Fact]
    public void ArmMotorsCommand_ShouldUpdateFlightModeAndBroadcastWarningAlert()
    {
        // TODO 9:
        // Arrange: FakeSystemClockService("14:30:00.000"), FlightCommandViewModel, AlertLogViewModel
        // Act: commandVm.ArmMotorsCommand.Execute(null)
        // Assert:
        // - commandVm.ActiveFlightMode == "ARMED — READY FOR TAKEOFF"
        // - alertVm.UnreadCount == 1
        // - alertVm.AlertHistory[0] has Severity == "WARNING" and Timestamp == "14:30:00.000"

        var clock = new FakeSystemClockService("14:30:00.000");
        var commandVm = new FlightCommandViewModel(clock);
        var alertVm = new AlertLogViewModel();

        commandVm.ArmMotorsCommand.Execute(null);

        Assert.Equal("ARMED — READY FOR TAKEOFF", commandVm.ActiveFlightMode);
        Assert.Equal(1, alertVm.UnreadCount);
        Assert.Equal("WARNING", alertVm.AlertHistory[0].Severity);
        Assert.Equal("14:30:00.000", alertVm.AlertHistory[0].Timestamp);
    }

    [Fact]
    public void TriggerRtlCommand_ShouldBroadcastCriticalAlert_NewestFirst()
    {
        // TODO 10:
        // Arrange: clock, commandVm, alertVm
        // Act: execute ArmMotorsCommand, then clock.SetTime("14:35:00.000"), then execute TriggerRtlCommand
        // Assert:
        // - alertVm.UnreadCount == 2
        // - alertVm.AlertHistory[0].Severity == "CRITICAL" and Timestamp == "14:35:00.000"
        // - alertVm.AlertHistory[1].Severity == "WARNING"

        var clock = new FakeSystemClockService("14:30:00.000");
        var commandVm = new FlightCommandViewModel(clock);
        var alertVm = new AlertLogViewModel();

        commandVm.ArmMotorsCommand.Execute(null);
        clock.SetTime("14:35:00.000");
        commandVm.TriggerRtlCommand.Execute(null);

        Assert.Equal(2, alertVm.UnreadCount);
        Assert.Equal("CRITICAL", alertVm.AlertHistory[0].Severity);
        Assert.Equal("14:35:00.000", alertVm.AlertHistory[0].Timestamp);
        Assert.Equal("WARNING", alertVm.AlertHistory[1].Severity);
    }

    [Fact]
    public void ClearAlertsCommand_ShouldEmptyHistoryAndResetUnreadCount()
    {
        // TODO 11:
        // Arrange: trigger 2 alerts
        // Act: alertVm.ClearAlertsCommand.Execute(null)
        // Assert: alertVm.AlertHistory is empty and alertVm.UnreadCount == 0

        var clock = new FakeSystemClockService("14:30:00.000");
        var commandVm = new FlightCommandViewModel(clock);
        var alertVm = new AlertLogViewModel();

        commandVm.ArmMotorsCommand.Execute(null);
        clock.SetTime("14:35:00.000");
        commandVm.TriggerRtlCommand.Execute(null);

        alertVm.ClearAlertsCommand.Execute(null);

        Assert.Empty(alertVm.AlertHistory);
        Assert.Equal(0, alertVm.UnreadCount);
    }

    [Fact]
    public void AlertLogDispose_ShouldUnregisterFromMessenger()
    {
        // TODO 12:
        // Arrange: clock, commandVm, alertVm
        // Act: alertVm.Dispose(), then commandVm.TriggerRtlCommand.Execute(null)
        // Assert: alertVm.AlertHistory is empty and alertVm.UnreadCount == 0

        var clock = new FakeSystemClockService("14:30:00.000");
        var commandVm = new FlightCommandViewModel(clock);
        var alertVm = new AlertLogViewModel();

        alertVm.Dispose();
        commandVm.TriggerRtlCommand.Execute(null);

        Assert.Empty(alertVm.AlertHistory);
        Assert.Equal(0, alertVm.UnreadCount);
    }
}