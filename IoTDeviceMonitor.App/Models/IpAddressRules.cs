using System.Net;
using System.Net.Sockets;

namespace IoTDeviceMonitor.App.Models;

/// <summary>
/// The single definition of what counts as a valid IPv4 address.
/// Used by both the Device model and the console input reader,
/// so the rule is written once and cannot get out of step.
/// </summary>
public static class IpAddressRules
{
    /// <summary>Checks whether the text is a valid IPv4 address such as 192.168.1.20.</summary>
    /// <param name="text">The text to check. It may be null or have spaces around it.</param>
    /// <returns>True if the text is a valid IPv4 address, otherwise false.</returns>
    public static bool IsValidIpv4(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string trimmed = text.Trim();

        // Must look like a.b.c.d and parse as an IPv4 address.
        // The part-count check is needed because IPAddress.TryParse also accepts
        // short forms such as "1" or "10.1", which are not what we want.
        // The address-family check rejects IPv6 addresses such as "::1".
        return trimmed.Split('.').Length == 4
               && IPAddress.TryParse(trimmed, out IPAddress? parsed)
               && parsed.AddressFamily == AddressFamily.InterNetwork;
    }
}