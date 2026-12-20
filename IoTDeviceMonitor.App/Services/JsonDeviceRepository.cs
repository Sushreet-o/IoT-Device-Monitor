using System.Text.Json;
using System.Text.Json.Serialization;
using IoTDeviceMonitor.App.Exceptions;
using IoTDeviceMonitor.App.Interfaces;
using IoTDeviceMonitor.App.Models;

namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Saves and loads devices as JSON. Handles missing files, empty files,
/// malformed JSON and file-access problems without crashing the application.
/// </summary>
public class JsonDeviceRepository : IDeviceRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly IAppLogger _logger;

    public JsonDeviceRepository(string filePath, IAppLogger logger)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        _filePath = filePath;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Loads all devices. A missing or empty file is not an error: it returns an empty list.
    /// Corrupt data or access problems throw a DataStorageException.
    /// </summary>
    public List<Device> Load()
    {
        if (!File.Exists(_filePath))
        {
            _logger.Warning($"Data file not found at '{_filePath}'. Starting with an empty device list.");
            return new List<Device>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                _logger.Warning("Data file is empty. Starting with an empty device list.");
                return new List<Device>();
            }

            List<Device> devices = JsonSerializer.Deserialize<List<Device>>(json, Options) ?? new List<Device>();

            _logger.Info($"Loaded {devices.Count} device(s) from '{_filePath}'.");
            return devices;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            _logger.Error($"Data file is malformed: {ex.Message}");
            throw new DataStorageException(
                "The data file is corrupted or contains invalid device data.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not read data file: {ex.Message}");
            throw new DataStorageException("The data file could not be read.", ex);
        }
    }

    /// <summary>
    /// Saves all devices. Writes to a temporary file first so a failure
    /// cannot destroy the existing data file.
    /// </summary>
    public void Save(IEnumerable<Device> devices)
    {
        ArgumentNullException.ThrowIfNull(devices);

        try
        {
            string? folder = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            List<Device> list = devices.ToList();
            string json = JsonSerializer.Serialize(list, Options);

            string tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _filePath, overwrite: true);

            _logger.Info($"Saved {list.Count} device(s) to '{_filePath}'.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not save data file: {ex.Message}");
            throw new DataStorageException("The data file could not be saved.", ex);
        }
    }
}