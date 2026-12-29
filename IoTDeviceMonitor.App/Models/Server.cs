using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>A server. Extra detail: operating system.</summary>
/// <remarks>Inherits the shared behaviour from <see cref="Device"/> and adds the operating system.</remarks>
public class Server : Device
{
    /// <summary>Operating system the server runs, e.g. Ubuntu 24.04. Never empty.</summary>
    public string OperatingSystem { get; private set; }

    /// <summary>Full constructor, used by System.Text.Json when loading from file.</summary>
    /// <exception cref="ArgumentException">Thrown when the operating system is empty.</exception>
    [JsonConstructor]
    public Server(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated, string operatingSystem)
        : base(id, name, ipAddress, status, lastUpdated)
    {
        if (string.IsNullOrWhiteSpace(operatingSystem))
            throw new ArgumentException("Operating system cannot be empty.", nameof(operatingSystem));

        OperatingSystem = operatingSystem.Trim();
    }

    /// <summary>Convenience constructor for a brand-new device: the update time is set to now.</summary>
    public Server(int id, string name, string ipAddress, DeviceStatus status, string operatingSystem)
        : this(id, name, ipAddress, status, DateTime.Now, operatingSystem)
    {
    }

    /// <inheritdoc />
    public override string GetTypeLabel() => "Server";

    /// <inheritdoc />
    public override string GetExtraDetails() => $"OS: {OperatingSystem}";
}