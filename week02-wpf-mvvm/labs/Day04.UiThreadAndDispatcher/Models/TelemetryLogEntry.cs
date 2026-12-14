using System;

namespace Day04.UiThreadAndDispatcher.Models;

public class TelemetryLogEntry
{
    // Uses 'init' instead of 'set' to make the log entry immutable after creation.
    // Ensures thread-safety and data integrity when passing logs from background threads to the UI thread.

    public DateTime Timestamp { get; init; } = DateTime.Now;
    public int ThreadId { get; init; }
    public string Source { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;

    public string FormattedLine => $"[{Timestamp:HH:mm:ss.fff}] [TID:{ThreadId:D2}] [{Source}] {Message}";
}