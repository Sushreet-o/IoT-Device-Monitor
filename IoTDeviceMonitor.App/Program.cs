using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;

string dataFolder = DataPaths.GetDataFolder();
IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));

// Use a separate test file so we don't touch devices.json
string testFile = Path.Combine(dataFolder, "service_test.json");
if (File.Exists(testFile)) File.Delete(testFile);

DeviceService service = new(new JsonDeviceRepository(testFile, logger), logger);
service.LoadFromStorage();

Console.WriteLine("--- Adding devices ---");
service.AddDevice(new Router(1, "Core Router", "192.168.1.1", DeviceStatus.Online, 24));
service.AddDevice(new Sensor(2, "Lobby Temp", "192.168.1.20", DeviceStatus.Offline, "Temperature"));
service.AddDevice(new Server(3, "File Server", "192.168.1.50", DeviceStatus.Maintenance, "Ubuntu 24.04"));
PrintAll(service);

Console.WriteLine();
Console.WriteLine("--- Error cases (each should be rejected) ---");
Try("Duplicate ID", () => service.AddDevice(new Router(1, "Another", "10.0.0.1", DeviceStatus.Online, 8)));
Try("Duplicate IP", () => service.AddDevice(new Sensor(9, "Clone", "192.168.1.1", DeviceStatus.Online, "Humidity")));
Try("Invalid IP", () => service.AddDevice(new Sensor(10, "Bad", "300.1.1.1", DeviceStatus.Online, "Humidity")));
Try("Unknown ID", () => service.UpdateDeviceStatus(99, DeviceStatus.Online));

Console.WriteLine();
Console.WriteLine("--- Update and remove ---");
service.UpdateDeviceStatus(2, DeviceStatus.Online);
service.UpdateDeviceDetails(3, "Main File Server", "192.168.1.55");
service.RemoveDevice(1);
PrintAll(service);

Console.WriteLine();
Console.WriteLine("--- Simulated restart: new service loads the saved file ---");
DeviceService restarted = new(new JsonDeviceRepository(testFile, logger), logger);
restarted.LoadFromStorage();
PrintAll(restarted);
Console.WriteLine($"Next free ID: {restarted.GetNextId()}");

File.Delete(testFile);

// ---------- helpers ----------
static void PrintAll(DeviceService s)
{
    foreach (Device d in s.Devices)
    {
        Console.WriteLine(d);
    }
}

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