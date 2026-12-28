using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>One way of writing a HealthReport to a file (text, CSV, ...).</summary>
public interface IReportExporter
{
    string Name { get; }
    string FileExtension { get; }
    void Export(HealthReport report, string filePath);
}