using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>A sensor device. Extra detail: what it measures (e.g. Temperature).</summary>
/// <remarks>Inherits the shared behaviour from <see cref="Device"/> and adds the measurement type.</remarks>
public class Sensor : Device
{
    /// <summary>What the sensor measures, e.g. Temperature, Humidity or Motion. Never empty.</summary>
    public string MeasurementType { get; private set; }

    /// <summary>Full constructor, used by System.Text.Json when loading from file.</summary>
    /// <exception cref="ArgumentException">Thrown when the measurement type is empty.</exception>
    [JsonConstructor]
    public Sensor(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated, string measurementType)
        : base(id, name, ipAddress, status, lastUpdated)
    {
        if (string.IsNullOrWhiteSpace(measurementType))
            throw new ArgumentException("Measurement type cannot be empty.", nameof(measurementType));

        MeasurementType = measurementType.Trim();
    }

    /// <summary>Convenience constructor for a brand-new device: the update time is set to now.</summary>
    public Sensor(int id, string name, string ipAddress, DeviceStatus status, string measurementType)
        : this(id, name, ipAddress, status, DateTime.Now, measurementType)
    {
    }

    /// <inheritdoc />
    public override string GetTypeLabel() => "Sensor";

    /// <inheritdoc />
    public override string GetExtraDetails() => $"Measures: {MeasurementType}";
}