using System.Threading.Channels;
using Day07.TelemetryReceiver;

const int UdpPort = 9000;

ConsoleLog.WriteLine("=== Day 07: UAV Telemetry Receiver (v1) ===");
ConsoleLog.WriteLine($"Listening on UDP port {UdpPort}. Press Ctrl+C to stop.\n");

// TODO 1: Create a CancellationTokenSource (cts) and hook Console.CancelKeyPress:
//   - Set e.Cancel = true (prevents immediate hard termination so cleanup can run).
//   - Call cts.Cancel() and log that shutdown was requested.

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    ConsoleLog.WriteLine("\n[System] Shutdown requested (Ctrl+C). Cleaning up...");
};


// TODO 2: Create a Bounded Channel<TelemetryPacket> using Channel.CreateBounded:
//   - Capacity: 256
//   - FullMode: BoundedChannelFullMode.DropOldest (fresh telemetry matters more than stale packets)
//   - SingleWriter = true, SingleReader = true (performance hint for 1 receiver -> 1 processor)

var options = new BoundedChannelOptions(256)
{
    FullMode = BoundedChannelFullMode.DropOldest,
    SingleWriter = true,
    SingleReader = true
};

int dropped = 0;
Channel<TelemetryPacket> channel =
    Channel.CreateBounded<TelemetryPacket>(options, _ => Interlocked.Increment(ref dropped));


// TODO 3: Instantiate UdpReceiver(UdpPort, channel.Writer) and TelemetryProcessor(channel.Reader).

var udpReceiver = new UdpReceiver(UdpPort, channel.Writer);
var telemetryProcessor = new TelemetryProcessor(channel.Reader);

// TODO 4: Start both tasks concurrently:
//   - Task receiverTask  = receiver.RunAsync(cts.Token);
//   - Task processorTask = processor.RunAsync(cts.Token);
//   - Await both with Task.WhenAll(receiverTask, processorTask).

var receiverTask = udpReceiver.RunAsync(cts.Token);
var processorTask = telemetryProcessor.RunAsync(cts.Token);

await Task.WhenAll(receiverTask, processorTask);


// TODO 5: Print a clean final summary (e.g., total received, total lost, shutdown complete).

ConsoleLog.WriteLine("\n=== Telemetry Receiver Summary ===");
ConsoleLog.WriteLine($"Total Received : {udpReceiver.TotalReceived}");
ConsoleLog.WriteLine($"Total Processed: {telemetryProcessor.TotalProcessed}");
ConsoleLog.WriteLine($"Channel Dropped: {Volatile.Read(ref dropped)}");
ConsoleLog.WriteLine($"Total Lost     : {udpReceiver.TotalLost}");
ConsoleLog.WriteLine($"Total Invalid  : {udpReceiver.TotalInvalid}");
ConsoleLog.WriteLine("Shutdown complete.");