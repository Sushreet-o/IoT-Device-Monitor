using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Patterns;

/// <summary>
/// OBSERVER: prints a colored alert on screen whenever a device changes status.
/// </summary>
public class ConsoleAlertObserver : IDeviceObserver
{
    public void OnDeviceStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        (ConsoleColor color, string text) = newStatus switch
        {
            DeviceStatus.Offline => (ConsoleColor.Red, "ALERT: went OFFLINE"),
            DeviceStatus.Maintenance => (ConsoleColor.Yellow, "NOTICE: entered MAINTENANCE"),
            DeviceStatus.Online => (ConsoleColor.Green, "RECOVERED: is back ONLINE"),
            _ => (ConsoleColor.Gray, "Status changed")
        };

        Console.ForegroundColor = color;
        try
        {
            Console.WriteLine($"  [{text}] ID {device.Id} '{device.Name}' ({oldStatus} -> {newStatus})");
        }
        finally
        {
            Console.ResetColor();
        }
    }
}