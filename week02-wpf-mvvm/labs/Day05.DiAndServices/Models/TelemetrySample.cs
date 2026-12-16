namespace Day05.DiAndServices.Models;

public sealed class TelemetrySample
{
    public int Sequence { get; init; }
    public double AltitudeMeters { get; init; }
    public double GroundSpeedMs { get; init; }
    public double BatteryPercent { get; init; }
    public string Timestamp { get; init; } = string.Empty;
}
