using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>One way of writing a HealthReport to a file (text, CSV, ...).</summary>
/// <remarks>A new format can be added by writing a new exporter. Nothing else changes.</remarks>
public interface IReportExporter
{
    string Name { get; }
    string FileExtension { get; }

    /// <summary>Writes the report to the given file path.</summary>
    void Export(HealthReport report, string filePath);
}