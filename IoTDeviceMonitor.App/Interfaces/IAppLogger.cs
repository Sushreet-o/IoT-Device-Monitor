namespace IoTDeviceMonitor.App.Interfaces;

/// <summary>
/// Contract for writing audit messages. Depending on this interface (not a
/// concrete class) keeps the services loosely coupled and easy to test.
/// </summary>
public interface IAppLogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message);
}