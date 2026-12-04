# Day 07 — UAV Telemetry Receiver (v1)

An end-to-end UAV telemetry receiver system that ingests high-frequency binary telemetry packets over UDP from a Python UAV simulator and processes them in C# / .NET using an asynchronous, non-blocking, thread-safe Producer-Consumer pipeline.

---

## Architecture & Data Flow

```text
+-----------------------+       UDP (32-byte Big-Endian, 20 Hz)       +---------------------+
|  Python UAV Simulator | ------------------------------------------> |  C# UdpReceiver     |
|     (uav_sim.py)      |        (5% simulated packet loss)           | (Socket + Gap Det.) |
+-----------------------+                                             +----------+----------+
                                                                                 |
                                                                   Channel<TelemetryPacket>
                                                               (Bounded, Cap: 256, DropOldest)
                                                                                 |
                                                                                 v
                                                                      +---------------------+
                                                                      | TelemetryProcessor  |
                                                                      | (Metrics & Alerts)  |
                                                                      +---------------------+
```

**Core Design Principle:** The network I/O layer (`UdpReceiver`) and the processing/logging layer (`TelemetryProcessor`) are decoupled via a bounded **`Channel<TelemetryPacket>`**. Using `BoundedChannelFullMode.DropOldest` and non-blocking `TryWrite` ensures that even if the consumer slows down, the UDP socket loop is never blocked—prioritizing fresh, real-time telemetry over stale packets.

---

## Folder Structure

```text
telemetry/
├── README.md
├── Day07.TelemetryReceiver/          # C# / .NET Telemetry Receiver
│   ├── Program.cs                    # Entry point, pipeline wiring, and graceful Ctrl+C shutdown
│   ├── TelemetryPacket.cs            # 32-byte Big-Endian binary contract and TryParse
│   ├── UdpReceiver.cs                # Async UDP listener, sequence gap detection, ChannelWriter
│   ├── TelemetryProcessor.cs         # ChannelReader consumer, formatted output, low-battery alerts
│   └── ConsoleLog.cs                 # Shared Lock-based thread-safe colored console logger
│
└── python-uav-sim/                   # Python UAV Telemetry Simulator
    └── uav_sim.py                    # 20 Hz UDP sender with simulated packet loss
```

---

## 32-Byte Binary Protocol Specification

To ensure platform-independent binary communication between Python and C#, all packets use a fixed 32-byte **Big-Endian (Network Byte Order)** layout.

| Byte Offset | Field | C# Type | Python `struct` (`>IQfffff`) | Description |
| :--- | :--- | :--- | :--- | :--- |
| `0 – 3` | `Seq` | `uint` (4B) | `I` | Monotonically increasing sequence number (gap detection) |
| `4 – 11` | `TimestampMs` | `ulong` (8B) | `Q` | Unix epoch timestamp in milliseconds |
| `12 – 15` | `Altitude` | `float` (4B) | `f` | Altitude in meters |
| `16 – 19` | `Speed` | `float` (4B) | `f` | Ground speed in m/s |
| `20 – 23` | `Battery` | `float` (4B) | `f` | Remaining battery percentage (`0.0 – 100.0`) |
| `24 – 27` | `Lat` | `float` (4B) | `f` | Latitude |
| `28 – 31` | `Lon` | `float` (4B) | `f` | Longitude |

---

## Component Breakdown

### 1. `TelemetryPacket.cs`
- Models the telemetry payload as a `readonly record struct` (value type) to avoid unnecessary heap allocations per packet.
- Exposes `TryParse(ReadOnlySpan<byte> data, out TelemetryPacket packet)` which validates the exact 32-byte length before parsing.
- Uses `BinaryPrimitives` (`ReadUInt32BigEndian`, `ReadUInt64BigEndian`, `ReadSingleBigEndian`) with zero-copy `ReadOnlySpan<byte>.Slice` calls. Returns `false` instead of throwing exceptions on malformed/truncated datagrams.

### 2. `UdpReceiver.cs`
- Binds a `UdpClient` to UDP port `9000` and receives datagrams asynchronously via `ReceiveAsync(ct)`.
- Parses incoming buffers with `TelemetryPacket.TryParse`; invalid packets increment `_totalInvalid` and are skipped.
- Tracks sequence gaps using `uint? lastSeq`. Whenever `packet.Seq > lastSeq.Value + 1`, it calculates the exact missing count, increments `_totalLost`, and logs a red warning with the lost sequence range.
- All counters (`TotalReceived`, `TotalLost`, `TotalInvalid`) are updated and read atomically via `Interlocked`.
- Pushes valid packets into the channel with `_writer.TryWrite(packet)` and signals completion in the `finally` block via `_writer.TryComplete()`.

### 3. `TelemetryProcessor.cs`
- Consumes packets asynchronously using `await foreach (var packet in _reader.ReadAllAsync(ct))`.
- Atomically increments `_totalProcessed` via `Interlocked.Increment`.
- Prints fixed-width, column-aligned telemetry lines to the console.
- Triggers a yellow `[ALERT] Low battery warning` whenever `packet.Battery` drops below `20.0%`.

### 4. `ConsoleLog.cs`
- `UdpReceiver` and `TelemetryProcessor` run concurrently on separate tasks, while `Console.ForegroundColor` is global static state.
- Uses a single shared `System.Threading.Lock` so setting the foreground color, writing the line, and resetting the color execute atomically without color bleeding or interleaved output.

### 5. `Program.cs`
- Hooks `Console.CancelKeyPress` (`e.Cancel = true`) with a `CancellationTokenSource` to perform a **graceful shutdown** on `Ctrl+C`.
- Configures `Channel.CreateBounded<TelemetryPacket>` with `Capacity = 256`, `FullMode = DropOldest`, `SingleWriter = true`, `SingleReader = true`, and an `itemDropped` callback to track dropped frames.
- Runs `UdpReceiver.RunAsync` and `TelemetryProcessor.RunAsync` concurrently via `Task.WhenAll` and prints a final telemetry summary upon exit.

### 6. `python-uav-sim/uav_sim.py`
- Streams 32-byte UDP datagrams to `127.0.0.1:9000` at **20 Hz** using `socket.SOCK_DGRAM`.
- Simulates realistic flight dynamics (sinusoidal altitude/speed variations, gradual battery drain, moving GPS coordinates).
- Intentionally drops `5%` of packets (`Simulated drop`) to verify C# sequence gap detection.
- Serializes payloads with `struct.pack(">IQfffff", ...)` to match the C# Big-Endian layout byte-for-byte.

---

## How to Run

Open two separate terminal windows:

**1. Start the C# Telemetry Receiver:**
```powershell
dotnet run --project week01-csharp-network/telemetry/Day07.TelemetryReceiver
```

**2. Start the Python UAV Simulator:**
```powershell
python week01-csharp-network/telemetry/python-uav-sim/uav_sim.py
```
*(If multiple Python versions are installed on Windows, use `py -3.13 week01-csharp-network/telemetry/python-uav-sim/uav_sim.py`.)*

**3. Stop:**
Press `Ctrl+C` in both terminals for a clean shutdown and summary report.

---

## Sample Output (C# Receiver)

```text
[Telemetry] #547 | Alt:  105,6m | Spd:  16,5m/s | Bat:   0,0% | Pos: (38,5169, 27,2712)
[ALERT] Low battery warning on packet #547: 0,0%!
[Telemetry] #548 | Alt:  105,2m | Spd:  16,4m/s | Bat:   0,0% | Pos: (38,5170, 27,2713)
[ALERT] Low battery warning on packet #548: 0,0%!

[System] Shutdown requested (Ctrl+C). Cleaning up...

=== Telemetry Receiver Summary ===
Total Received : 523
Total Processed: 523
Channel Dropped: 0
Total Lost     : 25
Total Invalid  : 0
Shutdown complete.
```