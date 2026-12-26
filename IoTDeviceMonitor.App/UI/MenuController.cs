using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Patterns;
using IoTDeviceMonitor.App.Services;

namespace IoTDeviceMonitor.App.UI;

/// <summary>
/// Runs the interactive main menu. It only handles input and output:
/// all real work is delegated to DeviceService.
/// </summary>
public class MenuController
{
    private readonly DeviceService _service;
    private readonly IAppLogger _logger;

    public MenuController(DeviceService service, IAppLogger logger)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Run()
    {
        Console.Title = "IoT Device Monitor";
        _logger.Info("Application started.");

        if (!LoadData())
        {
            _logger.Info("Application closed (data could not be loaded).");
            return;
        }

        bool running = true;
        while (running)
        {
            ShowMainMenu();
            int choice = InputReader.ReadInt("Choose an option", 0, 5);

            try
            {
                running = HandleChoice(choice);
            }
            catch (DuplicateDeviceException ex)
            {
                ConsoleUi.Error(ex.Message);
                ConsoleUi.Pause();
            }
            catch (DeviceNotFoundException ex)
            {
                ConsoleUi.Error(ex.Message);
                ConsoleUi.Pause();
            }
            catch (DataStorageException ex)
            {
                ConsoleUi.Error($"Storage problem: {ex.Message}");
                ConsoleUi.Pause();
            }
            catch (ArgumentException ex)
            {
                ConsoleUi.Error(ex.Message);
                ConsoleUi.Pause();
            }
            catch (Exception ex)
            {
                // Last line of defence: log it and keep the program alive.
                _logger.Error($"Unexpected error: {ex}");
                ConsoleUi.Error("An unexpected error occurred. The details were written to the log file.");
                ConsoleUi.Pause();
            }
        }

        ConsoleUi.Info("All changes are saved. Goodbye!");
        _logger.Info("Application closed normally.");
    }

    // ---------- Startup ----------

    private bool LoadData()
    {
        try
        {
            _service.LoadFromStorage();
            return true;
        }
        catch (DataStorageException ex)
        {
            ConsoleUi.Error(ex.Message);
            ConsoleUi.Warning("The saved data file could not be loaded.");
            return InputReader.ReadYesNo("Start with an empty device list? (the damaged file is replaced on the first save)");
        }
    }

    // ---------- Main menu ----------

    private void ShowMainMenu()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("IoT DEVICE MONITOR - Main Menu");

        int online = _service.Devices.Count(d => d.Status == DeviceStatus.Online);
        int offline = _service.Devices.Count(d => d.Status == DeviceStatus.Offline);
        int maintenance = _service.Devices.Count(d => d.Status == DeviceStatus.Maintenance);
        Console.WriteLine($"  Devices: {_service.Devices.Count}   (Online: {online}, Offline: {offline}, Maintenance: {maintenance})");
        Console.WriteLine();

        Console.WriteLine("  1) List all devices");
        Console.WriteLine("  2) Add a device");
        Console.WriteLine("  3) Search devices");
        Console.WriteLine("  4) Sort devices");
        Console.WriteLine("  5) Update a device's status");
        Console.WriteLine("  0) Save and exit");
        Console.WriteLine();
    }

    /// <returns>false when the user chose to exit.</returns>
    private bool HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: ListAllDevices(); break;
            case 2: AddDevice(); break;
            case 3: SearchDevices(); break;
            case 4: SortDevices(); break;
            case 5: UpdateStatus(); break;
            case 0: return false;
        }

        return true;
    }

    // ---------- Actions ----------

    private void ListAllDevices()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("All devices");
        ConsoleUi.DeviceTable(_service.Devices);
        ConsoleUi.Info($"Total: {_service.Devices.Count} device(s).");
        ConsoleUi.Pause();
    }

    private void AddDevice()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Add a new device");

        DeviceKind kind = InputReader.ReadEnum<DeviceKind>("Device type:");

        int suggestedId = _service.GetNextId();
        int id = ReadUnusedId(suggestedId);

        string name = InputReader.ReadRequiredString("Device name");
        string ip = ReadUnusedIp();
        DeviceStatus status = InputReader.ReadEnum<DeviceStatus>("Initial status:");

        string extraPrompt = DeviceFactory.GetExtraInfoPrompt(kind);
        string extra = kind == DeviceKind.Router
            ? InputReader.ReadInt(extraPrompt, 1, 1024).ToString()
            : InputReader.ReadRequiredString(extraPrompt);

        Device device = DeviceFactory.Create(kind, id, name, ip, status, extra);
        _service.AddDevice(device);

        Console.WriteLine();
        ConsoleUi.Success("Device added and saved.");
        ConsoleUi.DeviceTable(new List<Device> { device });
        ConsoleUi.Pause();
    }

    private void SearchDevices()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Search devices");
        Console.WriteLine("  1) By ID");
        Console.WriteLine("  2) By name (partial match)");
        Console.WriteLine("  3) By IP address (partial match)");
        Console.WriteLine("  4) By status");
        Console.WriteLine("  0) Back");
        Console.WriteLine();

        int choice = InputReader.ReadInt("Choose an option", 0, 4);
        if (choice == 0)
        {
            return;
        }

        Console.WriteLine();
        List<Device> results;

        switch (choice)
        {
            case 1:
                results = SearchById();
                break;
            case 2:
                results = _service.SearchByName(InputReader.ReadRequiredString("Name contains"));
                break;
            case 3:
                results = _service.SearchByIp(InputReader.ReadRequiredString("IP contains"));
                break;
            default:
                results = _service.FilterByStatus(InputReader.ReadEnum<DeviceStatus>("Status:"));
                break;
        }

        Console.WriteLine();
        ConsoleUi.DeviceTable(results);
        ConsoleUi.Info($"{results.Count} result(s).");
        ConsoleUi.Pause();
    }

    /// <summary>Searches by ID and shows how many comparisons each algorithm needed.</summary>
    private List<Device> SearchById()
    {
        int id = InputReader.ReadInt("Enter device ID", 1, int.MaxValue);

        Device? found = SearchAlgorithms.BinarySearchById(_service.Devices, id, out int binarySteps);
        SearchAlgorithms.LinearSearchById(_service.Devices, id, out int linearSteps);

        _logger.Info($"Search by ID {id}: {(found == null ? "not found" : "found")}.");
        ConsoleUi.Info($"Binary search used {binarySteps} comparison(s); linear search would have used {linearSteps}.");

        return found == null ? new List<Device>() : new List<Device> { found };
    }

    private void SortDevices()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Sort devices");

        IReadOnlyList<ISortStrategy> strategies = SortStrategyCatalog.All;
        for (int i = 0; i < strategies.Count; i++)
        {
            Console.WriteLine($"  {i + 1}) {strategies[i].Name}");
        }
        Console.WriteLine("  0) Back");
        Console.WriteLine();

        int choice = InputReader.ReadInt("Sort by", 0, strategies.Count);
        if (choice == 0)
        {
            return;
        }

        ISortStrategy strategy = strategies[choice - 1];

        Console.WriteLine();
        ConsoleUi.Info($"Sorted by: {strategy.Name}");
        ConsoleUi.DeviceTable(_service.GetSorted(strategy));
        ConsoleUi.Pause();
    }

    private void UpdateStatus()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Update a device's status");
        ConsoleUi.DeviceTable(_service.Devices);

        if (_service.Devices.Count == 0)
        {
            ConsoleUi.Pause();
            return;
        }

        Console.WriteLine();
        int id = InputReader.ReadInt("ID of the device to update", 1, int.MaxValue);
        Device device = _service.GetById(id);

        DeviceStatus newStatus = InputReader.ReadEnum<DeviceStatus>($"New status for '{device.Name}' (currently {device.Status}):");

        if (newStatus == device.Status)
        {
            ConsoleUi.Info("The device already has that status. Nothing changed.");
        }
        else
        {
            _service.UpdateDeviceStatus(id, newStatus);   // observers print the alert
            ConsoleUi.Success("Status updated and saved.");
        }

        ConsoleUi.Pause();
    }

    // ---------- Input helpers that need the service ----------

    private int ReadUnusedId(int suggestedId)
    {
        while (true)
        {
            int id = InputReader.ReadInt($"Device ID (press Enter for {suggestedId})", 1, int.MaxValue, suggestedId);

            if (_service.Devices.Any(d => d.Id == id))
            {
                ConsoleUi.Error($"ID {id} is already in use. Please choose another.");
                continue;
            }

            return id;
        }
    }

    private string ReadUnusedIp()
    {
        while (true)
        {
            string ip = InputReader.ReadIpAddress("IP address (e.g. 192.168.1.10)");

            if (_service.Devices.Any(d => string.Equals(d.IpAddress, ip, StringComparison.OrdinalIgnoreCase)))
            {
                ConsoleUi.Error($"IP address {ip} is already used by another device.");
                continue;
            }

            return ip;
        }
    }
}