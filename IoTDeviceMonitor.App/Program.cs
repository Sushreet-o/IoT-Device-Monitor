using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Patterns;
using IoTDeviceMonitor.App.Services;
using IoTDeviceMonitor.App.UI;

// Composition root: build the objects, connect them, start the menu.
string dataFolder = DataPaths.GetDataFolder();

IAppLogger logger = new FileLogger(Path.Combine(dataFolder, "log.txt"));
IDeviceRepository repository = new JsonDeviceRepository(Path.Combine(dataFolder, "devices.json"), logger);

DeviceService service = new(repository, logger);
service.Attach(new ConsoleAlertObserver());

new MenuController(service, logger).Run();