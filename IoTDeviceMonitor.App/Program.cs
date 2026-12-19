using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;

string logPath = Path.Combine(AppContext.BaseDirectory, "data", "log.txt");
IAppLogger logger = new FileLogger(logPath);

logger.Info("Application started.");

try
{
    Device bad = new Router(1, "Bad Router", "999.1.1.1", DeviceStatus.Online, 8);
}
catch (ArgumentException ex)
{
    logger.Error($"Invalid device rejected: {ex.Message}");
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    throw new DuplicateDeviceException("A device with ID 1 already exists.");
}
catch (DuplicateDeviceException ex)
{
    logger.Warning(ex.Message);
    Console.WriteLine($"Caught: {ex.Message}");
}

Console.WriteLine($"Log file written to: {logPath}");