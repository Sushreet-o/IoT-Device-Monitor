using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Business logic for managing devices: add, remove, update, search and look up.
/// Depends only on interfaces, so storage and logging can be swapped or mocked.
/// Every change is logged and saved immediately so no progress is lost.
/// The internal list is always kept sorted by ID so binary search can be used.
/// Acts as the SUBJECT in the Observer pattern: observers are told about status changes.
/// </summary>
public class DeviceService
{
    private readonly IDeviceRepository _repository;
    private readonly IAppLogger _logger;
    private readonly List<Device> _devices = new();
    private readonly List<IDeviceObserver> _observers = new();

    public DeviceService(IDeviceRepository repository, IAppLogger logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Read-only view of all devices, sorted by ID.</summary>
    public IReadOnlyList<Device> Devices => _devices.AsReadOnly();

    // ---------- Observer pattern ----------

    /// <summary>Registers an observer to be told about status changes.</summary>
    public void Attach(IDeviceObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    /// <summary>Stops an observer from receiving further notifications.</summary>
    public void Detach(IDeviceObserver observer)
    {
        _observers.Remove(observer);
    }

    private void NotifyStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        // Iterate over a copy so observers may attach/detach during a notification.
        foreach (IDeviceObserver observer in _observers.ToList())
        {
            try
            {
                observer.OnDeviceStatusChanged(device, oldStatus, newStatus);
            }
            catch (Exception ex)
            {
                // A faulty observer must never break the service or stop the others.
                _logger.Error($"Observer {observer.GetType().Name} failed: {ex.Message}");
            }
        }
    }

    // ---------- Loading and adding ----------

    /// <summary>Loads devices from storage into memory. Call once at startup.</summary>
    public void LoadFromStorage()
    {
        List<Device> loaded = _repository.Load();

        _devices.Clear();
        _devices.AddRange(loaded);
        SortById();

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
        SortById();

        _logger.Info($"Device added: ID {device.Id}, {device.GetTypeLabel()} '{device.Name}' ({device.IpAddress}).");
        SaveChanges();
    }

    // ---------- Searching ----------

    /// <summary>Finds a device by ID using binary search, or throws DeviceNotFoundException.</summary>
    public Device GetById(int id)
    {
        Device? found = SearchAlgorithms.BinarySearchById(_devices, id, out _);

        if (found == null)
        {
            throw new DeviceNotFoundException(id);
        }

        return found;
    }

    /// <summary>Partial, case-insensitive search by device name.</summary>
    public List<Device> SearchByName(string term)
    {
        List<Device> results = SearchAlgorithms.LinearSearchByText(_devices, term, d => d.Name);
        _logger.Info($"Search by name '{term}': {results.Count} result(s).");
        return results;
    }

    /// <summary>Partial search by IP address.</summary>
    public List<Device> SearchByIp(string term)
    {
        List<Device> results = SearchAlgorithms.LinearSearchByText(_devices, term, d => d.IpAddress);
        _logger.Info($"Search by IP '{term}': {results.Count} result(s).");
        return results;
    }

    /// <summary>Returns all devices with the given status.</summary>
    public List<Device> FilterByStatus(DeviceStatus status)
    {
        List<Device> results = SearchAlgorithms.LinearFilterByStatus(_devices, status);
        _logger.Info($"Filter by status {status}: {results.Count} result(s).");
        return results;
    }

    // ---------- Sorting ----------

    /// <summary>
    /// Returns a sorted copy of the devices using our manual insertion sort.
    /// The internal list (kept sorted by ID) is not changed.
    /// </summary>
    public List<Device> GetSorted(Comparison<Device> comparison)
    {
        List<Device> sorted = SortAlgorithms.InsertionSort(_devices, comparison, out int comparisons);
        _logger.Info($"Devices sorted: {sorted.Count} item(s), {comparisons} comparison(s).");
        return sorted;
    }

    /// <summary>Returns a sorted copy using the chosen sort strategy (Strategy pattern).</summary>
    public List<Device> GetSorted(ISortStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        _logger.Info($"Sorting devices by {strategy.Name}.");
        return GetSorted(strategy.Compare);
    }

    // ---------- Updating and removing ----------

    /// <summary>Changes a device's status and notifies observers if it actually changed.</summary>
    public void UpdateDeviceStatus(int id, DeviceStatus newStatus)
    {
        Device device = GetByIdLogged(id, "Status update");

        DeviceStatus oldStatus = device.Status;
        device.ChangeStatus(newStatus);

        _logger.Info($"Status changed: ID {id} '{device.Name}' {oldStatus} -> {newStatus}.");
        SaveChanges();

        if (oldStatus != newStatus)
        {
            NotifyStatusChanged(device, oldStatus, newStatus);
        }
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

    /// <summary>Keeps the internal list ordered by ID (required for binary search).</summary>
    private void SortById()
    {
        _devices.Sort((a, b) => a.Id.CompareTo(b.Id));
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