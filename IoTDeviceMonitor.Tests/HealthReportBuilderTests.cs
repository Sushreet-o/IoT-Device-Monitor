using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class HealthReportBuilderTests
{
    // Builds a list with the given number of devices in each status (IDs 1, 2, 3, ...).
    private static List<Device> MakeDevices(int online, int offline, int maintenance = 0)
    {
        List<Device> devices = new();
        int id = 1;

        for (int i = 0; i < online; i++) devices.Add(TestData.MakeRouter(id++, status: DeviceStatus.Online));
        for (int i = 0; i < offline; i++) devices.Add(TestData.MakeRouter(id++, status: DeviceStatus.Offline));
        for (int i = 0; i < maintenance; i++) devices.Add(TestData.MakeRouter(id++, status: DeviceStatus.Maintenance));

        return devices;
    }

    [Fact]
    public void Build_CountsStatusesAndAvailability()
    {
        HealthReport report = HealthReportBuilder.Build(MakeDevices(online: 3, offline: 1, maintenance: 1), 0);

        Assert.Equal(5, report.TotalDevices);
        Assert.Equal(3, report.OnlineCount);
        Assert.Equal(1, report.OfflineCount);
        Assert.Equal(1, report.MaintenanceCount);
        Assert.Equal(60.0, report.AvailabilityPercent);
        Assert.Equal(HealthLevel.Degraded, report.Level);
    }

    [Theory]
    [InlineData(10, 0, HealthLevel.Healthy)]    // 100%
    [InlineData(8, 2, HealthLevel.Healthy)]     // exactly 80%
    [InlineData(5, 5, HealthLevel.Degraded)]    // exactly 50%
    [InlineData(4, 6, HealthLevel.Critical)]    // 40%
    public void Build_ClassifiesHealthLevelAtTheThresholds(int online, int offline, HealthLevel expected)
    {
        HealthReport report = HealthReportBuilder.Build(MakeDevices(online, offline), 0);

        Assert.Equal(expected, report.Level);
    }

    [Fact]
    public void Build_WithNoDevices_ReportsNoDevices()
    {
        HealthReport report = HealthReportBuilder.Build(new List<Device>(), 0);

        Assert.Equal(HealthLevel.NoDevices, report.Level);
        Assert.Equal(0, report.TotalDevices);
        Assert.Equal(0.0, report.AvailabilityPercent);
    }

    [Fact]
    public void NeedsAttention_ListsOfflineBeforeMaintenance_ThenById()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(1, status: DeviceStatus.Maintenance),
            TestData.MakeRouter(2, status: DeviceStatus.Online),
            TestData.MakeRouter(3, status: DeviceStatus.Offline),
            TestData.MakeRouter(4, status: DeviceStatus.Offline),
            TestData.MakeRouter(5, status: DeviceStatus.Maintenance)
        };

        HealthReport report = HealthReportBuilder.Build(devices, 0);

        Assert.Equal(new[] { 3, 4, 1, 5 }, report.NeedsAttention.Select(d => d.Id));
    }

    [Fact]
    public void ByType_CountsEachDeviceTypeSeparately()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(1, status: DeviceStatus.Online),
            TestData.MakeRouter(2, status: DeviceStatus.Offline),
            TestData.MakeSensor(3),
            TestData.MakeServer(4)
        };

        HealthReport report = HealthReportBuilder.Build(devices, 0);

        Assert.Equal(new[] { "Router", "Sensor", "Server" }, report.ByType.Select(t => t.TypeLabel));
        Assert.Equal(new[] { 2, 1, 1 }, report.ByType.Select(t => t.Total));
        Assert.Equal(1, report.ByType[0].Offline);
    }

    [Fact]
    public void Build_CarriesTheStatusChangeCount()
    {
        HealthReport report = HealthReportBuilder.Build(MakeDevices(1, 0), statusChangesThisSession: 7);

        Assert.Equal(7, report.StatusChangesThisSession);
    }

    [Fact]
    public void TextExporter_ShowsHealthLevelAndTotals()
    {
        HealthReport report = HealthReportBuilder.Build(MakeDevices(online: 3, offline: 1, maintenance: 1), 0);

        string text = new TextReportExporter().Format(report);

        Assert.Contains("DEGRADED", text);
        Assert.Contains("Total devices : 5", text);
    }

    [Fact]
    public void CsvExporter_WritesHeaderAndOneRowPerDevice()
    {
        HealthReport report = HealthReportBuilder.Build(MakeDevices(online: 3, offline: 1, maintenance: 1), 0);

        string csv = new CsvReportExporter().Format(report);
        string[] lines = csv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(6, lines.Length);   // 1 header + 5 devices
        Assert.StartsWith("Id,Type,Name", lines[0]);
    }
}