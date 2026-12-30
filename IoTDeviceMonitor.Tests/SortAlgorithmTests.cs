using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Models;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class SortAlgorithmTests
{
    [Fact]
    public void InsertionSort_ById_ReturnsAscendingOrder()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(5),
            TestData.MakeRouter(2),
            TestData.MakeRouter(9),
            TestData.MakeRouter(1)
        };

        List<Device> sorted = SortAlgorithms.InsertionSort(devices, DeviceComparers.ById, out int comparisons);

        Assert.Equal(new[] { 1, 2, 5, 9 }, sorted.Select(d => d.Id));
        Assert.True(comparisons > 0);
    }

    [Fact]
    public void InsertionSort_ByIpAddress_ComparesNumbersNotText()
    {
        // As plain text "192.168.1.100" would come before "192.168.1.9".
        List<Device> devices = new()
        {
            TestData.MakeRouter(1, ip: "192.168.1.100"),
            TestData.MakeRouter(2, ip: "192.168.1.9"),
            TestData.MakeRouter(3, ip: "192.168.1.10")
        };

        List<Device> sorted = SortAlgorithms.InsertionSort(devices, DeviceComparers.ByIpAddress, out _);

        Assert.Equal(new[] { "192.168.1.9", "192.168.1.10", "192.168.1.100" }, sorted.Select(d => d.IpAddress));
    }

    [Fact]
    public void InsertionSort_DoesNotChangeTheOriginalList()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(3),
            TestData.MakeRouter(1),
            TestData.MakeRouter(2)
        };

        SortAlgorithms.InsertionSort(devices, DeviceComparers.ById, out _);

        Assert.Equal(new[] { 3, 1, 2 }, devices.Select(d => d.Id));
    }

    [Fact]
    public void InsertionSort_MatchesBuiltInSort_AndKeepsEqualItemsInOriginalOrder()
    {
        // IDs 3 and 1 share the name "Alpha". A stable sort keeps 3 before 1.
        List<Device> devices = new()
        {
            TestData.MakeRouter(3, "Alpha"),
            TestData.MakeRouter(1, "Alpha"),
            TestData.MakeRouter(2, "Beta")
        };

        List<Device> manual = SortAlgorithms.InsertionSort(devices, DeviceComparers.ByName, out _);
        List<Device> builtIn = SortAlgorithms.BuiltInSort(devices, DeviceComparers.ByName);

        Assert.Equal(new[] { 3, 1, 2 }, manual.Select(d => d.Id));
        Assert.Equal(builtIn.Select(d => d.Id), manual.Select(d => d.Id));
    }

    [Fact]
    public void InsertionSort_OfEmptyList_ReturnsEmptyList()
    {
        List<Device> sorted = SortAlgorithms.InsertionSort(new List<Device>(), DeviceComparers.ById, out int comparisons);

        Assert.Empty(sorted);
        Assert.Equal(0, comparisons);
    }
}