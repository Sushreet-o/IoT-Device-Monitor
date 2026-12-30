using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.Tests;

/// <summary>Builds valid devices quickly so each test only states what it cares about.</summary>
public static class TestData
{
    public static Router MakeRouter(int id, string name = "Router", string? ip = null, DeviceStatus status = DeviceStatus.Online)
        => new(id, name, ip ?? $"10.0.0.{id}", status, 8);

    public static Sensor MakeSensor(int id, string name = "Sensor", string? ip = null, DeviceStatus status = DeviceStatus.Online)
        => new(id, name, ip ?? $"10.0.0.{id}", status, "Temperature");

    public static Server MakeServer(int id, string name = "Server", string? ip = null, DeviceStatus status = DeviceStatus.Online)
        => new(id, name, ip ?? $"10.0.0.{id}", status, "Ubuntu 24.04");
}

/// <summary>In-memory repository: keeps devices in a list instead of a file.</summary>
public class FakeRepository : IDeviceRepository
{
    public List<Device> Stored { get; } = new();
    public int SaveCount { get; private set; }

    public List<Device> Load() => new(Stored);

    public void Save(IEnumerable<Device> devices)
    {
        Stored.Clear();
        Stored.AddRange(devices);
        SaveCount++;
    }
}

/// <summary>Logger that remembers messages instead of writing a file.</summary>
public class FakeLogger : IAppLogger
{
    public List<string> Messages { get; } = new();

    public void Info(string message) => Messages.Add("INFO " + message);
    public void Warning(string message) => Messages.Add("WARN " + message);
    public void Error(string message) => Messages.Add("ERROR " + message);
}

/// <summary>Observer that records every notification it receives.</summary>
public class RecordingObserver : IDeviceObserver
{
    public List<(Device Device, DeviceStatus Old, DeviceStatus New)> Calls { get; } = new();

    public void OnDeviceStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
        => Calls.Add((device, oldStatus, newStatus));
}