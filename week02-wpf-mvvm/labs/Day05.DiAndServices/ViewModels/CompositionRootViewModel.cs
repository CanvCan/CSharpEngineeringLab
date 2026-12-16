using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Day05.DiAndServices.Models;
using Day05.DiAndServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Day05.DiAndServices.ViewModels;

public partial class CompositionRootViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISystemClockService _primaryClock;

    public ObservableCollection<ServiceInstanceInfo> ResolvedInstances { get; } = new();

    [ObservableProperty]
    private string _containerStatus = "DI Container Ready — Click 'Resolve Services' to inspect lifetimes";

    // TODO 2:
    // - Inject IServiceProvider and ISystemClockService in constructor
    // - Implement [RelayCommand] void ResolveAgain():
    //   * Resolve another ISystemClockService from _serviceProvider.GetRequiredService<ISystemClockService>()
    //   * Add two rows to ResolvedInstances:
    //     1) Role = "Constructor Injected", Lifetime = "Singleton", InstanceId = _primaryClock.InstanceId, CreatedAt = _primaryClock.CreatedAt
    //     2) Role = "Resolved via Provider", Lifetime = "Singleton", InstanceId = secondClock.InstanceId, CreatedAt = secondClock.CreatedAt
    //   * Update ContainerStatus = $"Same Instance? {_primaryClock.InstanceId == secondClock.InstanceId}"


    // Constructor Injection: The DI container automatically provides these dependencies
    public CompositionRootViewModel(IServiceProvider serviceProvider, ISystemClockService primaryClock)
    {
        _serviceProvider = serviceProvider;
        _primaryClock = primaryClock;
    }

    [RelayCommand]
    private void ResolveAgain()
    {
        // Manually resolve another instance from the container to compare lifetimes
        var secondClock = _serviceProvider.GetRequiredService<ISystemClockService>();

        ResolvedInstances.Add(new ServiceInstanceInfo
        {
            Role = "Constructor Injected",
            Lifetime = "Singleton",
            InstanceId = _primaryClock.InstanceId,
            CreatedAt = _primaryClock.CreatedAt
        });

        ResolvedInstances.Add(new ServiceInstanceInfo
        {
            Role = "Resolved via Provider",
            Lifetime = "Singleton",
            InstanceId = secondClock.InstanceId,
            CreatedAt = secondClock.CreatedAt
        });

        ContainerStatus = $"Same Instance? ---> {_primaryClock.InstanceId == secondClock.InstanceId}";
    }
}