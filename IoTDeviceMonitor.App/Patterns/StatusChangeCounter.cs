using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Patterns;

/// <summary>
/// OBSERVER: silently counts status changes, e.g. for use in a report.
/// Shows that several different observers can watch the same subject.
/// </summary>
public class StatusChangeCounter : IDeviceObserver
{
    private readonly Dictionary<DeviceStatus, int> _changesTo = new();

    public int TotalChanges { get; private set; }

    /// <summary>How many times devices have changed TO the given status.</summary>
    public int CountFor(DeviceStatus status)
    {
        return _changesTo.TryGetValue(status, out int count) ? count : 0;
    }

    public void OnDeviceStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        TotalChanges++;
        _changesTo[newStatus] = CountFor(newStatus) + 1;
    }
}