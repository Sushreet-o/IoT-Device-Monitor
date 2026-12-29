namespace IoTDeviceMonitor.App.Models;

/// <summary>Overall health rating, based on the percentage of devices that are online.</summary>
public enum HealthLevel
{
    NoDevices,
    Healthy,     // 80% online or more
    Degraded,    // 50% to under 80%
    Critical     // under 50%
}

/// <summary>Device counts for one device type (Router, Sensor or Server).</summary>
public class TypeBreakdown
{
    public string TypeLabel { get; init; } = string.Empty;
    public int Total { get; set; }
    public int Online { get; set; }
    public int Offline { get; set; }
    public int Maintenance { get; set; }
}

/// <summary>A snapshot of system health at one moment. Created by HealthReportBuilder.</summary>
/// <remarks>
/// The properties are init-only, so a report cannot be changed after it is built.
/// The on-screen view and both exporters (text and CSV) read the same report,
/// so their numbers always agree.
/// </remarks>
public class HealthReport
{
    public DateTime GeneratedAt { get; init; }
    public int TotalDevices { get; init; }
    public int OnlineCount { get; init; }
    public int OfflineCount { get; init; }
    public int MaintenanceCount { get; init; }
    public double AvailabilityPercent { get; init; }
    public HealthLevel Level { get; init; }
    public int StatusChangesThisSession { get; init; }
    public IReadOnlyList<TypeBreakdown> ByType { get; init; } = new List<TypeBreakdown>();
    public IReadOnlyList<Device> NeedsAttention { get; init; } = new List<Device>();
    public IReadOnlyList<Device> AllDevices { get; init; } = new List<Device>();
}