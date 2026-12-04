using System.Buffers.Binary;

namespace Day07.TelemetryReceiver;

public readonly record struct TelemetryPacket(
    uint Seq,
    ulong TimestampMs,
    float Altitude,
    float Speed,
    float Battery,
    float Lat,
    float Lon)
{
    public const int PacketSize = 32; // 4 + 8 + 4 + 4 + 4 + 4 + 4

    // TODO 1: Implement public static bool TryParse(ReadOnlySpan<byte> data, out TelemetryPacket packet)
    //   - Validate data.Length == PacketSize; if not, set packet = default and return false.
    //   - Read all 7 fields in Big-Endian using BinaryPrimitives:
    //       * Seq         (offset 0,  len 4) -> ReadUInt32BigEndian
    //       * TimestampMs (offset 4,  len 8) -> ReadUInt64BigEndian
    //       * Altitude    (offset 12, len 4) -> ReadSingleBigEndian
    //       * Speed       (offset 16, len 4) -> ReadSingleBigEndian
    //       * Battery     (offset 20, len 4) -> ReadSingleBigEndian
    //       * Lat         (offset 24, len 4) -> ReadSingleBigEndian
    //       * Lon         (offset 28, len 4) -> ReadSingleBigEndian
    //   - Assign packet and return true.

    public static bool TryParse(ReadOnlySpan<byte> data, out TelemetryPacket packet)
    {
        if (data.Length != PacketSize)
        {
            packet = default;
            return false;
        }

        uint seq = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(0, 4));
        ulong timestampMs = BinaryPrimitives.ReadUInt64BigEndian(data.Slice(4, 8));
        float altitude = BinaryPrimitives.ReadSingleBigEndian(data.Slice(12, 4));
        float speed = BinaryPrimitives.ReadSingleBigEndian(data.Slice(16, 4));
        float battery = BinaryPrimitives.ReadSingleBigEndian(data.Slice(20, 4));
        float lat = BinaryPrimitives.ReadSingleBigEndian(data.Slice(24, 4));
        float lon = BinaryPrimitives.ReadSingleBigEndian(data.Slice(28, 4));


        packet = new TelemetryPacket(seq, timestampMs, altitude, speed, battery, lat, lon);
        return true;
    }
}