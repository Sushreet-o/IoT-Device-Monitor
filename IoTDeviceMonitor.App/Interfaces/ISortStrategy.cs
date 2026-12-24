using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>
/// STRATEGY PATTERN: one interchangeable rule for ordering devices.
/// </summary>
public interface ISortStrategy
{
    /// <summary>Name shown in the menu, e.g. "Name" or "IP address".</summary>
    string Name { get; }

    /// <summary>Negative if a comes first, zero if equal, positive if b comes first.</summary>
    int Compare(Device a, Device b);
}