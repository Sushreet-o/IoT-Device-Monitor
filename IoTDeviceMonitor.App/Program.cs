using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;

string dataFolder = DataPaths.GetDataFolder();
IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));

string testFile = Path.Combine(dataFolder, "search_test.json");
if (File.Exists(testFile)) File.Delete(testFile);

DeviceService service = new(new JsonDeviceRepository(testFile, logger), logger);
service.LoadFromStorage();

// Add devices in REVERSE order to prove the service keeps the list sorted by ID
for (int i = 20; i >= 1; i--)
{
    DeviceStatus status = i % 3 == 0 ? DeviceStatus.Offline : DeviceStatus.Online;
    service.AddDevice(new Sensor(i, $"Sensor {i:00}", $"10.0.0.{i}", status, "Temperature"));
}
service.AddDevice(new Router(21, "Core Router", "192.168.1.1", DeviceStatus.Online, 24));
service.AddDevice(new Server(22, "File Server", "192.168.1.50", DeviceStatus.Maintenance, "Ubuntu 24.04"));

Console.WriteLine($"Total devices: {service.Devices.Count}");
Console.WriteLine($"First three IDs (must be 1, 2, 3): {service.Devices[0].Id}, {service.Devices[1].Id}, {service.Devices[2].Id}");

Console.WriteLine();
Console.WriteLine("--- Linear vs binary search by ID ---");
ShowIdSearch(service, 17);
ShowIdSearch(service, 1);
ShowIdSearch(service, 99);

Console.WriteLine();
Console.WriteLine("--- Text searches ---");
Console.WriteLine($"Name contains 'core': {service.SearchByName("core").Count} result(s)");
foreach (Device d in service.SearchByName("core")) Console.WriteLine("  " + d);
Console.WriteLine($"IP contains '10.0.0.1': {service.SearchByIp("10.0.0.1").Count} result(s)");
Console.WriteLine($"Name contains 'zzz': {service.SearchByName("zzz").Count} result(s)");

Console.WriteLine();
Console.WriteLine("--- Filter by status ---");
Console.WriteLine($"Offline: {service.FilterByStatus(DeviceStatus.Offline).Count}");
Console.WriteLine($"Maintenance: {service.FilterByStatus(DeviceStatus.Maintenance).Count}");

File.Delete(testFile);

static void ShowIdSearch(DeviceService s, int id)
{
    Device? linear = SearchAlgorithms.LinearSearchById(s.Devices, id, out int linearSteps);
    Device? binary = SearchAlgorithms.BinarySearchById(s.Devices, id, out int binarySteps);

    string result = linear != null ? $"found '{linear.Name}'" : "not found";
    Console.WriteLine($"ID {id,2}: {result,-20} | linear: {linearSteps,2} comparisons | binary: {binarySteps,2} comparisons");
}