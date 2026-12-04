using System.Threading.Channels;

namespace Day07.TelemetryReceiver;

public sealed class TelemetryProcessor
{
    private const float LowBatteryThreshold = 20.0f;

    private readonly ChannelReader<TelemetryPacket> _reader;
    private long _totalProcessed;

    public long TotalProcessed => Interlocked.Read(ref _totalProcessed);

    public TelemetryProcessor(ChannelReader<TelemetryPacket> reader)
    {
        _reader = reader;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        // TODO 1: Wrap the consumption loop in try / catch (OperationCanceledException):
        //   - Inside try:
        //       * Consume packets using: await foreach (TelemetryPacket packet in _reader.ReadAllAsync(ct))
        //       * Increment _totalProcessed via Interlocked.Increment.
        //       * Print a clean formatted telemetry line (e.g., Seq, Altitude, Speed, Battery, Lat/Lon).
        //         Tip: Format floats nicely with :F1 or :F4 (e.g., $"{packet.Altitude:F1}m").
        //       * If packet.Battery < LowBatteryThreshold, print a Yellow/Red low-battery alert.
        //   - Inside catch (OperationCanceledException):
        //       * Normal shutdown requested via Ctrl+C; exit cleanly.

        try
        {
            await foreach (var packet in _reader.ReadAllAsync(ct))
            {
                Interlocked.Increment(ref _totalProcessed);

                ConsoleLog.WriteLine(
                    $"[Telemetry] #{packet.Seq,-4} | Alt: {packet.Altitude,6:F1}m | Spd: {packet.Speed,5:F1}m/s | Bat: {packet.Battery,5:F1}% | Pos: ({packet.Lat:F4}, {packet.Lon:F4})");

                if (packet.Battery < LowBatteryThreshold)
                {
                    ConsoleLog.WriteLine($"[ALERT] Low battery warning on packet #{packet.Seq}: {packet.Battery:F1}%!",
                        ConsoleColor.Yellow);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}