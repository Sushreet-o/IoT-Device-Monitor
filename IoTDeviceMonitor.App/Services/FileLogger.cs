using IoTDeviceMonitor.App.Interfaces;

namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Appends timestamped messages to a TXT log file.
/// Logging must never crash the application, so file errors are caught here.
/// </summary>
public class FileLogger : IAppLogger
{
    private readonly string _logFilePath;
    private readonly object _lock = new();

    public FileLogger(string logFilePath)
    {
        if (string.IsNullOrWhiteSpace(logFilePath))
            throw new ArgumentException("Log file path cannot be empty.", nameof(logFilePath));

        _logFilePath = logFilePath;

        string? folder = Path.GetDirectoryName(_logFilePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }
    }

    public void Info(string message) => Write("INFO", message);

    public void Warning(string message) => Write("WARN", message);

    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level,-5}] {message}";

        try
        {
            lock (_lock)
            {
                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Never let a logging failure break the app; show it on screen instead.
            Console.WriteLine($"[Logger problem] Could not write to log file: {ex.Message}");
        }
    }
}