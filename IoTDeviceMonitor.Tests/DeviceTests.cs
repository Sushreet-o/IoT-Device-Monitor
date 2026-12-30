using IoTDeviceMonitor.App.Models;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class DeviceTests
{
    [Fact]
    public void Constructor_WithValidValues_SetsPropertiesAndTrimsText()
    {
        Router router = new(1, "  Core Router  ", " 192.168.1.1 ", DeviceStatus.Online, 24);

        Assert.Equal(1, router.Id);
        Assert.Equal("Core Router", router.Name);
        Assert.Equal("192.168.1.1", router.IpAddress);
        Assert.Equal(DeviceStatus.Online, router.Status);
        Assert.Equal(24, router.PortCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("256.1.1.1")]
    [InlineData("192.168.1")]
    [InlineData("::1")]
    public void Constructor_WithInvalidIpAddress_Throws(string badIp)
    {
        Assert.Throws<ArgumentException>(() => new Router(1, "Router", badIp, DeviceStatus.Online, 8));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyName_Throws(string badName)
    {
        Assert.Throws<ArgumentException>(() => new Router(1, badName, "10.0.0.1", DeviceStatus.Online, 8));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_WithZeroOrNegativeId_Throws(int badId)
    {
        Assert.Throws<ArgumentException>(() => new Router(badId, "Router", "10.0.0.1", DeviceStatus.Online, 8));
    }

    [Fact]
    public void Router_WithZeroPorts_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Router(1, "Router", "10.0.0.1", DeviceStatus.Online, 0));
    }

    [Fact]
    public void ChangeStatus_UpdatesStatusAndTimestamp()
    {
        DateTime oldTime = new(2020, 1, 1);
        Router router = new(1, "Router", "10.0.0.1", DeviceStatus.Online, oldTime, 8);

        router.ChangeStatus(DeviceStatus.Offline);

        Assert.Equal(DeviceStatus.Offline, router.Status);
        Assert.True(router.LastUpdated > oldTime);
    }

    [Fact]
    public void UpdateDetails_WithInvalidIp_LeavesDeviceUnchanged()
    {
        Router router = TestData.MakeRouter(1, "Original", "10.0.0.1");

        Assert.Throws<ArgumentException>(() => router.UpdateDetails("New name", "not-an-ip"));

        Assert.Equal("Original", router.Name);
        Assert.Equal("10.0.0.1", router.IpAddress);
    }

    [Fact]
    public void DeviceTypes_ReportTheirOwnLabelAndDetails()
    {
        // Polymorphism: the same method calls give a different answer for each subclass.
        Device[] devices =
        {
            new Router(1, "R", "10.0.0.1", DeviceStatus.Online, 24),
            TestData.MakeSensor(2),
            TestData.MakeServer(3)
        };

        Assert.Equal(new[] { "Router", "Sensor", "Server" }, devices.Select(d => d.GetTypeLabel()));
        Assert.Equal(new[] { "Ports: 24", "Measures: Temperature", "OS: Ubuntu 24.04" },
                     devices.Select(d => d.GetExtraDetails()));
    }
}