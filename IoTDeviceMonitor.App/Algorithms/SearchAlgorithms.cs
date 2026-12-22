using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Algorithms;

/// <summary>
/// Manually implemented search algorithms (no built-in Find/Where used for the
/// core logic). Each ID search reports how many comparisons it made so the
/// efficiency difference can be demonstrated.
/// </summary>
public static class SearchAlgorithms
{
    /// <summary>
    /// Linear search: checks every device in order. Works on any list. O(n).
    /// </summary>
    public static Device? LinearSearchById(IReadOnlyList<Device> devices, int id, out int comparisons)
    {
        ArgumentNullException.ThrowIfNull(devices);
        comparisons = 0;

        for (int i = 0; i < devices.Count; i++)
        {
            comparisons++;
            if (devices[i].Id == id)
            {
                return devices[i];
            }
        }

        return null;
    }

    /// <summary>
    /// Binary search: repeatedly halves the search range. O(log n).
    /// PRECONDITION: the list must be sorted by ID in ascending order.
    /// </summary>
    public static Device? BinarySearchById(IReadOnlyList<Device> sortedDevices, int id, out int comparisons)
    {
        ArgumentNullException.ThrowIfNull(sortedDevices);
        comparisons = 0;

        int low = 0;
        int high = sortedDevices.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            comparisons++;

            int midId = sortedDevices[mid].Id;

            if (midId == id)
            {
                return sortedDevices[mid];
            }

            if (id < midId)
            {
                high = mid - 1;   // look in the lower half
            }
            else
            {
                low = mid + 1;    // look in the upper half
            }
        }

        return null;
    }

    /// <summary>
    /// Linear search on a text field (name or IP). Partial, case-insensitive match.
    /// The field is chosen by the caller, e.g. d => d.Name.
    /// </summary>
    public static List<Device> LinearSearchByText(IReadOnlyList<Device> devices, string term, Func<Device, string> field)
    {
        ArgumentNullException.ThrowIfNull(devices);
        ArgumentNullException.ThrowIfNull(field);

        List<Device> results = new();

        if (string.IsNullOrWhiteSpace(term))
        {
            return results;
        }

        string cleanTerm = term.Trim();

        foreach (Device device in devices)
        {
            if (field(device).Contains(cleanTerm, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(device);
            }
        }

        return results;
    }

    /// <summary>Returns every device with the given status.</summary>
    public static List<Device> LinearFilterByStatus(IReadOnlyList<Device> devices, DeviceStatus status)
    {
        ArgumentNullException.ThrowIfNull(devices);

        List<Device> results = new();

        foreach (Device device in devices)
        {
            if (device.Status == status)
            {
                results.Add(device);
            }
        }

        return results;
    }
}