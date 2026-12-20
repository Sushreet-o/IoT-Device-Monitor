using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;

string dataFolder = DataPaths.GetDataFolder();
IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));

Console.WriteLine($"Data folder: {dataFolder}");
Console.WriteLine();

// Test 1: missing file returns an empty list
IDeviceRepository missingRepo = new JsonDeviceRepository(Path.Combine(dataFolder, "does_not_exist.json"), logger);
Console.WriteLine($"Test 1 - missing file: loaded {missingRepo.Load().Count} device(s).");

// Test 2: save, then load back
IDeviceRepository repo = new JsonDeviceRepository(Path.Combine(dataFolder, "devices.json"), logger);

List<Device> devices = new()
{
    new Router(1, "Core Router", "192.168.1.1", DeviceStatus.Online, 24),
    new Sensor(2, "Lobby Temp", "192.168.1.20", DeviceStatus.Offline, "Temperature"),
    new Server(3, "File Server", "192.168.1.50", DeviceStatus.Maintenance, "Ubuntu 24.04")
};

repo.Save(devices);

Console.WriteLine();
Console.WriteLine("Test 2 - saved and loaded back:");
foreach (Device d in repo.Load())
{
    Console.WriteLine(d);
}

// Test 3: malformed JSON is handled without crashing
string corruptPath = Path.Combine(dataFolder, "corrupt_test.json");
File.WriteAllText(corruptPath, "this is not valid json {{{");

Console.WriteLine();
try
{
    new JsonDeviceRepository(corruptPath, logger).Load();
}
catch (DataStorageException ex)
{
    Console.WriteLine($"Test 3 - corrupt file handled: {ex.Message}");
}
finally
{
    File.Delete(corruptPath);
}