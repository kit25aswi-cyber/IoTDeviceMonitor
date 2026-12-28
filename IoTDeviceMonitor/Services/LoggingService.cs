namespace IoTDeviceMonitor.Services;
public class LoggingService
{
    private readonly string _logPath;
    private const string LogFolder = "logs";
    private const string LogFile = "activity.txt";
    public LoggingService() { Directory.CreateDirectory(LogFolder); _logPath = Path.Combine(LogFolder, LogFile); }
    public LoggingService(string logPath) { _logPath = logPath; }
    public void Log(string action)
    {
        try { File.AppendAllText(_logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action}{Environment.NewLine}"); }
        catch (Exception ex) { Console.WriteLine($"[WARN] Log failed: {ex.Message}"); }
    }
}
