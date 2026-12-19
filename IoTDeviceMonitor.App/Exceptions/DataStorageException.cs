namespace IoTDeviceMonitor.App.Exceptions;

/// <summary>
/// Thrown when saving or loading data fails (missing file, bad JSON, access problems).
/// The original error is kept as the inner exception.
/// </summary>
public class DataStorageException : Exception
{
    public DataStorageException(string message) : base(message)
    {
    }

    public DataStorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}