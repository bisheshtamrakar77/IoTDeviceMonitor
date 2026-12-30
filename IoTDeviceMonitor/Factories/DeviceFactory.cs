namespace IoTDeviceMonitor;

// Creates devices in one place, so the rest of the app
// doesn't need to know which class to use
public static class DeviceFactory
{
    public static Device Create(string type, string id, string name)
    {
        // Ignore extra spaces and capital letters in the typed value
        return type.Trim().ToLower() switch
        {
            "temperature" => new TemperatureSensor(id, name),
            "motion" => new MotionSensor(id, name),

            // Anything else isn't a device we support
            _ => throw new ArgumentException($"Unknown device type: {type}")
        };
    }
}