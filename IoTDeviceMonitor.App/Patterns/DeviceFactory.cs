using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Patterns;

/// <summary>
/// FACTORY PATTERN: the single place that knows how to build each kind of device.
/// Callers (the menu, tests) ask for a DeviceKind and never reference the
/// concrete Router/Sensor/Server constructors directly.
/// </summary>
public static class DeviceFactory
{
    /// <param name="extraInfo">
    /// The type-specific value: port count for a Router, measurement type for a
    /// Sensor, operating system for a Server.
    /// </param>
    public static Device Create(DeviceKind kind, int id, string name, string ipAddress, DeviceStatus status, string extraInfo)
    {
        return kind switch
        {
            DeviceKind.Router => new Router(id, name, ipAddress, status, ParsePortCount(extraInfo)),
            DeviceKind.Sensor => new Sensor(id, name, ipAddress, status, extraInfo),
            DeviceKind.Server => new Server(id, name, ipAddress, status, extraInfo),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown device kind.")
        };
    }

    /// <summary>The question the menu should ask for the type-specific value.</summary>
    public static string GetExtraInfoPrompt(DeviceKind kind)
    {
        return kind switch
        {
            DeviceKind.Router => "Number of ports",
            DeviceKind.Sensor => "Measurement type (e.g. Temperature)",
            DeviceKind.Server => "Operating system",
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown device kind.")
        };
    }

    private static int ParsePortCount(string text)
    {
        if (!int.TryParse(text?.Trim(), out int ports))
        {
            throw new ArgumentException("Port count must be a whole number.", nameof(text));
        }

        return ports;
    }
}