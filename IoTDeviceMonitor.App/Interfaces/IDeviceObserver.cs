using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>
/// OBSERVER PATTERN: anything that wants to be told when a device's status changes
/// implements this interface and attaches itself to the DeviceService.
/// </summary>
public interface IDeviceObserver
{
    void OnDeviceStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus);
}