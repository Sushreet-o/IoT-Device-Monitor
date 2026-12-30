using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class JsonDeviceRepositoryTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "iot-tests-" + Guid.NewGuid().ToString("N"));
    private readonly FakeLogger _logger = new();

    public JsonDeviceRepositoryTests()
    {
        Directory.CreateDirectory(_folder);
    }

    // Runs after every test and removes the temporary folder.
    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private JsonDeviceRepository CreateRepository(out string filePath)
    {
        filePath = Path.Combine(_folder, "devices.json");
        return new JsonDeviceRepository(filePath, _logger);
    }

    [Fact]
    public void SaveThenLoad_RestoresEveryDeviceTypeWithItsDetails()
    {
        JsonDeviceRepository repository = CreateRepository(out _);
        List<Device> original = new()
        {
            new Router(1, "Core Router", "192.168.1.1", DeviceStatus.Online, 24),
            TestData.MakeSensor(2, "Lobby Temp", status: DeviceStatus.Offline),
            TestData.MakeServer(3, "File Server", status: DeviceStatus.Maintenance)
        };

        repository.Save(original);
        List<Device> loaded = repository.Load();

        Assert.Equal(3, loaded.Count);
        Assert.IsType<Router>(loaded[0]);
        Assert.IsType<Sensor>(loaded[1]);
        Assert.IsType<Server>(loaded[2]);
        Assert.Equal(24, ((Router)loaded[0]).PortCount);
        Assert.Equal("Temperature", ((Sensor)loaded[1]).MeasurementType);
        Assert.Equal("Ubuntu 24.04", ((Server)loaded[2]).OperatingSystem);
        Assert.Equal(DeviceStatus.Offline, loaded[1].Status);
        Assert.Equal(original.Select(d => d.IpAddress), loaded.Select(d => d.IpAddress));
    }

    [Fact]
    public void Load_WhenFileIsMissing_ReturnsEmptyList()
    {
        JsonDeviceRepository repository = CreateRepository(out _);

        List<Device> loaded = repository.Load();

        Assert.Empty(loaded);
    }

    [Fact]
    public void Load_WhenFileIsEmpty_ReturnsEmptyList()
    {
        JsonDeviceRepository repository = CreateRepository(out string path);
        File.WriteAllText(path, "");

        List<Device> loaded = repository.Load();

        Assert.Empty(loaded);
    }

    [Fact]
    public void Load_WithMalformedJson_ThrowsAndKeepsABackupCopy()
    {
        JsonDeviceRepository repository = CreateRepository(out string path);
        File.WriteAllText(path, "{ this is not valid json");

        Assert.Throws<DataStorageException>(() => repository.Load());

        string[] backups = Directory.GetFiles(_folder, "devices.json.damaged-*");
        Assert.Single(backups);
        Assert.Equal("{ this is not valid json", File.ReadAllText(backups[0]));
    }

    [Fact]
    public void Save_LeavesNoTemporaryFileBehind()
    {
        JsonDeviceRepository repository = CreateRepository(out string path);

        repository.Save(new List<Device> { TestData.MakeRouter(1) });

        Assert.True(File.Exists(path));
        Assert.False(File.Exists(path + ".tmp"));
    }

    [Fact]
    public void Save_CreatesTheFolderIfItDoesNotExist()
    {
        string path = Path.Combine(_folder, "new-folder", "devices.json");
        JsonDeviceRepository repository = new(path, _logger);

        repository.Save(new List<Device> { TestData.MakeRouter(1) });

        Assert.True(File.Exists(path));
    }
}