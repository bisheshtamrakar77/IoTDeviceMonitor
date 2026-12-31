using System.Text.Json;

namespace IoTDeviceMonitor;

// Saves and loads the device list
public static class DeviceStorage
{
    private const string FileName = "devices.json";

    public static void Save(IReadOnlyList<Device> devices)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(FileName, JsonSerializer.Serialize(devices, options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Could not save devices.");
            Logger.Instance.Log("ERROR", $"Save failed: {ex.Message}");
        }
    }

    public static void Load(DeviceManager manager)
    {
        if (!File.Exists(FileName)) return; // first run

        try
        {
            var devices = JsonSerializer.Deserialize<List<Device>>(File.ReadAllText(FileName));
            foreach (Device device in devices ?? new())
                if (device != null) manager.Add(device);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException
            or NotSupportedException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Saved data couldn't be fully loaded.");
            Logger.Instance.Log("ERROR", $"Load failed: {ex.Message}");

            // Keep a copy of damaged data
            if (ex is JsonException or ArgumentException or NotSupportedException)
                File.Copy(FileName, FileName + ".bak", true);
        }
    }
}