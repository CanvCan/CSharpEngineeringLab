namespace Day02.DataBindingAndMvvm.ViewModels;

public class PlainDroneModel
{
    // TODO 1: Define 3 public auto-properties with default values:
    // - Callsign (string) = "UAV-ALPHA"
    // - Altitude (double) = 120.0
    // - FlightMode (string) = "LOITER"

    public string Callsign { get; set; } = "UAV-ALPHA";
    public double Altitude { get; set; } = 120.0;
    public string FlightMode { get; set; } = "LOITER";
}