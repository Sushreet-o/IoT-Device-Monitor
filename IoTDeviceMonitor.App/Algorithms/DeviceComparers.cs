using System.Net;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Algorithms;

/// <summary>
/// Comparison rules for ordering devices. Each method returns a negative number
/// if a comes first, zero if they are equal, and a positive number if b comes first.
/// </summary>
public static class DeviceComparers
{
    public static int ById(Device a, Device b)
    {
        return a.Id.CompareTo(b.Id);
    }

    public static int ByName(Device a, Device b)
    {
        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Compares IP addresses numerically octet by octet, so 192.168.1.9
    /// comes before 192.168.1.10 (a plain text comparison would get this wrong).
    /// </summary>
    public static int ByIpAddress(Device a, Device b)
    {
        byte[] first = IPAddress.Parse(a.IpAddress).GetAddressBytes();
        byte[] second = IPAddress.Parse(b.IpAddress).GetAddressBytes();

        for (int i = 0; i < first.Length; i++)
        {
            int result = first[i].CompareTo(second[i]);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }

    /// <summary>Groups by status (Online, Offline, Maintenance), then by name.</summary>
    public static int ByStatus(Device a, Device b)
    {
        int result = a.Status.CompareTo(b.Status);
        return result != 0 ? result : ByName(a, b);
    }

    public static int ByLastUpdatedNewestFirst(Device a, Device b)
    {
        return b.LastUpdated.CompareTo(a.LastUpdated);
    }
}