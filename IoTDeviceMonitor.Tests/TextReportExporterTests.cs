using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Services;
using Xunit;

namespace IoTDeviceMonitor.Tests;

public class TextReportExporterTests
{
    // Regression test: a two-digit ID such as [13] once pushed its row out of line.
    [Fact]
    public void AttentionRows_AreAligned_ForOneAndTwoDigitIds()
    {
        List<Device> devices = new()
        {
            TestData.MakeRouter(2, status: DeviceStatus.Offline),
            TestData.MakeRouter(13, status: DeviceStatus.Offline)
        };
        HealthReport report = HealthReportBuilder.Build(devices, 0);

        string text = new TextReportExporter().Format(report);
        string[] rows = text
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(line => line.StartsWith("["))
            .ToArray();

        Assert.Equal(2, rows.Length);
        Assert.Equal(rows[0].IndexOf("Router"), rows[1].IndexOf("Router"));
        Assert.Equal(rows[0].IndexOf("10.0.0."), rows[1].IndexOf("10.0.0."));
    }
}