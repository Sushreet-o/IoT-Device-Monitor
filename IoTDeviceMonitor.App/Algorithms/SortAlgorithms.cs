using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Algorithms;

/// <summary>
/// Sorting algorithms. The manual insertion sort is written from scratch;
/// the built-in version is provided so both can be compared on real data.
/// Both return a NEW sorted list and leave the original list unchanged.
/// </summary>
public static class SortAlgorithms
{
    /// <summary>
    /// Manual insertion sort. Takes each device in turn and slides it left
    /// until it sits in the correct position. Stable. O(n^2) worst case.
    /// </summary>
    public static List<Device> InsertionSort(IEnumerable<Device> devices, Comparison<Device> comparison, out int comparisons)
    {
        ArgumentNullException.ThrowIfNull(devices);
        ArgumentNullException.ThrowIfNull(comparison);

        List<Device> list = devices.ToList();   // work on a copy
        comparisons = 0;

        for (int i = 1; i < list.Count; i++)
        {
            Device current = list[i];
            int j = i - 1;

            // Shift larger items one place to the right
            while (j >= 0)
            {
                comparisons++;

                if (comparison(list[j], current) > 0)
                {
                    list[j + 1] = list[j];
                    j--;
                }
                else
                {
                    break;
                }
            }

            list[j + 1] = current;   // drop the item into its correct slot
        }

        return list;
    }

    /// <summary>
    /// Built-in sort (LINQ OrderBy) used for comparison. Also stable, so its
    /// result should be identical to the manual insertion sort.
    /// </summary>
    public static List<Device> BuiltInSort(IEnumerable<Device> devices, Comparison<Device> comparison)
    {
        ArgumentNullException.ThrowIfNull(devices);
        ArgumentNullException.ThrowIfNull(comparison);

        return devices
            .OrderBy(d => d, Comparer<Device>.Create(comparison))
            .ToList();
    }
}