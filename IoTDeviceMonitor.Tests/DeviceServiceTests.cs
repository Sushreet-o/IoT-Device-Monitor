using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class DeviceServiceTests
{
    private static DeviceService CreateService(out FakeRepository repository, out FakeLogger logger)
    {
        repository = new FakeRepository();
        logger = new FakeLogger();
        return new DeviceService(repository, logger);
    }

    // An observer that always fails, to prove one bad observer cannot break the service.
    private class ThrowingObserver : IDeviceObserver
    {
        public void OnDeviceStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
            => throw new InvalidOperationException("Simulated observer failure.");
    }

    [Fact]
    public void AddDevice_StoresDeviceAndSavesToRepository()
    {
        DeviceService service = CreateService(out FakeRepository repository, out _);

        service.AddDevice(TestData.MakeRouter(1));

        Assert.Single(service.Devices);
        Assert.Single(repository.Stored);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public void AddDevice_WithDuplicateId_Throws()
    {
        DeviceService service = CreateService(out _, out _);
        service.AddDevice(TestData.MakeRouter(1, ip: "10.0.0.1"));

        Assert.Throws<DuplicateDeviceException>(() => service.AddDevice(TestData.MakeRouter(1, ip: "10.0.0.2")));

        Assert.Single(service.Devices);
    }

    [Fact]
    public void AddDevice_WithDuplicateIp_Throws()
    {
        DeviceService service = CreateService(out _, out _);
        service.AddDevice(TestData.MakeRouter(1, ip: "10.0.0.1"));

        Assert.Throws<DuplicateDeviceException>(() => service.AddDevice(TestData.MakeRouter(2, ip: "10.0.0.1")));

        Assert.Single(service.Devices);
    }

    [Fact]
    public void GetById_WithUnknownId_Throws()
    {
        DeviceService service = CreateService(out _, out _);
        service.AddDevice(TestData.MakeRouter(1));

        Assert.Throws<DeviceNotFoundException>(() => service.GetById(99));
    }

    [Fact]
    public void Devices_AreKeptSortedById_SoBinarySearchWorks()
    {
        DeviceService service = CreateService(out _, out _);

        service.AddDevice(TestData.MakeRouter(5));
        service.AddDevice(TestData.MakeRouter(2));
        service.AddDevice(TestData.MakeRouter(9));

        Assert.Equal(new[] { 2, 5, 9 }, service.Devices.Select(d => d.Id));
        Assert.Equal(9, service.GetById(9).Id);
    }

    [Fact]
    public void GetNextId_IsOneWhenEmptyAndOneMoreThanTheHighestIdOtherwise()
    {
        DeviceService service = CreateService(out _, out _);
        Assert.Equal(1, service.GetNextId());

        service.AddDevice(TestData.MakeRouter(7));

        Assert.Equal(8, service.GetNextId());
    }

    [Fact]
    public void UpdateDeviceStatus_NotifiesObserverWithOldAndNewStatus()
    {
        DeviceService service = CreateService(out _, out _);
        RecordingObserver observer = new();
        service.AddDevice(TestData.MakeRouter(1, status: DeviceStatus.Online));
        service.Attach(observer);

        service.UpdateDeviceStatus(1, DeviceStatus.Offline);

        Assert.Single(observer.Calls);
        Assert.Equal(1, observer.Calls[0].Device.Id);
        Assert.Equal(DeviceStatus.Online, observer.Calls[0].Old);
        Assert.Equal(DeviceStatus.Offline, observer.Calls[0].New);
    }

    [Fact]
    public void UpdateDeviceStatus_ToTheSameStatus_DoesNotNotify()
    {
        DeviceService service = CreateService(out _, out _);
        RecordingObserver observer = new();
        service.AddDevice(TestData.MakeRouter(1, status: DeviceStatus.Online));
        service.Attach(observer);

        service.UpdateDeviceStatus(1, DeviceStatus.Online);

        Assert.Empty(observer.Calls);
    }

    [Fact]
    public void FaultyObserver_DoesNotBreakServiceOrOtherObservers()
    {
        DeviceService service = CreateService(out _, out FakeLogger logger);
        RecordingObserver goodObserver = new();
        service.AddDevice(TestData.MakeRouter(1, status: DeviceStatus.Online));
        service.Attach(new ThrowingObserver());
        service.Attach(goodObserver);

        service.UpdateDeviceStatus(1, DeviceStatus.Offline);

        Assert.Equal(DeviceStatus.Offline, service.GetById(1).Status);
        Assert.Single(goodObserver.Calls);
        Assert.Contains(logger.Messages, m => m.Contains("ThrowingObserver") && m.StartsWith("ERROR"));
    }

    [Fact]
    public void RemoveDevice_RemovesItAndSaves()
    {
        DeviceService service = CreateService(out FakeRepository repository, out _);
        service.AddDevice(TestData.MakeRouter(1));
        service.AddDevice(TestData.MakeRouter(2));

        service.RemoveDevice(1);

        Assert.Single(service.Devices);
        Assert.Single(repository.Stored);
        Assert.Throws<DeviceNotFoundException>(() => service.GetById(1));
    }

    [Fact]
    public void LoadFromStorage_LoadsDevicesAndSortsThemById()
    {
        DeviceService service = CreateService(out FakeRepository repository, out _);
        repository.Stored.Add(TestData.MakeRouter(3));
        repository.Stored.Add(TestData.MakeRouter(1));
        repository.Stored.Add(TestData.MakeRouter(2));

        service.LoadFromStorage();

        Assert.Equal(new[] { 1, 2, 3 }, service.Devices.Select(d => d.Id));
    }

    [Fact]
    public void UpdateDeviceDetails_WithIpUsedByAnotherDevice_Throws()
    {
        DeviceService service = CreateService(out _, out _);
        service.AddDevice(TestData.MakeRouter(1, ip: "10.0.0.1"));
        service.AddDevice(TestData.MakeRouter(2, ip: "10.0.0.2"));

        Assert.Throws<DuplicateDeviceException>(() => service.UpdateDeviceDetails(2, "Renamed", "10.0.0.1"));

        Assert.Equal("Router", service.GetById(2).Name);
    }

    [Fact]
    public void UpdateDeviceDetails_KeepingItsOwnIp_Succeeds()
    {
        DeviceService service = CreateService(out _, out _);
        service.AddDevice(TestData.MakeRouter(1, ip: "10.0.0.1"));

        service.UpdateDeviceDetails(1, "Renamed", "10.0.0.1");

        Assert.Equal("Renamed", service.GetById(1).Name);
    }
}