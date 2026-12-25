using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Patterns;
using IoTDeviceMonitor.App.Services;

string dataFolder = DataPaths.GetDataFolder();
IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));

string testFile = Path.Combine(dataFolder, "observer_test.json");
if (File.Exists(testFile)) File.Delete(testFile);

DeviceService service = new(new JsonDeviceRepository(testFile, logger), logger);
service.LoadFromStorage();

service.AddDevice(DeviceFactory.Create(DeviceKind.Router, 1, "Core Router", "192.168.1.1", DeviceStatus.Online, "24"));
service.AddDevice(DeviceFactory.Create(DeviceKind.Sensor, 2, "Lobby Temp", "192.168.1.9", DeviceStatus.Online, "Temperature"));
service.AddDevice(DeviceFactory.Create(DeviceKind.Server, 3, "File Server", "192.168.1.100", DeviceStatus.Maintenance, "Ubuntu 24.04"));

ConsoleAlertObserver alerts = new();
StatusChangeCounter counter = new();
service.Attach(alerts);
service.Attach(counter);

Console.WriteLine("=== Observer pattern: two observers attached ===");
Console.WriteLine("1) Core Router goes Offline:");
service.UpdateDeviceStatus(1, DeviceStatus.Offline);
Console.WriteLine("2) Core Router recovers:");
service.UpdateDeviceStatus(1, DeviceStatus.Online);
Console.WriteLine("3) Lobby Temp enters maintenance:");
service.UpdateDeviceStatus(2, DeviceStatus.Maintenance);
Console.WriteLine("4) File Server set to Maintenance again (no real change, so no alert):");
service.UpdateDeviceStatus(3, DeviceStatus.Maintenance);
Console.WriteLine($"   Counter so far: {counter.TotalChanges} change(s)");

Console.WriteLine();
Console.WriteLine("5) Alert observer detached, Core Router goes Offline (no alert, counter still counts):");
service.Detach(alerts);
service.UpdateDeviceStatus(1, DeviceStatus.Offline);

Console.WriteLine();
Console.WriteLine("6) A faulty observer is attached; the service must survive it:");
service.Attach(new FaultyObserver());
service.UpdateDeviceStatus(2, DeviceStatus.Online);
Console.WriteLine($"   Service survived. Device 2 is now {service.GetById(2).Status}.");

Console.WriteLine();
Console.WriteLine("=== Counter results ===");
Console.WriteLine($"Total changes: {counter.TotalChanges}");
Console.WriteLine($"To Online: {counter.CountFor(DeviceStatus.Online)}, " +
                  $"To Offline: {counter.CountFor(DeviceStatus.Offline)}, " +
                  $"To Maintenance: {counter.CountFor(DeviceStatus.Maintenance)}");

File.Delete(testFile);

// A deliberately broken observer, used only to prove the service is resilient
class FaultyObserver : IDeviceObserver
{
    public void OnDeviceStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        throw new InvalidOperationException("Simulated observer failure.");
    }
}