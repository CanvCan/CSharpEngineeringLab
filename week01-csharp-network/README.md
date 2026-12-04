# Week 01 — C# Systems & Network Programming

A 7-day hands-on engineering sprint covering modern C# / .NET fundamentals for low-latency systems and network programming—culminating in an end-to-end UDP UAV Telemetry Receiver built on top of every concept practiced throughout the week.

---

## Repository Structure

```text
week01-csharp-network/
├── README.md
├── labs/
│   ├── Day01.MemoryManagement/          # Stack vs Heap, structs, Span<T>, GC behavior
│   ├── Day02.CollectionsAndLinq/        # Collections, algorithmic complexity, LINQ deferred execution
│   ├── Day03.ThreadsAndSync/            # Threads, race conditions, lock, Interlocked, SemaphoreSlim, signaling
│   ├── Day04.TasksAndAsync/             # Task, async/await, CancellationToken, Task.WhenAll/WhenAny
│   ├── Day05.ChannelsProducerConsumer/  # System.Threading.Channels, backpressure, DropOldest, pipelines
│   └── Day06.SocketsAndSerialization/   # JSON, BinaryPrimitives/Endianness, TCP framing, UDP datagrams
└── telemetry/
    ├── README.md                        # Detailed architecture & protocol docs for Day 07
    ├── Day07.TelemetryReceiver/         # Capstone: Async UDP UAV Telemetry Receiver (v1)
    └── python-uav-sim/                  # Python 20 Hz UAV binary telemetry simulator
```

---

## Daily Curriculum Summary

| Day | Module | Core Topics Covered |
| :--- | :--- | :--- |
| **Day 01** | `Day01.MemoryManagement` | Value vs. reference types, `struct` / `readonly record struct`, `Span<T>`, `ReadOnlySpan<T>`, allocation awareness |
| **Day 02** | `Day02.CollectionsAndLinq` | `List<T>`, `Dictionary<K,V>`, `HashSet<T>`, lookup complexity, LINQ deferred vs. immediate execution |
| **Day 03** | `Day03.ThreadsAndSync` | OS threads, thread safety, `lock` / `Monitor`, `Interlocked` atomics, deadlocks, `SemaphoreSlim`, `CountdownEvent`, `ThreadPool` |
| **Day 04** | `Day04.TasksAndAsync` | `Task` / `Task<T>`, `async`/`await` state machines, cooperative cancellation (`CancellationTokenSource`), concurrency combinators |
| **Day 05** | `Day05.ChannelsProducerConsumer` | `Channel<T>` (bounded vs. unbounded), backpressure strategies (`Wait`, `DropOldest`, `DropWrite`), multi-stage pipelines, clean completion |
| **Day 06** | `Day06.SocketsAndSerialization` | `System.Text.Json`, `BinaryPrimitives` & Big-Endian byte order, TCP echo & length-prefixed framing, multi-client TCP server, UDP datagrams |
| **Day 07** | `Day07.TelemetryReceiver` | **Capstone Project:** Real-time UDP binary telemetry ingestion from Python into C# with gap detection, bounded channel decoupling, alerts, and graceful shutdown |

---

## Capstone Project: Day 07 UAV Telemetry Receiver (v1)

The final project combines all Week 1 building blocks into a working cross-language telemetry pipeline:
- **Zero-copy binary parsing** (`ReadOnlySpan<byte>` + `BinaryPrimitives` Big-Endian) from Day 01 & Day 06.
- **Lock-free atomic metrics** (`Interlocked`) and **thread-safe console logging** (`System.Threading.Lock`) from Day 03.
- **Async I/O & graceful `Ctrl+C` shutdown** (`CancellationTokenSource`, `Task.WhenAll`) from Day 04.
- **Non-blocking Producer-Consumer decoupling** (`Channel<TelemetryPacket>` with `DropOldest`) from Day 05.
- **UDP datagram streaming & sequence gap detection** against a 20 Hz Python UAV simulator (`uav_sim.py`) from Day 06.

See [`telemetry/README.md`](./telemetry/README.md) for the full architecture diagram, 32-byte binary protocol table, and run instructions.

---

## Quick Start

Run any daily lab directly via the .NET CLI:

```powershell
dotnet run --project week01-csharp-network/labs/Day06.SocketsAndSerialization
```

Run the Day 07 capstone receiver:

```powershell
dotnet run --project week01-csharp-network/telemetry/Day07.TelemetryReceiver
```