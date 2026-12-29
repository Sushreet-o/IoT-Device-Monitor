using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.App.Models;

/// <summary>
/// Abstract base class for every device type in the system (Router, Sensor, Server).
/// It holds everything the device types have in common, and leaves the
/// type-specific parts to the subclasses (polymorphism).
/// </summary>
/// <remarks>
/// Encapsulation: the properties can be read by anyone but only changed through
/// the validated methods below, so a device can never be put into an invalid state.
/// The JSON attributes tell System.Text.Json which subclass to create when a device
/// is loaded from devices.json. The "deviceType" field in the file is that marker.
/// </remarks>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "deviceType")]
[JsonDerivedType(typeof(Router), "router")]
[JsonDerivedType(typeof(Sensor), "sensor")]
[JsonDerivedType(typeof(Server), "server")]
public abstract class Device
{
    /// <summary>Unique, positive identifier. Read-only: it is set once and never changes.</summary>
    public int Id { get; }

    /// <summary>Display name of the device. Changed only through <see cref="UpdateDetails"/>.</summary>
    public string Name { get; private set; }

    /// <summary>IPv4 address in dotted form, e.g. 192.168.1.20. Changed only through <see cref="UpdateDetails"/>.</summary>
    public string IpAddress { get; private set; }

    /// <summary>Current state: Online, Offline or Maintenance. Changed only through <see cref="ChangeStatus"/>.</summary>
    public DeviceStatus Status { get; private set; }

    /// <summary>When the status, name or IP address was last changed.</summary>
    public DateTime LastUpdated { get; private set; }

    /// <summary>
    /// Creates a device after validating its values.
    /// Protected because only the subclasses should call it, since a plain Device cannot exist.
    /// </summary>
    /// <param name="id">Positive unique ID.</param>
    /// <param name="name">Non-empty display name.</param>
    /// <param name="ipAddress">Valid IPv4 address.</param>
    /// <param name="status">Initial status.</param>
    /// <param name="lastUpdated">Time of the last change (supplied when loading from file).</param>
    /// <exception cref="ArgumentException">Thrown when the ID, name or IP address is invalid.</exception>
    protected Device(int id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
    {
        if (id <= 0)
            throw new ArgumentException("Device ID must be a positive number.", nameof(id));

        ValidateName(name);
        ValidateIpAddress(ipAddress);

        Id = id;
        // Trim so accidental spaces typed by the user are not stored.
        Name = name.Trim();
        IpAddress = ipAddress.Trim();
        Status = status;
        LastUpdated = lastUpdated;
    }

    /// <summary>Changes the device status and records the time of the change.</summary>
    /// <param name="newStatus">The status to switch to.</param>
    public void ChangeStatus(DeviceStatus newStatus)
    {
        Status = newStatus;
        LastUpdated = DateTime.Now;
    }

    /// <summary>Updates the name and IP address after validating them.</summary>
    /// <param name="name">New non-empty name.</param>
    /// <param name="ipAddress">New valid IPv4 address.</param>
    /// <exception cref="ArgumentException">Thrown when either value is invalid. The device is left unchanged.</exception>
    public void UpdateDetails(string name, string ipAddress)
    {
        // Both values are checked before anything is changed, so a bad value
        // can never leave the device half-updated.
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
    /// <remarks>
    /// Virtual so a subclass could change the layout. The numbers after the commas
    /// are column widths (negative = left-aligned) so the lines form a neat table.
    /// </remarks>
    public virtual string GetSummary()
    {
        return $"[{Id}] {GetTypeLabel(),-7} | {Name,-18} | {IpAddress,-15} | {Status,-11} | {GetExtraDetails()}";
    }

    /// <summary>Makes a device print as its summary line, e.g. in the debugger and in logs.</summary>
    public override string ToString() => GetSummary();

    // ---------- Validation helpers ----------
    // Shared by the constructor and UpdateDetails so the rules exist in one place only.

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Device name cannot be empty.", nameof(name));
    }

    private static void ValidateIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP address cannot be empty.", nameof(ipAddress));

        // The format check lives in IpAddressRules so the menu input uses the same rule.
        if (!IpAddressRules.IsValidIpv4(ipAddress))
            throw new ArgumentException($"'{ipAddress}' is not a valid IPv4 address.", nameof(ipAddress));
    }
}