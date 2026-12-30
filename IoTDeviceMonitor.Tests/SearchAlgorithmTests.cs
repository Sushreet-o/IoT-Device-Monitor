using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Models;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class SearchAlgorithmTests
{
    // Devices with IDs 1..count, already sorted (binary search needs that).
    private static List<Device> SortedDevices(int count)
        => Enumerable.Range(1, count).Select(i => (Device)TestData.MakeRouter(i)).ToList();

    [Fact]
    public void BinarySearch_FindsExistingDevice()
    {
        List<Device> devices = SortedDevices(10);

        Device? found = SearchAlgorithms.BinarySearchById(devices, 7, out _);

        Assert.NotNull(found);
        Assert.Equal(7, found!.Id);
    }

    [Fact]
    public void BinarySearch_ReturnsNullForMissingId()
    {
        List<Device> devices = SortedDevices(10);

        Device? found = SearchAlgorithms.BinarySearchById(devices, 99, out _);

        Assert.Null(found);
    }

    [Fact]
    public void BinarySearch_UsesFewerComparisonsThanLinearSearch()
    {
        List<Device> devices = SortedDevices(15);

        SearchAlgorithms.BinarySearchById(devices, 15, out int binarySteps);
        SearchAlgorithms.LinearSearchById(devices, 15, out int linearSteps);

        Assert.Equal(15, linearSteps);
        Assert.True(binarySteps <= 4, $"Binary search used {binarySteps} comparisons.");
        Assert.True(binarySteps < linearSteps);
    }

    [Fact]
    public void LinearSearch_FindsDeviceAndCountsComparisons()
    {
        List<Device> devices = SortedDevices(5);

        Device? found = SearchAlgorithms.LinearSearchById(devices, 3, out int steps);

        Assert.Equal(3, found!.Id);
        Assert.Equal(3, steps);
    }

    [Fact]
    public void TextSearch_IsCaseInsensitiveAndPartial()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(1, "Core Router"),
            TestData.MakeSensor(2, "Lobby Temp"),
            TestData.MakeServer(3, "File Server")
        };

        List<Device> byFullWord = SearchAlgorithms.LinearSearchByText(devices, "ROUTER", d => d.Name);
        List<Device> byFragment = SearchAlgorithms.LinearSearchByText(devices, "er", d => d.Name);

        Assert.Single(byFullWord);
        Assert.Equal(1, byFullWord[0].Id);
        Assert.Equal(2, byFragment.Count);
    }

    [Fact]
    public void TextSearch_WithBlankTerm_ReturnsNothing()
    {
        List<Device> devices = SortedDevices(3);

        List<Device> results = SearchAlgorithms.LinearSearchByText(devices, "   ", d => d.Name);

        Assert.Empty(results);
    }

    [Fact]
    public void FilterByStatus_ReturnsOnlyMatchingDevices()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(1, status: DeviceStatus.Online),
            TestData.MakeRouter(2, status: DeviceStatus.Offline),
            TestData.MakeRouter(3, status: DeviceStatus.Offline),
            TestData.MakeRouter(4, status: DeviceStatus.Maintenance)
        };

        List<Device> offline = SearchAlgorithms.LinearFilterByStatus(devices, DeviceStatus.Offline);

        Assert.Equal(new[] { 2, 3 }, offline.Select(d => d.Id));
    }
}