using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>A network router. Extra detail: number of ports.</summary>
/// <remarks>Inherits the shared behaviour from <see cref="Device"/> and adds the port count.</remarks>
public class Router : Device
{
    /// <summary>Number of physical ports on the router. Always greater than zero.</summary>
    public int PortCount { get; private set; }

    /// <summary>
    /// Full constructor, used by System.Text.Json when loading from file
    /// (the parameter names match the saved property names).
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the port count is zero or negative.</exception>
    [JsonConstructor]
    public Router(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated, int portCount)
        : base(id, name, ipAddress, status, lastUpdated)
    {
        if (portCount <= 0)
            throw new ArgumentException("Port count must be greater than zero.", nameof(portCount));

        PortCount = portCount;
    }

    /// <summary>Convenience constructor for a brand-new device: the update time is set to now.</summary>
    public Router(int id, string name, string ipAddress, DeviceStatus status, int portCount)
        : this(id, name, ipAddress, status, DateTime.Now, portCount)
    {
    }

    /// <inheritdoc />
    public override string GetTypeLabel() => "Router";

    /// <inheritdoc />
    public override string GetExtraDetails() => $"Ports: {PortCount}";
}