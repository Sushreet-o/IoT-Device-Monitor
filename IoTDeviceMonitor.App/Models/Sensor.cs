using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>A sensor device. Extra detail: what it measures (e.g. Temperature).</summary>
public class Sensor : Device
{
    public string MeasurementType { get; private set; }

    [JsonConstructor]
    public Sensor(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated, string measurementType)
        : base(id, name, ipAddress, status, lastUpdated)
    {
        if (string.IsNullOrWhiteSpace(measurementType))
            throw new ArgumentException("Measurement type cannot be empty.", nameof(measurementType));

        MeasurementType = measurementType.Trim();
    }

    public Sensor(int id, string name, string ipAddress, DeviceStatus status, string measurementType)
        : this(id, name, ipAddress, status, DateTime.Now, measurementType)
    {
    }

    public override string GetTypeLabel() => "Sensor";

    public override string GetExtraDetails() => $"Measures: {MeasurementType}";
}