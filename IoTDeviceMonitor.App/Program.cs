using System.Diagnostics;
using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;

string dataFolder = DataPaths.GetDataFolder();
IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));

string testFile = Path.Combine(dataFolder, "sort_test.json");
if (File.Exists(testFile)) File.Delete(testFile);

DeviceService service = new(new JsonDeviceRepository(testFile, logger), logger);
service.LoadFromStorage();

service.AddDevice(new Router(1, "Core Router", "192.168.1.1", DeviceStatus.Online, 24));
service.AddDevice(new Sensor(2, "lobby temp", "192.168.1.9", DeviceStatus.Offline, "Temperature"));
service.AddDevice(new Server(3, "File Server", "192.168.1.100", DeviceStatus.Maintenance, "Ubuntu 24.04"));
service.AddDevice(new Sensor(4, "Warehouse Humidity", "192.168.1.10", DeviceStatus.Online, "Humidity"));
service.AddDevice(new Router(5, "Edge Router", "10.0.0.1", DeviceStatus.Offline, 8));
service.AddDevice(new Server(6, "Backup Server", "10.0.0.50", DeviceStatus.Online, "Windows Server 2022"));
service.AddDevice(new Sensor(7, "Door Sensor", "172.16.0.5", DeviceStatus.Online, "Motion"));
service.AddDevice(new Server(8, "Mail Server", "192.168.1.20", DeviceStatus.Maintenance, "Debian 12"));

PrintList("Sorted by NAME (case-insensitive)", service.GetSorted(DeviceComparers.ByName));
PrintList("Sorted by IP ADDRESS (numeric: .9 before .10)", service.GetSorted(DeviceComparers.ByIpAddress));
PrintList("Sorted by STATUS, then name", service.GetSorted(DeviceComparers.ByStatus));
PrintList("Sorted by ID", service.GetSorted(DeviceComparers.ById));

File.Delete(testFile);

Console.WriteLine();
Console.WriteLine("=== Manual insertion sort vs built-in sort (random IDs) ===");
Console.WriteLine($"{"Devices",8} | {"Manual ms",10} | {"Built-in ms",11} | {"Comparisons",12} | Same result?");
Benchmark(1000);
Benchmark(5000);
Benchmark(10000);

static void PrintList(string title, List<Device> devices)
{
    Console.WriteLine();
    Console.WriteLine($"--- {title} ---");
    foreach (Device d in devices)
    {
        Console.WriteLine(d);
    }
}

static void Benchmark(int count)
{
    // Build devices with shuffled IDs (Fisher-Yates shuffle, fixed seed for repeatable results)
    Random random = new(42);
    int[] ids = Enumerable.Range(1, count).ToArray();
    for (int i = ids.Length - 1; i > 0; i--)
    {
        int j = random.Next(i + 1);
        (ids[i], ids[j]) = (ids[j], ids[i]);
    }

    List<Device> devices = new();
    foreach (int id in ids)
    {
        devices.Add(new Sensor(id, $"Sensor {id}", $"10.0.{id / 250}.{id % 250 + 1}", DeviceStatus.Online, "Temperature"));
    }

    Stopwatch watch = Stopwatch.StartNew();
    List<Device> manual = SortAlgorithms.InsertionSort(devices, DeviceComparers.ById, out int comparisons);
    watch.Stop();
    long manualMs = watch.ElapsedMilliseconds;

    watch.Restart();
    List<Device> builtIn = SortAlgorithms.BuiltInSort(devices, DeviceComparers.ById);
    watch.Stop();
    long builtInMs = watch.ElapsedMilliseconds;

    bool same = manual.SequenceEqual(builtIn);
    Console.WriteLine($"{count,8} | {manualMs,10} | {builtInMs,11} | {comparisons,12:N0} | {same}");
}