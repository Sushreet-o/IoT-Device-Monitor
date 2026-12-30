# IoT Device Monitor

A console application, written in C# on .NET 10, for managing and monitoring a network of IoT devices (routers, sensors and servers). It was built for the CET2007 Functional Application Design and Development assignment (Scenario 2).

Author: Sushreet Ojha

## Features

- Add, list, edit and remove devices (Router, Sensor, Server)
- Search by ID (binary search), by name, by IP address and by status
- Sort by ID, name, IP address (numeric), status or last-updated time
- Update a device's status, with live alerts when it goes offline, enters maintenance or recovers
- System health report (healthy, degraded or critical), shown on screen and exported as TXT or CSV
- Data saved automatically to JSON, with a TXT audit log of every action
- Demonstration data generator for trying searching and sorting on a larger list
- Input validation everywhere: invalid input is rejected and asked again, never a crash

## Requirements

- Windows with **Visual Studio 2026**
- .NET 10 SDK (installed with Visual Studio)

## How to run

1. Open the solution file in the repository root in Visual Studio.
2. Set **IoTDeviceMonitor.App** as the startup project.
3. Press **F5** (or Ctrl+F5 to run without the debugger).

The console menu appears. The app creates and reads its data files in the project's `Data` folder:

| File | Purpose |
|---|---|
| `Data/devices.json` | Saved devices (loaded at start, saved after every change) |
| `Data/log.txt` | Audit log of actions, warnings and errors |
| `Data/Reports/` | Exported health reports (TXT and CSV) |

## Using the app

| Option | What it does |
|---|---|
| 1 | List all devices in a table |
| 2 | Add a device (type, ID, name, IP, status, type-specific detail) |
| 3 | Search by ID, name, IP or status. ID search shows how many comparisons binary and linear search needed |
| 4 | Sort the list using a chosen strategy |
| 5 | Update a device's status |
| 6 | Edit a device's name or IP address |
| 7 | Remove a device (with confirmation) |
| 8 | Add sample devices for demonstration |
| 9 | View the system health report and optionally save it as TXT and/or CSV |
| 0 | Save and exit |

## Project structure

```text
IoTDeviceMonitor.App
├── Algorithms   Manual search and sort algorithms, comparison rules
├── Data         devices.json, log.txt, Reports
├── Exceptions   Custom exceptions
├── Interfaces   Contracts (logger, repository, sort strategy, observer, exporter)
├── Models       Device (abstract), Router, Sensor, Server, enums, health report
├── Patterns     Factory, Strategy and Observer implementations
├── Services     DeviceService, JSON repository, file logger, report builder and exporters
├── UI           Console output, safe input reading, menu controller
└── Program.cs   Minimal entry point that connects the objects and starts the menu
IoTDeviceMonitor.Tests   xUnit unit tests
```

## Design

**Object-oriented design.** `Device` is an abstract base class. `Router`, `Sensor` and `Server` inherit from it and override `GetTypeLabel()` and `GetExtraDetails()` (polymorphism). Properties have private setters and are changed only through validated methods (encapsulation). The services depend on interfaces, not concrete classes, so storage and logging can be swapped or replaced in tests.

**Design patterns**

| Pattern | Where | Why |
|---|---|---|
| Factory | `DeviceFactory` | One place that knows how to build each device type, so the menu never calls the concrete constructors |
| Strategy | `ISortStrategy` and five sort strategies | Sorting rules are interchangeable. A new rule is one new class and no change to `DeviceService` |
| Observer | `IDeviceObserver`, `DeviceService` as subject, `ConsoleAlertObserver`, `StatusChangeCounter` | The service announces status changes without knowing who is listening. A faulty observer cannot break it |
| Repository | `IDeviceRepository`, `JsonDeviceRepository` | Hides where data is stored |

**Algorithms.** Linear search, binary search (the service keeps its list sorted by ID), manual insertion sort, and the built-in LINQ sort for comparison. IP addresses are sorted numerically (192.168.1.9 comes before 192.168.1.10).

**Data and file handling.** Devices are saved as polymorphic JSON. A save writes to a temporary file first and then replaces the real file, so a failure cannot destroy existing data. If `devices.json` is damaged, it is copied to a backup file before anything can overwrite it, and the user is told. Every action is written to `log.txt`.

**Error handling.** Custom exceptions (`DuplicateDeviceException`, `DeviceNotFoundException`, `DataStorageException`), input loops using `TryParse`, and a final catch in the menu that logs unexpected errors and keeps the program running.

**Health report.** Healthy means 80% or more of the devices are online, Degraded means 50-79%, and Critical means below 50%. The report also shows a breakdown by device type and a list of devices that need attention.

## Testing

The `IoTDeviceMonitor.Tests` project (xUnit) contains 56 unit tests, all passing. Run them in Visual Studio with **Test → Run All Tests**.

| Test class | Tests | What it checks |
|---|---|---|
| `DeviceTests` | 14 | Validation rules (ID, name, IP, port count), status changes, polymorphic labels |
| `SearchAlgorithmTests` | 7 | Binary and linear search, text search, status filter, comparison counts |
| `SortAlgorithmTests` | 5 | Insertion sort by ID and IP, original list unchanged, matches the built-in sort |
| `DeviceServiceTests` | 13 | Duplicates rejected, sorted storage, observer notifications, faulty observer handled |
| `HealthReportBuilderTests` | 11 | Counts, health thresholds, attention list, text and CSV output |
| `JsonDeviceRepositoryTests` | 6 | Save and load round trip, missing and empty files, damaged-file backup, atomic save |

The tests use in-memory stand-ins for the repository and logger, and a temporary folder for file tests, so they never touch the real `Data` folder.

## Project management

Work was planned and tracked on a Trello board (Backlog, In Progress, Testing, Done). Development was done in small, regular commits, which can be seen in this repository's commit history.