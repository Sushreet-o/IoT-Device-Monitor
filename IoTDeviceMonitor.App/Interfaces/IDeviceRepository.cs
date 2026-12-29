using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>
/// REPOSITORY PATTERN: hides where devices are stored. The rest of the program
/// only calls Load and Save, so the storage (JSON today) could change without
/// touching the services or the menu.
/// </summary>
public interface IDeviceRepository
{
    /// <summary>Reads all saved devices. Returns an empty list if nothing has been saved yet.</summary>
    /// <exception cref="DataStorageException">Thrown when the data cannot be read.</exception>
    List<Device> Load();

    /// <summary>Saves the given devices, replacing what was stored before.</summary>
    /// <exception cref="DataStorageException">Thrown when the data cannot be written.</exception>
    void Save(IEnumerable<Device> devices);
}