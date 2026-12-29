using IoTDeviceMonitor.App.Algorithms;
using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;
using IoTDeviceMonitor.App.Patterns;
using IoTDeviceMonitor.App.Services;

namespace IoTDeviceMonitor.App.UI;

/// <summary>
/// Runs the interactive main menu. It only handles input and output:
/// all real work is delegated to DeviceService and the report classes.
/// </summary>
public class MenuController
{
    private readonly DeviceService _service;
    private readonly IAppLogger _logger;
    private readonly StatusChangeCounter _changeCounter;
    private readonly TextReportExporter _textExporter = new();
    private readonly CsvReportExporter _csvExporter = new();

    public MenuController(DeviceService service, IAppLogger logger, StatusChangeCounter changeCounter)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _changeCounter = changeCounter ?? throw new ArgumentNullException(nameof(changeCounter));
    }

    /// <summary>Starts the program: loads the saved data, then shows the menu until the user chooses to exit.</summary>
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
            int choice = InputReader.ReadInt("Choose an option", 0, 9);

            // Known problems get a friendly message; the final catch stops anything unexpected from closing the program.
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
            ConsoleUi.Warning("The saved data could not be loaded.");
            return InputReader.ReadYesNo("Start with an empty device list? (a new data file is created on the first change)");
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
        Console.WriteLine("  6) Edit a device's name or IP address");
        Console.WriteLine("  7) Remove a device");
        Console.WriteLine("  8) Add sample devices (for demonstration)");
        Console.WriteLine("  9) System health report (view and export)");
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
            case 6: EditDetails(); break;
            case 7: RemoveDevice(); break;
            case 8: LoadSampleData(); break;
            case 9: ExportReport(); break;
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

    private void EditDetails()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Edit a device's name or IP address");
        ConsoleUi.DeviceTable(_service.Devices);

        if (_service.Devices.Count == 0)
        {
            ConsoleUi.Pause();
            return;
        }

        int id = InputReader.ReadInt("ID of the device to edit", 1, int.MaxValue);
        Device device = _service.GetById(id);

        Console.WriteLine();
        string newName = InputReader.ReadStringOrKeep("New name", device.Name);
        string newIp = ReadIpForEdit(device);

        Console.WriteLine();
        if (newName == device.Name && newIp == device.IpAddress)
        {
            ConsoleUi.Info("No changes were made.");
        }
        else
        {
            _service.UpdateDeviceDetails(id, newName, newIp);
            ConsoleUi.Success("Device updated and saved.");
            ConsoleUi.DeviceTable(new List<Device> { device });
        }

        ConsoleUi.Pause();
    }

    private void RemoveDevice()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Remove a device");
        ConsoleUi.DeviceTable(_service.Devices);

        if (_service.Devices.Count == 0)
        {
            ConsoleUi.Pause();
            return;
        }

        int id = InputReader.ReadInt("ID of the device to remove", 1, int.MaxValue);
        Device device = _service.GetById(id);

        Console.WriteLine();
        bool confirmed = InputReader.ReadYesNo($"Delete '{device.Name}' ({device.IpAddress})? This cannot be undone");

        if (confirmed)
        {
            _service.RemoveDevice(id);
            ConsoleUi.Success($"Device {id} removed and saved.");
        }
        else
        {
            ConsoleUi.Info("Cancelled. Nothing was deleted.");
        }

        ConsoleUi.Pause();
    }

    private void LoadSampleData()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("Add sample devices (for demonstration)");
        ConsoleUi.Info("Adds realistic test devices so searching and sorting can be shown on a larger list.");
        Console.WriteLine();

        int count = InputReader.ReadInt("How many sample devices (1-100, Enter for 15)", 1, 100, 15);

        if (!InputReader.ReadYesNo($"Add {count} sample device(s)?"))
        {
            ConsoleUi.Info("Cancelled. Nothing was added.");
            ConsoleUi.Pause();
            return;
        }

        HashSet<string> usedIps = new(_service.Devices.Select(d => d.IpAddress), StringComparer.OrdinalIgnoreCase);
        List<Device> samples = SampleDataGenerator.Create(count, _service.GetNextId(), usedIps);

        foreach (Device sample in samples)
        {
            _service.AddDevice(sample);
        }

        ConsoleUi.Success($"{samples.Count} sample device(s) added and saved.");
        ConsoleUi.Pause();
    }

    /// <summary>Shows the health report on screen and optionally saves it as text and/or CSV.</summary>
    private void ExportReport()
    {
        ConsoleUi.Clear();
        ConsoleUi.Header("System health report");

        HealthReport report = HealthReportBuilder.Build(_service.Devices, _changeCounter.TotalChanges);
        _logger.Info($"Health report generated: {report.TotalDevices} device(s), {report.AvailabilityPercent}% online, level {report.Level}.");

        Console.WriteLine(_textExporter.Format(report));

        Console.WriteLine("Save this report to a file?");
        Console.WriteLine("  1) Text summary (.txt)");
        Console.WriteLine("  2) CSV data for Excel (.csv)");
        Console.WriteLine("  3) Both");
        Console.WriteLine("  0) No, just view it");
        Console.WriteLine();

        int choice = InputReader.ReadInt("Choose an option", 0, 3);

        List<IReportExporter> selected = choice switch
        {
            1 => new List<IReportExporter> { _textExporter },
            2 => new List<IReportExporter> { _csvExporter },
            3 => new List<IReportExporter> { _textExporter, _csvExporter },
            _ => new List<IReportExporter>()
        };

        string folder = Path.Combine(DataPaths.GetDataFolder(), "Reports");
        string stamp = ReportFormatting.FileStamp(report.GeneratedAt);

        Console.WriteLine();
        foreach (IReportExporter exporter in selected)
        {
            string path = Path.Combine(folder, $"health-report-{stamp}{exporter.FileExtension}");
            exporter.Export(report, path);

            _logger.Info($"Health report exported ({exporter.Name}) to '{path}'.");
            ConsoleUi.Success($"{exporter.Name} saved: {path}");
        }

        ConsoleUi.Pause();
    }

    // ---------- Input helpers that need the service ----------

    /// <summary>Asks for a device ID and repeats the question until an unused one is entered.</summary>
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

    /// <summary>Asks for a new IP for an existing device; it may keep its own, but not take another device's.</summary>
    private string ReadIpForEdit(Device device)
    {
        while (true)
        {
            string ip = InputReader.ReadIpAddressOrKeep("New IP address", device.IpAddress);

            bool usedByOther = _service.Devices.Any(d =>
                d.Id != device.Id && string.Equals(d.IpAddress, ip, StringComparison.OrdinalIgnoreCase));

            if (usedByOther)
            {
                ConsoleUi.Error($"IP address {ip} is already used by another device.");
                continue;
            }

            return ip;
        }
    }
}