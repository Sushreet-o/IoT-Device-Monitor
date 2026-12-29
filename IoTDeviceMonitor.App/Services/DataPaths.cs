namespace IoTDeviceMonitor.App.Services;

/// <summary>
/// Works out where data files (devices.json, log.txt, reports) are stored.
/// While developing, this is the "Data" folder inside the project, so the files
/// can be committed to GitHub and included in the submission ZIP.
/// </summary>
public static class DataPaths
{
    /// <summary>Returns the full path of the Data folder.</summary>
    public static string GetDataFolder()
    {
        // Walk up from bin\Debug\net10.0 until the folder containing the .csproj is found.
        DirectoryInfo? dir = new(AppContext.BaseDirectory);

        while (dir != null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(dir.FullName, "Data");
            }

            dir = dir.Parent;
        }

        // Fallback if the project folder cannot be found (e.g. a published copy).
        return Path.Combine(AppContext.BaseDirectory, "Data");
    }
}