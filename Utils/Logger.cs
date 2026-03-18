namespace LabirintTests.Utils;

public static class Logger
{
    private static readonly object LockObj = new();
    
    public static void Info(string message)
    {
        Log("INFO", message);
    }
    
    public static void Error(string message)
    {
        Log("ERROR", message);
    }
    
    public static void Error(string message, Exception ex)
    {
        Log("ERROR", $"{message} - {ex.Message}");
        Console.WriteLine(ex.StackTrace);
    }
    
    public static void Debug(string message)
    {
#if DEBUG
        Log("DEBUG", message);
#endif
    }
    
    private static void Log(string level, string message)
    {
        lock (LockObj)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            Console.WriteLine($"[{level}] {timestamp} {message}");
        }
    }
}