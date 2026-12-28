using System.Globalization;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>Formatting helpers shared by the report exporters (culture-independent).</summary>
public static class ReportFormatting
{
    public static string Stamp(DateTime value)
        => value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    public static string FileStamp(DateTime value)
        => value.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);

    public static string Percent(double value)
        => value.ToString("F1", CultureInfo.InvariantCulture) + "%";

    public static string Describe(HealthLevel level)
    {
        return level switch
        {
            HealthLevel.Healthy => "HEALTHY",
            HealthLevel.Degraded => "DEGRADED",
            HealthLevel.Critical => "CRITICAL",
            _ => "NO DEVICES"
        };
    }
}