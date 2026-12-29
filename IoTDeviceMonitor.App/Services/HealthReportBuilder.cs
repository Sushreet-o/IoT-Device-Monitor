using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Turns the current device list into a HealthReport. Pure calculation:
/// it reads the devices but never changes them, so it is easy to unit test.
/// </summary>
public static class HealthReportBuilder
{
    /// <summary>Counts devices by status and by type and works out the overall health level.</summary>
    /// <param name="devices">The devices to report on.</param>
    /// <param name="statusChangesThisSession">Status changes since startup (from the StatusChangeCounter).</param>
    public static HealthReport Build(IReadOnlyList<Device> devices, int statusChangesThisSession)
    {
        ArgumentNullException.ThrowIfNull(devices);

        int online = 0;
        int offline = 0;
        int maintenance = 0;
        Dictionary<string, TypeBreakdown> byType = new();
        List<Device> needsAttention = new();

        foreach (Device device in devices)
        {
            string label = device.GetTypeLabel();

            if (!byType.TryGetValue(label, out TypeBreakdown? row))
            {
                row = new TypeBreakdown { TypeLabel = label };
                byType[label] = row;
            }

            row.Total++;

            switch (device.Status)
            {
                case DeviceStatus.Online:
                    online++;
                    row.Online++;
                    break;
                case DeviceStatus.Offline:
                    offline++;
                    row.Offline++;
                    needsAttention.Add(device);
                    break;
                case DeviceStatus.Maintenance:
                    maintenance++;
                    row.Maintenance++;
                    needsAttention.Add(device);
                    break;
            }
        }

        double availability = devices.Count == 0
            ? 0
            : Math.Round(online * 100.0 / devices.Count, 1);

        return new HealthReport
        {
            GeneratedAt = DateTime.Now,
            TotalDevices = devices.Count,
            OnlineCount = online,
            OfflineCount = offline,
            MaintenanceCount = maintenance,
            AvailabilityPercent = availability,
            Level = Classify(devices.Count, availability),
            StatusChangesThisSession = statusChangesThisSession,
            ByType = byType.Values.OrderBy(t => t.TypeLabel).ToList(),
            // Sorted by status first: Offline comes before Maintenance because of the enum order.
            NeedsAttention = needsAttention.OrderBy(d => d.Status).ThenBy(d => d.Id).ToList(),
            AllDevices = devices.ToList()
        };
    }

    /// <summary>Applies the health scale: 80%+ healthy, 50-79% degraded, below 50% critical.</summary>
    private static HealthLevel Classify(int total, double availabilityPercent)
    {
        if (total == 0) return HealthLevel.NoDevices;
        if (availabilityPercent >= 80) return HealthLevel.Healthy;
        if (availabilityPercent >= 50) return HealthLevel.Degraded;
        return HealthLevel.Critical;
    }
}