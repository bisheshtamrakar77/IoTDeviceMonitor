namespace IoTDeviceMonitor;

// Singleton: the whole app shares one logger
public sealed class Logger
{
    public static Logger Instance { get; } = new();
    private Logger() { }

    public void Log(string level, string message)
    {
        try
        {
            File.AppendAllText("log.txt",
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem shouldn't stop the app
            Console.WriteLine("Could not write to the log file.");
        }
    }
}