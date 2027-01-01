using System.Text;
using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>Writes the health report as a readable text summary.</summary>
public class TextReportExporter : IReportExporter
{
    public string Name => "Text summary";
    public string FileExtension => ".txt";

    /// <summary>Builds the report text. Also used to show the report on screen.</summary>
    public string Format(HealthReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        StringBuilder sb = new();
        string heavy = new('=', 70);
        string light = new('-', 70);

        sb.AppendLine(heavy);
        sb.AppendLine("  IoT DEVICE MONITOR - SYSTEM HEALTH REPORT");
        sb.AppendLine(heavy);
        sb.AppendLine($"Generated                   : {ReportFormatting.Stamp(report.GeneratedAt)}");
        sb.AppendLine($"Overall health              : {ReportFormatting.Describe(report.Level)} ({ReportFormatting.Percent(report.AvailabilityPercent)} online)");
        sb.AppendLine($"Status changes this session : {report.StatusChangesThisSession}");
        sb.AppendLine("Health scale                : HEALTHY 80%+, DEGRADED 50-79%, CRITICAL below 50%");
        sb.AppendLine();

        sb.AppendLine("SUMMARY");
        sb.AppendLine(light);
        sb.AppendLine($"Total devices : {report.TotalDevices}");
        sb.AppendLine($"Online        : {report.OnlineCount,3}  ({ReportFormatting.Percent(Share(report.OnlineCount, report.TotalDevices))})");
        sb.AppendLine($"Offline       : {report.OfflineCount,3}  ({ReportFormatting.Percent(Share(report.OfflineCount, report.TotalDevices))})");
        sb.AppendLine($"Maintenance   : {report.MaintenanceCount,3}  ({ReportFormatting.Percent(Share(report.MaintenanceCount, report.TotalDevices))})");
        sb.AppendLine();

        sb.AppendLine("BY DEVICE TYPE");
        sb.AppendLine(light);
        sb.AppendLine($"{"Type",-10}{"Total",7}{"Online",8}{"Offline",9}{"Maintenance",13}");
        foreach (TypeBreakdown row in report.ByType)
        {
            sb.AppendLine($"{row.TypeLabel,-10}{row.Total,7}{row.Online,8}{row.Offline,9}{row.Maintenance,13}");
        }
        sb.AppendLine();

        sb.AppendLine("DEVICES NEEDING ATTENTION (Offline or Maintenance)");
        sb.AppendLine(light);
        if (report.NeedsAttention.Count == 0)
        {
            sb.AppendLine("None - every device is online.");
        }
        else
        {
            foreach (Device device in report.NeedsAttention)
            {
                // The ID text is padded to a fixed width so one- and two-digit IDs line up.
                string idText = $"[{device.Id}]";
                sb.AppendLine($"{idText,-5} {device.GetTypeLabel(),-7} {device.Name,-18} {device.IpAddress,-15} {device.Status,-12} since {ReportFormatting.Stamp(device.LastUpdated)}");
            }
        }

        sb.AppendLine();
        sb.AppendLine(heavy);
        sb.AppendLine("  End of report");
        sb.AppendLine(heavy);

        return sb.ToString();
    }

    /// <summary>Saves the formatted report as a UTF-8 text file.</summary>
    /// <exception cref="DataStorageException">Thrown when the file cannot be written.</exception>
    public void Export(HealthReport report, string filePath)
    {
        ArgumentNullException.ThrowIfNull(report);

        try
        {
            string? folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(filePath, Format(report), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStorageException("The text report could not be saved.", ex);
        }
    }

    private static double Share(int count, int total)
    {
        return total == 0 ? 0 : Math.Round(count * 100.0 / total, 1);
    }
}