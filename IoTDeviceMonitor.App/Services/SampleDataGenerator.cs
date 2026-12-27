using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Patterns;

namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Creates realistic sample devices so searching and sorting can be demonstrated
/// on a larger list. Uses a fixed random seed, so results are repeatable.
/// Devices are built through the DeviceFactory.
/// </summary>
public static class SampleDataGenerator
{
    private static readonly string[] Measurements = { "Temperature", "Humidity", "Pressure", "Motion", "Light" };
    private static readonly string[] Systems = { "Ubuntu 24.04", "Windows Server 2022", "Debian 12", "Rocky Linux 9" };

    /// <param name="usedIps">IP addresses already in use; new ones are added to this set.</param>
    public static List<Device> Create(int count, int firstId, ISet<string> usedIps)
    {
        List<Device> devices = new();
        Random random = new(42);
        int ipCounter = 1;

        for (int i = 0; i < count; i++)
        {
            int id = firstId + i;

            // Find the next IP address that is not already taken
            string ip;
            do
            {
                ip = $"10.10.{ipCounter / 250}.{ipCounter % 250 + 1}";
                ipCounter++;
            }
            while (usedIps.Contains(ip));
            usedIps.Add(ip);

            DeviceKind kind = (DeviceKind)(i % 3);

            DeviceStatus status = random.Next(10) switch
            {
                < 6 => DeviceStatus.Online,
                < 8 => DeviceStatus.Offline,
                _ => DeviceStatus.Maintenance
            };

            string name = kind switch
            {
                DeviceKind.Router => $"Router {id:00}",
                DeviceKind.Sensor => $"Sensor {id:00}",
                _ => $"Server {id:00}"
            };

            string extra = kind switch
            {
                DeviceKind.Router => (random.Next(1, 7) * 8).ToString(),
                DeviceKind.Sensor => Measurements[random.Next(Measurements.Length)],
                _ => Systems[random.Next(Systems.Length)]
            };

            devices.Add(DeviceFactory.Create(kind, id, name, ip, status, extra));
        }

        return devices;
    }
}