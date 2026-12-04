using System.Net.Sockets;
using System.Threading.Channels;

namespace Day07.TelemetryReceiver;

public sealed class UdpReceiver
{
    private readonly int _port;
    private readonly ChannelWriter<TelemetryPacket> _writer;

    private long _totalReceived;
    private long _totalLost;
    private long _totalInvalid;

    public long TotalReceived => Interlocked.Read(ref _totalReceived);
    public long TotalLost => Interlocked.Read(ref _totalLost);
    public long TotalInvalid => Interlocked.Read(ref _totalInvalid);

    public UdpReceiver(int port, ChannelWriter<TelemetryPacket> writer)
    {
        _port = port;
        _writer = writer;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        // TODO 1: Create a UdpClient bound to _port inside a using declaration.
        //   - Declare uint? lastSeq = null; for sequence gap detection.


        // TODO 2: Wrap the receive loop in try / catch (OperationCanceledException) / finally:
        //   - Inside try:
        //       * Loop while (!ct.IsCancellationRequested):
        //           1. Await udpClient.ReceiveAsync(ct) to get UdpReceiveResult.
        //           2. Call TelemetryPacket.TryParse(result.Buffer, out var packet).
        //              - If false: increment _totalInvalid via Interlocked.Increment and continue.
        //           3. Increment _totalReceived via Interlocked.Increment.
        //           4. Gap detection:
        //              - If lastSeq.HasValue && packet.Seq > lastSeq.Value + 1:
        //                  calculate missing = packet.Seq - lastSeq.Value - 1,
        //                  add to _totalLost via Interlocked.Add,
        //                  and log a Red warning with the missing range.
        //              - Update lastSeq only if !lastSeq.HasValue || packet.Seq > lastSeq.Value.
        //           5. Push the packet into the channel using _writer.TryWrite(packet).
        //              (Because the channel uses DropOldest, TryWrite never blocks the UDP socket!)
        //   - Inside catch (OperationCanceledException):
        //       * Normal shutdown requested via Ctrl+C; exit cleanly.
        //   - Inside finally:
        //       * Call _writer.TryComplete() so the TelemetryProcessor knows no more packets will arrive.

        uint? lastSeq = null;
        using UdpClient udpClient = new UdpClient(_port);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                UdpReceiveResult result = await udpClient.ReceiveAsync(ct);

                if (!TelemetryPacket.TryParse(result.Buffer, out var packet))
                {
                    ConsoleLog.WriteLine("[Receiver] Invalid packet received, skipping.");

                    Interlocked.Increment(ref _totalInvalid);
                    continue;
                }

                Interlocked.Increment(ref _totalReceived);


                if (lastSeq.HasValue && packet.Seq > lastSeq.Value + 1)
                {
                    long missing = packet.Seq - lastSeq.Value - 1;
                    Interlocked.Add(ref _totalLost, missing);

                    ConsoleLog.WriteLine(
                        $"[Receiver] WARNING: Lost {missing} packet(s) (Seq {lastSeq.Value + 1}..{packet.Seq - 1})",
                        ConsoleColor.Red);
                }

                if (!lastSeq.HasValue || packet.Seq > lastSeq.Value)
                {
                    lastSeq = packet.Seq;
                }

                _writer.TryWrite(packet);
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            _writer.TryComplete();
        }
    }
}