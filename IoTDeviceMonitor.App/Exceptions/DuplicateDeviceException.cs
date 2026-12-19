namespace IoTDeviceMonitor.App.Exceptions;

/// <summary>Thrown when a device with the same ID or IP address already exists.</summary>
public class DuplicateDeviceException : Exception
{
    public DuplicateDeviceException(string message) : base(message)
    {
    }
}