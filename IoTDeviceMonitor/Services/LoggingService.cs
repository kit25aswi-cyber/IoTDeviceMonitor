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
		try
		{
			var directory = Path.GetDirectoryName(
				Path.GetFullPath(_logPath));

			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}

			File.AppendAllText(
				_logPath,
				$"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action}{Environment.NewLine}");
		}
		catch (IOException ex)
		{
			Console.WriteLine($"[WARN] Log failed: {ex.Message}");
		}
		catch (UnauthorizedAccessException ex)
		{
			Console.WriteLine($"[WARN] Log access denied: {ex.Message}");
		}
	}

}
