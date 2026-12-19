using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>A server. Extra detail: operating system.</summary>
public class Server : Device
{
    public string OperatingSystem { get; private set; }

    [JsonConstructor]
    public Server(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated, string operatingSystem)
        : base(id, name, ipAddress, status, lastUpdated)
    {
        if (string.IsNullOrWhiteSpace(operatingSystem))
            throw new ArgumentException("Operating system cannot be empty.", nameof(operatingSystem));

        OperatingSystem = operatingSystem.Trim();
    }

    public Server(int id, string name, string ipAddress, DeviceStatus status, string operatingSystem)
        : this(id, name, ipAddress, status, DateTime.Now, operatingSystem)
    {
    }

    public override string GetTypeLabel() => "Server";

    public override string GetExtraDetails() => $"OS: {OperatingSystem}";
}