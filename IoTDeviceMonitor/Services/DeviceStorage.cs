using System.Text.Json;

namespace IoTDeviceMonitor;

// Saves and loads the device list
public static class DeviceStorage
{
    private const string FileName = "devices.json";

    public static void Save(IReadOnlyList<Device> devices)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(FileName, JsonSerializer.Serialize(devices, options));
    }

    public static void Load(DeviceManager manager)
    {
        if (!File.Exists(FileName)) return; // first run

        try
        {
            var devices = JsonSerializer.Deserialize<List<Device>>(File.ReadAllText(FileName));
            foreach (Device device in devices ?? new())
                manager.Add(device);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            // Keep a copy so the damaged file isn't lost
            File.Copy(FileName, FileName + ".bak", true);
            Console.WriteLine("Saved data couldn't be fully loaded. A backup was made.");
        }
    }
}