using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Business logic for managing devices: add, remove, update and look up.
/// Depends only on interfaces, so storage and logging can be swapped or mocked.
/// Every change is logged and saved immediately so no progress is lost.
/// </summary>
public class DeviceService
{
    private readonly IDeviceRepository _repository;
    private readonly IAppLogger _logger;
    private readonly List<Device> _devices = new();

    public DeviceService(IDeviceRepository repository, IAppLogger logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Read-only view of all devices (callers cannot modify the internal list).</summary>
    public IReadOnlyList<Device> Devices => _devices.AsReadOnly();

    /// <summary>Loads devices from storage into memory. Call once at startup.</summary>
    public void LoadFromStorage()
    {
        List<Device> loaded = _repository.Load();

        _devices.Clear();
        _devices.AddRange(loaded);

        _logger.Info($"Device service started with {_devices.Count} device(s).");
    }

    /// <summary>Suggests the next free device ID.</summary>
    public int GetNextId()
    {
        return _devices.Count == 0 ? 1 : _devices.Max(d => d.Id) + 1;
    }

    /// <summary>Adds a device. Rejects duplicate IDs and duplicate IP addresses.</summary>
    public void AddDevice(Device device)
    {
        ArgumentNullException.ThrowIfNull(device);

        if (_devices.Any(d => d.Id == device.Id))
        {
            _logger.Warning($"Add rejected: ID {device.Id} already exists.");
            throw new DuplicateDeviceException($"A device with ID {device.Id} already exists.");
        }

        if (_devices.Any(d => SameIp(d.IpAddress, device.IpAddress)))
        {
            _logger.Warning($"Add rejected: IP {device.IpAddress} already in use.");
            throw new DuplicateDeviceException($"A device with IP address {device.IpAddress} already exists.");
        }

        _devices.Add(device);
        _logger.Info($"Device added: ID {device.Id}, {device.GetTypeLabel()} '{device.Name}' ({device.IpAddress}).");
        SaveChanges();
    }

    /// <summary>Finds a device by ID or throws DeviceNotFoundException.</summary>
    public Device GetById(int id)
    {
        // Simple loop for now; in Step 6 this will use our own search algorithm.
        foreach (Device device in _devices)
        {
            if (device.Id == id)
            {
                return device;
            }
        }

        throw new DeviceNotFoundException(id);
    }

    /// <summary>Changes a device's status (Online, Offline, Maintenance).</summary>
    public void UpdateDeviceStatus(int id, DeviceStatus newStatus)
    {
        Device device = GetByIdLogged(id, "Status update");

        DeviceStatus oldStatus = device.Status;
        device.ChangeStatus(newStatus);

        _logger.Info($"Status changed: ID {id} '{device.Name}' {oldStatus} -> {newStatus}.");
        SaveChanges();
    }

    /// <summary>Changes a device's name and IP address. The new IP must not belong to another device.</summary>
    public void UpdateDeviceDetails(int id, string name, string ipAddress)
    {
        Device device = GetByIdLogged(id, "Details update");

        if (_devices.Any(d => d.Id != id && SameIp(d.IpAddress, ipAddress)))
        {
            _logger.Warning($"Update rejected: IP {ipAddress} already used by another device.");
            throw new DuplicateDeviceException($"A device with IP address {ipAddress} already exists.");
        }

        device.UpdateDetails(name, ipAddress);

        _logger.Info($"Details updated: ID {id} is now '{device.Name}' ({device.IpAddress}).");
        SaveChanges();
    }

    /// <summary>Removes a device by ID.</summary>
    public void RemoveDevice(int id)
    {
        Device device = GetByIdLogged(id, "Remove");

        _devices.Remove(device);

        _logger.Info($"Device removed: ID {id} '{device.Name}'.");
        SaveChanges();
    }

    // ---------- Private helpers ----------

    private Device GetByIdLogged(int id, string action)
    {
        try
        {
            return GetById(id);
        }
        catch (DeviceNotFoundException)
        {
            _logger.Warning($"{action} failed: no device with ID {id}.");
            throw;
        }
    }

    private static bool SameIp(string a, string b)
    {
        return string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private void SaveChanges()
    {
        _repository.Save(_devices);
    }
}