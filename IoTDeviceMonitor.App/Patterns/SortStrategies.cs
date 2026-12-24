using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Patterns;

// Each class below is one concrete strategy. They reuse the comparison
// rules from DeviceComparers, so the logic is written only once.

public class SortByIdStrategy : ISortStrategy
{
    public string Name => "ID";
    public int Compare(Device a, Device b) => DeviceComparers.ById(a, b);
}

public class SortByNameStrategy : ISortStrategy
{
    public string Name => "Name";
    public int Compare(Device a, Device b) => DeviceComparers.ByName(a, b);
}

public class SortByIpAddressStrategy : ISortStrategy
{
    public string Name => "IP address";
    public int Compare(Device a, Device b) => DeviceComparers.ByIpAddress(a, b);
}

public class SortByStatusStrategy : ISortStrategy
{
    public string Name => "Status";
    public int Compare(Device a, Device b) => DeviceComparers.ByStatus(a, b);
}

public class SortByLastUpdatedStrategy : ISortStrategy
{
    public string Name => "Last updated (newest first)";
    public int Compare(Device a, Device b) => DeviceComparers.ByLastUpdatedNewestFirst(a, b);
}

/// <summary>
/// The list of strategies the menu offers. Adding a new sorting rule means adding
/// one class above and one line here, with no change to DeviceService.
/// </summary>
public static class SortStrategyCatalog
{
    public static IReadOnlyList<ISortStrategy> All { get; } = new List<ISortStrategy>
    {
        new SortByIdStrategy(),
        new SortByNameStrategy(),
        new SortByIpAddressStrategy(),
        new SortByStatusStrategy(),
        new SortByLastUpdatedStrategy()
    };
}