using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>A network router. Extra detail: number of ports.</summary>
public class Router : Device
{
    public int PortCount { get; private set; }

    // Used by JSON when loading from file
    [JsonConstructor]
    public Router(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated, int portCount)
        : base(id, name, ipAddress, status, lastUpdated)
    {
        if (portCount <= 0)
            throw new ArgumentException("Port count must be greater than zero.", nameof(portCount));

        PortCount = portCount;
    }

    // Convenience constructor for creating a new device
    public Router(int id, string name, string ipAddress, DeviceStatus status, int portCount)
        : this(id, name, ipAddress, status, DateTime.Now, portCount)
    {
    }

    public override string GetTypeLabel() => "Router";

    public override string GetExtraDetails() => $"Ports: {PortCount}";
}