using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.UI;

/// <summary>
/// Safe console input. Every method repeats the question until the answer is valid,
/// so the rest of the program never has to deal with bad input.
/// </summary>
public static class InputReader
{
    /// <summary>Asks for text and repeats the question until something other than blank is typed.</summary>
    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            ConsoleUi.Error("This field cannot be empty.");
        }
    }

    /// <summary>Reads a whole number in [min, max]. Pressing Enter returns defaultValue if one is given.</summary>
    public static int ReadInt(string prompt, int min, int max, int? defaultValue = null)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) && defaultValue.HasValue)
            {
                return defaultValue.Value;
            }

            // TryParse (not Parse) so letters or an empty line give a retry, not a crash.
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            if (max == int.MaxValue)
                ConsoleUi.Error($"Please enter a whole number of {min} or more.");
            else
                ConsoleUi.Error($"Please enter a whole number between {min} and {max}.");
        }
    }

    /// <summary>Asks for an IPv4 address and repeats the question until it is valid.</summary>
    public static string ReadIpAddress(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();

            if (IpAddressRules.IsValidIpv4(input))
            {
                return input!.Trim();
            }

            ConsoleUi.Error("That is not a valid IPv4 address. Use the form 192.168.1.10 (each part 0-255).");
        }
    }

    /// <summary>Shows a numbered list of an enum's values and returns the one the user picks.</summary>
    public static T ReadEnum<T>(string prompt) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();

        Console.WriteLine(prompt);
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"  {i + 1}) {values[i]}");
        }

        int choice = ReadInt("Choose", 1, values.Length);
        return values[choice - 1];
    }

    /// <summary>Asks for text; pressing Enter keeps the current value.</summary>
    public static string ReadStringOrKeep(string prompt, string current)
    {
        Console.Write($"{prompt} (Enter to keep '{current}'): ");
        string? input = Console.ReadLine();

        return string.IsNullOrWhiteSpace(input) ? current : input.Trim();
    }

    /// <summary>Asks for an IPv4 address; pressing Enter keeps the current one.</summary>
    public static string ReadIpAddressOrKeep(string prompt, string current)
    {
        while (true)
        {
            Console.Write($"{prompt} (Enter to keep '{current}'): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return current;
            }

            if (IpAddressRules.IsValidIpv4(input))
            {
                return input.Trim();
            }

            ConsoleUi.Error("That is not a valid IPv4 address. Use the form 192.168.1.10 (each part 0-255).");
        }
    }

    /// <summary>Asks a yes/no question and returns true for y or yes, false for n or no.</summary>
    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (input is "y" or "yes") return true;
            if (input is "n" or "no") return false;

            ConsoleUi.Error("Please answer y or n.");
        }
    }
}