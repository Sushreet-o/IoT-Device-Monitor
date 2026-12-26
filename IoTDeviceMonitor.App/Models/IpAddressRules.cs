using System.Net;
using System.Net.Sockets;

namespace IoTDeviceMonitor.App.Models;

/// <summary>
/// The single definition of what counts as a valid IPv4 address.
/// Used by both the Device model and the console input reader.
/// </summary>
public static class IpAddressRules
{
    public static bool IsValidIpv4(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string trimmed = text.Trim();

        // Must look like a.b.c.d and parse as an IPv4 address
        return trimmed.Split('.').Length == 4
               && IPAddress.TryParse(trimmed, out IPAddress? parsed)
               && parsed.AddressFamily == AddressFamily.InterNetwork;
    }
}