using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>
/// Contract for loading and saving devices. The JSON implementation comes in Step 4.
/// </summary>
public interface IDeviceRepository
{
    List<Device> Load();
    void Save(IEnumerable<Device> devices);
}