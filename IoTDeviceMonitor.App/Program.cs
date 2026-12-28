using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Patterns;
using IoTDeviceMonitor.App.Services;
using IoTDeviceMonitor.App.UI;

// Composition root: build the objects, connect them, start the menu.
string dataFolder = DataPaths.GetDataFolder();

IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));
IDeviceRepository repository = new JsonDeviceRepository(Path.Combine(dataFolder, "devices.json"), logger);

DeviceService service = new(repository, logger);

StatusChangeCounter changeCounter = new();
service.Attach(new ConsoleAlertObserver());
service.Attach(changeCounter);

new MenuController(service, logger, changeCounter).Run();