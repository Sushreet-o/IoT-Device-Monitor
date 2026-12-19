namespace IoTDeviceMonitor.App.Exceptions;

/// <summary>Thrown when a requested device ID does not exist.</summary>
public class DeviceNotFoundException : Exception
{
    public DeviceNotFoundException(int id)
        : base($"No device with ID {id} was found.")
    {
    }
}