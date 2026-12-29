using System.Text;
using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>Writes one row per device as CSV, ready to open in Excel.</summary>
public class CsvReportExporter : IReportExporter
{
    public string Name => "CSV data";
    public string FileExtension => ".csv";

    /// <summary>Builds the CSV text: one header row, then one row per device.</summary>
    public string Format(HealthReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        StringBuilder sb = new();
        sb.AppendLine("Id,Type,Name,IpAddress,Status,Details,LastUpdated,NeedsAttention");

        foreach (Device device in report.AllDevices)
        {
            bool needsAttention = device.Status != DeviceStatus.Online;

            sb.AppendLine(string.Join(",",
                device.Id,
                Escape(device.GetTypeLabel()),
                Escape(device.Name),
                Escape(device.IpAddress),
                device.Status,
                Escape(device.GetExtraDetails()),
                ReportFormatting.Stamp(device.LastUpdated),
                needsAttention ? "Yes" : "No"));
        }

        return sb.ToString();
    }

    /// <summary>Saves the CSV file.</summary>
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

            // UTF-8 with a byte-order mark so Excel reads the file correctly
            File.WriteAllText(filePath, Format(report), new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStorageException("The CSV report could not be saved.", ex);
        }
    }

    /// <summary>Wraps a value in quotes if it contains a comma, quote or line break.</summary>
    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}