using Day05.DiAndServices.Services;

namespace Day06.ViewModelTesting.Tests.Fakes;

public sealed class FakeSystemClockService : ISystemClockService
{
    private string _fixedTime;

    public string InstanceId { get; } = "Fake 001";
    public string CreatedAt { get; } = "00:00:00.000";


    public FakeSystemClockService(string fixedTime = "12:00:00.000")
    {
        _fixedTime = fixedTime;
    }

    // TODO 3:
    // - Implement SetTime(string newTime) to update _fixedTime
    // - Implement GetCurrentTime() to return _fixedTime

    public void SetTime(string newTime)
    {
        _fixedTime = newTime;
    }

    public string GetCurrentTime()
    {
        return _fixedTime;
    }
}