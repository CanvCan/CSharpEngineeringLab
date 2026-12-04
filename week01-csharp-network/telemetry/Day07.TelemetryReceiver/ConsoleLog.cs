namespace Day07.TelemetryReceiver;

// Shared thread-safe console logger.
// WHY: UdpReceiver and TelemetryProcessor run concurrently on separate tasks/threads.
// Console.ForegroundColor is global static state—if each class used its own private Lock,
// they would not synchronize with each other, causing color bleeding and interleaved output.
// A single shared Lock guarantees that setting the color, writing the line, and resetting
// the color execute atomically across the entire application.
internal static class ConsoleLog
{
    private static readonly Lock SyncLock = new();

    public static void WriteLine(string message, ConsoleColor color = ConsoleColor.White)
    {
        lock (SyncLock)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}