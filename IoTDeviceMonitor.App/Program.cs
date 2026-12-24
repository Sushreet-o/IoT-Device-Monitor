using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Patterns;
using IoTDeviceMonitor.App.Services;

string dataFolder = DataPaths.GetDataFolder();
IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));

string testFile = Path.Combine(dataFolder, "pattern_test.json");
if (File.Exists(testFile)) File.Delete(testFile);

DeviceService service = new(new JsonDeviceRepository(testFile, logger), logger);
service.LoadFromStorage();

// ---------- FACTORY ----------
Console.WriteLine("=== Factory pattern ===");
foreach (DeviceKind kind in Enum.GetValues<DeviceKind>())
{
    Console.WriteLine($"{kind} asks for: {DeviceFactory.GetExtraInfoPrompt(kind)}");
}

Console.WriteLine();
service.AddDevice(DeviceFactory.Create(DeviceKind.Router, 1, "Core Router", "192.168.1.1", DeviceStatus.Online, "24"));
service.AddDevice(DeviceFactory.Create(DeviceKind.Sensor, 2, "Lobby Temp", "192.168.1.9", DeviceStatus.Offline, "Temperature"));
service.AddDevice(DeviceFactory.Create(DeviceKind.Server, 3, "File Server", "192.168.1.100", DeviceStatus.Maintenance, "Ubuntu 24.04"));
service.AddDevice(DeviceFactory.Create(DeviceKind.Sensor, 4, "Warehouse Humidity", "192.168.1.10", DeviceStatus.Online, "Humidity"));
service.AddDevice(DeviceFactory.Create(DeviceKind.Router, 5, "Edge Router", "10.0.0.1", DeviceStatus.Offline, "8"));

foreach (Device d in service.Devices)
{
    Console.WriteLine($"{d.GetType().Name,-7} created by factory -> {d}");
}

Console.WriteLine();
Try("Router with text for ports", () => DeviceFactory.Create(DeviceKind.Router, 6, "Bad", "10.0.0.9", DeviceStatus.Online, "abc"));
Try("Unknown kind", () => DeviceFactory.Create((DeviceKind)99, 7, "Bad", "10.0.0.10", DeviceStatus.Online, "x"));

// ---------- STRATEGY ----------
// Make two devices "recently updated" so the last-updated sort has something to show
service.UpdateDeviceStatus(2, DeviceStatus.Online);
Thread.Sleep(20);
service.UpdateDeviceStatus(4, DeviceStatus.Maintenance);

Console.WriteLine();
Console.WriteLine("=== Strategy pattern: same service, five interchangeable sort rules ===");
foreach (ISortStrategy strategy in SortStrategyCatalog.All)
{
    Console.WriteLine();
    Console.WriteLine($"--- Sorted by {strategy.Name} ---");
    foreach (Device d in service.GetSorted(strategy))
    {
        Console.WriteLine(d);
    }
}

File.Delete(testFile);

static void Try(string label, Action action)
{
    try
    {
        action();
        Console.WriteLine($"{label}: NOT rejected (unexpected!)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{label}: rejected -> {ex.GetType().Name}: {ex.Message}");
    }
}