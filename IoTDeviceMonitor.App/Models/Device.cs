using System.Diagnostics.Metrics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>
/// Abstract base class for every device type in the system.
/// Fields are encapsulated: they can only be changed through validated methods.
/// The attributes below let System.Text.Json save and load each subclass correctly.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "deviceType")]
[JsonDerivedType(typeof(Router), "router")]
[JsonDerivedType(typeof(Sensor), "sensor")]
[JsonDerivedType(typeof(Server), "server")]
public abstract class Device
{
    public int Id { get; }
    public string Name { get; private set; }
    public string IpAddress { get; private set; }
    public DeviceStatus Status { get; private set; }
    public DateTime LastUpdated { get; private set; }

    protected Device(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
    {
        if (id <= 0)
            throw new ArgumentException("Device ID must be a positive number.", nameof(id));

        ValidateName(name);
        ValidateIpAddress(ipAddress);

        Id = id;
        Name = name.Trim();
        IpAddress = ipAddress.Trim();
        Status = status;
        LastUpdated = lastUpdated;
    }

    /// <summary>Changes the device status and records the time of the change.</summary>
    public void ChangeStatus(DeviceStatus newStatus)
    {
        Status = newStatus;
        LastUpdated = DateTime.Now;
    }

    /// <summary>Updates the name and IP address after validating them.</summary>
    public void UpdateDetails(string name, string ipAddress)
    {
        ValidateName(name);
        ValidateIpAddress(ipAddress);

        Name = name.Trim();
        IpAddress = ipAddress.Trim();
        LastUpdated = DateTime.Now;
    }

    /// <summary>Each subclass returns its own type label (polymorphism).</summary>
    public abstract string GetTypeLabel();

    /// <summary>Each subclass returns its own extra details (polymorphism).</summary>
    public abstract string GetExtraDetails();

    /// <summary>A one-line description used when listing devices.</summary>
    public virtual string GetSummary()
    {
        return $"[{Id}] {GetTypeLabel(),-7} | {Name,-18} | {IpAddress,-15} | {Status,-11} | {GetExtraDetails()}";
    }

    public override string ToString() => GetSummary();

    // ---------- Validation helpers ----------

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Device name cannot be empty.", nameof(name));
    }

    private static void ValidateIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP address cannot be empty.", nameof(ipAddress));

        string trimmed = ipAddress.Trim();

        // Must look like a.b.c.d and parse as an IPv4 address
        bool valid = trimmed.Split('.').Length == 4
                     && IPAddress.TryParse(trimmed, out IPAddress? parsed)
                     && parsed.AddressFamily == AddressFamily.InterNetwork;

        if (!valid)
            throw new ArgumentException($"'{ipAddress}' is not a valid IPv4 address.", nameof(ipAddress));
    }
}