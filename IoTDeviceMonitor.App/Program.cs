using IoTDeviceMonitor.App.Models;

List<Device> devices = new()
{
    new Router(1, "Core Router", "192.168.1.1", DeviceStatus.Online, 24),
    new Sensor(2, "Lobby Temp", "192.168.1.20", DeviceStatus.Offline, "Temperature"),
    new Server(3, "File Server", "192.168.1.50", DeviceStatus.Maintenance, "Ubuntu 24.04")
};

foreach (Device d in devices)
{
    Console.WriteLine(d);   // polymorphism: each type prints its own details
}

devices[1].ChangeStatus(DeviceStatus.Online);
Console.WriteLine();
Console.WriteLine("After status change:");
Console.WriteLine(devices[1]);