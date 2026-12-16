using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Day05.DiAndServices.Messages;
using Day05.DiAndServices.Services;
using System.Collections.ObjectModel;

namespace Day05.DiAndServices.ViewModels;

public partial class AlertLogViewModel : ObservableObject, IDisposable
{
    public ObservableCollection<MissionAlertMessage> AlertHistory { get; } = new();

    [ObservableProperty] private int _unreadCount;

    // TODO 2:
    // - In constructor:
    //   * Subscribe to MissionAlertMessage using WeakReferenceMessenger.Default.Register<MissionAlertMessage>(this, (recipient, message) => { ... });
    //   * Inside callback: insert message at index 0 of AlertHistory and increment UnreadCount
    // - Implement [RelayCommand] void ClearAlerts():
    //   * Clear AlertHistory and reset UnreadCount = 0
    // - Implement Dispose():
    //   * Call WeakReferenceMessenger.Default.UnregisterAll(this);

    public AlertLogViewModel()
    {
        WeakReferenceMessenger.Default.Register<MissionAlertMessage>(this, (recipient, message) =>
        {
            AlertHistory.Insert(0, message);
            UnreadCount++;
        });
    }

    [RelayCommand]
    public void ClearAlerts()
    {
        AlertHistory.Clear();
        UnreadCount = 0;
    }

    public void Dispose()
    {
        WeakReferenceMessenger.Default.UnregisterAll(this);
    }
}