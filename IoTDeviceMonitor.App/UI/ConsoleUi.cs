using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.UI;

/// <summary>
/// Everything about HOW things look on screen: colors, headers, messages and the device table.
/// Keeping this separate means the menu logic stays clean and readable.
/// </summary>
public static class ConsoleUi
{
    public static void Clear()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Output is redirected (e.g. in a test run); nothing to clear.
        }
    }

    public static void Header(string title)
    {
        string line = new('=', 70);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(line);
        Console.WriteLine($"  {title}");
        Console.WriteLine(line);
        Console.ResetColor();
    }

    public static void Success(string message) => WriteColored(message, ConsoleColor.Green, "[OK]    ");
    public static void Error(string message) => WriteColored(message, ConsoleColor.Red, "[ERROR] ");
    public static void Warning(string message) => WriteColored(message, ConsoleColor.Yellow, "[!]     ");
    public static void Info(string message) => WriteColored(message, ConsoleColor.Gray, "[i]     ");

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to continue...");

        try
        {
            Console.ReadKey(true);
        }
        catch (InvalidOperationException)
        {
            // Input is redirected; just continue.
        }

        Console.WriteLine();
    }

    /// <summary>Prints devices as an aligned table with a color-coded status column.</summary>
    public static void DeviceTable(IReadOnlyCollection<Device> devices)
    {
        if (devices.Count == 0)
        {
            Warning("No devices to show.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"{"ID",-4} {"Type",-7} {"Name",-22} {"IP address",-15} {"Status",-12} Details");
        Console.WriteLine(new string('-', 90));
        Console.ResetColor();

        foreach (Device device in devices)
        {
            Console.Write($"{device.Id,-4} {device.GetTypeLabel(),-7} {Fit(device.Name, 22),-22} {device.IpAddress,-15} ");

            Console.ForegroundColor = StatusColor(device.Status);
            Console.Write($"{device.Status,-12}");
            Console.ResetColor();

            Console.WriteLine($" {device.GetExtraDetails()}");
        }

        Console.WriteLine();
    }

    // ---------- Private helpers ----------

    private static void WriteColored(string message, ConsoleColor color, string prefix)
    {
        Console.ForegroundColor = color;
        try
        {
            Console.WriteLine(prefix + message);
        }
        finally
        {
            Console.ResetColor();
        }
    }

    private static ConsoleColor StatusColor(DeviceStatus status)
    {
        return status switch
        {
            DeviceStatus.Online => ConsoleColor.Green,
            DeviceStatus.Offline => ConsoleColor.Red,
            DeviceStatus.Maintenance => ConsoleColor.Yellow,
            _ => ConsoleColor.Gray
        };
    }

    /// <summary>Shortens long text so table columns stay aligned.</summary>
    private static string Fit(string text, int width)
    {
        return text.Length <= width ? text : text.Substring(0, width - 3) + "...";
    }
}