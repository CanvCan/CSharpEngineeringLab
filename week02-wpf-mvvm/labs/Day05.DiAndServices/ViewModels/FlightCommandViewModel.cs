using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Day05.DiAndServices.Messages;
using Day05.DiAndServices.Services;
using System.Windows.Threading;

namespace Day05.DiAndServices.ViewModels;

public partial class FlightCommandViewModel : ObservableObject
{
    private readonly ISystemClockService _clock;

    [ObservableProperty] private string _activeFlightMode = "STABILIZE";

    // TODO 1:
    // - Inject ISystemClockService in constructor (Notice: NO reference to AlertLogViewModel!)
    // - Implement [RelayCommand] void ArmMotors():
    //   * Set ActiveFlightMode = "ARMED — READY FOR TAKEOFF"
    //   * Broadcast via WeakReferenceMessenger.Default.Send(
    //       new MissionAlertMessage("WARNING", "FlightCommandPanel", "Motors ARMED by operator.", _clock.GetCurrentTime()));
    // - Implement [RelayCommand] void TriggerRtl():
    //   * Set ActiveFlightMode = "RTL (RETURN TO LAUNCH)"
    //   * Broadcast via WeakReferenceMessenger.Default.Send(
    //       new MissionAlertMessage("CRITICAL", "FlightCommandPanel", "Emergency RTL triggered!", _clock.GetCurrentTime()));

    public FlightCommandViewModel(ISystemClockService clockService)
    {
        _clock = clockService;
    }

    [RelayCommand]
    public void ArmMotors()
    {
        ActiveFlightMode = "ARMED — READY FOR TAKEOFF";
        WeakReferenceMessenger.Default.Send(new MissionAlertMessage("WARNING", "FlightCommandPanel",
            "Motors ARMED by operator.", _clock.GetCurrentTime()));
    }

    [RelayCommand]
    public void TriggerRtl()
    {
        ActiveFlightMode = "RTL (RETURN TO LAUNCH)";
        WeakReferenceMessenger.Default.Send(
            new MissionAlertMessage("CRITICAL", "FlightCommandPanel", "Emergency RTL triggered!",
                _clock.GetCurrentTime()));
    }
}