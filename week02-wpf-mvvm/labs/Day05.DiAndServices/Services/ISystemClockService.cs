using System.Globalization;

namespace Day05.DiAndServices.Services;

public interface ISystemClockService
{
    string InstanceId { get; }
    string CreatedAt { get; }
    string GetCurrentTime();
}

// TODO 1: Implement SystemClockService : ISystemClockService
// - In the constructor:
//   * Set InstanceId = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()
//   * Set CreatedAt = DateTime.Now.ToString("HH:mm:ss.fff")
// - GetCurrentTime() -> return DateTime.Now.ToString("HH:mm:ss.fff")

public sealed class SystemClockService : ISystemClockService
{
    public string InstanceId { get; }
    public string CreatedAt { get; }

    public SystemClockService()
    {
        InstanceId = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        CreatedAt = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.CurrentCulture);
    }

    public string GetCurrentTime() => DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.CurrentCulture);
}